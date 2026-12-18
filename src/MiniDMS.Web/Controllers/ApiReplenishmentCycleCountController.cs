using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiReplenishmentCycleCountController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private string CurrentActor =>
        User.FindFirst("email")?.Value
        ?? User.FindFirst("name")?.Value
        ?? User.Identity?.Name
        ?? "system";

    private string CurrentActorRole
    {
        get
        {
            var roles = User.FindAll(ClaimTypes.Role)
                .Concat(User.FindAll("role"))
                .Select(c => c.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            return roles.Count > 0 ? string.Join(", ", roles) : "User";
        }
    }

    public sealed record ReorderPolicyDto(
        long Id,
        string SkuCode,
        string SkuName,
        string WarehouseId,
        string WarehouseName,
        decimal OnHandQty,
        decimal OnOrderQty,
        decimal ReservedQty,
        decimal NetAvailableQty,
        decimal MinQty,
        decimal MaxQty,
        decimal SafetyStock,
        int LeadTimeDays,
        decimal DailyDemandAvg,
        decimal UnitCost,
        decimal DaysOfSupply,
        decimal SuggestedOrderQty,
        decimal EstimatedOrderCost,
        bool IsBelowRop,
        bool IsCritical,
        string PreferredSupplierId,
        string PreferredSupplierName,
        string AbcClass,
        bool IsActive,
        DateTime UpdatedAtUtc);

    public sealed record UpsertReorderPolicyRequest(
        string? SkuCode,
        string? SkuName,
        string? WarehouseId,
        string? WarehouseName,
        decimal OnHandQty,
        decimal OnOrderQty,
        decimal ReservedQty,
        decimal MinQty,
        decimal MaxQty,
        decimal SafetyStock,
        int LeadTimeDays,
        decimal DailyDemandAvg,
        decimal UnitCost,
        string? PreferredSupplierId,
        string? PreferredSupplierName,
        string? AbcClass,
        bool? IsActive);

    public sealed record GeneratePoRequest(
        List<long>? SuggestionIds,
        Dictionary<long, decimal>? Quantities,
        string? Note);

    public sealed record CreateCycleCountLineRequest(
        string? SkuCode,
        string? SkuName,
        string? BinCode,
        decimal SystemQty,
        decimal UnitCost);

    public sealed record CreateCycleCountSessionRequest(
        string? WarehouseId,
        string? WarehouseName,
        string? AbcClass,
        bool BlindMode = true,
        string? Notes = null,
        List<CreateCycleCountLineRequest>? Lines = null);

    public sealed record SubmitCountLineItem(
        long? LineId,
        string? SkuCode,
        decimal CountedQty,
        string? Note);

    public sealed record SubmitCountsRequest(
        List<SubmitCountLineItem>? Counts,
        string? Note);

    public sealed record PostVarianceRequest(string? Note);

    public sealed record DraftPoStatusRequest(string? Status, string? Note);

    // ── 1. Replenishment Suggestions & Reorder Points ──

    [HttpGet("replenishment/suggestions")]
    public async Task<IActionResult> GetSuggestions(
        [FromQuery] string? warehouseId = null,
        [FromQuery] string? abcClass = null,
        [FromQuery] string? supplierId = null,
        [FromQuery] string? q = null,
        [FromQuery] bool includeAll = false,
        CancellationToken ct = default)
    {
        var allPolicies = await db.ReorderPolicies
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.AbcClass)
            .ThenBy(p => p.SkuCode)
            .ToListAsync(ct);

        var computedAll = allPolicies.Select(ToPolicyDto).ToList();

        IEnumerable<ReorderPolicyDto> filtered = computedAll;
        if (!includeAll)
            filtered = filtered.Where(x => x.IsBelowRop);
        if (!string.IsNullOrWhiteSpace(warehouseId))
            filtered = filtered.Where(x => string.Equals(x.WarehouseId, warehouseId.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(abcClass) && !string.Equals(abcClass, "ALL", StringComparison.OrdinalIgnoreCase))
            filtered = filtered.Where(x => string.Equals(x.AbcClass, abcClass.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(supplierId))
            filtered = filtered.Where(x => string.Equals(x.PreferredSupplierId, supplierId.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            filtered = filtered.Where(x =>
                x.SkuCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.SkuName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.PreferredSupplierName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.WarehouseName.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        var items = filtered
            .OrderByDescending(x => x.IsCritical)
            .ThenByDescending(x => x.IsBelowRop)
            .ThenBy(x => x.DaysOfSupply)
            .ToList();

        var draftOrders = await db.ReplenishmentOrderDrafts
            .AsNoTracking()
            .OrderByDescending(d => d.Id)
            .Take(30)
            .ToListAsync(ct);

        var belowAll = computedAll.Where(x => x.IsBelowRop).ToList();
        return Ok(new
        {
            items,
            total = items.Count,
            summary = new
            {
                totalPolicies = computedAll.Count,
                belowRopCount = belowAll.Count,
                criticalCount = belowAll.Count(x => x.IsCritical),
                suggestedTotalQty = belowAll.Sum(x => x.SuggestedOrderQty),
                suggestedTotalValue = belowAll.Sum(x => x.EstimatedOrderCost),
                draftPoCount = draftOrders.Count(d => d.Status == "Draft"),
                totalPoCount = draftOrders.Count
            },
            warehouses = computedAll
                .Select(x => new { id = x.WarehouseId, name = x.WarehouseName })
                .DistinctBy(x => x.id)
                .OrderBy(x => x.id)
                .ToList(),
            suppliers = computedAll
                .Select(x => new { id = x.PreferredSupplierId, name = x.PreferredSupplierName })
                .DistinctBy(x => x.id)
                .OrderBy(x => x.name)
                .ToList(),
            draftOrders = draftOrders.Select(ToDraftPoDto).ToList()
        });
    }

    [HttpGet("reorder-points")]
    public async Task<IActionResult> GetReorderPoints(
        [FromQuery] string? warehouseId = null,
        [FromQuery] string? abcClass = null,
        [FromQuery] string? q = null,
        [FromQuery] bool? belowOnly = null,
        CancellationToken ct = default)
    {
        var policies = await db.ReorderPolicies
            .AsNoTracking()
            .OrderBy(p => p.AbcClass)
            .ThenBy(p => p.SkuCode)
            .ToListAsync(ct);

        IEnumerable<ReorderPolicyDto> list = policies.Select(ToPolicyDto);
        if (belowOnly == true)
            list = list.Where(x => x.IsBelowRop);
        if (!string.IsNullOrWhiteSpace(warehouseId))
            list = list.Where(x => string.Equals(x.WarehouseId, warehouseId.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(abcClass) && !string.Equals(abcClass, "ALL", StringComparison.OrdinalIgnoreCase))
            list = list.Where(x => string.Equals(x.AbcClass, abcClass.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            list = list.Where(x =>
                x.SkuCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.SkuName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.PreferredSupplierName.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        var items = list.ToList();
        return Ok(new { items, total = items.Count });
    }

    [HttpPost("reorder-points")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> CreateReorderPoint([FromBody] UpsertReorderPolicyRequest req, CancellationToken ct)
    {
        var err = ValidatePolicyRequest(req);
        if (err is not null) return BadRequest(new { error = err });

        var sku = req.SkuCode!.Trim().ToUpperInvariant();
        var whId = string.IsNullOrWhiteSpace(req.WarehouseId) ? "KHO-HN-01" : req.WarehouseId.Trim().ToUpperInvariant();

        var exists = await db.ReorderPolicies.AsNoTracking()
            .AnyAsync(p => p.SkuCode == sku && p.WarehouseId == whId, ct);
        if (exists)
            return Conflict(new { error = $"SKU {sku} tại kho {whId} đã có quy tắc đặt hàng lại." });

        var entity = new ReorderPolicy
        {
            OrgId = tenant.OrgId,
            SkuCode = sku,
            SkuName = req.SkuName!.Trim(),
            WarehouseId = whId,
            WarehouseName = string.IsNullOrWhiteSpace(req.WarehouseName) ? whId : req.WarehouseName.Trim(),
            OnHandQty = req.OnHandQty,
            OnOrderQty = req.OnOrderQty,
            ReservedQty = req.ReservedQty,
            MinQty = req.MinQty,
            MaxQty = req.MaxQty,
            SafetyStock = req.SafetyStock,
            LeadTimeDays = req.LeadTimeDays > 0 ? req.LeadTimeDays : 7,
            DailyDemandAvg = req.DailyDemandAvg > 0 ? req.DailyDemandAvg : 1m,
            UnitCost = req.UnitCost >= 0 ? req.UnitCost : 0m,
            PreferredSupplierId = req.PreferredSupplierId!.Trim().ToUpperInvariant(),
            PreferredSupplierName = string.IsNullOrWhiteSpace(req.PreferredSupplierName)
                ? req.PreferredSupplierId.Trim()
                : req.PreferredSupplierName.Trim(),
            AbcClass = NormalizeAbc(req.AbcClass),
            IsActive = req.IsActive ?? true,
            UpdatedAtUtc = DateTime.UtcNow
        };

        db.ReorderPolicies.Add(entity);
        await db.SaveChangesAsync(ct);

        db.InventoryAuditLogs.Add(new InventoryAuditLog
        {
            OrgId = tenant.OrgId,
            EntityType = "ReorderPolicy",
            EntityId = entity.Id,
            EntityCode = $"{entity.SkuCode}@{entity.WarehouseId}",
            Action = "Tạo quy tắc điểm đặt lại (ROP)",
            Actor = CurrentActor,
            ActorRole = CurrentActorRole,
            Note = $"Min={entity.MinQty}, Max={entity.MaxQty}, Safety={entity.SafetyStock}",
            BeforeJson = "{}",
            AfterJson = JsonSerializer.Serialize(new
            {
                entity.MinQty,
                entity.MaxQty,
                entity.SafetyStock,
                entity.LeadTimeDays,
                entity.PreferredSupplierId,
                entity.AbcClass
            }, JsonOpts),
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(ct);

        return Ok(new { ok = true, item = ToPolicyDto(entity) });
    }

    [HttpPut("reorder-points/{id:long}")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> UpdateReorderPoint(long id, [FromBody] UpsertReorderPolicyRequest req, CancellationToken ct)
    {
        var entity = await db.ReorderPolicies.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null)
            return NotFound(new { error = "Không tìm thấy quy tắc điểm đặt lại." });

        var err = ValidatePolicyRequest(req, isUpdate: true);
        if (err is not null) return BadRequest(new { error = err });

        var before = new
        {
            entity.MinQty,
            entity.MaxQty,
            entity.SafetyStock,
            entity.LeadTimeDays,
            entity.DailyDemandAvg,
            entity.PreferredSupplierId,
            entity.PreferredSupplierName,
            entity.AbcClass,
            entity.OnHandQty,
            entity.ReservedQty,
            entity.UnitCost,
            entity.IsActive
        };

        if (!string.IsNullOrWhiteSpace(req.SkuName)) entity.SkuName = req.SkuName.Trim();
        if (!string.IsNullOrWhiteSpace(req.WarehouseId)) entity.WarehouseId = req.WarehouseId.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(req.WarehouseName)) entity.WarehouseName = req.WarehouseName.Trim();
        entity.OnHandQty = req.OnHandQty;
        entity.OnOrderQty = req.OnOrderQty;
        entity.ReservedQty = req.ReservedQty;
        entity.MinQty = req.MinQty;
        entity.MaxQty = req.MaxQty;
        entity.SafetyStock = req.SafetyStock;
        entity.LeadTimeDays = req.LeadTimeDays > 0 ? req.LeadTimeDays : entity.LeadTimeDays;
        entity.DailyDemandAvg = req.DailyDemandAvg > 0 ? req.DailyDemandAvg : entity.DailyDemandAvg;
        entity.UnitCost = req.UnitCost >= 0 ? req.UnitCost : entity.UnitCost;
        if (!string.IsNullOrWhiteSpace(req.PreferredSupplierId))
            entity.PreferredSupplierId = req.PreferredSupplierId.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(req.PreferredSupplierName))
            entity.PreferredSupplierName = req.PreferredSupplierName.Trim();
        if (!string.IsNullOrWhiteSpace(req.AbcClass))
            entity.AbcClass = NormalizeAbc(req.AbcClass);
        if (req.IsActive.HasValue) entity.IsActive = req.IsActive.Value;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        var after = new
        {
            entity.MinQty,
            entity.MaxQty,
            entity.SafetyStock,
            entity.LeadTimeDays,
            entity.DailyDemandAvg,
            entity.PreferredSupplierId,
            entity.PreferredSupplierName,
            entity.AbcClass,
            entity.OnHandQty,
            entity.ReservedQty,
            entity.UnitCost,
            entity.IsActive
        };

        db.InventoryAuditLogs.Add(new InventoryAuditLog
        {
            OrgId = tenant.OrgId,
            EntityType = "ReorderPolicy",
            EntityId = entity.Id,
            EntityCode = $"{entity.SkuCode}@{entity.WarehouseId}",
            Action = "Cập nhật ngưỡng Min/Max & Nhà cung cấp",
            Actor = CurrentActor,
            ActorRole = CurrentActorRole,
            Note = $"Cập nhật quy tắc bổ sung cho {entity.SkuCode}",
            BeforeJson = JsonSerializer.Serialize(before, JsonOpts),
            AfterJson = JsonSerializer.Serialize(after, JsonOpts),
            CreatedAtUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
        return Ok(new { ok = true, item = ToPolicyDto(entity) });
    }

    // ── 2. Multi-Supplier Draft PO Generation ──

    [HttpGet("replenishment/draft-pos")]
    public async Task<IActionResult> GetDraftPos(CancellationToken ct)
    {
        var drafts = await db.ReplenishmentOrderDrafts
            .AsNoTracking()
            .OrderByDescending(d => d.Id)
            .ToListAsync(ct);
        return Ok(new { items = drafts.Select(ToDraftPoDto).ToList(), total = drafts.Count });
    }

    [HttpPost("replenishment/generate-po")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> GenerateDraftPurchaseOrders([FromBody] GeneratePoRequest req, CancellationToken ct)
    {
        var ids = req?.SuggestionIds?.Where(id => id > 0).Distinct().ToList() ?? [];
        if (ids.Count == 0)
            return BadRequest(new { error = "Vui lòng chọn ít nhất 1 SKU cần tạo đơn mua nháp." });

        await using var tx = db.Database.IsRelational() && db.Database.CurrentTransaction == null
            ? await db.Database.BeginTransactionAsync(ct)
            : null;

        var policies = await db.ReorderPolicies
            .Where(p => ids.Contains(p.Id) && p.IsActive)
            .OrderBy(p => p.PreferredSupplierId)
            .ThenBy(p => p.SkuCode)
            .ToListAsync(ct);

        if (policies.Count == 0)
            return NotFound(new { error = "Không tìm thấy quy tắc SKU hợp lệ để tạo đơn mua nháp." });

        var orderLines = new List<(ReorderPolicy Policy, decimal OrderQty)>();
        foreach (var p in policies)
        {
            var net = p.OnHandQty + p.OnOrderQty - p.ReservedQty;
            var suggested = Math.Max(0m, p.MaxQty - net);
            decimal qty = suggested;
            if (req?.Quantities != null && req.Quantities.TryGetValue(p.Id, out var customQty) && customQty > 0)
            {
                qty = customQty;
            }
            if (qty > 0m)
            {
                orderLines.Add((p, qty));
            }
        }

        if (orderLines.Count == 0)
            return BadRequest(new { error = "Các SKU đã chọn hiện không có số lượng cần đặt thêm (> 0)." });

        var now = DateTime.UtcNow;
        var existingCount = await db.ReplenishmentOrderDrafts.IgnoreQueryFilters().CountAsync(ct);
        var createdOrders = new List<ReplenishmentOrderDraft>();
        var seq = 0;

        foreach (var grp in orderLines.GroupBy(x => x.Policy.PreferredSupplierId, StringComparer.OrdinalIgnoreCase))
        {
            seq++;
            var first = grp.First().Policy;
            var poCode = $"PO-AUTO-{now:yyyyMMdd}-{existingCount + seq:000}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
            var whIds = grp.Select(g => g.Policy.WarehouseId).Distinct().ToList();
            var whNames = grp.Select(g => g.Policy.WarehouseName).Distinct().ToList();

            var lineDtos = grp.Select(g => new
            {
                policyId = g.Policy.Id,
                skuCode = g.Policy.SkuCode,
                skuName = g.Policy.SkuName,
                warehouseId = g.Policy.WarehouseId,
                orderQty = g.OrderQty,
                unitCost = g.Policy.UnitCost,
                lineAmount = g.OrderQty * g.Policy.UnitCost
            }).ToList();

            var totalQty = grp.Sum(g => g.OrderQty);
            var totalAmount = grp.Sum(g => g.OrderQty * g.Policy.UnitCost);

            var draft = new ReplenishmentOrderDraft
            {
                OrgId = tenant.OrgId,
                PoCode = poCode,
                PreferredSupplierId = first.PreferredSupplierId,
                PreferredSupplierName = first.PreferredSupplierName,
                WarehouseId = string.Join(", ", whIds),
                WarehouseName = string.Join(", ", whNames),
                Status = "Draft",
                TotalSkus = lineDtos.Count,
                TotalQty = totalQty,
                EstimatedAmount = totalAmount,
                LinesJson = JsonSerializer.Serialize(lineDtos, JsonOpts),
                Note = string.IsNullOrWhiteSpace(req?.Note)
                    ? $"Tự động gom {lineDtos.Count} SKU dưới điểm đặt lại (ROP) theo nhà cung cấp {first.PreferredSupplierName}."
                    : req.Note.Trim(),
                CreatedBy = CurrentActor,
                CreatedAtUtc = now
            };

            db.ReplenishmentOrderDrafts.Add(draft);
            createdOrders.Add(draft);

            foreach (var (policy, orderQty) in grp)
            {
                var beforeOnOrder = policy.OnOrderQty;
                policy.OnOrderQty += orderQty;
                policy.UpdatedAtUtc = now;

                db.InventoryAuditLogs.Add(new InventoryAuditLog
                {
                    OrgId = tenant.OrgId,
                    EntityType = "ReorderPolicy",
                    EntityId = policy.Id,
                    EntityCode = $"{policy.SkuCode}@{policy.WarehouseId}",
                    Action = $"Sinh đơn mua nháp {poCode}",
                    Actor = CurrentActor,
                    ActorRole = CurrentActorRole,
                    Note = $"Cộng dồn OnOrder +{orderQty} cho NCC {first.PreferredSupplierName}",
                    BeforeJson = JsonSerializer.Serialize(new { onOrderQty = beforeOnOrder }, JsonOpts),
                    AfterJson = JsonSerializer.Serialize(new { onOrderQty = policy.OnOrderQty, poCode }, JsonOpts),
                    CreatedAtUtc = now
                });
            }
        }

        await db.SaveChangesAsync(ct);
        if (tx != null) await tx.CommitAsync(ct);

        return Ok(new
        {
            ok = true,
            createdCount = createdOrders.Count,
            totalQty = createdOrders.Sum(o => o.TotalQty),
            totalEstimatedAmount = createdOrders.Sum(o => o.EstimatedAmount),
            orders = createdOrders.Select(ToDraftPoDto).ToList()
        });
    }

    [HttpPost("replenishment/draft-pos/{id:long}/status")]
    [Authorize(Policy = "HqApprove")]
    public async Task<IActionResult> UpdateDraftPoStatus(long id, [FromBody] DraftPoStatusRequest req, CancellationToken ct)
    {
        var draft = await db.ReplenishmentOrderDrafts.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (draft is null) return NotFound(new { error = "Không tìm thấy đơn mua nháp." });

        var nextStatus = (req?.Status ?? "").Trim();
        if (nextStatus is not ("Confirmed" or "Cancelled"))
            return BadRequest(new { error = "Trạng thái hợp lệ: Confirmed hoặc Cancelled." });

        draft.Status = nextStatus;
        if (!string.IsNullOrWhiteSpace(req?.Note)) draft.Note = req.Note.Trim();
        await db.SaveChangesAsync(ct);

        return Ok(new { ok = true, item = ToDraftPoDto(draft) });
    }

    // ── 3. Cycle Count Sessions, Blind Mode & Variance Posting ──

    [HttpGet("cycle-counts/sessions")]
    public async Task<IActionResult> GetCycleCountSessions(
        [FromQuery] string? status = null,
        [FromQuery] string? warehouseId = null,
        [FromQuery] string? abcClass = null,
        [FromQuery] string? q = null,
        CancellationToken ct = default)
    {
        var query = db.CycleCountSessions
            .AsNoTracking()
            .Include(s => s.Lines)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
            query = query.Where(s => s.Status == status.Trim());
        if (!string.IsNullOrWhiteSpace(warehouseId))
            query = query.Where(s => s.WarehouseId == warehouseId.Trim());
        if (!string.IsNullOrWhiteSpace(abcClass) && !string.Equals(abcClass, "ALL", StringComparison.OrdinalIgnoreCase))
            query = query.Where(s => s.AbcClass == abcClass.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(s => s.Code.Contains(kw) || s.WarehouseName.Contains(kw) || (s.Notes != null && s.Notes.Contains(kw)));
        }

        var sessions = await query
            .OrderByDescending(s => s.Id)
            .ToListAsync(ct);

        var items = sessions.Select(ToSessionDto).ToList();
        return Ok(new
        {
            items,
            total = items.Count,
            summary = new
            {
                totalSessions = items.Count,
                openCount = items.Count(s => s.Status == "Open"),
                submittedCount = items.Count(s => s.Status == "Submitted"),
                postedCount = items.Count(s => s.Status == "Posted"),
                totalPostedVarianceValue = items.Where(s => s.Status == "Posted").Sum(s => s.VarianceValue)
            }
        });
    }

    [HttpGet("cycle-counts/{id:long}")]
    public async Task<IActionResult> GetCycleCountSession(long id, CancellationToken ct)
    {
        var session = await db.CycleCountSessions
            .AsNoTracking()
            .Include(s => s.Lines)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (session is null)
            return NotFound(new { error = "Không tìm thấy phiên kiểm kê." });

        return Ok(new { item = ToSessionDto(session) });
    }

    [HttpPost("cycle-counts/sessions")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> CreateCycleCountSession([FromBody] CreateCycleCountSessionRequest req, CancellationToken ct)
    {
        var whId = string.IsNullOrWhiteSpace(req?.WarehouseId) ? "KHO-HN-01" : req.WarehouseId.Trim().ToUpperInvariant();
        var abc = string.IsNullOrWhiteSpace(req?.AbcClass) ? "ALL" : req.AbcClass.Trim().ToUpperInvariant();
        var blind = req?.BlindMode ?? true;

        var lines = new List<CycleCountLine>();
        var whName = req?.WarehouseName?.Trim();

        if (req?.Lines != null && req.Lines.Count > 0)
        {
            var idx = 0;
            foreach (var l in req.Lines)
            {
                if (string.IsNullOrWhiteSpace(l.SkuCode)) continue;
                idx++;
                lines.Add(new CycleCountLine
                {
                    OrgId = tenant.OrgId,
                    SkuCode = l.SkuCode.Trim().ToUpperInvariant(),
                    SkuName = string.IsNullOrWhiteSpace(l.SkuName) ? l.SkuCode.Trim() : l.SkuName.Trim(),
                    BinCode = string.IsNullOrWhiteSpace(l.BinCode) ? $"B{idx:00}-01" : l.BinCode.Trim().ToUpperInvariant(),
                    SystemQty = l.SystemQty,
                    CountedQty = null,
                    UnitCost = l.UnitCost,
                    VarianceQty = 0m,
                    VarianceAmount = 0m
                });
            }
        }
        else
        {
            var polQuery = db.ReorderPolicies.AsNoTracking().Where(p => p.IsActive);
            if (!string.IsNullOrWhiteSpace(req?.WarehouseId))
                polQuery = polQuery.Where(p => p.WarehouseId == whId);
            if (abc != "ALL")
                polQuery = polQuery.Where(p => p.AbcClass == abc);

            var policies = await polQuery.OrderBy(p => p.SkuCode).ToListAsync(ct);
            if (policies.Count == 0)
                return BadRequest(new { error = $"Không có SKU nào thuộc kho {whId} (nhóm {abc}) để lập phiên kiểm kê." });

            whName ??= policies[0].WarehouseName;
            var idx = 0;
            foreach (var p in policies)
            {
                idx++;
                lines.Add(new CycleCountLine
                {
                    OrgId = tenant.OrgId,
                    SkuCode = p.SkuCode,
                    SkuName = p.SkuName,
                    BinCode = $"{(p.AbcClass == "A" ? "A" : p.AbcClass == "B" ? "B" : "C")}1-{idx:00}",
                    SystemQty = p.OnHandQty,
                    CountedQty = null,
                    UnitCost = p.UnitCost,
                    VarianceQty = 0m,
                    VarianceAmount = 0m
                });
            }
        }

        if (lines.Count == 0)
            return BadRequest(new { error = "Phiên kiểm kê phải có ít nhất 1 dòng SKU." });

        var now = DateTime.UtcNow;
        var existingCount = await db.CycleCountSessions.IgnoreQueryFilters().CountAsync(ct);
        var code = $"CC-{now:yyyyMMdd}-{existingCount + 1:000}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

        var session = new CycleCountSession
        {
            OrgId = tenant.OrgId,
            Code = code,
            AbcClass = abc,
            WarehouseId = whId,
            WarehouseName = string.IsNullOrWhiteSpace(whName) ? whId : whName,
            BlindMode = blind,
            VarianceValue = 0m,
            Status = "Open",
            CreatedBy = CurrentActor,
            Notes = string.IsNullOrWhiteSpace(req?.Notes)
                ? $"Phiên kiểm kê chu kỳ nhóm {abc} ({(blind ? "Blind Mode — ẩn tồn hệ thống" : "Hiển thị tồn hệ thống")})"
                : req.Notes.Trim(),
            CreatedAtUtc = now,
            Lines = lines
        };

        db.CycleCountSessions.Add(session);
        await db.SaveChangesAsync(ct);

        db.InventoryAuditLogs.Add(new InventoryAuditLog
        {
            OrgId = tenant.OrgId,
            EntityType = "CycleCountSession",
            EntityId = session.Id,
            EntityCode = session.Code,
            Action = blind ? "Khởi tạo phiên kiểm kê mù (Blind)" : "Khởi tạo phiên kiểm kê chuẩn",
            Actor = CurrentActor,
            ActorRole = CurrentActorRole,
            Note = session.Notes ?? "",
            BeforeJson = "{}",
            AfterJson = JsonSerializer.Serialize(new
            {
                status = session.Status,
                blindMode = session.BlindMode,
                abcClass = session.AbcClass,
                warehouseId = session.WarehouseId,
                lineCount = session.Lines.Count
            }, JsonOpts),
            CreatedAtUtc = now
        });
        await db.SaveChangesAsync(ct);

        return Ok(new { ok = true, item = ToSessionDto(session) });
    }

    [HttpPost("cycle-counts/{id:long}/submit-counts")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> SubmitCycleCounts(long id, [FromBody] SubmitCountsRequest req, CancellationToken ct)
    {
        var session = await db.CycleCountSessions
            .Include(s => s.Lines)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (session is null)
            return NotFound(new { error = "Không tìm thấy phiên kiểm kê." });
        if (session.Status is "Posted" or "Cancelled")
            return BadRequest(new { error = $"Phiên kiểm kê {session.Code} đã ở trạng thái {session.Status}, không thể gửi lại số đếm." });

        var counts = req?.Counts ?? [];
        if (counts.Count == 0)
            return BadRequest(new { error = "Cần nhập số lượng kiểm đếm thực tế cho ít nhất 1 dòng." });

        var before = new
        {
            status = session.Status,
            varianceValue = session.VarianceValue,
            countedLines = session.Lines.Count(l => l.CountedQty.HasValue)
        };

        var updatedCount = 0;
        foreach (var item in counts)
        {
            if (item.CountedQty < 0)
                return BadRequest(new { error = $"Số lượng kiểm đếm thực tế của {item.SkuCode ?? item.LineId?.ToString()} không được âm." });

            var line = item.LineId.HasValue
                ? session.Lines.FirstOrDefault(l => l.Id == item.LineId.Value)
                : session.Lines.FirstOrDefault(l => string.Equals(l.SkuCode, item.SkuCode?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (line is null) continue;

            line.CountedQty = item.CountedQty;
            line.VarianceQty = item.CountedQty - line.SystemQty;
            line.VarianceAmount = line.VarianceQty * line.UnitCost;
            if (!string.IsNullOrWhiteSpace(item.Note))
                line.Note = item.Note.Trim();
            updatedCount++;
        }

        if (updatedCount == 0)
            return BadRequest(new { error = "Không khớp dòng SKU nào trong phiên kiểm kê." });

        session.VarianceValue = session.Lines.Sum(l => l.VarianceAmount);
        session.Status = "Submitted";
        if (!string.IsNullOrWhiteSpace(req?.Note))
            session.Notes = req.Note.Trim();

        var after = new
        {
            status = session.Status,
            varianceValue = session.VarianceValue,
            countedLines = session.Lines.Count(l => l.CountedQty.HasValue),
            varianceSkus = session.Lines.Count(l => l.VarianceQty != 0)
        };

        db.InventoryAuditLogs.Add(new InventoryAuditLog
        {
            OrgId = tenant.OrgId,
            EntityType = "CycleCountSession",
            EntityId = session.Id,
            EntityCode = session.Code,
            Action = "Gửi số liệu kiểm đếm thực tế (Mở đối chiếu chênh lệch)",
            Actor = CurrentActor,
            ActorRole = CurrentActorRole,
            Note = req?.Note?.Trim() ?? $"Đã kiểm đếm {updatedCount} dòng SKU.",
            BeforeJson = JsonSerializer.Serialize(before, JsonOpts),
            AfterJson = JsonSerializer.Serialize(after, JsonOpts),
            CreatedAtUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
        return Ok(new { ok = true, item = ToSessionDto(session) });
    }

    [HttpPost("cycle-counts/{id:long}/post-variance")]
    [Authorize(Policy = "HqApprove")]
    public async Task<IActionResult> PostVariance(long id, [FromBody] PostVarianceRequest? req, CancellationToken ct)
    {
        var session = await db.CycleCountSessions
            .Include(s => s.Lines)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (session is null)
            return NotFound(new { error = "Không tìm thấy phiên kiểm kê." });
        if (session.Status == "Posted")
            return BadRequest(new { error = $"Phiên kiểm kê {session.Code} đã được hạch toán chênh lệch trước đó." });
        if (session.Status != "Submitted")
            return BadRequest(new { error = "Cần gửi số lượng kiểm đếm thực tế (Submit Counts) trước khi hạch toán chênh lệch." });

        await using var tx = db.Database.IsRelational() && db.Database.CurrentTransaction == null
            ? await db.Database.BeginTransactionAsync(ct)
            : null;

        var now = DateTime.UtcNow;
        var before = new
        {
            status = session.Status,
            varianceValue = session.VarianceValue,
            postedAtUtc = session.PostedAtUtc?.ToString("O"),
            postedBy = session.PostedBy
        };

        var adjustedPolicies = 0;
        var ledgerEntriesCreated = 0;
        var adjustmentNotes = new List<string>();

        foreach (var line in session.Lines)
        {
            var policy = await db.ReorderPolicies
                .FirstOrDefaultAsync(p => p.SkuCode == line.SkuCode && p.WarehouseId == session.WarehouseId, ct)
                ?? await db.ReorderPolicies.FirstOrDefaultAsync(p => p.SkuCode == line.SkuCode, ct);

            if (policy != null)
            {
                var beforeOnHand = policy.OnHandQty;
                policy.OnHandQty = Math.Max(0m, policy.OnHandQty + line.VarianceQty);
                policy.UpdatedAtUtc = now;
                adjustedPolicies++;

                if (line.VarianceQty != 0m)
                {
                    adjustmentNotes.Add($"{line.SkuCode}: {beforeOnHand:0.##} -> {policy.OnHandQty:0.##}");
                }
            }

            if (line.VarianceQty != 0m)
            {
                var product = await db.Products.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.SKU == line.SkuCode && p.IsActive, ct);
                if (product != null)
                {
                    var absQty = Math.Max(1, (int)Math.Abs(Math.Round(line.VarianceQty)));
                    db.StockTransactions.Add(new StockTransaction
                    {
                        OrgId = tenant.OrgId,
                        ProductId = product.Id,
                        Type = line.VarianceQty > 0m ? TransactionType.In : TransactionType.Out,
                        Quantity = absQty,
                        RefNo = session.Code,
                        Note = $"Hạch toán kiểm kê {session.Code} ({line.BinCode}): chênh lệch {line.VarianceQty:+0.##;-0.##;0}",
                        CreatedBy = CurrentActor,
                        CreatedAt = DateTime.UtcNow
                    });
                    ledgerEntriesCreated++;
                }
            }
        }

        session.Status = "Posted";
        session.PostedAtUtc = now;
        session.PostedBy = CurrentActor;
        if (!string.IsNullOrWhiteSpace(req?.Note))
            session.Notes = req.Note.Trim();

        var after = new
        {
            status = session.Status,
            varianceValue = session.VarianceValue,
            postedAtUtc = now.ToString("O"),
            postedBy = CurrentActor,
            adjustedPoliciesCount = adjustedPolicies,
            ledgerEntriesCreated,
            adjustments = string.Join("; ", adjustmentNotes)
        };

        db.InventoryAuditLogs.Add(new InventoryAuditLog
        {
            OrgId = tenant.OrgId,
            EntityType = "CycleCountSession",
            EntityId = session.Id,
            EntityCode = session.Code,
            Action = "Hạch toán chênh lệch & Cập nhật sổ kho",
            Actor = CurrentActor,
            ActorRole = CurrentActorRole,
            Note = string.IsNullOrWhiteSpace(req?.Note)
                ? $"Điều chỉnh {adjustedPolicies} SKU ({ledgerEntriesCreated} bút toán sổ kho)."
                : req.Note.Trim(),
            BeforeJson = JsonSerializer.Serialize(before, JsonOpts),
            AfterJson = JsonSerializer.Serialize(after, JsonOpts),
            CreatedAtUtc = now
        });

        await db.SaveChangesAsync(ct);
        if (tx != null) await tx.CommitAsync(ct);

        return Ok(new
        {
            ok = true,
            item = ToSessionDto(session),
            adjustedPoliciesCount = adjustedPolicies,
            ledgerEntriesCreated
        });
    }

    [HttpGet("cycle-counts/{id:long}/audit")]
    public async Task<IActionResult> GetCycleCountAudit(long id, CancellationToken ct)
    {
        var session = await db.CycleCountSessions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (session is null)
            return NotFound(new { error = "Không tìm thấy phiên kiểm kê." });

        var logs = await db.InventoryAuditLogs
            .AsNoTracking()
            .Where(l => l.EntityType == "CycleCountSession" && l.EntityId == id)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);

        return Ok(new
        {
            sessionId = session.Id,
            code = session.Code,
            warehouseName = session.WarehouseName,
            entries = logs.Select(l => new
            {
                id = l.Id,
                actionLabel = l.Action,
                actor = l.Actor,
                actorRole = l.ActorRole,
                timestamp = l.CreatedAtUtc.ToString("O"),
                note = l.Note,
                before = ParseJsonObject(l.BeforeJson),
                after = ParseJsonObject(l.AfterJson)
            }).ToList()
        });
    }

    [HttpGet("replenishment/audit/{policyId:long}")]
    public async Task<IActionResult> GetPolicyAudit(long policyId, CancellationToken ct)
    {
        var policy = await db.ReorderPolicies.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == policyId, ct);
        if (policy is null)
            return NotFound(new { error = "Không tìm thấy quy tắc SKU." });

        var logs = await db.InventoryAuditLogs
            .AsNoTracking()
            .Where(l => l.EntityType == "ReorderPolicy" && l.EntityId == policyId)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);

        return Ok(new
        {
            policyId = policy.Id,
            skuCode = policy.SkuCode,
            skuName = policy.SkuName,
            entries = logs.Select(l => new
            {
                id = l.Id,
                actionLabel = l.Action,
                actor = l.Actor,
                actorRole = l.ActorRole,
                timestamp = l.CreatedAtUtc.ToString("O"),
                note = l.Note,
                before = ParseJsonObject(l.BeforeJson),
                after = ParseJsonObject(l.AfterJson)
            }).ToList()
        });
    }

    // ── Helpers ──

    private static ReorderPolicyDto ToPolicyDto(ReorderPolicy p)
    {
        var netAvailable = p.OnHandQty + p.OnOrderQty - p.ReservedQty;
        var isBelowRop = netAvailable < p.MinQty;
        var availableNow = Math.Max(0m, p.OnHandQty - p.ReservedQty);
        var demand = p.DailyDemandAvg > 0m ? p.DailyDemandAvg : Math.Max(0.5m, p.SafetyStock / Math.Max(1, p.LeadTimeDays));
        var daysOfSupply = Math.Round(availableNow / demand, 1);
        var suggestedQty = isBelowRop ? Math.Max(0m, p.MaxQty - netAvailable) : 0m;
        var estimatedCost = suggestedQty * p.UnitCost;
        var isCritical = isBelowRop && daysOfSupply < p.LeadTimeDays;

        return new ReorderPolicyDto(
            p.Id,
            p.SkuCode,
            p.SkuName,
            p.WarehouseId,
            p.WarehouseName,
            p.OnHandQty,
            p.OnOrderQty,
            p.ReservedQty,
            netAvailable,
            p.MinQty,
            p.MaxQty,
            p.SafetyStock,
            p.LeadTimeDays,
            p.DailyDemandAvg,
            p.UnitCost,
            daysOfSupply,
            suggestedQty,
            estimatedCost,
            isBelowRop,
            isCritical,
            p.PreferredSupplierId,
            p.PreferredSupplierName,
            p.AbcClass,
            p.IsActive,
            p.UpdatedAtUtc);
    }

    private static object ToDraftPoDto(ReplenishmentOrderDraft d)
    {
        JsonElement lines;
        try
        {
            lines = JsonSerializer.Deserialize<JsonElement>(string.IsNullOrWhiteSpace(d.LinesJson) ? "[]" : d.LinesJson);
        }
        catch
        {
            lines = JsonSerializer.Deserialize<JsonElement>("[]");
        }

        return new
        {
            id = d.Id,
            poCode = d.PoCode,
            preferredSupplierId = d.PreferredSupplierId,
            preferredSupplierName = d.PreferredSupplierName,
            warehouseId = d.WarehouseId,
            warehouseName = d.WarehouseName,
            status = d.Status,
            totalSkus = d.TotalSkus,
            totalQty = d.TotalQty,
            estimatedAmount = d.EstimatedAmount,
            lines,
            note = d.Note,
            createdBy = d.CreatedBy,
            createdAtUtc = d.CreatedAtUtc
        };
    }

    private static CycleCountSessionDto ToSessionDto(CycleCountSession s)
    {
        var hideSystemQty = s.BlindMode && string.Equals(s.Status, "Open", StringComparison.OrdinalIgnoreCase);
        var sortedLines = s.Lines
            .OrderBy(l => l.BinCode)
            .ThenBy(l => l.SkuCode)
            .Select(l => new CycleCountLineDto(
                l.Id,
                l.SessionId,
                l.SkuCode,
                l.SkuName,
                l.BinCode,
                hideSystemQty ? null : l.SystemQty,
                l.CountedQty,
                l.UnitCost,
                hideSystemQty ? null : l.VarianceQty,
                hideSystemQty ? null : l.VarianceAmount,
                l.Note,
                hideSystemQty))
            .ToList();

        return new CycleCountSessionDto(
            s.Id,
            s.Code,
            s.AbcClass,
            s.WarehouseId,
            s.WarehouseName,
            s.BlindMode,
            hideSystemQty ? 0m : s.VarianceValue,
            s.Status,
            s.CreatedBy,
            s.PostedBy,
            s.Notes,
            s.CreatedAtUtc,
            s.PostedAtUtc,
            hideSystemQty,
            sortedLines.Count,
            sortedLines.Count(l => l.CountedQty.HasValue),
            sortedLines);
    }

    public sealed record CycleCountLineDto(
        long Id,
        long SessionId,
        string SkuCode,
        string SkuName,
        string BinCode,
        decimal? SystemQty,
        decimal? CountedQty,
        decimal UnitCost,
        decimal? VarianceQty,
        decimal? VarianceAmount,
        string? Note,
        bool SystemQtyHidden);

    public sealed record CycleCountSessionDto(
        long Id,
        string Code,
        string AbcClass,
        string WarehouseId,
        string WarehouseName,
        bool BlindMode,
        decimal VarianceValue,
        string Status,
        string CreatedBy,
        string? PostedBy,
        string? Notes,
        DateTime CreatedAtUtc,
        DateTime? PostedAtUtc,
        bool IsSystemQtyHidden,
        int TotalLines,
        int CountedLines,
        List<CycleCountLineDto> Lines);

    private static string? ValidatePolicyRequest(UpsertReorderPolicyRequest? req, bool isUpdate = false)
    {
        if (req is null) return "Dữ liệu không hợp lệ.";
        if (!isUpdate && string.IsNullOrWhiteSpace(req.SkuCode)) return "Cần nhập mã SKU.";
        if (!isUpdate && string.IsNullOrWhiteSpace(req.SkuName)) return "Cần nhập tên hàng hóa / SKU.";
        if (!isUpdate && string.IsNullOrWhiteSpace(req.PreferredSupplierId)) return "Cần chọn nhà cung cấp ưu tiên.";
        if (req.MinQty < 0) return "Mức tồn tối thiểu (MinQty) không được âm.";
        if (req.MaxQty < req.MinQty) return "Mức tồn tối đa (MaxQty) phải lớn hơn hoặc bằng MinQty.";
        if (req.SafetyStock < 0) return "Tồn an toàn (SafetyStock) không được âm.";
        if (req.OnHandQty < 0 || req.OnOrderQty < 0 || req.ReservedQty < 0) return "Số lượng tồn/đặt/giữ chỗ không được âm.";
        return null;
    }

    private static string NormalizeAbc(string? abc)
    {
        var v = (abc ?? "B").Trim().ToUpperInvariant();
        return v is "A" or "B" or "C" ? v : "B";
    }

    private static Dictionary<string, object?> ParseJsonObject(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
            var dict = new Dictionary<string, object?>();
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return dict;
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                dict[prop.Name] = prop.Value.ValueKind switch
                {
                    JsonValueKind.String => prop.Value.GetString(),
                    JsonValueKind.Number => prop.Value.TryGetInt64(out var l) ? l : prop.Value.GetDecimal(),
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    JsonValueKind.Null => null,
                    _ => prop.Value.GetRawText()
                };
            }
            return dict;
        }
        catch
        {
            return new Dictionary<string, object?>();
        }
    }
}
