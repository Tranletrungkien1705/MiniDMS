/**
 * SalesOrdersPage.jsx — Quản lý Đơn đặt hàng đại lý (Ord_SalesOrderRoot).
 * Mở toàn trang 4 tab cho tạo mới (/sales-orders/new) & xem/duyệt (/sales-orders/:sorCode).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, fmtDate } from '../api'
import { Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function SalesOrdersPage() {
  const navigate = useNavigate()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', SORStatus: '', SOType: '', Page: 1, PageSize: 15 })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  const load = async (f = filter) => {
    setLoading(true)
    try {
      const r = await api.salesOrders(f)
      setRows(r.items); setTotal(r.total)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Danh sách Đơn đặt hàng Đại lý',
        sheetName: 'SalesOrders',
        fileName: `MiniDMS_SalesOrders.${fmt}`,
        columns: ['Số đơn hàng', 'Loại', 'Mã ĐL', 'Tên Đại lý', 'Tháng đặt', 'Chính sách', 'Ngày đặt', 'SL yêu cầu', 'Trạng thái'],
        rows: rows.map(r => [
          r.sorCode,
          r.soType,
          r.dealerCode,
          r.dealerName || '',
          r.monthOrder || '',
          r.spCode || '',
          fmtDate(r.orderDate || r.createdDate),
          r.totalRequestedQuantity ?? r.details?.reduce((s, d) => s + (d.requestedQuantity || 0), 0) ?? 0,
          r.sorStatus
        ])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Danh sách Đơn đặt hàng Đại lý',
    onExportExcel: () => exportList('xlsx'),
    onExportPdf: () => exportList('pdf'),
  }, [rows])

  const openDetail = (code) => {
    if (!code) return
    navigate(`/sales-orders/${encodeURIComponent(code)}`)
  }

  return (
    <div data-no-row-detail="true">
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Đơn đặt hàng đại lý</h2>
            <div className="muted">Nghiệp vụ đặt hàng nhiều dòng · Kiểm tra hạn mức/Tồn đại lý/Giá · Duyệt cấp 1 → cấp 2 → Sinh xe</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/sales-orders/export', filter)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => navigate('/sales-orders/new')}>+ Tạo đơn đặt hàng</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item">
            <label>Từ khóa (Số ĐH / ĐL)</label>
            <input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="SOR..." />
          </div>
          <div className="f-item" style={{ minWidth: 200 }}>
            <PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} />
          </div>
          <div className="f-item">
            <label>Loại đơn</label>
            <select value={filter.SOType} onChange={e => setFilter({ ...filter, SOType: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="U">Ngoài kế hoạch</option>
              <option value="P">Theo kế hoạch</option>
            </select>
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.SORStatus} onChange={e => setFilter({ ...filter, SORStatus: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="P">Nháp</option>
              <option value="A">Đã duyệt</option>
              <option value="F">Hoàn tất</option>
              <option value="C">Đã hủy</option>
              <option value="R">Từ chối</option>
            </select>
          </div>
          <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Số đơn hàng</th>
                <th>Loại</th>
                <th>Đại lý</th>
                <th>Tháng đặt</th>
                <th>Chính sách</th>
                <th>Ngày đặt</th>
                <th className="right">SL yêu cầu</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có đơn đặt hàng.</td></tr>}
              {!loading && rows.map(r => (
                <tr key={r.sorCode || r.id} className="clickable" title="Nhấp đúp để mở hồ sơ đơn hàng toàn trang" onDoubleClick={() => openDetail(r.sorCode)}>
                  <td className="mono">
                    <Link className="dms-code-link" to={`/sales-orders/${encodeURIComponent(r.sorCode)}`} onClick={e => e.stopPropagation()}>
                      {r.sorCode}
                    </Link>
                  </td>
                  <td><span className="pill">{r.soType}</span></td>
                  <td><b>{r.dealerCode}</b> {r.dealerName ? `· ${r.dealerName}` : ''}</td>
                  <td className="mono">{r.monthOrder || '—'}</td>
                  <td>{r.spCode || '—'}</td>
                  <td>{fmtDate(r.orderDate || r.createdDate)}</td>
                  <td className="right">{r.totalRequestedQuantity ?? r.details?.reduce((s, d) => s + (d.requestedQuantity || 0), 0) ?? '—'}</td>
                  <td><StatusBadge value={r.sorStatus} /></td>
                  <td>
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDetail(r.sorCode) }}>Xem chi tiết</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager
          page={filter.Page}
          pageSize={filter.PageSize}
          total={total}
          onPage={p => setFilter({ ...filter, Page: p })}
          onPageSize={sz => setFilter({ ...filter, PageSize: sz, Page: 1 })}
        />
      </div>
    </div>
  )
}
