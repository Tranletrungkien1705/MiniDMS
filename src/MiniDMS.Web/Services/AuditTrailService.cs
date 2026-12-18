using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public sealed record AuditFieldChangeDto(
    string Field,
    string Label,
    string? OldValue,
    string? NewValue,
    string Status);

public sealed record AuditEntryListItemDto(
    long Id,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityCode,
    string EntityTitle,
    string Action,
    string Actor,
    string ActorRole,
    string SourceModule,
    string Note,
    int ChangedFieldsCount,
    bool Restorable,
    DateTime CreatedAtUtc,
    List<AuditFieldChangeDto> FieldChanges);

public sealed record AuditDiffDetailDto(
    long Id,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityCode,
    string EntityTitle,
    string Action,
    string Actor,
    string ActorRole,
    string SourceModule,
    string Note,
    DateTime CreatedAtUtc,
    string BeforeJson,
    string AfterJson,
    Dictionary<string, object?> Before,
    Dictionary<string, object?> After,
    List<AuditFieldChangeDto> FieldChanges,
    int ChangedFieldsCount,
    bool Restorable);

public sealed record AuditRestorePreviewDto(
    bool IsDryRun,
    long EntryId,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityCode,
    string EntityTitle,
    string TargetAction,
    DateTime TargetCreatedAtUtc,
    bool CanRestore,
    int NewerEntriesCount,
    List<string> Warnings,
    Dictionary<string, object?> CurrentSnapshot,
    Dictionary<string, object?> TargetBeforeSnapshot,
    List<AuditFieldChangeDto> RevertChanges);

public sealed record AuditListQuery(
    string? EntityType = null,
    string? EntityCode = null,
    string? Actor = null,
    string? Action = null,
    string? Keyword = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null,
    int Page = 1,
    int PageSize = 20);

public interface IAuditTrailService
{
    Task<object> ListAsync(AuditListQuery query, CancellationToken ct = default);
    Task<AuditDiffDetailDto?> GetDiffAsync(long entryId, CancellationToken ct = default);
    Task<AuditRestorePreviewDto?> PreviewRestoreAsync(long entryId, CancellationToken ct = default);
    Task<EntityAuditLog> RecordAsync(
        string entityType,
        string entityId,
        string entityCode,
        string entityTitle,
        string action,
        string actor,
        string actorRole,
        string sourceModule,
        string note,
        object? beforeObj,
        object? afterObj,
        bool restorable = true,
        CancellationToken ct = default);
    List<AuditFieldChangeDto> ComputeFieldDiffs(
        Dictionary<string, object?> beforeMap,
        Dictionary<string, object?> afterMap);
}

