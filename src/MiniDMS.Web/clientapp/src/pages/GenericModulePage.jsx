import React, { useEffect, useMemo, useState } from 'react'
import { useParams } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, fetchAllPages } from '../api'
import { CATALOG_REGISTRY, viActionLabel, viFieldLabel, viStatus } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, getPropCI } from '../components/UiKit'
import { useVinaPageExport, VinaAvatar, VinaImageUploader } from '../vinacore-ui'
import { InlineMediaPicker, InlineMediaPreview, buildVehicleSvgDataUrl, splitMediaUrls } from '../utils/mediaHelpers'

function readCatalogMedia(modId, rowKey) {
  if (!modId || !rowKey) return ''
  try { return window.localStorage.getItem(`minidms_cat_media_${modId}_${rowKey}`) || '' } catch { return '' }
}

function writeCatalogMedia(modId, rowKey, val) {
  if (!modId || !rowKey) return
  try {
    if (val) window.localStorage.setItem(`minidms_cat_media_${modId}_${rowKey}`, val)
    else window.localStorage.removeItem(`minidms_cat_media_${modId}_${rowKey}`)
  } catch (err) {
    console.warn('Không thể lưu ảnh danh mục vào localStorage:', err)
  }
}

const EXPORT_MAX_ROWS = 50000

function detectPickerType(fieldName = '') {
  const n = fieldName.toLowerCase()
  if (n === 'dealercode' || n.endsWith('dealercode')) return 'dealer'
  if (n === 'modelcode') return 'model'
  if (n === 'speccode') return 'spec'
  if (n === 'colorcode') return 'color'
  if (n === 'bankcode' || n === 'mortagebankcode' || n === 'bankcodemd') return 'bank'
  if (n === 'provincecode' || n === 'provincecodefrom' || n === 'provincecodeto') return 'province'
  if (n === 'districtcode' || n === 'districtcodefrom' || n === 'districtcodeto') return 'district'
  if (n === 'storagecode' || n === 'storagecodeinit' || n === 'storagecodecurrent') return 'storage'
  if (n === 'transportercode') return 'transporter'
  if (n === 'carid') return 'car'
  if (n === 'vin') return 'vin'
  return null
}

const HIDDEN_SYSTEM_KEYS = new Set(['orgId', 'logLUDateTime', 'logLUBy', 'networkID', 'id'])

function formatCellValue(col, val) {
  if (val === null || val === undefined || val === '') return '—'
  const low = col.toLowerCase()
  if ((low.includes('date') || low.includes('dtime') || low.includes('time')) && typeof val === 'string' && /^\d{4}-\d{2}-\d{2}/.test(val)) {
    const d = new Date(val)
    if (!Number.isNaN(d.getTime())) {
      return val.includes('T') && val.length > 10 ? d.toLocaleString('vi-VN') : d.toLocaleDateString('vi-VN')
    }
  }
  if (typeof val === 'number' && (low.includes('amount') || low.includes('price') || low.includes('value') || low.includes('vat') && low !== 'vat')) {
    return val.toLocaleString('vi-VN')
  }
  return String(val)
}

function isStatusCol(col) {
  const low = col.toLowerCase()
  return low.includes('status') || low === 'flagactive'
}

/** Hiển thị giá trị trạng thái đã Việt hóa */
function viStatusText(col, val) {
  if (val === null || val === undefined || val === '') return '—'
  if (col.toLowerCase() === 'flagactive') {
    const s = String(val).toLowerCase()
    if (s === '1' || s === 'true') return 'Hoạt động'
    if (s === '0' || s === 'false') return 'Ngưng'
  }
  return String(viStatus(val))
}

function statusTone(text) {
  const t = String(text)
  if (/hủy|từ chối|ngưng/i.test(t)) return { background: '#fde8e8', color: '#b42318' }
  if (/duyệt|hoàn tất|hoạt động/i.test(t)) return { background: '#e6f6ec', color: '#157f3b' }
  return { background: '#eef1f6', color: '#44506a' }
}

function StatusPill({ col, value }) {
  const text = viStatusText(col, value)
  if (text === '—') return <span className="muted">—</span>
  return <span className="pill" style={{ ...statusTone(text), fontWeight: 600 }}>{text}</span>
}

