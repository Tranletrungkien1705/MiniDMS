using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 4 cho 2 cụm Car_DeliveryOrder &amp; Sto_TranspReq (2023.3.DMS.Sales):
/// - Guard + mã lỗi nguồn ErridNDMSSales.*
/// - Side-effect LIVE lên Car_Car.FlagAllowChangeVIN &amp; Car_Car.DeliveryStatus
/// - State machine 2 cấp LXX (P → A1 → A2 → F / R) &amp; YCVT (P → A → R) + LoadForBBGN
/// - Partial PUT chống wipe cột &amp; DeleteDetail guard khi đã có YCVT
/// </summary>
public class DeliveryTransportWave4Tests
{
    private static (AppDbContext db, ICarVinService vinSvc, ICarCarService carSvc, ICarDeliveryOrderService lxxSvc, IStoTranspReqService ycvtSvc, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();

        return (db, new CarVinService(db), new CarCarService(db), new CarDeliveryOrderService(db), new StoTranspReqService(db), conn);
    }

    private static async Task SeedCarAndVinAsync(
        ICarVinService vinSvc,
        ICarCarService carSvc,
        string vin,
        string carId,
        string dealerCode = "VS058",
        string assembly = "CKD",
        DateTime? cqStart = null,
        DateTime? taxDate = null,
        DateTime? customsDate = null,
        string? storageCurrent = "KHO-NB")
    {
        await vinSvc.CreateAsync(new CarVin
        {
            VIN = vin,
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ActualSpec = "BN7I-STD-01",
            ColorCode = "W3H/BLK",
            EngineNo = "ENG-" + carId,
            VINYear = "2026",
            StorageCodeInit = storageCurrent,
            StorageCodeCurrent = storageCurrent,
            CQStartDate = cqStart,
            TaxPaymentDate = taxDate,
            CustomsClearanceDate = customsDate,
            DocumentsStatus = "A",
            FlagisHTC = "1"
        }, "seed");

        await carSvc.CreateAsync(new CarCar
        {
            CarId = carId,
            DealerCode = dealerCode,
            SOCode = "SO-2026-001",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            ColorCode = "W3H/BLK",
            AssemblyStatus = assembly,
            VIN = vin,
            FlagMapVIN = "1",
            FlagAllowChangeVIN = "1",
            UnitPriceInit = 520_000_000m,
            UnitPriceActual = 515_000_000m,
            PaymentStatus = "F", // đủ 100% thanh toán → qua guard Approve2 LXX
            DeliveryStatus = "P",
            FlagActive = "1"
        }, "seed");
    }

    [Fact]
    public async Task CarDeliveryOrder_Guards_TwoLevelApprove_SideEffects_PartialPut_AndDeleteGuard()
    {
        var (_, vinSvc, carSvc, lxxSvc, ycvtSvc, conn) = NewEnv();
        using (conn)
        {
            // Seed xe CBU thiếu TaxPaymentDate → chặn tạo LXX
            await SeedCarAndVinAsync(vinSvc, carSvc, "KMHJ3815BSU990001", "CAR-CBU-01", "VS058", "CBU",
                cqStart: DateTime.Today.AddDays(-2), taxDate: null, customsDate: DateTime.Today.AddDays(-1));

            var exCbu = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00001",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CBU-01" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CarDeliveryOrderCreate_TblCarVIN_InvalidTaxPaymentDateorCQEndDateOrCustomsClearanceDate", exCbu.ErrorCode);

            // Seed xe CKD đủ CQStartDate nhưng test guard MinLengthCode (<5) & sai đại lý
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990002", "CAR-CKD-02", "VS058", "CKD",
                cqStart: DateTime.Today.AddDays(-3));

            var exLen = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "LXX1",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-02" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CarDeliveryOrderCreate_InvalidDeliveryOrderNo", exLen.ErrorCode);

