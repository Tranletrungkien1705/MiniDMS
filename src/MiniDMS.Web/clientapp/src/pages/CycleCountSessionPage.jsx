import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  CheckCircle2,
  ClipboardCheck,
  EyeOff,
  History,
  Lock,
  Plus,
  RefreshCw,
  Scale,
  Send,
} from 'lucide-react'
import { apiFetch, exportTableFile, fmtDateTime, fmtMoney, fmtNum } from '../api'
import {
  VinaAuditDiffDrawer,
  VinaEmptyState,
  VinaKpiStrip,
  VinaListToolbar,
  useVinaPageExport,
} from '../vinacore-ui'

const SESSION_STATUS_META = {
  Open: { label: 'Đang kiểm đếm (Open)', bg: '#eff6ff', fg: '#1d4ed8', bd: '#bfdbfe' },
  Submitted: { label: 'Chờ duyệt chênh lệch (Submitted)', bg: '#fffbeb', fg: '#b45309', bd: '#fde68a' },
  Posted: { label: 'Đã hạch toán sổ kho (Posted)', bg: '#ecfdf5', fg: '#047857', bd: '#a7f3d0' },
  Cancelled: { label: 'Đã hủy', bg: '#fef2f2', fg: '#b91c1c', bd: '#fecaca' },
}

const CYCLE_AUDIT_LABELS = {
  status: 'Trạng thái phiên kiểm kê',
  blindMode: 'Chế độ kiểm kê mù (Blind)',
  abcClass: 'Phân loại ABC',
  warehouseId: 'Mã kho kiểm kê',
  lineCount: 'Tổng số dòng SKU',
  countedLines: 'Số dòng đã nhập đếm',
  varianceSkus: 'Số SKU có chênh lệch',
  varianceValue: 'Tổng giá trị chênh lệch (VNĐ)',
  postedAtUtc: 'Thời điểm hạch toán sổ kho',
  postedBy: 'Quản lý hạch toán',
  adjustedPoliciesCount: 'Số tồn kho SKU đã điều chỉnh',
  ledgerEntriesCreated: 'Số bút toán sổ kho (Ledger)',
  adjustments: 'Chi tiết điều chỉnh tồn kho',
}

function VariancePill({ qty, amount, hidden }) {
  if (hidden) {
    return <span className="badge secondary">Chờ nộp số đếm</span>
  }
  const q = Number(qty || 0)
  const a = Number(amount || 0)
  if (q > 0) {
    return (
      <span style={{ display: 'inline-flex', alignItems: 'center', gap: 5, padding: '3px 9px', borderRadius: 999, fontSize: 12, fontWeight: 700, background: '#ecfdf5', color: '#047857', border: '1px solid #a7f3d0' }}>
        +{fmtNum(q)} · +{fmtMoney(a)}
      </span>
    )
  }
  if (q < 0) {
    return (
      <span style={{ display: 'inline-flex', alignItems: 'center', gap: 5, padding: '3px 9px', borderRadius: 999, fontSize: 12, fontWeight: 700, background: '#fef2f2', color: '#b91c1c', border: '1px solid #fecaca' }}>
        {fmtNum(q)} · {fmtMoney(a)}
      </span>
    )
  }
  return (
    <span style={{ display: 'inline-flex', alignItems: 'center', gap: 5, padding: '3px 9px', borderRadius: 999, fontSize: 12, fontWeight: 700, background: '#f8fafc', color: '#475569', border: '1px solid #e2e8f0' }}>
      0 · Khớp
    </span>
  )
}

