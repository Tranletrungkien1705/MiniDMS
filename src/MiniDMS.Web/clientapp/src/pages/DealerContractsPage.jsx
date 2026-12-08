/**
 * DealerContractsPage.jsx — Quản lý Hợp đồng đại lý (Ct_DealerContract).
 * Hỗ trợ chọn đa xe từ kho, gán ngân hàng bảo lãnh, WorkflowStepper phê duyệt & in hợp đồng.
 */
import React, { useEffect, useState } from 'react'
import { api, downloadCsv, exportTableFile, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'

const emptyLine = () => ({
  carId: '', originNo: 'CKD', productionYear: String(new Date().getFullYear()),
  soCode: '', modelCode: '', specCode: '', colorCode: '', unitPrice: 620000000, remark: ''
})

export default function DealerContractsPage() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', DlrCtrStatus: '', Page: 1, PageSize: 15 })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [openNo, setOpenNo] = useState(null)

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

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Hợp đồng đại lý (Ct_DealerContract)</h2>
            <div className="muted">Đa dòng xe (chọn từ Kho xe / Model-Spec-Màu) · Gán ngân hàng MD · Duyệt ĐL → Duyệt HQ1 → Duyệt HQ2</div>
          </div>
          <div className="row">
            <button type="button" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }} onClick={() => exportList('xlsx')}>Xuất Excel (.xlsx)</button>
            <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => exportList('pdf')}>In / Tải PDF</button>
            <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/dealer-contracts/export', filter)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo hợp đồng ĐL</button>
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
          <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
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
                <tr key={r.dlrCtrNo || r.id} className="clickable" onClick={() => setOpenNo(r.dlrCtrNo)}>
                  <td className="mono"><b>{r.dlrCtrNo}</b></td>
                  <td><b>{r.dealerCode}</b></td>
                  <td><span className="pill">{r.dcpType || '—'}</span></td>
                  <td>{r.bankCodeMD || '—'}</td>
                  <td>{fmtDate(r.contractDate || r.createdDate)}</td>
                  <td><StatusBadge value={r.dlrCtrStatus} /></td>
                  <td><button className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenNo(r.dlrCtrNo) }}>Chi tiết / Duyệt</button></td>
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
        <ContractCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(created) => {
            setShowCreate(false)
            flash(true, `Đã tạo hợp đồng ${created?.dlrCtrNo || ''} thành công!`)
            load({ ...filter, Page: 1 })
          }}
        />
      )}

      {openNo && (
        <ContractDetailModal
          dlrCtrNo={openNo}
          onClose={() => setOpenNo(null)}
          onChanged={(text) => { if (text) flash(true, text); load(filter) }}
        />
      )}
    </div>
  )
}

function ContractCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({ dlrCtrNo: '', dealerCode: '', dcpType: 'TTBL', contractDate: todayIso(), remark: '' })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.contractSeq().then(r => { if (r?.dlrCtrNo) setForm(f => ({ ...f, dlrCtrNo: r.dlrCtrNo })) }).catch(() => {})
  }, [])

  const setLine = (i, patch) => setLines(prev => prev.map((l, idx) => idx === i ? { ...l, ...patch } : l))
  const totalAmt = lines.reduce((s, l) => s + (Number(l.unitPrice) || 0), 0)

  const save = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.dealerCode.trim()) return setErr('Vui lòng chọn Đại lý.')
    const valid = lines.filter(l => l.carId && l.originNo)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng xe có CarId & OriginNo (bấm nút Chọn nhiều xe từ kho).')
    setSaving(true)
    try {
      const res = await api.contractCreate({
        ...form,
        details: valid.map(l => ({
          carId: l.carId.trim(),
          originNo: l.originNo.trim(),
          productionYear: l.productionYear || undefined,
          soCode: l.soCode || undefined,
          modelCode: l.modelCode || undefined,
          specCode: l.specCode || undefined,
          colorCode: l.colorCode || undefined,
          unitPrice: Number(l.unitPrice) || 0,
          remark: l.remark || undefined
        }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title="Tạo mới Hợp đồng đại lý (Ct_DealerContract)"
      size="xl"
      onClose={onClose}
      footer={
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>Số xe: <b>{lines.length}</b> · Tổng giá trị: <b>{fmtMoney(totalAmt)}</b></span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="ct-create-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Hợp đồng'}</button>
        </>
      }
    >
      <form id="ct-create-form" onSubmit={save}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div>
            <label>Số hợp đồng (DlrCtrNo)</label>
            <input value={form.dlrCtrNo} onChange={e => setForm({ ...form, dlrCtrNo: e.target.value })} />
          </div>
          <PickerField label="Đại lý" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })} />
          <div>
            <label>Loại hình thanh toán (DCPType)</label>
            <select value={form.dcpType} onChange={e => setForm({ ...form, dcpType: e.target.value })}>
              <option value="TTBL">TTBL — Đặt cọc + Bảo lãnh</option>
              <option value="BL">BL — Bảo lãnh ngân hàng</option>
              <option value="TTC">TTC — Thanh toán trực tiếp</option>
              <option value="100">100 — Thanh toán 100% (không BL)</option>
            </select>
          </div>
          <div>
            <label>Ngày hợp đồng</label>
            <input type="date" value={form.contractDate} onChange={e => setForm({ ...form, contractDate: e.target.value })} />
          </div>
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Ghi chú</label>
            <input value={form.remark} onChange={e => setForm({ ...form, remark: e.target.value })} placeholder="Ghi chú hợp đồng..." />
          </div>
        </div>

        <div className="section-h">
          <span>Danh sách xe theo hợp đồng ({lines.length} dòng)</span>
          <div className="row">
            <button type="button" className="btn sm" onClick={() => setPicker({ multiCar: true })}>+ Chọn nhiều xe từ Kho (Car_Car)</button>
            <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng trống</button>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th><th>CarId *</th><th>Xuất xứ *</th><th>Model</th><th>Spec</th><th>Màu</th><th>Năm SX</th><th>Đơn giá</th><th></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input style={{ width: 130 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} placeholder="CarId" />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'car' })}>…</button>
                    </div>
                  </td>
                  <td><input style={{ width: 70 }} value={l.originNo} onChange={e => setLine(idx, { originNo: e.target.value })} /></td>
                  <td><input style={{ width: 95 }} value={l.modelCode} onChange={e => setLine(idx, { modelCode: e.target.value })} /></td>
                  <td><input style={{ width: 115 }} value={l.specCode} onChange={e => setLine(idx, { specCode: e.target.value })} /></td>
                  <td><input style={{ width: 85 }} value={l.colorCode} onChange={e => setLine(idx, { colorCode: e.target.value })} /></td>
                  <td><input style={{ width: 68 }} value={l.productionYear} onChange={e => setLine(idx, { productionYear: e.target.value })} /></td>
                  <td><input type="number" style={{ width: 130 }} value={l.unitPrice} onChange={e => setLine(idx, { unitPrice: e.target.value })} /></td>
                  <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>

      {picker && (
        <PopupPickerModal
          type={picker.multiCar ? 'car' : picker.type}
          multi={Boolean(picker.multiCar)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multiCar) {
              const newRows = sel.map(row => ({
                carId: getPropCI(row, 'carId') || '',
                originNo: getPropCI(row, 'originNo') || 'CKD',
                productionYear: String(getPropCI(row, 'productionYear') || new Date().getFullYear()),
                soCode: getPropCI(row, 'soCode') || '',
                modelCode: getPropCI(row, 'modelCode') || '',
                specCode: getPropCI(row, 'specCode') || '',
                colorCode: getPropCI(row, 'colorCode') || '',
                unitPrice: Number(getPropCI(row, 'unitPriceActual') || getPropCI(row, 'unitPriceInit') || 620000000),
                remark: ''
              }))
              setLines(prev => {
                const kept = prev.filter(x => x.carId)
                return [...kept, ...newRows]
              })
            } else {
              setLine(picker.rowIdx, {
                carId: getPropCI(sel, 'carId') || '',
                modelCode: getPropCI(sel, 'modelCode') || '',
                specCode: getPropCI(sel, 'specCode') || '',
                colorCode: getPropCI(sel, 'colorCode') || '',
                unitPrice: Number(getPropCI(sel, 'unitPriceActual') || 620000000)
              })
            }
          }}
        />
      )}
    </Modal>
  )
}

