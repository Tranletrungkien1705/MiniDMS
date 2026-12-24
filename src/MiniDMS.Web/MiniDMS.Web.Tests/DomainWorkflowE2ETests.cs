using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Business E2E Workflow Tests for MiniDMS:
/// 1. Sales Order A1/A2 -> FinishHQ -> Auto-generated Car_Car
/// 2. DO Payment Gate (blocks A2 until 100% payment/guarantee) -> Approval -> Stock Deduction (Sto_StorageTransaction OUT &amp; Order stock deduction) -> VAT Invoice Issue
/// 3. Binary Exports: Excel (PK) &amp; PDF (%PDF-)
/// 4. Dealer Scope Isolation + Role Authorization + Multi-tenant OrgId isolation
/// </summary>
[Collection("WebHostEnv")]
public sealed class DomainWorkflowE2ETests : IClassFixture<PlatformCopilotAndConsentTests.PlatformWebFactory>
{
    private readonly PlatformCopilotAndConsentTests.PlatformWebFactory _factory;

    public DomainWorkflowE2ETests(PlatformCopilotAndConsentTests.PlatformWebFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateLoggedInClientAsync(string email, string password)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password, rememberMe = false });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        return client;
    }

    [Fact]
    public async Task SalesOrderA1A2_DoPaymentGate_Approval_InvoiceAndStockDeduction_WorkEndToEnd()
    {
        using var guest = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync("/api/v1/sales-orders")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync("/api/v1/delivery-orders")).StatusCode);

        using var dealerClient = await CreateLoggedInClientAsync("dealer@minidms.com", "Dealer@123");
        using var salesClient = await CreateLoggedInClientAsync("sales@minidms.com", "Sales@123");
        using var adminClient = await CreateLoggedInClientAsync("admin@minidms.com", "Admin@123");

        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var sorCode = $"2612E2E{suffix}";
        var vinCode = $"RLUNX4E2026{suffix}";
        var doNo = $"2612LXX{suffix}";
        var pmtNo = $"2612PMT{suffix}";
        var invCode = $"2612HTC{suffix}";

        // Ensure master price & quota exist for DL001 / NX4E-CKD / NX4E-PRE-01
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (!await db.MstDealers.AnyAsync(d => d.DealerCode == "DL001"))
                db.MstDealers.Add(new MstDealer { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", FlagActive = "1" });
            if (!await db.MstDealers.AnyAsync(d => d.DealerCode == "DL002"))
                db.MstDealers.Add(new MstDealer { DealerCode = "DL002", DealerName = "Hyundai Phạm Văn Đồng", FlagActive = "1" });
            if (!await db.MstCarSpecs.AnyAsync(s => s.SpecCode == "NX4E-PRE-01"))
                db.MstCarSpecs.Add(new MstCarSpec { ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", SpecDescription = "Tucson Đặc biệt", AssemblyStatus = "CKD", UnitPrice = 859_000_000m, FlagActive = "1" });
            if (!await db.MstCarPrices.AnyAsync(p => p.ModelCode == "NX4E-CKD" && p.SpecCode == "NX4E-PRE-01"))
                db.MstCarPrices.Add(new MstCarPrice { SOType = "ALL", ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 855_000_000m });
            await db.SaveChangesAsync();
        }

        // 1. Dealer creates Sales Order (SOR) -> Status P
        var createSorRes = await dealerClient.PostAsJsonAsync("/api/v1/sales-orders", new
        {
            sorCode,
            soType = "U",
            dealerCode = "DL001",
            spCode = "CSC",
            monthOrder = "2026-12",
            details = new[]
            {
                new { modelCode = "NX4E-CKD", specCode = "NX4E-PRE-01", colorCode = "W3H", requestedQuantity = 1, unitPriceInit = 0m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, createSorRes.StatusCode);

        var quotaCheckRes = await adminClient.PostAsync($"/api/v1/sales-orders/{sorCode}/check-quota", null);
        Assert.Equal(HttpStatusCode.OK, quotaCheckRes.StatusCode);

        // 2. Sales Order Approve1 (A1) & Approve2 (A2) -> FinishHQ auto-generates Car_Car
        var appr1Res = await adminClient.PostAsJsonAsync($"/api/v1/sales-orders/{sorCode}/approve1", new
        {
            details = new[]
            {
                new { modelCode = "NX4E-CKD", specCode = "NX4E-PRE-01", colorCode = "W3H", approvedQuantity = 1, approvedDate = DateTime.Today }
            }
        });
        Assert.Equal(HttpStatusCode.OK, appr1Res.StatusCode);
        var appr1Json = await appr1Res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("A", appr1Json.GetProperty("sorStatus").GetString());

        var appr2Res = await adminClient.PostAsJsonAsync($"/api/v1/sales-orders/{sorCode}/approve2", new
        {
            details = new[]
            {
                new { modelCode = "NX4E-CKD", specCode = "NX4E-PRE-01", colorCode = "W3H", approvedQuantity = 0, approvedDate = DateTime.Today }
            }
        });
        Assert.Equal(HttpStatusCode.OK, appr2Res.StatusCode);

        var finishSorRes = await adminClient.PostAsync($"/api/v1/sales-orders/{sorCode}/finish", null);
        Assert.Equal(HttpStatusCode.OK, finishSorRes.StatusCode);
        var finishSorJson = await finishSorRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("F", finishSorJson.GetProperty("sorStatus").GetString());

        var carId = $"CAR-{sorCode}-001";
        var carRes = await adminClient.GetAsync($"/api/v1/car-cars/{carId}");
        Assert.Equal(HttpStatusCode.OK, carRes.StatusCode);
        var carJson = await carRes.Content.ReadFromJsonAsync<JsonElement>();
        var carObj = carJson.TryGetProperty("car", out var nestedCar) ? nestedCar : carJson;
        var unitPrice = carObj.GetProperty("unitPriceActual").GetDecimal();
        Assert.True(unitPrice > 0m);
        Assert.Equal("P", carObj.GetProperty("paymentStatus").GetString());

        // 3. Create VIN with CQStartDate & map VIN to Car_Car
        var createVinRes = await salesClient.PostAsJsonAsync("/api/v1/car-vins", new
        {
            vin = vinCode,
            modelCode = "NX4E-CKD",
            specCode = "NX4E-PRE-01",
            actualSpec = "NX4E-PRE-01",
            colorCode = "W3H",
            engineNo = $"ENG-{suffix}",
            vinYear = "2026",
            storageCodeInit = "KHO-NB",
            storageCodeCurrent = "KHO-NB",
            cqStartDate = DateTime.Today.AddDays(-2),
            documentsStatus = "A",
            flagisHTC = "1"
        });
        Assert.Equal(HttpStatusCode.Created, createVinRes.StatusCode);

        var mapVinRes = await salesClient.PostAsJsonAsync("/api/v1/car-cars/map-vin", new[]
        {
            new { carId, vin = vinCode }
        });
        Assert.Equal(HttpStatusCode.OK, mapVinRes.StatusCode);

        // 4. Sales (Maker) creates Delivery Order (LXX) -> Admin (Checker) Approve1 (P -> A1)
        var createDoRes = await salesClient.PostAsJsonAsync("/api/v1/delivery-orders", new
        {
            deliveryOrderNo = doNo,
            dealerCode = "DL001",
            deliveryAddress = "807 Giải Phóng, Hà Nội",
            details = new[]
            {
                new { carId, storageCode = "KHO-NB", deliveryRemark = "LXX E2E" }
            }
        });
        Assert.Equal(HttpStatusCode.Created, createDoRes.StatusCode);

        var doAppr1Res = await adminClient.PostAsync($"/api/v1/delivery-orders/{doNo}/approve1", null);
        Assert.Equal(HttpStatusCode.OK, doAppr1Res.StatusCode);
        Assert.Equal("A1", (await doAppr1Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("deliveryOrderStatus").GetString());

        // 5. DO Payment Gate: Approve2 BEFORE payment -> blocked with 409 CarDeliveryOrderApprove_NotEnoughPayment
        var blockedDoAppr2 = await adminClient.PostAsync($"/api/v1/delivery-orders/{doNo}/approve2", null);
        Assert.Equal(HttpStatusCode.Conflict, blockedDoAppr2.StatusCode);
        var blockedErr = await blockedDoAppr2.Content.ReadAsStringAsync();
        Assert.Contains("CarDeliveryOrderApprove_NotEnoughPayment", blockedErr);

        // 6. Create & Confirm 100% Payment -> Car_Car.PaymentStatus becomes F -> DO Approve2 succeeds!
        var createPmtRes = await dealerClient.PostAsJsonAsync("/api/v1/pmt-payments", new
        {
            paymentNo = pmtNo,
            dealerCode = "DL001",
            paymentType = PmtPaymentConst.PaymentType.Payment,
            totalAmount = unitPrice,
            bankCodeSend = "VCB",
            bankCodeReceive = "VCB",
            bankAccountReceive = "0011001234567",
            funds = PmtPaymentConst.Funds.Self,
            details = new[] { new { carId, amount = unitPrice } }
        });
        Assert.Equal(HttpStatusCode.Created, createPmtRes.StatusCode);

        var pmtApprRes = await adminClient.PostAsJsonAsync($"/api/v1/pmt-payments/{pmtNo}/approve", new
        {
            accountingRecordNo = $"KT-{suffix}",
            paymentEndDate = DateTime.Today,
            tcf_RemarkTranfer = "TT đủ 100% E2E",
            remark = "Duyệt phiếu thu E2E"
        });
        Assert.Equal(HttpStatusCode.OK, pmtApprRes.StatusCode);

        var pmtConfirmRes = await adminClient.PostAsJsonAsync($"/api/v1/pmt-payments/{pmtNo}/confirm", new
        {
            accountingRecordNo = $"KT-{suffix}",
            paymentEndDate = DateTime.Today
        });
        Assert.Equal(HttpStatusCode.OK, pmtConfirmRes.StatusCode);

        // Now DO Approve2 passes Payment Gate -> A2, creates Sto_StorageTransaction OUT, moves Car_VIN storage to DL-DL001
        var doAppr2Res = await adminClient.PostAsync($"/api/v1/delivery-orders/{doNo}/approve2", null);
        Assert.Equal(HttpStatusCode.OK, doAppr2Res.StatusCode);
        Assert.Equal("A2", (await doAppr2Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("deliveryOrderStatus").GetString());

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var vinAfter = await db.CarVins.AsNoTracking().FirstAsync(v => v.VIN == vinCode);
            Assert.Equal("DL-DL001", vinAfter.StorageCodeCurrent);
            var outTx = await db.StoStorageTransactions.AsNoTracking()
                .FirstOrDefaultAsync(t => t.VIN == vinCode && t.RefNo == doNo && t.RefType == StoStorageTransactionConst.RefTypeConst.Out);
            Assert.NotNull(outTx);
            Assert.Equal("KHO-NB", outTx!.StorageCode);
            Assert.Equal("DL-DL001", outTx.StorageCodeTo);
        }

        // 7. Approval Matrix workflow for LXX document (walk all required approval levels)
        var amCreateRes = await adminClient.PostAsJsonAsync("/api/v1/approval-matrix/requests", new
        {
            docType = "LXX",
            docNo = doNo,
            title = $"Phê duyệt xuất kho LXX {doNo}",
            summary = "E2E approval matrix check",
            amount = unitPrice,
            requesterName = "Sales E2E",
            requesterDept = "Kinh doanh"
        });
        Assert.Equal(HttpStatusCode.OK, amCreateRes.StatusCode);
        var amItem = (await amCreateRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        var amReqId = amItem.GetProperty("id").GetInt64();
        var totalLevels = amItem.GetProperty("totalLevels").GetInt32();
        JsonElement lastAmItem = amItem;
        for (var lvl = 1; lvl <= totalLevels; lvl++)
        {
            var amDecideRes = await adminClient.PostAsJsonAsync($"/api/v1/approval-matrix/requests/{amReqId}/decide", new
            {
                action = "approve",
                comment = $"Phê duyệt E2E cấp {lvl}"
            });
            Assert.Equal(HttpStatusCode.OK, amDecideRes.StatusCode);
            lastAmItem = (await amDecideRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        }
        Assert.Equal("Approved", lastAmItem.GetProperty("status").GetString());

        // 8. Retail Order Confirm -> Stock Balance Deduction -> Deliver & Payment + VAT HTC Invoice Issue
        var stockBefore = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/stock");
        var firstStock = stockBefore.EnumerateArray().First();
        var prodId = firstStock.GetProperty("productId").GetInt32();
        var qtyBefore = firstStock.GetProperty("quantity").GetInt32();
        Assert.True(qtyBefore >= 2);

        var custRes = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/customers");
        var custId = custRes.EnumerateArray().First().GetProperty("id").GetInt32();

        var createOrdRes = await adminClient.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = custId,
            orderDate = DateTime.Today,
            lines = new[] { new { productId = prodId, quantity = 2, unitPrice = 855_000_000m } }
        });
        Assert.Equal(HttpStatusCode.OK, createOrdRes.StatusCode);
        var ordId = (await createOrdRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await adminClient.PostAsync($"/api/v1/orders/{ordId}/confirm", null)).StatusCode);

        var stockAfter = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/stock");
        var qtyAfter = stockAfter.EnumerateArray().First(x => x.GetProperty("productId").GetInt32() == prodId).GetProperty("quantity").GetInt32();
        Assert.Equal(qtyBefore - 2, qtyAfter);

        Assert.Equal(HttpStatusCode.OK, (await adminClient.PostAsync($"/api/v1/orders/{ordId}/deliver", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.PostAsJsonAsync($"/api/v1/orders/{ordId}/payment", new { amount = 1_710_000_000m })).StatusCode);

        var createInvRes = await adminClient.PostAsJsonAsync("/api/v1/vat-htc-invoices", new
        {
            htcInvoiceCode = invCode,
            dealerCode = "DL001",
            invoiceIDType = "HTC",
            buyer_Name = "Hyundai Giải Phóng",
            buyer_Tax = "0101234567",
            flagNotCheckDocReq = "1",
            details = new[]
            {
                new { vin = vinCode, htcUnitPrice = unitPrice, htcvat = 10m, modelCode = "NX4E-CKD", specCode = "NX4E-PRE-01", oSO_SOCode = sorCode }
            }
        });
        Assert.Equal(HttpStatusCode.Created, createInvRes.StatusCode);

        var issueInvRes = await adminClient.PostAsJsonAsync($"/api/v1/vat-htc-invoices/{invCode}/issue", new
        {
            htcInvoiceNo = $"000{suffix}",
            htcInvoiceDate = DateTime.Today,
            oS_HDDT_InvoiceCode = $"TT78-{suffix}"
        });
        Assert.Equal(HttpStatusCode.OK, issueInvRes.StatusCode);
        Assert.Equal("F", (await issueInvRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("vatHTCStatus").GetString());

        // 9. Export PK (XLSX) and %PDF- (PDF) magic bytes verification
        var sorXlsx = await adminClient.GetAsync("/api/v1/sales-orders/export");
        Assert.Equal(HttpStatusCode.OK, sorXlsx.StatusCode);
        var sorXlsxBytes = await sorXlsx.Content.ReadAsByteArrayAsync();
        Assert.True(sorXlsxBytes.Length > 500);
        Assert.Equal((byte)'P', sorXlsxBytes[0]);
        Assert.Equal((byte)'K', sorXlsxBytes[1]);

        var doPdf = await adminClient.GetAsync($"/api/v1/delivery-orders/{doNo}/pdf");
        Assert.Equal(HttpStatusCode.OK, doPdf.StatusCode);
        var doPdfBytes = await doPdf.Content.ReadAsByteArrayAsync();
        Assert.True(doPdfBytes.Length > 500);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(doPdfBytes, 0, 5));

        var sumXlsx = await adminClient.GetAsync("/api/v1/export/dms-summary.xlsx");
        Assert.Equal(HttpStatusCode.OK, sumXlsx.StatusCode);
        var sumXlsxBytes = await sumXlsx.Content.ReadAsByteArrayAsync();
        Assert.Equal((byte)'P', sumXlsxBytes[0]);
        Assert.Equal((byte)'K', sumXlsxBytes[1]);

        var sumPdf = await adminClient.GetAsync("/api/v1/export/dms-summary.pdf");
        Assert.Equal(HttpStatusCode.OK, sumPdf.StatusCode);
        var sumPdfBytes = await sumPdf.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(sumPdfBytes, 0, 5));
    }

    [Fact]
    public async Task DealerScopeIsolation_BlocksCrossDealerCarMutation_HqOnlyApprovals_AndCrossOrgReads()
    {
        using var dealerClient = await CreateLoggedInClientAsync("dealer@minidms.com", "Dealer@123");
        using var adminClient = await CreateLoggedInClientAsync("admin@minidms.com", "Admin@123");

        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var carId = $"CAR-ISO-{suffix}";
        var vinCode = $"RLUISO2026{suffix}";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (!await db.MstDealers.AnyAsync(d => d.DealerCode == "DL001"))
                db.MstDealers.Add(new MstDealer { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", FlagActive = "1" });
            if (!await db.MstDealers.AnyAsync(d => d.DealerCode == "DL002"))
                db.MstDealers.Add(new MstDealer { DealerCode = "DL002", DealerName = "Hyundai Phạm Văn Đồng", FlagActive = "1" });

            db.CarVins.Add(new CarVin
            {
                VIN = vinCode,
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ColorCode = "W3H",
                EngineNo = $"ENG-ISO-{suffix}",
                StorageCodeInit = "KHO-NB",
                StorageCodeCurrent = "KHO-NB",
                CQStartDate = DateTime.Today.AddDays(-2),
                DocumentsStatus = "A",
                FlagisHTC = "1"
            });
            db.CarCars.Add(new CarCar
            {
                CarId = carId,
                DealerCode = "DL001",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ColorCode = "W3H",
                VIN = vinCode,
                AssemblyStatus = "CKD",
                UnitPriceInit = 855_000_000m,
                UnitPriceActual = 855_000_000m,
                PaymentStatus = "F",
                DeliveryStatus = "P",
                FlagActive = "1"
            });
            await db.SaveChangesAsync();
        }

        // 1. Cross-dealer DO attempt (DL002 trying to dispatch DL001's car) -> rejected with CarDealerAccessDeny
        var crossDoRes = await adminClient.PostAsJsonAsync("/api/v1/delivery-orders", new
        {
            deliveryOrderNo = $"2612ISO{suffix}",
            dealerCode = "DL002",
            details = new[] { new { carId } }
        });
        Assert.Equal(HttpStatusCode.BadRequest, crossDoRes.StatusCode);
        Assert.Contains("CommonAppData_CarDealerAccessDeny", await crossDoRes.Content.ReadAsStringAsync());

        // 2. Cross-dealer Retail Deal attempt (DL002 trying to sell DL001's car) -> 409 CarDealerAccessDeny
        var crossDealRes = await adminClient.PostAsJsonAsync("/api/v1/dls-deals", new
        {
            dealerCode = "DL002",
            salesType = "BL01",
            dealDate = DateTime.Today,
            buyerName = "Khách Test Scope",
            reasonNotPDI = "Xe test scope",
            details = new[] { new { carId, ctrCarId = carId, price = 860_000_000m } }
        });
        Assert.Equal(HttpStatusCode.Conflict, crossDealRes.StatusCode);
        Assert.Contains("CarDealerAccessDeny", await crossDealRes.Content.ReadAsStringAsync());

        // 3. Role boundary: Dealer cannot call HQ-only approval endpoints -> 403 Forbidden
        Assert.Equal(HttpStatusCode.Forbidden,
            (await dealerClient.PostAsync($"/api/v1/delivery-orders/2612ANY/approve1", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await dealerClient.PostAsync($"/api/v1/delivery-orders/2612ANY/approve2", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await dealerClient.PostAsJsonAsync($"/api/v1/pmt-payments/2612ANY/approve", new { })).StatusCode);

        // Vai đại lý không được tự sửa tài khoản và nhóm quyền.
        Assert.Equal(HttpStatusCode.Forbidden,
            (await dealerClient.PutAsJsonAsync("/api/v1/sys-users/admin", new { flagSysAdmin = "1" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await dealerClient.PostAsJsonAsync("/api/v1/map-sg-sus/save", new { groupCode = "ADMIN" })).StatusCode);

        // 4. Multi-tenant OrgId isolation on DbContext query filter
        using (var scope = _factory.Services.CreateScope())
        {
            var tenant = scope.ServiceProvider.GetRequiredService<ITenantContext>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            tenant.OrgId = TenantContext.DefaultOrgId;
            Assert.NotNull(await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId));

            tenant.OrgId = Guid.NewGuid();
            Assert.Null(await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId));
        }
    }
}
