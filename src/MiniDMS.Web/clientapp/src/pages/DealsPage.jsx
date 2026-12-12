/**
 * DealsPage.jsx — Giao dịch Bán lẻ / Bán ngang Đại lý (Dls_Deal).
 * Mở toàn trang 4 tab cho tạo mới (/deals/new) & chi tiết/bàn giao (/deals/:dealNo).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportTableFile, fmtDate, fmtMoney } from '../api'
import { Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function DealsPage() {
  const navigate = useNavigate()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.deals(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Giao dịch Bán lẻ / Bán ngang Đại lý',
        sheetName: 'GiaoDichBanLe',
        fileName: `MiniDMS_Deals.${fmt}`,
        columns: ['Số Deal', 'Đại lý', 'Loại bán', 'Khách hàng mua', 'SĐT', 'Xe / VIN', 'Model', 'Giá bán', 'Ngày GD', 'Trạng thái'],
        rows: rows.map(r => {
          const d0 = r.details?.[0]
          const sumPrice = (r.details || []).reduce((s, x) => s + (Number(x.price) || 0), 0)
          return [r.dealNo, r.dealerCode, r.salesType, r.buyerName || r.customerCodeBuyer || '', r.buyerPhone || '', d0?.vin || d0?.carId || '', d0?.modelCode || '', sumPrice, fmtDate(r.dealDate), r.dealStatus || d0?.deliveryStatus || 'P']
        })
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Giao dịch Bán lẻ / Bán ngang Đại lý',
    onExportExcel: () => exportList('xlsx'),
    onExportPdf: () => exportList('pdf'),
  }, [rows])

  const openDetail = (no) => {
    if (!no) return
    navigate(`/deals/${encodeURIComponent(no)}`)
  }

  return (
    <div className="card" data-no-row-detail="true">
      <div className="card-header">
        <div>
          <h2 className="card-title">Giao dịch Bán lẻ / Bán ngang Đại lý</h2>
          <div className="muted">Chọn Khách hàng đại lý · Chọn xe đa dòng · Duyệt giao xe · Liên thông 1-click sang Thanh toán &amp; Hóa đơn VAT</div>
        </div>
        <div className="row">
          <button type="button" className="btn sm" onClick={() => navigate('/deals/new')}>+ Tạo giao dịch bán xe</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Số Deal</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="2606DEAL..." /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Số Deal</th>
              <th>Đại lý</th>
              <th>Loại bán</th>
              <th>Khách hàng mua</th>
              <th>Xe / VIN</th>
              <th className="right">Giá bán</th>
              <th>Ngày GD</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có giao dịch.</td></tr>}
            {rows.map(r => {
              const d0 = r.details?.[0]
              const status = r.dealStatus || d0?.deliveryStatus || 'P'
              const sumPrice = (r.details || []).reduce((s, x) => s + (Number(x.price) || 0), 0)
              return (
                <tr key={r.dealNo} className="clickable" title="Nhấp đúp để mở hồ sơ giao dịch toàn trang" onDoubleClick={() => openDetail(r.dealNo)}>
                  <td className="mono">
                    <Link className="dms-code-link" to={`/deals/${encodeURIComponent(r.dealNo)}`} onClick={e => e.stopPropagation()}>
                      {r.dealNo}
                    </Link>
                  </td>
                  <td><b>{r.dealerCode}</b></td>
                  <td><span className="pill">{r.salesType}</span></td>
                  <td>
                    <div><b>{r.buyerName || r.customerCodeBuyer || '—'}</b></div>
                    {r.buyerPhone && <div className="muted">{r.buyerPhone}</div>}
                  </td>
                  <td>
                    <div className="mono">{d0?.vin || d0?.carId || '—'}</div>
                    {d0?.modelCode && <div className="muted">{d0.modelCode}{d0.plateNo ? ` · ${d0.plateNo}` : ''}</div>}
                  </td>
                  <td className="right mono"><b>{sumPrice > 0 ? fmtMoney(sumPrice) : '—'}</b></td>
                  <td>{fmtDate(r.dealDate)}</td>
                  <td><StatusBadge value={status} /></td>
                  <td>
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDetail(r.dealNo) }}>Xem chi tiết</button>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
    </div>
  )
}
