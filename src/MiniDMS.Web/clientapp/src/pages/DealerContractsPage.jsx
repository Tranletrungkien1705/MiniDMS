/**
 * DealerContractsPage.jsx — Quản lý Hợp đồng đại lý (Ct_DealerContract).
 * Mở toàn trang 4 tab cho tạo mới (/dealer-contracts/new) & chi tiết/duyệt (/dealer-contracts/:dlrCtrNo).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, fmtDate } from '../api'
import { Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function DealerContractsPage() {
  const navigate = useNavigate()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', DlrCtrStatus: '', Page: 1, PageSize: 15 })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    setLoading(true)
    try { const r = await api.contracts(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Danh sách Hợp đồng Đại lý (Ct_DealerContract)',
        sheetName: 'DealerContracts',
        fileName: `MiniDMS_DealerContracts.${fmt}`,
        columns: ['Số HĐ', 'Đại lý', 'Loại TT', 'Ngân hàng MD', 'Ngày HĐ', 'Trạng thái'],
        rows: rows.map(r => [r.dlrCtrNo, r.dealerCode, r.dcpType || '', r.bankCodeMD || '', fmtDate(r.contractDate || r.createdDate), r.dlrCtrStatus])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Danh sách Hợp đồng Đại lý (Ct_DealerContract)',
    onExportExcel: () => exportList('xlsx'),
    onExportPdf: () => exportList('pdf'),
  }, [rows])

  const openDetail = (no) => {
    if (!no) return
    navigate(`/dealer-contracts/${encodeURIComponent(no)}`)
  }

  return (
    <div data-no-row-detail="true">
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Hợp đồng đại lý (Ct_DealerContract)</h2>
            <div className="muted">Đa dòng xe (chọn từ Kho xe / Model-Spec-Màu) · Gán ngân hàng MD · Duyệt ĐL → Duyệt HQ1 → Duyệt HQ2</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/dealer-contracts/export', filter)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => navigate('/dealer-contracts/new')}>+ Tạo hợp đồng ĐL</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item">
            <label>Số hợp đồng / Từ khóa</label>
            <input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="HĐ..." />
          </div>
          <div className="f-item" style={{ minWidth: 200 }}>
            <PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} />
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.DlrCtrStatus} onChange={e => setFilter({ ...filter, DlrCtrStatus: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="NS">Chưa ký (NS)</option>
              <option value="S">Đã ký (S)</option>
              <option value="AJ">Đã điều chỉnh (AJ)</option>
              <option value="C">Đã hủy (C)</option>
            </select>
          </div>
          <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Số HĐ</th>
                <th>Đại lý</th>
                <th>Loại thanh toán</th>
                <th>Ngân hàng MD</th>
                <th>Ngày HĐ</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Chưa có hợp đồng.</td></tr>}
              {!loading && rows.map(r => (
                <tr key={r.dlrCtrNo || r.id} className="clickable" title="Nhấp đúp để mở hồ sơ hợp đồng toàn trang" onDoubleClick={() => openDetail(r.dlrCtrNo)}>
                  <td className="mono">
                    <Link className="dms-code-link" to={`/dealer-contracts/${encodeURIComponent(r.dlrCtrNo)}`} onClick={e => e.stopPropagation()}>
                      {r.dlrCtrNo}
                    </Link>
                  </td>
                  <td><b>{r.dealerCode}</b></td>
                  <td><span className="pill">{r.dcpType || '—'}</span></td>
                  <td>{r.bankCodeMD || '—'}</td>
                  <td>{fmtDate(r.contractDate || r.createdDate)}</td>
                  <td><StatusBadge value={r.dlrCtrStatus} /></td>
                  <td>
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDetail(r.dlrCtrNo) }}>Xem chi tiết</button>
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
