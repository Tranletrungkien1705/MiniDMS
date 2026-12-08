import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { addDaysIso, api, downloadCsv, exportTableFile, fmtDate, fmtMoney, lookups, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { Icon } from '../components/EnterprisePrimitives'

const VALID_TABS = new Set(['payments', 'guarantees', 'vat', 'docreq'])

async function resolveDealContext(dealNo) {
  const deal = await api.dealGet(dealNo)
  const details = deal?.details || []
  const [dealerRes, ...carResults] = await Promise.all([
    deal?.dealerCode ? lookups.dealers(deal.dealerCode).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
    ...details.map(d => (d.carId ? api.carGet(d.carId).catch(() => null) : Promise.resolve(null)))
  ])
  const dealerRow = (dealerRes?.items || []).find(
    x => String(getPropCI(x, 'dealerCode') || '').toUpperCase() === String(deal?.dealerCode || '').toUpperCase()
  ) || (dealerRes?.items || [])[0] || null

  const resolvedLines = details.map((d, idx) => {
    const rawCar = carResults[idx]
    const car = rawCar?.car || rawCar || null
    const vinObj = rawCar?.vin || null
    const vin = d.vin || car?.vin || vinObj?.vin || ''
    const modelCode = d.modelCode || car?.modelCode || vinObj?.modelCode || ''
    const specCode = d.specCode || car?.specCode || vinObj?.specCode || ''
    const price = Number(d.price || d.unitPrice || car?.unitPriceActual) || 600000000
    return { ...d, vin, modelCode, specCode, price }
  })

  return { deal, dealerRow, resolvedLines }
}

export default function PaymentsFinancePage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const rawTab = searchParams.get('tab') || ''
  const dealNoParam = searchParams.get('dealNo') || ''
  const [tab, setTab] = useState(() => (VALID_TABS.has(rawTab) ? rawTab : 'payments'))

  useEffect(() => {
    if (VALID_TABS.has(rawTab) && rawTab !== tab) {
      setTab(rawTab)
    }
  }, [rawTab])

  const switchTab = (next) => {
    setTab(next)
    setSearchParams({ tab: next }, { replace: true })
  }

  const clearDealParam = (targetTab) => {
    if (dealNoParam) {
      setSearchParams({ tab: targetTab }, { replace: true })
    }
  }

  return (
    <div>
      <div className="tabs">
        <button className={`tab-btn ${tab === 'payments' ? 'active' : ''}`} onClick={() => switchTab('payments')}>Thanh toán (Pmt_Payment)</button>
        <button className={`tab-btn ${tab === 'guarantees' ? 'active' : ''}`} onClick={() => switchTab('guarantees')}>Bảo lãnh NH (Pmt_Guarantee)</button>
        <button className={`tab-btn ${tab === 'vat' ? 'active' : ''}`} onClick={() => switchTab('vat')}>Hóa đơn VAT HTC (Vat_HTCInvoice)</button>
        <button className={`tab-btn ${tab === 'docreq' ? 'active' : ''}`} onClick={() => switchTab('docreq')}>Đề nghị giấy tờ (Car_DocReqList)</button>
      </div>
      {tab === 'payments' && <PaymentsTab initialDealNo={tab === 'payments' ? dealNoParam : ''} onClearDeal={() => clearDealParam('payments')} />}
      {tab === 'guarantees' && <GuaranteesTab />}
      {tab === 'vat' && <VatHtcTab initialDealNo={tab === 'vat' ? dealNoParam : ''} onClearDeal={() => clearDealParam('vat')} />}
      {tab === 'docreq' && <DocReqTab />}
    </div>
  )
}

function PaymentsTab({ initialDealNo = '', onClearDeal }) {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [activeDealNo, setActiveDealNo] = useState('')
  const [detailNo, setDetailNo] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  const load = async (f = filter) => {
    try { const r = await api.payments(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportPayments = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Danh sách Phiếu thanh toán (Pmt_Payment)',
        sheetName: 'Pmt_Payment',
        fileName: `MiniDMS_Payments.${fmt}`,
        columns: ['Số phiếu TT', 'Đại lý', 'Loại TT', 'TK nhận', 'Tổng tiền', 'Trạng thái'],
        rows: rows.map(r => [r.paymentNo, r.dealerCode, r.paymentType, r.bankAccountReceive || '', r.totalAmount || 0, r.paymentStatus])
      })
    } catch (e) { flash(false, e.message) }
  }

  useEffect(() => {
    if (initialDealNo) {
      setActiveDealNo(initialDealNo)
      setShowCreate(true)
    }
  }, [initialDealNo])

  const closeCreate = () => {
    setShowCreate(false)
    setActiveDealNo('')
    onClearDeal?.()
  }

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Phiếu thanh toán (Pmt_Payment)</h2><div className="muted">Thanh toán đa dòng theo CarId · Nguồn vốn tự có / Vay NH · Duyệt / Hủy</div></div>
        <div className="row">
          <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportPayments('xlsx')}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportPayments('pdf')}>In / Tải PDF</button>
          <button className="btn ghost sm" onClick={() => downloadCsv('/pmt-payments/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => { setActiveDealNo(''); setShowCreate(true) }}>+ Tạo phiếu thanh toán</button>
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
              <tr key={r.paymentNo} className="clickable" onClick={() => setDetailNo(r.paymentNo)}>
                <td className="mono"><b>{r.paymentNo}</b></td>
                <td>{r.dealerCode}</td>
                <td><span className="pill">{r.paymentType}</span></td>
                <td className="mono">{r.bankAccountReceive || '—'}</td>
                <td className="right mono"><b>{fmtMoney(r.totalAmount)}</b></td>
                <td><StatusBadge value={r.paymentStatus} /></td>
                <td>
                  <div className="row">
                    {r.paymentStatus === 'P' && <button className="btn success xs" onClick={async e => { e.stopPropagation(); try { await api.paymentApprove(r.paymentNo); flash(true, `Đã duyệt ${r.paymentNo}`); load(filter) } catch (err) { flash(false, err.message) } }}>Duyệt</button>}
                    {r.paymentStatus === 'P' && <button className="btn danger xs" onClick={async e => { e.stopPropagation(); try { await api.paymentReject(r.paymentNo); flash(true, `Đã từ chối ${r.paymentNo}`); load(filter) } catch (err) { flash(false, err.message) } }}>Từ chối</button>}
                    {r.paymentStatus === 'A' && <button className="btn warning xs" onClick={async e => { e.stopPropagation(); try { await api.paymentCancel(r.paymentNo, { remarkReason: 'Hủy qua UI' }); flash(true, `Đã hủy ${r.paymentNo}`); load(filter) } catch (err) { flash(false, err.message) } }}>Hủy</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && (
        <PaymentCreateModal
          initialDealNo={activeDealNo}
          onClose={closeCreate}
          onSaved={res => { closeCreate(); flash(true, `Đã tạo phiếu thanh toán ${res?.paymentNo || ''}`); load({ ...filter, Page: 1 }) }}
        />
      )}
      {detailNo && (
        <PaymentDetailModal
          paymentNo={detailNo}
          onClose={() => setDetailNo(null)}
          onChanged={t => { if (t) flash(true, t); load(filter) }}
        />
      )}
    </div>
  )
}

