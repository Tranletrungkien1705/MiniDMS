import React, { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, exportTableFile, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'

const emptyLine = () => ({ carId: '', ctrCarId: '', price: 650000000, plateNo: '', cusInvoiceNo: '' })
const DEAL_STEPS = ['1. Tạo Deal', '2. Duyệt bán xe', '3. Thanh toán', '4. Xuất Hóa đơn VAT', '5. Bàn giao & Biển số']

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
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportList = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Giao dịch Bán lẻ / Bán ngang Đại lý (Dls_Deal)',
        sheetName: 'Dls_Deal',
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

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Giao dịch Bán lẻ / Bán ngang Đại lý (Dls_Deal)</h2>
          <div className="muted">Chọn Khách hàng đại lý · Chọn xe đa dòng · Duyệt giao xe · Liên thông 1-click sang Thanh toán &amp; Hóa đơn VAT</div>
        </div>
        <div className="row">
          <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportList('xlsx')}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportList('pdf')}>In / Tải PDF</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo giao dịch bán xe</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Số Deal</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="2606DEAL..." /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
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
                <tr key={r.dealNo} className="clickable" onClick={() => setOpenNo(r.dealNo)}>
                  <td className="mono"><b>{r.dealNo}</b></td>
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
                  <td><button className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenNo(r.dealNo) }}>Chi tiết</button></td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />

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
  const navigate = useNavigate()
  const [d, setD] = useState(null)
  const [carInfo, setCarInfo] = useState(null)
  const [linkedPayments, setLinkedPayments] = useState([])
  const [linkedVats, setLinkedVats] = useState([])
  const [plate, setPlate] = useState('')
  const [msg, setMsg] = useState(null)

  const load = async () => {
    try {
      const r = await api.dealGet(dealNo)
      setD(r)
      setPlate(r?.details?.[0]?.plateNo || '')
      const firstCarId = r?.details?.[0]?.carId
      const firstVin = r?.details?.[0]?.vin
      const [carRes, pmtRes, vatRes] = await Promise.allSettled([
        firstCarId ? api.carGet(firstCarId) : Promise.resolve(null),
        firstCarId ? api.payments({ CarId: firstCarId, PageIndex: 0, PageSize: 10 }) : Promise.resolve({ items: [] }),
        firstVin ? api.vatHtcInvoices({ VIN: firstVin, PageIndex: 0, PageSize: 10 }) : Promise.resolve({ items: [] }),
      ])
      if (carRes.status === 'fulfilled' && carRes.value) {
        const c = carRes.value.car || carRes.value
        setCarInfo(c)
      }
      if (pmtRes.status === 'fulfilled') {
        setLinkedPayments((pmtRes.value.items || []).filter(p => String(p.paymentStatus || '').toUpperCase() !== 'C'))
      }
      if (vatRes.status === 'fulfilled') {
        setLinkedVats((vatRes.value.items || []).filter(v => String(v.vatHTCStatus || '').toUpperCase() !== 'C'))
      }
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }
  useEffect(() => { load() }, [dealNo])

  const act = async (fn, t) => {
    try { await fn(); setMsg({ ok: true, text: t }); await load(); onChanged(t) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
  }

  const firstCar = d?.details?.[0]?.carId
  const d0 = d?.details?.[0]
  const dealStatus = d?.dealStatus || d0?.deliveryStatus || 'P'
  const isCancelled = String(dealStatus).toUpperCase() === 'C'
  const isApproved = (d?.details || []).some(x => x.deliveryStatus === 'A' || x.deliveryStatus === 'FINISH') || Boolean(d?.approveDTime)
  const isPaid = linkedPayments.length > 0 || String(carInfo?.paymentStatus || '').toUpperCase() === 'F'
  const hasVat = linkedVats.length > 0 || (d?.details || []).some(x => Boolean(x.cusInvoiceNo))
  const hasPlate = isApproved && (d?.details || []).some(x => Boolean(x.plateNo))

  let stepIdx = 1
  if (isCancelled) stepIdx = 0
  else if (!isApproved) stepIdx = 1
  else if (!isPaid) stepIdx = 2
  else if (!hasVat) stepIdx = 3
  else if (!hasPlate) stepIdx = 4
  else stepIdx = 5

  const goToPayment = () => {
    onClose()
    navigate(`/payments?tab=payments&dealNo=${encodeURIComponent(dealNo)}`)
  }
  const goToVatInvoice = () => {
    onClose()
    navigate(`/payments?tab=vat&dealNo=${encodeURIComponent(dealNo)}`)
  }

  return (
    <Modal
      title={`Giao dịch bán xe: ${dealNo}`}
      size="xl"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn ghost sm" onClick={goToPayment}>
            <Icon name="finance" size={14} /> Tạo Phiếu thanh toán cho xe này →
          </button>
          <button type="button" className="btn sm" onClick={goToVatInvoice}>
            <Icon name="order" size={14} /> Lập Hóa đơn VAT cho xe này →
          </button>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </>
      }
    >
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!d ? <div className="muted">Đang tải...</div> : (
        <>
          {isCancelled ? (
            <Flash msg={{ ok: false, text: `Giao dịch ${dealNo} đã bị hủy (Trạng thái: C).` }} />
          ) : (
            <WorkflowStepper steps={DEAL_STEPS} currentIdx={stepIdx} />
          )}

          <div className="dl">
            <div className="dl-item"><span className="k">Số Deal</span><span className="v mono">{d.dealNo}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={dealStatus} /></span></div>
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{d.dealerCode}{d.dealerName ? ` · ${d.dealerName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Khách hàng mua</span><span className="v">{d.buyerName || d.customerCodeBuyer || '—'}{d.buyerPhone ? ` · ${d.buyerPhone}` : ''}</span></div>
            <div className="dl-item"><span className="k">Địa chỉ</span><span className="v">{[d.buyerAddress, d.buyerProvince].filter(Boolean).join(', ') || '—'}</span></div>
            <div className="dl-item"><span className="k">Ngày GD / HT Thanh toán</span><span className="v">{fmtDate(d.dealDate)} · {d.pmtType || d.salesType}</span></div>
          </div>

          {(linkedPayments.length > 0 || linkedVats.length > 0) && (
            <div className="row" style={{ marginBottom: 12, gap: 8 }}>
              {linkedPayments.map(p => (
                <button key={p.paymentNo} type="button" className="badge info" style={{ cursor: 'pointer' }} onClick={goToPayment}>
                  Phiếu TT: <span className="mono">{p.paymentNo}</span> ({p.paymentStatus})
                </button>
              ))}
              {linkedVats.map(v => (
                <button key={v.htcInvoiceCode} type="button" className="badge success" style={{ cursor: 'pointer' }} onClick={goToVatInvoice}>
                  HĐ VAT: <span className="mono">{v.htcInvoiceCode}</span> ({v.vatHTCStatus})
                </button>
              ))}
            </div>
          )}

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>CarId</th>
                  <th>VIN</th>
                  <th>Model / Spec</th>
                  <th className="right">Giá bán</th>
                  <th>Biển số</th>
                  <th>Số HĐ KH</th>
                  <th>Trạng thái giao</th>
                </tr>
              </thead>
              <tbody>
                {(d.details || []).map((x, i) => (
                  <tr key={i}>
                    <td className="mono">{x.carId}</td>
                    <td className="mono">{x.vin || carInfo?.vin || '—'}</td>
                    <td>{x.modelCode || carInfo?.modelCode || '—'}{(x.specCode || carInfo?.specCode) ? ` · ${x.specCode || carInfo?.specCode}` : ''}</td>
                    <td className="right mono"><b>{fmtMoney(x.price)}</b></td>
                    <td>{x.plateNo || '—'}</td>
                    <td>{x.cusInvoiceNo || '—'}</td>
                    <td><StatusBadge value={x.deliveryStatus} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="deal-next-bar no-print">
            <div>
              <div style={{ fontWeight: 700, color: 'var(--brand)', fontSize: 13 }}>Bước tiếp theo trong vòng đời bán xe</div>
              <div className="muted">Chuyển thẳng thông tin Khách hàng, VIN, Model/Spec và Giá bán sang Thanh toán hoặc Hóa đơn VAT chỉ với 1 click.</div>
            </div>
            <div className="row">
              <button type="button" className="btn ghost sm" onClick={goToPayment}>
                Tạo Phiếu thanh toán cho xe này →
              </button>
              <button type="button" className="btn sm" onClick={goToVatInvoice}>
                Lập Hóa đơn VAT cho xe này →
              </button>
            </div>
          </div>

          <div className="row no-print" style={{ marginTop: 12, flexWrap: 'wrap' }}>
            {firstCar && (
              <>
                {dealStatus === 'P' && (
                  <button className="btn success sm" onClick={() => act(() => api.dealApprove(dealNo, { carId: firstCar, flagPDI: '1', deliveryDate: todayIso() }), 'Đã duyệt giao xe!')}>Duyệt giao xe</button>
                )}
                <input style={{ width: 150 }} placeholder="Biển số mới" value={plate} onChange={e => setPlate(e.target.value)} />
                <button className="btn ghost sm" disabled={!plate} onClick={() => act(() => api.dealPlateNo(dealNo, { carId: firstCar, plateNo: plate }), `Đã cập nhật biển số ${plate}`)}>Cập nhật biển số</button>
              </>
            )}
            {!isCancelled && (
              <button className="btn warning sm" onClick={() => act(() => api.dealCancel(dealNo), 'Đã hủy giao dịch')}>Hủy giao dịch</button>
            )}
            <button className="btn danger sm" style={{ marginLeft: 'auto' }} onClick={async () => { await act(() => api.dealDelete(dealNo), `Đã xóa ${dealNo}`); onClose() }}>Xóa</button>
          </div>
        </>
      )}
    </Modal>
  )
}