export default function GenericModulePage() {
  const { moduleId } = useParams()

  // ---- TẤT CẢ HOOK phải đặt trước mọi lệnh return ----
  const mod = useMemo(() => CATALOG_REGISTRY.find(x => x.id === moduleId) || null, [moduleId])

  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [filters, setFilters] = useState({})
  const [loading, setLoading] = useState(false)
  const [exporting, setExporting] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null) // { mode: 'create'|'edit', row: {} }
  const [viewRow, setViewRow] = useState(null)
  const [confirmDel, setConfirmDel] = useState(null) // row cần xóa
  const [rejectDlg, setRejectDlg] = useState(null) // { row, act }
  const [busy, setBusy] = useState(false)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  useEffect(() => {
    setPage(1); setFilters({}); setMsg(null); setEditModal(null); setConfirmDel(null); setRejectDlg(null)
  }, [mod?.id])

  const load = async (p = page, f = filters, sz = pageSize) => {
    if (!mod) return
    setLoading(true)
    try {
      const r = await api.list(mod.path, { ...f, Page: p, PageSize: sz })
      setRows(r.items); setTotal(r.total)
    } catch (e) { flash(false, e.message); setRows([]); setTotal(0) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(page, filters, pageSize) }, [mod?.id, page, pageSize])

  // Hiển thị đầy đủ 100% cột nghiệp vụ 1:1 với cuộn ngang trong .table-wrap
  const cols = useMemo(() => {
    if (!mod) return []
    const declared = (mod.fields || []).map(f => f.name)
    const declaredLower = new Set(declared.map(x => x.toLowerCase()))
    if (rows.length > 0) {
      const flatKeys = Object.keys(rows[0]).filter(k => {
        const v = rows[0][k]
        if (v !== null && typeof v === 'object') return false
        return !HIDDEN_SYSTEM_KEYS.has(k) || declaredLower.has(k.toLowerCase())
      })
      const ordered = []
      const seen = new Set()
      for (const fn of declared) {
        const match = flatKeys.find(k => k.toLowerCase() === fn.toLowerCase())
        const colName = match || fn
        if (!seen.has(colName.toLowerCase())) {
          ordered.push(colName)
          seen.add(colName.toLowerCase())
        }
      }
      for (const k of flatKeys) {
        if (!seen.has(k.toLowerCase())) {
          ordered.push(k)
          seen.add(k.toLowerCase())
        }
      }
      return ordered
    }
    return declared
  }, [rows, mod])

  const tableCols = useMemo(() => cols.slice(0, 7), [cols])

  const fieldMetaMap = useMemo(() => {
    const m = new Map()
    for (const f of mod?.fields || []) {
      m.set(f.name.toLowerCase(), f)
    }
    return m
  }, [mod])

  const getColLabel = (col) => {
    const lbl = fieldMetaMap.get(col.toLowerCase())?.label
    return lbl && !/^[A-Za-z0-9_]+$/.test(lbl) ? lbl : viFieldLabel(lbl || col)
  }

  const getCellValue = (row, col) => {
    const direct = getPropCI(row, col)
    if (direct !== undefined && direct !== null && direct !== '') return direct
    const meta = fieldMetaMap.get(col.toLowerCase())
    if (meta?.defaultVal !== undefined) return meta.defaultVal
    return direct
  }

  const getRowKey = (row) => {
    const val = mod ? getPropCI(row, mod.keyParam) : undefined
    if (val !== undefined && val !== null && val !== '') return String(val)
    const keys = Object.keys(row || {})
    const bizKey = keys.find(k => k.toLowerCase().endsWith('no') || k.toLowerCase().endsWith('code'))
      || keys.find(k => k.toLowerCase() === 'id')
    return bizKey ? String(row[bizKey]) : ''
  }

  const requestDelete = (row) => {
    if (!getRowKey(row)) return flash(false, 'Không xác định được khóa chứng từ để xóa.')
    setConfirmDel(row)
  }

  const doDelete = async () => {
    const row = confirmDel
    if (!row) return
    const k = getRowKey(row)
    setBusy(true)
    try {
      await api.remove(mod.path, k)
      setConfirmDel(null)
      flash(true, `Đã xóa chứng từ ${k}!`)
      load(page, filters, pageSize)
    } catch (e) { setConfirmDel(null); flash(false, e.message) }
    finally { setBusy(false) }
  }

  const runAction = async (row, act, body = {}) => {
    const k = getRowKey(row)
    if (!k) return flash(false, 'Không xác định được khóa chứng từ.')
    const apiAct = mod.actionApi?.[act] || act
    setBusy(true)
    try {
      await api.action(mod.path, k, apiAct, body)
      flash(true, `Đã thực hiện "${viActionLabel(act)}" cho chứng từ ${k}!`)
      load(page, filters, pageSize)
    } catch (e) { flash(false, e.message) }
    finally { setBusy(false) }
  }

  const doAction = (row, act) => {
    if (act === 'reject') { setRejectDlg({ row, act }); return }
    return runAction(row, act)
  }

  const handleExportTable = async (fmt) => {
    if (!mod) return
    setExporting(true)
    try {
      let exportRows = rows
      let truncated = false
      let grand = total
      if (total > rows.length) {
        const all = await fetchAllPages(
          (p, sz) => api.list(mod.path, { ...filters, Page: p, PageSize: sz }),
          { pageSize: 500, max: EXPORT_MAX_ROWS }
        )
        if (all.items.length > 0) exportRows = all.items
        truncated = all.truncated
        grand = all.total
      }
      if (truncated) {
        flash(false, `Cảnh báo: chỉ xuất ${exportRows.length.toLocaleString('vi-VN')}/${grand.toLocaleString('vi-VN')} dòng (vượt giới hạn ${EXPORT_MAX_ROWS.toLocaleString('vi-VN')} dòng). Vui lòng thu hẹp bộ lọc.`)
      }
      const headers = cols.map(c => getColLabel(c))
      const matrix = exportRows.map(r => cols.map(c => {
        const v = getCellValue(r, c)
        if (v === null || v === undefined) return ''
        return isStatusCol(c) ? viStatusText(c, v) : formatCellValue(c, v)
      }))
      await exportTableFile(fmt, {
        title: `${mod.title} (${mod.code})`,
        sheetName: mod.code,
        fileName: `MiniDMS_${mod.code}.${fmt}`,
        columns: headers.length > 0 ? headers : ['Dữ liệu'],
        rows: matrix
      })
      if (!truncated) flash(true, `Đã xuất ${exportRows.length.toLocaleString('vi-VN')} dòng theo bộ lọc.`)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setExporting(false)
    }
  }

  useVinaPageExport({
    title: mod ? `${mod.title} (${mod.code})` : 'Danh mục MiniDMS',
    onExportExcel: mod && cols.length > 0 ? () => handleExportTable('xlsx') : null,
    onExportPdf: mod && cols.length > 0 ? () => handleExportTable('pdf') : null,
  }, [mod?.id, cols, rows, total, pageSize, filters])

  // ---- Từ đây mới được return sớm ----
  if (!mod) {
    return (
      <div className="card">
        <h2 className="card-title">Không tìm thấy phân hệ yêu cầu</h2>
        <div className="muted">Phân hệ bạn truy cập không tồn tại hoặc bạn không có quyền. Vui lòng chọn lại chức năng từ menu bên trái.</div>
      </div>
    )
  }

  const hasActionCol = mod.canEdit || mod.canDelete || (mod.actions || []).length > 0

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">{mod.title} <span className="pill">{mod.code}</span> <span className="pill">{cols.length} cột</span></h2>
          <div className="muted">Phân hệ: {mod.group}</div>
        </div>
        <div className="row">
          {mod.hasExport && (
            <button type="button" className="btn ghost sm" disabled={exporting} onClick={() => downloadCsv(mod.path + '/export', filters)}>
              Xuất CSV
            </button>
          )}
          {mod.canCreate && (
            <button type="button" className="btn sm" onClick={() => {
              const init = {}
              ;(mod.fields || []).forEach(f => { init[f.name] = f.defaultVal || (f.name.toLowerCase() === 'flagactive' ? '1' : '') })
              setEditModal({ mode: 'create', row: init })
            }}>+ Thêm mới</button>
          )}
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        {((mod.filters || []).length > 0 ? mod.filters : [{ name: 'KeyWord', label: 'Từ khóa', type: 'text' }]).map(fl => {
          const ptype = detectPickerType(fl.name)
          const flLabel = fl.label && !/^[A-Za-z0-9_]+$/.test(fl.label) ? fl.label : viFieldLabel(fl.name)
          if (ptype) {
            return (
              <div className="f-item" key={fl.name} style={{ minWidth: 190 }}>
                <PickerField label={flLabel} type={ptype} value={filters[fl.name] || ''}
                  onChange={v => setFilters(prev => ({ ...prev, [fl.name]: v }))} />
              </div>
            )
          }
          if (fl.type === 'select' && Array.isArray(fl.options)) {
            return (
              <div className="f-item" key={fl.name}>
                <label>{flLabel}</label>
                <select value={filters[fl.name] || ''} onChange={e => setFilters(prev => ({ ...prev, [fl.name]: e.target.value }))}>
                  {fl.options.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
                </select>
              </div>
            )
          }
          return (
            <div className="f-item" key={fl.name}>
              <label>{flLabel}</label>
              <input
                type={fl.type === 'date' ? 'date' : fl.type === 'number' ? 'number' : 'text'}
                value={filters[fl.name] || ''}
                onChange={e => setFilters(prev => ({ ...prev, [fl.name]: e.target.value }))}
                onKeyDown={e => e.key === 'Enter' && (setPage(1), load(1, filters, pageSize))}
              />
            </div>
          )
        })}
        <button type="button" className="btn sm" onClick={() => { setPage(1); load(1, filters, pageSize) }}>Tìm kiếm</button>
        <button type="button" className="btn gray sm" onClick={() => { setFilters({}); setPage(1); load(1, {}, pageSize) }}>Làm mới</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              {tableCols.map(c => <th key={c}>{getColLabel(c)}</th>)}
              {hasActionCol && <th>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={Math.max(1, tableCols.length + 1)} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={Math.max(1, tableCols.length + 1)} className="center muted" style={{ padding: 20 }}>Chưa có dữ liệu.</td></tr>}
            {!loading && rows.map((row, idx) => (
              <tr key={getRowKey(row) + '_' + idx} className="clickable" title="Nhấp đúp để xem chi tiết" onDoubleClick={() => setViewRow(row)}>
                {tableCols.map(c => {
                  const val = getCellValue(row, c)
                  if (isStatusCol(c)) {
                    return <td key={c}><StatusPill col={c} value={val} /></td>
                  }
                  if (c.toLowerCase() === 'imageurl') {
                    const localExtra = readCatalogMedia(mod.id, getRowKey(row))
                    const mergedMedia = [val, localExtra].filter(Boolean).join('\n')
                    return (
                      <td key={c}>
                        <InlineMediaPreview
                          value={mergedMedia}
                          fallbackCode={row.modelCode || row.modelName || 'XE'}
                          fallbackSub={row.segmentType || ''}
                          compact
                        />
                      </td>
                    )
                  }
                  const formatted = formatCellValue(c, val)
                  return <td key={c} className={c.toLowerCase().endsWith('code') || c.toLowerCase().endsWith('no') ? 'mono' : ''}>{formatted}</td>
                })}
                {hasActionCol && (
                  <td>
                    <div className="row">
                      {mod.canEdit && (
                        <button type="button" className="btn ghost xs" onClick={() => setEditModal({ mode: 'edit', row, key: getRowKey(row) })}>Sửa</button>
                      )}
                      {(mod.actions || []).map(act => (
                        <button type="button" key={act} disabled={busy}
                          className={`btn ${act === 'reject' || act === 'revoke' || act === 'cancel' ? 'warning' : 'success'} xs`}
                          onClick={() => doAction(row, act)}>{viActionLabel(act)}</button>
                      ))}
                      {mod.canDelete && (
                        <button type="button" className="btn danger xs" onClick={() => requestDelete(row)}>Xóa</button>
                      )}
                    </div>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager
        page={page}
        pageSize={pageSize}
        total={total}
        onPage={setPage}
        onPageSize={sz => { setPageSize(sz); setPage(1) }}
      />

      {editModal && (
        <GenericEditModal
          mod={mod}
          mode={editModal.mode}
          initialRow={editModal.row}
          editKey={editModal.key}
          onClose={() => setEditModal(null)}
          onSaved={(text) => { setEditModal(null); flash(true, text); load(page, filters, pageSize) }}
        />
      )}

      {viewRow && (
        <Modal
          title="Chi tiết"
          onClose={() => setViewRow(null)}
          footer={<button type="button" className="btn gray" onClick={() => setViewRow(null)}>Đóng</button>}
        >
          <table>
            <tbody>
              {cols.map(c => {
                const val = getCellValue(viewRow, c)
                if (c.toLowerCase() === 'imageurl') {
                  const localExtra = readCatalogMedia(mod.id, getRowKey(viewRow))
                  const mergedMedia = [val, localExtra].filter(Boolean).join('\n')
                  return (
                    <tr key={c}>
                      <th style={{ width: '35%' }}>{getColLabel(c)}</th>
                      <td><InlineMediaPreview value={mergedMedia} fallbackCode={viewRow.modelCode || 'XE'} fallbackSub={viewRow.modelName || ''} /></td>
                    </tr>
                  )
                }
                return <tr key={c}><th style={{ width: '35%' }}>{getColLabel(c)}</th><td>{formatCellValue(c, val) ?? ''}</td></tr>
              })}
            </tbody>
          </table>
        </Modal>
      )}

      {confirmDel && (
        <Modal
          title="Xác nhận xóa"
          onClose={() => setConfirmDel(null)}
          footer={
            <>
              <button type="button" className="btn gray" onClick={() => setConfirmDel(null)}>Không</button>
              <button type="button" className="btn danger" disabled={busy} onClick={doDelete}>{busy ? 'Đang xóa...' : 'Xóa'}</button>
            </>
          }
        >
          <p>Bạn có chắc chắn muốn xóa chứng từ này?</p>
          <p className="muted mono">{getRowKey(confirmDel)}</p>
        </Modal>
      )}

      {rejectDlg && (
        <RejectReasonModal
          docKey={getRowKey(rejectDlg.row)}
          busy={busy}
          onClose={() => setRejectDlg(null)}
          onSubmit={async (reason) => {
            const r = rejectDlg.row
            await runAction(r, 'reject', { remark: reason, remarkReason: reason, remarkReject: reason, reason })
            setRejectDlg(null)
          }}
        />
      )}
    </div>
  )
}

function RejectReasonModal({ docKey, busy, onClose, onSubmit }) {
  const [reason, setReason] = useState('')
  const [err, setErr] = useState('')
  const submit = (e) => {
    e.preventDefault()
    if (!reason.trim()) { setErr('Vui lòng nhập lý do từ chối.'); return }
    onSubmit(reason.trim())
  }
  return (
    <Modal
      title="Từ chối chứng từ"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="reject-reason-form" className="btn danger" disabled={busy}>{busy ? 'Đang gửi...' : 'Từ chối'}</button>
        </>
      }
    >
      <form id="reject-reason-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <p className="muted">Chứng từ: <span className="mono">{docKey}</span></p>
        <label>Lý do từ chối <span style={{ color: 'var(--danger)' }}>*</span></label>
        <textarea
          rows={4}
          style={{ width: '100%' }}
          value={reason}
          autoFocus
          onChange={e => { setReason(e.target.value); if (err) setErr('') }}
          placeholder="Nhập lý do từ chối (bắt buộc)"
        />
      </form>
    </Modal>
  )
}

const emptyDetail = (fields) => {
  const o = {}
  fields.forEach(f => { o[f.name] = '' })
  return o
}

function GenericEditModal({ mod, mode, initialRow, editKey, onClose, onSaved }) {
  const editableFields = useMemo(
    () => (mod.fields || []).filter(f => !f.readOnly),
    [mod]
  )
  const detailFields = useMemo(() => (mod.hasDetails ? (mod.detailFields || []) : []), [mod])
  const [form, setForm] = useState(() => {
    const obj = {}
    editableFields.forEach(f => {
      const existing = getPropCI(initialRow, f.name) ?? getPropCI(initialRow, f.csName)
      obj[f.name] = existing !== undefined && existing !== null ? String(existing) : (f.defaultVal || '')
    })
    return obj
  })
  const [inlineMedia, setInlineMedia] = useState(() => {
    const keyVal = editKey || getPropCI(initialRow, mod.keyParam) || ''
    const baseImg = getPropCI(initialRow, 'imageUrl') || ''
    const extra = readCatalogMedia(mod.id, keyVal)
    return [baseImg, extra].filter(Boolean).join('\n')
  })
  const [details, setDetails] = useState(() => (detailFields.length ? [emptyDetail(detailFields)] : []))
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  // Khi sửa chứng từ Master-Detail: nạp danh sách chi tiết hiện có
  useEffect(() => {
    if (mode !== 'edit' || detailFields.length === 0 || !editKey) return
    let alive = true
    api.get(mod.path, editKey).then(res => {
      const list = res?.details || res?.Details || []
      if (!alive || !Array.isArray(list) || list.length === 0) return
      setDetails(list.map(d => {
        const o = {}
        detailFields.forEach(f => {
          const v = getPropCI(d, f.name)
          o[f.name] = v !== undefined && v !== null ? String(v) : ''
        })
        return o
      }))
    }).catch(() => { /* giữ lưới trống */ })
    return () => { alive = false }
  }, [mod, mode, editKey, detailFields])

  const setDetail = (i, patch) => setDetails(prev => prev.map((r, j) => (j === i ? { ...r, ...patch } : r)))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    setSaving(true)
    try {
      const payload = {}
      editableFields.forEach(f => {
        const raw = form[f.name]
        if (f.type === 'number') {
          if (raw !== '' && raw !== undefined) payload[f.name] = Number(raw)
        } else if (f.type === 'checkbox') {
          payload[f.name] = raw === 'true' || raw === true
        } else {
          if (f.name.toLowerCase() === 'imageurl') {
            const firstShort = splitMediaUrls(raw).find(u => !u.startsWith('data:') && u.length <= 290)
            if (firstShort) payload[f.name] = firstShort
          } else if (raw !== '' || f.required) {
            payload[f.name] = raw ?? ''
          }
        }
      })
      const savedKey = editKey || payload[mod.keyParam] || form[mod.keyParam] || ''
      if (savedKey && inlineMedia !== undefined) {
        const extraUrls = splitMediaUrls(inlineMedia).filter(u => u !== payload.imageUrl)
        writeCatalogMedia(mod.id, savedKey, extraUrls.join('\n'))
      }
      if (detailFields.length > 0) {
        const used = details.filter(r => detailFields.some(f => String(r[f.name] ?? '').trim() !== ''))
        const reqField = detailFields.find(f => f.required)
        if (reqField && used.some(r => String(r[reqField.name] ?? '').trim() === '')) {
          setSaving(false)
          return setErr(`Mỗi dòng chi tiết phải có "${reqField.label}".`)
        }
        const detailKey = mod.detailKey || 'details'
        payload[detailKey] = used.map(r => {
          const o = {}
          detailFields.forEach(f => {
            const v = String(r[f.name] ?? '').trim()
            if (v === '') return
            o[f.name] = f.type === 'number' ? Number(v) : v
          })
          return o
        })
      }
      if (mode === 'create') {
        await api.create(mod.path, mod.wrapAsArray ? [payload] : payload)
        onSaved(`Đã thêm mới ${mod.title} thành công!`)
      } else {
        await api.update(mod.path, editKey, payload)
        onSaved(`Đã cập nhật ${mod.title} (${editKey}) thành công!`)
      }
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={`${mode === 'create' ? 'Thêm mới' : 'Cập nhật'} — ${mod.title} (${mod.code})`}
      size="wide"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="gen-edit-form" className="btn" disabled={saving}>
            {saving ? 'Đang lưu...' : 'Lưu dữ liệu'}
          </button>
        </>
      }
    >
      <form id="gen-edit-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          {editableFields.map(f => {
            const ptype = detectPickerType(f.name)
            const label = f.label && !/^[A-Za-z0-9_]+$/.test(f.label) ? f.label : viFieldLabel(f.name)
            const isKeyEdit = mode === 'edit' && f.name.toLowerCase() === String(mod.keyParam).toLowerCase()
            if (ptype && !isKeyEdit) {
              return (
                <PickerField
                  key={f.name}
                  label={label}
                  type={ptype}
                  required={f.required}
                  value={form[f.name]}
                  onChange={v => setForm(prev => ({ ...prev, [f.name]: v }))}
                />
              )
            }
            if (f.name.toLowerCase() === 'imageurl') {
              const firstImg = splitMediaUrls(form[f.name]).find(u => !/^data:(video|application\/pdf)/i.test(u)) || ''
              return (
                <div key={f.name} style={{ gridColumn: '1 / -1', display: 'grid', gap: 10 }}>
                  <VinaImageUploader
                    label={label}
                    value={firstImg}
                    uploadEndpoint="/api/v1/media/upload"
                    ownerType="vehicle"
                    ownerId={form.modelCode || ''}
                    onChange={url => {
                      setForm(prev => ({ ...prev, [f.name]: url }))
                      const rest = splitMediaUrls(inlineMedia).filter(u => u !== firstImg && u !== url)
                      setInlineMedia([url, ...rest].filter(Boolean).join('\n'))
                    }}
                  />
                  <InlineMediaPicker
                    label="Media bổ sung (URL Ảnh / Video / PDF hoặc Chọn tệp data: URI)"
                    value={inlineMedia}
                    fallbackCode={form.modelCode || 'XE'}
                    onChange={nextVal => {
                      setInlineMedia(nextVal)
                      const firstShort = splitMediaUrls(nextVal).find(u => !u.startsWith('data:') && u.length <= 290) || ''
                      if (firstShort) setForm(prev => ({ ...prev, [f.name]: firstShort }))
                    }}
                  />
                </div>
              )
            }
            if (f.name.toLowerCase() === 'flagactive') {
              return (
                <div key={f.name}>
                  <label>{label}</label>
                  <select value={form[f.name] || '1'} onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}>
                    <option value="1">Hoạt động</option>
                    <option value="0">Ngưng</option>
                  </select>
                </div>
              )
            }
            return (
              <div key={f.name}>
                <label>{label}{f.required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>
                <input
                  type={f.type === 'date' ? 'date' : f.type === 'number' ? 'number' : 'text'}
                  step={f.type === 'number' ? 'any' : undefined}
                  required={f.required}
                  readOnly={isKeyEdit}
                  value={form[f.name] ?? ''}
                  onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}
                />
              </div>
            )
          })}
        </div>

        {detailFields.length > 0 && (
          <div style={{ marginTop: 16 }}>
            <div className="section-h">
              <span>Danh sách chi tiết xe ({details.length} dòng)</span>
              <div className="row">
                <button type="button" className="btn ghost sm" onClick={() => setDetails(prev => [...prev, emptyDetail(detailFields)])}>+ Thêm dòng</button>
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>#</th>
                    {detailFields.map(f => <th key={f.name}>{f.label}{f.required && ' *'}</th>)}
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {details.map((r, idx) => (
                    <tr key={idx}>
                      <td className="center">{idx + 1}</td>
                      {detailFields.map(f => (
                        <td key={f.name}>
                          <input
                            style={{ minWidth: f.type === 'number' ? 100 : 130 }}
                            type={f.type === 'number' ? 'number' : f.type === 'date' ? 'date' : 'text'}
                            step={f.type === 'number' ? 'any' : undefined}
                            value={r[f.name] ?? ''}
                            onChange={e => setDetail(idx, { [f.name]: e.target.value })}
                          />
                        </td>
                      ))}
                      <td>
                        <button type="button" className="btn danger xs" title="Xóa dòng"
                          onClick={() => setDetails(prev => (prev.length > 1 ? prev.filter((_, j) => j !== idx) : [emptyDetail(detailFields)]))}>×</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </form>
    </Modal>
  )
}