function ContractDetailModal({ dlrCtrNo, onClose, onChanged }) {
  const [c, setC] = useState(null)
  const [bankCode, setBankCode] = useState('')
  const [bankName, setBankName] = useState('')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)

  const load = async () => {
    try {
      const data = await api.contractGet(dlrCtrNo)
      setC(data)
      setBankCode(data.bankCodeMD || '')
      setBankName(data.bankNameMD || '')
    } catch (e) { setMsg({ ok: false, text: e.message }) }
  }
  useEffect(() => { load() }, [dlrCtrNo])

  const act = async (fn, text) => {
    setBusy(true); setMsg(null)
    try { await fn(); setMsg({ ok: true, text }); await load(); onChanged(text) }
    catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const htcSt = (c?.htcSignStatus || '').toUpperCase()
  const dlrSt = (c?.dlrSignStatus || '').toUpperCase()
  const ctrSt = (c?.dlrCtrStatus || '').toUpperCase()
  const stepIdx = (ctrSt === 'S' || htcSt === 'A2') ? 3 : htcSt === 'A1' ? 2 : dlrSt === 'A' ? 1 : 0

  return (
    <Modal title={`Chi tiết Hợp đồng đại lý: ${dlrCtrNo}`} size="xl" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!c ? <div className="muted">Đang tải...</div> : (
        <>
          <WorkflowStepper steps={['Chờ ký ĐL (P)', 'ĐL đã ký (A)', 'HTC Duyệt C1 (A1)', 'Hoàn tất (A2/S)']} currentIdx={stepIdx} />
          <div className="dl">
            <div className="dl-item"><span className="k">Số HĐ</span><span className="v mono">{c.dlrCtrNo}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={c.dlrCtrStatus} /></span></div>
            <div className="dl-item"><span className="k">Đại lý</span><span className="v">{c.dealerCode}</span></div>
            <div className="dl-item"><span className="k">Ngân hàng MD</span><span className="v">{c.bankCodeMD || 'Chưa gán'} {c.bankNameMD ? `· ${c.bankNameMD}` : ''}</span></div>
            <div className="dl-item"><span className="k">Ngày HĐ</span><span className="v">{fmtDate(c.contractDate)}</span></div>
          </div>

          <div className="card" style={{ padding: 12, background: '#f8fafc' }}>
            <div className="row" style={{ alignItems: 'flex-end' }}>
              <div style={{ flex: 1 }}>
                <PickerField label="Gán Ngân hàng MD" type="bank" value={bankCode} onChange={setBankCode}
                  onPickRow={r => setBankName(getPropCI(r, 'bankName') || '')} />
              </div>
              <button className="btn ghost sm" disabled={busy || !bankCode}
                onClick={() => act(() => api.contractBank(dlrCtrNo, { bankCodeMD: bankCode, bankNameMD: bankName }), `Đã gán ngân hàng ${bankCode}`)}>
                Cập nhật NH
              </button>
            </div>
          </div>

          <div className="section-h">Chi tiết xe ({(c.details || []).length} xe)</div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>CarId</th><th>Xuất xứ</th><th>Model</th><th>Spec</th><th>Màu</th><th className="right">Đơn giá</th></tr></thead>
              <tbody>
                {(c.details || []).map((d, i) => (
                  <tr key={i}>
                    <td className="mono">{d.carId}</td><td>{d.originNo}</td><td>{d.modelCode}</td>
                    <td>{d.specCode}</td><td>{d.colorCode}</td><td className="right mono">{fmtMoney(d.unitPrice)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="row no-print" style={{ marginTop: 14, flexWrap: 'wrap' }}>
            <button type="button" className="btn ghost sm" onClick={() => window.print()}>
              <Icon name="printer" size={14} /> In hợp đồng
            </button>
            <button className="btn success sm" disabled={busy}
              onClick={() => act(() => api.contractApproveDl(dlrCtrNo, { fileName: `${dlrCtrNo}_DL.pdf`, remark: 'Duyệt ĐL qua UI' }), 'Đã duyệt Đại lý!')}>
              Duyệt ĐL
            </button>
            <button className="btn success sm" disabled={busy}
              onClick={() => act(() => api.contractApprove1Hq(dlrCtrNo, 'Duyệt HQ1 qua UI'), 'Đã duyệt HQ cấp 1!')}>
              Duyệt HQ 1
            </button>
            <button className="btn success sm" disabled={busy}
              onClick={() => act(() => api.contractApprove2Hq(dlrCtrNo, { fileName: `${dlrCtrNo}_HQ.pdf`, remark: 'Duyệt HQ2 qua UI' }), 'Đã duyệt HQ cấp 2!')}>
              Duyệt HQ 2
            </button>
            <button className="btn warning sm" disabled={busy}
              onClick={() => act(() => api.contractRejectHq(dlrCtrNo, 'Từ chối qua UI'), 'Đã từ chối HQ')}>
              Từ chối HQ
            </button>
            <button className="btn danger sm" disabled={busy} style={{ marginLeft: 'auto' }}
              onClick={async () => { await act(() => api.contractDelete(dlrCtrNo), `Đã xóa HĐ ${dlrCtrNo}`); onClose() }}>
              Xóa HĐ
            </button>
          </div>
        </>
      )}
    </Modal>
  )
}