function PaymentCreateModal({ initialDealNo = '', onClose, onSaved }) {
  const [form, setForm] = useState({
    paymentNo: '', dealerCode: '', companyName: '', companyAddress: '', paymentType: 'PMT', funds: '1',
    bankLending: '', bankCodeSend: '', bankCodeReceive: 'VCB', bankAccountReceive: '190012345678', remark: ''
  })
  const [lines, setLines] = useState([{ carId: '', dlrCtrNo: '', amount: 150000000 }])
  const [deals, setDeals] = useState([])
  const [selectedDeal, setSelectedDeal] = useState(initialDealNo)
  const [dealLoading, setDealLoading] = useState(false)
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.paymentSeq().then(r => { if (r?.paymentNo) setForm(f => ({ ...f, paymentNo: r.paymentNo })) }).catch(() => {})
    api.deals({ PageIndex: 0, PageSize: 80 }).then(r => setDeals(r.items || [])).catch(() => {})
  }, [])

  const applyDeal = async (dealNo) => {
    setSelectedDeal(dealNo)
    if (!dealNo) return
    setDealLoading(true); setErr('')
    try {
      const { deal, dealerRow, resolvedLines } = await resolveDealContext(dealNo)
      setForm(f => ({
        ...f,
        dealerCode: deal.dealerCode || f.dealerCode,
        companyName: deal.buyerName || getPropCI(dealerRow, 'companyName') || getPropCI(dealerRow, 'dealerName') || f.companyName,
        companyAddress: [deal.buyerAddress, deal.buyerProvince].filter(Boolean).join(', ') || getPropCI(dealerRow, 'companyAddress') || f.companyAddress,
        funds: deal.bankCode ? '0' : '1',
        bankLending: deal.bankCode || '',
        remark: `Thanh toán xe theo Giao dịch ${deal.dealNo}${deal.buyerName ? ' — ' + deal.buyerName : ''}`,
      }))
      if (resolvedLines.length > 0) {
        setLines(resolvedLines.map(x => ({
          carId: x.carId || '',
          dlrCtrNo: deal.dlrContractNo || '',
          amount: Number(x.price) || 150000000
        })))
      }
    } catch (ex) { setErr(ex.message) }
    finally { setDealLoading(false) }
  }

  useEffect(() => {
    if (initialDealNo) applyDeal(initialDealNo)
  }, [initialDealNo])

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
        <div className="quick-fill-box">
          <div className="quick-fill-head">
            <span className="quick-fill-title"><Icon name="deal" size={15} /> Điền nhanh từ Giao dịch bán xe (Dls_Deal)</span>
            {dealLoading && <span className="muted">Đang tải thông tin xe từ Deal...</span>}
          </div>
          <select value={selectedDeal} onChange={e => applyDeal(e.target.value)} aria-label="Chọn Giao dịch bán xe để điền nhanh phiếu thanh toán">
            <option value="">-- Chọn Giao dịch bán xe (Dls_Deal) để tự động điền Đại lý, CarId &amp; Số tiền --</option>
            {deals.map(d => {
              const d0 = d.details?.[0]
              return (
                <option key={d.dealNo} value={d.dealNo}>
                  {d.dealNo} · {d.dealerCode} · {d.buyerName || d.customerCodeBuyer || 'Khách lẻ'} · {d0?.carId || ''} ({fmtMoney(d0?.price)})
                </option>
              )
            })}
          </select>
        </div>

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

function PaymentDetailModal({ paymentNo, onClose, onChanged }) {
  const [p, setP] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const load = () => api.paymentGet(paymentNo).then(setP).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [paymentNo])

  const act = async (fn, text) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text }); await load(); onChanged(text) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = String(p?.paymentStatus || '').toUpperCase()

  return (
    <Modal title={`Chi tiết Phiếu thanh toán: ${paymentNo}`} size="xl" onClose={onClose}
      footer={
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In Phiếu TT</button>
          {st === 'P' && <button type="button" className="btn success sm no-print" disabled={busy} onClick={() => act(() => api.paymentApprove(paymentNo), `Đã duyệt ${paymentNo}`)}>Duyệt (A)</button>}
          {st === 'P' && <button type="button" className="btn danger sm no-print" disabled={busy} onClick={() => act(() => api.paymentReject(paymentNo), `Đã từ chối ${paymentNo}`)}>Từ chối</button>}
          {st === 'A' && <button type="button" className="btn warning sm no-print" disabled={busy} onClick={() => act(() => api.paymentCancel(paymentNo, { remarkReason: 'Hủy qua UI' }), `Đã hủy ${paymentNo}`)}>Hủy phiếu</button>}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      }>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!p ? <div className="muted">Đang tải chi tiết phiếu thanh toán...</div> : (
        <div className="invoice-preview-box">
          <div className="invoice-preview-head">
            <div>
              <div style={{ fontSize: 16, fontWeight: 800, color: 'var(--brand)' }}>PHIẾU THANH TOÁN XE (Pmt_Payment)</div>
              <div className="muted">Số phiếu: <b className="mono">{p.paymentNo}</b> · Loại: {p.paymentTypeName || p.paymentType} · Ngày tạo: {fmtDate(p.createdDate)}</div>
            </div>
            <StatusBadge value={p.paymentStatus} />
          </div>
          <div className="dl">
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{p.dealerCode} {p.companyName ? `· ${p.companyName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Số UNC / Chứng từ</span><span className="v mono">{p.bankPaymentNo || p.accountingRecordNo || '—'}</span></div>
            <div className="dl-item"><span className="k">NH Chuyển → Nhận</span><span className="v">{p.bankCodeSend || '—'} → {p.bankCodeReceive || '—'} ({p.bankAccountReceive || '—'})</span></div>
            <div className="dl-item"><span className="k">Tổng tiền thanh toán</span><span className="v mono" style={{ color: 'var(--brand)' }}>{fmtMoney(p.paymentValue ?? p.totalAmount)}</span></div>
            {p.remark && <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Nội dung / Ghi chú</span><span className="v">{p.remark}</span></div>}
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>#</th><th>CarId</th><th>VIN</th><th>Model / Spec</th><th>Số bảo lãnh</th><th className="right">Số tiền TT</th></tr></thead>
              <tbody>
                {(p.details || []).map((d, i) => (
                  <tr key={i}>
                    <td className="center">{i + 1}</td>
                    <td className="mono">{d.carId}</td>
                    <td className="mono">{d.vin || '—'}</td>
                    <td>{d.modelCode || '—'}{d.specCode ? ` · ${d.specCode}` : ''}</td>
                    <td className="mono">{d.guaranteeNo || '—'}</td>
                    <td className="right mono"><b>{fmtMoney(d.amount)}</b></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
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
  const [detailNo, setDetailNo] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.guarantees(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportGuarantees = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Thư Bảo lãnh Ngân hàng (Pmt_Guarantee)',
        sheetName: 'Pmt_Guarantee',
        fileName: `MiniDMS_Guarantees.${fmt}`,
        columns: ['Số BL', 'Số BL Ngân hàng', 'Đại lý', 'Ngân hàng', 'Ngày mở', 'Hết hạn', 'Giá trị', 'Trạng thái'],
        rows: rows.map(r => [r.guaranteeNo, r.bankGuaranteeNo, r.dealerCode, r.bankCode, fmtDate(r.dateOpen), fmtDate(r.dateExpired), r.totalAmount || 0, r.guaranteeStatus])
      })
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Bảo lãnh ngân hàng (Pmt_Guarantee)</h2><div className="muted">Quản lý thư bảo lãnh đa dòng theo CarId · Kỳ hạn &amp; ngày hết hạn · Đối soát hạn mức Mst_BankDealer · Duyệt / Từ chối</div></div>
        <div className="row">
          <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportGuarantees('xlsx')}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportGuarantees('pdf')}>In / Tải PDF</button>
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
              <tr key={r.guaranteeNo} className="clickable" onClick={() => setDetailNo(r.guaranteeNo)}>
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
                    {r.guaranteeStatus === 'P' && <button className="btn success xs" onClick={async e => { e.stopPropagation(); try { await api.guaranteeApprove(r.guaranteeNo, { term: r.term || 30, termActual: r.termActual || 30 }); flash(true, `Đã duyệt BL ${r.guaranteeNo}`); load(filter) } catch (err) { flash(false, err.message) } }}>Duyệt</button>}
                    {r.guaranteeStatus === 'P' && <button className="btn danger xs" onClick={async e => { e.stopPropagation(); try { await api.guaranteeReject(r.guaranteeNo); flash(true, `Đã từ chối BL ${r.guaranteeNo}`); load(filter) } catch (err) { flash(false, err.message) } }}>Từ chối</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <GuaranteeCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo bảo lãnh ${res?.guaranteeNo || ''}`); load({ ...filter, Page: 1 }) }} />}
      {detailNo && <GuaranteeDetailModal guaranteeNo={detailNo} onClose={() => setDetailNo(null)} onChanged={t => { if (t) flash(true, t); load(filter) }} />}
    </div>
  )
}