function VarianceReconcileDrawer({ open, session, busy, note, setNote, onClose, onConfirmPost }) {
  if (!open || !session) return null
  const lines = session.lines || []
  const varianceLines = lines.filter((l) => Number(l.varianceQty || 0) !== 0)
  const surplusVal = lines.filter((l) => Number(l.varianceAmount || 0) > 0).reduce((s, l) => s + Number(l.varianceAmount || 0), 0)
  const shortageVal = lines.filter((l) => Number(l.varianceAmount || 0) < 0).reduce((s, l) => s + Number(l.varianceAmount || 0), 0)

  return (
    <div
      className="vc-diff-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label={`Đối soát & Hạch toán chênh lệch ${session.code}`}
      onClick={onClose}
    >
      <aside className="vc-diff-drawer" onClick={(e) => e.stopPropagation()}>
        <header className="vc-diff-head">
          <div className="vc-diff-head-meta">
            <span className="vc-diff-eyebrow">Phê duyệt Quản lý Kho · Variance Reconciliation</span>
            <h2 className="vc-diff-title">Đối soát &amp; Hạch toán {session.code}</h2>
            <div className="vc-diff-sub">{session.warehouseName} ({session.warehouseId}) · Nhóm {session.abcClass}</div>
          </div>
          <button type="button" className="vc-diff-close" onClick={onClose} aria-label="Đóng ngăn kéo đối soát">✕</button>
        </header>

        <div className="vc-diff-body">
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))', gap: 10, marginBottom: 14 }}>
            <div className="dl-item">
              <span className="k">SKU có chênh lệch</span>
              <span className="v mono">{varianceLines.length} / {lines.length} dòng</span>
            </div>
            <div className="dl-item" style={{ background: '#ecfdf5', borderColor: '#a7f3d0' }}>
              <span className="k" style={{ color: '#047857' }}>Giá trị thừa (+)</span>
              <span className="v mono" style={{ color: '#047857' }}>+{fmtMoney(surplusVal)}</span>
            </div>
            <div className="dl-item" style={{ background: '#fef2f2', borderColor: '#fecaca' }}>
              <span className="k" style={{ color: '#b91c1c' }}>Giá trị thiếu (-)</span>
              <span className="v mono" style={{ color: '#b91c1c' }}>{fmtMoney(shortageVal)}</span>
            </div>
            <div className="dl-item">
              <span className="k">Chênh lệch ròng</span>
              <span className="v mono" style={{ color: Number(session.varianceValue) < 0 ? '#b91c1c' : '#047857' }}>
                {Number(session.varianceValue) > 0 ? '+' : ''}{fmtMoney(session.varianceValue)}
              </span>
            </div>
          </div>

          <div style={{ fontWeight: 700, fontSize: 13, marginBottom: 8 }}>
            Chi tiết bút toán điều chỉnh tồn kho sẽ hạch toán:
          </div>
          {varianceLines.length === 0 ? (
            <div className="flash ok">
              <span>Toàn bộ {lines.length} SKU khớp số lượng hệ thống. Xác nhận để đóng và chốt phiên kiểm kê.</span>
            </div>
          ) : (
            <div className="table-wrap" style={{ marginBottom: 14 }}>
              <table>
                <thead>
                  <tr>
                    <th>SKU / Vị trí</th>
                    <th className="right">Hệ thống</th>
                    <th className="right">Thực đếm</th>
                    <th className="right">Chênh lệch</th>
                  </tr>
                </thead>
                <tbody>
                  {varianceLines.map((l) => (
                    <tr key={l.id}>
                      <td>
                        <div className="mono" style={{ fontWeight: 700 }}>{l.skuCode}</div>
                        <div className="muted">{l.skuName} · Kệ {l.binCode}</div>
                      </td>
                      <td className="right mono">{fmtNum(l.systemQty)}</td>
                      <td className="right mono"><b>{fmtNum(l.countedQty)}</b></td>
                      <td className="right">
                        <VariancePill qty={l.varianceQty} amount={l.varianceAmount} hidden={false} />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          <div>
            <label>Ghi chú phê duyệt hạch toán của Quản lý kho</label>
            <textarea
              rows={3}
              value={note}
              onChange={(e) => setNote(e.target.value)}
              placeholder="VD: Đã kiểm tra biên bản kiểm kê thực tế kệ A1, duyệt điều chỉnh sổ kho..."
              style={{ fontSize: 15 }}
            />
          </div>
        </div>

        <footer className="vc-diff-foot">
          <button type="button" className="btn ghost sm" onClick={onClose}>Đóng</button>
          <button type="button" className="btn success sm" disabled={busy} onClick={onConfirmPost}>
            <CheckCircle2 size={15} /> {busy ? 'Đang hạch toán...' : 'Xác nhận Hạch toán Sổ kho (Post Variance)'}
          </button>
        </footer>
      </aside>
    </div>
  )
}

export default function CycleCountSessionPage() {
  const [sessions, setSessions] = useState([])
  const [selectedSessionId, setSelectedSessionId] = useState(null)
  const [summary, setSummary] = useState({
    totalSessions: 0,
    openCount: 0,
    submittedCount: 0,
    postedCount: 0,
    totalPostedVarianceValue: 0,
  })
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [flash, setFlash] = useState(null)

  // Filters
  const [statusFilter, setStatusFilter] = useState('all')
  const [q, setQ] = useState('')

  // Count edits per lineId
  const [countedMap, setCountedMap] = useState({})
  const [lineNoteMap, setLineNoteMap] = useState({})

  // Create session modal
  const [createOpen, setCreateOpen] = useState(false)
  const [createForm, setCreateForm] = useState({
    warehouseId: 'KHO-HN-01',
    abcClass: 'A',
    blindMode: true,
    notes: '',
  })

  // Drawers
  const [reconcileOpen, setReconcileOpen] = useState(false)
  const [reconcileNote, setReconcileNote] = useState('')
  const [auditState, setAuditState] = useState({ open: false, title: '', subtitle: '', entries: [] })

  const notify = useCallback((ok, text) => {
    setFlash({ ok, text })
    if (ok) {
      setTimeout(() => setFlash((cur) => (cur?.text === text ? null : cur)), 5000)
    }
  }, [])

  const loadSessions = useCallback(async (preferredId = null) => {
    setLoading(true)
    try {
      const sp = new URLSearchParams()
      if (statusFilter && statusFilter !== 'all') sp.set('status', statusFilter)
      if (q.trim()) sp.set('q', q.trim())

      const res = await apiFetch(`/cycle-counts/sessions${sp.toString() ? `?${sp}` : ''}`)
      const list = res?.items || []
      setSessions(list)
      if (res?.summary) setSummary(res.summary)

      setSelectedSessionId((cur) => {
        if (preferredId && list.some((s) => s.id === preferredId)) return preferredId
        if (cur && list.some((s) => s.id === cur)) return cur
        return list[0]?.id ?? null
      })
    } catch (e) {
      notify(false, e?.message || 'Không tải được danh sách phiên kiểm kê chu kỳ.')
    } finally {
      setLoading(false)
    }
  }, [statusFilter, q, notify])

  useEffect(() => {
    loadSessions()
  }, [loadSessions])

  const activeSession = useMemo(
    () => sessions.find((s) => s.id === selectedSessionId) || sessions[0] || null,
    [sessions, selectedSessionId]
  )

  useEffect(() => {
    if (!activeSession) return
    const nextCounts = {}
    const nextNotes = {}
    for (const ln of activeSession.lines || []) {
      nextCounts[ln.id] = ln.countedQty ?? ''
      nextNotes[ln.id] = ln.note || ''
    }
    setCountedMap(nextCounts)
    setLineNoteMap(nextNotes)
  }, [activeSession])

  const exportSession = useCallback(async (fmt) => {
    const target = activeSession
    if (!target) return
    await exportTableFile(fmt, {
      title: `Phiếu Kiểm kê Chu kỳ ${target.code} — MiniDMS`,
      sheetName: target.code,
      fileName: `MiniDMS_CycleCount_${target.code}.${fmt}`,
      columns: ['Mã SKU', 'Tên hàng hóa', 'Vị trí kệ', 'Tồn hệ thống', 'Thực đếm', 'Chênh lệch SL', 'Chênh lệch giá trị'],
      rows: (target.lines || []).map((l) => [
        l.skuCode,
        l.skuName,
        l.binCode,
        l.systemQtyHidden ? 'Ẩn (Blind)' : l.systemQty,
        l.countedQty ?? 'Chưa đếm',
        l.systemQtyHidden ? '—' : l.varianceQty,
        l.systemQtyHidden ? '—' : l.varianceAmount,
      ]),
    })
  }, [activeSession])

  useVinaPageExport({
    title: 'Kiểm kê Chu kỳ Kho (Cycle Count) — MiniDMS',
    onExportExcel: () => exportSession('xlsx'),
    onExportPdf: () => exportSession('pdf'),
  }, [exportSession])

  const handleCreateSession = async (e) => {
    e.preventDefault()
    setBusy(true)
    try {
      const res = await apiFetch('/cycle-counts/sessions', {
        method: 'POST',
        body: createForm,
      })
      notify(true, `Đã tạo phiên kiểm kê ${res.item?.code} (${res.item?.totalLines} dòng SKU).`)
      setCreateOpen(false)
      await loadSessions(res.item?.id)
    } catch (err) {
      notify(false, err?.message || 'Tạo phiên kiểm kê thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const handleSubmitCounts = async () => {
    if (!activeSession) return
    const lines = activeSession.lines || []
    const counts = lines
      .filter((l) => countedMap[l.id] !== '' && countedMap[l.id] !== null && countedMap[l.id] !== undefined)
      .map((l) => ({
        lineId: l.id,
        skuCode: l.skuCode,
        countedQty: Number(countedMap[l.id]),
        note: lineNoteMap[l.id] || '',
      }))

    if (counts.length === 0) {
      notify(false, 'Vui lòng nhập số lượng thực đếm cho ít nhất 1 dòng SKU.')
      return
    }

    setBusy(true)
    try {
      const res = await apiFetch(`/cycle-counts/${activeSession.id}/submit-counts`, {
        method: 'POST',
        body: { counts },
      })
      notify(true, `Đã nộp số liệu kiểm đếm phiên ${activeSession.code}. Tồn hệ thống và chênh lệch đã được mở đối chiếu.`)
      await loadSessions(res.item?.id || activeSession.id)
    } catch (err) {
      notify(false, err?.message || 'Nộp số liệu kiểm đếm thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const handlePostVariance = async () => {
    if (!activeSession) return
    setBusy(true)
    try {
      const res = await apiFetch(`/cycle-counts/${activeSession.id}/post-variance`, {
        method: 'POST',
        body: { note: reconcileNote },
      })
      notify(true, `Đã hạch toán chênh lệch phiên ${activeSession.code} (${res.adjustedPoliciesCount} SKU cập nhật tồn kho, ${res.ledgerEntriesCreated} bút toán sổ kho).`)
      setReconcileOpen(false)
      setReconcileNote('')
      await loadSessions(activeSession.id)
    } catch (err) {
      notify(false, err?.message || 'Hạch toán chênh lệch thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const openAuditDrawer = async (sessionObj) => {
    const target = sessionObj || activeSession
    if (!target) return
    try {
      const res = await apiFetch(`/cycle-counts/${target.id}/audit`)
      setAuditState({
        open: true,
        title: `Nhật ký Kiểm kê · ${res.code}`,
        subtitle: res.warehouseName,
        entries: res.entries || [],
      })
    } catch (err) {
      notify(false, err?.message || 'Không tải được lịch sử kiểm toán phiên kiểm kê.')
    }
  }

  const kpiItems = useMemo(() => [
    {
      key: 'all',
      label: 'Tổng phiên kiểm kê',
      value: summary.totalSessions ?? 0,
      tone: 'brand',
      active: statusFilter === 'all',
      onClick: () => setStatusFilter('all'),
    },
    {
      key: 'open',
      label: 'Đang kiểm đếm (Open)',
      value: summary.openCount ?? 0,
      tone: 'info',
      subtext: 'Chế độ mù ẩn tồn hệ thống',
      active: statusFilter === 'Open',
      onClick: () => setStatusFilter('Open'),
    },
    {
      key: 'submitted',
      label: 'Chờ duyệt hạch toán',
      value: summary.submittedCount ?? 0,
      tone: 'warn',
      subtext: 'Sẵn sàng đối soát chênh lệch',
      active: statusFilter === 'Submitted',
      onClick: () => setStatusFilter('Submitted'),
    },
    {
      key: 'posted',
      label: 'Chênh lệch đã hạch toán',
      value: fmtMoney(summary.totalPostedVarianceValue ?? 0),
      tone: Number(summary.totalPostedVarianceValue || 0) < 0 ? 'danger' : 'brand',
      subtext: `${summary.postedCount ?? 0} phiên đã chốt sổ kho`,
      active: statusFilter === 'Posted',
      onClick: () => setStatusFilter('Posted'),
    },
  ], [summary, statusFilter])

  const activeStatusMeta = activeSession ? (SESSION_STATUS_META[activeSession.status] || SESSION_STATUS_META.Open) : null

  return (
    <div data-no-row-detail="true" style={{ width: '100%', maxWidth: '100%', overflowX: 'hidden' }}>
      <div style={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 12, marginBottom: 14 }}>
        <div style={{ minWidth: 0 }}>
          <h1 style={{ margin: 0, fontSize: 21, fontWeight: 800, color: '#0f172a' }}>
            Kiểm kê Chu kỳ Kho (Cycle Count &amp; Blind Count)
          </h1>
          <div style={{ fontSize: 13, color: '#64748b', marginTop: 2 }}>
            Kiểm kê định kỳ theo phân nhóm ABC, chế độ mù (Blind Mode) ẩn tồn hệ thống trước khi nộp và đối soát hạch toán sổ kho
          </div>
        </div>
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <button type="button" className="btn ghost sm" onClick={() => loadSessions()} disabled={loading}>
            <RefreshCw size={14} /> Làm mới
          </button>
          <button type="button" className="btn sm" onClick={() => setCreateOpen(true)}>
            <Plus size={15} /> Tạo phiên kiểm kê mới
          </button>
        </div>
      </div>

      {flash && (
        <div className={`flash ${flash.ok ? 'ok' : 'err'}`} role="status">
          <span>{flash.text}</span>
          <button type="button" className="btn xs gray" onClick={() => setFlash(null)}>Đóng</button>
        </div>
      )}

      <VinaKpiStrip items={kpiItems} loading={loading && sessions.length === 0} />

      <div className="card" style={{ padding: 14 }}>
        <VinaListToolbar
          searchValue={q}
          onSearchChange={setQ}
          searchPlaceholder="Tìm mã phiên kiểm kê, kho, ghi chú..."
          filters={[
            { key: 'all', label: 'Tất cả', active: statusFilter === 'all', onClick: () => setStatusFilter('all') },
            { key: 'Open', label: 'Đang đếm (Open)', count: summary.openCount, active: statusFilter === 'Open', onClick: () => setStatusFilter('Open') },
            { key: 'Submitted', label: 'Chờ duyệt (Submitted)', count: summary.submittedCount, active: statusFilter === 'Submitted', onClick: () => setStatusFilter('Submitted') },
            { key: 'Posted', label: 'Đã hạch toán (Posted)', count: summary.postedCount, active: statusFilter === 'Posted', onClick: () => setStatusFilter('Posted') },
          ]}
          primaryAction={{ label: 'Tạo phiên kiểm kê', onClick: () => setCreateOpen(true) }}
        />

        {sessions.length === 0 && !loading ? (
          <VinaEmptyState
            title="Chưa có phiên kiểm kê nào khớp bộ lọc"
            description="Tạo phiên kiểm kê chu kỳ mới theo Kho và phân nhóm ABC để bắt đầu kiểm đếm."
            action={{ label: 'Tạo phiên kiểm kê mới', onClick: () => setCreateOpen(true) }}
          />
        ) : (
          <div className="table-wrap" style={{ marginTop: 10 }}>
            <table style={{ minWidth: 820 }}>
              <thead>
                <tr>
                  <th>Mã phiên</th>
                  <th>Kho &amp; Nhóm ABC</th>
                  <th>Chế độ đếm</th>
                  <th>Tiến độ</th>
                  <th className="right">Chênh lệch giá trị</th>
                  <th>Trạng thái</th>
                  <th className="right">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {sessions.map((s) => {
                  const st = SESSION_STATUS_META[s.status] || SESSION_STATUS_META.Open
                  const isSel = activeSession?.id === s.id
                  return (
                    <tr
                      key={s.id}
                      className="clickable"
                      onClick={() => setSelectedSessionId(s.id)}
                      style={isSel ? { background: '#f0fdf4' } : undefined}
                    >
                      <td>
                        <div className="mono" style={{ fontWeight: 800, color: isSel ? '#00703c' : '#0f172a' }}>{s.code}</div>
                        <div className="muted">{fmtDateTime(s.createdAtUtc)}</div>
                      </td>
                      <td>
                        <div style={{ fontWeight: 600 }}>{s.warehouseName}</div>
                        <div className="muted mono">{s.warehouseId} · Nhóm {s.abcClass}</div>
                      </td>
                      <td>
                        {s.blindMode ? (
                          <span className="badge info"><EyeOff size={12} /> Blind Mode</span>
                        ) : (
                          <span className="badge secondary">Tiêu chuẩn</span>
                        )}
                      </td>
                      <td className="mono">
                        <b>{s.countedLines}</b> / {s.totalLines} SKU
                      </td>
                      <td className="right mono">
                        {s.isSystemQtyHidden ? (
                          <span className="muted">Ẩn đến khi nộp</span>
                        ) : (
                          <span style={{ fontWeight: 800, color: Number(s.varianceValue) < 0 ? '#b91c1c' : Number(s.varianceValue) > 0 ? '#047857' : '#334155' }}>
                            {Number(s.varianceValue) > 0 ? '+' : ''}{fmtMoney(s.varianceValue)}
                          </span>
                        )}
                      </td>
                      <td>
                        <span style={{ display: 'inline-block', padding: '3px 9px', borderRadius: 999, fontSize: 11.5, fontWeight: 700, background: st.bg, color: st.fg, border: `1px solid ${st.bd}`, whiteSpace: 'nowrap' }}>
                          {st.label}
                        </span>
                      </td>
                      <td className="right" onClick={(e) => e.stopPropagation()} style={{ whiteSpace: 'nowrap' }}>
                        <div className="row" style={{ justifyContent: 'flex-end', gap: 5 }}>
                          <button type="button" className="btn ghost xs" onClick={() => setSelectedSessionId(s.id)}>
                            <ClipboardCheck size={13} /> Chi tiết
                          </button>
                          <button type="button" className="btn ghost xs" onClick={() => openAuditDrawer(s)}>
                            <History size={13} /> Audit Diff
                          </button>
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

      {activeSession && (
        <div className="card" style={{ padding: 16 }}>
          <div className="card-header">
            <div>
              <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
                <h2 className="card-title mono" style={{ margin: 0 }}>{activeSession.code}</h2>
                {activeStatusMeta && (
                  <span style={{ padding: '3px 10px', borderRadius: 999, fontSize: 11.5, fontWeight: 700, background: activeStatusMeta.bg, color: activeStatusMeta.fg, border: `1px solid ${activeStatusMeta.bd}` }}>
                    {activeStatusMeta.label}
                  </span>
                )}
                {activeSession.isSystemQtyHidden && (
                  <span className="badge info"><Lock size={12} /> Chế độ mù: Đang ẩn tồn hệ thống</span>
                )}
              </div>
              <div className="muted" style={{ marginTop: 4 }}>
                {activeSession.warehouseName} ({activeSession.warehouseId}) · Nhóm {activeSession.abcClass} · Người tạo: {activeSession.createdBy}
                {activeSession.postedAtUtc ? ` · Hạch toán lúc ${fmtDateTime(activeSession.postedAtUtc)} bởi ${activeSession.postedBy}` : ''}
              </div>
            </div>

            <div className="row" style={{ gap: 8 }}>
              <button type="button" className="btn ghost sm" onClick={() => openAuditDrawer(activeSession)}>
                <History size={14} /> Lịch sử Audit Diff
              </button>
              {activeSession.status !== 'Posted' && activeSession.status !== 'Cancelled' && (
                <button type="button" className="btn sm" disabled={busy} onClick={handleSubmitCounts}>
                  <Send size={14} /> {busy ? 'Đang xử lý...' : 'Nộp số liệu kiểm đếm (Submit)'}
                </button>
              )}
              {activeSession.status === 'Submitted' && (
                <button
                  type="button"
                  className="btn success sm"
                  disabled={busy}
                  onClick={() => { setReconcileNote(activeSession.notes || ''); setReconcileOpen(true) }}
                >
                  <Scale size={14} /> Đối soát &amp; Hạch toán (Post Variance)
                </button>
              )}
            </div>
          </div>

          {activeSession.isSystemQtyHidden && (
            <div className="flash ok" style={{ background: '#eff6ff', color: '#1e3a8a', borderColor: '#bfdbfe' }}>
              <span>
                <b>Chế độ Kiểm kê Mù (Blind Mode) đang bật:</b> Tồn hệ thống và giá trị chênh lệch được khóa bảo mật ở phía máy chủ để đảm bảo kiểm đếm khách quan. Sau khi bấm <b>Nộp số liệu kiểm đếm (Submit)</b>, hệ thống sẽ mở đối chiếu chênh lệch.
              </span>
            </div>
          )}

          <div className="table-wrap">
            <table style={{ minWidth: 860 }}>
              <thead>
                <tr>
                  <th>Vị trí kệ (Bin)</th>
                  <th>Mã SKU &amp; Tên hàng hóa</th>
                  <th className="right">Đơn giá vốn</th>
                  <th className="right">Tồn hệ thống</th>
                  <th style={{ width: 130 }}>Thực đếm (Counted)</th>
                  <th>Chênh lệch (+/-)</th>
                  <th>Ghi chú kiểm đếm</th>
                </tr>
              </thead>
              <tbody>
                {(activeSession.lines || []).map((ln) => {
                  const isLocked = activeSession.status === 'Posted' || activeSession.status === 'Cancelled'
                  return (
                    <tr key={ln.id}>
                      <td className="mono"><b>{ln.binCode}</b></td>
                      <td>
                        <div className="mono" style={{ fontWeight: 700 }}>{ln.skuCode}</div>
                        <div style={{ color: '#334155' }}>{ln.skuName}</div>
                      </td>
                      <td className="right mono">{fmtMoney(ln.unitCost)}</td>
                      <td className="right mono">
                        {ln.systemQtyHidden ? (
                          <span className="badge secondary"><EyeOff size={11} /> Ẩn (Blind)</span>
                        ) : (
                          <b>{fmtNum(ln.systemQty)}</b>
                        )}
                      </td>
                      <td>
                        <input
                          type="number"
                          min="0"
                          step="1"
                          disabled={isLocked}
                          placeholder="Nhập SL..."
                          aria-label={`Số lượng thực đếm ${ln.skuCode}`}
                          value={countedMap[ln.id] ?? ''}
                          onChange={(e) => setCountedMap((prev) => ({ ...prev, [ln.id]: e.target.value }))}
                          style={{ width: 112, fontWeight: 700, textAlign: 'right' }}
                        />
                      </td>
                      <td>
                        <VariancePill
                          qty={ln.varianceQty}
                          amount={ln.varianceAmount}
                          hidden={ln.systemQtyHidden || activeSession.status === 'Open'}
                        />
                      </td>
                      <td>
                        <input
                          disabled={isLocked}
                          placeholder="Ghi chú tình trạng..."
                          value={lineNoteMap[ln.id] ?? ''}
                          onChange={(e) => setLineNoteMap((prev) => ({ ...prev, [ln.id]: e.target.value }))}
                          style={{ minWidth: 160 }}
                        />
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {createOpen && (
        <div
          style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.48)', display: 'grid', placeItems: 'center', zIndex: 1200, padding: 12 }}
          onClick={() => setCreateOpen(false)}
        >
          <form
            className="card"
            onSubmit={handleCreateSession}
            onClick={(e) => e.stopPropagation()}
            style={{ width: '100%', maxWidth: 'min(520px, calc(100vw - 24px))', maxHeight: '90dvh', overflowY: 'auto', padding: 20, margin: 0 }}
          >
            <h3 style={{ margin: '0 0 12px', fontSize: 17, fontWeight: 800 }}>Tạo Phiên Kiểm kê Chu kỳ Mới</h3>
            <div style={{ display: 'grid', gap: 12 }}>
              <div>
                <label>Kho kiểm kê</label>
                <select
                  value={createForm.warehouseId}
                  onChange={(e) => setCreateForm({ ...createForm, warehouseId: e.target.value })}
                  style={{ fontSize: 16 }}
                >
                  <option value="KHO-HN-01">Kho Trung tâm Hà Nội (KHO-HN-01)</option>
                  <option value="KHO-HCM-01">Kho Phân phối TP.HCM (KHO-HCM-01)</option>
                </select>
              </div>
              <div>
                <label>Phân nhóm ABC</label>
                <select
                  value={createForm.abcClass}
                  onChange={(e) => setCreateForm({ ...createForm, abcClass: e.target.value })}
                  style={{ fontSize: 16 }}
                >
                  <option value="A">Nhóm A (SKU chủ lực — tần suất cao)</option>
                  <option value="B">Nhóm B (SKU trung bình)</option>
                  <option value="C">Nhóm C (SKU tiêu hao thấp)</option>
                  <option value="ALL">Tất cả nhóm A / B / C trong kho</option>
                </select>
              </div>
              <label style={{ display: 'flex', alignItems: 'center', gap: 8, cursor: 'pointer', fontSize: 13.5 }}>
                <input
                  type="checkbox"
                  checked={createForm.blindMode}
                  onChange={(e) => setCreateForm({ ...createForm, blindMode: e.target.checked })}
                />
                <span>Bật chế độ kiểm kê mù (Blind Mode — ẩn tồn hệ thống trước khi nộp)</span>
              </label>
              <div>
                <label>Ghi chú phiên kiểm kê</label>
                <textarea
                  rows={2}
                  value={createForm.notes}
                  onChange={(e) => setCreateForm({ ...createForm, notes: e.target.value })}
                  placeholder="VD: Kiểm kê định kỳ tuần 3 tháng 12..."
                  style={{ fontSize: 16 }}
                />
              </div>
            </div>
            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 16 }}>
              <button type="button" className="btn ghost sm" onClick={() => setCreateOpen(false)}>Hủy</button>
              <button type="submit" className="btn sm" disabled={busy}>
                {busy ? 'Đang tạo...' : 'Khởi tạo phiên kiểm kê'}
              </button>
            </div>
          </form>
        </div>
      )}

      <VarianceReconcileDrawer
        open={reconcileOpen}
        session={activeSession}
        busy={busy}
        note={reconcileNote}
        setNote={setReconcileNote}
        onClose={() => setReconcileOpen(false)}
        onConfirmPost={handlePostVariance}
      />

      <VinaAuditDiffDrawer
        open={auditState.open}
        onClose={() => setAuditState((s) => ({ ...s, open: false }))}
        title={auditState.title}
        subtitle={auditState.subtitle}
        entries={auditState.entries}
        fieldLabels={CYCLE_AUDIT_LABELS}
      />
    </div>
  )
}
