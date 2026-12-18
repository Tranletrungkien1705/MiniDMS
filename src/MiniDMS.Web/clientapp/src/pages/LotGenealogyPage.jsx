import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  AlertTriangle,
  ArrowRight,
  CheckCircle2,
  GitBranch,
  Lock,
  Play,
  RefreshCw,
  Search,
  ShieldAlert,
  Truck,
  UserCheck,
  Warehouse,
} from 'lucide-react'
import { apiFetch, exportTableFile, fmtDateTime, fmtNum } from '../api'
import {
  VinaEmptyState,
  VinaKpiStrip,
  VinaListToolbar,
  useVinaPageExport,
} from '../vinacore-ui'

const STAGES = [
  { key: 'HQ_BATCH', label: '1. Lô Nhà máy / HQ Batch', short: 'HQ Batch', color: '#1d4ed8', bg: '#eff6ff', bd: '#bfdbfe' },
  { key: 'WAREHOUSE_LOT', label: '2. Lô Kho Trung tâm', short: 'Kho TT', color: '#0f766e', bg: '#f0fdfa', bd: '#99f6e4' },
  { key: 'DISTRIBUTOR_DELIVERY', label: '3. Giao Nhà phân phối', short: 'Điều phối', color: '#7c3aed', bg: '#f5f3ff', bd: '#ddd6fe' },
  { key: 'DEALER_INVENTORY', label: '4. Tồn kho Đại lý', short: 'Đại lý', color: '#b45309', bg: '#fffbeb', bd: '#fde68a' },
  { key: 'RETAIL_CONSUMER', label: '5. Khách hàng Bán lẻ', short: 'Khách hàng', color: '#047857', bg: '#ecfdf5', bd: '#a7f3d0' },
]

const SEVERITY_META = {
  Critical: { label: 'Nghiêm trọng (Critical)', cls: 'danger' },
  High: { label: 'Cao (High)', cls: 'warning' },
  Medium: { label: 'Trung bình (Medium)', cls: 'info' },
  Low: { label: 'Thấp (Low)', cls: 'secondary' },
}

const CAMPAIGN_STATUS_META = {
  Simulated: { label: 'Đã mô phỏng (Chờ khóa)', cls: 'warning' },
  Quarantined: { label: 'Đã cách ly (Quarantined)', cls: 'danger' },
  Released: { label: 'Đã gỡ cách ly', cls: 'success' },
}

function BlastRadiusSummary({ trace }) {
  if (!trace?.blastRadius) return null
  const br = trace.blastRadius
  return (
    <div className="card" style={{ marginBottom: 16 }}>
      <div className="card-header" style={{ marginBottom: 12 }}>
        <h3 className="card-title">
          <ShieldAlert size={18} style={{ color: br.quarantinedEdgesCount > 0 ? '#dc2626' : '#d97706' }} />
          <span>Phạm vi Ảnh hưởng Đa chặng (Blast Radius) · {trace.rootLotCode}</span>
        </h3>
        <div className="row" style={{ gap: 8 }}>
          <span className="badge info">Truy vấn: {trace.query}</span>
          {br.quarantinedEdgesCount > 0 ? (
            <span className="badge danger">
              <Lock size={12} /> {br.quarantinedEdgesCount}/{br.totalEdges} tuyến đã cách ly
            </span>
          ) : (
            <span className="badge success">Chưa kích hoạt cách ly</span>
          )}
        </div>
      </div>

      <div className="kpi-grid" style={{ marginBottom: 12 }}>
        <div className="kpi">
          <div className="kpi-top">
            <span className="kpi-label">Tổng nút trong chuỗi</span>
            <span className="kpi-icon"><GitBranch size={16} /></span>
          </div>
          <div className="kpi-val">{fmtNum(br.totalNodes)}</div>
          <div className="kpi-sub"><span>{fmtNum(br.totalEdges)} chặng vận chuyển</span></div>
        </div>
        <div className="kpi">
          <div className="kpi-top">
            <span className="kpi-label">Tổng lượng hàng ảnh hưởng</span>
            <span className="kpi-icon"><Warehouse size={16} /></span>
          </div>
          <div className="kpi-val">{fmtNum(br.affectedQty)}</div>
          <div className="kpi-sub"><span>{br.hqBatchesCount} lô HQ · {br.warehouseLotsCount} lô kho</span></div>
        </div>
        <div className="kpi">
          <div className="kpi-top">
            <span className="kpi-label">Đại lý &amp; Điều phối</span>
            <span className="kpi-icon"><Truck size={16} /></span>
          </div>
          <div className="kpi-val">{fmtNum(br.dealerInventoriesCount)}</div>
          <div className="kpi-sub"><span>{br.distributorDeliveriesCount} chuyến điều phối</span></div>
        </div>
        <div className="kpi">
          <div className="kpi-top">
            <span className="kpi-label">Khách hàng Bán lẻ</span>
            <span className="kpi-icon"><UserCheck size={16} /></span>
          </div>
          <div className="kpi-val">{fmtNum(br.retailConsumersCount)}</div>
          <div className="kpi-sub"><span>{br.quarantinedNodesCount} nút đang khóa cách ly</span></div>
        </div>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(min(100%, 240px), 1fr))', gap: 10 }}>
        <div className="dl-item">
          <span className="k">Kho trung tâm liên quan ({br.affectedWarehouses?.length || 0})</span>
          <div style={{ marginTop: 4, fontSize: 12.5 }}>
            {(br.affectedWarehouses || []).length > 0
              ? br.affectedWarehouses.map((w) => <div key={w}>• {w}</div>)
              : <span className="muted">Không có kho trung tâm</span>}
          </div>
        </div>
        <div className="dl-item">
          <span className="k">Đại lý đang giữ hàng ({br.affectedDealers?.length || 0})</span>
          <div style={{ marginTop: 4, fontSize: 12.5 }}>
            {(br.affectedDealers || []).length > 0
              ? br.affectedDealers.map((d) => <div key={d}>• {d}</div>)
              : <span className="muted">Chưa phân bổ tới đại lý</span>}
          </div>
        </div>
        <div className="dl-item">
          <span className="k">Khách hàng đã bàn giao ({br.affectedConsumers?.length || 0})</span>
          <div style={{ marginTop: 4, fontSize: 12.5 }}>
            {(br.affectedConsumers || []).length > 0
              ? br.affectedConsumers.map((c) => <div key={c}>• {c}</div>)
              : <span className="muted">Chưa phát sinh bàn giao lẻ</span>}
          </div>
        </div>
      </div>
    </div>
  )
}