function GuaranteeDetailModal({ guaranteeNo, onClose, onChanged }) {
  const [g, setG] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const load = () => api.guaranteeGet(guaranteeNo).then(setG).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [guaranteeNo])

  const act = async (fn, text) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text }); await load(); onChanged(text) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = String(g?.guaranteeStatus || '').toUpperCase()

  return (
    <Modal title={`Chi tiết Thư bảo lãnh: ${guaranteeNo}`} size="xl" onClose={onClose}
      footer={
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In Thư BL</button>
          {st === 'P' && <button type="button" className="btn success sm no-print" disabled={busy} onClick={() => act(() => api.guaranteeApprove(guaranteeNo, { term: g?.term || 30, termActual: g?.termActual || 30 }), `Đã duyệt BL ${guaranteeNo}`)}>Duyệt (A)</button>}
          {st === 'P' && <button type="button" className="btn danger sm no-print" disabled={busy} onClick={() => act(() => api.guaranteeReject(guaranteeNo), `Đã từ chối BL ${guaranteeNo}`)}>Từ chối</button>}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      }>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!g ? <div className="muted">Đang tải chi tiết bảo lãnh...</div> : (
        <div className="invoice-preview-box">
          <div className="invoice-preview-head">
            <div>
              <div style={{ fontSize: 16, fontWeight: 800, color: 'var(--brand)' }}>THƯ BẢO LÃNH NGÂN HÀNG (Pmt_Guarantee)</div>
              <div className="muted">Số nội bộ: <b className="mono">{g.guaranteeNo}</b> · Số thư NH: <b className="mono">{g.bankGuaranteeNo}</b> · Loại: {g.guaranteeType}</div>
            </div>
            <StatusBadge value={g.guaranteeStatus} />
          </div>
          <div className="dl">
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{g.dealerCode}</span></div>
            <div className="dl-item"><span className="k">Ngân hàng phát hành</span><span className="v">{g.bankCode}{g.bankName ? ` · ${g.bankName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Hiệu lực</span><span className="v">{fmtDate(g.dateOpen)} → {fmtDate(g.dateExpired)} ({g.term} ngày)</span></div>
            <div className="dl-item"><span className="k">Tổng giá trị / Khả dụng</span><span className="v mono">{fmtMoney(g.totalAmount)} / {fmtMoney(g.availableGuarantee)}</span></div>
            {g.remark && <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{g.remark}</span></div>}
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>#</th><th>CarId</th><th>VIN</th><th>Model / Spec</th><th className="right">Tỷ lệ %</th><th className="right">Giá trị BL</th><th className="right">Còn lại</th></tr></thead>
              <tbody>
                {(g.details || []).map((d, i) => (
                  <tr key={i}>
                    <td className="center">{i + 1}</td>
                    <td className="mono">{d.carId}</td>
                    <td className="mono">{d.vin || '—'}</td>
                    <td>{d.modelCode || '—'}{d.specCode ? ` · ${d.specCode}` : ''}</td>
                    <td className="right">{d.guaranteePercent ?? 0}%</td>
                    <td className="right mono"><b>{fmtMoney(d.guaranteeValue)}</b></td>
                    <td className="right mono">{fmtMoney(d.pmpdGuaranteeRemain ?? d.pmpDGuaranteeRemain)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </Modal>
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

function VatHtcTab({ initialDealNo = '', onClearDeal }) {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', VIN: '', DealerCode: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [activeDealNo, setActiveDealNo] = useState('')
  const [detailCode, setDetailCode] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.vatHtcInvoices(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportVats = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Hóa đơn VAT HTC (Vat_HTCInvoice)',
        sheetName: 'Vat_HTCInvoice',
        fileName: `MiniDMS_VatHtcInvoices.${fmt}`,
        columns: ['Mã HĐ HTC', 'Đại lý', 'Đơn vị mua', 'MST', 'VIN đầu', 'Tổng tiền TT', 'Ngày HĐ', 'Trạng thái'],
        rows: rows.map(r => [r.htcInvoiceCode, r.dealerCode, r.buyer_Company || r.buyer_Name || '', r.buyer_Tax || '', r.details?.[0]?.vin || '', r.congTien_TT || 0, fmtDate(r.htcInvoiceDate || r.createdDate), r.vatHTCStatus])
      })
    } catch (e) { flash(false, e.message) }
  }

  useEffect(() => {
    if (initialDealNo) {
      setActiveDealNo(initialDealNo)
      setShowCreate(true)
    }
  }, [initialDealNo])

  const closeCreate = () => {
    setShowCreate(false)
    setActiveDealNo('')
    onClearDeal?.()
  }

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Hóa đơn VAT HTC (Vat_HTCInvoice)</h2><div className="muted">Xuất hóa đơn đa dòng theo VIN · Điền nhanh từ Dls_Deal · Phát hành / Thu hồi / In hóa đơn</div></div>
        <div className="row">
          <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportVats('xlsx')}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportVats('pdf')}>In / Tải PDF</button>
          <button className="btn ghost sm" onClick={() => downloadCsv('/vat-htc-invoices/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => { setActiveDealNo(''); setShowCreate(true) }}>+ Lập hóa đơn VAT</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>Mã HĐ HTC</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="2612HTCIV..." /></div>
        <div className="f-item"><label>Số khung VIN</label><input value={filter.VIN} onChange={e => setFilter({ ...filter, VIN: e.target.value })} placeholder="RLU..." /></div>
        <div className="f-item" style={{ minWidth: 190 }}><PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã HĐ HTC</th><th>Đại lý</th><th>Đơn vị mua</th><th>MST</th><th>VIN / Xe</th><th className="right">Tổng tiền TT</th><th>Ngày HĐ</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có hóa đơn VAT HTC.</td></tr>}
            {rows.map(r => {
              const d0 = r.details?.[0]
              return (
                <tr key={r.htcInvoiceCode} className="clickable" onClick={() => setDetailCode(r.htcInvoiceCode)}>
                  <td className="mono"><b>{r.htcInvoiceCode}</b></td>
                  <td><b>{r.dealerCode}</b></td>
                  <td>
                    <div><b>{r.buyer_Company || r.buyer_Name || '—'}</b></div>
                    {r.buyer_Name && r.buyer_Company && r.buyer_Name !== r.buyer_Company && <div className="muted">{r.buyer_Name}</div>}
                  </td>
                  <td className="mono">{r.buyer_Tax || '—'}</td>
                  <td className="mono">{d0?.vin || '—'}{(r.details?.length || 0) > 1 ? ` (+${r.details.length - 1})` : ''}</td>
                  <td className="right mono"><b>{fmtMoney(r.congTien_TT)}</b></td>
                  <td>{fmtDate(r.htcInvoiceDate || r.createdDate)}</td>
                  <td><StatusBadge value={r.vatHTCStatus} /></td>
                  <td>
                    <div className="row">
                      {r.vatHTCStatus === 'P' && <button className="btn success xs" onClick={async e => { e.stopPropagation(); try { await api.vatHtcIssue(r.htcInvoiceCode); flash(true, `Đã phát hành ${r.htcInvoiceCode}`); load(filter) } catch (err) { flash(false, err.message) } }}>Phát hành</button>}
                      {r.vatHTCStatus === 'F' && <button className="btn warning xs" onClick={async e => { e.stopPropagation(); try { await api.vatHtcRetrieve(r.htcInvoiceCode); flash(true, `Đã thu hồi ${r.htcInvoiceCode}`); load(filter) } catch (err) { flash(false, err.message) } }}>Thu hồi</button>}
                      {r.vatHTCStatus === 'P' && <button className="btn danger xs" onClick={async e => { e.stopPropagation(); try { await api.vatHtcDelete(r.htcInvoiceCode); flash(true, `Đã xóa ${r.htcInvoiceCode}`); load(filter) } catch (err) { flash(false, err.message) } }}>Xóa</button>}
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && (
        <VatHtcCreateModal
          initialDealNo={activeDealNo}
          onClose={closeCreate}
          onSaved={res => { closeCreate(); flash(true, `Đã lập HĐ ${res?.htcInvoiceCode || ''}`); load({ ...filter, Page: 1 }) }}
        />
      )}
      {detailCode && (
        <VatHtcDetailModal
          htcInvoiceCode={detailCode}
          onClose={() => setDetailCode(null)}
          onChanged={t => { if (t) flash(true, t); load(filter) }}
        />
      )}
    </div>
  )
}

function VatHtcCreateModal({ initialDealNo = '', onClose, onSaved }) {
  const [form, setForm] = useState({
    htcInvoiceCode: '', dealerCode: '', buyer_Name: '', buyer_Company: '', buyer_Address: '', buyer_Tax: '0101234567',
    buyer_Payment: 'CK', flagNotCheckDocReq: '1'
  })
  const [lines, setLines] = useState([{ vin: '', modelCode: '', specCode: '', htcUnitPrice: 600000000, htcVat: 10 }])
  const [deals, setDeals] = useState([])
  const [selectedDeal, setSelectedDeal] = useState(initialDealNo)
  const [dealLoading, setDealLoading] = useState(false)
  const [dealHint, setDealHint] = useState('')
  const [picker, setPicker] = useState(null)
  const [buyerPickerKind, setBuyerPickerKind] = useState(null) // 'customer' | 'dealer' | null
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.vatHtcSeq().then(r => { if (r?.htcInvoiceCode) setForm(f => ({ ...f, htcInvoiceCode: r.htcInvoiceCode })) }).catch(() => {})
    api.deals({ PageIndex: 0, PageSize: 80 }).then(r => setDeals(r.items || [])).catch(() => {})
  }, [])

  const applyDeal = async (dealNo) => {
    setSelectedDeal(dealNo)
    setDealHint('')
    if (!dealNo) return
    setDealLoading(true); setErr('')
    try {
      const { deal, dealerRow, resolvedLines } = await resolveDealContext(dealNo)
      const dealerTax = getPropCI(dealerRow, 'taxCode')
      const dealerCompany = getPropCI(dealerRow, 'companyName') || getPropCI(dealerRow, 'dealerName')
      const dealerAddress = getPropCI(dealerRow, 'companyAddress')
      const buyerAddr = [deal.buyerAddress, deal.buyerProvince].filter(Boolean).join(', ')

      // Check whether VIN already has an active VAT invoice or DocReq
      const firstVin = resolvedLines[0]?.vin || ''
      let nextFlagNotCheckDocReq = '1'
      if (firstVin) {
        const [invRes, docRes] = await Promise.allSettled([
          api.vatHtcInvoices({ VIN: firstVin, PageIndex: 0, PageSize: 5 }),
          api.docReqs({ VIN: firstVin, PageIndex: 0, PageSize: 5 })
        ])
        const activeInv = invRes.status === 'fulfilled'
          ? (invRes.value.items || []).find(v => String(v.vatHTCStatus || '').toUpperCase() !== 'C')
          : null
        const okDocReq = docRes.status === 'fulfilled'
          ? (docRes.value.items || []).some(dr => ['A1', 'A2', 'F'].includes(String(dr.drListStatus || '').toUpperCase()))
          : false
        if (okDocReq) nextFlagNotCheckDocReq = '0'
        if (activeInv) {
          setDealHint(`Lưu ý: VIN ${firstVin} đã có hóa đơn VAT hiệu lực (${activeInv.htcInvoiceCode}).`)
        } else {
          setDealHint(`Đã tự động nạp ${resolvedLines.length} xe từ Deal ${deal.dealNo} (${deal.dealerCode}).`)
        }
      }

      setForm(f => ({
        ...f,
        dealerCode: deal.dealerCode || f.dealerCode,
        buyer_Name: deal.buyerName || '',
        buyer_Company: deal.buyerCompany || deal.buyerName || dealerCompany || '',
        buyer_Address: buyerAddr || dealerAddress || '',
        buyer_Tax: (deal.buyerTax || dealerTax || '0101234567').trim(),
        flagNotCheckDocReq: nextFlagNotCheckDocReq
      }))

      if (resolvedLines.length > 0) {
        setLines(resolvedLines.map(x => ({
          vin: x.vin || '',
          modelCode: x.modelCode || '',
          specCode: x.specCode || '',
          htcUnitPrice: Number(x.price) || 600000000,
          htcVat: 10
        })))
      }
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setDealLoading(false)
    }
  }

  useEffect(() => {
    if (initialDealNo) applyDeal(initialDealNo)
  }, [initialDealNo])

  // Live VAT math matching VatHtcInvoiceService.PopulateDetailsAndRecalcAsync
  const totals = useMemo(() => {
    let subTotal = 0
    let vatTotal = 0
    let grandTotal = 0
    for (const l of lines) {
      const price = Number(l.htcUnitPrice) || 0
      const vatRate = Number(l.htcVat) || 0
      if (price <= 0) continue
      const beforeVat = Math.round(price / (1 + vatRate / 100))
      const vatAmt = price - beforeVat
      subTotal += beforeVat
      vatTotal += vatAmt
      grandTotal += price
    }
    return { subTotal, vatTotal, grandTotal }
  }, [lines])

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode.trim()) return setErr('Vui lòng chọn Đại lý (DealerCode).')
    if (!form.buyer_Company.trim()) return setErr('Vui lòng nhập Công ty / Đơn vị mua.')
    const valid = lines.filter(l => l.vin.trim() && Number(l.htcUnitPrice) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng VIN có đơn giá > 0.')
    setSaving(true)
    try {
      const res = await api.vatHtcCreate({
        ...form,
        dealerCode: form.dealerCode.trim().toUpperCase(),
        buyer_Tax: (form.buyer_Tax || '0101234567').trim(),
        details: valid.map(l => ({
          vin: l.vin.trim(),
          modelCode: l.modelCode || undefined,
          specCode: l.specCode || undefined,
          htcUnitPrice: Number(l.htcUnitPrice),
          htcVat: Number(l.htcVat) || 10
        }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Lập Hóa đơn VAT HTC (Vat_HTCInvoice)" size="xl" onClose={onClose}
      footer={
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>
            Tổng thanh toán: <b className="mono" style={{ color: 'var(--brand)' }}>{fmtMoney(totals.grandTotal)}</b>
          </span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="vat-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu hóa đơn'}</button>
        </>
      }>
      <form id="vat-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

        <div className="quick-fill-box">
          <div className="quick-fill-head">
            <span className="quick-fill-title"><Icon name="deal" size={15} /> Điền nhanh từ Giao dịch bán xe (Dls_Deal)</span>
            {dealLoading && <span className="muted">Đang nạp thông tin Deal &amp; VIN...</span>}
          </div>
          <select
            value={selectedDeal}
            onChange={e => applyDeal(e.target.value)}
            aria-label="Điền nhanh từ Giao dịch bán xe (Dls_Deal)"
          >
            <option value="">-- Chọn Giao dịch bán xe (Dls_Deal) để tự động điền Người mua, VIN, Model/Spec &amp; Giá bán --</option>
            {deals.map(d => {
              const d0 = d.details?.[0]
              return (
                <option key={d.dealNo} value={d.dealNo}>
                  {d.dealNo} · {d.dealerCode} · {d.buyerName || d.customerCodeBuyer || 'Khách lẻ'} · {d0?.vin || d0?.carId || 'Chưa có VIN'} · {fmtMoney(d0?.price)}
                </option>
              )
            })}
          </select>
          {dealHint && <div className="muted" style={{ color: dealHint.startsWith('Lưu ý') ? 'var(--warn)' : 'var(--ok)', fontWeight: 600 }}>{dealHint}</div>}
        </div>

        <div className="form-grid">
          <div><label>Mã HĐ HTC</label><input value={form.htcInvoiceCode} onChange={e => setForm({ ...form, htcInvoiceCode: e.target.value })} /></div>
          <PickerField
            label="Đại lý"
            type="dealer"
            required
            value={form.dealerCode}
            onChange={v => setForm({ ...form, dealerCode: v })}
            onPickRow={r => setForm(f => ({
              ...f,
              dealerCode: getPropCI(r, 'dealerCode') || f.dealerCode,
              buyer_Company: f.buyer_Company || getPropCI(r, 'companyName') || getPropCI(r, 'dealerName') || '',
              buyer_Address: f.buyer_Address || getPropCI(r, 'companyAddress') || '',
              buyer_Tax: f.buyer_Tax && f.buyer_Tax !== '0101234567' ? f.buyer_Tax : (getPropCI(r, 'taxCode') || f.buyer_Tax)
            }))}
          />
          <div>
            <label>Công ty / Đơn vị mua <span style={{ color: 'var(--danger)' }}>*</span></label>
            <div className="picker-box">
              <input required value={form.buyer_Company} onChange={e => setForm({ ...form, buyer_Company: e.target.value })} placeholder="Công ty CP Hyundai..." />
              <button type="button" className="btn ghost sm" onClick={() => setBuyerPickerKind('customer')} title="Chọn nhanh Khách hàng đại lý">Chọn Khách hàng</button>
              <button type="button" className="btn ghost sm" onClick={() => setBuyerPickerKind('dealer')} title="Chọn nhanh Đại lý 3S">Đại lý</button>
            </div>
          </div>
          <div><label>Người mua</label><input value={form.buyer_Name} onChange={e => setForm({ ...form, buyer_Name: e.target.value })} placeholder="Họ tên người mua" /></div>
          <div><label>Mã số thuế</label><input value={form.buyer_Tax} onChange={e => setForm({ ...form, buyer_Tax: e.target.value })} placeholder="0101234567" /></div>
          <div><label>Địa chỉ</label><input value={form.buyer_Address} onChange={e => setForm({ ...form, buyer_Address: e.target.value })} placeholder="Địa chỉ xuất hóa đơn" /></div>
          <div>
            <label>Hình thức thanh toán</label>
            <select value={form.buyer_Payment} onChange={e => setForm({ ...form, buyer_Payment: e.target.value })}>
              <option value="CK">Chuyển khoản (CK)</option>
              <option value="TM">Tiền mặt (TM)</option>
              <option value="CK/TM">CK / Tiền mặt</option>
            </select>
          </div>
          <div>
            <label>Kiểm tra hồ sơ xe</label>
            <select value={form.flagNotCheckDocReq} onChange={e => setForm({ ...form, flagNotCheckDocReq: e.target.value })}>
              <option value="1">1 — Theo Lệnh xuất xe (A2/F)</option>
              <option value="0">0 — Theo Đề nghị giấy tờ (A1/A2/F)</option>
            </select>
          </div>
        </div>

        <div className="section-h">
          <span>Chi tiết xe xuất hóa đơn ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { vin: '', modelCode: '', specCode: '', htcUnitPrice: 600000000, htcVat: 10 }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>VIN *</th><th>Model</th><th>Spec</th><th>Đơn giá gồm VAT *</th><th>VAT %</th><th className="right">Trước VAT</th><th></th></tr></thead>
            <tbody>
              {lines.map((l, i) => {
                const p = Number(l.htcUnitPrice) || 0
                const v = Number(l.htcVat) || 0
                const pre = p > 0 ? Math.round(p / (1 + v / 100)) : 0
                return (
                  <tr key={i}>
                    <td className="center">{i + 1}</td>
                    <td>
                      <div className="picker-box">
                        <input value={l.vin} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, vin: e.target.value } : x))} />
                        <button type="button" className="btn ghost xs" onClick={() => setPicker(i)}>…</button>
                      </div>
                    </td>
                    <td><input style={{ width: 105 }} value={l.modelCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, modelCode: e.target.value } : x))} /></td>
                    <td><input style={{ width: 120 }} value={l.specCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, specCode: e.target.value } : x))} /></td>
                    <td><input type="number" style={{ width: 140 }} value={l.htcUnitPrice} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, htcUnitPrice: e.target.value } : x))} /></td>
                    <td><input type="number" style={{ width: 65 }} value={l.htcVat} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, htcVat: e.target.value } : x))} /></td>
                    <td className="right mono">{fmtMoney(pre)}</td>
                    <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== i))}>×</button>}</td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>

        <div className="summary-bar" aria-live="polite">
          <div className="summary-cell">
            <div className="sk">Tạm tính (Trước VAT)</div>
            <div className="sv">{fmtMoney(totals.subTotal)}</div>
          </div>
          <div className="summary-cell">
            <div className="sk">Tiền thuế VAT</div>
            <div className="sv">{fmtMoney(totals.vatTotal)}</div>
          </div>
          <div className="summary-cell accent">
            <div className="sk">Tổng thanh toán</div>
            <div className="sv">{fmtMoney(totals.grandTotal)}</div>
          </div>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal type="vin" onClose={() => setPicker(null)}
          onSelect={row => setLines(prev => prev.map((x, j) => j === picker ? {
            ...x,
            vin: getPropCI(row, 'vin') || '',
            modelCode: getPropCI(row, 'modelCode') || '',
            specCode: getPropCI(row, 'specCode') || '',
            htcUnitPrice: Number(getPropCI(row, 'tInvoicePrice') || x.htcUnitPrice || 600000000)
          } : x))} />
      )}
      {buyerPickerKind && (
        <PopupPickerModal
          type={buyerPickerKind}
          top
          title={buyerPickerKind === 'customer' ? 'Chọn Khách hàng đại lý để điền người mua' : 'Chọn Đại lý 3S để điền công ty & MST'}
          onClose={() => setBuyerPickerKind(null)}
          onSelect={row => {
            if (buyerPickerKind === 'customer') {
              const name = getPropCI(row, 'fullName') || ''
              const addr = getPropCI(row, 'address') || ''
              const idCard = getPropCI(row, 'idCardNo') || ''
              const dCode = getPropCI(row, 'dealerCode') || ''
              setForm(f => ({
                ...f,
                dealerCode: f.dealerCode || dCode,
                buyer_Name: name,
                buyer_Company: name || f.buyer_Company,
                buyer_Address: addr || f.buyer_Address,
                buyer_Tax: idCard || f.buyer_Tax || '0101234567'
              }))
            } else {
              const dCode = getPropCI(row, 'dealerCode') || ''
              const comp = getPropCI(row, 'companyName') || getPropCI(row, 'dealerName') || ''
              const addr = getPropCI(row, 'companyAddress') || ''
              const tax = getPropCI(row, 'taxCode') || ''
              setForm(f => ({
                ...f,
                dealerCode: dCode || f.dealerCode,
                buyer_Company: comp || f.buyer_Company,
                buyer_Address: addr || f.buyer_Address,
                buyer_Tax: tax || f.buyer_Tax || '0101234567'
              }))
            }
          }}
        />
      )}
    </Modal>
  )
}

function VatHtcDetailModal({ htcInvoiceCode, onClose, onChanged }) {
  const [inv, setInv] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const load = () => api.vatHtcGet(htcInvoiceCode).then(setInv).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [htcInvoiceCode])

  const act = async (fn, text) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text }); await load(); onChanged(text) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = String(inv?.vatHTCStatus || '').toUpperCase()

  return (
    <Modal title={`Chi tiết & Xem trước Hóa đơn VAT: ${htcInvoiceCode}`} size="xl" onClose={onClose}
      footer={
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}>
            <Icon name="printer" size={14} /> In Hóa đơn
          </button>
          {st === 'P' && (
            <button type="button" className="btn success sm no-print" disabled={busy}
              onClick={() => act(() => api.vatHtcIssue(htcInvoiceCode), `Đã phát hành hóa đơn ${htcInvoiceCode}`)}>
              Phát hành hóa đơn
            </button>
          )}
          {st === 'F' && (
            <button type="button" className="btn warning sm no-print" disabled={busy}
              onClick={() => act(() => api.vatHtcRetrieve(htcInvoiceCode), `Đã thu hồi hóa đơn ${htcInvoiceCode}`)}>
              Thu hồi hóa đơn
            </button>
          )}
          {st === 'P' && (
            <button type="button" className="btn danger sm no-print" disabled={busy}
              onClick={async () => { await act(() => api.vatHtcDelete(htcInvoiceCode), `Đã xóa ${htcInvoiceCode}`); onClose() }}>
              Xóa
            </button>
          )}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      }>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!inv ? <div className="muted">Đang tải hóa đơn VAT...</div> : (
        <div className="invoice-preview-box">
          <div className="invoice-preview-head">
            <div>
              <div style={{ fontSize: 17, fontWeight: 800, color: 'var(--brand)' }}>HÓA ĐƠN GIÁ TRỊ GIA TĂNG (VAT_HTCInvoice)</div>
              <div className="muted" style={{ marginTop: 3 }}>
                Mã tham chiếu: <b className="mono">{inv.htcInvoiceCode}</b>
                {' · '}Mẫu số: <b className="mono">{inv.tInvoiceCode || '01GTKT0/001'}</b>
                {' · '}Ký hiệu: <b className="mono">{inv.invoiceIDCode || '1C26THT'}</b>
                {inv.htcInvoiceNo && <> · Số HĐ: <b className="mono">{inv.htcInvoiceNo}</b></>}
              </div>
            </div>
            <div style={{ textAlign: 'right' }}>
              <StatusBadge value={inv.vatHTCStatus} />
              <div className="muted" style={{ marginTop: 4 }}>Ngày HĐ: <b>{fmtDate(inv.htcInvoiceDate || inv.createdDate)}</b></div>
            </div>
          </div>

          <div className="dl">
            <div className="dl-item"><span className="k">Đơn vị mua hàng</span><span className="v">{inv.buyer_Company || inv.buyer_Name || '—'}</span></div>
            <div className="dl-item"><span className="k">Người mua hàng</span><span className="v">{inv.buyer_Name || '—'}</span></div>
            <div className="dl-item"><span className="k">Mã số thuế (MST)</span><span className="v mono">{inv.buyer_Tax || '—'}</span></div>
            <div className="dl-item"><span className="k">Đại lý / Hình thức TT</span><span className="v">{inv.dealerCode} · {inv.buyer_Payment || 'CK'}</span></div>
            <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Địa chỉ</span><span className="v">{inv.buyer_Address || '—'}</span></div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>#</th>
                  <th>Số khung (VIN)</th>
                  <th>Model / Spec</th>
                  <th>Số máy</th>
                  <th className="right">Đơn giá trước VAT</th>
                  <th className="right">VAT %</th>
                  <th className="right">Tiền thuế GTGT</th>
                  <th className="right">Thành tiền gồm VAT</th>
                </tr>
              </thead>
              <tbody>
                {(inv.details || []).map((d, i) => (
                  <tr key={i}>
                    <td className="center">{i + 1}</td>
                    <td className="mono"><b>{d.vin}</b></td>
                    <td>{d.modelCode || '—'}{d.specCode ? ` · ${d.specCode}` : ''}</td>
                    <td className="mono">{d.engineNo || '—'}</td>
                    <td className="right mono">{fmtMoney(d.donGia)}</td>
                    <td className="right">{d.htcvat ?? d.htcVat ?? inv.vat ?? 10}%</td>
                    <td className="right mono">{fmtMoney(d.tienThueGTGT)}</td>
                    <td className="right mono"><b>{fmtMoney(d.unitPriceNew || d.htcUnitPrice)}</b></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="summary-bar">
            <div className="summary-cell">
              <div className="sk">Cộng tiền hàng (Trước VAT)</div>
              <div className="sv">{fmtMoney(inv.congTien_Hang)}</div>
            </div>
            <div className="summary-cell">
              <div className="sk">Cộng tiền thuế GTGT ({inv.vat ?? 10}%)</div>
              <div className="sv">{fmtMoney(inv.congTien_ThueGTGT)}</div>
            </div>
            <div className="summary-cell accent">
              <div className="sk">Tổng cộng tiền thanh toán</div>
              <div className="sv">{fmtMoney(inv.congTien_TT)}</div>
            </div>
          </div>
        </div>
      )}
    </Modal>
  )
}

function DocReqTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [detailCode, setDetailCode] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.docReqs(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportDocReqs = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Đề nghị giấy tờ xe (Car_DocReqList)',
        sheetName: 'Car_DocReqList',
        fileName: `MiniDMS_DocReqs.${fmt}`,
        columns: ['Mã ĐNGT', 'Loại', 'Số công văn', 'Ngày tạo', 'Trạng thái'],
        rows: rows.map(r => [r.drListCode, r.typeCRR, r.letterRepresentationNo || '', fmtDate(r.createdDate), r.drListStatus])
      })
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Đề nghị giấy tờ xe (Car_DocReqList)</h2><div className="muted">Tạo đề nghị đa dòng theo CarId/VIN · Duyệt cấp 1 / Hủy / Xuất Excel/PDF/CSV</div></div>
        <div className="row">
          <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportDocReqs('xlsx')}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportDocReqs('pdf')}>In / Tải PDF</button>
          <button className="btn ghost sm" onClick={() => downloadCsv('/doc-req-lists/export', filter)}>Xuất CSV</button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo ĐNGT</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã ĐNGT</th><th>Loại</th><th>Số công văn</th><th>Ngày tạo</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có đề nghị giấy tờ.</td></tr>}
            {rows.map(r => (
              <tr key={r.drListCode} className="clickable" onClick={() => setDetailCode(r.drListCode)}>
                <td className="mono"><b>{r.drListCode}</b></td>
                <td><span className="pill">{r.typeCRR}</span></td>
                <td>{r.letterRepresentationNo || '—'}</td>
                <td>{fmtDate(r.createdDate)}</td>
                <td><StatusBadge value={r.drListStatus} /></td>
                <td>
                  <div className="row">
                    {r.drListStatus === 'P' && <button className="btn success xs" onClick={async e => { e.stopPropagation(); try { await api.docReqApprove1(r.drListCode); flash(true, `Đã duyệt ${r.drListCode}`); load(filter) } catch (err) { flash(false, err.message) } }}>Duyệt 1</button>}
                    {r.drListStatus === 'P' && <button className="btn warning xs" onClick={async e => { e.stopPropagation(); try { await api.docReqCancel(r.drListCode); flash(true, `Đã hủy ${r.drListCode}`); load(filter) } catch (err) { flash(false, err.message) } }}>Hủy</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && (
        <DocReqCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={res => { setShowCreate(false); flash(true, `Đã tạo ĐNGT ${res?.drListCode || ''}`); load({ ...filter, Page: 1 }) }}
        />
      )}
      {detailCode && (
        <DocReqDetailModal
          drListCode={detailCode}
          onClose={() => setDetailCode(null)}
          onChanged={t => { if (t) flash(true, t); load(filter) }}
        />
      )}
    </div>
  )
}

function DocReqCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    drListCode: '', typeCRR: 'DEALER', letterRepresentationNo: '', letterRepresentationDate: '', loanSupportDay: '', remark: ''
  })
  const [lines, setLines] = useState([{ carId: '', vin: '', dealerCode: '', bankCode: '' }])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.docReqSeq().then(r => { if (r?.drListCode) setForm(f => ({ ...f, drListCode: r.drListCode })) }).catch(() => {})
  }, [])

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    const valid = lines.filter(l => l.carId.trim() || l.vin.trim())
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng xe (CarId hoặc VIN).')
    setSaving(true)
    try {
      const res = await api.docReqCreate({
        drListCode: form.drListCode || undefined,
        typeCRR: form.typeCRR,
        letterRepresentationNo: form.letterRepresentationNo || undefined,
        letterRepresentationDate: form.letterRepresentationDate || undefined,
        loanSupportDay: form.loanSupportDay ? Number(form.loanSupportDay) : undefined,
        remark: form.remark || undefined,
        details: valid.map(l => ({
          carId: l.carId.trim(),
          vin: l.vin.trim(),
          dealerCode: l.dealerCode.trim() || 'VS058',
          bankCode: l.bankCode.trim() || undefined
        }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Đề nghị giấy tờ xe (Car_DocReqList)" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="docreq-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu ĐNGT'}</button></>}>
      <form id="docreq-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã ĐNGT</label><input value={form.drListCode} onChange={e => setForm({ ...form, drListCode: e.target.value })} /></div>
          <div>
            <label>Loại đề nghị *</label>
            <select value={form.typeCRR} onChange={e => setForm({ ...form, typeCRR: e.target.value })}>
              <option value="DEALER">DEALER — Đại lý đề nghị</option>
              <option value="NORMAL">NORMAL — Thông thường</option>
              <option value="SPECIAL">SPECIAL — Đặc biệt / Hỗ trợ vay</option>
            </select>
          </div>
          <div><label>Số tờ trình</label><input value={form.letterRepresentationNo} onChange={e => setForm({ ...form, letterRepresentationNo: e.target.value })} placeholder="CV-2026-01" /></div>
          <div><label>Ngày tờ trình</label><input type="date" value={form.letterRepresentationDate} onChange={e => setForm({ ...form, letterRepresentationDate: e.target.value })} /></div>
          <div><label>Số ngày hỗ trợ vay</label><input type="number" min="1" value={form.loanSupportDay} onChange={e => setForm({ ...form, loanSupportDay: e.target.value })} placeholder="30" /></div>
          <div><label>Ghi chú</label><input value={form.remark} onChange={e => setForm({ ...form, remark: e.target.value })} /></div>
        </div>
        <div className="section-h">
          <span>Danh sách xe đề nghị giấy tờ ({lines.length} xe)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { carId: '', vin: '', dealerCode: '', bankCode: '' }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>CarId *</th><th>VIN *</th><th>Đại lý</th><th>Ngân hàng</th><th></th></tr></thead>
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
                  <td><input value={l.vin} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, vin: e.target.value } : x))} /></td>
                  <td><input style={{ width: 90 }} value={l.dealerCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, dealerCode: e.target.value } : x))} /></td>
                  <td><input style={{ width: 90 }} value={l.bankCode} onChange={e => setLines(prev => prev.map((x, j) => j === i ? { ...x, bankCode: e.target.value } : x))} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal type="car" onClose={() => setPicker(null)}
          onSelect={row => setLines(prev => prev.map((x, j) => j === picker ? {
            ...x,
            carId: getPropCI(row, 'carId') || '',
            vin: getPropCI(row, 'vin') || '',
            dealerCode: getPropCI(row, 'dealerCode') || x.dealerCode
          } : x))} />
      )}
    </Modal>
  )
}

function DocReqDetailModal({ drListCode, onClose, onChanged }) {
  const [doc, setDoc] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const load = () => api.docReqGet(drListCode).then(setDoc).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [drListCode])

  const act = async (fn, text) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text }); await load(); onChanged(text) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = String(doc?.drListStatus || '').toUpperCase()

  return (
    <Modal title={`Chi tiết Đề nghị giấy tờ: ${drListCode}`} size="xl" onClose={onClose}
      footer={
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In Đề nghị</button>
          {st === 'P' && <button type="button" className="btn success sm no-print" disabled={busy} onClick={() => act(() => api.docReqApprove1(drListCode), `Đã duyệt cấp 1 ${drListCode}`)}>Duyệt 1</button>}
          {st === 'P' && <button type="button" className="btn warning sm no-print" disabled={busy} onClick={() => act(() => api.docReqCancel(drListCode), `Đã hủy ${drListCode}`)}>Hủy đề nghị</button>}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      }>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!doc ? <div className="muted">Đang tải chi tiết đề nghị giấy tờ...</div> : (
        <div className="invoice-preview-box">
          <div className="invoice-preview-head">
            <div>
              <div style={{ fontSize: 16, fontWeight: 800, color: 'var(--brand)' }}>ĐỀ NGHỊ CẤP GIẤY TỜ XE (Car_DocReqList)</div>
              <div className="muted">Mã ĐN: <b className="mono">{doc.drListCode}</b> · Loại: {doc.typeCRR} · Ngày tạo: {fmtDate(doc.createdDate)}</div>
            </div>
            <StatusBadge value={doc.drListStatus} />
          </div>
          <div className="dl">
            <div className="dl-item"><span className="k">Số công văn / Tờ trình</span><span className="v mono">{doc.letterRepresentationNo || '—'}</span></div>
            <div className="dl-item"><span className="k">Ngày duyệt 1 / 2</span><span className="v">{fmtDate(doc.approvedDate1)} · {fmtDate(doc.approvedDate2)}</span></div>
            {doc.remark && <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{doc.remark}</span></div>}
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>#</th><th>CarId</th><th>VIN</th><th>Đại lý</th><th>Model / Spec</th><th>Ngân hàng</th><th>TT NH</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {(doc.details || []).map((d, i) => (
                  <tr key={i}>
                    <td className="center">{i + 1}</td>
                    <td className="mono">{d.carId}</td>
                    <td className="mono">{d.vin}</td>
                    <td>{d.dealerCode}</td>
                    <td>{d.modelCode || '—'}{(d.ac_SpecDescription || d.aC_SpecDescription) ? ` · ${d.ac_SpecDescription || d.aC_SpecDescription}` : ''}</td>
                    <td>{d.bankCode || '—'}</td>
                    <td><StatusBadge value={d.bankApprStatus || 'P'} /></td>
                    <td><StatusBadge value={d.drDtlStatus} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </Modal>
  )
}
