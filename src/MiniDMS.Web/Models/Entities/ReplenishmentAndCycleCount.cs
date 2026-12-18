namespace MiniDMS.Models.Entities;

public class ReorderPolicy : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }
    public string SkuCode { get; set; } = "";
    public string SkuName { get; set; } = "";
    public string WarehouseId { get; set; } = "";
    public string WarehouseName { get; set; } = "";
    public decimal OnHandQty { get; set; }
    public decimal OnOrderQty { get; set; }
    public decimal ReservedQty { get; set; }
    public decimal MinQty { get; set; }
    public decimal MaxQty { get; set; }
    public decimal SafetyStock { get; set; }
    public int LeadTimeDays { get; set; } = 7;
    public decimal DailyDemandAvg { get; set; } = 1m;
    public decimal UnitCost { get; set; }
    public string PreferredSupplierId { get; set; } = "";
    public string PreferredSupplierName { get; set; } = "";
    public string AbcClass { get; set; } = "B";
    public bool IsActive { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ReplenishmentOrderDraft : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }
    public string PoCode { get; set; } = "";
    public string PreferredSupplierId { get; set; } = "";
    public string PreferredSupplierName { get; set; } = "";
    public string WarehouseId { get; set; } = "";
    public string WarehouseName { get; set; } = "";
    public string Status { get; set; } = "Draft";
    public int TotalSkus { get; set; }
    public decimal TotalQty { get; set; }
    public decimal EstimatedAmount { get; set; }
    public string LinesJson { get; set; } = "[]";
    public string? Note { get; set; }
    public string CreatedBy { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CycleCountSession : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }
    public string Code { get; set; } = "";
    public string AbcClass { get; set; } = "A";
    public string WarehouseId { get; set; } = "";
    public string WarehouseName { get; set; } = "";
    public bool BlindMode { get; set; } = true;
    public decimal VarianceValue { get; set; }
    public string Status { get; set; } = "Open";
    public string CreatedBy { get; set; } = "";
    public string? PostedBy { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PostedAtUtc { get; set; }

    public List<CycleCountLine> Lines { get; set; } = [];
}

public class CycleCountLine : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }
    public long SessionId { get; set; }
    public string SkuCode { get; set; } = "";
    public string SkuName { get; set; } = "";
    public string BinCode { get; set; } = "";
    public decimal SystemQty { get; set; }
    public decimal? CountedQty { get; set; }
    public decimal UnitCost { get; set; }
    public decimal VarianceQty { get; set; }
    public decimal VarianceAmount { get; set; }
    public string? Note { get; set; }

    public CycleCountSession? Session { get; set; }
}

public class InventoryAuditLog : IOrgOwned
{
    public long Id { get; set; }
    public Guid OrgId { get; set; }
    public string EntityType { get; set; } = "";
    public long EntityId { get; set; }
    public string EntityCode { get; set; } = "";
    public string Action { get; set; } = "";
    public string Actor { get; set; } = "";
    public string ActorRole { get; set; } = "";
    public string Note { get; set; } = "";
    public string BeforeJson { get; set; } = "{}";
    public string AfterJson { get; set; } = "{}";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