function GenealogyGraph({ trace, selectedNodeCode, onSelectNode, onTraceNode }) {
  if (!trace || !trace.nodes || trace.nodes.length === 0) {
    return (
      <VinaEmptyState
        title="Chưa có dữ liệu sơ đồ phả hệ"
        description="Chọn một mã lô (Lot) hoặc nhập số VIN/Serial ở thanh tìm kiếm để truy vết ngược và xuôi dòng."
      />
    )
  }

  const matchedSet = new Set((trace.matchedNodeCodes || []).map((x) => x.toUpperCase()))

  return (
    <div className="card" style={{ marginBottom: 16 }}>
      <div className="card-header" style={{ marginBottom: 12 }}>
        <h3 className="card-title">
          <GitBranch size={18} style={{ color: 'var(--brand)' }} />
          <span>Sơ đồ Phả hệ 5 Chặng (BFS Forward &amp; Backward)</span>
        </h3>
        <div className="row" style={{ gap: 8, fontSize: 12 }}>
          <span className="badge primary">Điểm truy vết gốc</span>
          <span className="badge info">Ngược dòng (Upstream)</span>
          <span className="badge secondary">Xuôi dòng (Downstream)</span>
          <span className="badge danger">Đã cách ly</span>
        </div>
      </div>

      <div style={{ overflowX: 'auto', maxWidth: '100%', paddingBottom: 8 }}>
        <div
          style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(5, minmax(215px, 1fr))',
            gap: 12,
            minWidth: 1080,
          }}
        >
          {STAGES.map((stage) => {
            const stageNodes = trace.nodes.filter((n) => n.nodeType === stage.key)
            return (
              <div
                key={stage.key}
                style={{
                  background: '#f8fafc',
                  border: `1px solid ${stage.bd}`,
                  borderRadius: 12,
                  padding: 10,
                  display: 'flex',
                  flexDirection: 'column',
                  gap: 8,
                  minWidth: 0,
                }}
              >
                <div
                  style={{
                    background: stage.bg,
                    border: `1px solid ${stage.bd}`,
                    color: stage.color,
                    borderRadius: 8,
                    padding: '6px 9px',
                    fontSize: 12,
                    fontWeight: 700,
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    gap: 6,
                  }}
                >
                  <span>{stage.label}</span>
                  <span className="mono">{stageNodes.length}</span>
                </div>

                {stageNodes.length === 0 ? (
                  <div className="muted" style={{ fontSize: 12, padding: '12px 6px', textAlign: 'center' }}>
                    Không có nút ở chặng này
                  </div>
                ) : (
                  stageNodes.map((n) => {
                    const isOrigin = matchedSet.has(n.nodeCode.toUpperCase())
                    const isSelected = selectedNodeCode === n.nodeCode
                    const borderColor = n.isQuarantined
                      ? '#ef4444'
                      : isSelected
                        ? '#00703c'
                        : isOrigin
                          ? '#0284c7'
                          : '#e2e8f0'
                    return (
                      <div
                        key={n.nodeCode}
                        role="button"
                        tabIndex={0}
                        onClick={() => onSelectNode(n)}
                        onKeyDown={(e) => {
                          if (e.key === 'Enter' || e.key === ' ') {
                            e.preventDefault()
                            onSelectNode(n)
                          }
                        }}
                        style={{
                          background: n.isQuarantined ? '#fef2f2' : '#ffffff',
                          border: `2px solid ${borderColor}`,
                          borderRadius: 10,
                          padding: 10,
                          cursor: 'pointer',
                          boxShadow: isSelected ? '0 0 0 3px rgba(0, 112, 60, 0.16)' : '0 1px 2px rgba(15,23,42,0.04)',
                          display: 'flex',
                          flexDirection: 'column',
                          gap: 5,
                        }}
                      >
                        <div className="row" style={{ justifyContent: 'space-between', gap: 4 }}>
                          <span className="mono" style={{ fontSize: 11.5, fontWeight: 700, color: '#0f172a', wordBreak: 'break-all' }}>
                            {n.nodeCode}
                          </span>
                          {n.isQuarantined && (
                            <span className="badge danger" style={{ fontSize: 10, padding: '1px 6px' }}>
                              <Lock size={10} /> Cách ly
                            </span>
                          )}
                        </div>
                        <div style={{ fontSize: 12.5, fontWeight: 700, color: '#1e293b', lineHeight: 1.35 }}>
                          {n.nodeName}
                        </div>
                        <div className="muted" style={{ fontSize: 11.5 }}>
                          {n.locationName || n.locationCode}
                        </div>
                        <div className="row" style={{ justifyContent: 'space-between', fontSize: 11.5, marginTop: 2 }}>
                          <span className="mono" style={{ fontWeight: 700 }}>
                            {fmtNum(n.quantity)} {n.unit}
                          </span>
                          <span className={`badge ${isOrigin ? 'primary' : n.direction === 'upstream' ? 'info' : 'secondary'}`} style={{ fontSize: 10, padding: '1px 6px' }}>
                            {isOrigin ? 'Gốc (0 hop)' : `${n.hops > 0 ? `+${n.hops}` : n.hops} hop`}
                          </span>
                        </div>
                        {n.serialOrVin && (
                          <div className="mono muted" style={{ fontSize: 11 }}>
                            VIN/SN: {n.serialOrVin}
                          </div>
                        )}
                        <button
                          type="button"
                          className="btn ghost xs"
                          style={{ marginTop: 3, width: '100%' }}
                          onClick={(ev) => {
                            ev.stopPropagation()
                            onTraceNode(n.nodeCode)
                          }}
                        >
                          <Search size={12} /> Truy từ nút này
                        </button>
                      </div>
                    )
                  })
                )}
              </div>
            )
          })}
        </div>
      </div>

      {/* Tuyến liên kết chi tiết trong đồ thị */}
      <div style={{ marginTop: 14 }}>
        <div style={{ fontWeight: 700, fontSize: 13, marginBottom: 8 }}>
          Các chặng dịch chuyển trong đồ thị ({trace.edges?.length || 0} cạnh)
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã cạnh</th>
                <th>Từ nút (Nguồn)</th>
                <th></th>
                <th>Đến nút (Đích)</th>
                <th>Chứng từ</th>
                <th className="right">Số lượng</th>
                <th>Thời điểm</th>
                <th>Cách ly</th>
              </tr>
            </thead>
            <tbody>
              {(trace.edges || []).map((e) => (
                <tr key={e.id}>
                  <td className="mono" style={{ fontWeight: 700 }}>{e.edgeCode}</td>
                  <td>
                    <div style={{ fontWeight: 600 }}>{e.fromNodeName}</div>
                    <div className="mono muted" style={{ fontSize: 11 }}>{e.fromNodeCode}</div>
                  </td>
                  <td className="center"><ArrowRight size={14} style={{ color: '#64748b' }} /></td>
                  <td>
                    <div style={{ fontWeight: 600 }}>{e.toNodeName}</div>
                    <div className="mono muted" style={{ fontSize: 11 }}>{e.toNodeCode}</div>
                  </td>
                  <td className="mono">{e.documentCode || '—'}</td>
                  <td className="right mono">{fmtNum(e.quantity)} {e.unit}</td>
                  <td className="mono muted">{fmtDateTime(e.movedAtUtc)}</td>
                  <td>
                    {e.isQuarantined ? (
                      <span className="badge danger"><Lock size={11} /> Đã cách ly</span>
                    ) : (
                      <span className="badge success">Lưu thông</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}

function RecallSimulator({
  targetLotOrSerial,
  setTargetLotOrSerial,
  title,
  setTitle,
  severity,
  setSeverity,
  reason,
  setReason,
  busy,
  onSimulate,
}) {
  return (
    <div className="card" style={{ marginBottom: 16 }}>
      <div className="card-header" style={{ marginBottom: 12 }}>
        <h3 className="card-title">
          <AlertTriangle size={18} style={{ color: '#d97706' }} />
          <span>Trình Mô phỏng Thu hồi Đa chặng (Recall Simulator)</span>
        </h3>
        <span className="badge warning">Dry-Run Impact · Chưa khóa cho tới khi bấm Quarantine</span>
      </div>

      <form
        onSubmit={(e) => {
          e.preventDefault()
          onSimulate()
        }}
      >
        <div className="form-grid" style={{ marginBottom: 12 }}>
          <div>
            <label>Mã lô (Lot), Nút hoặc Số VIN/Serial mục tiêu *</label>
            <input
              type="text"
              value={targetLotOrSerial}
              onChange={(e) => setTargetLotOrSerial(e.target.value)}
              placeholder="VD: LOT-HQ-2026-TUC-01 hoặc RLMH81BA8SN001001"
              required
            />
          </div>
          <div>
            <label>Tên chiến dịch mô phỏng</label>
            <input
              type="text"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              placeholder="VD: Mô phỏng thu hồi kiểm tra lô Tucson TUC-01"
            />
          </div>
          <div>
            <label>Mức độ nghiêm trọng</label>
            <select value={severity} onChange={(e) => setSeverity(e.target.value)}>
              <option value="Critical">Critical (Khẩn cấp)</option>
              <option value="High">High (Cao)</option>
              <option value="Medium">Medium (Trung bình)</option>
              <option value="Low">Low (Thấp)</option>
            </select>
          </div>
        </div>
        <div style={{ marginBottom: 12 }}>
          <label>Lý do / Giả thuyết thu hồi</label>
          <input
            type="text"
            value={reason}
            onChange={(e) => setReason(e.target.value)}
            placeholder="Nhập nguyên nhân kỹ thuật hoặc cảnh báo QC cần mô phỏng blast radius..."
          />
        </div>
        <div className="row" style={{ justifyContent: 'flex-end', gap: 10 }}>
          <button type="submit" className="btn warning" disabled={busy || !targetLotOrSerial.trim()}>
            <Play size={14} />
            <span>{busy ? 'Đang chạy BFS mô phỏng...' : 'Chạy Mô phỏng Thu hồi (Simulate)'}</span>
          </button>
        </div>
      </form>
    </div>
  )
}

function QuarantineActionModal({ open, campaign, note, setNote, busy, onClose, onConfirm }) {
  if (!open || !campaign) return null
  return (
    <div
      className="modal-bg"
      role="dialog"
      aria-modal="true"
      aria-label={`Khóa cách ly chiến dịch ${campaign.campaignCode}`}
      onClick={onClose}
    >
      <div
        className="modal"
        style={{ maxWidth: 'calc(100vw - 24px)', maxHeight: '90dvh', overflowY: 'auto' }}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="modal-head">
          <h2>Xác nhận Khóa Cách ly (1-Click Quarantine Hold)</h2>
          <button type="button" className="btn ghost xs" onClick={onClose} aria-label="Đóng">✕</button>
        </div>
        <div className="modal-body">
          <div className="flash err" style={{ marginBottom: 12 }}>
            <div>
              <strong>Cảnh báo thao tác cách ly:</strong> Toàn bộ các tuyến lưu chuyển và tồn kho thuộc lô{' '}
              <span className="mono">{campaign.rootLotCode}</span> sẽ chuyển sang trạng thái{' '}
              <strong>ĐÃ CÁCH LY (Quarantined)</strong> và ghi vào nhật ký kiểm toán.
            </div>
          </div>

          <div className="dl">
            <div className="dl-item">
              <span className="k">Mã chiến dịch</span>
              <span className="v mono">{campaign.campaignCode}</span>
            </div>
            <div className="dl-item">
              <span className="k">Mục tiêu</span>
              <span className="v mono">{campaign.targetLotOrSerial}</span>
            </div>
            <div className="dl-item">
              <span className="k">Nút ảnh hưởng</span>
              <span className="v mono">{fmtNum(campaign.affectedNodesCount)} nút ({fmtNum(campaign.affectedQty)} ĐV)</span>
            </div>
            <div className="dl-item">
              <span className="k">Đại lý / Khách hàng</span>
              <span className="v mono">{campaign.affectedDealersCount} ĐL · {campaign.affectedConsumersCount} KH</span>
            </div>
          </div>

          <div>
            <label>Lý do / Chỉ thị khóa cách ly</label>
            <textarea
              rows={3}
              value={note}
              onChange={(e) => setNote(e.target.value)}
              placeholder="VD: Khóa xuất kho khẩn cấp và thông báo đại lý giữ xe kiểm tra..."
            />
          </div>
        </div>
        <div className="modal-foot">
          <button type="button" className="btn ghost sm" onClick={onClose} disabled={busy}>Hủy</button>
          <button type="button" className="btn danger sm" onClick={onConfirm} disabled={busy}>
            <Lock size={14} />
            <span>{busy ? 'Đang khóa cách ly...' : 'Xác nhận Khóa Cách ly Ngay'}</span>
          </button>
        </div>
      </div>
    </div>
  )
}

export default function LotGenealogyPage({ defaultTab = 'genealogy' }) {
  const [tab, setTab] = useState(defaultTab)
  const [queryInput, setQueryInput] = useState('LOT-HQ-2026-TUC-01')
  const [overview, setOverview] = useState(null)
  const [trace, setTrace] = useState(null)
  const [selectedNode, setSelectedNode] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [flash, setFlash] = useState(null)

  // Simulator state
  const [simTarget, setSimTarget] = useState('LOT-HQ-2026-TUC-01')
  const [simTitle, setSimTitle] = useState('')
  const [simSeverity, setSimSeverity] = useState('High')
  const [simReason, setSimReason] = useState('')

  // Quarantine modal state
  const [quarantineTarget, setQuarantineTarget] = useState(null)
  const [quarantineNote, setQuarantineNote] = useState('')

  useEffect(() => {
    setTab(defaultTab)
  }, [defaultTab])

  const loadTrace = useCallback(async (target) => {
    const code = (target || '').trim()
    if (!code) return
    setLoading(true)
    try {
      const [ov, tr] = await Promise.all([
        apiFetch('/trace/genealogy'),
        apiFetch(`/trace/genealogy/${encodeURIComponent(code)}`),
      ])
      setOverview(ov)
      setTrace(tr)
      setSelectedNode(tr?.nodes?.[0] || null)
      setSimTarget(code)
      setFlash(null)
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Không thể tải dữ liệu truy vết phả hệ.' })
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadTrace('LOT-HQ-2026-TUC-01')
  }, [loadTrace])

  const campaigns = useMemo(() => overview?.campaigns || [], [overview])

  const exportConfig = useMemo(() => {
    const edges = trace?.edges || []
    return {
      title: `Phả hệ Lô & Thu hồi · ${trace?.rootLotCode || 'MiniDMS'}`,
      onExportExcel: async () => {
        await exportTableFile('xlsx', {
          title: `Phả hệ Lô ${trace?.rootLotCode || ''}`,
          sheetName: 'LotGenealogy',
          fileName: `MiniDMS_LotGenealogy_${trace?.rootLotCode || 'All'}.xlsx`,
          columns: ['Mã cạnh', 'Từ nút', 'Loại nguồn', 'Đến nút', 'Loại đích', 'Lô', 'VIN/Serial', 'Chứng từ', 'SL', 'Trạng thái'],
          rows: edges.map((e) => [
            e.edgeCode,
            `${e.fromNodeCode} - ${e.fromNodeName}`,
            e.fromNodeType,
            `${e.toNodeCode} - ${e.toNodeName}`,
            e.toNodeType,
            e.lotCode,
            e.serialOrVin || '—',
            e.documentCode || '—',
            `${e.quantity} ${e.unit}`,
            e.isQuarantined ? 'Đã cách ly' : 'Lưu thông',
          ]),
        })
      },
      onExportPdf: async () => {
        await exportTableFile('pdf', {
          title: `Báo cáo Truy vết Phả hệ Lô · ${trace?.rootLotCode || ''}`,
          fileName: `MiniDMS_LotGenealogy_${trace?.rootLotCode || 'All'}.pdf`,
          columns: ['Mã cạnh', 'Từ nút', 'Đến nút', 'Lô / VIN', 'Chứng từ', 'SL', 'Cách ly'],
          rows: edges.map((e) => [
            e.edgeCode,
            e.fromNodeCode,
            e.toNodeCode,
            `${e.lotCode}${e.serialOrVin ? ` / ${e.serialOrVin}` : ''}`,
            e.documentCode || '—',
            `${e.quantity} ${e.unit}`,
            e.isQuarantined ? 'ĐÃ CÁCH LY' : 'Lưu thông',
          ]),
        })
      },
    }
  }, [trace])

  useVinaPageExport(exportConfig)

  const handleSimulate = async () => {
    setBusy(true)
    setFlash(null)
    try {
      const res = await apiFetch('/recalls/simulate', {
        method: 'POST',
        body: {
          targetLotOrSerial: simTarget.trim(),
          title: simTitle.trim() || null,
          severity: simSeverity,
          reason: simReason.trim() || null,
        },
      })
      if (res?.trace) {
        setTrace(res.trace)
        setQueryInput(simTarget.trim())
      }
      const ov = await apiFetch('/trace/genealogy')
      setOverview(ov)
      setTab('recall')
      setFlash({
        ok: true,
        text: `Đã tạo mô phỏng thu hồi ${res?.campaign?.campaignCode || ''} (${res?.campaign?.affectedNodesCount || 0} nút ảnh hưởng).`,
      })
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Mô phỏng thu hồi thất bại.' })
    } finally {
      setBusy(false)
    }
  }

  const handleConfirmQuarantine = async () => {
    if (!quarantineTarget) return
    setBusy(true)
    setFlash(null)
    try {
      const res = await apiFetch(`/recalls/${quarantineTarget.id}/quarantine`, {
        method: 'POST',
        body: { note: quarantineNote.trim() || null },
      })
      if (res?.trace) {
        setTrace(res.trace)
        setQueryInput(res.trace.query || queryInput)
      }
      const ov = await apiFetch('/trace/genealogy')
      setOverview(ov)
      setQuarantineTarget(null)
      setQuarantineNote('')
      setFlash({
        ok: true,
        text: `Đã kích hoạt KHÓA CÁCH LY chiến dịch ${res?.campaign?.campaignCode || ''} (${res?.campaign?.quarantinedEdgesCount || 0} tuyến bị khóa).`,
      })
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Không thể khóa cách ly chiến dịch.' })
    } finally {
      setBusy(false)
    }
  }

  const kpis = useMemo(() => {
    const simulatedCount = campaigns.filter((c) => c.status === 'Simulated').length
    const quarantinedCount = campaigns.filter((c) => c.status === 'Quarantined').length
    return [
      { label: 'Tổng tuyến phả hệ', value: fmtNum(overview?.totalEdges || 0), hint: `${overview?.distinctLots || 0} lô chủ đạo` },
      { label: 'Tuyến đang cách ly', value: fmtNum(overview?.quarantinedEdges || 0), tone: (overview?.quarantinedEdges || 0) > 0 ? 'danger' : 'ok', hint: 'Khóa xuất & bán lẻ' },
      { label: 'Chiến dịch mô phỏng', value: fmtNum(simulatedCount), tone: simulatedCount > 0 ? 'warn' : 'ok', hint: 'Sẵn sàng Quarantine 1-click' },
      { label: 'Chiến dịch đã cách ly', value: fmtNum(quarantinedCount), tone: 'info', hint: `Tổng ${campaigns.length} chiến dịch` },
    ]
  }, [overview, campaigns])

  return (
    <div>
      {flash && (
        <div className={`flash ${flash.ok ? 'ok' : 'err'}`} style={{ marginBottom: 14 }}>
          <span>{flash.text}</span>
          <button type="button" className="btn ghost xs" onClick={() => setFlash(null)}>Đóng</button>
        </div>
      )}

      <VinaKpiStrip items={kpis} />

      <div className="card" style={{ marginBottom: 16 }}>
        <div className="card-header" style={{ marginBottom: 10 }}>
          <h2 className="card-title">
            <GitBranch size={18} style={{ color: 'var(--brand)' }} />
            <span>Truy vết Phả hệ Lô (Lot Genealogy) &amp; Mô phỏng Thu hồi (Mock Recall)</span>
          </h2>
          <div className="row" style={{ gap: 8 }}>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => loadTrace(queryInput)}
              disabled={loading || busy}
            >
              <RefreshCw size={14} /> Làm mới
            </button>
          </div>
        </div>

        <VinaListToolbar
          search={queryInput}
          onSearchChange={setQueryInput}
          searchPlaceholder="Nhập Mã Lô, Số VIN, Serial hoặc Mã chứng từ (VD: LOT-HQ-2026-TUC-01, RLMH81BA8SN001001)..."
          rightSlot={
            <button
              type="button"
              className="btn sm"
              onClick={() => loadTrace(queryInput)}
              disabled={loading || !queryInput.trim()}
            >
              <Search size={14} /> Truy vết BFS
            </button>
          }
        />

        {(overview?.quickSeeds || []).length > 0 && (
          <div className="row" style={{ gap: 6, marginTop: 10, flexWrap: 'wrap' }}>
            <span className="muted" style={{ fontSize: 12 }}>Chọn nhanh lô / VIN mẫu:</span>
            {overview.quickSeeds.map((s) => (
              <button
                key={s.lotCode}
                type="button"
                className={`btn xs ${trace?.rootLotCode === s.lotCode ? '' : 'ghost'}`}
                onClick={() => {
                  setQueryInput(s.lotCode)
                  loadTrace(s.lotCode)
                }}
              >
                <span className="mono">{s.lotCode}</span>
                {s.quarantinedCount > 0 && <Lock size={11} style={{ color: '#fca5a5' }} />}
              </button>
            ))}
            <button
              type="button"
              className="btn xs ghost"
              onClick={() => {
                setQueryInput('RLMH81BA8SN001001')
                loadTrace('RLMH81BA8SN001001')
              }}
            >
              VIN: RLMH81BA8SN001001
            </button>
            <button
              type="button"
              className="btn xs ghost"
              onClick={() => {
                setQueryInput('SN-BRK-2609-01')
                loadTrace('SN-BRK-2609-01')
              }}
            >
              Serial: SN-BRK-2609-01
            </button>
          </div>
        )}
      </div>

      <div className="tabs" style={{ marginBottom: 14 }}>
        <button
          type="button"
          className={`tab-btn ${tab === 'genealogy' ? 'active' : ''}`}
          onClick={() => setTab('genealogy')}
        >
          Sơ đồ Phả hệ &amp; Blast Radius
        </button>
        <button
          type="button"
          className={`tab-btn ${tab === 'recall' ? 'active' : ''}`}
          onClick={() => setTab('recall')}
        >
          Mô phỏng Thu hồi &amp; Cách ly ({campaigns.length})
        </button>
      </div>

      {loading && !trace ? (
        <div className="card" style={{ padding: 24 }}>
          <div className="skel" style={{ width: '50%', marginBottom: 12 }} />
          <div className="skel" style={{ width: '100%', height: 120 }} />
        </div>
      ) : tab === 'genealogy' ? (
        <>
          <BlastRadiusSummary trace={trace} />
          <GenealogyGraph
            trace={trace}
            selectedNodeCode={selectedNode?.nodeCode}
            onSelectNode={setSelectedNode}
            onTraceNode={(code) => {
              setQueryInput(code)
              loadTrace(code)
            }}
          />
          {selectedNode && (
            <div className="card">
              <div className="card-header" style={{ marginBottom: 10 }}>
                <h3 className="card-title">
                  <span>Chi tiết Nút đang chọn · <span className="mono">{selectedNode.nodeCode}</span></span>
                </h3>
                <button
                  type="button"
                  className="btn warning sm"
                  onClick={() => {
                    setSimTarget(selectedNode.nodeCode)
                    setTab('recall')
                  }}
                >
                  <AlertTriangle size={14} /> Mô phỏng thu hồi từ nút này
                </button>
              </div>
              <div className="dl" style={{ marginBottom: 0 }}>
                <div className="dl-item"><span className="k">Tên nút</span><span className="v">{selectedNode.nodeName}</span></div>
                <div className="dl-item"><span className="k">Chặng</span><span className="v">{selectedNode.tierLabelVi}</span></div>
                <div className="dl-item"><span className="k">Vị trí / Đơn vị</span><span className="v">{selectedNode.locationName} ({selectedNode.locationCode})</span></div>
                <div className="dl-item"><span className="k">Số lượng</span><span className="v mono">{fmtNum(selectedNode.quantity)} {selectedNode.unit}</span></div>
                <div className="dl-item"><span className="k">Lô gốc</span><span className="v mono">{selectedNode.lotCode}</span></div>
                <div className="dl-item"><span className="k">VIN / Serial</span><span className="v mono">{selectedNode.serialOrVin || '—'}</span></div>
              </div>
            </div>
          )}
        </>
      ) : (
        <>
          <RecallSimulator
            targetLotOrSerial={simTarget}
            setTargetLotOrSerial={setSimTarget}
            title={simTitle}
            setTitle={setSimTitle}
            severity={simSeverity}
            setSeverity={setSimSeverity}
            reason={simReason}
            setReason={setSimReason}
            busy={busy}
            onSimulate={handleSimulate}
          />

          <BlastRadiusSummary trace={trace} />

          <div className="card">
            <div className="card-header" style={{ marginBottom: 12 }}>
              <h3 className="card-title">
                <ShieldAlert size={18} style={{ color: 'var(--brand)' }} />
                <span>Danh sách Chiến dịch Mô phỏng &amp; Cách ly Thu hồi ({campaigns.length})</span>
              </h3>
            </div>
            {campaigns.length === 0 ? (
              <VinaEmptyState
                title="Chưa có chiến dịch thu hồi nào"
                description="Sử dụng biểu mẫu bên trên để chạy mô phỏng thu hồi cho một mã lô hoặc số VIN."
              />
            ) : (
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Mã chiến dịch</th>
                      <th>Tiêu đề &amp; Lý do</th>
                      <th>Mục tiêu / Lô gốc</th>
                      <th>Mức độ</th>
                      <th>Trạng thái</th>
                      <th className="right">Phạm vi (Nút / SL)</th>
                      <th className="right">ĐL / KH</th>
                      <th>Thời điểm</th>
                      <th className="right">Thao tác</th>
                    </tr>
                  </thead>
                  <tbody>
                    {campaigns.map((c) => {
                      const sev = SEVERITY_META[c.severity] || { label: c.severity, cls: 'secondary' }
                      const st = CAMPAIGN_STATUS_META[c.status] || { label: c.status, cls: 'secondary' }
                      return (
                        <tr key={c.id}>
                          <td className="mono" style={{ fontWeight: 700 }}>{c.campaignCode}</td>
                          <td>
                            <div style={{ fontWeight: 700 }}>{c.title}</div>
                            <div className="muted" style={{ fontSize: 11.5 }}>{c.reason}</div>
                          </td>
                          <td>
                            <div className="mono" style={{ fontWeight: 600 }}>{c.targetLotOrSerial}</div>
                            <div className="mono muted" style={{ fontSize: 11 }}>Lô: {c.rootLotCode}</div>
                          </td>
                          <td><span className={`badge ${sev.cls}`}>{sev.label}</span></td>
                          <td><span className={`badge ${st.cls}`}>{st.label}</span></td>
                          <td className="right mono">
                            {fmtNum(c.affectedNodesCount)} nút · {fmtNum(c.affectedQty)}
                          </td>
                          <td className="right mono">
                            {c.affectedDealersCount} ĐL · {c.affectedConsumersCount} KH
                          </td>
                          <td className="mono muted">
                            <div>{fmtDateTime(c.simulatedAtUtc)}</div>
                            {c.quarantinedAtUtc && (
                              <div style={{ color: '#b91c1c', fontSize: 11 }}>
                                Khóa: {fmtDateTime(c.quarantinedAtUtc)}
                              </div>
                            )}
                          </td>
                          <td className="right">
                            <div className="row" style={{ justifyContent: 'flex-end', gap: 6 }}>
                              <button
                                type="button"
                                className="btn ghost xs"
                                onClick={() => {
                                  setQueryInput(c.targetLotOrSerial)
                                  loadTrace(c.targetLotOrSerial)
                                  setTab('genealogy')
                                }}
                              >
                                <GitBranch size={12} /> Xem đồ thị
                              </button>
                              {c.status !== 'Quarantined' ? (
                                <button
                                  type="button"
                                  className="btn danger xs"
                                  onClick={() => {
                                    setQuarantineTarget(c)
                                    setQuarantineNote(`Khóa cách ly 1-click chiến dịch ${c.campaignCode} (${c.rootLotCode}).`)
                                  }}
                                >
                                  <Lock size={12} /> Quarantine Hold
                                </button>
                              ) : (
                                <span className="badge success" style={{ fontSize: 11 }}>
                                  <CheckCircle2 size={11} /> Đã khóa ({c.quarantinedEdgesCount})
                                </span>
                              )}
                            </div>
                          </td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </>
      )}

      <QuarantineActionModal
        open={Boolean(quarantineTarget)}
        campaign={quarantineTarget}
        note={quarantineNote}
        setNote={setQuarantineNote}
        busy={busy}
        onClose={() => setQuarantineTarget(null)}
        onConfirm={handleConfirmQuarantine}
      />
    </div>
  )
}
