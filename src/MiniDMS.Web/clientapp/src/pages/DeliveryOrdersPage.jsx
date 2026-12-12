/**
 * DeliveryOrdersPage.jsx — Quản lý Lệnh xuất xe (Car_DeliveryOrder / LXX).
 * Mở toàn trang 4 tab cho tạo mới (/delivery-orders/new) & chi tiết thương mại LXX (/delivery-orders/:doNo).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, fetchAllPages, fmtDate } from '../api'
import { viStatus } from '../data/catalogRegistry'
import { Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function DeliveryOrdersPage() {
  const navigate = useNavigate()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', DeliveryOrderStatus: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.deliveryOrders(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      const { page: _p, Page: _P, PageSize: _ps, ...baseFilter } = filter
      const all = await fetchAllPages((p, sz) => api.deliveryOrders({ ...baseFilter, Page: p, PageSize: sz }))
      const list = all.items.length > 0 ? all.items : rows
      if (all.truncated) flash(false, `Chỉ xuất ${list.length.toLocaleString('vi-VN')}/${all.total.toLocaleString('vi-VN')} dòng (vượt giới hạn xuất). Vui lòng thu hẹp bộ lọc.`)
      await exportTableFile(fmt, {
        title: 'Danh sách Lệnh xuất xe',
        sheetName: 'LenhXuatXe',
        fileName: `MiniDMS_LenhXuatXe.${fmt}`,
        columns: ['Số lệnh xuất', 'Mã ĐL', 'Tên Đại lý', 'Địa chỉ giao', 'ĐV vận chuyển', 'Ngày tạo', 'Trạng thái'],
        rows: list.map(r => [r.deliveryOrderNo, r.dealerCode, r.md_DealerName || '', r.deliveryAddress || '', r.transportCompanyName || '', fmtDate(r.createdDate), viStatus(r.deliveryOrderStatus)])
      })
      if (!all.truncated) flash(true, `Đã xuất ${list.length.toLocaleString('vi-VN')} dòng theo bộ lọc.`)
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Danh sách Lệnh xuất xe',
    onExportExcel: () => exportList('xlsx'),
    onExportPdf: () => exportList('pdf'),
  }, [rows, filter.KeyWord, filter.DealerCode, filter.DeliveryOrderStatus])

  const openDetail = (no) => {
    if (!no) return
    navigate(`/delivery-orders/${encodeURIComponent(no)}`)
  }

  return (
    <div className="card" data-no-row-detail="true">
      <div className="card-header">
        <div>
          <h2 className="card-title">Lệnh xuất xe</h2>
          <div className="muted">Tạo lệnh xuất xe nhiều dòng · Chọn nhiều xe từ kho · Duyệt cấp 1/2 · Xem trước PDF A4 · Xuất CSV</div>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/delivery-orders/export', filter)}>Xuất CSV</button>
          <button type="button" className="btn sm" onClick={() => navigate('/delivery-orders/new')}>+ Tạo lệnh xuất xe</button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        <div className="f-item"><label>Số LXX / Từ khóa</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.DeliveryOrderStatus} onChange={e => setFilter({ ...filter, DeliveryOrderStatus: e.target.value })}>
            <option value="">Tất cả</option><option value="P">Nháp</option><option value="A1">Đã duyệt cấp 1</option><option value="A2">Đã duyệt cấp 2</option><option value="F">Hoàn tất</option><option value="C">Đã hủy</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Số lệnh xuất</th><th>Đại lý</th><th>Địa chỉ giao</th><th>ĐV vận chuyển</th><th>Ngày tạo</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Chưa có lệnh xuất xe.</td></tr>}
            {rows.map(r => (
              <tr key={r.deliveryOrderNo} className="clickable" title="Nhấp đúp để mở Lệnh xuất xe toàn trang" onDoubleClick={() => openDetail(r.deliveryOrderNo)}>
                <td className="mono">
                  <Link className="dms-code-link" to={`/delivery-orders/${encodeURIComponent(r.deliveryOrderNo)}`} onClick={e => e.stopPropagation()}>
                    {r.deliveryOrderNo}
                  </Link>
                </td>
                <td><b>{r.dealerCode}</b> {r.md_DealerName ? `· ${r.md_DealerName}` : ''}</td>
                <td>{r.deliveryAddress || '—'}</td>
                <td>{r.transportCompanyName || 'VinaCore Logistics'}</td>
                <td>{fmtDate(r.createdDate)}</td>
                <td><StatusBadge value={r.deliveryOrderStatus} /></td>
                <td>
                  <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDetail(r.deliveryOrderNo) }}>Xem chi tiết</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
    </div>
  )
}
