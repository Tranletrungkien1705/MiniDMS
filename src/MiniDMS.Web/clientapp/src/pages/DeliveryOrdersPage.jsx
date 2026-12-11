import React, { useEffect, useState } from 'react'
import { AlertTriangle, Ban, Building2, Check, CheckCircle2, FileText, Pencil, Save, ShieldCheck, Trash2, Truck, X } from 'lucide-react'
import { api, downloadCsv, exportTableFile, fetchAllPages, fmtDate, fmtDateTime, fmtMoney, todayIso } from '../api'
import { viStatus } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { openVinaPdfPreview, useVinaPageExport } from '../vinacore-ui'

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

function toDateInputVal(s) {
  if (!s) return ''
  const str = String(s)
  if (/^\d{4}-\d{2}-\d{2}/.test(str)) return str.slice(0, 10)
  const d = new Date(s)
  if (Number.isNaN(d.getTime())) return ''
  const pad = n => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

function DoDetailModal({ no, onClose, onChanged }) {
  const [d, setD] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [pdfBusy, setPdfBusy] = useState(false)
  const [editing, setEditing] = useState(false)
  const [editHdr, setEditHdr] = useState({ deliveryAddress: '', transportCompanyName: '', transportCompanyPhoneNo: '', transportCompanyFaxNo: '' })
  const [editLines, setEditLines] = useState([])

  const load = async () => {
    try {
      const res = await api.deliveryOrderGet(no)
      setD(res)
      return res
    } catch (e) {
      setMsg({ ok: false, text: e.message })
      return null
    }
  }

  useEffect(() => { setEditing(false); load() }, [no])

  const act = async (fn, t) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text: t }); await load(); onChanged(t) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const startEdit = () => {
    if (!d) return
    setEditHdr({
      deliveryAddress: d.deliveryAddress || '',
      transportCompanyName: d.transportCompanyName || '',
      transportCompanyPhoneNo: d.transportCompanyPhoneNo || '',
      transportCompanyFaxNo: d.transportCompanyFaxNo || ''
    })
    setEditLines((d.details || []).map(x => ({
      id: x.id,
      carId: x.carId || '',
      storageCode: x.storageCode || '',
      deliveryOutDate: toDateInputVal(x.deliveryOutDate),
      deliveryExpectedDate: toDateInputVal(x.deliveryExpectedDate),
      deliveryRemark: x.deliveryRemark || ''
    })))
    setMsg(null)
    setEditing(true)
  }

  const saveEdit = async () => {
    setBusy(true); setMsg(null)
    try {
      await api.deliveryOrderUpdate(no, {
        deliveryAddress: editHdr.deliveryAddress,
        transportCompanyName: editHdr.transportCompanyName,
        transportCompanyPhoneNo: editHdr.transportCompanyPhoneNo,
        transportCompanyFaxNo: editHdr.transportCompanyFaxNo,
        details: editLines.map(l => ({
          id: l.id,
          carId: l.carId,
          storageCode: l.storageCode,
          deliveryOutDate: l.deliveryOutDate || null,
          deliveryExpectedDate: l.deliveryExpectedDate || null,
          deliveryRemark: l.deliveryRemark
        }))
      })
      setEditing(false)
      setMsg({ ok: true, text: `Đã cập nhật Lệnh xuất xe ${no}` })
      await load()
      onChanged(`Đã cập nhật LXX ${no}`)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setBusy(false)
    }
  }

  const previewPdf = async () => {
    setPdfBusy(true); setMsg(null)
    try {
      const url = api.deliveryOrderPdfUrl(no)
      const res = await fetch(url, { credentials: 'same-origin' })
      if (!res.ok) {
        let errTxt = `Lỗi xuất PDF (${res.status})`
        try {
          const j = await res.json()
          if (j?.error) errTxt = j.error
        } catch { /* ignore */ }
        throw new Error(errTxt)
      }
      const blob = await res.blob()
      openVinaPdfPreview(blob, `Lệnh xuất xe ${no}`, `LenhXuatXe_${no}.pdf`)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setPdfBusy(false)
    }
  }

  const st = String(d?.deliveryOrderStatus || '').toUpperCase()
  const details = d?.details || []
  const totalValue = details.reduce((acc, x) => acc + (Number(x.unitPriceActual) || 0), 0)
  const confirmedCount = details.filter(x => String(x.confirmStatus || '').toUpperCase() === 'F').length
  const primaryStorages = [...new Set(details.map(x => x.storageCode).filter(Boolean))].join(', ') || '—'
  const canEdit = st === 'P' || st === 'A1'

  const stepLevel = st === 'F' ? 4 : st === 'A2' ? 3 : st === 'A1' ? 2 : st === 'P' ? 1 : 0
  const isTerminated = st === 'R' || st === 'C'

  const steps = [
    { idx: 1, label: '1. Khởi tạo (P)', meta: d?.createdBy ? `${d.createdBy} · ${fmtDateTime(d.createdDate)}` : fmtDateTime(d?.createdDate) },
    { idx: 2, label: '2. Duyệt cấp 1 (A1)', meta: d?.approvedBy1 ? `${d.approvedBy1} · ${fmtDateTime(d.approvedDate1)}` : (d?.approvedDate1 ? fmtDateTime(d.approvedDate1) : 'Chờ Trưởng phòng duyệt') },
    { idx: 3, label: '3. Duyệt cấp 2 (A2)', meta: d?.approvedBy2 ? `${d.approvedBy2} · ${fmtDateTime(d.approvedDate2)}` : (d?.approvedDate2 ? fmtDateTime(d.approvedDate2) : 'Chờ Giám đốc phê duyệt') },
    { idx: 4, label: '4. Hoàn tất giao xe (F)', meta: details.length > 0 ? `Đã xác nhận ${confirmedCount}/${details.length} xe` : 'Chờ đại lý nhận xe' }
  ]

  const footer = d ? (
    <div className="lxx-footer-bar no-print">
      <div className="lxx-footer-group">
        <button type="button" className="btn ghost sm" disabled={pdfBusy} onClick={previewPdf}>
          <FileText size={14} /> {pdfBusy ? 'Đang tạo PDF...' : 'Xem trước & In PDF LXX'}
        </button>
        {!editing && canEdit && (
          <button type="button" className="btn ghost sm" disabled={busy} onClick={startEdit}>
            <Pencil size={14} /> Chỉnh sửa LXX
          </button>
        )}
        {editing && (
          <>
            <button type="button" className="btn sm" disabled={busy} onClick={saveEdit}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu thay đổi'}
            </button>
            <button type="button" className="btn gray sm" disabled={busy} onClick={() => setEditing(false)}>
              <X size={14} /> Hủy sửa
            </button>
          </>
        )}
      </div>

      {!editing && (
        <div className="lxx-footer-group">
          {st === 'P' && (
            <button type="button" className="btn success sm" disabled={busy} onClick={() => act(() => api.deliveryOrderApprove1(no), 'Đã duyệt cấp 1 LXX')}>
              <CheckCircle2 size={14} /> Duyệt cấp 1
            </button>
          )}
          {st === 'A1' && (
            <button type="button" className="btn success sm" disabled={busy} onClick={() => act(() => api.deliveryOrderApprove2(no), 'Đã duyệt cấp 2 LXX')}>
              <CheckCircle2 size={14} /> Duyệt cấp 2
            </button>
          )}
          {(st === 'P' || st === 'A1' || st === 'A2') && (
            <button type="button" className="btn warning sm" disabled={busy} onClick={() => act(() => api.deliveryOrderCancel(no), 'Đã hủy LXX')}>
              <Ban size={14} /> Hủy LXX
            </button>
          )}
          {(st === 'P' || st === 'R' || st === 'C') && (
            <button type="button" className="btn danger sm" disabled={busy} onClick={async () => { await act(() => api.deliveryOrderDelete(no), `Đã xóa LXX ${no}`); onClose() }}>
              <Trash2 size={14} /> Xóa LXX
            </button>
          )}
        </div>
      )}
    </div>
  ) : null

  return (
    <Modal title={`Lệnh xuất xe: ${no}`} size="xl" onClose={onClose} footer={footer}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!d ? <div className="muted" style={{ padding: 20 }}>Đang tải chi tiết Lệnh xuất xe...</div> : (
        <>
          {/* 1. 4-Step Visual Workflow Stepper */}
          {isTerminated && (
            <div className="lxx-alert-banner">
              <AlertTriangle size={16} />
              <span>
                {st === 'R' ? 'Lệnh xuất xe đã bị TỪ CHỐI (R)' : 'Lệnh xuất xe đã bị HỦY (C)'}
                {d.logLUBy ? ` bởi ${d.logLUBy}` : ''} · {fmtDateTime(d.logLUDateTime)}
              </span>
            </div>
          )}

          <div className="lxx-stepper" aria-label="Tiến trình phê duyệt Lệnh xuất xe">
            {steps.map(s => {
              const isDone = !isTerminated && (st === 'F' ? true : s.idx <= stepLevel)
              const isActive = !isTerminated && st !== 'F' && s.idx === stepLevel + 1
              const stateCls = isDone ? 'done' : (isActive ? 'active' : 'upcoming')
              return (
                <div key={s.idx} className={`lxx-step ${stateCls}`}>
                  <div className="lxx-step-dot">{isDone ? <Check size={14} strokeWidth={3} /> : s.idx}</div>
                  <div className="lxx-step-title">{s.label}</div>
                  <div className="lxx-step-meta">{s.meta}</div>
                </div>
              )
            })}
          </div>

          {/* 2. 3-Column Commercial Info Grid */}
          <div className="lxx-info-grid">
            {/* Card 1: Lệnh & Đại lý nhận xe */}
            <div className="lxx-card">
              <div className="lxx-card-head">
                <Building2 size={15} style={{ color: '#2563eb' }} />
                <span>Thông tin Lệnh & Đại lý nhận xe</span>
              </div>
              <div className="lxx-kv-row">
                <span className="lxx-k">Số LXX</span>
                <span className="lxx-v mono">{d.deliveryOrderNo}</span>
              </div>
              <div className="lxx-kv-row">
                <span className="lxx-k">Trạng thái</span>
                <span><StatusBadge value={d.deliveryOrderStatus} /></span>
              </div>
              <div className="lxx-kv">
                <span className="lxx-k">Đại lý nhận xe</span>
                <span className="lxx-v">{d.dealerCode} {d.md_DealerName ? `· ${d.md_DealerName}` : ''}</span>
              </div>
              <div className="lxx-kv-row">
                <span className="lxx-k">ĐT / Fax đại lý</span>
                <span className="lxx-v">{d.md_DealerPhoneNo || '—'}{d.md_DealerFaxNo ? ` · Fax: ${d.md_DealerFaxNo}` : ''}</span>
              </div>
              <div className="lxx-kv">
                <span className="lxx-k">Địa chỉ giao xe</span>
                {editing ? (
                  <input className="lxx-edit-input" value={editHdr.deliveryAddress} onChange={e => setEditHdr(p => ({ ...p, deliveryAddress: e.target.value }))} placeholder="Nhập địa chỉ giao xe..." />
                ) : (
                  <span className="lxx-v">{d.deliveryAddress || '—'}</span>
                )}
              </div>
              <div className="lxx-kv-row" style={{ borderTop: '1px solid #f1f5f9', paddingTop: 6, marginTop: 2 }}>
                <span className="lxx-k">Tổng số xe & Giá trị</span>
                <span className="lxx-v" style={{ color: '#1d4ed8' }}>{details.length} xe · {fmtMoney(totalValue)}</span>
              </div>
            </div>

            {/* Card 2: Đơn vị vận chuyển */}
            <div className="lxx-card">
              <div className="lxx-card-head">
                <Truck size={15} style={{ color: '#059669' }} />
                <span>Đơn vị vận chuyển & Kho xuất</span>
              </div>
              <div className="lxx-kv">
                <span className="lxx-k">Tên ĐV vận chuyển</span>
                {editing ? (
                  <input className="lxx-edit-input" value={editHdr.transportCompanyName} onChange={e => setEditHdr(p => ({ ...p, transportCompanyName: e.target.value }))} placeholder="Tên công ty vận tải..." />
                ) : (
                  <span className="lxx-v">{d.transportCompanyName || '—'}</span>
                )}
              </div>
              <div className="lxx-kv">
                <span className="lxx-k">SĐT vận chuyển</span>
                {editing ? (
                  <input className="lxx-edit-input" value={editHdr.transportCompanyPhoneNo} onChange={e => setEditHdr(p => ({ ...p, transportCompanyPhoneNo: e.target.value }))} placeholder="Số điện thoại ĐVVC..." />
                ) : (
                  <span className="lxx-v mono">{d.transportCompanyPhoneNo || '—'}</span>
                )}
              </div>
              <div className="lxx-kv">
                <span className="lxx-k">Fax vận chuyển</span>
                {editing ? (
                  <input className="lxx-edit-input" value={editHdr.transportCompanyFaxNo} onChange={e => setEditHdr(p => ({ ...p, transportCompanyFaxNo: e.target.value }))} placeholder="Số fax ĐVVC..." />
                ) : (
                  <span className="lxx-v mono">{d.transportCompanyFaxNo || '—'}</span>
                )}
              </div>
              <div className="lxx-kv-row" style={{ borderTop: '1px solid #f1f5f9', paddingTop: 6, marginTop: 'auto' }}>
                <span className="lxx-k">Kho xuất chính</span>
                <span className="lxx-v mono">{primaryStorages}</span>
              </div>
            </div>

            {/* Card 3: Nhật ký Người thực hiện & Phê duyệt */}
            <div className="lxx-card">
              <div className="lxx-card-head">
                <ShieldCheck size={15} style={{ color: '#7c3aed' }} />
                <span>Nhật ký Người thực hiện & Phê duyệt</span>
              </div>
              <div className="lxx-audit-row">
                <div>
                  <div className="lxx-audit-role">Người tạo (Lập LXX)</div>
                  <div className="lxx-audit-actor">{d.createdBy || '—'}</div>
                </div>
                <div className="lxx-audit-time">{fmtDateTime(d.createdDate)}</div>
              </div>
              <div className="lxx-audit-row">
                <div>
                  <div className="lxx-audit-role">Duyệt cấp 1 (A1)</div>
                  <div className="lxx-audit-actor">{d.approvedBy1 || <span className="muted">Chưa duyệt</span>}</div>
                </div>
                <div className="lxx-audit-time">{d.approvedDate1 ? fmtDateTime(d.approvedDate1) : '—'}</div>
              </div>
              <div className="lxx-audit-row">
                <div>
                  <div className="lxx-audit-role">Duyệt cấp 2 (A2)</div>
                  <div className="lxx-audit-actor">{d.approvedBy2 || <span className="muted">Chưa duyệt</span>}</div>
                </div>
                <div className="lxx-audit-time">{d.approvedDate2 ? fmtDateTime(d.approvedDate2) : '—'}</div>
              </div>
              <div className="lxx-audit-row">
                <div>
                  <div className="lxx-audit-role">Cập nhật gần nhất</div>
                  <div className="lxx-audit-actor">{d.logLUBy || '—'}</div>
                </div>
                <div className="lxx-audit-time">{fmtDateTime(d.logLUDateTime)}</div>
              </div>
            </div>
          </div>

          {/* 3. Full Vehicle Detail Table */}
          <div className="section-h" style={{ marginTop: 4 }}>
            <span>Chi tiết danh sách xe xuất kho ({details.length} xe · Tổng {fmtMoney(totalValue)})</span>
            {editing && <span className="badge info">Đang ở chế độ chỉnh sửa trực tiếp</span>}
          </div>

          <div className="table-wrap">
            <table className="lxx-table">
              <thead>
                <tr>
                  <th className="center">#</th>
                  <th>Mã xe &amp; VIN</th>
                  <th>Dòng xe · Đặc tả · Màu</th>
                  <th>Số máy</th>
                  <th>Kho &amp; Vị trí</th>
                  <th>SO &amp; Bảo lãnh NH</th>
                  <th className="right">Giá &amp; % TT/BL</th>
                  <th>Xuất / Giao DK</th>
                  <th>Ghi chú</th>
                  <th>Xác nhận &amp; Người XN</th>
                </tr>
              </thead>
              <tbody>
                {details.length === 0 && (
                  <tr><td colSpan={10} className="center muted" style={{ padding: 18 }}>Chưa có xe trong lệnh xuất.</td></tr>
                )}
                {details.map((x, i) => {
                  const vinColor = getPropCI(x, 'VIN_Color_VN_Combined') || getPropCI(x, 'colorCode') || '—'
                  const engineNo = getPropCI(x, 'CVEngineNo') || '—'
                  const location = getPropCI(x, 'CVLocation') || ''
                  const soCode = getPropCI(x, 'OSOSOCode') || '—'
                  const bankCode = getPropCI(x, 'BankCode') || ''
                  const grtNo = getPropCI(x, 'PMGBankGuaranteeNo') || ''
                  const specDesc = getPropCI(x, 'SpecDescription') || getPropCI(x, 'AC_SpecDescription') || ''
                  const lineEdit = editLines[i]
                  const lineSt = String(x.confirmStatus || '').toUpperCase()
                  const canConfirmLine = !editing && st === 'A2' && lineSt !== 'F'

                  return (
                    <tr key={x.id || x.carId || i}>
                      <td className="center">{i + 1}</td>
                      <td>
                        <div className="mono" style={{ fontWeight: 700, fontSize: 12 }}>{x.carId}</div>
                        <div className="mono muted" style={{ fontSize: 11.5 }}>{x.deliveryVIN || '—'}</div>
                      </td>
                      <td>
                        <div style={{ fontWeight: 600, fontSize: 12.5 }}>{x.modelCode || '—'}{specDesc ? ` · ${specDesc}` : ''}</div>
                        <div className="muted" style={{ fontSize: 11.5 }}>Màu: {vinColor}</div>
                      </td>
                      <td className="mono" style={{ fontSize: 12 }}>{engineNo}</td>
                      <td>
                        {editing && lineEdit ? (
                          <input className="lxx-edit-input" style={{ width: 92 }} value={lineEdit.storageCode} onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, storageCode: e.target.value } : it))} />
                        ) : (
                          <>
                            <div className="mono" style={{ fontWeight: 600 }}>{x.storageCode || '—'}</div>
                            {location && <div className="muted" style={{ fontSize: 11.5 }}>{location}</div>}
                          </>
                        )}
                      </td>
                      <td>
                        <div className="mono" style={{ fontSize: 12 }}>{soCode}</div>
                        {grtNo ? (
                          <div className="muted" style={{ fontSize: 11.5 }}>{bankCode ? `${bankCode} · ` : ''}{grtNo}</div>
                        ) : (
                          <div className="muted" style={{ fontSize: 11.5 }}>Không bảo lãnh NH</div>
                        )}
                      </td>
                      <td className="right">
                        <div style={{ fontWeight: 700, fontSize: 12.5 }}>{fmtMoney(x.unitPriceActual)}</div>
                        <div className="muted" style={{ fontSize: 11.5 }}>TT {Number(x.paymentPercent || 0)}% · BL {Number(x.guaranteePercent || 0)}%</div>
                      </td>
                      <td style={{ fontSize: 12 }}>
                        {editing && lineEdit ? (
                          <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                            <input type="date" className="lxx-edit-input" value={lineEdit.deliveryOutDate} onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryOutDate: e.target.value } : it))} title="Ngày xuất kho" />
                            <input type="date" className="lxx-edit-input" value={lineEdit.deliveryExpectedDate} onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryExpectedDate: e.target.value } : it))} title="Ngày giao dự kiến" />
                          </div>
                        ) : (
                          <>
                            <div>Xuất: <b>{fmtDate(x.deliveryOutDate)}</b></div>
                            <div className="muted">DK: {fmtDate(x.deliveryExpectedDate)}</div>
                            {x.deliveryEndDate && <div style={{ color: '#059669', fontWeight: 600 }}>Thực tế: {fmtDate(x.deliveryEndDate)}</div>}
                          </>
                        )}
                      </td>
                      <td style={{ maxWidth: 190, fontSize: 12 }}>
                        {editing && lineEdit ? (
                          <input className="lxx-edit-input" value={lineEdit.deliveryRemark} onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryRemark: e.target.value } : it))} placeholder="Ghi chú giao xe..." />
                        ) : (
                          <span>{x.deliveryRemark || '—'}</span>
                        )}
                      </td>
                      <td>
                        <div style={{ display: 'flex', flexDirection: 'column', gap: 4, alignItems: 'flex-start' }}>
                          <StatusBadge value={x.confirmStatus} />
                          {x.confirmBy && <span style={{ fontSize: 11.5, fontWeight: 600 }}>{x.confirmBy}</span>}
                          {x.confirmDate && <span className="muted" style={{ fontSize: 11 }}>{fmtDateTime(x.confirmDate)}</span>}
                          {canConfirmLine && (
                            <button
                              type="button"
                              className="btn success xs"
                              disabled={busy}
                              onClick={() => act(() => api.deliveryOrderConfirmDetail(no, x.id, { deliveryEndDate: new Date().toISOString(), confirmRemark: 'Xác nhận đã giao xe cho đại lý' }), `Đã xác nhận giao xe ${x.carId}`)}
                            >
                              Xác nhận đã giao
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </>
      )}
    </Modal>
  )
}
