using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public sealed record GenealogyNodeDto(
    string NodeCode,
    string NodeName,
    string NodeType,
    int TierIndex,
    string TierLabelVi,
    string Direction,
    int Hops,
    string LotCode,
    string? SerialOrVin,
    string SkuOrModelCode,
    string SkuOrModelName,
    string LocationCode,
    string LocationName,
    decimal Quantity,
    string Unit,
    bool IsQuarantined,
    long? QuarantineCampaignId);

public sealed record GenealogyEdgeDto(
    long Id,
    string EdgeCode,
    string FromNodeCode,
    string FromNodeName,
    string FromNodeType,
    string ToNodeCode,
    string ToNodeName,
    string ToNodeType,
    string RelationType,
    string LotCode,
    string? SerialOrVin,
    string SkuOrModelCode,
    string SkuOrModelName,
    string LocationCode,
    string LocationName,
    decimal Quantity,
    string Unit,
    string DocumentCode,
    bool IsQuarantined,
    long? QuarantineCampaignId,
    DateTime? QuarantinedAtUtc,
    DateTime MovedAtUtc);

public sealed record BlastRadiusSummaryDto(
    int TotalNodes,
    int TotalEdges,
    decimal AffectedQty,
    int HqBatchesCount,
    int WarehouseLotsCount,
    int DistributorDeliveriesCount,
    int DealerInventoriesCount,
    int RetailConsumersCount,
    int QuarantinedNodesCount,
    int QuarantinedEdgesCount,
    List<string> AffectedDealers,
    List<string> AffectedConsumers,
    List<string> AffectedWarehouses);

public sealed record RecallCampaignDto(
    long Id,
    string CampaignCode,
    string Title,
    string TargetLotOrSerial,
    string RootLotCode,
    string Severity,
    string Status,
    string Reason,
    int AffectedNodesCount,
    int AffectedEdgesCount,
    decimal AffectedQty,
    int AffectedDealersCount,
    int AffectedConsumersCount,
    int QuarantinedEdgesCount,
    BlastRadiusSummaryDto? BlastRadius,
    List<string> AffectedNodeCodes,
    string SimulatedBy,
    string? QuarantinedBy,
    string? QuarantineNote,
    DateTime SimulatedAtUtc,
    DateTime? QuarantinedAtUtc);

public sealed record GenealogyTraceResultDto(
    string Query,
    string RootLotCode,
    List<string> MatchedNodeCodes,
    List<GenealogyNodeDto> Nodes,
    List<GenealogyEdgeDto> Edges,
    BlastRadiusSummaryDto BlastRadius,
    List<RecallCampaignDto> RelatedCampaigns);

public sealed record SimulateRecallRequest(
    string? TargetLotOrSerial,
    string? Title,
    string? Severity,
    string? Reason);

public sealed record QuarantineRecallRequest(string? Note);

public interface ILotGenealogyService
{
    Task<object> GetOverviewAsync(string? q = null, CancellationToken ct = default);
    Task<GenealogyTraceResultDto?> TraceGenealogyAsync(string lotOrSerial, CancellationToken ct = default);
    Task<List<RecallCampaignDto>> ListCampaignsAsync(CancellationToken ct = default);
    Task<(RecallCampaignDto? Campaign, GenealogyTraceResultDto? Trace, string? Error)> SimulateRecallAsync(
        SimulateRecallRequest req, string actor, string actorRole, CancellationToken ct = default);
    Task<(RecallCampaignDto? Campaign, GenealogyTraceResultDto? Trace, string? Error)> QuarantineCampaignAsync(
        long campaignId, QuarantineRecallRequest? req, string actor, string actorRole, CancellationToken ct = default);
}

