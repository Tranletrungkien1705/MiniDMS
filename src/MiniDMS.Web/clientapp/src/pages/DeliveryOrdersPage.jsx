import React, { useEffect, useState } from 'react'
import { api, downloadCsv, exportTableFile, fetchAllPages, fmtDate, todayIso } from '../api'
import { viStatus } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const emptyLine = () => ({ carId: '', storageCode: '', deliveryOutDate: todayIso(), deliveryExpectedDate: todayIso(), deliveryRemark: '' })

export default function DeliveryOrdersPage() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', DeliveryOrderStatus: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [openNo, setOpenNo] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.deliveryOrders(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      // Xuất TOÀN BỘ kết quả theo bộ lọc hiện tại (không chỉ trang đang xem)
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

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Lệnh xuất xe</h2>
          <div className="muted">Tạo lệnh xuất xe nhiều dòng · Chọn nhiều xe từ kho · Duyệt cấp 1/2 · Xuất CSV</div>
        </div>
        <div className="row">
          <button className="btn ghost sm" onClick={() => downloadCsv('/delivery-orders/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo lệnh xuất xe</button>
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
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Số lệnh xuất</th><th>Đại lý</th><th>Địa chỉ giao</th><th>ĐV vận chuyển</th><th>Ngày tạo</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Chưa có lệnh xuất xe.</td></tr>}
            {rows.map(r => (
              <tr key={r.deliveryOrderNo} className="clickable" title="Nhấp đúp để xem chi tiết" onDoubleClick={() => setOpenNo(r.deliveryOrderNo)}>
                <td className="mono"><b>{r.deliveryOrderNo}</b></td>
                <td><b>{r.dealerCode}</b> {r.md_DealerName ? `· ${r.md_DealerName}` : ''}</td>
                <td>{r.deliveryAddress || '—'}</td>
                <td>{r.transportCompanyName || '—'}</td>
                <td>{fmtDate(r.createdDate)}</td>
                <td><StatusBadge value={r.deliveryOrderStatus} /></td>
                <td><button className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenNo(r.deliveryOrderNo) }}>Chi tiết</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />

      {showCreate && <DoCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo LXX ${res?.deliveryOrderNo || ''}`); load({ ...filter, Page: 1 }) }} />}
      {openNo && <DoDetailModal no={openNo} onClose={() => setOpenNo(null)} onChanged={t => { if (t) flash(true, t); load(filter) }} />}
    </div>
  )
}

function DoCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({ deliveryOrderNo: '', dealerCode: '', md_DealerName: '', deliveryAddress: '', transportCompanyName: '', transportCompanyPhoneNo: '' })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.deliveryOrderSeq().then(r => { if (r?.deliveryOrderNo) setForm(f => ({ ...f, deliveryOrderNo: r.deliveryOrderNo })) }).catch(() => {})
  }, [])

  const setLine = (i, p) => setLines(prev => prev.map((x, j) => j === i ? { ...x, ...p } : x))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode) return setErr('Vui lòng chọn Đại lý.')
    const valid = lines.filter(l => l.carId.trim())
    if (valid.length === 0) return setErr('Cần chọn ít nhất 1 xe (Mã xe).')
    setSaving(true)
    try {
      const res = await api.deliveryOrderCreate({
        ...form,
        details: valid.map(l => ({
          carId: l.carId.trim(),
          storageCode: l.storageCode || undefined,
          deliveryOutDate: l.deliveryOutDate || undefined,
          deliveryExpectedDate: l.deliveryExpectedDate || undefined,
          deliveryRemark: l.deliveryRemark || undefined
        }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Lệnh xuất xe" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="do-form" className="btn" disabled={saving}>Lưu lệnh xuất</button></>}>
      <form id="do-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Số LXX</label><input value={form.deliveryOrderNo} onChange={e => setForm({ ...form, deliveryOrderNo: e.target.value })} /></div>
          <PickerField label="Đại lý" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })}
            onPickRow={r => setForm(p => ({ ...p, md_DealerName: getPropCI(r, 'dealerName') || '', deliveryAddress: getPropCI(r, 'companyAddress') || p.deliveryAddress }))} />
          <div><label>Địa chỉ giao xe</label><input value={form.deliveryAddress} onChange={e => setForm({ ...form, deliveryAddress: e.target.value })} /></div>
          <PickerField label="ĐV vận chuyển" type="transporter" value={form.transportCompanyName} onChange={v => setForm({ ...form, transportCompanyName: v })}
            onPickRow={r => setForm(p => ({ ...p, transportCompanyName: getPropCI(r, 'transporterName') || getPropCI(r, 'transporterCode') || '' }))} />
        </div>
        <div className="section-h">
          <span>Danh sách xe xuất ({lines.length} xe)</span>
          <div className="row">
            <button type="button" className="btn sm" onClick={() => setPicker({ multiCar: true })}>+ Chọn nhiều xe từ kho</button>
            <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng</button>
          </div>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>Mã xe *</th><th>Kho xuất</th><th>Ngày xuất</th><th>Ngày giao DK</th><th>Ghi chú</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input style={{ width: 140 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'deliverableCar' })}>…</button>
                    </div>
                  </td>
                  <td>
                    <div className="picker-box">
                      <input style={{ width: 100 }} value={l.storageCode} onChange={e => setLine(idx, { storageCode: e.target.value })} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'storage' })}>…</button>
                    </div>
                  </td>
                  <td><input type="date" value={l.deliveryOutDate} onChange={e => setLine(idx, { deliveryOutDate: e.target.value })} /></td>
                  <td><input type="date" value={l.deliveryExpectedDate} onChange={e => setLine(idx, { deliveryExpectedDate: e.target.value })} /></td>
                  <td><input value={l.deliveryRemark} onChange={e => setLine(idx, { deliveryRemark: e.target.value })} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker && (
        <PopupPickerModal
          type={picker.multiCar ? 'deliverableCar' : picker.type}
          multi={Boolean(picker.multiCar)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multiCar) {
              const rows = sel.map(r => ({ carId: getPropCI(r, 'carId') || '', storageCode: getPropCI(r, 'storageCodeCurrent') || '', deliveryOutDate: todayIso(), deliveryExpectedDate: todayIso(), deliveryRemark: '' }))
              const carDealer = getPropCI(sel[0], 'dealerCode')
              if (carDealer) setForm(p => ({ ...p, dealerCode: carDealer }))
              setLines(prev => [...prev.filter(x => x.carId), ...rows])
            } else if (picker.type === 'deliverableCar' || picker.type === 'car') {
              const carDealer = getPropCI(sel, 'dealerCode')
              if (carDealer) setForm(p => ({ ...p, dealerCode: carDealer }))
              setLine(picker.rowIdx, { carId: getPropCI(sel, 'carId') || '' })
            } else if (picker.type === 'storage') {
              setLine(picker.rowIdx, { storageCode: getPropCI(sel, 'storageCode') || '' })
            }
          }}
        />
      )}
    </Modal>
  )
}

function DoDetailModal({ no, onClose, onChanged }) {
  const [d, setD] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const load = () => api.deliveryOrderGet(no).then(setD).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [no])
  const act = async (fn, t) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text: t }); await load(); onChanged(t) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = String(d?.deliveryOrderStatus || '').toUpperCase()

  return (
    <Modal title={`Lệnh xuất xe: ${no}`} size="wide" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!d ? <div className="muted">Đang tải...</div> : (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Số LXX</span><span className="v mono">{d.deliveryOrderNo}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={d.deliveryOrderStatus} /></span></div>
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{d.dealerCode}</span></div>
            <div className="dl-item"><span className="k">ĐV vận chuyển</span><span className="v">{d.transportCompanyName || '—'}</span></div>
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã xe</th><th>Kho</th><th>Ngày xuất</th><th>Ngày giao DK</th><th>Xác nhận</th></tr></thead>
              <tbody>
                {(d.details || []).map((x, i) => (
                  <tr key={i}><td className="mono">{x.carId}</td><td>{x.storageCode || '—'}</td><td>{fmtDate(x.deliveryOutDate)}</td><td>{fmtDate(x.deliveryExpectedDate)}</td><td><StatusBadge value={x.confirmStatus} /></td></tr>
                ))}
              </tbody>
            </table>
          </div>
          <div className="row no-print" style={{ marginTop: 14, flexWrap: 'wrap' }}>
            <button type="button" className="btn ghost sm" onClick={() => window.print()}>In LXX</button>
            {st === 'P' && <button className="btn success sm" disabled={busy} onClick={() => act(() => api.deliveryOrderApprove1(no), 'Đã duyệt cấp 1 LXX')}>Duyệt 1</button>}
            {st === 'A1' && <button className="btn success sm" disabled={busy} onClick={() => act(() => api.deliveryOrderApprove2(no), 'Đã duyệt cấp 2 LXX')}>Duyệt 2</button>}
            {(st === 'P' || st === 'A1' || st === 'A2') && <button className="btn warning sm" disabled={busy} onClick={() => act(() => api.deliveryOrderCancel(no), 'Đã hủy LXX')}>Hủy LXX</button>}
            {(st === 'P' || st === 'R' || st === 'C') && <button className="btn danger sm" disabled={busy} style={{ marginLeft: 'auto' }} onClick={async () => { await act(() => api.deliveryOrderDelete(no), `Đã xóa LXX ${no}`); onClose() }}>Xóa</button>}
          </div>
        </>
      )}
    </Modal>
  )
}
