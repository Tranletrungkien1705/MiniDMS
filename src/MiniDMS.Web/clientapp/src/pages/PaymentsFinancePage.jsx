import React, { useEffect, useState } from 'react'
import { addDaysIso, api, downloadCsv, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'

export default function PaymentsFinancePage() {
  const [tab, setTab] = useState('payments')
  return (
    <div>
      <div className="tabs">
        <button className={`tab-btn ${tab === 'payments' ? 'active' : ''}`} onClick={() => setTab('payments')}>Thanh toán (Pmt_Payment)</button>
        <button className={`tab-btn ${tab === 'guarantees' ? 'active' : ''}`} onClick={() => setTab('guarantees')}>Bảo lãnh NH (Pmt_Guarantee)</button>
        <button className={`tab-btn ${tab === 'vat' ? 'active' : ''}`} onClick={() => setTab('vat')}>Hóa đơn VAT HTC (Vat_HTCInvoice)</button>
        <button className={`tab-btn ${tab === 'docreq' ? 'active' : ''}`} onClick={() => setTab('docreq')}>Đề nghị giấy tờ (Car_DocReqList)</button>
      </div>
      {tab === 'payments' && <PaymentsTab />}
      {tab === 'guarantees' && <GuaranteesTab />}
      {tab === 'vat' && <VatHtcTab />}
      {tab === 'docreq' && <DocReqTab />}
    </div>
  )
}

function PaymentsTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  const load = async (f = filter) => {
    try { const r = await api.payments(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Phiếu thanh toán (Pmt_Payment)</h2><div className="muted">Thanh toán đa dòng theo CarId · Nguồn vốn tự có / Vay NH · Duyệt / Hủy</div></div>
        <div className="row">
          <button className="btn ghost sm" onClick={() => downloadCsv('/pmt-payments/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo phiếu thanh toán</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Số phiếu / Từ khóa</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số phiếu TT</th><th>Đại lý</th><th>Loại TT</th><th>TK nhận</th><th className="right">Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có phiếu thanh toán.</td></tr>}
            {rows.map(r => (
              <tr key={r.paymentNo}>
                <td className="mono"><b>{r.paymentNo}</b></td>
                <td>{r.dealerCode}</td>
                <td><span className="pill">{r.paymentType}</span></td>
                <td className="mono">{r.bankAccountReceive || '—'}</td>
                <td className="right mono"><b>{fmtMoney(r.totalAmount)}</b></td>
                <td><StatusBadge value={r.paymentStatus} /></td>
                <td>
                  <div className="row">
                    {r.paymentStatus === 'P' && <button className="btn success xs" onClick={async () => { try { await api.paymentApprove(r.paymentNo); flash(true, `Đã duyệt ${r.paymentNo}`); load(filter) } catch (e) { flash(false, e.message) } }}>Duyệt</button>}
                    {r.paymentStatus !== 'C' && <button className="btn warning xs" onClick={async () => { try { await api.paymentCancel(r.paymentNo, { reason: 'Hủy qua UI' }); flash(true, `Đã hủy ${r.paymentNo}`); load(filter) } catch (e) { flash(false, e.message) } }}>Hủy</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />
      {showCreate && <PaymentCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo phiếu thanh toán ${res?.paymentNo || ''}`); load({ ...filter, Page: 1 }) }} />}
    </div>
  )
}

function PaymentCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    paymentNo: '', dealerCode: '', paymentType: 'PMT', funds: '1',
    bankLending: '', bankCodeSend: '', bankCodeReceive: '', bankAccountReceive: '190012345678', remark: ''
  })
  const [lines, setLines] = useState([{ carId: '', dlrCtrNo: '', amount: 150000000 }])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => { api.paymentSeq().then(r => { if (r?.paymentNo) setForm(f => ({ ...f, paymentNo: r.paymentNo })) }).catch(() => {}) }, [])
  const total = lines.reduce((s, l) => s + (Number(l.amount) || 0), 0)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode || !form.bankAccountReceive) return setErr('Cần Đại lý & Tài khoản nhận.')
    const valid = lines.filter(l => l.carId && Number(l.amount) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng CarId có số tiền > 0.')
    setSaving(true)
    try {
      const res = await api.paymentCreate({
        ...form,
        totalAmount: total,
        details: valid.map(l => ({ carId: l.carId.trim(), dlrCtrNo: l.dlrCtrNo || undefined, amount: Number(l.amount) }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Phiếu thanh toán (Pmt_Payment)" size="xl" onClose={onClose}
      footer={<><span className="muted" style={{ marginRight: 'auto' }}>Tổng cộng: <b>{fmtMoney(total)}</b></span><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="pmt-form" className="btn" disabled={saving}>Lưu phiếu TT</button></>}>
      <form id="pmt-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Số phiếu TT</label><input value={form.paymentNo} onChange={e => setForm({ ...form, paymentNo: e.target.value })} /></div>
          <PickerField label="Đại lý" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })} />
          <div>
            <label>Loại thanh toán *</label>
            <select value={form.paymentType} onChange={e => setForm({ ...form, paymentType: e.target.value })}>
              <option value="PMT">PMT — Thanh toán xe</option>
              <option value="PMC">PMC — Thanh toán đặt cọc</option>
              <option value="PMA">PMA — Thanh toán điều chỉnh</option>
            </select>
          </div>
          <div>
            <label>Nguồn tiền *</label>
            <select value={form.funds} onChange={e => setForm({ ...form, funds: e.target.value })}>
              <option value="1">1 — Vốn tự có</option>
              <option value="0">0 — Vốn vay ngân hàng</option>
              <option value="2">2 — Trả chậm</option>
              <option value="3">3 — Nguồn khác</option>
            </select>
          </div>
          {(form.funds === '0' || form.funds === '2') && (
            <PickerField label="NH cho vay" type="bank" required value={form.bankLending} onChange={v => setForm({ ...form, bankLending: v })} />
          )}
          <div><label>TK nhận tiền *</label><input required value={form.bankAccountReceive} onChange={e => setForm({ ...form, bankAccountReceive: e.target.value })} /></div>
          <PickerField label="NH chuyển" type="bank" value={form.bankCodeSend} onChange={v => setForm({ ...form, bankCodeSend: v })} />
          <PickerField label="NH nhận" type="bank" value={form.bankCodeReceive} onChange={v => setForm({ ...form, bankCodeReceive: v })} />
          <div><label>Ghi chú</label><input value={form.remark} onChange={e => setForm({ ...form, remark: e.target.value })} /></div>
        </div>
        <div className="section-h">
          <span>Chi tiết xe thanh toán ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { carId: '', dlrCtrNo: '', amount: 100000000 }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>CarId *</th><th>Số HĐ</th><th>Số tiền TT *</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, i) => (
                <tr key={i}>
                  <td className="center">{i + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.carId} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, carId: e.target.value } : x))} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker(i)}>…</button>
                    </div>
                  </td>
                  <td><input value={l.dlrCtrNo} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, dlrCtrNo: e.target.value } : x))} /></td>
                  <td><input type="number" value={l.amount} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, amount: e.target.value } : x))} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal type="car" onClose={() => setPicker(null)}
          onSelect={row => setLines(prev => prev.map((x, j) => j === picker ? { ...x, carId: getPropCI(row, 'carId') || '' } : x))} />
      )}
    </Modal>
  )
}

function GuaranteesTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.guarantees(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Bảo lãnh ngân hàng (Pmt_Guarantee)</h2><div className="muted">Quản lý thư bảo lãnh đa dòng theo CarId · Kỳ hạn & ngày hết hạn · Duyệt / Từ chối</div></div>
        <div className="row">
          <button className="btn ghost sm" onClick={() => downloadCsv('/pmt-guarantees/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo bảo lãnh NH</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Số BL / Số BL NH</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số BL</th><th>Số BL Ngân hàng</th><th>Đại lý</th><th>Ngân hàng</th><th>Ngày mở</th><th>Hết hạn</th><th className="right">Giá trị</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có bảo lãnh.</td></tr>}
            {rows.map(r => (
              <tr key={r.guaranteeNo}>
                <td className="mono"><b>{r.guaranteeNo}</b></td>
                <td className="mono">{r.bankGuaranteeNo}</td>
                <td>{r.dealerCode}</td>
                <td>{r.bankCode}</td>
                <td>{fmtDate(r.dateOpen)}</td>
                <td>{fmtDate(r.dateExpired)}</td>
                <td className="right mono"><b>{fmtMoney(r.totalAmount)}</b></td>
                <td><StatusBadge value={r.guaranteeStatus} /></td>
                <td>
                  <div className="row">
                    {r.guaranteeStatus === 'P' && <button className="btn success xs" onClick={async () => { try { await api.guaranteeApprove(r.guaranteeNo); flash(true, `Đã duyệt BL ${r.guaranteeNo}`); load(filter) } catch (e) { flash(false, e.message) } }}>Duyệt</button>}
                    {r.guaranteeStatus === 'P' && <button className="btn danger xs" onClick={async () => { try { await api.guaranteeReject(r.guaranteeNo); flash(true, `Đã từ chối BL ${r.guaranteeNo}`); load(filter) } catch (e) { flash(false, e.message) } }}>Từ chối</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />
      {showCreate && <GuaranteeCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo bảo lãnh ${res?.guaranteeNo || ''}`); load({ ...filter, Page: 1 }) }} />}
    </div>
  )
}

function GuaranteeCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    guaranteeNo: '', bankGuaranteeNo: `BLNH-${Date.now().toString().slice(-6)}`,
    dealerCode: '', bankCode: '', bankName: '', guaranteeType: 'BL',
    dateOpen: todayIso(), dateExpired: addDaysIso(30), term: 30, termActual: 30, remark: ''
  })
  const [lines, setLines] = useState([{ carId: '', guaranteeValue: 400000000, numberOfDaysDeferredPayment: 30 }])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => { api.guaranteeSeq().then(r => { if (r?.guaranteeNo) setForm(f => ({ ...f, guaranteeNo: r.guaranteeNo })) }).catch(() => {}) }, [])
  const total = lines.reduce((s, l) => s + (Number(l.guaranteeValue) || 0), 0)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode || !form.bankCode || !form.bankGuaranteeNo) return setErr('Cần Đại lý, Ngân hàng và Số BL ngân hàng.')
    const valid = lines.filter(l => l.carId && Number(l.guaranteeValue) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng CarId có giá trị > 0.')
    setSaving(true)
    try {
      const res = await api.guaranteeCreate({
        ...form, term: Number(form.term), termActual: Number(form.termActual), totalAmount: total,
        details: valid.map(l => ({ carId: l.carId.trim(), guaranteeValue: Number(l.guaranteeValue), numberOfDaysDeferredPayment: Number(l.numberOfDaysDeferredPayment) || 30, dateExpired: form.dateExpired }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Bảo lãnh Ngân hàng (Pmt_Guarantee)" size="xl" onClose={onClose}
      footer={<><span className="muted" style={{ marginRight: 'auto' }}>Tổng giá trị BL: <b>{fmtMoney(total)}</b></span><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="grt-form" className="btn" disabled={saving}>Lưu bảo lãnh</button></>}>
      <form id="grt-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Số BL nội bộ</label><input value={form.guaranteeNo} onChange={e => setForm({ ...form, guaranteeNo: e.target.value })} /></div>
          <div><label>Số thư BL ngân hàng *</label><input required value={form.bankGuaranteeNo} onChange={e => setForm({ ...form, bankGuaranteeNo: e.target.value })} /></div>
          <PickerField label="Đại lý" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })} />
          <PickerField label="Ngân hàng phát hành" type="bank" required value={form.bankCode} onChange={v => setForm({ ...form, bankCode: v })}
            onPickRow={r => setForm(p => ({ ...p, bankName: getPropCI(r, 'bankName') || '' }))} />
          <div><label>Ngày mở BL</label><input type="date" value={form.dateOpen} onChange={e => setForm({ ...form, dateOpen: e.target.value })} /></div>
          <div><label>Ngày hết hạn</label><input type="date" value={form.dateExpired} onChange={e => setForm({ ...form, dateExpired: e.target.value })} /></div>
        </div>
        <div className="section-h">
          <span>Danh sách xe được bảo lãnh ({lines.length} xe)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { carId: '', guaranteeValue: 500000000, numberOfDaysDeferredPayment: 30 }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>CarId *</th><th>Giá trị bảo lãnh *</th><th>Số ngày trả chậm</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, i) => (
                <tr key={i}>
                  <td className="center">{i + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.carId} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, carId: e.target.value } : x))} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker(i)}>…</button>
                    </div>
                  </td>
                  <td><input type="number" value={l.guaranteeValue} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, guaranteeValue: e.target.value } : x))} /></td>
                  <td><input type="number" style={{ width: 90 }} value={l.numberOfDaysDeferredPayment} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, numberOfDaysDeferredPayment: e.target.value } : x))} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal type="car" onClose={() => setPicker(null)}
          onSelect={row => setLines(prev => prev.map((x, j) => j === picker ? { ...x, carId: getPropCI(row, 'carId') || '' } : x))} />
      )}
    </Modal>
  )
}

function VatHtcTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.vatHtcInvoices(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Hóa đơn VAT HTC (Vat_HTCInvoice)</h2><div className="muted">Xuất hóa đơn đa dòng theo VIN · Phát hành / Thu hồi / Xuất CSV</div></div>
        <div className="row">
          <button className="btn ghost sm" onClick={() => downloadCsv('/vat-htc-invoices/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Lập hóa đơn VAT</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã HĐ HTC</th><th>Đơn vị mua</th><th>MST</th><th>Ngày HĐ</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có hóa đơn VAT HTC.</td></tr>}
            {rows.map(r => (
              <tr key={r.htcInvoiceCode}>
                <td className="mono"><b>{r.htcInvoiceCode}</b></td>
                <td>{r.buyer_Company || r.buyer_Name || '—'}</td>
                <td className="mono">{r.buyer_Tax || '—'}</td>
                <td>{fmtDate(r.createdDate)}</td>
                <td><StatusBadge value={r.vatHTCStatus} /></td>
                <td>
                  <div className="row">
                    {r.vatHTCStatus === 'P' && <button className="btn success xs" onClick={async () => { try { await api.vatHtcIssue(r.htcInvoiceCode); flash(true, `Đã phát hành ${r.htcInvoiceCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Phát hành</button>}
                    {r.vatHTCStatus === 'F' && <button className="btn warning xs" onClick={async () => { try { await api.vatHtcRetrieve(r.htcInvoiceCode); flash(true, `Đã thu hồi ${r.htcInvoiceCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Thu hồi</button>}
                    {r.vatHTCStatus === 'P' && <button className="btn danger xs" onClick={async () => { try { await api.vatHtcDelete(r.htcInvoiceCode); flash(true, `Đã xóa ${r.htcInvoiceCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Xóa</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />
      {showCreate && <VatHtcCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã lập HĐ ${res?.htcInvoiceCode || ''}`); load({ ...filter, Page: 1 }) }} />}
    </div>
  )
}

function VatHtcCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    htcInvoiceCode: '', buyer_Name: '', buyer_Company: '', buyer_Address: '', buyer_Tax: '0101234567',
    buyer_Payment: 'CK', flagNotCheckDocReq: '1'
  })
  const [lines, setLines] = useState([{ vin: '', modelCode: '', specCode: '', htcUnitPrice: 600000000, htcVat: 10 }])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => { api.vatHtcSeq().then(r => { if (r?.htcInvoiceCode) setForm(f => ({ ...f, htcInvoiceCode: r.htcInvoiceCode })) }).catch(() => {}) }, [])

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    const valid = lines.filter(l => l.vin.trim() && Number(l.htcUnitPrice) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng VIN có đơn giá > 0.')
    setSaving(true)
    try {
      const res = await api.vatHtcCreate({
        ...form,
        details: valid.map(l => ({ vin: l.vin.trim(), modelCode: l.modelCode || undefined, specCode: l.specCode || undefined, htcUnitPrice: Number(l.htcUnitPrice), htcVat: Number(l.htcVat) || 10 }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Lập Hóa đơn VAT HTC" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="vat-form" className="btn" disabled={saving}>Lưu hóa đơn</button></>}>
      <form id="vat-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã HĐ HTC</label><input value={form.htcInvoiceCode} onChange={e => setForm({ ...form, htcInvoiceCode: e.target.value })} /></div>
          <div><label>Công ty mua *</label><input required value={form.buyer_Company} onChange={e => setForm({ ...form, buyer_Company: e.target.value })} placeholder="Công ty CP Hyundai..." /></div>
          <div><label>Người mua</label><input value={form.buyer_Name} onChange={e => setForm({ ...form, buyer_Name: e.target.value })} /></div>
          <div><label>Mã số thuế</label><input value={form.buyer_Tax} onChange={e => setForm({ ...form, buyer_Tax: e.target.value })} /></div>
          <div><label>Địa chỉ</label><input value={form.buyer_Address} onChange={e => setForm({ ...form, buyer_Address: e.target.value })} /></div>
        </div>
        <div className="section-h">
          <span>Chi tiết xe xuất hóa đơn ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { vin: '', modelCode: '', specCode: '', htcUnitPrice: 600000000, htcVat: 10 }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>VIN *</th><th>Model</th><th>Spec</th><th>Đơn giá *</th><th>VAT %</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, i) => (
                <tr key={i}>
                  <td className="center">{i + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.vin} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, vin: e.target.value } : x))} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker(i)}>…</button>
                    </div>
                  </td>
                  <td><input style={{ width: 100 }} value={l.modelCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, modelCode: e.target.value } : x))} /></td>
                  <td><input style={{ width: 110 }} value={l.specCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, specCode: e.target.value } : x))} /></td>
                  <td><input type="number" style={{ width: 135 }} value={l.htcUnitPrice} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, htcUnitPrice: e.target.value } : x))} /></td>
                  <td><input type="number" style={{ width: 65 }} value={l.htcVat} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, htcVat: e.target.value } : x))} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal type="vin" onClose={() => setPicker(null)}
          onSelect={row => setLines(prev => prev.map((x, j) => j === picker ? {
            ...x, vin: getPropCI(row, 'vin') || '', modelCode: getPropCI(row, 'modelCode') || '', specCode: getPropCI(row, 'specCode') || ''
          } : x))} />
      )}
    </Modal>
  )
}

function DocReqTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.docReqs(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Đề nghị giấy tờ xe (Car_DocReqList)</h2><div className="muted">Duyệt cấp 1 / Hủy / Xuất CSV</div></div>
        <button className="btn ghost sm" onClick={() => downloadCsv('/doc-req-lists/export', filter)}>Xuất CSV</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã ĐNGT</th><th>Loại</th><th>Số công văn</th><th>Ngày tạo</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có đề nghị giấy tờ.</td></tr>}
            {rows.map(r => (
              <tr key={r.drListCode}>
                <td className="mono"><b>{r.drListCode}</b></td>
                <td><span className="pill">{r.typeCRR}</span></td>
                <td>{r.letterRepresentationNo || '—'}</td>
                <td>{fmtDate(r.createdDate)}</td>
                <td><StatusBadge value={r.drListStatus} /></td>
                <td>
                  <div className="row">
                    {r.drListStatus === 'P' && <button className="btn success xs" onClick={async () => { try { await api.docReqApprove1(r.drListCode); flash(true, `Đã duyệt ${r.drListCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Duyệt 1</button>}
                    {r.drListStatus === 'P' && <button className="btn warning xs" onClick={async () => { try { await api.docReqCancel(r.drListCode); flash(true, `Đã hủy ${r.drListCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Hủy</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />
    </div>
  )
}