public sealed class LotGenealogyService(
    AppDbContext db,
    ITenantContext tenant,
    IAuditTrailService auditService,
    ILogger<LotGenealogyService> logger) : ILotGenealogyService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private static readonly Dictionary<string, (int TierIndex, string LabelVi)> StageMeta = new(StringComparer.OrdinalIgnoreCase)
    {
        ["HQ_BATCH"] = (0, "Lô Nhà máy / HQ Batch"),
        ["WAREHOUSE_LOT"] = (1, "Lô Kho Trung tâm"),
        ["DISTRIBUTOR_DELIVERY"] = (2, "Phiếu Giao Nhà phân phối"),
        ["DEALER_INVENTORY"] = (3, "Tồn kho Đại lý"),
        ["RETAIL_CONSUMER"] = (4, "Khách hàng Bán lẻ")
    };

    public async Task<object> GetOverviewAsync(string? q = null, CancellationToken ct = default)
    {
        var edges = await db.LotGenealogyEdges.AsNoTracking()
            .OrderBy(e => e.MovedAtUtc)
            .ThenBy(e => e.Id)
            .ToListAsync(ct);

        IEnumerable<LotGenealogyEdge> filtered = edges;
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            filtered = filtered.Where(e =>
                e.LotCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (e.SerialOrVin?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                e.FromNodeCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                e.ToNodeCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                e.SkuOrModelCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                e.SkuOrModelName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                e.DocumentCode.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        var list = filtered.ToList();
        var quickSeeds = edges
            .GroupBy(e => e.LotCode)
            .Select(g => new
            {
                lotCode = g.Key,
                skuOrModelCode = g.First().SkuOrModelCode,
                skuOrModelName = g.First().SkuOrModelName,
                sampleSerial = g.Select(x => x.SerialOrVin).FirstOrDefault(s => !string.IsNullOrWhiteSpace(s)),
                edgeCount = g.Count(),
                quarantinedCount = g.Count(x => x.IsQuarantined)
            })
            .OrderBy(x => x.lotCode)
            .ToList();

        var campaigns = await ListCampaignsAsync(ct);

        return new
        {
            totalEdges = edges.Count,
            quarantinedEdges = edges.Count(e => e.IsQuarantined),
            distinctLots = quickSeeds.Count,
            quickSeeds,
            edges = list.Select(ToEdgeDto).ToList(),
            campaigns
        };
    }

    public async Task<GenealogyTraceResultDto?> TraceGenealogyAsync(string lotOrSerial, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(lotOrSerial)) return null;
        var query = lotOrSerial.Trim();

        var allEdges = await db.LotGenealogyEdges.AsNoTracking()
            .OrderBy(e => e.MovedAtUtc)
            .ThenBy(e => e.Id)
            .ToListAsync(ct);

        if (allEdges.Count == 0) return null;

        // 1. Resolve matched starting nodes (exact code/VIN/Lot first, then substring fallback)
        var matchedNodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var e in allEdges)
        {
            if (string.Equals(e.FromNodeCode, query, StringComparison.OrdinalIgnoreCase))
                matchedNodes.Add(e.FromNodeCode);
            if (string.Equals(e.ToNodeCode, query, StringComparison.OrdinalIgnoreCase))
                matchedNodes.Add(e.ToNodeCode);
            if (!string.IsNullOrWhiteSpace(e.SerialOrVin) &&
                string.Equals(e.SerialOrVin, query, StringComparison.OrdinalIgnoreCase))
                matchedNodes.Add(e.ToNodeCode);
            if (string.Equals(e.DocumentCode, query, StringComparison.OrdinalIgnoreCase))
                matchedNodes.Add(e.ToNodeCode);
        }

        if (matchedNodes.Count == 0)
        {
            var lotMatches = allEdges
                .Where(e => string.Equals(e.LotCode, query, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (lotMatches.Count > 0)
            {
                // Anchor on HQ_BATCH roots of that lot if present, else all fromNodes
                var roots = lotMatches
                    .Where(e => string.Equals(e.FromNodeType, "HQ_BATCH", StringComparison.OrdinalIgnoreCase))
                    .Select(e => e.FromNodeCode)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (roots.Count > 0)
                    foreach (var r in roots) matchedNodes.Add(r);
                else
                    matchedNodes.Add(lotMatches[0].FromNodeCode);
            }
        }

        if (matchedNodes.Count == 0)
        {
            var fuzzy = allEdges.Where(e =>
                e.LotCode.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (e.SerialOrVin?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                e.FromNodeCode.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.ToNodeCode.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.FromNodeName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                e.ToNodeName.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var e in fuzzy)
            {
                if (e.ToNodeCode.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (e.SerialOrVin?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    e.ToNodeName.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    matchedNodes.Add(e.ToNodeCode);
                }
                else
                {
                    matchedNodes.Add(e.FromNodeCode);
                }
            }
        }

        if (matchedNodes.Count == 0) return null;

        // 2. Build forward & backward adjacency lists
        var forwardAdj = new Dictionary<string, List<LotGenealogyEdge>>(StringComparer.OrdinalIgnoreCase);
        var backwardAdj = new Dictionary<string, List<LotGenealogyEdge>>(StringComparer.OrdinalIgnoreCase);

        foreach (var e in allEdges)
        {
            if (!forwardAdj.TryGetValue(e.FromNodeCode, out var fList))
            {
                fList = [];
                forwardAdj[e.FromNodeCode] = fList;
            }
            fList.Add(e);

            if (!backwardAdj.TryGetValue(e.ToNodeCode, out var bList))
            {
                bList = [];
                backwardAdj[e.ToNodeCode] = bList;
            }
            bList.Add(e);
        }

        var nodeHop = new Dictionary<string, (string Direction, int Hops)>(StringComparer.OrdinalIgnoreCase);
        var visitedEdgeIds = new HashSet<long>();

        // 3. Backward BFS (upstream to HQ_BATCH)
        var backQueue = new Queue<(string Node, int Hops)>();
        foreach (var start in matchedNodes)
        {
            nodeHop[start] = ("origin", 0);
            backQueue.Enqueue((start, 0));
        }

        while (backQueue.Count > 0)
        {
            var (curr, hops) = backQueue.Dequeue();
            if (!backwardAdj.TryGetValue(curr, out var inEdges)) continue;
            foreach (var edge in inEdges)
            {
                visitedEdgeIds.Add(edge.Id);
                if (!nodeHop.ContainsKey(edge.FromNodeCode))
                {
                    nodeHop[edge.FromNodeCode] = ("upstream", hops - 1);
                    backQueue.Enqueue((edge.FromNodeCode, hops - 1));
                }
            }
        }

        // 4. Forward BFS (downstream to RETAIL_CONSUMER)
        var fwdQueue = new Queue<(string Node, int Hops)>();
        foreach (var start in matchedNodes)
            fwdQueue.Enqueue((start, 0));

        while (fwdQueue.Count > 0)
        {
            var (curr, hops) = fwdQueue.Dequeue();
            if (!forwardAdj.TryGetValue(curr, out var outEdges)) continue;
            foreach (var edge in outEdges)
            {
                visitedEdgeIds.Add(edge.Id);
                if (!nodeHop.ContainsKey(edge.ToNodeCode))
                {
                    nodeHop[edge.ToNodeCode] = ("downstream", hops + 1);
                    fwdQueue.Enqueue((edge.ToNodeCode, hops + 1));
                }
            }
        }

        var subgraphEdges = allEdges
            .Where(e => visitedEdgeIds.Contains(e.Id) ||
                        (nodeHop.ContainsKey(e.FromNodeCode) && nodeHop.ContainsKey(e.ToNodeCode)))
            .OrderBy(e => GetTierIndex(e.FromNodeType))
            .ThenBy(e => e.MovedAtUtc)
            .ToList();

        // Construct node dictionary from edges
        var nodeMap = new Dictionary<string, GenealogyNodeDto>(StringComparer.OrdinalIgnoreCase);

        foreach (var edge in subgraphEdges)
        {
            EnsureNode(nodeMap, edge.FromNodeCode, edge.FromNodeName, edge.FromNodeType, edge, isFrom: true, nodeHop, subgraphEdges);
            EnsureNode(nodeMap, edge.ToNodeCode, edge.ToNodeName, edge.ToNodeType, edge, isFrom: false, nodeHop, subgraphEdges);
        }

        // Handle isolated edge case if matched node has no edges (shouldn't happen since matched from edges)
        var nodes = nodeMap.Values
            .OrderBy(n => n.TierIndex)
            .ThenBy(n => n.Hops)
            .ThenBy(n => n.NodeCode)
            .ToList();

        var edgeDtos = subgraphEdges.Select(ToEdgeDto).ToList();
        var rootLotCode = subgraphEdges.Select(e => e.LotCode).FirstOrDefault(s => !string.IsNullOrWhiteSpace(s)) ?? query;

        var blastRadius = ComputeBlastRadius(nodes, edgeDtos);

        var campaigns = await db.RecallCampaigns.AsNoTracking()
            .Where(c => c.RootLotCode == rootLotCode || c.TargetLotOrSerial == query)
            .OrderByDescending(c => c.Id)
            .ToListAsync(ct);

        return new GenealogyTraceResultDto(
            Query: query,
            RootLotCode: rootLotCode,
            MatchedNodeCodes: matchedNodes.OrderBy(x => x).ToList(),
            Nodes: nodes,
            Edges: edgeDtos,
            BlastRadius: blastRadius,
            RelatedCampaigns: campaigns.Select(ToCampaignDto).ToList());
    }

    public async Task<List<RecallCampaignDto>> ListCampaignsAsync(CancellationToken ct = default)
    {
        var list = await db.RecallCampaigns.AsNoTracking()
            .OrderByDescending(c => c.SimulatedAtUtc)
            .ThenByDescending(c => c.Id)
            .ToListAsync(ct);
        return list.Select(ToCampaignDto).ToList();
    }

    public async Task<(RecallCampaignDto? Campaign, GenealogyTraceResultDto? Trace, string? Error)> SimulateRecallAsync(
        SimulateRecallRequest req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TargetLotOrSerial))
            return (null, null, "Cần nhập mã lô (Lot), mã nút hoặc số VIN/Serial cần mô phỏng thu hồi.");

        var trace = await TraceGenealogyAsync(req.TargetLotOrSerial.Trim(), ct);
        if (trace is null || trace.Nodes.Count == 0)
            return (null, null, $"Không tìm thấy dữ liệu phả hệ cho mã '{req.TargetLotOrSerial.Trim()}'.");

        var severity = NormalizeSeverity(req.Severity);
        var now = DateTime.UtcNow;
        var campaignCode = $"RCL-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
        var title = string.IsNullOrWhiteSpace(req.Title)
            ? $"Mô phỏng thu hồi {trace.RootLotCode} ({trace.Query})"
            : req.Title.Trim();
        var reason = string.IsNullOrWhiteSpace(req.Reason)
            ? $"Kiểm tra phạm vi ảnh hưởng (Blast Radius) từ nguồn {trace.Query} trên chuỗi cung ứng."
            : req.Reason.Trim();

        var nodeCodes = trace.Nodes.Select(n => n.NodeCode).Distinct().ToList();
        var campaign = new RecallCampaign
        {
            OrgId = tenant.OrgId,
            CampaignCode = campaignCode,
            Title = title,
            TargetLotOrSerial = trace.Query,
            RootLotCode = trace.RootLotCode,
            Severity = severity,
            Status = "Simulated",
            Reason = reason,
            AffectedNodesCount = trace.BlastRadius.TotalNodes,
            AffectedEdgesCount = trace.BlastRadius.TotalEdges,
            AffectedQty = trace.BlastRadius.AffectedQty,
            AffectedDealersCount = trace.BlastRadius.AffectedDealers.Count,
            AffectedConsumersCount = trace.BlastRadius.AffectedConsumers.Count,
            QuarantinedEdgesCount = trace.BlastRadius.QuarantinedEdgesCount,
            BlastRadiusJson = JsonSerializer.Serialize(trace.BlastRadius, JsonOpts),
            AffectedNodeCodesJson = JsonSerializer.Serialize(nodeCodes, JsonOpts),
            SimulatedBy = actor,
            SimulatedAtUtc = now
        };

        db.RecallCampaigns.Add(campaign);
        await db.SaveChangesAsync(ct);

        await auditService.RecordAsync(
            entityType: "RecallCampaign",
            entityId: campaign.Id.ToString(),
            entityCode: campaign.CampaignCode,
            entityTitle: campaign.Title,
            action: "SimulateRecall",
            actor: actor,
            actorRole: actorRole,
            sourceModule: "RecallSimulation",
            note: $"Mô phỏng thu hồi đa chặng cho {trace.Query} ({trace.BlastRadius.TotalNodes} nút, {trace.BlastRadius.AffectedQty} đơn vị).",
            beforeObj: new { status = "None", targetLotOrSerial = trace.Query },
            afterObj: new
            {
                status = campaign.Status,
                severity = campaign.Severity,
                targetLotOrSerial = campaign.TargetLotOrSerial,
                affectedNodesCount = campaign.AffectedNodesCount,
                affectedQty = campaign.AffectedQty,
                affectedDealers = trace.BlastRadius.AffectedDealers.Count,
                affectedConsumers = trace.BlastRadius.AffectedConsumers.Count
            },
            restorable: false,
            ct: ct);

        var refreshedTrace = await TraceGenealogyAsync(trace.Query, ct);
        return (ToCampaignDto(campaign), refreshedTrace ?? trace, null);
    }

    public async Task<(RecallCampaignDto? Campaign, GenealogyTraceResultDto? Trace, string? Error)> QuarantineCampaignAsync(
        long campaignId,
        QuarantineRecallRequest? req,
        string actor,
        string actorRole,
        CancellationToken ct = default)
    {
        var campaign = await db.RecallCampaigns.FirstOrDefaultAsync(c => c.Id == campaignId, ct);
        if (campaign is null)
            return (null, null, "Không tìm thấy chiến dịch mô phỏng thu hồi.");

        var nodeCodes = ParseStringList(campaign.AffectedNodeCodesJson);
        if (nodeCodes.Count == 0)
        {
            var traceCheck = await TraceGenealogyAsync(campaign.TargetLotOrSerial, ct);
            if (traceCheck != null)
                nodeCodes = traceCheck.Nodes.Select(n => n.NodeCode).Distinct().ToList();
        }

        var nodeSet = new HashSet<string>(nodeCodes, StringComparer.OrdinalIgnoreCase);

        var useTx = db.Database.IsRelational();
        await using var tx = useTx ? await db.Database.BeginTransactionAsync(ct) : null;

        var candidateEdges = await db.LotGenealogyEdges
            .Where(e => e.LotCode == campaign.RootLotCode ||
                        nodeSet.Contains(e.FromNodeCode) ||
                        nodeSet.Contains(e.ToNodeCode))
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var prevStatus = campaign.Status;
        var prevQuarantined = campaign.QuarantinedEdgesCount;

        var newlyLocked = 0;
        foreach (var edge in candidateEdges)
        {
            if (nodeSet.Count == 0 || nodeSet.Contains(edge.FromNodeCode) || nodeSet.Contains(edge.ToNodeCode))
            {
                if (!edge.IsQuarantined) newlyLocked++;
                edge.IsQuarantined = true;
                edge.QuarantineCampaignId = campaign.Id;
                edge.QuarantinedAtUtc ??= now;
            }
        }

        campaign.Status = "Quarantined";
        campaign.QuarantinedBy = actor;
        campaign.QuarantinedAtUtc = now;
        campaign.QuarantineNote = string.IsNullOrWhiteSpace(req?.Note)
            ? $"Khóa cách ly 1-click toàn bộ chuỗi phân phối lô {campaign.RootLotCode} ({candidateEdges.Count} tuyến)."
            : req.Note.Trim();
        campaign.QuarantinedEdgesCount = candidateEdges.Count;

        await db.SaveChangesAsync(ct);
        if (tx != null) await tx.CommitAsync(ct);

        await auditService.RecordAsync(
            entityType: "RecallCampaign",
            entityId: campaign.Id.ToString(),
            entityCode: campaign.CampaignCode,
            entityTitle: campaign.Title,
            action: "QuarantineHold",
            actor: actor,
            actorRole: actorRole,
            sourceModule: "RecallSimulation",
            note: campaign.QuarantineNote ?? "Kích hoạt lệnh cách ly lô hàng.",
            beforeObj: new
            {
                status = prevStatus,
                quarantinedEdgesCount = prevQuarantined,
                quarantinedBy = (string?)null
            },
            afterObj: new
            {
                status = campaign.Status,
                quarantinedEdgesCount = campaign.QuarantinedEdgesCount,
                newlyLockedEdges = newlyLocked,
                quarantinedBy = campaign.QuarantinedBy,
                quarantinedAtUtc = now.ToString("O"),
                quarantineNote = campaign.QuarantineNote
            },
            restorable: true,
            ct: ct);

        var refreshed = await TraceGenealogyAsync(campaign.TargetLotOrSerial, ct);
        return (ToCampaignDto(campaign), refreshed, null);
    }

    private static void EnsureNode(
        Dictionary<string, GenealogyNodeDto> nodeMap,
        string nodeCode,
        string nodeName,
        string nodeType,
        LotGenealogyEdge edge,
        bool isFrom,
        Dictionary<string, (string Direction, int Hops)> nodeHop,
        List<LotGenealogyEdge> subgraphEdges)
    {
        if (nodeMap.ContainsKey(nodeCode)) return;

        var (tierIdx, tierLabel) = StageMeta.TryGetValue(nodeType, out var meta)
            ? meta
            : (2, nodeType);

        var (dir, hops) = nodeHop.TryGetValue(nodeCode, out var info)
            ? info
            : ("downstream", 1);

        var touching = subgraphEdges
            .Where(x => string.Equals(x.FromNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(x.ToNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var isQuarantined = touching.Any(x => x.IsQuarantined);
        var qCampId = touching.Select(x => x.QuarantineCampaignId).FirstOrDefault(x => x.HasValue);

        // Prefer incoming edge for location/quantity on downstream nodes, outgoing on root
        var repEdge = !isFrom
            ? edge
            : (touching.FirstOrDefault(x => string.Equals(x.ToNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase)) ?? edge);

        var qty = string.Equals(repEdge.ToNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase)
            ? repEdge.Quantity
            : touching.Where(x => string.Equals(x.FromNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase)).Sum(x => x.Quantity);

        var locCode = string.Equals(repEdge.ToNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase)
            ? repEdge.LocationCode
            : "HQ-PLANT";
        var locName = string.Equals(repEdge.ToNodeCode, nodeCode, StringComparison.OrdinalIgnoreCase)
            ? repEdge.LocationName
            : "Nhà máy Lắp ráp & Tổng kho HQ";

        nodeMap[nodeCode] = new GenealogyNodeDto(
            NodeCode: nodeCode,
            NodeName: nodeName,
            NodeType: nodeType,
            TierIndex: tierIdx,
            TierLabelVi: tierLabel,
            Direction: dir,
            Hops: hops,
            LotCode: repEdge.LotCode,
            SerialOrVin: repEdge.SerialOrVin,
            SkuOrModelCode: repEdge.SkuOrModelCode,
            SkuOrModelName: repEdge.SkuOrModelName,
            LocationCode: locCode,
            LocationName: locName,
            Quantity: qty,
            Unit: repEdge.Unit,
            IsQuarantined: isQuarantined,
            QuarantineCampaignId: qCampId);
    }

    private static BlastRadiusSummaryDto ComputeBlastRadius(List<GenealogyNodeDto> nodes, List<GenealogyEdgeDto> edges)
    {
        var hqCount = nodes.Count(n => string.Equals(n.NodeType, "HQ_BATCH", StringComparison.OrdinalIgnoreCase));
        var whCount = nodes.Count(n => string.Equals(n.NodeType, "WAREHOUSE_LOT", StringComparison.OrdinalIgnoreCase));
        var distCount = nodes.Count(n => string.Equals(n.NodeType, "DISTRIBUTOR_DELIVERY", StringComparison.OrdinalIgnoreCase));
        var dealerNodes = nodes.Where(n => string.Equals(n.NodeType, "DEALER_INVENTORY", StringComparison.OrdinalIgnoreCase)).ToList();
        var consumerNodes = nodes.Where(n => string.Equals(n.NodeType, "RETAIL_CONSUMER", StringComparison.OrdinalIgnoreCase)).ToList();
        var whNodes = nodes.Where(n => string.Equals(n.NodeType, "WAREHOUSE_LOT", StringComparison.OrdinalIgnoreCase)).ToList();

        // AffectedQty: sum of terminal or batch quantities without double-counting across tiers
        var rootNodes = nodes.Where(n => string.Equals(n.NodeType, "HQ_BATCH", StringComparison.OrdinalIgnoreCase)).ToList();
        var affectedQty = rootNodes.Count > 0
            ? rootNodes.Sum(n => n.Quantity)
            : (edges.Count > 0 ? edges.Max(e => e.Quantity) : 0m);

        return new BlastRadiusSummaryDto(
            TotalNodes: nodes.Count,
            TotalEdges: edges.Count,
            AffectedQty: affectedQty,
            HqBatchesCount: hqCount,
            WarehouseLotsCount: whCount,
            DistributorDeliveriesCount: distCount,
            DealerInventoriesCount: dealerNodes.Count,
            RetailConsumersCount: consumerNodes.Count,
            QuarantinedNodesCount: nodes.Count(n => n.IsQuarantined),
            QuarantinedEdgesCount: edges.Count(e => e.IsQuarantined),
            AffectedDealers: dealerNodes.Select(d => $"{d.LocationCode} · {d.LocationName}").Distinct().ToList(),
            AffectedConsumers: consumerNodes.Select(c => $"{c.NodeCode} · {c.NodeName}").Distinct().ToList(),
            AffectedWarehouses: whNodes.Select(w => $"{w.LocationCode} · {w.LocationName}").Distinct().ToList());
    }

    private static int GetTierIndex(string nodeType) =>
        StageMeta.TryGetValue(nodeType, out var meta) ? meta.TierIndex : 2;

    private static string NormalizeSeverity(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "High";
        return s.Trim().ToLowerInvariant() switch
        {
            "critical" => "Critical",
            "medium" => "Medium",
            "low" => "Low",
            _ => "High"
        };
    }

    private static GenealogyEdgeDto ToEdgeDto(LotGenealogyEdge e) => new(
        e.Id,
        e.EdgeCode,
        e.FromNodeCode,
        e.FromNodeName,
        e.FromNodeType,
        e.ToNodeCode,
        e.ToNodeName,
        e.ToNodeType,
        e.RelationType,
        e.LotCode,
        e.SerialOrVin,
        e.SkuOrModelCode,
        e.SkuOrModelName,
        e.LocationCode,
        e.LocationName,
        e.Quantity,
        e.Unit,
        e.DocumentCode,
        e.IsQuarantined,
        e.QuarantineCampaignId,
        e.QuarantinedAtUtc,
        e.MovedAtUtc);

    private RecallCampaignDto ToCampaignDto(RecallCampaign c)
    {
        BlastRadiusSummaryDto? blast = null;
        if (!string.IsNullOrWhiteSpace(c.BlastRadiusJson) && c.BlastRadiusJson != "{}")
        {
            try
            {
                blast = JsonSerializer.Deserialize<BlastRadiusSummaryDto>(c.BlastRadiusJson, JsonOpts);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Không thể giải mã BlastRadiusJson của chiến dịch {CampaignCode}.", c.CampaignCode);
            }
        }

        return new RecallCampaignDto(
            c.Id,
            c.CampaignCode,
            c.Title,
            c.TargetLotOrSerial,
            c.RootLotCode,
            c.Severity,
            c.Status,
            c.Reason,
            c.AffectedNodesCount,
            c.AffectedEdgesCount,
            c.AffectedQty,
            c.AffectedDealersCount,
            c.AffectedConsumersCount,
            c.QuarantinedEdgesCount,
            blast,
            ParseStringList(c.AffectedNodeCodesJson),
            c.SimulatedBy,
            c.QuarantinedBy,
            c.QuarantineNote,
            c.SimulatedAtUtc,
            c.QuarantinedAtUtc);
    }

    private List<string> ParseStringList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, JsonOpts) ?? [];
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Không thể giải mã danh sách chuỗi JSON.");
            return [];
        }
    }
}
