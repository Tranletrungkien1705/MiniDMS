/**
 * SalesOrdersPage.jsx — Quản lý Đơn đặt hàng đại lý (Ord_SalesOrderRoot).
 * Hỗ trợ tạo đơn đa dòng, Popup chọn Đại lý/Model/Spec/Màu, thanh tiến trình WorkflowStepper & in phiếu.
 */
import React, { useEffect, useState } from 'react'
import { api, downloadCsv, exportTableFile, fmtDate, fmtMoney, monthIso, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'

const emptyLine = () => ({
  modelCode: '', modelName: '', specCode: '', specDescription: '', colorCode: '', color_Int_Ext_VN: '',
  requestedQuantity: 1, unitPriceInit: 550000000, remark: ''
})

export default function SalesOrdersPage() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', SORStatus: '', SOType: '', Page: 1, PageSize: 15 })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [openCode, setOpenCode] = useState(null)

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
        title: 'Danh sách Đơn đặt hàng Đại lý (Ord_SalesOrderRoot)',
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

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Đơn đặt hàng đại lý (Ord_SalesOrderRoot)</h2>
            <div className="muted">Nghiệp vụ đặt hàng đa dòng · Kiểm tra Quota/Tồn ĐL/Giá · Duyệt C1 → C2 → Sinh Car_Car</div>
          </div>
          <div className="row">
            <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportList('xlsx')}>Xuất Excel (.xlsx)</button>
            <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportList('pdf')}>In / Tải PDF</button>
            <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/sales-orders/export', filter)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đơn đặt hàng</button>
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
              <option value="U">Ngoài KH (U)</option>
              <option value="P">Theo KH (P)</option>
            </select>
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.SORStatus} onChange={e => setFilter({ ...filter, SORStatus: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="P">Chờ duyệt (P)</option>
              <option value="A">Đã duyệt (A)</option>
              <option value="F">Hoàn tất (F)</option>
              <option value="C">Đã hủy (C)</option>
              <option value="R">Từ chối (R)</option>
            </select>
          </div>
          <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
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
                <tr key={r.sorCode || r.id} className="clickable" onClick={() => setOpenCode(r.sorCode)}>
                  <td className="mono"><b>{r.sorCode}</b></td>
                  <td><span className="pill">{r.soType}</span></td>
                  <td><b>{r.dealerCode}</b> {r.dealerName ? `· ${r.dealerName}` : ''}</td>
                  <td className="mono">{r.monthOrder || '—'}</td>
                  <td>{r.spCode || '—'}</td>
                  <td>{fmtDate(r.orderDate || r.createdDate)}</td>
                  <td className="right">{r.totalRequestedQuantity ?? r.details?.reduce((s, d) => s + (d.requestedQuantity || 0), 0) ?? '—'}</td>
                  <td><StatusBadge value={r.sorStatus} /></td>
                  <td>
                    <button className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenCode(r.sorCode) }}>Chi tiết / Duyệt</button>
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

      {showCreate && (
        <SalesOrderCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(created) => {
            setShowCreate(false)
            flash(true, `Đã tạo đơn đặt hàng ${created?.sorCode || ''} thành công!`)
            load({ ...filter, Page: 1 })
          }}
        />
      )}

      {openCode && (
        <SalesOrderDetailModal
          sorCode={openCode}
          onClose={() => setOpenCode(null)}
          onChanged={(text) => { if (text) flash(true, text); load(filter) }}
        />
      )}
    </div>
  )
}

function SalesOrderCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    sorCode: '', soType: 'U', dealerCode: '', dealerName: '', spCode: 'CSC',
    monthOrder: monthIso(), orderDate: todayIso(), areaCode: '', companyName: '',
    contactName: '', phoneNo: '', taxCode: '', companyAddress: ''
  })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null) // { rowIdx, type: 'model'|'spec'|'color' }
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const genSeq = async (soType = form.soType) => {
    try {
      const r = await api.salesOrderSeq(soType)
      if (r?.sorCode) setForm(f => ({ ...f, sorCode: r.sorCode }))
    } catch (e) {
      setErr(e?.message || 'Không lấy được số đơn hàng tự động.')
    }
  }
  useEffect(() => { genSeq('U') }, [])

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))
  const totalQty = lines.reduce((s, l) => s + (Number(l.requestedQuantity) || 0), 0)
  const totalAmt = lines.reduce((s, l) => s + (Number(l.requestedQuantity) || 0) * (Number(l.unitPriceInit) || 0), 0)

  const handleSubmit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.dealerCode.trim()) return setErr('Vui lòng chọn Đại lý.')
    const validLines = lines.filter(l => l.modelCode && l.specCode && l.colorCode && Number(l.requestedQuantity) > 0)
    if (validLines.length === 0) return setErr('Cần ít nhất 1 dòng chi tiết đầy đủ Model, Spec, Màu và SL > 0.')
    setSaving(true)
    try {
      const payload = {
        ...form,
        details: validLines.map(l => ({
          modelCode: l.modelCode.trim(),
          modelName: l.modelName || undefined,
          specCode: l.specCode.trim(),
          specDescription: l.specDescription || undefined,
          colorCode: l.colorCode.trim(),
          color_Int_Ext_VN: l.color_Int_Ext_VN || undefined,
          requestedQuantity: Number(l.requestedQuantity),
          unitPriceInit: Number(l.unitPriceInit) || 0,
          remark: l.remark || undefined
        }))
      }
      const res = await api.salesOrderCreate(payload)
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title="Tạo mới Đơn đặt hàng đại lý (Ord_SalesOrderRoot)"
      size="xl"
      onClose={onClose}
      footer={
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>
            Tổng SL: <b>{totalQty}</b> xe · Tổng giá trị dự kiến: <b>{fmtMoney(totalAmt)}</b>
          </span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="so-create-form" className="btn" disabled={saving}>
            {saving ? 'Đang lưu...' : 'Lưu Đơn đặt hàng'}
          </button>
        </>
      }
    >
      <form id="so-create-form" onSubmit={handleSubmit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div>
            <label>Số đơn hàng (SORCode)</label>
            <div className="picker-box">
              <input value={form.sorCode} onChange={e => setForm({ ...form, sorCode: e.target.value })} placeholder="Tự sinh hoặc nhập" />
              <button type="button" className="btn gray sm" onClick={() => genSeq(form.soType)}>Lấy số</button>
            </div>
          </div>
          <div>
            <label>Loại đơn hàng *</label>
            <select value={form.soType} onChange={e => { setForm({ ...form, soType: e.target.value }); genSeq(e.target.value) }}>
              <option value="U">Ngoài kế hoạch (U)</option>
              <option value="P">Theo kế hoạch (P)</option>
            </select>
          </div>
          <PickerField
            label="Đại lý đặt hàng"
            type="dealer"
            required
            value={form.dealerCode}
            onChange={v => setForm({ ...form, dealerCode: v })}
            onPickRow={row => setForm(f => ({
              ...f,
              dealerCode: getPropCI(row, 'dealerCode') || f.dealerCode,
              dealerName: getPropCI(row, 'dealerName') || f.dealerName,
              companyName: getPropCI(row, 'companyName') || getPropCI(row, 'dealerName') || f.companyName,
              phoneNo: getPropCI(row, 'phoneNo') || f.phoneNo,
              taxCode: getPropCI(row, 'taxCode') || f.taxCode,
              companyAddress: getPropCI(row, 'companyAddress') || f.companyAddress,
              areaCode: getPropCI(row, 'areaCode') || f.areaCode,
            }))}
          />
          <div>
            <label>Tên đại lý</label>
            <input value={form.dealerName} onChange={e => setForm({ ...form, dealerName: e.target.value })} />
          </div>
          <div>
            <label>Mã chính sách (SPCode)</label>
            <select value={form.spCode} onChange={e => setForm({ ...form, spCode: e.target.value })}>
              <option value="CSC">CSC — Chính sách chung</option>
              <option value="DLM">DLM — Đại lý mới</option>
              <option value="KCK">KCK — Không chiết khấu</option>
              <option value="CCK">CCK — Có chiết khấu</option>
              <option value="NG">NG — Ngoại giao</option>
            </select>
          </div>
          <div>
            <label>Tháng đặt (YYYY-MM)</label>
            <input value={form.monthOrder} onChange={e => setForm({ ...form, monthOrder: e.target.value })} placeholder="2026-12" />
          </div>
          <div>
            <label>Ngày đặt hàng</label>
            <input type="date" value={form.orderDate} onChange={e => setForm({ ...form, orderDate: e.target.value })} />
          </div>
          <div>
            <label>Người liên hệ / SĐT</label>
            <input value={form.contactName} onChange={e => setForm({ ...form, contactName: e.target.value })} placeholder="Nguyễn Văn A" />
          </div>
        </div>

        <div className="section-h">
          <span>Chi tiết dòng xe đặt hàng ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng xe</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 165 }}>Model *</th>
                <th style={{ minWidth: 195 }}>Spec *</th>
                <th style={{ minWidth: 160 }}>Màu *</th>
                <th style={{ width: 85 }}>SL *</th>
                <th style={{ width: 145 }}>Đơn giá dự kiến</th>
                <th className="right" style={{ width: 140 }}>Thành tiền</th>
                <th>Ghi chú</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.modelCode} onChange={e => setLine(idx, { modelCode: e.target.value })} placeholder="ModelCode" />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'model' })}>…</button>
                    </div>
                  </td>
                  <td>
                    <div className="picker-box">
                      <input value={l.specCode} onChange={e => setLine(idx, { specCode: e.target.value })} placeholder="SpecCode" />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'spec' })}>…</button>
                    </div>
                  </td>
                  <td>
                    <div className="picker-box">
                      <input value={l.colorCode} onChange={e => setLine(idx, { colorCode: e.target.value })} placeholder="ColorCode" />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'color' })}>…</button>
                    </div>
                  </td>
                  <td>
                    <input type="number" min="1" style={{ width: 75 }} value={l.requestedQuantity} onChange={e => setLine(idx, { requestedQuantity: e.target.value })} />
                  </td>
                  <td>
                    <input type="number" min="0" step="1000000" style={{ width: 135 }} value={l.unitPriceInit} onChange={e => setLine(idx, { unitPriceInit: e.target.value })} />
                  </td>
                  <td className="right mono"><b>{fmtMoney((Number(l.requestedQuantity) || 0) * (Number(l.unitPriceInit) || 0))}</b></td>
                  <td>
                    <input style={{ width: 120 }} value={l.remark} onChange={e => setLine(idx, { remark: e.target.value })} placeholder="Ghi chú..." />
                  </td>
                  <td className="center">
                    {lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>

      {picker && (
        <PopupPickerModal
          type={picker.type}
          onClose={() => setPicker(null)}
          onSelect={(row) => {
            if (picker.type === 'model') {
              setLine(picker.rowIdx, {
                modelCode: getPropCI(row, 'modelCode') || '',
                modelName: getPropCI(row, 'modelName') || ''
              })
            } else if (picker.type === 'spec') {
              setLine(picker.rowIdx, {
                specCode: getPropCI(row, 'specCode') || '',
                specDescription: getPropCI(row, 'specDescription') || '',
                modelCode: getPropCI(row, 'modelCode') || lines[picker.rowIdx].modelCode
              })
            } else if (picker.type === 'color') {
              setLine(picker.rowIdx, {
                colorCode: getPropCI(row, 'colorCode') || '',
                color_Int_Ext_VN: getPropCI(row, 'colorExtNameVN') || ''
              })
            }
          }}
        />
      )}
    </Modal>
  )
}