public sealed class AuditTrailService(
    AppDbContext db,
    ITenantContext tenant,
    ILogger<AuditTrailService> logger) : IAuditTrailService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, string> DefaultFieldLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["status"] = "Trạng thái",
        ["sorStatus"] = "Trạng thái đơn hàng",
        ["vinStatus"] = "Trạng thái VIN",
        ["carStatus"] = "Trạng thái xe",
        ["paymentStatus"] = "Trạng thái thanh toán",
        ["approvedQtyTotal"] = "Tổng SL đã duyệt",
        ["requestedQtyTotal"] = "Tổng SL yêu cầu",
        ["dealerCode"] = "Mã đại lý",
        ["dealerName"] = "Tên đại lý",
        ["modelCode"] = "Mã dòng xe",
        ["specCode"] = "Mã đặc tả (Spec)",
        ["colorCode"] = "Mã màu",
        ["vin"] = "Số khung (VIN)",
        ["engineNo"] = "Số máy",
        ["unitPriceActual"] = "Đơn giá thực tế",
        ["totalAmount"] = "Tổng giá trị",
        ["onHandQty"] = "Tồn kho vật lý",
        ["onOrderQty"] = "Đang đặt hàng",
        ["reservedQty"] = "Đã giữ chỗ",
        ["minQty"] = "Ngưỡng đặt hàng lại (ROP)",
        ["maxQty"] = "Mức tồn tối đa",
        ["safetyStock"] = "Tồn an toàn",
        ["quarantinedEdgesCount"] = "Số tuyến đã cách ly",
        ["affectedQty"] = "Số lượng ảnh hưởng",
        ["severity"] = "Mức độ nghiêm trọng",
        ["quarantinedBy"] = "Người thực thi cách ly",
        ["quarantinedAtUtc"] = "Thời điểm cách ly",
        ["quarantineNote"] = "Ghi chú cách ly",
        ["blindMode"] = "Chế độ kiểm kê mù",
        ["varianceValue"] = "Giá trị chênh lệch",
        ["postedBy"] = "Người hạch toán",
        ["postedAtUtc"] = "Thời điểm hạch toán",
        ["warehouseId"] = "Mã kho",
        ["storageCode"] = "Mã kho lưu trữ",
        ["note"] = "Ghi chú",
        ["remark"] = "Diễn giải",
        ["isActive"] = "Đang kích hoạt"
    };

    public async Task<object> ListAsync(AuditListQuery query, CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 5, 100);

        var q = db.EntityAuditLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.EntityType))
        {
            var et = query.EntityType.Trim();
            q = q.Where(x => x.EntityType == et);
        }
        if (!string.IsNullOrWhiteSpace(query.EntityCode))
        {
            var ec = query.EntityCode.Trim();
            q = q.Where(x => x.EntityCode.Contains(ec) || x.EntityId.Contains(ec));
        }
        if (!string.IsNullOrWhiteSpace(query.Actor))
        {
            var actor = query.Actor.Trim();
            q = q.Where(x => x.Actor.Contains(actor));
        }
        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            var act = query.Action.Trim();
            q = q.Where(x => x.Action == act);
        }
        if (query.FromUtc.HasValue)
            q = q.Where(x => x.CreatedAtUtc >= query.FromUtc.Value);
        if (query.ToUtc.HasValue)
            q = q.Where(x => x.CreatedAtUtc <= query.ToUtc.Value);
        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim().ToLowerInvariant();
            q = q.Where(x =>
                x.EntryCode.ToLower().Contains(kw) ||
                x.EntityCode.ToLower().Contains(kw) ||
                x.EntityTitle.ToLower().Contains(kw) ||
                x.EntityType.ToLower().Contains(kw) ||
                x.Actor.ToLower().Contains(kw) ||
                x.Action.ToLower().Contains(kw) ||
                x.Note.ToLower().Contains(kw) ||
                x.FieldChangesJson.ToLower().Contains(kw));
        }

        var total = await q.CountAsync(ct);
        var rows = await q
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var allStats = await db.EntityAuditLogs.AsNoTracking()
            .Select(x => new { x.EntityType, x.Action, x.Actor, x.ChangedFieldsCount, x.Restorable })
            .ToListAsync(ct);

        var items = rows.Select(r =>
        {
            var diffs = DeserializeFieldChanges(r.FieldChangesJson, r.BeforeJson, r.AfterJson);
            return new AuditEntryListItemDto(
                r.Id,
                r.EntryCode,
                r.EntityType,
                r.EntityId,
                r.EntityCode,
                r.EntityTitle,
                r.Action,
                r.Actor,
                r.ActorRole,
                r.SourceModule,
                r.Note,
                r.ChangedFieldsCount > 0 ? r.ChangedFieldsCount : diffs.Count(d => d.Status != "unchanged"),
                r.Restorable,
                r.CreatedAtUtc,
                diffs);
        }).ToList();

        return new
        {
            items,
            total,
            page,
            pageSize,
            totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)),
            summary = new
            {
                totalEntries = allStats.Count,
                totalChangedFields = allStats.Sum(x => x.ChangedFieldsCount),
                restorableCount = allStats.Count(x => x.Restorable),
                distinctEntities = allStats.Select(x => x.EntityType).Distinct().Count(),
                distinctActors = allStats.Select(x => x.Actor).Distinct().Count()
            },
            facets = new
            {
                entityTypes = allStats.Select(x => x.EntityType).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList(),
                actions = allStats.Select(x => x.Action).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList(),
                actors = allStats.Select(x => x.Actor).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList()
            }
        };
    }

    public async Task<AuditDiffDetailDto?> GetDiffAsync(long entryId, CancellationToken ct = default)
    {
        var entry = await db.EntityAuditLogs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == entryId, ct);
        if (entry is null) return null;

        var beforeMap = ParseJsonObject(entry.BeforeJson);
        var afterMap = ParseJsonObject(entry.AfterJson);
        var diffs = ComputeFieldDiffs(beforeMap, afterMap);

        return new AuditDiffDetailDto(
            entry.Id,
            entry.EntryCode,
            entry.EntityType,
            entry.EntityId,
            entry.EntityCode,
            entry.EntityTitle,
            entry.Action,
            entry.Actor,
            entry.ActorRole,
            entry.SourceModule,
            entry.Note,
            entry.CreatedAtUtc,
            entry.BeforeJson,
            entry.AfterJson,
            beforeMap,
            afterMap,
            diffs,
            diffs.Count(d => d.Status != "unchanged"),
            entry.Restorable);
    }

    public async Task<AuditRestorePreviewDto?> PreviewRestoreAsync(long entryId, CancellationToken ct = default)
    {
        var target = await db.EntityAuditLogs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == entryId, ct);
        if (target is null) return null;

        var targetBefore = ParseJsonObject(target.BeforeJson);
        var targetAfter = ParseJsonObject(target.AfterJson);

        var newerEntries = await db.EntityAuditLogs.AsNoTracking()
            .Where(x => x.EntityType == target.EntityType &&
                        x.EntityId == target.EntityId &&
                        (x.CreatedAtUtc > target.CreatedAtUtc || (x.CreatedAtUtc == target.CreatedAtUtc && x.Id > target.Id)))
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var currentSnapshot = newerEntries.Count > 0
            ? ParseJsonObject(newerEntries[0].AfterJson)
            : targetAfter;

        var revertDiffs = ComputeFieldDiffs(currentSnapshot, targetBefore);
        var warnings = new List<string>();
        if (!target.Restorable)
            warnings.Add("Bản ghi này thuộc thao tác khởi tạo hoặc đã khóa sổ kế toán/hạch toán nên không cho phép khôi phục trực tiếp.");
        if (targetBefore.Count == 0)
            warnings.Add("Ảnh chụp trước thay đổi (BeforeJson) đang rỗng — đây là sự kiện tạo mới, khôi phục sẽ tương đương vô hiệu hóa bản ghi.");
        if (newerEntries.Count > 0)
            warnings.Add($"Đã có {newerEntries.Count} bản ghi thay đổi mới hơn sau mốc thời gian này (gần nhất bởi {newerEntries[0].Actor} lúc {newerEntries[0].CreatedAtUtc:dd/MM/yyyy HH:mm} UTC).");

        var canRestore = target.Restorable && targetBefore.Count > 0;

        return new AuditRestorePreviewDto(
            IsDryRun: true,
            EntryId: target.Id,
            EntryCode: target.EntryCode,
            EntityType: target.EntityType,
            EntityId: target.EntityId,
            EntityCode: target.EntityCode,
            EntityTitle: target.EntityTitle,
            TargetAction: target.Action,
            TargetCreatedAtUtc: target.CreatedAtUtc,
            CanRestore: canRestore,
            NewerEntriesCount: newerEntries.Count,
            Warnings: warnings,
            CurrentSnapshot: currentSnapshot,
            TargetBeforeSnapshot: targetBefore,
            RevertChanges: revertDiffs);
    }

    public async Task<EntityAuditLog> RecordAsync(
        string entityType,
        string entityId,
        string entityCode,
        string entityTitle,
        string action,
        string actor,
        string actorRole,
        string sourceModule,
        string note,
        object? beforeObj,
        object? afterObj,
        bool restorable = true,
        CancellationToken ct = default)
    {
        var beforeJson = beforeObj is string bs ? bs : JsonSerializer.Serialize(beforeObj ?? new { }, JsonOpts);
        var afterJson = afterObj is string asStr ? asStr : JsonSerializer.Serialize(afterObj ?? new { }, JsonOpts);
        var beforeMap = ParseJsonObject(beforeJson);
        var afterMap = ParseJsonObject(afterJson);
        var diffs = ComputeFieldDiffs(beforeMap, afterMap);
        var changedCount = diffs.Count(d => d.Status != "unchanged");

        var entry = new EntityAuditLog
        {
            OrgId = tenant.OrgId,
            EntryCode = $"AUD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            EntityType = entityType,
            EntityId = entityId,
            EntityCode = entityCode,
            EntityTitle = entityTitle,
            Action = action,
            Actor = string.IsNullOrWhiteSpace(actor) ? "system" : actor,
            ActorRole = actorRole,
            SourceModule = sourceModule,
            Note = note,
            BeforeJson = beforeJson,
            AfterJson = afterJson,
            FieldChangesJson = JsonSerializer.Serialize(diffs, JsonOpts),
            ChangedFieldsCount = changedCount,
            Restorable = restorable,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.EntityAuditLogs.Add(entry);
        await db.SaveChangesAsync(ct);
        return entry;
    }

    public List<AuditFieldChangeDto> ComputeFieldDiffs(
        Dictionary<string, object?> beforeMap,
        Dictionary<string, object?> afterMap)
    {
        var allKeys = beforeMap.Keys
            .Concat(afterMap.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var result = new List<AuditFieldChangeDto>(allKeys.Count);
        foreach (var key in allKeys)
        {
            beforeMap.TryGetValue(key, out var beforeVal);
            afterMap.TryGetValue(key, out var afterVal);

            var oldText = FormatScalar(beforeVal);
            var newText = FormatScalar(afterVal);
            var oldNorm = JsonSerializer.Serialize(beforeVal, JsonOpts);
            var newNorm = JsonSerializer.Serialize(afterVal, JsonOpts);

            string status;
            if (oldNorm == newNorm)
            {
                status = "unchanged";
            }
            else if (IsMissing(beforeVal) && !IsMissing(afterVal))
            {
                status = "added";
            }
            else if (!IsMissing(beforeVal) && IsMissing(afterVal))
            {
                status = "removed";
            }
            else
            {
                status = "changed";
            }

            var label = DefaultFieldLabels.TryGetValue(key, out var mapped) ? mapped : key;
            result.Add(new AuditFieldChangeDto(key, label, oldText, newText, status));
        }

        return result;
    }

    private List<AuditFieldChangeDto> DeserializeFieldChanges(string? fieldChangesJson, string beforeJson, string afterJson)
    {
        if (!string.IsNullOrWhiteSpace(fieldChangesJson) && fieldChangesJson != "[]")
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<AuditFieldChangeDto>>(fieldChangesJson, JsonOpts);
                if (parsed is { Count: > 0 }) return parsed;
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Không thể giải mã FieldChangesJson, tự động tính lại từ Before/After.");
            }
        }
        return ComputeFieldDiffs(ParseJsonObject(beforeJson), ParseJsonObject(afterJson));
    }

    public Dictionary<string, object?> ParseJsonObject(string? json)
    {
        var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(json)) return dict;
        try
        {
            using var doc = JsonDocument.Parse(json);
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
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Dữ liệu JSON audit không hợp lệ khi phân tích snapshot.");
        }
        return dict;
    }

    private static bool IsMissing(object? val) =>
        val is null || (val is string s && string.IsNullOrWhiteSpace(s));

    private static string? FormatScalar(object? val)
    {
        if (val is null) return null;
        return val switch
        {
            bool b => b ? "Có (true)" : "Không (false)",
            decimal d => d.ToString("G", CultureInfo.InvariantCulture),
            double dbl => dbl.ToString("G", CultureInfo.InvariantCulture),
            long l => l.ToString(CultureInfo.InvariantCulture),
            int i => i.ToString(CultureInfo.InvariantCulture),
            string s => s,
            _ => val.ToString()
        };
    }
}
