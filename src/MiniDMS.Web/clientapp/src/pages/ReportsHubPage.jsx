/**
 * ReportsHubPage.jsx — Trung tâm 89 Báo cáo quản trị Rpt* & 18 Mẫu in / Báo cáo Gốc (2023.3.DMS.Sales).
 * Hỗ trợ lọc theo nhóm nghiệp vụ, phân trang 15/25/50, đầy đủ cột & xuất Excel (.xlsx) / PDF (.pdf) / Word (.docx) / CSV.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, extractList } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { viFieldLabel, viStatus } from '../data/catalogRegistry'
import { useRowDetail, Flash, Pager, PickerField } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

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
  const [rowProps, detailModal] = useRowDetail()
  const [searchParams, setSearchParams] = useSearchParams()
  const [hubMode, setHubMode] = useState(() => (searchParams.get('tab') === 'templates' ? 'templates' : 'rpt'))

  // Rpt* 89 mode state
  const [search, setSearch] = useState('')
  const [wave, setWave] = useState('ALL')
  const [selectedId, setSelectedId] = useState(REPORTS_CATALOG[0]?.id || '')
  const [filters, setFilters] = useState({})
  const [result, setResult] = useState(null)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')
  const [flashMsg, setFlashMsg] = useState(null)

  // Print & Legacy 18 Templates Center state
  const [tplCatalog, setTplCatalog] = useState([])
  const [plhdCandidates, setPlhdCandidates] = useState([])
  const [selectedPlhdId, setSelectedPlhdId] = useState('sample')
  const [tplDealerCode, setTplDealerCode] = useState('')
  const [tplQuery, setTplQuery] = useState('')
  const [tplCategory, setTplCategory] = useState('ALL')
  const [tplPage, setTplPage] = useState(1)
  const [tplPageSize, setTplPageSize] = useState(25)
  const [tplBusy, setTplBusy] = useState('')

  useEffect(() => {
    const tab = searchParams.get('tab')
    if (tab === 'templates') setHubMode('templates')
    const code = searchParams.get('code')
    if (code) {
      setHubMode('rpt')
      const hit = REPORTS_CATALOG.find(r => r.code.toLowerCase() === code.toLowerCase() || r.id === code)
      if (hit) setSelectedId(hit.id)
    }
  }, [searchParams])

  useEffect(() => {
    if (hubMode === 'templates' && tplCatalog.length === 0) {
      Promise.all([
        api.templateExports.catalog(),
        api.templateExports.cancelPlhdCandidates()
      ])
        .then(([cat, cands]) => {
          setTplCatalog(Array.isArray(cat) ? cat : [])
          const list = Array.isArray(cands) ? cands : []
          setPlhdCandidates(list)
          if (list.length > 0) setSelectedPlhdId(list[0].id || 'sample')
        })
        .catch(e => setErr(e.message))
    }
  }, [hubMode])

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
    if (!rpt || hubMode !== 'rpt') return
    setLoading(true); setErr('')
    try {
      const data = await api.report(rpt.path, flt)
      setResult(data)
      setPage(1)
    } catch (e) { setErr(e.message); setResult(null) }
    finally { setLoading(false) }
  }

  useEffect(() => {
    if (hubMode !== 'rpt') return
    setFilters({}); setResult(null); setErr(''); setPage(1)
    if (active) runReport(active, {})
  }, [active?.id, hubMode])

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
        columns: cols.length > 0 ? cols.map(c => viFieldLabel(c)) : ['Dữ liệu'],
        // Xuất toàn bộ dòng của báo cáo (không chỉ trang đang xem)
        rows: rows.map(r => cols.map(c => (r[c] === null || r[c] === undefined ? '' : (/status/i.test(c) ? String(viStatus(r[c])) : String(r[c])))))
      })
    } catch (e) { setErr(e.message) }
  }

  const tplCategories = useMemo(() => {
    const cats = new Set(['ALL'])
    for (const item of tplCatalog) if (item.category) cats.add(item.category)
    return Array.from(cats)
  }, [tplCatalog])

  const filteredTemplates = useMemo(() => {
    const q = tplQuery.trim().toLowerCase()
    return tplCatalog.filter(t => {
      if (tplCategory !== 'ALL' && t.category !== tplCategory) return false
      if (!q) return true
      return t.title.toLowerCase().includes(q)
        || t.sourceFileName.toLowerCase().includes(q)
        || t.slug.toLowerCase().includes(q)
    })
  }, [tplCatalog, tplQuery, tplCategory])

  const exportTemplatesCatalog = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Danh mục 18 Mẫu in Hệ thống & Báo cáo Gốc',
        sheetName: 'TemplatesCatalog',
        fileName: `MiniDMS_MauInBieuMau.${fmt}`,
        columns: ['Mã / Slug', 'Tệp gốc', 'Tên biểu mẫu / Báo cáo', 'Phân nhóm', 'Định dạng'],
        rows: filteredTemplates.map(t => [t.slug, t.sourceFileName, t.title, t.category, t.formatSupport])
      })
    } catch (e) { setErr(e.message) }
  }

  useVinaPageExport({
    title: hubMode === 'templates'
      ? 'Danh mục 18 Mẫu in Hệ thống & Báo cáo Gốc'
      : (active ? `${active.title} (${active.code})` : 'Trung tâm 89 Báo cáo DMS'),
    onExportExcel: hubMode === 'templates'
      ? () => exportTemplatesCatalog('xlsx')
      : (cols.length > 0 ? () => handleExport('xlsx') : null),
    onExportPdf: hubMode === 'templates'
      ? () => exportTemplatesCatalog('pdf')
      : (cols.length > 0 ? () => handleExport('pdf') : null),
  }, [hubMode, active?.id, cols, rows, filteredTemplates])

  const pagedTemplates = useMemo(() => {
    const start = (tplPage - 1) * tplPageSize
    return filteredTemplates.slice(start, start + tplPageSize)
  }, [filteredTemplates, tplPage, tplPageSize])

  const runTemplateExport = async (tpl, fmt) => {
    setTplBusy(`${tpl.slug}:${fmt}`)
    setErr('')
    try {
      let name = ''
      if (tpl.slug === 'mau-in-he-thong') {
        name = await api.templateExports.downloadMauInHeThong(fmt)
      } else if (tpl.slug === 'thoa-thuan-huy-plhd') {
        name = await api.templateExports.downloadCancelPlhd(selectedPlhdId || 'sample', fmt)
      } else if (tpl.slug === 'bang-ke-von-vay-vietinbank') {
        name = await api.templateExports.downloadVietinBank(fmt, tplDealerCode)
      } else {
        name = await api.templateExports.downloadLegacy(tpl.slug, fmt, tplDealerCode)
      }
      setFlashMsg({ ok: true, text: `Đã tải xuống biểu mẫu ${name}!` })
    } catch (e) {
      setErr(e.message)
    } finally {
      setTplBusy('')
    }
  }

  const switchMode = (nextMode) => {
    setHubMode(nextMode)
    if (nextMode === 'templates') setSearchParams({ tab: 'templates' })
    else setSearchParams({})
  }

  return (
    <div>
      <div className="card" style={{ marginBottom: 14, padding: '10px 16px' }}>
        <div className="card-header" style={{ marginBottom: 0 }}>
          <div>
            <h1 className="card-title">
              Trung tâm Báo cáo Rpt* (89) &amp; Mẫu in Hệ thống / Biểu mẫu Gốc (18)
            </h1>
            <div className="muted">
              Đầy đủ báo cáo quản trị, MauInHeThong, Thỏa thuận hủy PLHĐ (.docx/.pdf), Bảng kê vốn vay VietinBank &amp; 14+ mẫu Excel gốc
            </div>
          </div>
          <div className="row">
            <button type="button" className={`btn sm ${hubMode === 'rpt' ? '' : 'gray'}`} onClick={() => switchMode('rpt')}>
              89 Báo cáo Rpt*
            </button>
            <button type="button" className={`btn sm ${hubMode === 'templates' ? '' : 'gray'}`} onClick={() => switchMode('templates')}>
              Trung tâm Mẫu in &amp; 18 Biểu mẫu Gốc
            </button>
            <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }}
              onClick={() => api.templateExports.downloadMauInHeThong('xlsx').catch(e => setErr(e.message))}>
              Xuất MauInHeThong (.xlsx)
            </button>
            <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }}
              onClick={() => api.templateExports.downloadMauInHeThong('pdf').catch(e => setErr(e.message))}>
              In MauInHeThong (.pdf)
            </button>
          </div>
        </div>
      </div>

      <Flash msg={flashMsg} onClose={() => setFlashMsg(null)} />
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      {hubMode === 'templates' ? (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh mục 18 Mẫu in Hệ thống &amp; Báo cáo Gốc <span className="pill">{filteredTemplates.length} mẫu</span></h2>
              <div className="muted">Xuất trực tiếp file thật `.xlsx`, `.pdf` (PdfSharpCore) và `.docx` (OpenXML thuần C#)</div>
            </div>
            <div className="row">
              <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }}
                onClick={() => api.templateExports.downloadVietinBank('xlsx', tplDealerCode).catch(e => setErr(e.message))}>
                Bảng kê VietinBank (.xlsx)
              </button>
              <button type="button" className="btn sm" style={{ background: '#2563eb', borderColor: '#2563eb' }}
                onClick={() => api.templateExports.downloadCancelPlhd(selectedPlhdId || 'sample', 'docx').catch(e => setErr(e.message))}>
                Tải Thỏa thuận hủy PLHĐ (.docx)
              </button>
            </div>
          </div>

          <div className="filter-bar">
            <div className="f-item">
              <label>Tìm biểu mẫu</label>
              <input value={tplQuery} onChange={e => { setTplQuery(e.target.value); setTplPage(1) }} placeholder="MauInHeThong, VietinBank, Pivot..." />
            </div>
            <div className="f-item">
              <label>Nhóm biểu mẫu</label>
              <select value={tplCategory} onChange={e => { setTplCategory(e.target.value); setTplPage(1) }}>
                {tplCategories.map(c => <option key={c} value={c}>{c === 'ALL' ? 'Tất cả nhóm' : c}</option>)}
              </select>
            </div>
            <div className="f-item" style={{ minWidth: 185 }}>
              <PickerField label="Lọc Đại lý (tùy chọn)" type="dealer" value={tplDealerCode} onChange={setTplDealerCode} />
            </div>
            <div className="f-item" style={{ minWidth: 260 }}>
              <label>Biên bản / Hợp đồng hủy PLHĐ</label>
              <select value={selectedPlhdId} onChange={e => setSelectedPlhdId(e.target.value)}>
                <option value="sample">Mẫu chuẩn hợp đồng đại lý</option>
                {plhdCandidates.map(c => (
                  <option key={c.id} value={c.id}>
                    {c.cancelMinutesNo} · HĐ: {c.dlrCtrNo} ({c.dealerCode})
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Mã / Slug</th>
                  <th>Tên tệp gốc (2023.3.DMS.Sales)</th>
                  <th>Tên biểu mẫu / Báo cáo</th>
                  <th>Phân nhóm</th>
                  <th>Định dạng</th>
                  <th>Tải xuống / In</th>
                </tr>
              </thead>
              <tbody>
                {pagedTemplates.map((tpl, idx) => (
                  <tr key={tpl.slug} {...rowProps(tpl)}>
                    <td>{(tplPage - 1) * tplPageSize + idx + 1}</td>
                    <td className="mono">{tpl.slug}</td>
                    <td className="mono">{tpl.sourceFileName}</td>
                    <td style={{ fontWeight: 600 }}>{tpl.title}</td>
                    <td><span className="pill">{tpl.category}</span></td>
                    <td className="mono">{tpl.formatSupport}</td>
                    <td>
                      <div className="row">
                        {tpl.docxPath ? (
                          <button
                            type="button"
                            className="btn xs"
                            disabled={tplBusy === `${tpl.slug}:docx`}
                            style={{ background: '#2563eb', borderColor: '#2563eb' }}
                            onClick={() => runTemplateExport(tpl, 'docx')}
                          >
                            Word (.docx)
                          </button>
                        ) : (
                          <button
                            type="button"
                            className="btn xs"
                            disabled={tplBusy === `${tpl.slug}:xlsx`}
                            style={{ background: '#059669', borderColor: '#059669' }}
                            onClick={() => runTemplateExport(tpl, 'xlsx')}
                          >
                            Excel (.xlsx)
                          </button>
                        )}
                        <button
                          type="button"
                          className="btn xs"
                          disabled={tplBusy === `${tpl.slug}:pdf`}
                          style={{ background: '#dc2626', borderColor: '#dc2626' }}
                          onClick={() => runTemplateExport(tpl, 'pdf')}
                        >
                          PDF (.pdf)
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Pager page={tplPage} pageSize={tplPageSize} total={filteredTemplates.length} onPage={setTplPage} onPageSize={sz => { setTplPageSize(sz); setTplPage(1) }} />
        </div>
      ) : (
        <div className="dms-reports-split">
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
                    <div className="muted">Báo cáo quản trị · Nhóm {active.wave}</div>
                  </div>
                  <div className="row">
                    <button type="button" className="btn sm" onClick={() => runReport(active, filters)}>Chạy báo cáo</button>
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

                <div className="muted" style={{ marginBottom: 8 }}>
                  {loading ? 'Đang truy vấn dữ liệu báo cáo...' : `Kết quả: ${rows.length} bản ghi.`}
                </div>

                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        {cols.length > 0 ? cols.map(c => <th key={c}>{viFieldLabel(c)}</th>) : <th>Dữ liệu</th>}
                      </tr>
                    </thead>
                    <tbody>
                      {!loading && pagedRows.length === 0 && (
                        <tr><td colSpan={Math.max(1, cols.length)} className="center muted" style={{ padding: 20 }}>
                          Không có bản ghi nào khớp điều kiện lọc hiện tại.
                        </td></tr>
                      )}
                      {pagedRows.map((r, i) => (
                        <tr key={i} {...rowProps(r)}>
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
      )}
      {detailModal}
    </div>
  )
}
