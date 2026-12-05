using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 18 Turbo-A (27 controller danh mục Mst*):
/// Phủ 27/27: Create + Get + Search LIKE (escape %/_) + Partial PUT anti-wipe + Delete + Negative 400/404/409.
/// </summary>
public class Wave18Tests
{
    private static (SqliteConnection Conn, AppDbContext Db) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org
        {
            Id = TenantContext.DefaultOrgId,
            Name = "Hyundai Thành Công",
            ApiKey = TenantContext.DefaultApiKey
        });
        db.SaveChanges();
        return (conn, db);
    }

    // 1..6: MstMapVINSupplyDistributionSum, MstMarriage, MstMinInventory, MstMngRateTonKhoBanHang, MstOrgCKS, MstParamPDI
    [Fact]
    public async Task Group1_MapVinSum_Marriage_MinInv_MngRate_OrgCKS_ParamPDI_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var mvSvc = new MstMapVINSupplyDistributionSumService(db);
        var mrSvc = new MstMarriageService(db);
        var miSvc = new MstMinInventoryService(db);
        var rtSvc = new MstMngRateTonKhoBanHangService(db);
        var ckSvc = new MstOrgCKSService(db);
        var pdSvc = new MstParamPDIService(db);

        // 1. MstMapVINSupplyDistributionSum
        await Assert.ThrowsAsync<CarDomainException>(() => mvSvc.CreateAsync(new MstMapVINSupplyDistributionSumCreateReq { SPDBSCode = "", SPDBSName = "X" }, "u1"));
        var mv1 = await mvSvc.CreateAsync(new MstMapVINSupplyDistributionSumCreateReq { SPDBSCode = "SUM%1", SPDBSName = "Nhóm 1" }, "u1");
        await mvSvc.CreateAsync(new MstMapVINSupplyDistributionSumCreateReq { SPDBSCode = "SUMX1", SPDBSName = "Nhóm X" }, "u1");
        Assert.Single((await mvSvc.SearchAsync(new MstMapVINSupplyDistributionSumFilter { KeyWord = "SUM%1" })).Items);
        Assert.Equal(mv1.Id, (await mvSvc.GetByCodeAsync("SUM%1"))!.Id);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mvSvc.CreateAsync(new MstMapVINSupplyDistributionSumCreateReq { SPDBSCode = "SUM%1", SPDBSName = "Dup" }, "u1"))).StatusCode);
        var mvUpd = await mvSvc.UpdateAsync("SUM%1", new MstMapVINSupplyDistributionSumUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Nhóm 1", mvUpd.SPDBSName);
        Assert.Equal("0", mvUpd.FlagActive);
        await mvSvc.DeleteAsync("SUM%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mvSvc.DeleteAsync("SUM%1"))).StatusCode);

        // 2. MstMarriage
        await Assert.ThrowsAsync<CarDomainException>(() => mrSvc.CreateAsync(new MstMarriageCreateReq { MarriageCode = "", Description = "X" }, "u1"));
        await mrSvc.CreateAsync(new MstMarriageCreateReq { MarriageCode = "MR_1", Description = "Độc thân" }, "u1");
        await mrSvc.CreateAsync(new MstMarriageCreateReq { MarriageCode = "MRX1", Description = "Khác" }, "u1");
        Assert.Single((await mrSvc.SearchAsync(new MstMarriageFilter { KeyWord = "MR_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mrSvc.CreateAsync(new MstMarriageCreateReq { MarriageCode = "MR_1", Description = "Dup" }, "u1"))).StatusCode);
        var mrUpd = await mrSvc.UpdateAsync("MR_1", new MstMarriageUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Độc thân", mrUpd.Description);
        await mrSvc.DeleteAsync("MR_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mrSvc.DeleteAsync("MR_1"))).StatusCode);

        // 3. MstMinInventory
        await Assert.ThrowsAsync<CarDomainException>(() => miSvc.CreateAsync(new MstMinInventoryCreateReq { ModelCode = "M1", SpecCode = "S1", QtyInv = -1 }, "u1"));
        await miSvc.CreateAsync(new MstMinInventoryCreateReq { ModelCode = "M%1", SpecCode = "S1", ModelName = "Accent", QtyInv = 10 }, "u1");
        await miSvc.CreateAsync(new MstMinInventoryCreateReq { ModelCode = "MX1", SpecCode = "S1", QtyInv = 5 }, "u1");
        Assert.Single((await miSvc.SearchAsync(new MstMinInventoryFilter { KeyWord = "M%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => miSvc.CreateAsync(new MstMinInventoryCreateReq { ModelCode = "M%1", SpecCode = "S1", QtyInv = 1 }, "u1"))).StatusCode);
        var miUpd = await miSvc.UpdateAsync("M%1", "S1", new MstMinInventoryUpdateReq { QtyInv = 25 }, "u2");
        Assert.Equal("Accent", miUpd.ModelName);
        Assert.Equal(25m, miUpd.QtyInv);
        await miSvc.DeleteAsync("M%1", "S1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => miSvc.DeleteAsync("M%1", "S1"))).StatusCode);

        // 4. MstMngRateTonKhoBanHang
        await Assert.ThrowsAsync<CarDomainException>(() => rtSvc.CreateAsync(new MstMngRateTonKhoBanHangCreateReq { DealerCode = "D1", ModelCode = "M1", NguongBH = -5 }, "u1"));
        await rtSvc.CreateAsync(new MstMngRateTonKhoBanHangCreateReq { DealerCode = "D%1", ModelCode = "M1", NguongBH = 12, Remark = "R1" }, "u1");
        await rtSvc.CreateAsync(new MstMngRateTonKhoBanHangCreateReq { DealerCode = "DX1", ModelCode = "M1", NguongBH = 6 }, "u1");
        Assert.Single((await rtSvc.SearchAsync(new MstMngRateTonKhoBanHangFilter { KeyWord = "D%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => rtSvc.CreateAsync(new MstMngRateTonKhoBanHangCreateReq { DealerCode = "D%1", ModelCode = "M1", NguongBH = 1 }, "u1"))).StatusCode);
        var rtUpd = await rtSvc.UpdateAsync("D%1", "M1", new MstMngRateTonKhoBanHangUpdateReq { NguongBH = 30 }, "u2");
        Assert.Equal("R1", rtUpd.Remark);
        await rtSvc.DeleteAsync("D%1", "M1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => rtSvc.DeleteAsync("D%1", "M1"))).StatusCode);

        // 5. MstOrgCKS (+ regex OrgCKSNumber + Force FlagActive="0" + Update guard FlagActive=="0" + Tx Approve/Cancel)
        await Assert.ThrowsAsync<CarDomainException>(() => ckSvc.CreateAsync(new MstOrgCKSCreateReq { DealerCode = "D1", OrgCKSNumber = "C1", OrgCKSOrg = "VNPT", EffDTimeStart = "2026-12-31", EffDTimeEnd = "2026-01-01", Subject = "CN=Test" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => ckSvc.CreateAsync(new MstOrgCKSCreateReq { DealerCode = "D1", OrgCKSNumber = "CKS%BAD", OrgCKSOrg = "VNPT", EffDTimeStart = "2026-01-01", EffDTimeEnd = "2027-01-01", Subject = "CN=Test" }, "u1"));
        await ckSvc.CreateAsync(new MstOrgCKSCreateReq { DealerCode = "D1", OrgCKSNumber = "CKS-101", OrgCKSOrg = "VNPT", EffDTimeStart = "2026-01-01", EffDTimeEnd = "2027-01-01", Subject = "CN=DL01", MST = "010123", FlagActive = "1" }, "u1");
        await ckSvc.CreateAsync(new MstOrgCKSCreateReq { DealerCode = "D1", OrgCKSNumber = "CKSX1", OrgCKSOrg = "BKAV", EffDTimeStart = "2026-01-01", EffDTimeEnd = "2027-01-01", Subject = "CN=DL02" }, "u1");
        Assert.Single((await ckSvc.SearchAsync(new MstOrgCKSFilter { KeyWord = "CKS-101" })).Items);
        Assert.Equal("0", (await ckSvc.GetByCodeAsync("D1", "CKS-101"))!.FlagActive);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ckSvc.CreateAsync(new MstOrgCKSCreateReq { DealerCode = "D1", OrgCKSNumber = "CKS-101", OrgCKSOrg = "VNPT", EffDTimeStart = "2026-01-01", EffDTimeEnd = "2027-01-01", Subject = "CN=DL01" }, "u1"))).StatusCode);
        var ckApp = await ckSvc.ApproveAsync("D1", "CKS-101", "u2");
        Assert.Equal("1", ckApp.FlagActive);
        await Assert.ThrowsAsync<CarDomainException>(() => ckSvc.UpdateAsync("D1", "CKS-101", new MstOrgCKSUpdateReq { OrgCKSOrg = "DeniedWhileActive" }, "u2"));
        var ckCan = await ckSvc.CancelAsync("D1", "CKS-101", "u2");
        Assert.Equal("0", ckCan.FlagActive);
        var ckUpd = await ckSvc.UpdateAsync("D1", "CKS-101", new MstOrgCKSUpdateReq { OrgCKSOrg = "Viettel-CA", FlagActive = "1" }, "u2");
        Assert.Equal("010123", ckUpd.MST);
        Assert.Equal("0", ckUpd.FlagActive);
        await ckSvc.DeleteAsync("D1", "CKS-101");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ckSvc.DeleteAsync("D1", "CKS-101"))).StatusCode);

        // 6. MstParamPDI
        await Assert.ThrowsAsync<CarDomainException>(() => pdSvc.CreateAsync(new MstParamPDICreateReq { ParamCode = "P1", ParamValue = "abc" }, "u1"));
        await pdSvc.CreateAsync(new MstParamPDICreateReq { ParamCode = "PDI_1", ParamValue = "7" }, "u1");
        await pdSvc.CreateAsync(new MstParamPDICreateReq { ParamCode = "PDIX1", ParamValue = "10" }, "u1");
        Assert.Single((await pdSvc.SearchAsync(new MstParamPDIFilter { KeyWord = "PDI_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => pdSvc.CreateAsync(new MstParamPDICreateReq { ParamCode = "PDI_1", ParamValue = "5" }, "u1"))).StatusCode);
        var pdUpd = await pdSvc.UpdateAsync("PDI_1", new MstParamPDIUpdateReq { ParamValue = "14" }, "u2");
        Assert.Equal("14", pdUpd.ParamValue);
        var pdSaved = await pdSvc.SaveParamValueAsync("21", "u3");
        Assert.Equal("21", pdSaved.ParamValue);
        await pdSvc.DeleteAsync("PDI_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => pdSvc.DeleteAsync("PDI_1"))).StatusCode);
    }

    // 7..13: MstPart, MstPaymentTerm (+ Details/Dealers), MstPaymentType, MstPlant, MstPointRegis, MstPort, MstPortType
    [Fact]
    public async Task Group2_Part_PaymentTerm_PaymentType_Plant_PointRegis_Port_PortType_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var ptSvc = new MstPartService(db);
        var tmSvc = new MstPaymentTermService(db);
        var pySvc = new MstPaymentTypeService(db);
        var plSvc = new MstPlantService(db);
        var prSvc = new MstPointRegisService(db);
        var poSvc = new MstPortService(db);
        var ptySvc = new MstPortTypeService(db);

        // 7. MstPart
        await Assert.ThrowsAsync<CarDomainException>(() => ptSvc.CreateAsync(new MstPartCreateReq { PartCode = "", PartName = "X" }, "u1"));
        await ptSvc.CreateAsync(new MstPartCreateReq { PartCode = "PT%1", PartName = "Lọc nhớt", PartUnitCodeStd = "CAI" }, "u1");
        await ptSvc.CreateAsync(new MstPartCreateReq { PartCode = "PTX1", PartName = "Khác" }, "u1");
        Assert.Single((await ptSvc.SearchAsync(new MstPartFilter { KeyWord = "PT%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ptSvc.CreateAsync(new MstPartCreateReq { PartCode = "PT%1", PartName = "Dup" }, "u1"))).StatusCode);
        var ptUpd = await ptSvc.UpdateAsync("PT%1", new MstPartUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("CAI", ptUpd.PartUnitCodeStd);
        await ptSvc.DeleteAsync("PT%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ptSvc.DeleteAsync("PT%1"))).StatusCode);

        // 8. MstPaymentTerm (+ Details + Dealers + TableBlank/SpecOverlap guards + Seq + Tx)
        await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.CreateAsync(new MstPaymentTermCreateReq { PMTermNo = "T1", EffectiveDateFrom = "2026-12-01", EffectiveDateTo = "2026-01-01" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.CreateAsync(new MstPaymentTermCreateReq { PMTermNo = "T-BLANK", EffectiveDateFrom = "2026-01-01", EffectiveDateTo = "2026-12-31" }, "u1"));
        var seq = await tmSvc.GetSeqForPMTermNoAsync();
        Assert.StartsWith("PT-", seq);
        await tmSvc.CreateAsync(new MstPaymentTermCreateReq
        {
            PMTermNo = "PT%1", EffectiveDateFrom = "2026-01-01", EffectiveDateTo = "2026-12-31",
            DepositPercent = 10, GuaranteePercent = 90, DutyCompletePercent = 100,
            Details = [new MstPaymentTermDetailInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", FlagDepositPmt = "1" }],
            Dealers = [new MstPaymentTermDealerInput { DealerCode = "DL001" }]
        }, "u1");
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.CreateAsync(new MstPaymentTermCreateReq
        {
            PMTermNo = "PT-OVERLAP", EffectiveDateFrom = "2026-06-01", EffectiveDateTo = "2026-09-30",
            Details = [new MstPaymentTermDetailInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01" }],
            Dealers = [new MstPaymentTermDealerInput { DealerCode = "DL001" }]
        }, "u1"))).StatusCode);
        await tmSvc.CreateAsync(new MstPaymentTermCreateReq
        {
            PMTermNo = "PTX1", EffectiveDateFrom = "2026-01-01", EffectiveDateTo = "2026-12-31",
            Details = [new MstPaymentTermDetailInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-HIGH-01", FlagDepositPmt = "1" }],
            Dealers = [new MstPaymentTermDealerInput { DealerCode = "DL002" }]
        }, "u1");
        Assert.Single((await tmSvc.SearchAsync(new MstPaymentTermFilter { KeyWord = "PT%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.CreateAsync(new MstPaymentTermCreateReq
        {
            PMTermNo = "PT%1", EffectiveDateFrom = "2026-01-01", EffectiveDateTo = "2026-12-31",
            Details = [new MstPaymentTermDetailInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01" }],
            Dealers = [new MstPaymentTermDealerInput { DealerCode = "DL001" }]
        }, "u1"))).StatusCode);
        var tmUpd = await tmSvc.UpdateAsync("PT%1", new MstPaymentTermUpdateReq { GuaranteeDays = 60 }, "u2");
        Assert.Single(tmUpd.Details);
        Assert.Single(tmUpd.Dealers);
        Assert.Equal(60, tmUpd.GuaranteeDays);
        await tmSvc.DeleteAsync("PT%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.DeleteAsync("PT%1"))).StatusCode);

        // 9. MstPaymentType
        await Assert.ThrowsAsync<CarDomainException>(() => pySvc.CreateAsync(new MstPaymentTypeCreateReq { PaymentType = "", PaymentTypeName = "X" }, "u1"));
        await pySvc.CreateAsync(new MstPaymentTypeCreateReq { PaymentType = "CK_1", PaymentTypeName = "Chuyển khoản" }, "u1");
        await pySvc.CreateAsync(new MstPaymentTypeCreateReq { PaymentType = "CKX1", PaymentTypeName = "Khác" }, "u1");
        Assert.Single((await pySvc.SearchAsync(new MstPaymentTypeFilter { KeyWord = "CK_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => pySvc.CreateAsync(new MstPaymentTypeCreateReq { PaymentType = "CK_1", PaymentTypeName = "Dup" }, "u1"))).StatusCode);
        var pyUpd = await pySvc.UpdateAsync("CK_1", new MstPaymentTypeUpdateReq { PaymentTypeName = "Chuyển khoản NH" }, "u2");
        Assert.Equal("Chuyển khoản NH", pyUpd.PaymentTypeName);
        await pySvc.DeleteAsync("CK_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => pySvc.DeleteAsync("CK_1"))).StatusCode);

        // 10. MstPlant
        await Assert.ThrowsAsync<CarDomainException>(() => plSvc.CreateAsync(new MstPlantCreateReq { PlantCode = "", PlantName = "X" }, "u1"));
        await plSvc.CreateAsync(new MstPlantCreateReq { PlantCode = "PL%1", PlantName = "Nhà máy 1" }, "u1");
        await plSvc.CreateAsync(new MstPlantCreateReq { PlantCode = "PLX1", PlantName = "Nhà máy X" }, "u1");
        Assert.Single((await plSvc.SearchAsync(new MstPlantFilter { KeyWord = "PL%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => plSvc.CreateAsync(new MstPlantCreateReq { PlantCode = "PL%1", PlantName = "Dup" }, "u1"))).StatusCode);
        var plUpd = await plSvc.UpdateAsync("PL%1", new MstPlantUpdateReq { PlantName = "Nhà máy NB" }, "u2");
        Assert.Equal("Nhà máy NB", plUpd.PlantName);
        await plSvc.DeleteAsync("PL%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => plSvc.DeleteAsync("PL%1"))).StatusCode);

        // 11. MstPointRegis
        await Assert.ThrowsAsync<CarDomainException>(() => prSvc.CreateAsync(new MstPointRegisCreateReq { PointRegisCode = "", DealerCode = "D1", PointRegisName = "X" }, "u1"));
        await prSvc.CreateAsync(new MstPointRegisCreateReq { PointRegisCode = "PR%1", DealerCode = "D1", PointRegisName = "Showroom 1", Radius = 250 }, "u1");
        await prSvc.CreateAsync(new MstPointRegisCreateReq { PointRegisCode = "PRX1", DealerCode = "D1", PointRegisName = "Showroom X" }, "u1");
        Assert.Single((await prSvc.SearchAsync(new MstPointRegisFilter { KeyWord = "PR%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => prSvc.CreateAsync(new MstPointRegisCreateReq { PointRegisCode = "PR%1", DealerCode = "D1", PointRegisName = "Dup" }, "u1"))).StatusCode);
        var prUpd = await prSvc.UpdateAsync("PR%1", "D1", new MstPointRegisUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(250m, prUpd.Radius);
        await prSvc.DeleteAsync("PR%1", "D1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => prSvc.DeleteAsync("PR%1", "D1"))).StatusCode);

        // 12. MstPort
        await Assert.ThrowsAsync<CarDomainException>(() => poSvc.CreateAsync(new MstPortCreateReq { PortCode = "P1", PortName = "N", ProvinceCode = "", PortType = "SEA" }, "u1"));
        await poSvc.CreateAsync(new MstPortCreateReq { PortCode = "PO_1", PortName = "Cảng 1", ProvinceCode = "HP", PortType = "SEA", PortAddress = "Đình Vũ" }, "u1");
        await poSvc.CreateAsync(new MstPortCreateReq { PortCode = "POX1", PortName = "Cảng X", ProvinceCode = "HP", PortType = "SEA" }, "u1");
        Assert.Single((await poSvc.SearchAsync(new MstPortFilter { KeyWord = "PO_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => poSvc.CreateAsync(new MstPortCreateReq { PortCode = "PO_1", PortName = "Dup", ProvinceCode = "HP", PortType = "SEA" }, "u1"))).StatusCode);
        var poUpd = await poSvc.UpdateAsync("PO_1", new MstPortUpdateReq { PortName = "Cảng Tân Vũ" }, "u2");
        Assert.Equal("Đình Vũ", poUpd.PortAddress);
        db.CtPackingLists.Add(new CtPackingList { PackingListNo = "PL-INUSE", LCNo = "LC-1", PortCode = "POX1" });
        await db.SaveChangesAsync();
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => poSvc.DeleteAsync("POX1"))).StatusCode);
        await poSvc.DeleteAsync("PO_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => poSvc.DeleteAsync("PO_1"))).StatusCode);

        // 13. MstPortType
        await Assert.ThrowsAsync<CarDomainException>(() => ptySvc.CreateAsync(new MstPortTypeCreateReq { PortType = "", PortTypeName = "X" }, "u1"));
        await ptySvc.CreateAsync(new MstPortTypeCreateReq { PortType = "SEA%1", PortTypeName = "Biển" }, "u1");
        await ptySvc.CreateAsync(new MstPortTypeCreateReq { PortType = "SEAX1", PortTypeName = "Khác" }, "u1");
        Assert.Single((await ptySvc.SearchAsync(new MstPortTypeFilter { KeyWord = "SEA%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ptySvc.CreateAsync(new MstPortTypeCreateReq { PortType = "SEA%1", PortTypeName = "Dup" }, "u1"))).StatusCode);
        var ptyUpd = await ptySvc.UpdateAsync("SEA%1", new MstPortTypeUpdateReq { PortTypeName = "Cảng biển" }, "u2");
        Assert.Equal("Cảng biển", ptyUpd.PortTypeName);
        await ptySvc.DeleteAsync("SEA%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ptySvc.DeleteAsync("SEA%1"))).StatusCode);
    }

    // 14..20: MstPosition, MstQualification, MstQuota, MstRateApprOrderModelMax, MstRegistrationInfo, MstReqInvoiceType, MstSalesManCertificate
    [Fact]
    public async Task Group3_Position_Qual_Quota_RateAppr_RegInfo_ReqInvType_SmCert_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var posSvc = new MstPositionService(db);
        var qulSvc = new MstQualificationService(db);
        var qtSvc = new MstQuotaService(db);
        var raSvc = new MstRateApprOrderModelMaxService(db);
        var riSvc = new MstRegistrationInfoService(db);
        var ritSvc = new MstReqInvoiceTypeService(db);
        var smcSvc = new MstSalesManCertificateService(db);

        // 14. MstPosition
        await Assert.ThrowsAsync<CarDomainException>(() => posSvc.CreateAsync(new MstPositionCreateReq { PositionCode = "", PositionDesc = "X" }, "u1"));
        await posSvc.CreateAsync(new MstPositionCreateReq { PositionCode = "POS%1", PositionDesc = "TVBH" }, "u1");
        await posSvc.CreateAsync(new MstPositionCreateReq { PositionCode = "POSX1", PositionDesc = "TPKD" }, "u1");
        Assert.Single((await posSvc.SearchAsync(new MstPositionFilter { KeyWord = "POS%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => posSvc.CreateAsync(new MstPositionCreateReq { PositionCode = "POS%1", PositionDesc = "Dup" }, "u1"))).StatusCode);
        var posUpd = await posSvc.UpdateAsync("POS%1", new MstPositionUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("TVBH", posUpd.PositionDesc);
        await posSvc.DeleteAsync("POS%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => posSvc.DeleteAsync("POS%1"))).StatusCode);

        // 15. MstQualification
        await Assert.ThrowsAsync<CarDomainException>(() => qulSvc.CreateAsync(new MstQualificationCreateReq { QualificationCode = "", QualificationName = "X" }, "u1"));
        await qulSvc.CreateAsync(new MstQualificationCreateReq { QualificationCode = "QL_1", QualificationName = "Đại học", Remark = "Cử nhân" }, "u1");
        await qulSvc.CreateAsync(new MstQualificationCreateReq { QualificationCode = "QLX1", QualificationName = "Cao đẳng" }, "u1");
        Assert.Single((await qulSvc.SearchAsync(new MstQualificationFilter { KeyWord = "QL_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => qulSvc.CreateAsync(new MstQualificationCreateReq { QualificationCode = "QL_1", QualificationName = "Dup" }, "u1"))).StatusCode);
        var qulUpd = await qulSvc.UpdateAsync("QL_1", new MstQualificationUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Cử nhân", qulUpd.Remark);
        await qulSvc.DeleteAsync("QL_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => qulSvc.DeleteAsync("QL_1"))).StatusCode);

        // 16. MstQuota (+ SpecCondition!=Promotion + DateFrom>SysDate + DateRangeOverlap + MngQuota side-effect)
        var pastFrom = DateTime.UtcNow.AddDays(-10).ToString("yyyy-MM-dd");
        var todayFrom = DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
        var futureFrom = DateTime.UtcNow.AddDays(5).ToString("yyyy-MM-dd");
        var futureTo = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd");
        await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "Q1", DealerCode = "D1", QuotaName = "N", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S1", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = futureFrom, SOApprDateTo = futureTo }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "Q1", DealerCode = "D1", QuotaName = "N", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = pastFrom, SOApprDateTo = futureTo }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "Q1", DealerCode = "D1", QuotaName = "N", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = todayFrom, SOApprDateTo = futureTo }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "Q1", DealerCode = "D1", QuotaName = "N", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 2, QtyPromotion = 1, SOApprDateFrom = futureFrom, SOApprDateTo = futureTo }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "Q1", DealerCode = "D1", QuotaName = "N", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = futureTo, SOApprDateTo = futureFrom }, "u1"));
        await qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "QT%1", DealerCode = "D1", QuotaName = "Nâng cấp", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 2, SOApprDateFrom = futureFrom, SOApprDateTo = futureTo }, "u1");
        Assert.True(await db.MngQuotas.AsNoTracking().AnyAsync(x => x.DealerCode == "D1" && x.SpecCode == "S2"));
        await qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "QTX1", DealerCode = "D2", QuotaName = "Khác", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = futureFrom, SOApprDateTo = futureTo }, "u1");
        Assert.Single((await qtSvc.SearchAsync(new MstQuotaFilter { KeyWord = "QT%1" })).Items);
        Assert.Single((await qtSvc.GetForUpgradeOrderAsync("D1", "M1", "S1")));
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.CreateAsync(new MstQuotaCreateReq { QuotaCode = "QT%1", DealerCode = "D1", QuotaName = "Dup", ModelCondition = "M1", ModelPromotion = "M1", SpecCodeCondition = "S1", SpecCodePromotion = "S2", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = futureFrom, SOApprDateTo = futureTo }, "u1"))).StatusCode);
        var qtUpd = await qtSvc.UpdateAsync("QT%1", "D1", new MstQuotaUpdateReq { QtyPromotion = 5 }, "u2");
        Assert.Equal("Nâng cấp", qtUpd.QuotaName);
        Assert.Equal(5, qtUpd.QtyPromotion);
        await qtSvc.DeleteAsync("QT%1", "D1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => qtSvc.DeleteAsync("QT%1", "D1"))).StatusCode);

        // 17. MstRateApprOrderModelMax
        await Assert.ThrowsAsync<CarDomainException>(() => raSvc.CreateAsync(new MstRateApprOrderModelMaxCreateReq { DealerCode = "D1", ModelCode = "M1", RateApprMax = -1 }, "u1"));
        await raSvc.CreateAsync(new MstRateApprOrderModelMaxCreateReq { DealerCode = "D%1", ModelCode = "M1", RateApprMax = 75, md_DealerName = "GP" }, "u1");
        await raSvc.CreateAsync(new MstRateApprOrderModelMaxCreateReq { DealerCode = "DX1", ModelCode = "M1", RateApprMax = 50 }, "u1");
        Assert.Single((await raSvc.SearchAsync(new MstRateApprOrderModelMaxFilter { KeyWord = "D%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => raSvc.CreateAsync(new MstRateApprOrderModelMaxCreateReq { DealerCode = "D%1", ModelCode = "M1", RateApprMax = 10 }, "u1"))).StatusCode);
        var raUpd = await raSvc.UpdateAsync("D%1", "M1", new MstRateApprOrderModelMaxUpdateReq { RateApprMax = 85 }, "u2");
        Assert.Equal("GP", raUpd.md_DealerName);
        await raSvc.DeleteAsync("D%1", "M1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => raSvc.DeleteAsync("D%1", "M1"))).StatusCode);

        // 18. MstRegistrationInfo
        await Assert.ThrowsAsync<CarDomainException>(() => riSvc.CreateAsync(new MstRegistrationInfoCreateReq { RegistYear = "2026", ProvinceCode = "HN", Qty = -1, RegistPercent = 10, TotalAmount = 100 }, "u1"));
        await riSvc.CreateAsync(new MstRegistrationInfoCreateReq { RegistYear = "2026", ProvinceCode = "HN_1", ProvinceName = "Hà Nội", Qty = 100, RegistPercent = 20, TotalAmount = 500 }, "u1");
        await riSvc.CreateAsync(new MstRegistrationInfoCreateReq { RegistYear = "2026", ProvinceCode = "HNX1", Qty = 50, RegistPercent = 10, TotalAmount = 500 }, "u1");
        Assert.Single((await riSvc.SearchAsync(new MstRegistrationInfoFilter { KeyWord = "HN_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => riSvc.CreateAsync(new MstRegistrationInfoCreateReq { RegistYear = "2026", ProvinceCode = "HN_1", Qty = 1, RegistPercent = 1, TotalAmount = 1 }, "u1"))).StatusCode);
        var riUpd = await riSvc.UpdateAsync("2026", "HN_1", new MstRegistrationInfoUpdateReq { Qty = 150 }, "u2");
        Assert.Equal("Hà Nội", riUpd.ProvinceName);
        await riSvc.DeleteAsync("2026", "HN_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => riSvc.DeleteAsync("2026", "HN_1"))).StatusCode);

        // 19. MstReqInvoiceType
        await Assert.ThrowsAsync<CarDomainException>(() => ritSvc.CreateAsync(new MstReqInvoiceTypeCreateReq { ReqInvoiceType = "", ReqInvoiceTypeName = "X" }, "u1"));
        await ritSvc.CreateAsync(new MstReqInvoiceTypeCreateReq { ReqInvoiceType = "INV%1", ReqInvoiceTypeName = "Hóa đơn gốc", Remark = "Gốc" }, "u1");
        await ritSvc.CreateAsync(new MstReqInvoiceTypeCreateReq { ReqInvoiceType = "INVX1", ReqInvoiceTypeName = "Khác" }, "u1");
        Assert.Single((await ritSvc.SearchAsync(new MstReqInvoiceTypeFilter { KeyWord = "INV%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ritSvc.CreateAsync(new MstReqInvoiceTypeCreateReq { ReqInvoiceType = "INV%1", ReqInvoiceTypeName = "Dup" }, "u1"))).StatusCode);
        var ritUpd = await ritSvc.UpdateAsync("INV%1", new MstReqInvoiceTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Gốc", ritUpd.Remark);
        await ritSvc.DeleteAsync("INV%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ritSvc.DeleteAsync("INV%1"))).StatusCode);

        // 20. MstSalesManCertificate (EffStart < EffEnd guard + standalone without MstSalesMan)
        await Assert.ThrowsAsync<CarDomainException>(() => smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCode = "SM1", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "C1", EffStartCertificate = new DateTime(2026, 12, 1), EffEndCertificate = new DateTime(2026, 1, 1) }, "u1"));
        await smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCerNo = "SMC%1", SMCode = "SM1", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT1", CertificateName = "TVBH Chuẩn", EffStartCertificate = new DateTime(2026, 1, 1), EffEndCertificate = new DateTime(2027, 1, 1) }, "u1");
        await smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCerNo = "SMCX1", SMCode = "SM2", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT1", EffStartCertificate = new DateTime(2026, 1, 1) }, "u1");
        Assert.Single((await smcSvc.SearchAsync(new MstSalesManCertificateFilter { KeyWord = "SMC%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCerNo = "SMC%1", SMCode = "SM1", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT1", EffStartCertificate = new DateTime(2026, 1, 1) }, "u1"))).StatusCode);
        var smcUpd = await smcSvc.UpdateAsync("SMC%1", new MstSalesManCertificateUpdateReq { Remark = "Gia hạn" }, "u2");
        Assert.Equal("TVBH Chuẩn", smcUpd.CertificateName);
        await smcSvc.DeleteAsync("SMC%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => smcSvc.DeleteAsync("SMC%1"))).StatusCode);
    }

    // 21..27: MstSalesManType, MstSalesManTypeCertificate, MstSalesOrderType, MstSalesPolicy, MstSettingRunJob, MstSourceInvoice, MstStorage
    [Fact]
    public async Task Group4_SmType_SmTypeCert_SoType_SalesPolicy_Job_SourceInv_Storage_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var smtSvc = new MstSalesManTypeService(db);
        var smtcSvc = new MstSalesManTypeCertificateService(db);
        var sotSvc = new MstSalesOrderTypeService(db);
        var spSvc = new MstSalesPolicyService(db);
        var jobSvc = new MstSettingRunJobService(db);
        var srcSvc = new MstSourceInvoiceService(db);
        var stoSvc = new MstStorageService(db);

        // 21. MstSalesManType
        await Assert.ThrowsAsync<CarDomainException>(() => smtSvc.CreateAsync(new MstSalesManTypeCreateReq { DepartmentCode = "", SMType = "T1", SMTypeName = "N" }, "u1"));
        await smtSvc.CreateAsync(new MstSalesManTypeCreateReq { DepartmentCode = "DEPT%1", SMType = "TVBH", SMTypeName = "Tư vấn BH", FlagEmail = "1" }, "u1");
        await smtSvc.CreateAsync(new MstSalesManTypeCreateReq { DepartmentCode = "DEPTX1", SMType = "TVBH", SMTypeName = "Khác" }, "u1");
        Assert.Single((await smtSvc.SearchAsync(new MstSalesManTypeFilter { KeyWord = "DEPT%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => smtSvc.CreateAsync(new MstSalesManTypeCreateReq { DepartmentCode = "DEPT%1", SMType = "TVBH", SMTypeName = "Dup" }, "u1"))).StatusCode);
        var smtUpd = await smtSvc.UpdateAsync("DEPT%1", "TVBH", new MstSalesManTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("1", smtUpd.FlagEmail);
        await smtSvc.DeleteAsync("DEPT%1", "TVBH");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => smtSvc.DeleteAsync("DEPT%1", "TVBH"))).StatusCode);

        // 22. MstSalesManTypeCertificate
        await Assert.ThrowsAsync<CarDomainException>(() => smtcSvc.CreateAsync(new MstSalesManTypeCertificateCreateReq { DepartmentCode = "D1", SMType = "", CertificateCode = "C1", CertificateName = "N" }, "u1"));
        await smtcSvc.CreateAsync(new MstSalesManTypeCertificateCreateReq { DepartmentCode = "D1", SMType = "TVBH", CertificateCode = "CC_1", CertificateName = "Chứng chỉ 1" }, "u1");
        await smtcSvc.CreateAsync(new MstSalesManTypeCertificateCreateReq { DepartmentCode = "D1", SMType = "TVBH", CertificateCode = "CCX1", CertificateName = "Chứng chỉ X" }, "u1");
        Assert.Single((await smtcSvc.SearchAsync(new MstSalesManTypeCertificateFilter { KeyWord = "CC_1" })).Items);
        Assert.Equal(2, (await smtcSvc.GetActiveByDepartmentCodeSMTypeAsync("D1", "TVBH")).Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => smtcSvc.CreateAsync(new MstSalesManTypeCertificateCreateReq { DepartmentCode = "D1", SMType = "TVBH", CertificateCode = "CC_1", CertificateName = "Dup" }, "u1"))).StatusCode);
        var smtcUpd = await smtcSvc.UpdateAsync("D1", "TVBH", "CC_1", new MstSalesManTypeCertificateUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Chứng chỉ 1", smtcUpd.CertificateName);
        await smtcSvc.DeleteAsync("D1", "TVBH", "CC_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => smtcSvc.DeleteAsync("D1", "TVBH", "CC_1"))).StatusCode);

        // 23. MstSalesOrderType
        await Assert.ThrowsAsync<CarDomainException>(() => sotSvc.CreateAsync(new MstSalesOrderTypeCreateReq { SOType = "", SOTypeName = "X" }, "u1"));
        await sotSvc.CreateAsync(new MstSalesOrderTypeCreateReq { SOType = "SO%1", SOTypeName = "Đơn chuẩn" }, "u1");
        await sotSvc.CreateAsync(new MstSalesOrderTypeCreateReq { SOType = "SOX1", SOTypeName = "Đơn X" }, "u1");
        Assert.Single((await sotSvc.SearchAsync(new MstSalesOrderTypeFilter { KeyWord = "SO%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => sotSvc.CreateAsync(new MstSalesOrderTypeCreateReq { SOType = "SO%1", SOTypeName = "Dup" }, "u1"))).StatusCode);
        var sotUpd = await sotSvc.UpdateAsync("SO%1", new MstSalesOrderTypeUpdateReq { SOTypeName = "Đơn thường" }, "u2");
        Assert.Equal("Đơn thường", sotUpd.SOTypeName);
        await sotSvc.DeleteAsync("SO%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => sotSvc.DeleteAsync("SO%1"))).StatusCode);

        // 24. MstSalesPolicy (+ GetListSPCodeAsync)
        await Assert.ThrowsAsync<CarDomainException>(() => spSvc.CreateAsync(new MstSalesPolicyCreateReq { SPCode = "", SPName = "X" }, "u1"));
        await spSvc.CreateAsync(new MstSalesPolicyCreateReq { SPCode = "CSC", SPName = "Chính sách chung", SOP_P01 = "10", SOP_P02 = "90" }, "u1");
        await spSvc.CreateAsync(new MstSalesPolicyCreateReq { SPCode = "SP%1", SPName = "Chính sách riêng" }, "u1");
        Assert.Single((await spSvc.SearchAsync(new MstSalesPolicyFilter { KeyWord = "SP%1" })).Items);
        Assert.Single(await spSvc.GetListSPCodeAsync());
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => spSvc.CreateAsync(new MstSalesPolicyCreateReq { SPCode = "CSC", SPName = "Dup" }, "u1"))).StatusCode);
        var spUpd = await spSvc.UpdateAsync("CSC", new MstSalesPolicyUpdateReq { SOP_P03 = "20" }, "u2");
        Assert.Equal("10", spUpd.SOP_P01);
        Assert.Equal("20", spUpd.SOP_P03);
        await spSvc.DeleteAsync("SP%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => spSvc.DeleteAsync("SP%1"))).StatusCode);

        // 25. MstSettingRunJob
        await Assert.ThrowsAsync<CarDomainException>(() => jobSvc.CreateAsync(new MstSettingRunJobCreateReq { JobCode = "J1", JobName = "X", FlagActive = "9" }, "u1"));
        await jobSvc.CreateAsync(new MstSettingRunJobCreateReq { JobCode = "JOB_1", JobName = "Job tự động 1" }, "u1");
        await jobSvc.CreateAsync(new MstSettingRunJobCreateReq { JobCode = "JOBX1", JobName = "Job X" }, "u1");
        Assert.Single((await jobSvc.SearchAsync(new MstSettingRunJobFilter { KeyWord = "JOB_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => jobSvc.CreateAsync(new MstSettingRunJobCreateReq { JobCode = "JOB_1", JobName = "Dup" }, "u1"))).StatusCode);
        var jobSaved = await jobSvc.SaveFlagAsync("0", "u2");
        Assert.Equal("0", jobSaved.FlagActive);
        var jobUpd = await jobSvc.UpdateAsync("JOB_1", new MstSettingRunJobUpdateReq { FlagActive = "1" }, "u2");
        Assert.Equal("Job tự động 1", jobUpd.JobName);
        await jobSvc.DeleteAsync("JOB_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => jobSvc.DeleteAsync("JOB_1"))).StatusCode);

        // 26. MstSourceInvoice
        await Assert.ThrowsAsync<CarDomainException>(() => srcSvc.CreateAsync(new MstSourceInvoiceCreateReq { SourceInvoiceCode = "", SourceInvoiceName = "X" }, "u1"));
        await srcSvc.CreateAsync(new MstSourceInvoiceCreateReq { SourceInvoiceCode = "SRC%1", SourceInvoiceName = "QInvoice", NetworkID = "HTC" }, "u1");
        await srcSvc.CreateAsync(new MstSourceInvoiceCreateReq { SourceInvoiceCode = "SRCX1", SourceInvoiceName = "Khác" }, "u1");
        Assert.Single((await srcSvc.SearchAsync(new MstSourceInvoiceFilter { KeyWord = "SRC%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => srcSvc.CreateAsync(new MstSourceInvoiceCreateReq { SourceInvoiceCode = "SRC%1", SourceInvoiceName = "Dup" }, "u1"))).StatusCode);
        var srcUpd = await srcSvc.UpdateAsync("SRC%1", new MstSourceInvoiceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("HTC", srcUpd.NetworkID);
        await srcSvc.DeleteAsync("SRC%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => srcSvc.DeleteAsync("SRC%1"))).StatusCode);

        // 27. MstStorage (+ FlagInventoryCost "0"/"1" + GetByStorageTypeAsync)
        await Assert.ThrowsAsync<CarDomainException>(() => stoSvc.CreateAsync(new MstStorageCreateReq { StorageCode = "K1", StorageName = "N", ProvinceCode = "HN", StorageType = "HTMV", FlagInventoryCost = "9" }, "u1"));
        await stoSvc.CreateAsync(new MstStorageCreateReq { StorageCode = "KHO%1", StorageName = "Kho NB", ProvinceCode = "NB", StorageType = "HTMV", StorageAddress = "Gián Khẩu", FlagInventoryCost = "1" }, "u1");
        await stoSvc.CreateAsync(new MstStorageCreateReq { StorageCode = "KHOX1", StorageName = "Kho HP", ProvinceCode = "HP", StorageType = "PORT", FlagInventoryCost = "0" }, "u1");
        Assert.Single((await stoSvc.SearchAsync(new MstStorageFilter { KeyWord = "KHO%1" })).Items);
        Assert.Single(await stoSvc.GetByStorageTypeAsync("HTMV"));
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => stoSvc.CreateAsync(new MstStorageCreateReq { StorageCode = "KHO%1", StorageName = "Dup", ProvinceCode = "NB", StorageType = "HTMV", FlagInventoryCost = "1" }, "u1"))).StatusCode);
        var stoUpd = await stoSvc.UpdateAsync("KHO%1", new MstStorageUpdateReq { FlagInventoryCost = "0" }, "u2");
        Assert.Equal("Gián Khẩu", stoUpd.StorageAddress);
        Assert.Equal("0", stoUpd.FlagInventoryCost);
        await stoSvc.DeleteAsync("KHO%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => stoSvc.DeleteAsync("KHO%1"))).StatusCode);
    }
}
