import React, { useEffect, useState } from 'react'
import { addDaysIso, api, exportTableFile, fmtMoney, todayIso } from '../api'
import { useRowDetail, Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function SystemMasterMultiLinePage() {
  const [tab, setTab] = useState('pmterm')
  return (
    <div>
      <div className="tabs">
        <button className={`tab-btn ${tab === 'pmterm' ? 'active' : ''}`} onClick={() => setTab('pmterm')}>Điều khoản thanh toán</button>
        <button className={`tab-btn ${tab === 'transpfee' ? 'active' : ''}`} onClick={() => setTab('transpfee')}>Biểu phí vận chuyển</button>
        <button className={`tab-btn ${tab === 'sysgroup' ? 'active' : ''}`} onClick={() => setTab('sysgroup')}>Nhóm phân quyền</button>
        <button className={`tab-btn ${tab === 'sysuser' ? 'active' : ''}`} onClick={() => setTab('sysuser')}>Người dùng hệ thống</button>
      </div>
      {tab === 'pmterm' && <PaymentTermTab />}
      {tab === 'transpfee' && <TranspFeeTab />}
      {tab === 'sysgroup' && <SysGroupTab />}
      {tab === 'sysuser' && <SysUserTab />}
    </div>
  )
}

function PaymentTermTab() {
  const [rowProps, detailModal] = useRowDetail()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.paymentTerms(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportPt = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Điều khoản thanh toán',
        sheetName: 'Mst_PaymentTerm',
        fileName: `MiniDMS_PaymentTerm.${fmt}`,
        columns: ['Mã ĐKTT', 'Hiệu lực từ', 'Hiệu lực đến', '% Đặt cọc', '% Bảo lãnh', 'Ngày BL'],
        rows: rows.map(r => [r.pmTermNo, r.effectiveDateFrom || '', r.effectiveDateTo || '', `${r.depositPercent ?? 0}%`, `${r.guaranteePercent ?? 0}%`, r.guaranteeDays ?? 0])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Điều khoản thanh toán',
    onExportExcel: () => exportPt('xlsx'),
    onExportPdf: () => exportPt('pdf'),
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Điều khoản thanh toán theo Dòng xe &amp; Đại lý</h2></div>
        <div className="row">
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo điều khoản TT</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã ĐKTT</th><th>Hiệu lực từ</th><th>Hiệu lực đến</th><th className="right">% Đặt cọc</th><th className="right">% Bảo lãnh</th><th className="right">Ngày BL</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có điều khoản thanh toán.</td></tr>}
            {rows.map(r => (
              <tr key={r.pmTermNo} {...rowProps(r)}>
                <td className="mono"><b>{r.pmTermNo}</b></td>
                <td>{r.effectiveDateFrom}</td><td>{r.effectiveDateTo}</td>
                <td className="right">{r.depositPercent}%</td><td className="right">{r.guaranteePercent}%</td><td className="right">{r.guaranteeDays}</td>
                <td><button className="btn danger xs" onClick={async () => { try { await api.paymentTermDelete(r.pmTermNo); flash(true, `Đã xóa ${r.pmTermNo}`); load(filter) } catch (e) { flash(false, e.message) } }}>Xóa</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <PaymentTermCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo ĐKTT ${res?.pmTermNo || ''}`); load(filter) }} />}
      {detailModal}
    </div>
  )
}

function PaymentTermCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    pmTermNo: `PT-${Date.now().toString().slice(-6)}`,
    effectiveDateFrom: todayIso(), effectiveDateTo: addDaysIso(180),
    depositPercent: 15, guaranteePercent: 85, guaranteeDays: 30,
    depositDutyEndDays: 7, guaranteeEndDays: 30, depositDealDateDays: 5, dutyCompletePercent: 100
  })
  const [details, setDetails] = useState([{ modelCode: '', specCode: '', flagDepositPmt: '1' }])
  const [dealers, setDealers] = useState([{ dealerCode: '', mD_DealerName: '' }])
  const [picker, setPicker] = useState(null)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    const vd = details.filter(d => d.modelCode && d.specCode)
    const vdl = dealers.filter(d => d.dealerCode)
    if (vd.length === 0 || vdl.length === 0) return setErr('Bắt buộc có ít nhất 1 dòng Model/Spec và 1 Đại lý (chuẩn rule Biz).')
    setSaving(true)
    try {
      const res = await api.paymentTermCreate({
        ...form,
        depositPercent: Number(form.depositPercent), guaranteePercent: Number(form.guaranteePercent),
        guaranteeDays: Number(form.guaranteeDays), depositDutyEndDays: Number(form.depositDutyEndDays),
        guaranteeEndDays: Number(form.guaranteeEndDays), depositDealDateDays: Number(form.depositDealDateDays),
        dutyCompletePercent: Number(form.dutyCompletePercent),
        details: vd, dealers: vdl
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Điều khoản thanh toán (Đa dòng Model/Spec + Đại lý)" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="pt-form" className="btn" disabled={saving}>Lưu ĐKTT</button></>}>
      <form id="pt-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã ĐKTT *</label><input required value={form.pmTermNo} onChange={e => setForm({ ...form, pmTermNo: e.target.value })} /></div>
          <div><label>Hiệu lực từ *</label><input type="date" required value={form.effectiveDateFrom} onChange={e => setForm({ ...form, effectiveDateFrom: e.target.value })} /></div>
          <div><label>Hiệu lực đến *</label><input type="date" required value={form.effectiveDateTo} onChange={e => setForm({ ...form, effectiveDateTo: e.target.value })} /></div>
          <div><label>% Đặt cọc</label><input type="number" value={form.depositPercent} onChange={e => setForm({ ...form, depositPercent: e.target.value })} /></div>
          <div><label>% Bảo lãnh</label><input type="number" value={form.guaranteePercent} onChange={e => setForm({ ...form, guaranteePercent: e.target.value })} /></div>
          <div><label>Số ngày BL</label><input type="number" value={form.guaranteeDays} onChange={e => setForm({ ...form, guaranteeDays: e.target.value })} /></div>
        </div>
        <div className="section-h">
          <span>1. Dòng xe áp dụng ({details.length})</span>
          <button type="button" className="btn ghost xs" onClick={() => setDetails([...details, { modelCode: '', specCode: '', flagDepositPmt: '1' }])}>+ Thêm Spec</button>
        </div>
        <div className="table-wrap" style={{ marginBottom: 12 }}>
          <table>
            <thead><tr><th>Model *</th><th>Spec *</th><th>Cọc?</th><th></th></tr></thead>
            <tbody>
              {details.map((d, i) => (
                <tr key={i}>
                  <td><input value={d.modelCode} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, modelCode: e.target.value } : x))} /></td>
                  <td>
                    <div className="picker-box">
                      <input value={d.specCode} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, specCode: e.target.value } : x))} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ kind: 'spec', idx: i })}>…</button>
                    </div>
                  </td>
                  <td><select value={d.flagDepositPmt} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, flagDepositPmt: e.target.value } : x))}><option value="1">Có (1)</option><option value="0">Không (0)</option></select></td>
                  <td>{details.length > 1 && <button type="button" className="btn danger xs" onClick={() => setDetails(details.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <div className="section-h">
          <span>2. Đại lý áp dụng ({dealers.length})</span>
          <button type="button" className="btn ghost xs" onClick={() => setDealers([...dealers, { dealerCode: '', mD_DealerName: '' }])}>+ Thêm Đại lý</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Mã Đại lý *</th><th>Tên đại lý</th><th></th></tr></thead>
            <tbody>
              {dealers.map((d, i) => (
                <tr key={i}>
                  <td>
                    <div className="picker-box">
                      <input value={d.dealerCode} onChange={e => setDealers(p => p.map((x, j) => j === i ? { ...x, dealerCode: e.target.value } : x))} />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ kind: 'dealer', idx: i })}>…</button>
                    </div>
                  </td>
                  <td><input value={d.mD_DealerName} onChange={e => setDealers(p => p.map((x, j) => j === i ? { ...x, mD_DealerName: e.target.value } : x))} /></td>
                  <td>{dealers.length > 1 && <button type="button" className="btn danger xs" onClick={() => setDealers(dealers.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker && (
        <PopupPickerModal type={picker.kind} onClose={() => setPicker(null)}
          onSelect={row => {
            if (picker.kind === 'spec') {
              setDetails(p => p.map((x, j) => j === picker.idx ? { ...x, specCode: getPropCI(row, 'specCode') || '', modelCode: getPropCI(row, 'modelCode') || x.modelCode } : x))
            } else {
              setDealers(p => p.map((x, j) => j === picker.idx ? { ...x, dealerCode: getPropCI(row, 'dealerCode') || '', mD_DealerName: getPropCI(row, 'dealerName') || '' } : x))
            }
          }} />
      )}
    </Modal>
  )
}

function TranspFeeTab() {
  const [rowProps, detailModal] = useRowDetail()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', FlagActive: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.transpFees(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportTf = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Biểu phí vận chuyển đa tuyến',
        sheetName: 'Mst_TranspFee',
        fileName: `MiniDMS_TranspFee.${fmt}`,
        columns: ['Mã phiên bản (TFVCode)', 'Ngày tạo', 'Số tuyến', 'Trạng thái'],
        rows: rows.map(r => [r.tfvCode, r.createdDate || '', (r.details || []).length, r.flagActive])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Biểu phí vận chuyển đa tuyến',
    onExportExcel: () => exportTf('xlsx'),
    onExportPdf: () => exportTf('pdf'),
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Biểu phí vận chuyển đa tuyến</h2><div className="muted">Kiểm tra trùng điểm đi-đến · Đa tuyến theo Tỉnh/Huyện/ĐVVC/Model</div></div>
        <div className="row">
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo biểu phí VC</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã phiên bản (TFVCode)</th><th>Ngày tạo</th><th>Số tuyến</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={5} className="center muted" style={{ padding: 18 }}>Chưa có biểu phí vận chuyển.</td></tr>}
            {rows.map(r => (
              <tr key={r.tfvCode} {...rowProps(r)}>
                <td className="mono"><b>{r.tfvCode}</b></td>
                <td>{r.createdDate || '—'}</td>
                <td>{(r.details || []).length}</td>
                <td><StatusBadge value={r.flagActive} /></td>
                <td><button className="btn danger xs" onClick={async () => { try { await api.transpFeeDelete(r.tfvCode); flash(true, `Đã xóa ${r.tfvCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Xóa</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <TranspFeeCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo biểu phí ${res?.tfvCode || ''}`); load(filter) }} />}
      {detailModal}
    </div>
  )
}

function TranspFeeCreateModal({ onClose, onSaved }) {
  const [tfvCode, setTfvCode] = useState(`TFV-${Date.now().toString().slice(-6)}`)
  const [details, setDetails] = useState([{ provinceCodeFrom: '01', districtCodeFrom: '001', provinceCodeTo: '79', districtCodeTo: '760', transporterCode: 'TR01', modelCode: 'ACCENT', valFee: 4500000, expectedDays: 3 }])
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const res = await api.transpFeeCreate({
        tfvCode, flagActive: '1',
        details: details.map(d => ({ ...d, valFee: Number(d.valFee), expectedDays: Number(d.expectedDays) }))
      })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Biểu phí vận chuyển đa tuyến" size="xl" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="tf-form" className="btn" disabled={saving}>Lưu biểu phí</button></>}>
      <form id="tf-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã biểu phí (TFVCode) *</label><input required value={tfvCode} onChange={e => setTfvCode(e.target.value)} /></div>
        </div>
        <div className="section-h">
          <span>Danh sách tuyến cước ({details.length} tuyến)</span>
          <button type="button" className="btn ghost xs" onClick={() => setDetails([...details, { provinceCodeFrom: '01', districtCodeFrom: '001', provinceCodeTo: '48', districtCodeTo: '490', transporterCode: 'TR01', modelCode: 'CRETA', valFee: 3200000, expectedDays: 2 }])}>+ Thêm tuyến</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Tỉnh đi</th><th>Huyện đi</th><th>Tỉnh đến</th><th>Huyện đến</th><th>ĐVVC</th><th>Model</th><th>Cước phí</th><th>Ngày DK</th><th></th></tr></thead>
            <tbody>
              {details.map((d, i) => (
                <tr key={i}>
                  <td><input style={{ width: 65 }} value={d.provinceCodeFrom} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, provinceCodeFrom: e.target.value } : x))} /></td>
                  <td><input style={{ width: 65 }} value={d.districtCodeFrom} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, districtCodeFrom: e.target.value } : x))} /></td>
                  <td><input style={{ width: 65 }} value={d.provinceCodeTo} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, provinceCodeTo: e.target.value } : x))} /></td>
                  <td><input style={{ width: 65 }} value={d.districtCodeTo} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, districtCodeTo: e.target.value } : x))} /></td>
                  <td><input style={{ width: 85 }} value={d.transporterCode} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, transporterCode: e.target.value } : x))} /></td>
                  <td><input style={{ width: 95 }} value={d.modelCode} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, modelCode: e.target.value } : x))} /></td>
                  <td><input type="number" style={{ width: 115 }} value={d.valFee} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, valFee: e.target.value } : x))} /></td>
                  <td><input type="number" style={{ width: 60 }} value={d.expectedDays} onChange={e => setDetails(p => p.map((x, j) => j === i ? { ...x, expectedDays: e.target.value } : x))} /></td>
                  <td>{details.length > 1 && <button type="button" className="btn danger xs" onClick={() => setDetails(details.filter((_, j) => j !== i))}>×</button>}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
    </Modal>
  )
}

function SysGroupTab() {
  const [rowProps, detailModal] = useRowDetail()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.sysGroups(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportGrp = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Nhóm phân quyền',
        sheetName: 'Sys_Group',
        fileName: `MiniDMS_SysGroup.${fmt}`,
        columns: ['Mã nhóm', 'Tên nhóm', 'Loại user', 'Trạng thái'],
        rows: rows.map(r => [r.groupCode, r.groupName, r.bizUserType || '', r.flagActive])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Nhóm phân quyền',
    onExportExcel: () => exportGrp('xlsx'),
    onExportPdf: () => exportGrp('pdf'),
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Nhóm phân quyền &amp; Thành viên</h2></div>
        <div className="row">
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo nhóm quyền</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã nhóm</th><th>Tên nhóm</th><th>Loại user</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.map(r => (
              <tr key={r.groupCode} {...rowProps(r)}>
                <td className="mono"><b>{r.groupCode}</b></td>
                <td>{r.groupName}</td>
                <td>{r.bizUserType || '—'}</td>
                <td><StatusBadge value={r.flagActive} /></td>
                <td><button className="btn danger xs" onClick={async () => { try { await api.sysGroupDelete(r.groupCode); flash(true, `Đã xóa ${r.groupCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Xóa</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <SysGroupCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo nhóm ${res?.groupCode || ''}`); load(filter) }} />}
      {detailModal}
    </div>
  )
}

function SysGroupCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({ groupCode: `GRP_${Date.now().toString().slice(-5)}`, groupName: '', bizUserType: 'MAIN.HQ', flagActive: '1' })
  const [accessCodes, setAccessCodes] = useState('MENU_SALES_ORDER, MENU_DEALER_CONTRACT, MENU_REPORTS')
  const [userCodes, setUserCodes] = useState('')
  const [picker, setPicker] = useState(false)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const accesses = accessCodes.split(',').map(s => s.trim()).filter(Boolean).map(objectCode => ({ objectCode, so_FlagActive: '1' }))
      const usersInGroup = userCodes.split(',').map(s => s.trim()).filter(Boolean).map(userCode => ({ userCode }))
      const res = await api.sysGroupCreate({ ...form, accesses, usersInGroup })
      onSaved(res)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Nhóm phân quyền" size="wide" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="grp-form" className="btn" disabled={saving}>Lưu nhóm</button></>}>
      <form id="grp-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã nhóm *</label><input required value={form.groupCode} onChange={e => setForm({ ...form, groupCode: e.target.value })} /></div>
          <div><label>Tên nhóm *</label><input required value={form.groupName} onChange={e => setForm({ ...form, groupName: e.target.value })} placeholder="Nhóm Kinh doanh HQ" /></div>
          <div><label>Loại BizUserType</label><input value={form.bizUserType} onChange={e => setForm({ ...form, bizUserType: e.target.value })} /></div>
        </div>
        <div style={{ marginBottom: 10 }}>
          <label>Danh sách mã chức năng phân quyền (phân tách bằng dấu phẩy)</label>
          <input style={{ width: '100%' }} value={accessCodes} onChange={e => setAccessCodes(e.target.value)} />
        </div>
        <div>
          <label>Thành viên trong nhóm (UserCode, phân tách phẩy)</label>
          <div className="picker-box">
            <input value={userCodes} onChange={e => setUserCodes(e.target.value)} placeholder="USER01, USER02..." />
            <button type="button" className="btn ghost sm" onClick={() => setPicker(true)}>Chọn User</button>
          </div>
        </div>
      </form>
      {picker && (
        <PopupPickerModal type="sysUser" multi onClose={() => setPicker(false)}
          onSelect={rows => {
            const codes = rows.map(r => getPropCI(r, 'userCode')).filter(Boolean)
            const cur = userCodes.split(',').map(s => s.trim()).filter(Boolean)
            setUserCodes([...new Set([...cur, ...codes])].join(', '))
          }} />
      )}
    </Modal>
  )
}

function SysUserTab() {
  const [rowProps, detailModal] = useRowDetail()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', Page: 1, PageSize: 15 })
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [pwdUser, setPwdUser] = useState(null)
  const [approveUser, setApproveUser] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = async (f = filter) => {
    try { const r = await api.sysUsers(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportUsr = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Quản lý Người dùng hệ thống',
        sheetName: 'Sys_User',
        fileName: `MiniDMS_SysUser.${fmt}`,
        columns: ['UserCode', 'Họ tên', 'Email', 'Đại lý', 'Zone', 'Partner', 'HQ', 'Trạng thái'],
        rows: rows.map(r => [r.userCode, r.userName, r.email || '', r.dealerCode || '', r.zoneCode || '', r.partnerCode || '', r.flagHQ || '0', r.flagActive])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Quản lý Người dùng hệ thống',
    onExportExcel: () => exportUsr('xlsx'),
    onExportPdf: () => exportUsr('pdf'),
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div><h2 className="card-title">Quản lý Người dùng hệ thống</h2></div>
        <div className="row">
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo người dùng</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>UserCode</th><th>Họ tên</th><th>Email</th><th>Đại lý</th><th>Zone / Partner</th><th>HQ</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.map(r => (
              <tr key={r.userCode} {...rowProps(r)}>
                <td className="mono"><b>{r.userCode}</b></td>
                <td>{r.userName}</td>
                <td>{r.email || '—'}</td>
                <td>{r.dealerCode || '—'}</td>
                <td>{[r.zoneCode, r.partnerCode].filter(Boolean).join(' / ') || '—'}</td>
                <td><StatusBadge value={r.flagHQ || '0'} /></td>
                <td><StatusBadge value={r.flagActive} /></td>
                <td>
                  <div className="row">
                    {r.flagActive === '0' && <button className="btn xs" onClick={() => setApproveUser(r)}>Duyệt</button>}
                    <button className="btn ghost xs" onClick={() => setPwdUser(r.userCode)}>Đổi MK</button>
                    <button className="btn danger xs" onClick={async () => { try { await api.sysUserDelete(r.userCode); flash(true, `Đã xóa ${r.userCode}`); load(filter) } catch (e) { flash(false, e.message) } }}>Xóa</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <SysUserCreateModal onClose={() => setShowCreate(false)} onSaved={res => { setShowCreate(false); flash(true, `Đã tạo user ${res?.userCode || ''}`); load(filter) }} />}
      {approveUser && <ApproveUserModal user={approveUser} onClose={() => setApproveUser(null)} onDone={() => { flash(true, `Đã duyệt ${approveUser.userCode}`); setApproveUser(null); load(filter) }} />}
      {pwdUser && <ChangePwdModal userCode={pwdUser} onClose={() => setPwdUser(null)} onDone={() => { setPwdUser(null); flash(true, `Đã đổi mật khẩu cho ${pwdUser}`) }} />}
      {detailModal}
    </div>
  )
}

function SysUserCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    userCode: `USR_${Date.now().toString().slice(-5)}`, userName: '', userPassword: '',
    email: '', dealerCode: '', bankCode: '', partnerCode: '', zoneCode: '', flagHQ: '0', flagActive: '1', bizUserType: 'MAIN.HQ'
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try { const res = await api.sysUserCreate(f); onSaved(res) }
    catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Người dùng hệ thống" size="wide" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="usr-form" className="btn" disabled={saving}>Lưu user</button></>}>
      <form id="usr-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>UserCode *</label><input required value={f.userCode} onChange={e => setF({ ...f, userCode: e.target.value })} /></div>
          <div><label>Họ tên *</label><input required value={f.userName} onChange={e => setF({ ...f, userName: e.target.value })} /></div>
          <div><label>Mật khẩu *</label><input type="password" required value={f.userPassword} onChange={e => setF({ ...f, userPassword: e.target.value })} /></div>
          <div><label>Email</label><input type="email" value={f.email} onChange={e => setF({ ...f, email: e.target.value })} /></div>
          <PickerField label="Đại lý" type="dealer" value={f.dealerCode} onChange={v => setF({ ...f, dealerCode: v })} />
          <PickerField label="Ngân hàng" type="bank" value={f.bankCode} onChange={v => setF({ ...f, bankCode: v })} />
          <div><label>PartnerCode</label><input value={f.partnerCode} onChange={e => setF({ ...f, partnerCode: e.target.value })} /></div>
          <div><label>ZoneCode</label><input value={f.zoneCode} onChange={e => setF({ ...f, zoneCode: e.target.value })} /></div>
          <div><label>FlagHQ</label><select value={f.flagHQ} onChange={e => setF({ ...f, flagHQ: e.target.value })}><option value="0">Đại lý (0)</option><option value="1">HTC HQ (1)</option></select></div>
        </div>
      </form>
    </Modal>
  )
}

const ROLE_LABELS = [['Dealer', 'Đại lý'], ['Dealer_Staff', 'Nhân viên đại lý'], ['Dealer_Manager', 'Quản lý đại lý'], ['Bank_User', 'Ngân hàng'], ['Sales', 'Kinh doanh'], ['Warehouse', 'Kho'],
  ['Accounting', 'Kế toán'], ['Finance', 'Tài chính'], ['HQ_Staff', 'Nhân viên hãng'], ['HQ_Manager', 'Quản lý hãng'], ['HQ_Admin', 'Quản trị hãng'], ['Admin', 'Quản trị hệ thống']]

function ApproveUserModal({ user, onClose, onDone }) {
  const [role, setRole] = useState('Dealer')
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault(); setErr('')
    try { await api.sysUserActivate(user.userCode, '1', role); onDone() }
    catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title={`Duyệt tài khoản: ${user.userName || user.userCode}`} onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="approve-form" className="btn">Duyệt</button></>}>
      <form id="approve-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <label htmlFor="approve-role">Vai trò *</label>
        <select id="approve-role" style={{ width: '100%' }} value={role} onChange={e => setRole(e.target.value)}>
          {ROLE_LABELS.map(([value, label]) => <option key={value} value={value}>{label}</option>)}
        </select>
      </form>
    </Modal>
  )
}

function ChangePwdModal({ userCode, onClose, onDone }) {
  const [newPassword, setNewPassword] = useState('')
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault(); setErr('')
    try { await api.sysUserChangePwd(userCode, { newPassword }); onDone() }
    catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title={`Đổi mật khẩu: ${userCode}`} onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="pwd-form" className="btn">Đổi mật khẩu</button></>}>
      <form id="pwd-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <label>Mật khẩu mới *</label>
        <input type="password" required style={{ width: '100%' }} value={newPassword} onChange={e => setNewPassword(e.target.value)} />
      </form>
    </Modal>
  )
}
