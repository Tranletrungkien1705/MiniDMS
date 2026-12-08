/**
 * ReportsHubPage.jsx — Trung tâm 89/89 Báo cáo quản trị DMS Pro.
 * Hỗ trợ lọc theo nhóm nghiệp vụ, phân trang 15/25/50, đầy đủ cột & xuất Excel (.xlsx) / PDF (.pdf) / CSV.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, extractList } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { Flash, Pager, PickerField } from '../components/UiKit'

function detectRptPicker(name = '') {
  const n = name.toLowerCase()
  if (n === 'dealercode') return 'dealer'
  if (n === 'modelcode') return 'model'
  if (n === 'speccode') return 'spec'
  if (n === 'colorcode') return 'color'
  if (n === 'bankcode') return 'bank'
  if (n === 'provincecode') return 'province'
  return null
}

export default function ReportsHubPage() {
  const [searchParams] = useSearchParams()
  const [search, setSearch] = useState('')
  const [wave, setWave] = useState('ALL')
  const [selectedId, setSelectedId] = useState(REPORTS_CATALOG[0]?.id || '')
  const [filters, setFilters] = useState({})
  const [result, setResult] = useState(null)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')

  useEffect(() => {
    const code = searchParams.get('code')
    if (code) {
      const hit = REPORTS_CATALOG.find(r => r.code.toLowerCase() === code.toLowerCase() || r.id === code)
      if (hit) setSelectedId(hit.id)
    }
  }, [searchParams])

  const filteredList = useMemo(() => {
    const q = search.trim().toLowerCase()
    return REPORTS_CATALOG.filter(r => {
      if (wave !== 'ALL' && String(r.wave) !== wave) return false
      if (!q) return true
      return r.code.toLowerCase().includes(q) || r.title.toLowerCase().includes(q) || r.path.toLowerCase().includes(q)
    })
  }, [search, wave])

  const active = useMemo(() => REPORTS_CATALOG.find(r => r.id === selectedId) || filteredList[0], [selectedId, filteredList])

  const runReport = async (rpt = active, flt = filters) => {
    if (!rpt) return
    setLoading(true); setErr('')
    try {
      const data = await api.report(rpt.path, flt)
      setResult(data)
      setPage(1)
    } catch (e) { setErr(e.message); setResult(null) }
    finally { setLoading(false) }
  }

  useEffect(() => {
    setFilters({}); setResult(null); setErr(''); setPage(1)
    if (active) runReport(active, {})
  }, [active?.id])

  const rows = useMemo(() => {
    if (!result) return []
    const ext = extractList(result)
    if (ext.items.length > 0) return ext.items
    if (typeof result === 'object') {
      for (const k of Object.keys(result)) {
        if (Array.isArray(result[k])) return result[k]
      }
    }
    return []
  }, [result])

  const cols = useMemo(() => {
    if (rows.length === 0) return []
    return Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object')
  }, [rows])

  const pagedRows = useMemo(() => {
    const start = (page - 1) * pageSize
    return rows.slice(start, start + pageSize)
  }, [rows, page, pageSize])

  const handleExport = async (fmt) => {
    if (!active) return
    try {
      await exportTableFile(fmt, {
        title: `${active.title} (${active.code})`,
        sheetName: active.code,
        fileName: `MiniDMS_${active.code}.${fmt}`,
        columns: cols.length > 0 ? cols : ['Dữ liệu'],
        rows: rows.map(r => cols.map(c => (r[c] === null || r[c] === undefined ? '' : String(r[c]))))
      })
    } catch (e) { setErr(e.message) }
  }

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '300px 1fr', gap: 16, alignItems: 'start' }}>
      <div className="card" style={{ padding: 12, position: 'sticky', top: 68, maxHeight: 'calc(100vh - 90px)', display: 'flex', flexDirection: 'column' }}>
        <h3 className="card-title" style={{ marginBottom: 8 }}>Báo cáo Rpt* ({filteredList.length})</h3>
        <input
          placeholder="Tìm tên hoặc mã Rpt..."
          value={search}
          onChange={e => setSearch(e.target.value)}
          style={{ marginBottom: 8 }}
        />
        <div className="row" style={{ marginBottom: 8, flexWrap: 'wrap', gap: 4 }}>
          {['ALL', '1', '2', '3', '4', '5', '6'].map(w => (
            <button key={w} type="button" className={`btn xs ${wave === w ? '' : 'gray'}`} onClick={() => setWave(w)}>
              {w === 'ALL' ? 'Tất cả' : `Nhóm ${w}`}
            </button>
          ))}
        </div>
        <div style={{ overflowY: 'auto', flex: 1, display: 'flex', flexDirection: 'column', gap: 3 }}>
          {filteredList.map(r => (
            <button
              key={r.id}
              type="button"
              onClick={() => setSelectedId(r.id)}
              style={{
                textAlign: 'left', padding: '7px 9px', borderRadius: 6, border: '1px solid',
                borderColor: active?.id === r.id ? 'var(--primary)' : 'transparent',
                background: active?.id === r.id ? '#eff6ff' : 'transparent',
                cursor: 'pointer'
              }}
            >
              <div className="mono" style={{ fontWeight: 700, fontSize: 12, color: active?.id === r.id ? 'var(--primary)' : 'var(--ink)' }}>{r.code}</div>
              <div className="muted" style={{ fontSize: 11.5, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{r.title}</div>
            </button>
          ))}
        </div>
      </div>

      <div style={{ minWidth: 0 }}>
        {active && (
          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">{active.title} <span className="pill">{active.code}</span> <span className="pill">{cols.length} cột</span></h2>
                <div className="muted">API: <span className="mono">/api/v1{active.path}</span></div>
              </div>
              <div className="row">
                <button type="button" className="btn sm" onClick={() => runReport(active, filters)}>Chạy báo cáo</button>
                <button
                  type="button"
                  className="btn sm"
                  disabled={cols.length === 0}
                  style={{ background: '#059669', borderColor: '#059669' }}
                  onClick={() => handleExport('xlsx')}
                >
                  Xuất Excel (.xlsx)
                </button>
                <button
                  type="button"
                  className="btn sm"
                  disabled={cols.length === 0}
                  style={{ background: '#dc2626', borderColor: '#dc2626' }}
                  onClick={() => handleExport('pdf')}
                >
                  In / Tải PDF
                </button>
                {active.exportPath && (
                  <button type="button" className="btn ghost sm" onClick={() => downloadCsv(active.exportPath, filters)}>Xuất CSV</button>
                )}
              </div>
            </div>

            {active.filters.length > 0 && (
              <div className="filter-bar">
                {active.filters.map(f => {
                  if (f.type === 'select' && f.options) {
                    return (
                      <div className="f-item" key={f.name}>
                        <label>{f.label}</label>
                        <select value={filters[f.name] || ''} onChange={e => setFilters(p => ({ ...p, [f.name]: e.target.value }))}>
                          {f.options.map((o, i) => <option key={i} value={o.value}>{o.label}</option>)}
                        </select>
                      </div>
                    )
                  }
                  const pk = detectRptPicker(f.name)
                  if (pk) {
                    return (
                      <div className="f-item" key={f.name} style={{ minWidth: 185 }}>
                        <PickerField label={f.label} type={pk} value={filters[f.name] || ''}
                          onChange={v => setFilters(p => ({ ...p, [f.name]: v }))} />
                      </div>
                    )
                  }
                  return (
                    <div className="f-item" key={f.name}>
                      <label>{f.label}</label>
                      <input
                        type={f.type === 'date' ? 'date' : f.type === 'number' ? 'number' : 'text'}
                        value={filters[f.name] || ''}
                        onChange={e => setFilters(p => ({ ...p, [f.name]: e.target.value }))}
                      />
                    </div>
                  )
                })}
              </div>
            )}

            {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

            <div className="muted" style={{ marginBottom: 8 }}>
              {loading ? 'Đang truy vấn dữ liệu báo cáo...' : `Kết quả: ${rows.length} bản ghi.`}
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    {cols.length > 0 ? cols.map(c => <th key={c}>{c}</th>) : <th>Dữ liệu</th>}
                  </tr>
                </thead>
                <tbody>
                  {!loading && pagedRows.length === 0 && (
                    <tr><td colSpan={Math.max(1, cols.length)} className="center muted" style={{ padding: 20 }}>
                      Không có bản ghi nào khớp điều kiện lọc hiện tại.
                    </td></tr>
                  )}
                  {pagedRows.map((r, i) => (
                    <tr key={i}>
                      {cols.map(c => <td key={c}>{r[c] === null || r[c] === undefined ? '—' : String(r[c])}</td>)}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager
              page={page}
              pageSize={pageSize}
              total={rows.length}
              onPage={setPage}
              onPageSize={sz => { setPageSize(sz); setPage(1) }}
            />
          </div>
        )}
      </div>
    </div>
  )
}
