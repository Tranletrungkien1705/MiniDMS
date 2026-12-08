/**
 * BiFisIntegrationPage.jsx — Quản trị Tích hợp Kho dữ liệu BI FIS (API.BI.FIS).
 * Bao phủ đủ 4 đặc tả phân hệ: TCKT (KT.01–03), BHMKT (BH.01–06, MKT.01–06),
 * DICHVU (DV.01–18), PTDL_CSKH (PTDL.01–09, CSKH.01–10).
 */
import React, { useEffect, useState } from 'react'
import { api, fmtDate, fmtMoney, fmtNum } from '../api'
import { Flash, Modal, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { Icon } from '../components/EnterprisePrimitives'

const DOMAINS = [
  { key: 'ALL', label: 'Tất cả 4 phân hệ', badge: 'FIS BI' },
  { key: 'TCKT', label: 'Tài chính Kế toán (KT.01–03)', badge: 'TCKT' },
  { key: 'BHMKT', label: 'Bán hàng & Marketing (BH/MKT)', badge: 'BHMKT' },
  { key: 'DICHVU', label: 'Dịch vụ & Bảo hành (DV.01–18)', badge: 'DICHVU' },
  { key: 'PTDL_CSKH', label: 'Phát triển ĐL & CSKH', badge: 'PTDL+CSKH' },
]

function IndicatorModal({ initial, onClose, onSaved }) {
  const isEdit = Boolean(initial?.id)
  const [form, setForm] = useState({
    indicatorCode: initial?.indicatorCode || '',
    domainCode: initial?.domainCode || 'BHMKT',
    reportGroup: initial?.reportGroup || 'BH.01',
    reportTitle: initial?.reportTitle || '',
    indicatorName: initial?.indicatorName || '',
    factTableName: initial?.factTableName || 'F_Transactions',
    dimensionKeys: initial?.dimensionKeys || 'Thời gian, Đại lý, Model',
    dataSource: initial?.dataSource || 'DMS',
    syncFrequency: initial?.syncFrequency || 'Daily',
    periodCode: initial?.periodCode || new Date().toISOString().slice(0, 7),
    dealerCode: initial?.dealerCode || 'ALL',
    modelCode: initial?.modelCode || 'ALL',
    unit: initial?.unit || 'Xe',
    targetValue: initial?.targetValue ?? 0,
    actualValue: initial?.actualValue ?? 0,
    previousValue: initial?.previousValue ?? 0,
    flagActive: initial?.flagActive || '1',
    remark: initial?.remark || ''
  })
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setSaving(true); setErr('')
    try {
      const payload = {
        ...form,
        targetValue: Number(form.targetValue || 0),
        actualValue: Number(form.actualValue || 0),
        previousValue: Number(form.previousValue || 0),
      }
      if (isEdit) {
        await api.biFis.updateIndicator(initial.id, payload)
        onSaved(`Đã cập nhật chỉ tiêu BI FIS ${form.indicatorCode}!`)
      } else {
        await api.biFis.createIndicator(payload)
        onSaved(`Đã thêm mới chỉ tiêu BI FIS ${form.indicatorCode}!`)
      }
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Modal
      title={isEdit ? `Cập nhật chỉ tiêu BI FIS — ${initial.indicatorCode}` : 'Thêm chỉ tiêu tích hợp BI FIS'}
      size="wide"
      onClose={onClose}
      footer={(
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="bifis-form" className="btn" disabled={saving}>
            {saving ? 'Đang lưu...' : 'Lưu chỉ tiêu'}
          </button>
        </>
      )}
    >
      <form id="bifis-form" onSubmit={handleSubmit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div>
            <label>Mã chỉ tiêu FIS *</label>
            <input required readOnly={isEdit} value={form.indicatorCode} onChange={e => setForm(p => ({ ...p, indicatorCode: e.target.value }))} placeholder="VD: BH.05.02" />
          </div>
          <div>
            <label>Phân hệ đặc tả *</label>
            <select value={form.domainCode} onChange={e => setForm(p => ({ ...p, domainCode: e.target.value }))}>
              <option value="TCKT">TCKT (KT.01 – KT.03)</option>
              <option value="BHMKT">BHMKT (BH.01 – 06, MKT.01 – 06)</option>
              <option value="DICHVU">DICHVU (DV.01 – DV.18)</option>
              <option value="PTDL_CSKH">PTDL_CSKH (PTDL.01 – 09, CSKH.01 – 10)</option>
            </select>
          </div>
          <div>
            <label>Nhóm báo cáo</label>
            <input value={form.reportGroup} onChange={e => setForm(p => ({ ...p, reportGroup: e.target.value }))} placeholder="KT.01 / BH.04 / DV.01..." />
          </div>
          <div>
            <label>Tên chỉ tiêu phân tích *</label>
            <input required value={form.indicatorName} onChange={e => setForm(p => ({ ...p, indicatorName: e.target.value }))} />
          </div>
          <div>
            <label>Tên báo cáo BI FIS</label>
            <input value={form.reportTitle} onChange={e => setForm(p => ({ ...p, reportTitle: e.target.value }))} />
          </div>
          <div>
            <label>Bảng Fact / Dim nguồn</label>
            <input value={form.factTableName} onChange={e => setForm(p => ({ ...p, factTableName: e.target.value }))} />
          </div>
          <div>
            <label>Các chiều Dimension</label>
            <input value={form.dimensionKeys} onChange={e => setForm(p => ({ ...p, dimensionKeys: e.target.value }))} />
          </div>
          <div>
            <label>Hệ thống nguồn</label>
            <input value={form.dataSource} onChange={e => setForm(p => ({ ...p, dataSource: e.target.value }))} />
          </div>
          <div>
            <label>Tần suất đồng bộ</label>
            <select value={form.syncFrequency} onChange={e => setForm(p => ({ ...p, syncFrequency: e.target.value }))}>
              <option value="Daily">Daily</option>
              <option value="12 hours">12 hours</option>
              <option value="Monthly">Monthly</option>
              <option value="Quarterly">Quarterly</option>
            </select>
          </div>
          <div>
            <label>Kỳ dữ liệu (YYYY-MM)</label>
            <input value={form.periodCode} onChange={e => setForm(p => ({ ...p, periodCode: e.target.value }))} />
          </div>
          <div>
            <label>Phạm vi Đại lý</label>
            <input value={form.dealerCode} onChange={e => setForm(p => ({ ...p, dealerCode: e.target.value }))} />
          </div>
          <div>
            <label>Đơn vị tính</label>
            <input value={form.unit} onChange={e => setForm(p => ({ ...p, unit: e.target.value }))} />
          </div>
          <div>
            <label>Giá trị mục tiêu</label>
            <input type="number" step="any" value={form.targetValue} onChange={e => setForm(p => ({ ...p, targetValue: e.target.value }))} />
          </div>
          <div>
            <label>Giá trị thực tế</label>
            <input type="number" step="any" value={form.actualValue} onChange={e => setForm(p => ({ ...p, actualValue: e.target.value }))} />
          </div>
          <div>
            <label>Giá trị kỳ trước</label>
            <input type="number" step="any" value={form.previousValue} onChange={e => setForm(p => ({ ...p, previousValue: e.target.value }))} />
          </div>
          <div>
            <label>Ghi chú</label>
            <input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} />
          </div>
        </div>
      </form>
    </Modal>
  )
}

export default function BiFisIntegrationPage() {
  const [subTab, setSubTab] = useState('indicators') // indicators | feeds | logs
  const [overview, setOverview] = useState(null)
  const [msg, setMsg] = useState(null)
  const [syncing, setSyncing] = useState(false)
  const [exporting, setExporting] = useState(false)

  // Indicators tab state
  const [domainFilter, setDomainFilter] = useState('ALL')
  const [kw, setKw] = useState('')
  const [dealerFilter, setDealerFilter] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [indData, setIndData] = useState({ items: [], total: 0 })
  const [loadingInd, setLoadingInd] = useState(false)
  const [editModal, setEditModal] = useState(null)

  // Feeds tab state
  const [feedDomain, setFeedDomain] = useState('BHMKT')
  const [feedDealer, setFeedDealer] = useState('')
  const [feedData, setFeedData] = useState(null)
  const [loadingFeed, setLoadingFeed] = useState(false)

  // Logs tab state
  const [logPage, setLogPage] = useState(1)
  const [logPageSize, setLogPageSize] = useState(15)
  const [logData, setLogData] = useState({ items: [], total: 0 })
  const [loadingLogs, setLoadingLogs] = useState(false)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  const loadOverview = async () => {
    try { setOverview(await api.biFis.overview()) } catch (e) { flash(false, e.message) }
  }

  const loadIndicators = async (p = page, sz = pageSize, dom = domainFilter) => {
    setLoadingInd(true)
    try {
      const r = await api.biFis.indicators({
        DomainCode: dom === 'ALL' ? '' : dom,
        KeyWord: kw,
        DealerCode: dealerFilter,
        SyncStatus: statusFilter,
        Page: p,
        PageSize: sz
      })
      setIndData(r)
    } catch (e) { flash(false, e.message) }
    finally { setLoadingInd(false) }
  }

  const loadFeed = async (dom = feedDomain, dc = feedDealer) => {
    setLoadingFeed(true)
    try {
      setFeedData(await api.biFis.feed(dom, { dealerCode: dc }))
    } catch (e) { flash(false, e.message) }
    finally { setLoadingFeed(false) }
  }

  const loadLogs = async (p = logPage, sz = logPageSize) => {
    setLoadingLogs(true)
    try {
      setLogData(await api.biFis.logs({ Page: p, PageSize: sz }))
    } catch (e) { flash(false, e.message) }
    finally { setLoadingLogs(false) }
  }

  useEffect(() => { loadOverview() }, [])
  useEffect(() => { if (subTab === 'indicators') loadIndicators(page, pageSize, domainFilter) }, [subTab, page, pageSize, domainFilter])
  useEffect(() => { if (subTab === 'feeds') loadFeed(feedDomain, feedDealer) }, [subTab, feedDomain])
  useEffect(() => { if (subTab === 'logs') loadLogs(logPage, logPageSize) }, [subTab, logPage, logPageSize])

  const handleSyncNow = async () => {
    setSyncing(true)
    try {
      const log = await api.biFis.sync({ domainCode: domainFilter === 'ALL' ? 'ALL' : domainFilter })
      flash(true, `Đồng bộ BI FIS hoàn tất (${log.durationMs}ms): ${log.summaryText || log.message || 'Thành công'}`)
      await loadOverview()
      if (subTab === 'indicators') await loadIndicators(1, pageSize, domainFilter)
      if (subTab === 'feeds') await loadFeed(feedDomain, feedDealer)
      if (subTab === 'logs') await loadLogs(1, logPageSize)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setSyncing(false)
    }
  }

  const handleExport = async (fmt) => {
    setExporting(true)
    try {
      const params = { domainCode: domainFilter === 'ALL' ? '' : domainFilter }
      if (fmt === 'xlsx') await api.biFis.exportXlsx(params)
      else await api.biFis.exportPdf(params)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setExporting(false)
    }
  }

  const handleDeleteIndicator = async (item) => {
    try {
      await api.biFis.deleteIndicator(item.id)
      flash(true, `Đã xóa chỉ tiêu ${item.indicatorCode}.`)
      await loadOverview()
      await loadIndicators(page, pageSize, domainFilter)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h1 className="card-title">
              <Icon name="chart" size={18} />
              Tích hợp Kho dữ liệu BI FIS (4 Phân hệ Đặc tả)
              <span className="pill">API.BI.FIS</span>
            </h1>
            <div className="muted">
              Đồng bộ chuẩn 4 phân hệ Excel: TCKT (KT.01–03) · BHMKT (BH.01–06, MKT.01–06) · Dịch vụ (DV.01–18) · PTDL &amp; CSKH
            </div>
          </div>
          <div className="row">
            <button
              type="button"
              className="btn sm"
              disabled={exporting}
              style={{ background: '#059669', borderColor: '#059669' }}
              onClick={() => handleExport('xlsx')}
            >
              Xuất Excel (.xlsx)
            </button>
            <button
              type="button"
              className="btn sm"
              disabled={exporting}
              style={{ background: '#dc2626', borderColor: '#dc2626' }}
              onClick={() => handleExport('pdf')}
            >
              In / Tải PDF
            </button>
            <button type="button" className="btn sm" disabled={syncing} onClick={handleSyncNow}>
              {syncing ? 'Đang đồng bộ...' : 'Đồng bộ DMS → BI FIS'}
            </button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        {overview && (
          <div className="kpi-grid" style={{ marginBottom: 14 }}>
            <div className="kpi-card">
              <div className="kpi-label">Chỉ tiêu BI FIS</div>
              <div className="kpi-value">{overview.totalIndicators}</div>
              <div className="kpi-sub">Đạt: {overview.syncedCount} · Cảnh báo: {overview.warningCount}</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Hoàn thành TB KPI</div>
              <div className="kpi-value">{overview.avgFulfillmentPercent}%</div>
              <div className="kpi-sub">Trên 4 phân hệ đặc tả</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Doanh thu Hóa đơn / TT</div>
              <div className="kpi-value" style={{ fontSize: 18 }}>{fmtMoney(overview.totalWholesaleRevenue)}</div>
              <div className="kpi-sub">Nguồn TCKT · F_Doanh thu</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Kho xe · ĐL · TVBH</div>
              <div className="kpi-value">{overview.activeVehicles} xe</div>
              <div className="kpi-sub">VIN: {overview.mappedVins} · ĐL: {overview.activeDealers} · CC: {overview.issuedCertificates}</div>
            </div>
          </div>
        )}

        <div className="row" style={{ marginBottom: 12, gap: 6, flexWrap: 'wrap' }}>
          <button type="button" className={`btn sm ${subTab === 'indicators' ? '' : 'gray'}`} onClick={() => setSubTab('indicators')}>
            1. Chỉ tiêu BI FIS (KPI &amp; Ngưỡng)
          </button>
          <button type="button" className={`btn sm ${subTab === 'feeds' ? '' : 'gray'}`} onClick={() => setSubTab('feeds')}>
            2. Dữ liệu Fact Trực tiếp từ DMS
          </button>
          <button type="button" className={`btn sm ${subTab === 'logs' ? '' : 'gray'}`} onClick={() => setSubTab('logs')}>
            3. Nhật ký Đồng bộ ({logData.total || overview?.lastSync?.id || 0})
          </button>
        </div>

        {subTab === 'indicators' && (
          <>
            <div className="row" style={{ marginBottom: 10, gap: 6, flexWrap: 'wrap' }}>
              {DOMAINS.map(d => (
                <button
                  key={d.key}
                  type="button"
                  className={`btn xs ${domainFilter === d.key ? '' : 'ghost'}`}
                  onClick={() => { setDomainFilter(d.key); setPage(1) }}
                >
                  {d.label}
                </button>
              ))}
            </div>

            <div className="filter-bar">
              <div className="f-item">
                <label>Từ khóa chỉ tiêu</label>
                <input value={kw} onChange={e => setKw(e.target.value)} placeholder="Mã / Tên chỉ tiêu / Bảng Fact..." />
              </div>
              <div className="f-item" style={{ minWidth: 185 }}>
                <PickerField label="Đại lý" type="dealer" value={dealerFilter} onChange={setDealerFilter} />
              </div>
              <div className="f-item">
                <label>Trạng thái đồng bộ</label>
                <select value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
                  <option value="">Tất cả</option>
                  <option value="SYNCED">SYNCED (Đạt)</option>
                  <option value="WARNING">WARNING (&lt;60%)</option>
                </select>
              </div>
              <button type="button" className="btn sm" onClick={() => { setPage(1); loadIndicators(1, pageSize, domainFilter) }}>Tìm kiếm</button>
              <button type="button" className="btn sm" onClick={() => setEditModal({})}>+ Thêm chỉ tiêu</button>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã CT</th>
                    <th>Phân hệ</th>
                    <th>Nhóm</th>
                    <th>Tên chỉ tiêu phân tích</th>
                    <th>Bảng Fact</th>
                    <th>Nguồn</th>
                    <th>Tần suất</th>
                    <th>Kỳ</th>
                    <th>ĐL</th>
                    <th>Mục tiêu</th>
                    <th>Thực tế</th>
                    <th>% HT</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {loadingInd && <tr><td colSpan={14} className="center muted">Đang tải chỉ tiêu BI FIS...</td></tr>}
                  {!loadingInd && indData.items.length === 0 && <tr><td colSpan={14} className="center muted">Chưa có chỉ tiêu phù hợp.</td></tr>}
                  {!loadingInd && indData.items.map(it => (
                    <tr key={it.id}>
                      <td className="mono">{it.indicatorCode}</td>
                      <td><span className="pill">{it.domainCode}</span></td>
                      <td className="mono">{it.reportGroup}</td>
                      <td style={{ maxWidth: 260 }}>{it.indicatorName}</td>
                      <td className="mono">{it.factTableName}</td>
                      <td>{it.dataSource}</td>
                      <td>{it.syncFrequency}</td>
                      <td className="mono">{it.periodCode}</td>
                      <td className="mono">{it.dealerCode}</td>
                      <td style={{ textAlign: 'right' }}>{fmtNum(it.targetValue)} {it.unit}</td>
                      <td style={{ textAlign: 'right', fontWeight: 700 }}>{fmtNum(it.actualValue)}</td>
                      <td style={{ textAlign: 'right', fontWeight: 700, color: it.fulfillmentPercent < 60 ? 'var(--danger)' : 'var(--success)' }}>
                        {it.fulfillmentPercent}%
                      </td>
                      <td><StatusBadge value={it.syncStatus} /></td>
                      <td>
                        <div className="row">
                          <button type="button" className="btn ghost xs" onClick={() => setEditModal(it)}>Sửa</button>
                          <button type="button" className="btn danger xs" onClick={() => handleDeleteIndicator(it)}>Xóa</button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={page} pageSize={pageSize} total={indData.total} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
          </>
        )}

        {subTab === 'feeds' && (
          <>
            <div className="filter-bar">
              <div className="f-item">
                <label>Chọn đặc tả phân hệ BI FIS</label>
                <select value={feedDomain} onChange={e => setFeedDomain(e.target.value)}>
                  <option value="TCKT">1. Tài chính Kế toán (KT.01 – KT.03)</option>
                  <option value="BHMKT">2. Bán hàng &amp; Marketing (BH.01 – 06, MKT.01 – 06)</option>
                  <option value="DICHVU">3. Dịch vụ &amp; Bảo hành (DV.01 – DV.18)</option>
                  <option value="PTDL_CSKH">4. Phát triển Đại lý &amp; CSKH (PTDL.01 – 09, CSKH.01 – 10)</option>
                </select>
              </div>
              <div className="f-item" style={{ minWidth: 190 }}>
                <PickerField label="Lọc theo Đại lý" type="dealer" value={feedDealer} onChange={setFeedDealer} />
              </div>
              <button type="button" className="btn sm" onClick={() => loadFeed(feedDomain, feedDealer)}>Truy vấn Fact Live</button>
            </div>

            {loadingFeed && <div className="muted" style={{ padding: 16 }}>Đang tổng hợp dữ liệu Fact trực tiếp từ DMS...</div>}
            {!loadingFeed && feedData?.sections?.map(sec => (
              <div key={sec.code} className="card" style={{ marginTop: 12, border: '1px solid var(--border)' }}>
                <div className="card-header" style={{ marginBottom: 8 }}>
                  <div>
                    <h3 className="card-title">{sec.title}</h3>
                    <div className="muted">Bảng Fact: <span className="mono">{sec.factTable}</span> · Nguồn: {sec.sourceSystem} · Chu kỳ: {sec.frequency} · Số dòng: {sec.rows.length}</div>
                  </div>
                </div>
                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        {sec.columns.map((c, idx) => <th key={idx}>{c}</th>)}
                      </tr>
                    </thead>
                    <tbody>
                      {sec.rows.length === 0 && (
                        <tr><td colSpan={Math.max(1, sec.columns.length)} className="center muted">Chưa có bản ghi phát sinh.</td></tr>
                      )}
                      {sec.rows.map((row, rIdx) => {
                        const vals = Object.values(row)
                        return (
                          <tr key={rIdx}>
                            {sec.columns.map((_, cIdx) => {
                              const v = vals[cIdx]
                              return <td key={cIdx}>{typeof v === 'number' ? fmtNum(v) : (v ?? '—')}</td>
                            })}
                          </tr>
                        )
                      })}
                    </tbody>
                  </table>
                </div>
              </div>
            ))}
          </>
        )}

        {subTab === 'logs' && (
          <>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Batch</th>
                    <th>Phân hệ</th>
                    <th>Số CT</th>
                    <th>Thời gian (ms)</th>
                    <th>Người chạy</th>
                    <th>Thời điểm</th>
                    <th>Chi tiết đồng bộ</th>
                    <th>Trạng thái</th>
                  </tr>
                </thead>
                <tbody>
                  {loadingLogs && <tr><td colSpan={9} className="center muted">Đang tải nhật ký...</td></tr>}
                  {!loadingLogs && logData.items.length === 0 && <tr><td colSpan={9} className="center muted">Chưa có nhật ký đồng bộ.</td></tr>}
                  {!loadingLogs && logData.items.map(lg => (
                    <tr key={lg.id}>
                      <td className="mono">{lg.id}</td>
                      <td className="mono">{lg.batchCode}</td>
                      <td><span className="pill">{lg.domainCode}</span></td>
                      <td>{lg.recordCount}</td>
                      <td>{lg.durationMs}</td>
                      <td>{lg.triggeredBy}</td>
                      <td>{fmtDate(lg.syncedAt)}</td>
                      <td>{lg.summaryText}</td>
                      <td><StatusBadge value={lg.status} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={logPage} pageSize={logPageSize} total={logData.total} onPage={setLogPage} onPageSize={sz => { setLogPageSize(sz); setLogPage(1) }} />
          </>
        )}
      </div>

      {editModal && (
        <IndicatorModal
          initial={editModal.id ? editModal : null}
          onClose={() => setEditModal(null)}
          onSaved={(text) => {
            setEditModal(null)
            flash(true, text)
            loadOverview()
            loadIndicators(page, pageSize, domainFilter)
          }}
        />
      )}
    </div>
  )
}