            var exDealer = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00002",
                DealerCode = "DL001",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-02" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarDealerAccessDeny", exDealer.ErrorCode);

            // Tạo LXX thành công → side-effect khóa CarCar.FlagAllowChangeVIN = "0"
            var created = await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00002",
                DealerCode = "VS058",
                DeliveryAddress = "48B Đại lộ Bình Dương",
                TransportCompanyName = "VC-TRANS",
                TransportCompanyPhoneNo = "024-39998888",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-02", DeliveryRemark = "Ghi chú ban đầu" }]
            }, "hq");

            Assert.Equal("P", created.DeliveryOrderStatus);
            Assert.Equal("KHO-NB", created.Details[0].StorageCode);
            Assert.Equal("0", (await carSvc.GetByCarIdAsync("CAR-CKD-02"))!.Car.FlagAllowChangeVIN);

            // Partial PUT chỉ sửa DeliveryAddress → KHÔNG wipe TransportCompanyName / TransportCompanyPhoneNo
            var patched = await lxxSvc.UpdateHQAsync("2612LXX00002", new CarDeliveryOrderUpdateReq
            {
                DeliveryAddress = "Số 99 Thuận An, Bình Dương"
            }, "hq");
            Assert.Equal("Số 99 Thuận An, Bình Dương", patched.DeliveryAddress);
            Assert.Equal("VC-TRANS", patched.TransportCompanyName);
            Assert.Equal("024-39998888", patched.TransportCompanyPhoneNo);

            // Không thể Approve2 khi còn ở P
            var exA2 = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.Approve2ConfirmHQAsync("2612LXX00002", "hq_checker2"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", exA2.ErrorCode);

            // Approve1 (P → A1) → Approve2 (A1 → A2) → CarCar.DeliveryStatus = "A"
            var a1 = await lxxSvc.Approve1ConfirmHQAsync("2612LXX00002", "hq1");
            Assert.Equal("A1", a1.DeliveryOrderStatus);

            var a2 = await lxxSvc.Approve2ConfirmHQAsync("2612LXX00002", "hq2");
            Assert.Equal("A2", a2.DeliveryOrderStatus);
            Assert.Equal("A", a2.Details[0].ConfirmStatus);
            Assert.Equal("A", (await carSvc.GetByCarIdAsync("CAR-CKD-02"))!.Car.DeliveryStatus);

            // Tạo YCVT tham chiếu LXX 2612LXX00002 → chặn xóa chi tiết LXX
            await ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT00001",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990002", CarId = "CAR-CKD-02", RefOrdNo = "2612LXX00002" }]
            }, "hq");

            // P0-5: LXX đã duyệt cấp 2 (A2) → chặn xóa dòng xe để tránh trả xe đã giao về trạng thái chưa giao
            var exDelLxx = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.DeleteDetailHQAsync("2612LXX00002", "CAR-CKD-02", "hq"));
            Assert.Equal("ErridNDMSSales.CarDeliveryOrderDetailDelete_InvalidStatus", exDelLxx.ErrorCode);

            // Xóa YCVT vẫn thực hiện được; LXX đã duyệt A2 vẫn bị khóa xóa chi tiết và giữ nguyên CarCar.DeliveryStatus='A'
            await ycvtSvc.DeleteDtlHQAsync("2612YCVT00001", "RLUGT41DBST990002", "hq");
            await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.DeleteDetailHQAsync("2612LXX00002", "CAR-CKD-02", "hq"));
            Assert.NotNull(await lxxSvc.GetByDeliveryOrderNoAsync("2612LXX00002"));
            var carAfter = (await carSvc.GetByCarIdAsync("CAR-CKD-02"))!.Car;
            Assert.Equal("A", carAfter.DeliveryStatus);
        }
    }

    [Fact]
    public async Task CarDeliveryOrder_Approve1Reject_And_ConfirmDeliveryEnd_Flow()
    {
        var (_, vinSvc, carSvc, lxxSvc, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990003", "CAR-CKD-03", "VS058", "CKD", cqStart: DateTime.Today.AddDays(-1));
            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00003",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-03" }]
            }, "hq");

            // Approve1Reject (P → R) → mở lại FlagAllowChangeVIN = "1"
            var rej = await lxxSvc.Approve1RejectHQAsync("2612LXX00003", "hq");
            Assert.Equal("R", rej.DeliveryOrderStatus);
            Assert.Equal("R", rej.Details[0].ConfirmStatus);
            Assert.Equal("1", (await carSvc.GetByCarIdAsync("CAR-CKD-03"))!.Car.FlagAllowChangeVIN);

            // Tạo LXX mới và chạy hết chu trình tới ConfirmDeliveryEnd (F)
            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00004",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-03" }]
            }, "hq");
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX00004", "hq_checker1");
            await lxxSvc.Approve2ConfirmHQAsync("2612LXX00004", "hq_checker2");
            var fin = await lxxSvc.ConfirmDeliveryEndAsync("2612LXX00004", new CarDeliveryOrderConfirmEndReq("CAR-CKD-03", DateTime.Today, "Đã giao đủ"), "dl");
            Assert.Equal("F", fin.DeliveryOrderStatus);
            Assert.Equal("F", fin.Details[0].ConfirmStatus);
            Assert.Equal("F", (await carSvc.GetByCarIdAsync("CAR-CKD-03"))!.Car.DeliveryStatus);
        }
    }

    [Fact]
    public async Task StoTranspReq_Guards_Approve_LoadForBBGN_PartialPut_And_DeleteGuard()
    {
        var (_, vinSvc, carSvc, lxxSvc, ycvtSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990004", "CAR-CKD-04", "VS058", "CKD", cqStart: DateTime.Today.AddDays(-2));
            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00005",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-04" }]
            }, "hq");

            // Guard: LXX chưa duyệt A2 (đang P) → chặn tạo YCVT
            var exNotA2 = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT00005",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990004", CarId = "CAR-CKD-04", RefOrdNo = "2612LXX00005" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_TransportReq_Create_InvalidDeliveryDtlStatus_orInvalidDate", exNotA2.ErrorCode);

            // Duyệt LXX tới A2
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX00005", "hq_checker1");
            await lxxSvc.Approve2ConfirmHQAsync("2612LXX00005", "hq_checker2");

            // Guard: TranspReqNo < 5 ký tự
            var exShort = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "YCV1",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990004", CarId = "CAR-CKD-04", RefOrdNo = "2612LXX00005" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Sto_RearrangeTranspReq_Create_InvalidSRTReqNo", exShort.ErrorCode);

            // Tạo YCVT thành công
            var ycvt = await ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT00005",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                TransporterName = "VinaCore Logistics",
                TransportContractNo = "HDVT-99",
                Remark = "YCVT gốc",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990004", CarId = "CAR-CKD-04", RefOrdNo = "2612LXX00005" }]
            }, "hq");
            Assert.Equal("P", ycvt.TranspReqStatus);
            Assert.Equal("KHO-NB", ycvt.Details[0].CDODStorageCode);

            // Guard: tạo trùng YCVT cho cùng CarId & LXX → Car_TransportReq_Create_CarIdInUse_CDOD
            var exInUse = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT00006",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990004", CarId = "CAR-CKD-04", RefOrdNo = "2612LXX00005" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_TransportReq_Create_CarIdInUse_CDOD", exInUse.ErrorCode);

            // Partial PUT chỉ đổi Remark → KHÔNG wipe TransporterName / TransportContractNo
            var patched = await ycvtSvc.UpdateHQAsync("2612YCVT00005", new StoTranspReqUpdateReq { Remark = "Ghi chú mới" }, "hq");
            Assert.Equal("Ghi chú mới", patched.Remark);
            Assert.Equal("VinaCore Logistics", patched.TransporterName);
            Assert.Equal("HDVT-99", patched.TransportContractNo);

            // LoadForBBGN trước khi Approve → chặn InvalidTranspReqStatus
            var exBbgn = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.LoadForBBGNHQAsync("2612YCVT00005", "RLUGT41DBST990004"));
            Assert.Equal("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidTranspReqStatus", exBbgn.ErrorCode);

            // ApproveHQ (P → A) & LoadForBBGN thành công
            var appr = await ycvtSvc.ApproveHQAsync("2612YCVT00005", "hq");
            Assert.Equal("A", appr.TranspReqStatus);
            Assert.Equal("A", appr.Details[0].TranspReqDtlStatus);

            var bbgn = await ycvtSvc.LoadForBBGNHQAsync("2612YCVT00005", "RLUGT41DBST990004");
            Assert.Equal("HTCVN", bbgn.Master.FDealerCode);
            Assert.Equal("OTHER", bbgn.Details[0].TStorageCode);

            // Nếu đã nhận xe (DeliveryEndDate != null) → chặn DeleteDtlHQ
            await lxxSvc.ConfirmDeliveryEndAsync("2612LXX00005", new CarDeliveryOrderConfirmEndReq("CAR-CKD-04", DateTime.Today, "Done"), "dl");
            var exDelEnd = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.DeleteDtlHQAsync("2612YCVT00005", "RLUGT41DBST990004", "hq"));
            Assert.Equal("ErridNDMSSales.Car_TransportReqDetail_Del_DeliveryFinished", exDelEnd.ErrorCode);

            // RejectHQ (A → R)
            var rej = await ycvtSvc.RejectHQAsync("2612YCVT00005", "hq");
            Assert.Equal("R", rej.TranspReqStatus);
            Assert.Equal("R", rej.Details[0].TranspReqDtlStatus);
        }
    }

    [Fact]
    public async Task CarDeliveryOrder_UpdateDetails_ConfirmByDetailId_And_GeneratePdf()
    {
        var (_, vinSvc, carSvc, lxxSvc, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990010", "CAR-CKD-10", "VS058", "CKD", cqStart: DateTime.Today.AddDays(-2));
            var created = await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX00010",
                DealerCode = "VS058",
                md_DealerName = "Đại lý Bình Dương 3S",
                md_DealerPhoneNo = "0274-3888-999",
                DeliveryAddress = "48B Đại lộ Bình Dương",
                TransportCompanyName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TransportCompanyPhoneNo = "024-3999-8888",
                TransportCompanyFaxNo = "024-3999-8889",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-CKD-10", DeliveryRemark = "Ghi chú gốc" }]
            }, "dieuphoi@vinacore.vn");

            var detailId = created.Details[0].Id;

            // Duyệt cấp 1 (P → A1) — vẫn cho phép PUT cập nhật header + từng dòng chi tiết
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX00010", "truongphong@vinacore.vn");

            var outDate = DateTime.Today.AddDays(1);
            var expDate = DateTime.Today.AddDays(3);
            var updated = await lxxSvc.UpdateHQAsync("2612LXX00010", new CarDeliveryOrderUpdateReq
            {
                DeliveryAddress = "Số 88 Đại lộ Bình Dương, Thuận An",
                TransportCompanyName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TransportCompanyPhoneNo = "024-3999-7777",
                TransportCompanyFaxNo = "024-3999-7778",
                Details =
                [
                    new CarDeliveryOrderDetailUpdateItem
                    {
                        Id = detailId,
                        StorageCode = "KHO-MN",
                        DeliveryOutDate = outDate,
                        DeliveryExpectedDate = expDate,
                        DeliveryRemark = "Đã cập nhật lịch giao xe ưu tiên"
                    }
                ]
            }, "dieuphoi2@vinacore.vn");

            Assert.Equal("Số 88 Đại lộ Bình Dương, Thuận An", updated.DeliveryAddress);
            Assert.Equal("024-3999-7777", updated.TransportCompanyPhoneNo);
            Assert.Equal("024-3999-7778", updated.TransportCompanyFaxNo);
            Assert.Equal("dieuphoi2@vinacore.vn", updated.LogLUBy);
            Assert.Equal("KHO-MN", updated.Details[0].StorageCode);
            Assert.Equal(outDate, updated.Details[0].DeliveryOutDate);
            Assert.Equal(expDate, updated.Details[0].DeliveryExpectedDate);
            Assert.Equal("Đã cập nhật lịch giao xe ưu tiên", updated.Details[0].DeliveryRemark);

            // Sinh PDF A4 Lệnh Xuất Xe qua VinaPdfWriter — kiểm tra chữ ký %PDF- & dung lượng hợp lệ
            var pdfBytes = await lxxSvc.GeneratePdfAsync("2612LXX00010");
            Assert.NotNull(pdfBytes);
            Assert.True(pdfBytes.Length > 2000, $"PDF quá nhỏ ({pdfBytes.Length} bytes)");
            var pdfHeader = System.Text.Encoding.ASCII.GetString(pdfBytes, 0, 5);
            Assert.Equal("%PDF-", pdfHeader);

            // 404 khi xuất PDF cho LXX không tồn tại
            var exPdf404 = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.GeneratePdfAsync("NO-SUCH-LXX"));
            Assert.Equal(404, exPdf404.StatusCode);

            // Duyệt cấp 2 (A1 → A2) → không còn cho phép PUT sửa
            await lxxSvc.Approve2ConfirmHQAsync("2612LXX00010", "giamdoc@vinacore.vn");
            var exPutAfterA2 = await Assert.ThrowsAsync<CarDomainException>(() => lxxSvc.UpdateHQAsync("2612LXX00010", new CarDeliveryOrderUpdateReq { DeliveryAddress = "Blocked" }, "dieuphoi@vinacore.vn"));
            Assert.Equal(409, exPutAfterA2.StatusCode);

            // Xác nhận giao xe theo detailId → tự động chuyển LXX sang Hoàn tất (F)
            var confirmed = await lxxSvc.ConfirmDeliveryDetailAsync("2612LXX00010", detailId, new CarDeliveryOrderDetailConfirmReq(DateTime.Now, "Đại lý đã nhận đủ xe"), "kho.vs058@vinacore.vn");
            Assert.Equal("F", confirmed.DeliveryOrderStatus);
            Assert.Equal("F", confirmed.Details[0].ConfirmStatus);
            Assert.Equal("kho.vs058@vinacore.vn", confirmed.Details[0].ConfirmBy);
            Assert.NotNull(confirmed.Details[0].ConfirmDate);
        }
    }
}
