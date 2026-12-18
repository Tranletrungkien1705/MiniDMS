import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  AlertTriangle,
  ArrowRight,
  CheckCircle2,
  Eye,
  FileDiff,
  History,
  RefreshCw,
  RotateCcw,
  ShieldCheck,
} from 'lucide-react'
import { apiFetch, exportTableFile, fmtDateTime, fmtNum, qs } from '../api'
import {
  VinaAuditDiffDrawer,
  VinaEmptyState,
  VinaKpiStrip,
  VinaListToolbar,
  useVinaPageExport,
} from '../vinacore-ui'

const DIFF_STATUS_META = {
  changed: { label: 'Đã sửa', cls: 'warning' },
  added: { label: 'Thêm mới', cls: 'success' },
  removed: { label: 'Đã xóa', cls: 'danger' },
  unchanged: { label: 'Giữ nguyên', cls: 'secondary' },
}

const ACTION_BADGE_META = {
  Create: 'success',
  Approve: 'primary',
  Update: 'info',
  Quarantine: 'danger',
  QuarantineHold: 'danger',
  SimulateRecall: 'warning',
  Post: 'dark',
  StatusChange: 'info',
}

function FieldDiffTable({ diffs, changedOnly }) {
  const visible = useMemo(
    () => (changedOnly ? (diffs || []).filter((d) => d.status !== 'unchanged') : (diffs || [])),
    [diffs, changedOnly]
  )

  if (visible.length === 0) {
    return (
      <div className="muted" style={{ padding: 14, textAlign: 'center', border: '1px dashed var(--border)', borderRadius: 10 }}>
        Không có trường dữ liệu nào thay đổi trong bản ghi này.
      </div>
    )
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Trường dữ liệu</th>
            <th>Trạng thái</th>
            <th>Giá trị Trước (OldValue)</th>
            <th></th>
            <th>Giá trị Sau (NewValue)</th>
          </tr>
        </thead>
        <tbody>
          {visible.map((row) => {
            const meta = DIFF_STATUS_META[row.status] || { label: row.status, cls: 'secondary' }
            return (
              <tr key={row.field}>
                <td>
                  <div style={{ fontWeight: 700 }}>{row.label || row.field}</div>
                  <div className="mono muted" style={{ fontSize: 11 }}>{row.field}</div>
                </td>
                <td><span className={`badge ${meta.cls}`}>{meta.label}</span></td>
                <td
                  className="mono"
                  style={{
                    background: row.status === 'changed' || row.status === 'removed' ? '#fef2f2' : 'transparent',
                    color: row.status === 'changed' || row.status === 'removed' ? '#991b1b' : '#475569',
                  }}
                >
                  {row.oldValue ?? '—'}
                </td>
                <td className="center"><ArrowRight size={13} style={{ color: '#64748b' }} /></td>
                <td
                  className="mono"
                  style={{
                    background: row.status === 'changed' || row.status === 'added' ? '#ecfdf5' : 'transparent',
                    color: row.status === 'changed' || row.status === 'added' ? '#065f46' : '#0f172a',
                    fontWeight: row.status !== 'unchanged' ? 700 : 400,
                  }}
                >
                  {row.newValue ?? '—'}
                </td>
              </tr>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}

function BeforeAfterDiff({ diffDetail, showJson }) {
  if (!diffDetail) return null
  if (showJson) {
    return (
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(min(100%, 260px), 1fr))', gap: 12 }}>
        <div style={{ border: '1px solid #fecaca', background: '#fef2f2', borderRadius: 10, padding: 12, minWidth: 0 }}>
          <div style={{ fontWeight: 700, fontSize: 12, color: '#991b1b', marginBottom: 6 }}>
            BeforeJson (Ảnh chụp Trước)
          </div>
          <pre className="mono" style={{ margin: 0, fontSize: 12, whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
            {JSON.stringify(diffDetail.before || {}, null, 2)}
          </pre>
        </div>
        <div style={{ border: '1px solid #a7f3d0', background: '#ecfdf5', borderRadius: 10, padding: 12, minWidth: 0 }}>
          <div style={{ fontWeight: 700, fontSize: 12, color: '#065f46', marginBottom: 6 }}>
            AfterJson (Ảnh chụp Sau)
          </div>
          <pre className="mono" style={{ margin: 0, fontSize: 12, whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
            {JSON.stringify(diffDetail.after || {}, null, 2)}
          </pre>
        </div>
      </div>
    )
  }

  return null
}

function AuditDiffViewer({
  detail,
  loading,
  changedOnly,
  setChangedOnly,
  showJson,
  setShowJson,
  onOpenDrawer,
  onPreviewRestore,
  restoreBusy,
}) {
  if (loading) {
    return (
      <div className="card">
        <div className="skel" style={{ width: '55%', marginBottom: 12 }} />
        <div className="skel" style={{ width: '100%', height: 140 }} />
      </div>
    )
  }

  if (!detail) {
    return (
      <div className="card">
        <VinaEmptyState
          title="Chọn một bản ghi nhật ký để soi Diff"
          description="Nhấn vào bất kỳ dòng nào trong bảng Nhật ký Kiểm toán để xem đối chiếu Before/After và mô phỏng khôi phục."
        />
      </div>
    )
  }

  return (
    <div className="card">
      <div className="card-header" style={{ marginBottom: 12 }}>
        <div>
          <h3 className="card-title">
            <FileDiff size={18} style={{ color: 'var(--brand)' }} />
            <span>Audit Diff Viewer · <span className="mono">{detail.entryCode}</span></span>
          </h3>
          <div className="muted" style={{ marginTop: 2 }}>
            {detail.entityType} · <strong>{detail.entityCode}</strong> — {detail.entityTitle}
          </div>
        </div>
        <div className="row" style={{ gap: 8 }}>
          <button type="button" className="btn ghost sm" onClick={onOpenDrawer}>
            <History size={14} /> Ngăn kéo Audit Drawer
          </button>
          <button
            type="button"
            className="btn warning sm"
            onClick={onPreviewRestore}
            disabled={restoreBusy}
          >
            <RotateCcw size={14} />
            <span>{restoreBusy ? 'Đang chạy Dry-Run...' : 'Xem trước Khôi phục (Dry-Run)'}</span>
          </button>
        </div>
      </div>

      <div className="dl" style={{ marginBottom: 12 }}>
        <div className="dl-item">
          <span className="k">Hành động</span>
          <span className="v">
            <span className={`badge ${ACTION_BADGE_META[detail.action] || 'secondary'}`}>{detail.action}</span>
          </span>
        </div>
        <div className="dl-item">
          <span className="k">Người thực hiện</span>
          <span className="v">{detail.actor} {detail.actorRole ? `(${detail.actorRole})` : ''}</span>
        </div>
        <div className="dl-item">
          <span className="k">Thời điểm (UTC)</span>
          <span className="v mono">{fmtDateTime(detail.createdAtUtc)}</span>
        </div>
        <div className="dl-item">
          <span className="k">Trường thay đổi</span>
          <span className="v mono">{detail.changedFieldsCount} / {(detail.fieldChanges || []).length} trường</span>
        </div>
      </div>

      {detail.note && (
        <div className="flash ok" style={{ marginBottom: 12, background: '#f8fafc', color: '#334155', borderColor: '#e2e8f0' }}>
          <span><strong>Diễn giải:</strong> {detail.note}</span>
        </div>
      )}

      <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
        <label className="row" style={{ gap: 6, margin: 0, cursor: 'pointer' }}>
          <input
            type="checkbox"
            checked={changedOnly}
            onChange={(e) => setChangedOnly(e.target.checked)}
          />
          <span>Chỉ hiện trường thay đổi ({detail.changedFieldsCount})</span>
        </label>
        <button
          type="button"
          className={`btn xs ${showJson ? '' : 'ghost'}`}
          onClick={() => setShowJson((v) => !v)}
        >
          <Eye size={12} /> {showJson ? 'Xem Bảng Field Diff' : 'Xem Raw Before/After JSON'}
        </button>
      </div>

      {showJson ? (
        <BeforeAfterDiff diffDetail={detail} showJson={true} />
      ) : (
        <FieldDiffTable diffs={detail.fieldChanges} changedOnly={changedOnly} />
      )}
    </div>
  )
}

function RestorePreviewModal({ preview, onClose }) {
  if (!preview) return null
  return (
    <div
      className="modal-bg"
      role="dialog"
      aria-modal="true"
      aria-label={`Dry-run Restore Preview ${preview.entryCode}`}
      onClick={onClose}
    >
      <div
        className="modal wide"
        style={{ maxWidth: 'calc(100vw - 24px)', maxHeight: '90dvh', overflowY: 'auto' }}
        onClick={(e) => e.stopPropagation()}
      >
        <div className="modal-head">
          <h2>Mô phỏng Khôi phục Dữ liệu (Dry-Run Restore Preview)</h2>
          <button type="button" className="btn ghost xs" onClick={onClose} aria-label="Đóng">✕</button>
        </div>
        <div className="modal-body">
          <div className="flash ok" style={{ marginBottom: 12 }}>
            <div>
              <strong>Chế độ Dry-Run An toàn:</strong> Hệ thống chỉ tính toán các thay đổi hoàn tác dự kiến mà{' '}
              <strong>không ghi đè dữ liệu thật</strong> trong CSDL.
            </div>
          </div>

          <div className="dl" style={{ marginBottom: 12 }}>
            <div className="dl-item">
              <span className="k">Bản ghi mục tiêu</span>
              <span className="v mono">{preview.entryCode} ({preview.targetAction})</span>
            </div>
            <div className="dl-item">
              <span className="k">Đối tượng</span>
              <span className="v">{preview.entityType} · {preview.entityCode}</span>
            </div>
            <div className="dl-item">
              <span className="k">Thay đổi phát sinh sau mốc</span>
              <span className="v mono">{preview.newerEntriesCount} bản ghi mới hơn</span>
            </div>
            <div className="dl-item">
              <span className="k">Khả năng khôi phục</span>
              <span className="v">
                {preview.canRestore ? (
                  <span className="badge success"><CheckCircle2 size={12} /> Sẵn sàng hoàn tác</span>
                ) : (
                  <span className="badge danger">Bị khóa / Không thể hoàn tác</span>
                )}
              </span>
            </div>
          </div>

          {(preview.warnings || []).length > 0 && (
            <div className="flash err" style={{ marginBottom: 12, flexDirection: 'column', alignItems: 'flex-start', gap: 4 }}>
              <div style={{ fontWeight: 700, display: 'flex', alignItems: 'center', gap: 6 }}>
                <AlertTriangle size={15} /> Cảnh báo xung đột / điều kiện nghiệp vụ:
              </div>
              {preview.warnings.map((w, idx) => (
                <div key={idx} style={{ fontSize: 12.5 }}>• {w}</div>
              ))}
            </div>
          )}

          <div style={{ fontWeight: 700, fontSize: 13, marginBottom: 8 }}>
            Bảng đối chiếu hoàn tác (Trạng thái Hiện tại → Khôi phục về Before):
          </div>
          <FieldDiffTable diffs={preview.revertChanges || []} changedOnly={false} />
        </div>
        <div className="modal-foot">
          <button type="button" className="btn ghost sm" onClick={onClose}>Đóng xem trước</button>
        </div>
      </div>
    </div>
  )
}

export default function AuditInspectorPage() {
  const [data, setData] = useState({ items: [], total: 0, page: 1, pageSize: 15, totalPages: 1, summary: {}, facets: {} })
  const [loading, setLoading] = useState(true)
  const [flash, setFlash] = useState(null)

  // Filters
  const [keyword, setKeyword] = useState('')
  const [entityType, setEntityType] = useState('')
  const [action, setAction] = useState('')
  const [actor, setActor] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  // Selected Entry Diff & Dry-Run Preview
  const [selectedId, setSelectedId] = useState(null)
  const [diffDetail, setDiffDetail] = useState(null)
  const [diffLoading, setDiffLoading] = useState(false)
  const [changedOnly, setChangedOnly] = useState(true)
  const [showJson, setShowJson] = useState(false)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [restorePreview, setRestorePreview] = useState(null)
  const [restoreBusy, setRestoreBusy] = useState(false)

  const loadList = useCallback(async () => {
    setLoading(true)
    try {
      const res = await apiFetch(
        '/audit-trail' +
          qs({
            entityType,
            action,
            actor,
            q: keyword,
            page,
            pageSize,
          })
      )
      setData(res || { items: [], total: 0, page: 1, pageSize, totalPages: 1, summary: {}, facets: {} })
      setFlash(null)
      const firstId = res?.items?.[0]?.id
      if (firstId && (!selectedId || !res.items.some((x) => x.id === selectedId))) {
        setSelectedId(firstId)
      }
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Không thể tải danh sách nhật ký kiểm toán.' })
    } finally {
      setLoading(false)
    }
  }, [entityType, action, actor, keyword, page, pageSize, selectedId])

  useEffect(() => {
    loadList()
  }, [loadList])

  const loadDiff = useCallback(async (id) => {
    if (!id) {
      setDiffDetail(null)
      return
    }
    setDiffLoading(true)
    try {
      const d = await apiFetch(`/audit-trail/${id}/diff`)
      setDiffDetail(d)
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Không thể tải chi tiết đối chiếu trường.' })
    } finally {
      setDiffLoading(false)
    }
  }, [])

  useEffect(() => {
    if (selectedId) loadDiff(selectedId)
  }, [selectedId, loadDiff])

  const handlePreviewRestore = async () => {
    if (!selectedId) return
    setRestoreBusy(true)
    try {
      const res = await apiFetch(`/audit-trail/${selectedId}/restore-preview`, { method: 'POST' })
      setRestorePreview(res)
    } catch (err) {
      setFlash({ ok: false, text: err?.message || 'Không thể chạy mô phỏng khôi phục.' })
    } finally {
      setRestoreBusy(false)
    }
  }

  const exportConfig = useMemo(() => {
    const items = data?.items || []
    return {
      title: 'Nhật ký Kiểm toán & Đối chiếu Trường (Audit Trail)',
      onExportExcel: async () => {
        await exportTableFile('xlsx', {
          title: 'Nhật ký Kiểm toán Hệ thống MiniDMS',
          sheetName: 'AuditTrail',
          fileName: 'MiniDMS_AuditTrail.xlsx',
          columns: ['Mã log', 'Đối tượng', 'Mã chứng từ', 'Hành động', 'Người thao tác', 'Vai trò', 'Số trường đổi', 'Diễn giải', 'Thời điểm UTC'],
          rows: items.map((r) => [
            r.entryCode,
            r.entityType,
            r.entityCode,
            r.action,
            r.actor,
            r.actorRole,
            r.changedFieldsCount,
            r.note,
            fmtDateTime(r.createdAtUtc),
          ]),
        })
      },
      onExportPdf: async () => {
        await exportTableFile('pdf', {
          title: 'Báo cáo Thanh tra Nhật ký Kiểm toán (Field-Level Audit Diff)',
          fileName: 'MiniDMS_AuditTrail.pdf',
          columns: ['Mã log', 'Loại đối tượng', 'Mã chứng từ', 'Hành động', 'Người thao tác', 'Số trường đổi', 'Thời điểm'],
          rows: items.map((r) => [
            r.entryCode,
            r.entityType,
            r.entityCode,
            r.action,
            r.actor,
            String(r.changedFieldsCount),
            fmtDateTime(r.createdAtUtc),
          ]),
        })
      },
    }
  }, [data])

  useVinaPageExport(exportConfig)

  const summary = data?.summary || {}
  const facets = data?.facets || {}
  const kpis = [
    { label: 'Tổng bản ghi Audit', value: fmtNum(summary.totalEntries || data.total || 0), hint: `${summary.distinctEntities || 0} phân hệ đối tượng` },
    { label: 'Tổng trường đã đối chiếu', value: fmtNum(summary.totalChangedFields || 0), tone: 'info', hint: 'BeforeJson vs AfterJson' },
    { label: 'Bản ghi hỗ trợ hoàn tác', value: fmtNum(summary.restorableCount || 0), tone: 'ok', hint: 'Có Dry-Run Restore Preview' },
    { label: 'Nhân sự thao tác', value: fmtNum(summary.distinctActors || 0), hint: 'Theo dõi Actor & Role' },
  ]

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
            <ShieldCheck size={18} style={{ color: 'var(--brand)' }} />
            <span>Thanh tra Nhật ký Kiểm toán &amp; Đối chiếu Trường (Field-Level Audit Inspector)</span>
          </h2>
          <button type="button" className="btn ghost sm" onClick={loadList} disabled={loading}>
            <RefreshCw size={14} /> Làm mới
          </button>
        </div>

        <VinaListToolbar
          searchValue={keyword}
          onSearchChange={(val) => {
            setKeyword(val)
            setPage(1)
          }}
          searchPlaceholder="Tìm theo mã log, mã chứng từ, người thao tác, tên trường hoặc giá trị..."
          extra={
            <div className="row" style={{ gap: 8, flexWrap: 'wrap' }}>
              <select
                aria-label="Lọc loại đối tượng"
                value={entityType}
                onChange={(e) => {
                  setEntityType(e.target.value)
                  setPage(1)
                }}
                style={{ width: 'auto', minWidth: 155 }}
              >
                <option value="">Tất cả đối tượng</option>
                {(facets.entityTypes || []).map((t) => (
                  <option key={t} value={t}>{t}</option>
                ))}
              </select>
              <select
                aria-label="Lọc hành động"
                value={action}
                onChange={(e) => {
                  setAction(e.target.value)
                  setPage(1)
                }}
                style={{ width: 'auto', minWidth: 135 }}
              >
                <option value="">Tất cả hành động</option>
                {(facets.actions || []).map((a) => (
                  <option key={a} value={a}>{a}</option>
                ))}
              </select>
              <select
                aria-label="Lọc người thao tác"
                value={actor}
                onChange={(e) => {
                  setActor(e.target.value)
                  setPage(1)
                }}
                style={{ width: 'auto', minWidth: 165 }}
              >
                <option value="">Tất cả người thao tác</option>
                {(facets.actors || []).map((ac) => (
                  <option key={ac} value={ac}>{ac}</option>
                ))}
              </select>
            </div>
          }
        />

        {loading && (data.items || []).length === 0 ? (
          <div style={{ padding: 20 }}>
            <div className="skel" style={{ width: '100%', height: 140 }} />
          </div>
        ) : (data.items || []).length === 0 ? (
          <VinaEmptyState
            title="Không có bản ghi nhật ký phù hợp"
            description="Thử xóa bộ lọc hoặc từ khóa tìm kiếm để xem toàn bộ lịch sử kiểm toán."
          />
        ) : (
          <>
            <div className="table-wrap" style={{ marginTop: 12 }}>
              <table>
                <thead>
                  <tr>
                    <th>Mã Log</th>
                    <th>Đối tượng &amp; Chứng từ</th>
                    <th>Hành động</th>
                    <th>Người thao tác</th>
                    <th className="right">Trường đổi</th>
                    <th>Diễn giải</th>
                    <th>Thời điểm (UTC)</th>
                    <th className="right">Soi Diff</th>
                  </tr>
                </thead>
                <tbody>
                  {(data.items || []).map((item) => {
                    const isSel = item.id === selectedId
                    return (
                      <tr
                        key={item.id}
                        className="clickable"
                        onClick={() => setSelectedId(item.id)}
                        style={{ background: isSel ? '#ecfdf5' : undefined }}
                      >
                        <td className="mono" style={{ fontWeight: 700 }}>{item.entryCode}</td>
                        <td>
                          <div style={{ fontWeight: 700 }}>{item.entityCode}</div>
                          <div className="muted" style={{ fontSize: 11.5 }}>{item.entityType} · {item.entityTitle}</div>
                        </td>
                        <td>
                          <span className={`badge ${ACTION_BADGE_META[item.action] || 'secondary'}`}>
                            {item.action}
                          </span>
                        </td>
                        <td>
                          <div style={{ fontWeight: 600 }}>{item.actor}</div>
                          <div className="muted" style={{ fontSize: 11 }}>{item.actorRole}</div>
                        </td>
                        <td className="right mono" style={{ fontWeight: 700 }}>{item.changedFieldsCount}</td>
                        <td style={{ maxWidth: 280 }}>{item.note || '—'}</td>
                        <td className="mono muted">{fmtDateTime(item.createdAtUtc)}</td>
                        <td className="right">
                          <button
                            type="button"
                            className={`btn xs ${isSel ? '' : 'ghost'}`}
                            onClick={(ev) => {
                              ev.stopPropagation()
                              setSelectedId(item.id)
                            }}
                          >
                            <FileDiff size={12} /> Xem Diff
                          </button>
                        </td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>

            <div className="pager">
              <div>
                Trang <strong>{data.page || page}</strong> / <strong>{data.totalPages || 1}</strong> · Tổng{' '}
                <strong>{fmtNum(data.total || 0)}</strong> bản ghi
              </div>
              <div className="row" style={{ gap: 8 }}>
                <select
                  aria-label="Số dòng mỗi trang"
                  value={pageSize}
                  onChange={(e) => {
                    setPageSize(Number(e.target.value))
                    setPage(1)
                  }}
                  style={{ width: 'auto' }}
                >
                  <option value={15}>15 / trang</option>
                  <option value={25}>25 / trang</option>
                  <option value={50}>50 / trang</option>
                </select>
                <button
                  type="button"
                  className="btn ghost xs"
                  disabled={page <= 1}
                  onClick={() => setPage((p) => Math.max(1, p - 1))}
                >
                  Trước
                </button>
                <button
                  type="button"
                  className="btn ghost xs"
                  disabled={page >= (data.totalPages || 1)}
                  onClick={() => setPage((p) => p + 1)}
                >
                  Sau
                </button>
              </div>
            </div>
          </>
        )}
      </div>

      <AuditDiffViewer
        detail={diffDetail}
        loading={diffLoading}
        changedOnly={changedOnly}
        setChangedOnly={setChangedOnly}
        showJson={showJson}
        setShowJson={setShowJson}
        onOpenDrawer={() => setDrawerOpen(true)}
        onPreviewRestore={handlePreviewRestore}
        restoreBusy={restoreBusy}
      />

      {diffDetail && (
        <VinaAuditDiffDrawer
          open={drawerOpen}
          onClose={() => setDrawerOpen(false)}
          title={`Chi tiết Kiểm toán · ${diffDetail.entityCode}`}
          subtitle={`${diffDetail.entityType} · ${diffDetail.entityTitle}`}
          actionLabel={diffDetail.action}
          actor={diffDetail.actor}
          actorRole={diffDetail.actorRole}
          timestamp={diffDetail.createdAtUtc}
          before={diffDetail.before}
          after={diffDetail.after}
        />
      )}

      <RestorePreviewModal preview={restorePreview} onClose={() => setRestorePreview(null)} />
    </div>
  )
}
