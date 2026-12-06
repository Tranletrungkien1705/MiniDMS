import React, { useEffect, useState } from 'react'
import { api, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'

const emptyLine = () => ({ carId: '', ctrCarId: '', price: 650000000, plateNo: '', cusInvoiceNo: '' })

export default function DealsPage() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [openNo, setOpenNo] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.deals(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Giao dịch Bán lẻ / Bán ngang Đại lý (Dls_Deal)</h2>
          <div className="muted">Chọn Khách hàng đại lý · Chọn xe đa dòng · Duyệt giao xe · Cập nhật biển số</div>
        </div>
        <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo giao dịch bán xe</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Số Deal / KH / Biển số</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số Deal</th><th>Đại lý</th><th>Loại bán</th><th>Khách hàng mua</th><th>SĐT</th><th>Ngày GD</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có giao dịch.</td></tr>}
            {rows.map(r => (
              <tr key={r.dealNo} className="clickable" onClick={() => setOpenNo(r.dealNo)}>
                <td className="mono"><b>{r.dealNo}</b></td>
                <td><b>{r.dealerCode}</b></td>
                <td><span className="pill">{r.salesType}</span></td>
                <td>{r.buyerName || r.customerCodeBuyer || '—'}</td>
                <td>{r.buyerPhone || '—'}</td>
                <td>{fmtDate(r.dealDate)}</td>
                <td><StatusBadge value={r.dealStatus} /></td>
                <td><button className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenNo(r.dealNo) }}>Chi tiết</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />

      {showCreate && <DealCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo giao dịch ${res?.dealNo || ''}`); load({ ...filter, Page: 1 }) }} />}
      {openNo && <DealDetailModal dealNo={openNo} onClose={() => setOpenNo(null)} onChanged={t => { if (t) flash(true, t); load(filter) }} />}
    </div>
  )
}

function DealCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    dealNo: '', dealerCode: '', dealerName: '', salesType: 'RETAIL', dealDate: todayIso(),
    customerCodeBuyer: '', buyerName: '', buyerPhone: '', buyerAddress: '', buyerProvince: '',
    bankCode: '', bankName: '', dlrContractNo: '', flagPDIEnabled: true
  })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => { api.dealSeq().then(r => { if (r?.dealNo) setForm(f => ({ ...f, dealNo: r.dealNo })) }).catch(() => {}) }, [])
  const setLine = (i, p) => setLines(prev => prev.map((x, j) => j === i ? { ...x, ...p } : x))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode) return setErr('Vui lòng chọn Đại lý.')
    const valid = lines.filter(l => l.carId.trim())
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng xe (CarId).')
    setSaving(true)
    try {
      const res = await api.dealCreate({
        ...form,
        details: valid.map(l => ({
          carId: l.carId.trim(),
          ctrCarId: l.ctrCarId || l.carId.trim(),
          price: Number(l.price) || 0,
          plateNo: l.plateNo || undefined,
          cusInvoiceNo: l.cusInvoiceNo || undefined
        }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Giao dịch Bán xe (Dls_Deal)" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="deal-form" className="btn" disabled={saving}>Lưu giao dịch</button></>}>
      <form id="deal-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Số giao dịch (DealNo)</label><input value={form.dealNo} onChange={e => setForm({ ...form, dealNo: e.target.value })} /></div>
          <PickerField label="Đại lý bán" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })}
            onPickRow={r => setForm(p => ({ ...p, dealerName: getPropCI(r, 'dealerName') || '' }))} />
          <div>
            <label>Loại giao dịch</label>
            <select value={form.salesType} onChange={e => setForm({ ...form, salesType: e.target.value })}>
              <option value="RETAIL">Bán lẻ (RETAIL)</option>
              <option value="FLEET">Bán lô (FLEET)</option>
              <option value="BUYDEALER">Bán ngang ĐL (BUYDEALER)</option>
            </select>
          </div>
          <div><label>Ngày giao dịch</label><input type="date" value={form.dealDate} onChange={e => setForm({ ...form, dealDate: e.target.value })} /></div>
          <PickerField label="Khách hàng mua" type="customer" value={form.customerCodeBuyer} onChange={v => setForm({ ...form, customerCodeBuyer: v })}
            onPickRow={r => setForm(p => ({
              ...p,
              customerCodeBuyer: getPropCI(r, 'customerCode') || '',
              buyerName: getPropCI(r, 'fullName') || '',
              buyerPhone: getPropCI(r, 'phoneNo') || '',
              buyerAddress: getPropCI(r, 'address') || '',
              buyerProvince: getPropCI(r, 'provinceCode') || ''
            }))} />
          <div><label>Tên khách hàng</label><input value={form.buyerName} onChange={e => setForm({ ...form, buyerName: e.target.value })} placeholder="Nguyễn Văn Khách" /></div>
          <div><label>SĐT khách hàng</label><input value={form.buyerPhone} onChange={e => setForm({ ...form, buyerPhone: e.target.value })} placeholder="0901234567" /></div>
          <PickerField label="Ngân hàng vay (nếu có)" type="bank" value={form.bankCode} onChange={v => setForm({ ...form, bankCode: v })}
            onPickRow={r => setForm(p => ({ ...p, bankName: getPropCI(r, 'bankName') || '' }))} />
        </div>
        <div className="section-h">
          <span>Chi tiết xe giao dịch ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng xe</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>CarId *</th><th>CtrCarId</th><th>Giá bán</th><th>Biển số</th><th>Số HĐ KH</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input style={{ width: 140 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                    </div>
                  </td>
                  <td><input style={{ width: 120 }} value={l.ctrCarId} onChange={e => setLine(idx, { ctrCarId: e.target.value })} placeholder="Mặc định=CarId" /></td>
                  <td><input type="number" style={{ width: 135 }} value={l.price} onChange={e => setLine(idx, { price: e.target.value })} /></td>
                  <td><input style={{ width: 110 }} value={l.plateNo} onChange={e => setLine(idx, { plateNo: e.target.value })} placeholder="30K-123.45" /></td>
                  <td><input style={{ width: 110 }} value={l.cusInvoiceNo} onChange={e => setLine(idx, { cusInvoiceNo: e.target.value })} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker && (
        <PopupPickerModal type="car" onClose={() => setPicker(null)}
          onSelect={row => setLine(picker.rowIdx, {
            carId: getPropCI(row, 'carId') || '',
            ctrCarId: getPropCI(row, 'carId') || '',
            price: Number(getPropCI(row, 'unitPriceActual') || 650000000)
          })} />
      )}
    </Modal>
  )
}

function DealDetailModal({ dealNo, onClose, onChanged }) {
  const [d, setD] = useState(null)
  const [plate, setPlate] = useState('')
  const [msg, setMsg] = useState(null)
  const load = () => api.dealGet(dealNo).then(r => { setD(r); setPlate(r?.details?.[0]?.plateNo || '') }).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [dealNo])
  const act = async (fn, t) => { try { await fn(); setMsg({ ok: true, text: t }); await load(); onChanged(t) } catch (e) { setMsg({ ok: false, text: e.message }) } }

  const firstCar = d?.details?.[0]?.carId

  return (
    <Modal title={`Giao dịch: ${dealNo}`} size="wide" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!d ? <div className="muted">Đang tải...</div> : (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Số Deal</span><span className="v mono">{d.dealNo}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={d.dealStatus} /></span></div>
            <div className="dl-item"><span className="k">Khách hàng</span><span className="v">{d.buyerName || d.customerCodeBuyer} · {d.buyerPhone}</span></div>
            <div className="dl-item"><span className="k">Ngày GD</span><span className="v">{fmtDate(d.dealDate)}</span></div>
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>CarId</th><th className="right">Giá bán</th><th>Biển số</th><th>Số HĐ KH</th><th>Trạng thái giao</th></tr></thead>
              <tbody>
                {(d.details || []).map((x, i) => (
                  <tr key={i}><td className="mono">{x.carId}</td><td className="right mono">{fmtMoney(x.price)}</td><td>{x.plateNo || '—'}</td><td>{x.cusInvoiceNo || '—'}</td><td><StatusBadge value={x.deliveryStatus} /></td></tr>
                ))}
              </tbody>
            </table>
          </div>
          <div className="row" style={{ marginTop: 12, flexWrap: 'wrap' }}>
            {firstCar && (
              <>
                <button className="btn success sm" onClick={() => act(() => api.dealApprove(dealNo, { carId: firstCar, flagPDI: '1', deliveryDate: todayIso() }), 'Đã duyệt giao xe!')}>Duyệt giao xe</button>
                <input style={{ width: 140 }} placeholder="Biển số mới" value={plate} onChange={e => setPlate(e.target.value)} />
                <button className="btn ghost sm" disabled={!plate} onClick={() => act(() => api.dealPlateNo(dealNo, { carId: firstCar, plateNo: plate }), `Đã cập nhật biển số ${plate}`)}>Cập nhật biển số</button>
              </>
            )}
            <button className="btn warning sm" onClick={() => act(() => api.dealCancel(dealNo), 'Đã hủy giao dịch')}>Hủy</button>
            <button className="btn danger sm" style={{ marginLeft: 'auto' }} onClick={async () => { await act(() => api.dealDelete(dealNo), `Đã xóa ${dealNo}`); onClose() }}>Xóa</button>
          </div>
        </>
      )}
    </Modal>
  )
}
