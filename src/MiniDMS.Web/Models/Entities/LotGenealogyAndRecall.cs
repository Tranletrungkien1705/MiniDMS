using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Cạnh phả hệ lô hàng / số VIN xuyên suốt chuỗi cung ứng DMS:
/// HQ Batch -> Warehouse Lot -> Distributor Delivery -> Dealer Inventory -> Retail Consumer.
/// </summary>
public class LotGenealogyEdge : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(80)]
    public string EdgeCode { get; set; } = "";

    [Required, MaxLength(100)]
    public string FromNodeCode { get; set; } = "";

    [Required, MaxLength(220)]
    public string FromNodeName { get; set; } = "";

    [Required, MaxLength(40)]
    public string FromNodeType { get; set; } = "HQ_BATCH";

    [Required, MaxLength(100)]
    public string ToNodeCode { get; set; } = "";

    [Required, MaxLength(220)]
    public string ToNodeName { get; set; } = "";

    [Required, MaxLength(40)]
    public string ToNodeType { get; set; } = "WAREHOUSE_LOT";

    [Required, MaxLength(60)]
    public string RelationType { get; set; } = "TRANSFERRED";

    [Required, MaxLength(100)]
    public string LotCode { get; set; } = "";

    [MaxLength(100)]
    public string? SerialOrVin { get; set; }

    [MaxLength(80)]
    public string SkuOrModelCode { get; set; } = "";

    [MaxLength(220)]
    public string SkuOrModelName { get; set; } = "";

    [MaxLength(80)]
    public string LocationCode { get; set; } = "";

    [MaxLength(200)]
    public string LocationName { get; set; } = "";

    public decimal Quantity { get; set; } = 1m;

    [MaxLength(30)]
    public string Unit { get; set; } = "Cái";

    [MaxLength(100)]
    public string DocumentCode { get; set; } = "";

    public bool IsQuarantined { get; set; }
    public long? QuarantineCampaignId { get; set; }
    public DateTime? QuarantinedAtUtc { get; set; }
    public DateTime MovedAtUtc { get; set; } = DateTime.UtcNow;

    public string MetadataJson { get; set; } = "{}";
}

/// <summary>
/// Chiến dịch mô phỏng &amp; thực thi cách ly thu hồi (Mock Recall &amp; Quarantine Hold).
/// </summary>
public class RecallCampaign : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(80)]
    public string CampaignCode { get; set; } = "";

    [Required, MaxLength(240)]
    public string Title { get; set; } = "";

    [Required, MaxLength(100)]
    public string TargetLotOrSerial { get; set; } = "";

    [Required, MaxLength(100)]
    public string RootLotCode { get; set; } = "";

    [Required, MaxLength(30)]
    public string Severity { get; set; } = "High";

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Simulated";

    [MaxLength(500)]
    public string Reason { get; set; } = "";

    public int AffectedNodesCount { get; set; }
    public int AffectedEdgesCount { get; set; }
    public decimal AffectedQty { get; set; }
    public int AffectedDealersCount { get; set; }
    public int AffectedConsumersCount { get; set; }
    public int QuarantinedEdgesCount { get; set; }

    public string BlastRadiusJson { get; set; } = "{}";
    public string AffectedNodeCodesJson { get; set; } = "[]";

    [MaxLength(120)]
    public string SimulatedBy { get; set; } = "";

    [MaxLength(120)]
    public string? QuarantinedBy { get; set; }

    [MaxLength(500)]
    public string? QuarantineNote { get; set; }

    public DateTime SimulatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? QuarantinedAtUtc { get; set; }
}

/// <summary>
/// Nhật ký kiểm toán hợp nhất cấp trường (Field-Level Audit Trail &amp; Diff Inspector) cho toàn hệ thống DMS.
/// </summary>
public class EntityAuditLog : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(80)]
    public string EntryCode { get; set; } = "";

    [Required, MaxLength(80)]
    public string EntityType { get; set; } = "";

    [Required, MaxLength(100)]
    public string EntityId { get; set; } = "";

    [Required, MaxLength(100)]
    public string EntityCode { get; set; } = "";

    [MaxLength(240)]
    public string EntityTitle { get; set; } = "";

    [Required, MaxLength(80)]
    public string Action { get; set; } = "";

    [Required, MaxLength(120)]
    public string Actor { get; set; } = "";

    [MaxLength(100)]
    public string ActorRole { get; set; } = "";

    [MaxLength(80)]
    public string SourceModule { get; set; } = "";

    [MaxLength(500)]
    public string Note { get; set; } = "";

    public string BeforeJson { get; set; } = "{}";
    public string AfterJson { get; set; } = "{}";
    public string FieldChangesJson { get; set; } = "[]";

    public int ChangedFieldsCount { get; set; }
    public bool Restorable { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