function SalesOrderDetailModal({ sorCode, onClose, onChanged }) {
  const [o, setO] = useState(null)
  const [apprLines, setApprLines] = useState([])
  const [quotaInfo, setQuotaInfo] = useState(null)
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const syncOrder = (data) => {
    if (!data) return
    setO(data)
    setApprLines((data.details || []).map(d => {
      const rem = Math.max(0, (d.requestedQuantity || 0) - (d.approved1QuantityTotal || 0))
      const isP = String(data.sorStatus || '').toUpperCase() === 'P'
      return {
        specCode: d.specCode,
        modelCode: d.modelCode,
        colorCode: d.colorCode,
        requestedQuantity: d.requestedQuantity,
        approved1QuantityTotal: d.approved1QuantityTotal || 0,
        approvedQuantity: isP ? (d.requestedQuantity || 1) : rem,
        approvedDate: todayIso(),
        unitPriceInit: d.unitPriceInit || 550000000,
        remark: d.remark || ''
      }
    }))
  }

  const load = async () => {
    try { syncOrder(await api.salesOrderGet(sorCode)) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
  }
  useEffect(() => { load() }, [sorCode])

  const checkQuota = async () => {
    setBusy(true); setMsg(null)
    try {
      const qRes = await api.salesOrderCheckQuota(sorCode)
      setQuotaInfo(qRes)
    } catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const act = async (fn, okText) => {
    setBusy(true); setMsg(null)
    try {
      const res = await fn()
      if (res && res.sorCode) syncOrder(res)
      else await load()
      setMsg({ ok: true, text: okText })
      onChanged(okText)
    } catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const st = (o?.sorStatus || '').toUpperCase()
  const stepIdx = st === 'F' ? 2 : (st === 'A' || st === 'A1' || st === 'A2') ? 1 : 0

  return (
    <Modal title={`Chi tiết Đơn đặt hàng: ${sorCode}`} size="xl" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!o ? <div className="muted">Đang tải chi tiết đơn hàng...</div> : (
        <>
          <WorkflowStepper steps={['Chờ duyệt (P)', 'Đã duyệt (A)', 'Hoàn tất (F)']} currentIdx={stepIdx} />
          <div className="dl">
            <div className="dl-item"><span className="k">Số đơn hàng</span><span className="v mono">{o.sorCode}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={o.sorStatus} /></span></div>
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{o.dealerCode} · {o.dealerName}</span></div>
            <div className="dl-item"><span className="k">Loại / Chính sách</span><span className="v">{o.soType} / {o.spCode}</span></div>
            <div className="dl-item"><span className="k">Tháng đặt / Ngày đặt</span><span className="v">{o.monthOrder} · {fmtDate(o.orderDate)}</span></div>
            <div className="dl-item"><span className="k">Người tạo</span><span className="v">{o.createdBy || '—'}</span></div>
          </div>

          <div className="section-h">Danh sách dòng xe ({apprLines.length} dòng — chỉnh SL duyệt / Đơn giá trước khi Duyệt)</div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Model</th><th>Spec</th><th>Màu</th>
                  <th className="right">SL yêu cầu</th>
                  <th style={{ width: 100 }}>SL duyệt</th>
                  <th style={{ width: 150 }}>Đơn giá</th>
                  <th className="right">Thành tiền duyệt</th>
                </tr>
              </thead>
              <tbody>
                {apprLines.map((l, i) => (
                  <tr key={i}>
                    <td className="mono">{l.modelCode}</td>
                    <td className="mono">{l.specCode}</td>
                    <td className="mono">{l.colorCode}</td>
                    <td className="right">{l.requestedQuantity}</td>
                    <td>
                      <input type="number" min="0" style={{ width: 85 }} value={l.approvedQuantity}
                        disabled={st !== 'P' && st !== 'A' && st !== 'A1'}
                        onChange={e => setApprLines(prev => prev.map((x, j) => j === i ? { ...x, approvedQuantity: Number(e.target.value) } : x))} />
                    </td>
                    <td>
                      <input type="number" min="0" step="1000000" style={{ width: 135 }} value={l.unitPriceInit}
                        disabled={st !== 'P' && st !== 'A' && st !== 'A1'}
                        onChange={e => setApprLines(prev => prev.map((x, j) => j === i ? { ...x, unitPriceInit: Number(e.target.value) } : x))} />
                    </td>
                    <td className="right mono"><b>{fmtMoney(l.approvedQuantity * l.unitPriceInit)}</b></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {quotaInfo && (
            <div className={`flash ${quotaInfo.allWithinLimits ? 'ok' : 'err'}`} style={{ flexDirection: 'column', alignItems: 'stretch' }}>
              <div>
                <b>Kiểm tra Quota · Tồn ĐL · Bảng giá ({quotaInfo.orderMonth})</b>:{' '}
                {quotaInfo.allWithinLimits ? 'Đạt toàn bộ điều kiện duyệt' : 'Có dòng vượt hạn mức Quota / Trần tồn kho'}
              </div>
              {(quotaInfo.lines || []).map((ln, idx) => (
                <div key={idx} className="muted" style={{ color: 'inherit', fontSize: 12 }}>
                  <span className="mono">{ln.modelCode} / {ln.specCode}</span>: {ln.note}
                </div>
              ))}
            </div>
          )}

          <div className="row no-print" style={{ marginTop: 14, flexWrap: 'wrap' }}>
            <button type="button" className="btn ghost sm" disabled={busy} onClick={checkQuota}>
              Kiểm tra Quota &amp; Giá
            </button>
            <button type="button" className="btn ghost sm" onClick={() => window.print()}>
              <Icon name="printer" size={14} /> In phiếu ĐH
            </button>
            {st === 'P' && (
              <button className="btn success sm" disabled={busy}
                onClick={() => act(() => api.salesOrderApprove1(sorCode, { details: apprLines }), `Đã duyệt cấp 1 đơn ${sorCode}!`)}>
                ✓ Duyệt cấp 1 (A)
              </button>
            )}
            {(st === 'A' || st === 'A1') && (
              <button className="btn success sm" disabled={busy}
                onClick={() => act(() => api.salesOrderApprove2(sorCode, { details: apprLines }), `Đã duyệt cấp 2 đơn ${sorCode}!`)}>
                ✓✓ Duyệt cấp 2 (A2)
              </button>
            )}
            {(st === 'A' || st === 'A2') && (
              <button className="btn sm" disabled={busy}
                onClick={() => act(() => api.salesOrderFinish(sorCode), `Đã hoàn tất đơn ${sorCode}!`)}>
                ★ Hoàn tất (F)
              </button>
            )}
            {(st === 'P' || st === 'A' || st === 'A1') && (
              <button className="btn warning sm" disabled={busy}
                onClick={() => act(() => api.salesOrderCancel1(sorCode), `Đã hủy cấp 1 đơn ${sorCode}`)}>
                Hủy cấp 1
              </button>
            )}
            {(st === 'A' || st === 'A2') && (
              <button className="btn warning sm" disabled={busy}
                onClick={() => act(() => api.salesOrderCancel2(sorCode), `Đã hủy cấp 2 đơn ${sorCode}`)}>
                Hủy cấp 2
              </button>
            )}
            {st === 'P' && (
              <button className="btn danger sm" disabled={busy} style={{ marginLeft: 'auto' }}
                onClick={async () => {
                  await act(() => api.salesOrderDelete(sorCode), `Đã xóa đơn ${sorCode}`)
                  onClose()
                }}>
                Xóa đơn
              </button>
            )}
          </div>
        </>
      )}
    </Modal>
  )
}
