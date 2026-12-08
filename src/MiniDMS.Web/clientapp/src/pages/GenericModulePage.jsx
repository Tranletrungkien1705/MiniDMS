import React, { useEffect, useMemo, useState } from 'react'
import { useParams } from 'react-router-dom'
import { api, downloadCsv, exportTableFile } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'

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

export default function GenericModulePage() {
  const { moduleId } = useParams()
  const mod = useMemo(() => CATALOG_REGISTRY.find(x => x.id === moduleId) || CATALOG_REGISTRY[0], [moduleId])

  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [filters, setFilters] = useState({})
  const [loading, setLoading] = useState(false)
  const [exporting, setExporting] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null) // { mode: 'create'|'edit', row: {} }

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  useEffect(() => {
    setPage(1); setFilters({}); setMsg(null); setEditModal(null)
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

  if (!mod) return <div className="card">Không tìm thấy phân hệ.</div>

  // Hiển thị đầy đủ 100% cột nghiệp vụ 1:1 (không cắt slice(0, 8)) với cuộn ngang trong .table-wrap
  const cols = useMemo(() => {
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

  const fieldMetaMap = useMemo(() => {
    const m = new Map()
    for (const f of mod.fields || []) {
      m.set(f.name.toLowerCase(), f)
    }
    return m
  }, [mod])

  const getColLabel = (col) => fieldMetaMap.get(col.toLowerCase())?.label || col

  const getCellValue = (row, col) => {
    const direct = getPropCI(row, col)
    if (direct !== undefined && direct !== null && direct !== '') return direct
    const meta = fieldMetaMap.get(col.toLowerCase())
    if (meta?.defaultVal !== undefined) return meta.defaultVal
    return direct
  }

  const getRowKey = (row) => {
    const val = getPropCI(row, mod.keyParam)
    if (val !== undefined && val !== null && val !== '') return String(val)
    const firstKey = Object.keys(row).find(k => k.toLowerCase().endsWith('code') || k.toLowerCase().endsWith('no') || k.toLowerCase() === 'id')
    return firstKey ? String(row[firstKey]) : ''
  }

  const doDelete = async (row) => {
    const k = getRowKey(row)
    if (!k) return flash(false, 'Không xác định được khóa bản ghi để xóa.')
    try {
      await api.remove(mod.path, k)
      flash(true, `Đã xóa bản ghi ${k}!`)
      load(page, filters, pageSize)
    } catch (e) { flash(false, e.message) }
  }

  const doAction = async (row, act) => {
    const k = getRowKey(row)
    try {
      await api.action(mod.path, k, act, {})
      flash(true, `Đã thực hiện ${act} cho ${k}!`)
      load(page, filters, pageSize)
    } catch (e) { flash(false, e.message) }
  }

  const handleExportTable = async (fmt) => {
    setExporting(true)
    try {
      let exportRows = rows
      if (total > rows.length) {
        try {
          const allRes = await api.list(mod.path, { ...filters, Page: 1, PageSize: Math.min(500, Math.max(total, pageSize)) })
          if (allRes.items?.length > 0) exportRows = allRes.items
        } catch { /* fallback to current page rows */ }
      }
      const headers = cols.map(c => getColLabel(c))
      const matrix = exportRows.map(r => cols.map(c => {
        const v = getCellValue(r, c)
        return v === null || v === undefined ? '' : formatCellValue(c, v)
      }))
      await exportTableFile(fmt, {
        title: `${mod.title} (${mod.code})`,
        sheetName: mod.code,
        fileName: `MiniDMS_${mod.code}.${fmt}`,
        columns: headers.length > 0 ? headers : ['Dữ liệu'],
        rows: matrix
      })
    } catch (e) {
      flash(false, e.message)
    } finally {
      setExporting(false)
    }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">{mod.title} <span className="pill">{mod.code}</span> <span className="pill">{cols.length} cột</span></h2>
          <div className="muted">Phân hệ: {mod.group} · API: <span className="mono">/api/v1{mod.path}</span></div>
        </div>
        <div className="row">
          <button
            type="button"
            className="btn sm"
            disabled={exporting || cols.length === 0}
            style={{ background: '#059669', borderColor: '#059669' }}
            onClick={() => handleExportTable('xlsx')}
          >
            Xuất Excel (.xlsx)
          </button>
          <button
            type="button"
            className="btn sm"
            disabled={exporting || cols.length === 0}
            style={{ background: '#dc2626', borderColor: '#dc2626' }}
            onClick={() => handleExportTable('pdf')}
          >
            In / Tải PDF
          </button>
          {mod.hasExport && (
            <button type="button" className="btn ghost sm" onClick={() => downloadCsv(mod.path + '/export', filters)}>
              Xuất CSV
            </button>
          )}
          {mod.canCreate && (
            <button type="button" className="btn sm" onClick={() => {
              const init = {}
              mod.fields.forEach(f => { init[f.name] = f.defaultVal || (f.name.toLowerCase() === 'flagactive' ? '1' : '') })
              setEditModal({ mode: 'create', row: init })
            }}>+ Thêm mới</button>
          )}
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        {(mod.filters.length > 0 ? mod.filters : [{ name: 'KeyWord', label: 'Từ khóa', type: 'text' }]).map(fl => {
          const ptype = detectPickerType(fl.name)
          if (ptype) {
            return (
              <div className="f-item" key={fl.name} style={{ minWidth: 190 }}>
                <PickerField label={fl.label} type={ptype} value={filters[fl.name] || ''}
                  onChange={v => setFilters(prev => ({ ...prev, [fl.name]: v }))} />
              </div>
            )
          }
          return (
            <div className="f-item" key={fl.name}>
              <label>{fl.label}</label>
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
              {cols.map(c => <th key={c} title={c}>{getColLabel(c)}</th>)}
              {(mod.canEdit || mod.canDelete || mod.actions.length > 0) && <th>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={Math.max(1, cols.length + 1)} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={Math.max(1, cols.length + 1)} className="center muted" style={{ padding: 20 }}>Chưa có dữ liệu.</td></tr>}
            {!loading && rows.map((row, idx) => (
              <tr key={getRowKey(row) + '_' + idx}>
                {cols.map(c => {
                  const val = getCellValue(row, c)
                  if (c.toLowerCase().includes('status') || c.toLowerCase() === 'flagactive') {
                    return <td key={c}><StatusBadge value={val} /></td>
                  }
                  const formatted = formatCellValue(c, val)
                  return <td key={c} className={c.toLowerCase().endsWith('code') || c.toLowerCase().endsWith('no') ? 'mono' : ''}>{formatted}</td>
                })}
                {(mod.canEdit || mod.canDelete || mod.actions.length > 0) && (
                  <td>
                    <div className="row">
                      {mod.canEdit && (
                        <button type="button" className="btn ghost xs" onClick={() => setEditModal({ mode: 'edit', row, key: getRowKey(row) })}>Sửa</button>
                      )}
                      {mod.actions.map(act => (
                        <button type="button" key={act} className="btn success xs" onClick={() => doAction(row, act)}>{act}</button>
                      ))}
                      {mod.canDelete && (
                        <button type="button" className="btn danger xs" onClick={() => doDelete(row)}>Xóa</button>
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
    </div>
  )
}

function GenericEditModal({ mod, mode, initialRow, editKey, onClose, onSaved }) {
  const editableFields = useMemo(
    () => (mod.fields || []).filter(f => !f.readOnly),
    [mod]
  )
  const [form, setForm] = useState(() => {
    const obj = {}
    editableFields.forEach(f => {
      const existing = getPropCI(initialRow, f.name) ?? getPropCI(initialRow, f.csName)
      obj[f.name] = existing !== undefined && existing !== null ? String(existing) : (f.defaultVal || '')
    })
    return obj
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const payload = {}
      editableFields.forEach(f => {
        const raw = form[f.name]
        if (f.type === 'number') {
          if (raw !== '' && raw !== undefined) payload[f.name] = Number(raw)
        } else if (f.type === 'checkbox') {
          payload[f.name] = raw === 'true' || raw === true
        } else {
          if (raw !== '' || f.required) payload[f.name] = raw ?? ''
        }
      })
      if (mode === 'create') {
        await api.create(mod.path, payload)
        onSaved(`Đã thêm mới ${mod.code} thành công!`)
      } else {
        await api.update(mod.path, editKey, payload)
        onSaved(`Đã cập nhật ${mod.code} (${editKey}) thành công!`)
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
            const isKeyEdit = mode === 'edit' && f.name.toLowerCase() === mod.keyParam.toLowerCase()
            if (ptype && !isKeyEdit) {
              return (
                <PickerField
                  key={f.name}
                  label={f.label}
                  type={ptype}
                  required={f.required}
                  value={form[f.name]}
                  onChange={v => setForm(prev => ({ ...prev, [f.name]: v }))}
                />
              )
            }
            if (f.name.toLowerCase() === 'flagactive') {
              return (
                <div key={f.name}>
                  <label>{f.label}</label>
                  <select value={form[f.name] || '1'} onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}>
                    <option value="1">Hoạt động (1)</option>
                    <option value="0">Ngưng (0)</option>
                  </select>
                </div>
              )
            }
            return (
              <div key={f.name}>
                <label>{f.label}{f.required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>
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
      </form>
    </Modal>
  )
}
