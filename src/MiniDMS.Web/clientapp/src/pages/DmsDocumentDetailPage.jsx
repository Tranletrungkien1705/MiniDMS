/**
 * DmsDocumentDetailPage.jsx — Không gian chứng từ toàn trang 4 tab cho VinaCore DMS Pro.
 * Hỗ trợ đầy đủ tạo mới & xử lý nghiệp vụ cho 4 chứng từ lõi:
 *  - Đơn đặt hàng đại lý (/sales-orders/new, /sales-orders/:sorCode)
 *  - Hợp đồng đại lý (/dealer-contracts/new, /dealer-contracts/:dlrCtrNo)
 *  - Lệnh xuất xe LXX (/delivery-orders/new, /delivery-orders/:doNo)
 *  - Giao dịch bán lẻ / bàn giao xe (/deals/new, /deals/:dealNo)
 */
import React, { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import {
  AlertTriangle,
  ArrowLeft,
  Ban,
  Building2,
  Car,
  Check,
  CheckCircle2,
  ClipboardCheck,
  CreditCard,
  FileCheck2,
  FileText,
  Handshake,
  History,
  Landmark,
  Pencil,
  Plus,
  Printer,
  RefreshCw,
  Save,
  ShieldCheck,
  Trash2,
  Truck,
  UserCheck,
  Warehouse,
  X,
} from 'lucide-react'
import { api, fmtDate, fmtDateTime, fmtMoney, monthIso, todayIso } from '../api'
import { Flash, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { WorkflowStepper } from '../components/EnterprisePrimitives'
import { VinaAuditDiffDrawer, openVinaPdfPreview } from '../vinacore-ui'

function toDateInputVal(s) {
  if (!s) return ''
  const str = String(s)
  if (/^\d{4}-\d{2}-\d{2}/.test(str)) return str.slice(0, 10)
  const d = new Date(s)
  if (Number.isNaN(d.getTime())) return ''
  const pad = n => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

export default function DmsDocumentDetailPage({ kind, isNew = false }) {
  if (kind === 'sales-order') return <SalesOrderWorkspace isNew={isNew} />
  if (kind === 'dealer-contract') return <DealerContractWorkspace isNew={isNew} />
  if (kind === 'delivery-order') return <DeliveryOrderWorkspace isNew={isNew} />
  if (kind === 'deal') return <DealWorkspace isNew={isNew} />
  return null
}

/* ============================================================================
   1. ĐƠN ĐẶT HÀNG ĐẠI LÝ (Ord_SalesOrderRoot) — /sales-orders/new | :sorCode
   4 Tabs: 1. Đầu phiếu & Quota | 2. Chi tiết Dòng xe / Spec | 3. Phân bổ VIN / LXX | 4. Phê duyệt 2 cấp & Lịch sử
   ============================================================================ */
const emptySorLine = () => ({
  modelCode: '', modelName: '', specCode: '', specDescription: '', colorCode: '', color_Int_Ext_VN: '',
  requestedQuantity: 1, unitPriceInit: 550000000, remark: ''
})

function SalesOrderWorkspace({ isNew }) {
  const { sorCode: rawCode } = useParams()
  const sorCode = rawCode ? decodeURIComponent(rawCode) : ''
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState('header')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [loading, setLoading] = useState(!isNew)

  // Create state
  const [form, setForm] = useState({
    sorCode: '', soType: 'U', dealerCode: '', dealerName: '', spCode: 'CSC',
    monthOrder: monthIso(), orderDate: todayIso(), areaCode: '', companyName: '',
    contactName: '', phoneNo: '', taxCode: '', companyAddress: ''
  })
  const [lines, setLines] = useState([emptySorLine()])
  const [picker, setPicker] = useState(null)

  // Detail state
  const [o, setO] = useState(null)
  const [apprLines, setApprLines] = useState([])
  const [quotaInfo, setQuotaInfo] = useState(null)
  const [linkedCars, setLinkedCars] = useState([])
  const [linkedDos, setLinkedDos] = useState([])
  const [auditOpen, setAuditOpen] = useState(false)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const genSeq = useCallback(async (soType = 'U') => {
    try {
      const r = await api.salesOrderSeq(soType)
      if (r?.sorCode) setForm(f => ({ ...f, sorCode: r.sorCode }))
    } catch (e) {
      flash(false, e?.message || 'Không lấy được số đơn hàng tự động.')
    }
  }, [])

  const syncOrder = useCallback((data) => {
    if (!data) return
    setO(data)
    const statusUp = String(data.sorStatus || '').toUpperCase()
    setApprLines((data.details || []).map(d => {
      const rem = Math.max(0, (d.requestedQuantity || 0) - (d.approved1QuantityTotal || 0))
      const isP = statusUp === 'P'
      const isDone = statusUp === 'F' || statusUp === 'A2'
      return {
        specCode: d.specCode,
        modelCode: d.modelCode,
        colorCode: d.colorCode,
        requestedQuantity: d.requestedQuantity,
        approved1QuantityTotal: d.approved1QuantityTotal || 0,
        approvedQuantity: isP ? (d.requestedQuantity || 1) : (isDone ? (d.approved1QuantityTotal || d.requestedQuantity || 0) : rem),
        approvedDate: todayIso(),
        unitPriceInit: d.unitPriceInit || 550000000,
        remark: d.remark || ''
      }
    }))
  }, [])

  const loadDetail = useCallback(async () => {
    if (isNew || !sorCode) return
    setLoading(true)
    try {
      const data = await api.salesOrderGet(sorCode)
      syncOrder(data)
      const [carsRes, dosRes] = await Promise.allSettled([
        api.cars({ DealerCode: data.dealerCode || '', Page: 1, PageSize: 50 }),
        api.deliveryOrders({ DealerCode: data.dealerCode || '', Page: 1, PageSize: 20 }),
      ])
      if (carsRes.status === 'fulfilled') {
        const allCars = carsRes.value?.items || []
        const bySo = allCars.filter(c => String(c.soCode || '').includes(sorCode) || String(c.sorCode || '') === sorCode)
        setLinkedCars(bySo.length > 0 ? bySo : allCars.slice(0, 10))
      }
      if (dosRes.status === 'fulfilled') {
        setLinkedDos(dosRes.value?.items || [])
      }
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [isNew, sorCode, syncOrder])

  useEffect(() => {
    setActiveTab('header')
    setQuotaInfo(null)
    if (isNew) {
      setLoading(false)
      genSeq('U')
    } else {
      loadDetail()
    }
  }, [isNew, sorCode, genSeq, loadDetail])

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))

  const handleCreate = async (e) => {
    if (e) e.preventDefault()
    setMsg(null)
    if (!form.dealerCode.trim()) return flash(false, 'Vui lòng chọn Đại lý đặt hàng ở Tab 1.')
    const validLines = lines.filter(l => l.modelCode && l.specCode && l.colorCode && Number(l.requestedQuantity) > 0)
    if (validLines.length === 0) {
      setActiveTab('lines')
      return flash(false, 'Cần ít nhất 1 dòng chi tiết đầy đủ Model, Spec, Màu và SL > 0.')
    }
    setBusy(true)
    try {
      const res = await api.salesOrderCreate({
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
      })
      const createdCode = res?.sorCode || form.sorCode
      if (createdCode) {
        navigate(`/sales-orders/${encodeURIComponent(createdCode)}`, { replace: true })
      } else {
        navigate('/sales-orders')
      }
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setBusy(false)
    }
  }

  const checkQuota = async () => {
    if (!sorCode) return
    setBusy(true); setMsg(null)
    try {
      const qRes = await api.salesOrderCheckQuota(sorCode)
      setQuotaInfo(qRes)
      setActiveTab('header')
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const act = async (fn, okText, redirectAfter = false) => {
    setBusy(true); setMsg(null)
    try {
      const res = await fn()
      if (redirectAfter) {
        navigate('/sales-orders')
        return
      }
      if (res && res.sorCode) syncOrder(res)
      else await loadDetail()
      flash(true, okText)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const st = (o?.sorStatus || 'P').toUpperCase()
  const stepIdx = st === 'F' ? 2 : (st === 'A' || st === 'A1' || st === 'A2') ? 1 : 0
  const createTotalQty = lines.reduce((s, l) => s + (Number(l.requestedQuantity) || 0), 0)
  const createTotalAmt = lines.reduce((s, l) => s + (Number(l.requestedQuantity) || 0) * (Number(l.unitPriceInit) || 0), 0)
  const detailReqQty = apprLines.reduce((s, l) => s + (Number(l.requestedQuantity) || 0), 0)
  const detailApprQty = apprLines.reduce((s, l) => s + (Number(l.approvedQuantity) || 0), 0)
  const detailApprAmt = apprLines.reduce((s, l) => s + (Number(l.approvedQuantity) || 0) * (Number(l.unitPriceInit) || 0), 0)

  const tabs = [
    { id: 'header', label: '1. Đầu phiếu & Quota', icon: FileText },
    { id: 'lines', label: '2. Chi tiết Dòng xe / Spec', icon: Car, count: isNew ? lines.length : apprLines.length },
    { id: 'allocation', label: '3. Phân bổ VIN / LXX', icon: Truck, count: isNew ? 0 : linkedCars.length },
    { id: 'approval', label: '4. Phê duyệt 2 cấp & Lịch sử', icon: ShieldCheck },
  ]

  return (
    <div className="dms-doc-page" data-no-row-detail="true">
      {/* Header Workspace */}
      <div className="dms-doc-header">
        <div className="dms-doc-header-top">
          <div className="dms-doc-header-left">
            <button type="button" className="btn ghost sm" onClick={() => navigate('/sales-orders')}>
              <ArrowLeft size={15} /> Danh sách ĐH
            </button>
            <div className="dms-doc-title-wrap">
              <div className="dms-doc-title-row">
                <h1 className="dms-doc-title">
                  {isNew ? 'Tạo mới Đơn đặt hàng đại lý (SOR)' : `Đơn đặt hàng đại lý: ${sorCode}`}
                </h1>
                {!isNew && o && <StatusBadge value={o.sorStatus} />}
                {isNew && <span className="badge info">Lập mới (Nháp)</span>}
              </div>
              <div className="dms-doc-sub">
                <span>VinaCore DMS Pro · Nghiệp vụ đặt hàng nhiều dòng · Kiểm tra Quota · Duyệt 2 cấp</span>
                {!isNew && o?.dealerCode && (
                  <span className="pill">{o.dealerCode}{o.dealerName ? ` · ${o.dealerName}` : ''}</span>
                )}
              </div>
            </div>
          </div>

          <div className="dms-doc-actions no-print">
            {isNew ? (
              <>
                <button type="button" className="btn gray sm" onClick={() => navigate('/sales-orders')}>Hủy bỏ</button>
                <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Đơn đặt hàng'}
                </button>
              </>
            ) : (
              <>
                <button type="button" className="btn ghost sm" disabled={busy} onClick={checkQuota}>
                  <ClipboardCheck size={14} /> Kiểm tra Quota &amp; Giá
                </button>
                <button type="button" className="btn ghost sm" onClick={() => window.print()}>
                  <Printer size={14} /> In phiếu ĐH
                </button>
                {st === 'P' && (
                  <button type="button" className="btn success sm" disabled={busy}
                    onClick={() => act(() => api.salesOrderApprove1(sorCode, { details: apprLines }), `Đã duyệt cấp 1 đơn ${sorCode}!`)}>
                    <CheckCircle2 size={14} /> Duyệt cấp 1
                  </button>
                )}
                {(st === 'A' || st === 'A1') && (
                  <button type="button" className="btn success sm" disabled={busy}
                    onClick={() => act(() => api.salesOrderApprove2(sorCode, { details: apprLines }), `Đã duyệt cấp 2 đơn ${sorCode}!`)}>
                    <CheckCircle2 size={14} /> Duyệt cấp 2
                  </button>
                )}
                {(st === 'A' || st === 'A2') && (
                  <button type="button" className="btn sm" disabled={busy}
                    onClick={() => act(() => api.salesOrderFinish(sorCode), `Đã hoàn tất đơn ${sorCode}!`)}>
                    ★ Hoàn tất
                  </button>
                )}
              </>
            )}
          </div>
        </div>

        {/* KPI Strip */}
        <div className="dms-doc-kpi-strip">
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Số đơn hàng (SORCode)</div>
            <div className="dms-doc-kpi-v mono">{isNew ? (form.sorCode || 'Tự sinh') : (o?.sorCode || sorCode)}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Đại lý · Loại / Chính sách</div>
            <div className="dms-doc-kpi-v">
              {isNew ? `${form.dealerCode || 'Chưa chọn'} · ${form.soType}/${form.spCode}` : `${o?.dealerCode || '—'} · ${o?.soType || '—'}/${o?.spCode || '—'}`}
            </div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Tổng số lượng xe</div>
            <div className="dms-doc-kpi-v mono">
              {isNew ? `${createTotalQty} xe (${lines.length} dòng)` : `${detailReqQty} YC / ${detailApprQty} duyệt`}
            </div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Tổng giá trị dự kiến</div>
            <div className="dms-doc-kpi-v mono brand">
              {fmtMoney(isNew ? createTotalAmt : detailApprAmt)}
            </div>
          </div>
        </div>

        {!isNew && o && (
          <WorkflowStepper steps={['Nháp (P)', 'Đã duyệt (A1/A2)', 'Hoàn tất (F)']} currentIdx={stepIdx} />
        )}
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* 4 Tabs */}
      <div className="dms-doc-tabs" role="tablist" aria-label="Phân khu Đơn đặt hàng">
        {tabs.map(t => {
          const TabIcon = t.icon
          return (
            <button
              key={t.id}
              type="button"
              role="tab"
              aria-selected={activeTab === t.id}
              className={`dms-doc-tab ${activeTab === t.id ? 'active' : ''}`}
              onClick={() => setActiveTab(t.id)}
            >
              <TabIcon size={15} />
              <span>{t.label}</span>
              {t.count !== undefined && <span className="dms-doc-tab-badge">{t.count}</span>}
            </button>
          )
        })}
      </div>

      {loading ? (
        <div className="dms-doc-panel muted" style={{ padding: 28 }}>Đang tải hồ sơ Đơn đặt hàng {sorCode}...</div>
      ) : (
        <>
          {/* TAB 1: Đầu phiếu & Quota */}
          {activeTab === 'header' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <form onSubmit={handleCreate}>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Thông tin đầu phiếu Đơn đặt hàng</span>
                    <button type="button" className="btn ghost sm" onClick={() => setActiveTab('lines')}>
                      Tiếp theo: Chọn Dòng xe / Spec →
                    </button>
                  </div>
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
                      <label>Người liên hệ</label>
                      <input value={form.contactName} onChange={e => setForm({ ...form, contactName: e.target.value })} placeholder="Nguyễn Văn A" />
                    </div>
                    <div>
                      <label>Điện thoại</label>
                      <input value={form.phoneNo} onChange={e => setForm({ ...form, phoneNo: e.target.value })} placeholder="0901234567" />
                    </div>
                    <div>
                      <label>Mã số thuế</label>
                      <input value={form.taxCode} onChange={e => setForm({ ...form, taxCode: e.target.value })} />
                    </div>
                    <div style={{ gridColumn: '1 / -1' }}>
                      <label>Địa chỉ công ty đại lý</label>
                      <input value={form.companyAddress} onChange={e => setForm({ ...form, companyAddress: e.target.value })} />
                    </div>
                  </div>
                </form>
              ) : o ? (
                <>
                  <div className="lxx-info-grid">
                    <div className="lxx-card">
                      <div className="lxx-card-head"><FileText size={15} style={{ color: '#00703c' }} /><span>Thông tin Đơn đặt hàng</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Số đơn hàng</span><span className="lxx-v mono">{o.sorCode}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Loại đơn</span><span className="lxx-v">{o.soType === 'P' ? 'Theo kế hoạch (P)' : 'Ngoài kế hoạch (U)'}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Chính sách bán hàng</span><span className="lxx-v mono">{o.spCode || '—'}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Tháng đặt / Ngày đặt</span><span className="lxx-v">{o.monthOrder || '—'} · {fmtDate(o.orderDate || o.createdDate)}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Trạng thái</span><span><StatusBadge value={o.sorStatus} /></span></div>
                    </div>

                    <div className="lxx-card">
                      <div className="lxx-card-head"><Building2 size={15} style={{ color: '#2563eb' }} /><span>Đại lý &amp; Liên hệ</span></div>
                      <div className="lxx-kv"><span className="lxx-k">Đại lý</span><span className="lxx-v">{o.dealerCode}{o.dealerName ? ` · ${o.dealerName}` : ''}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Khu vực</span><span className="lxx-v mono">{o.areaCode || '—'}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Người liên hệ</span><span className="lxx-v">{o.contactName || '—'}</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">SĐT / MST</span><span className="lxx-v mono">{o.phoneNo || '—'}{o.taxCode ? ` · ${o.taxCode}` : ''}</span></div>
                      <div className="lxx-kv"><span className="lxx-k">Địa chỉ</span><span className="lxx-v">{o.companyAddress || '—'}</span></div>
                    </div>

                    <div className="lxx-card">
                      <div className="lxx-card-head"><ShieldCheck size={15} style={{ color: '#7c3aed' }} /><span>Kiểm soát Quota &amp; Tồn ĐL</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Số dòng Spec</span><span className="lxx-v">{apprLines.length} dòng</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">SL yêu cầu / SL duyệt</span><span className="lxx-v mono">{detailReqQty} / {detailApprQty} xe</span></div>
                      <div className="lxx-kv-row"><span className="lxx-k">Giá trị duyệt dự kiến</span><span className="lxx-v mono" style={{ color: 'var(--brand)' }}>{fmtMoney(detailApprAmt)}</span></div>
                      <div style={{ marginTop: 'auto', paddingTop: 8 }}>
                        <button type="button" className="btn ghost sm" style={{ width: '100%' }} disabled={busy} onClick={checkQuota}>
                          <RefreshCw size={14} /> Chạy kiểm tra Quota · Tồn ĐL · Giá
                        </button>
                      </div>
                    </div>
                  </div>

                  {quotaInfo && (
                    <div className={`flash ${quotaInfo.allWithinLimits ? 'ok' : 'err'}`} style={{ flexDirection: 'column', alignItems: 'stretch' }}>
                      <div>
                        <b>Kết quả kiểm tra Quota · Tồn ĐL · Bảng giá ({quotaInfo.orderMonth})</b>:{' '}
                        {quotaInfo.allWithinLimits ? 'Đạt toàn bộ điều kiện duyệt' : 'Có dòng vượt hạn mức Quota / Trần tồn kho'}
                      </div>
                      {(quotaInfo.lines || []).length > 0 && (
                        <div className="table-wrap" style={{ marginTop: 8 }}>
                          <table>
                            <thead>
                              <tr><th>Model</th><th>Spec</th><th>Ghi chú kiểm tra Quota / Tồn / Giá</th></tr>
                            </thead>
                            <tbody>
                              {quotaInfo.lines.map((ln, idx) => (
                                <tr key={idx}>
                                  <td className="mono"><b>{ln.modelCode}</b></td>
                                  <td className="mono">{ln.specCode}</td>
                                  <td>{ln.note}</td>
                                </tr>
                              ))}
                            </tbody>
                          </table>
                        </div>
                      )}
                    </div>
                  )}
                </>
              ) : (
                <div className="muted">Không tìm thấy đơn đặt hàng {sorCode}.</div>
              )}
            </div>
          )}

          {/* TAB 2: Chi tiết Dòng xe / Spec */}
          {activeTab === 'lines' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Chi tiết dòng xe đặt hàng ({lines.length} dòng · Tổng {createTotalQty} xe)</span>
                    <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptySorLine()])}>
                      <Plus size={14} /> Thêm dòng xe
                    </button>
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
                          <th style={{ width: 150 }}>Đơn giá dự kiến</th>
                          <th className="right" style={{ width: 145 }}>Thành tiền</th>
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
                              <input type="number" min="0" step="1000000" style={{ width: 138 }} value={l.unitPriceInit} onChange={e => setLine(idx, { unitPriceInit: e.target.value })} />
                            </td>
                            <td className="right mono"><b>{fmtMoney((Number(l.requestedQuantity) || 0) * (Number(l.unitPriceInit) || 0))}</b></td>
                            <td>
                              <input style={{ minWidth: 120 }} value={l.remark} onChange={e => setLine(idx, { remark: e.target.value })} placeholder="Ghi chú..." />
                            </td>
                            <td className="center">
                              {lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Danh sách dòng xe / Spec ({apprLines.length} dòng — chỉnh SL duyệt &amp; Đơn giá trước khi phê duyệt)</span>
                    <span className="pill">Tổng giá trị duyệt: <b>{fmtMoney(detailApprAmt)}</b></span>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr>
                          <th className="center">#</th>
                          <th>Model</th>
                          <th>Spec</th>
                          <th>Màu</th>
                          <th className="right">SL yêu cầu</th>
                          <th className="right">Đã duyệt C1</th>
                          <th style={{ width: 110 }}>SL duyệt kỳ này</th>
                          <th style={{ width: 155 }}>Đơn giá</th>
                          <th className="right">Thành tiền duyệt</th>
                          <th>Ghi chú</th>
                        </tr>
                      </thead>
                      <tbody>
                        {apprLines.length === 0 && (
                          <tr><td colSpan={10} className="center muted" style={{ padding: 20 }}>Chưa có dòng xe trong đơn hàng.</td></tr>
                        )}
                        {apprLines.map((l, i) => (
                          <tr key={i}>
                            <td className="center">{i + 1}</td>
                            <td className="mono"><b>{l.modelCode}</b></td>
                            <td className="mono">{l.specCode}</td>
                            <td className="mono">{l.colorCode}</td>
                            <td className="right mono">{l.requestedQuantity}</td>
                            <td className="right mono">{l.approved1QuantityTotal}</td>
                            <td>
                              <input
                                type="number"
                                min="0"
                                style={{ width: 88 }}
                                value={l.approvedQuantity}
                                disabled={st !== 'P' && st !== 'A' && st !== 'A1'}
                                onChange={e => setApprLines(prev => prev.map((x, j) => j === i ? { ...x, approvedQuantity: Number(e.target.value) } : x))}
                              />
                            </td>
                            <td>
                              <input
                                type="number"
                                min="0"
                                step="1000000"
                                style={{ width: 140 }}
                                value={l.unitPriceInit}
                                disabled={st !== 'P' && st !== 'A' && st !== 'A1'}
                                onChange={e => setApprLines(prev => prev.map((x, j) => j === i ? { ...x, unitPriceInit: Number(e.target.value) } : x))}
                              />
                            </td>
                            <td className="right mono"><b>{fmtMoney(l.approvedQuantity * l.unitPriceInit)}</b></td>
                            <td className="muted">{l.remark || '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 3: Phân bổ VIN / LXX */}
          {activeTab === 'allocation' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Sau khi lưu và duyệt cấp 2 Đơn đặt hàng, hệ thống sẽ tự động sinh mã xe phân bổ (Car_Car) để thực hiện Ghép số khung (MapVIN) và lập Lệnh xuất xe (LXX).
                </div>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Xe đã phân bổ / Ghép VIN theo đại lý ({linkedCars.length} xe)</span>
                    <div className="row">
                      <Link to="/vehicles" className="btn ghost sm">Mở Kho xe &amp; Ghép VIN</Link>
                      <Link to="/delivery-orders/new" className="btn sm">+ Lập Lệnh xuất xe (LXX)</Link>
                    </div>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã xe (CarId)</th>
                          <th>Số khung VIN</th>
                          <th>Model · Spec · Màu</th>
                          <th>Số SO</th>
                          <th>Trạng thái giao / LXX</th>
                          <th className="right">Đơn giá thực</th>
                        </tr>
                      </thead>
                      <tbody>
                        {linkedCars.length === 0 && (
                          <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có xe được phân bổ cho đơn hàng này.</td></tr>
                        )}
                        {linkedCars.map(c => {
                          const vinStr = typeof c.vin === 'object' ? (c.vin?.vin || '') : (c.vin || '')
                          return (
                            <tr key={c.carId}>
                              <td>
                                <Link className="dms-code-link" to={`/vehicles/${encodeURIComponent(c.carId)}`}>{c.carId}</Link>
                              </td>
                              <td className="mono">{vinStr || <span className="muted">Chưa ghép VIN</span>}</td>
                              <td><b>{c.modelCode}</b> · {c.specCode} · {c.colorCode}</td>
                              <td className="mono">{c.soCode || '—'}</td>
                              <td><StatusBadge value={c.deliveryStatus} /> <span className="pill">LXX={c.flagCarDeliveryOrder || '0'}</span></td>
                              <td className="right mono">{fmtMoney(c.unitPriceActual ?? c.unitPriceInit)}</td>
                            </tr>
                          )
                        })}
                      </tbody>
                    </table>
                  </div>

                  <div className="section-h">
                    <span>Lệnh xuất xe (LXX) liên quan của đại lý {o?.dealerCode || ''} ({linkedDos.length} phiếu)</span>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>Số LXX</th><th>Địa chỉ giao</th><th>ĐV vận chuyển</th><th>Ngày tạo</th><th>Trạng thái</th></tr>
                      </thead>
                      <tbody>
                        {linkedDos.length === 0 && (
                          <tr><td colSpan={5} className="center muted" style={{ padding: 16 }}>Chưa có lệnh xuất xe liên quan.</td></tr>
                        )}
                        {linkedDos.map(d => (
                          <tr key={d.deliveryOrderNo}>
                            <td>
                              <Link className="dms-code-link" to={`/delivery-orders/${encodeURIComponent(d.deliveryOrderNo)}`}>{d.deliveryOrderNo}</Link>
                            </td>
                            <td>{d.deliveryAddress || '—'}</td>
                            <td>{d.transportCompanyName || 'VinaCore Logistics'}</td>
                            <td>{fmtDate(d.createdDate)}</td>
                            <td><StatusBadge value={d.deliveryOrderStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 4: Phê duyệt 2 cấp & Lịch sử */}
          {activeTab === 'approval' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Đơn hàng mới tạo sẽ ở trạng thái <b>Nháp (P)</b>. Sau khi lưu, bạn có thể kiểm tra Quota và thực hiện quy trình Duyệt cấp 1 → Duyệt cấp 2 → Hoàn tất ngay tại đây.
                </div>
              ) : o ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Chuỗi phê duyệt 2 cấp &amp; Nhật ký thao tác</span>
                    <div className="row" style={{ gap: 8 }}>
                      <button type="button" className="btn ghost sm" onClick={() => setAuditOpen(true)}>
                        <History size={14} /> Xem đối chiếu trường (Audit Diff)
                      </button>
                      <Link to="/audit-trail" className="btn ghost sm" style={{ textDecoration: 'none' }}>
                        <ShieldCheck size={14} /> Thanh tra Audit Trail
                      </Link>
                    </div>
                  </div>
                  <div className="dms-timeline">
                    <div className="dms-timeline-item done">
                      <div className="row">
                        <span className="dms-timeline-dot"><Check size={14} /></span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Bước 1: Khởi tạo Đơn đặt hàng đại lý</div>
                          <div className="muted">Người tạo: <b>{o.createdBy || '—'}</b></div>
                        </div>
                      </div>
                      <div className="mono muted">{fmtDateTime(o.createdDate || o.orderDate)}</div>
                    </div>
                    <div className={`dms-timeline-item ${(st === 'A' || st === 'A1' || st === 'A2' || st === 'F') ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{(st === 'A' || st === 'A1' || st === 'A2' || st === 'F') ? <Check size={14} /> : '2'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Bước 2: Phê duyệt cấp 1 (Điều phối đơn hàng)</div>
                          <div className="muted">Trạng thái hiện tại: <StatusBadge value={o.sorStatus} /></div>
                        </div>
                      </div>
                      <div className="mono muted">{o.approvedDate1 ? fmtDateTime(o.approvedDate1) : 'Chờ phê duyệt'}</div>
                    </div>
                    <div className={`dms-timeline-item ${(st === 'A2' || st === 'F') ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{(st === 'A2' || st === 'F') ? <Check size={14} /> : '3'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Bước 3: Phê duyệt cấp 2 &amp; Hoàn tất sinh xe</div>
                          <div className="muted">Cập nhật gần nhất: <b>{o.logLUBy || o.createdBy || '—'}</b></div>
                        </div>
                      </div>
                      <div className="mono muted">{fmtDateTime(o.logLUDateTime || o.approvedDate2)}</div>
                    </div>
                  </div>

                  <div className="section-h"><span>Thao tác phê duyệt &amp; vòng đời chứng từ</span></div>
                  <div className="row no-print" style={{ flexWrap: 'wrap', gap: 10 }}>
                    <button type="button" className="btn ghost sm" disabled={busy} onClick={checkQuota}>
                      Kiểm tra Quota &amp; Giá
                    </button>
                    {st === 'P' && (
                      <button type="button" className="btn success sm" disabled={busy}
                        onClick={() => act(() => api.salesOrderApprove1(sorCode, { details: apprLines }), `Đã duyệt cấp 1 đơn ${sorCode}!`)}>
                        ✓ Duyệt cấp 1
                      </button>
                    )}
                    {(st === 'A' || st === 'A1') && (
                      <button type="button" className="btn success sm" disabled={busy}
                        onClick={() => act(() => api.salesOrderApprove2(sorCode, { details: apprLines }), `Đã duyệt cấp 2 đơn ${sorCode}!`)}>
                        ✓✓ Duyệt cấp 2
                      </button>
                    )}
                    {(st === 'A' || st === 'A2') && (
                      <button type="button" className="btn sm" disabled={busy}
                        onClick={() => act(() => api.salesOrderFinish(sorCode), `Đã hoàn tất đơn ${sorCode}!`)}>
                        ★ Hoàn tất
                      </button>
                    )}
                    {(st === 'P' || st === 'A' || st === 'A1') && (
                      <button type="button" className="btn warning sm" disabled={busy}
                        onClick={() => act(() => api.salesOrderCancel1(sorCode), `Đã hủy cấp 1 đơn ${sorCode}`)}>
                        Hủy cấp 1
                      </button>
                    )}
                    {(st === 'A' || st === 'A2') && (
                      <button type="button" className="btn warning sm" disabled={busy}
                        onClick={() => act(() => api.salesOrderCancel2(sorCode), `Đã hủy cấp 2 đơn ${sorCode}`)}>
                        Hủy cấp 2
                      </button>
                    )}
                    {st === 'P' && (
                      <button type="button" className="btn danger sm" disabled={busy} style={{ marginLeft: 'auto' }}
                        onClick={() => act(() => api.salesOrderDelete(sorCode), `Đã xóa đơn ${sorCode}`, true)}>
                        <Trash2 size={14} /> Xóa đơn
                      </button>
                    )}
                  </div>
                </>
              ) : null}
            </div>
          )}
        </>
      )}

      {isNew && (
        <div className="dms-sticky-bar no-print">
          <span className="muted">
            Tổng SL: <b>{createTotalQty}</b> xe · Tổng giá trị dự kiến: <b className="mono">{fmtMoney(createTotalAmt)}</b>
          </span>
          <div className="row">
            <button type="button" className="btn gray sm" onClick={() => navigate('/sales-orders')}>Hủy</button>
            <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Đơn đặt hàng'}
            </button>
          </div>
        </div>
      )}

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
      {!isNew && o && (
        <VinaAuditDiffDrawer
          open={auditOpen}
          onClose={() => setAuditOpen(false)}
          title={`Lịch sử thay đổi · ${o.sorCode || sorCode}`}
          subtitle={`Đơn đặt hàng đại lý ${o.dealerCode || ''} (${o.dealerName || 'Đại lý'})`}
          fieldLabels={{
            sorStatus: 'Trạng thái đơn hàng',
            approvedQtyTotal: 'Tổng SL đã duyệt',
            requestedQtyTotal: 'Tổng SL yêu cầu',
            dealerCode: 'Mã đại lý',
            spCode: 'Chính sách giá',
            approvedDate1: 'Ngày duyệt cấp 1',
            approvedDate2: 'Ngày duyệt cấp 2',
            lastUpdatedBy: 'Người cập nhật',
          }}
          entries={[
            ...(st === 'A2' || st === 'F' ? [{
              id: 'step-2',
              actionLabel: st === 'F' ? 'Hoàn tất đơn hàng' : 'Phê duyệt Cấp 2',
              actor: o.logLUBy || o.createdBy || 'Quản lý HQ',
              actorRole: 'HQ Approver (Cấp 2)',
              timestamp: o.logLUDateTime || o.approvedDate2 || o.createdDate,
              note: st === 'F' ? 'Hoàn tất đơn hàng & phân bổ xe cho đại lý.' : 'Đã xác nhận duyệt cấp 2.',
              before: { sorStatus: 'A1', approvedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st, approvedQtyTotal: detailApprQty, approvedDate2: o.approvedDate2 || o.logLUDateTime || '', lastUpdatedBy: o.logLUBy || 'HQ', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            ...(st === 'A' || st === 'A1' || st === 'A2' || st === 'F' ? [{
              id: 'step-1',
              actionLabel: 'Phê duyệt Cấp 1',
              actor: o.approvedBy1 || o.logLUBy || 'Điều phối đơn hàng',
              actorRole: 'Điều phối viên (Cấp 1)',
              timestamp: o.approvedDate1 || o.createdDate,
              note: 'Kiểm tra Quota và duyệt cấp 1.',
              before: { sorStatus: 'P', approvedQtyTotal: 0, requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st === 'A' ? 'A' : 'A1', approvedQtyTotal: detailApprQty, approvedDate1: o.approvedDate1 || '', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            {
              id: 'step-0',
              actionLabel: 'Khởi tạo Đơn đặt hàng',
              actor: o.createdBy || 'Đại lý',
              actorRole: 'Người lập phiếu',
              timestamp: o.createdDate || o.orderDate,
              note: `Tạo đơn ${o.sorCode || sorCode} (${o.soType === 'P' ? 'Theo kế hoạch' : 'Ngoài kế hoạch'})`,
              before: { sorStatus: 'Draft', requestedQtyTotal: 0 },
              after: { sorStatus: 'P', requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
            },
          ]}
        />
      )}
    </div>
  )
}

/* ============================================================================
   2. HỢP ĐỒNG ĐẠI LÝ (Ct_DealerContract) — /dealer-contracts/new | :dlrCtrNo
   4 Tabs: 1. Hợp đồng & Đại lý | 2. Danh mục Xe / VIN | 3. Ngân hàng & Bảo lãnh | 4. Hồ sơ E-Sign / Hủy HĐ
   ============================================================================ */
const emptyCtrLine = () => ({
  carId: '', originNo: 'CKD', productionYear: String(new Date().getFullYear()),
  soCode: '', modelCode: '', specCode: '', colorCode: '', unitPrice: 620000000, remark: ''
})

function DealerContractWorkspace({ isNew }) {
  const { dlrCtrNo: rawNo } = useParams()
  const dlrCtrNo = rawNo ? decodeURIComponent(rawNo) : ''
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState('contract')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [loading, setLoading] = useState(!isNew)

  // Create state
  const [form, setForm] = useState({ dlrCtrNo: '', dealerCode: '', dcpType: 'TTBL', contractDate: todayIso(), remark: '' })
  const [lines, setLines] = useState([emptyCtrLine()])
  const [picker, setPicker] = useState(null)

  // Detail state
  const [c, setC] = useState(null)
  const [bankCode, setBankCode] = useState('')
  const [bankName, setBankName] = useState('')
  const [guarantees, setGuarantees] = useState([])
  const [cancelRemark, setCancelRemark] = useState('')

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const loadDetail = useCallback(async () => {
    if (isNew || !dlrCtrNo) return
    setLoading(true)
    try {
      const data = await api.contractGet(dlrCtrNo)
      setC(data)
      setBankCode(data.bankCodeMD || '')
      setBankName(data.bankNameMD || '')
      const gRes = await api.guarantees({ DealerCode: data.dealerCode || '', Page: 1, PageSize: 20 }).catch(() => ({ items: [] }))
      setGuarantees(gRes?.items || [])
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [isNew, dlrCtrNo])

  useEffect(() => {
    setActiveTab('contract')
    if (isNew) {
      setLoading(false)
      api.contractSeq().then(r => { if (r?.dlrCtrNo) setForm(f => ({ ...f, dlrCtrNo: r.dlrCtrNo })) }).catch(() => {})
    } else {
      loadDetail()
    }
  }, [isNew, dlrCtrNo, loadDetail])

  const setLine = (i, patch) => setLines(prev => prev.map((l, idx) => idx === i ? { ...l, ...patch } : l))

  const handleCreate = async (e) => {
    if (e) e.preventDefault()
    setMsg(null)
    if (!form.dealerCode.trim()) return flash(false, 'Vui lòng chọn Đại lý ở Tab 1.')
    const valid = lines.filter(l => l.carId && l.originNo)
    if (valid.length === 0) {
      setActiveTab('vehicles')
      return flash(false, 'Cần ít nhất 1 dòng xe có CarId & Xuất xứ (bấm Chọn nhiều xe từ Kho).')
    }
    setBusy(true)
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
      const createdNo = res?.dlrCtrNo || form.dlrCtrNo
      if (createdNo) navigate(`/dealer-contracts/${encodeURIComponent(createdNo)}`, { replace: true })
      else navigate('/dealer-contracts')
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setBusy(false)
    }
  }

  const act = async (fn, text, redirectAfter = false) => {
    setBusy(true); setMsg(null)
    try {
      await fn()
      if (redirectAfter) {
        navigate('/dealer-contracts')
        return
      }
      flash(true, text)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const htcSt = (c?.htcSignStatus || '').toUpperCase()
  const dlrSt = (c?.dlrSignStatus || '').toUpperCase()
  const ctrSt = (c?.dlrCtrStatus || '').toUpperCase()
  const stepIdx = (ctrSt === 'S' || htcSt === 'A2') ? 3 : htcSt === 'A1' ? 2 : dlrSt === 'A' ? 1 : 0
  const details = c?.details || []
  const totalAmt = isNew
    ? lines.reduce((s, l) => s + (Number(l.unitPrice) || 0), 0)
    : details.reduce((s, l) => s + (Number(l.unitPrice) || 0), 0)

  const tabs = [
    { id: 'contract', label: '1. Hợp đồng & Đại lý', icon: ClipboardCheck },
    { id: 'vehicles', label: '2. Danh mục Xe / VIN', icon: Car, count: isNew ? lines.length : details.length },
    { id: 'bank', label: '3. Ngân hàng & Bảo lãnh', icon: Landmark, count: isNew ? 0 : guarantees.length },
    { id: 'esign', label: '4. Hồ sơ E-Sign / Hủy HĐ', icon: FileCheck2 },
  ]

  return (
    <div className="dms-doc-page" data-no-row-detail="true">
      <div className="dms-doc-header">
        <div className="dms-doc-header-top">
          <div className="dms-doc-header-left">
            <button type="button" className="btn ghost sm" onClick={() => navigate('/dealer-contracts')}>
              <ArrowLeft size={15} /> Danh sách HĐ
            </button>
            <div className="dms-doc-title-wrap">
              <div className="dms-doc-title-row">
                <h1 className="dms-doc-title">
                  {isNew ? 'Tạo mới Hợp đồng đại lý' : `Hợp đồng đại lý: ${dlrCtrNo}`}
                </h1>
                {!isNew && c && <StatusBadge value={c.dlrCtrStatus} />}
                {isNew && <span className="badge info">Chưa ký (NS)</span>}
              </div>
              <div className="dms-doc-sub">
                <span>VinaCore DMS Pro · Hợp đồng đa dòng xe · Ngân hàng bảo lãnh MD · Ký số 3 bước</span>
                {!isNew && c?.dealerCode && <span className="pill">{c.dealerCode}</span>}
              </div>
            </div>
          </div>

          <div className="dms-doc-actions no-print">
            {isNew ? (
              <>
                <button type="button" className="btn gray sm" onClick={() => navigate('/dealer-contracts')}>Hủy</button>
                <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Hợp đồng'}
                </button>
              </>
            ) : (
              <>
                <button type="button" className="btn ghost sm" onClick={() => window.print()}>
                  <Printer size={14} /> In hợp đồng
                </button>
                <button type="button" className="btn success sm" disabled={busy}
                  onClick={() => act(() => api.contractApproveDl(dlrCtrNo, { fileName: `${dlrCtrNo}_DL.pdf`, remark: 'Duyệt ĐL qua UI' }), 'Đã duyệt Đại lý!')}>
                  Duyệt ĐL
                </button>
                <button type="button" className="btn success sm" disabled={busy}
                  onClick={() => act(() => api.contractApprove1Hq(dlrCtrNo, 'Duyệt HQ1 qua UI'), 'Đã duyệt HQ cấp 1!')}>
                  Duyệt HQ 1
                </button>
                <button type="button" className="btn success sm" disabled={busy}
                  onClick={() => act(() => api.contractApprove2Hq(dlrCtrNo, { fileName: `${dlrCtrNo}_HQ.pdf`, remark: 'Duyệt HQ2 qua UI' }), 'Đã duyệt HQ cấp 2!')}>
                  Duyệt HQ 2
                </button>
              </>
            )}
          </div>
        </div>

        <div className="dms-doc-kpi-strip">
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Số hợp đồng (DlrCtrNo)</div>
            <div className="dms-doc-kpi-v mono">{isNew ? (form.dlrCtrNo || 'Tự sinh') : (c?.dlrCtrNo || dlrCtrNo)}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Đại lý · Loại TT</div>
            <div className="dms-doc-kpi-v">{isNew ? `${form.dealerCode || 'Chưa chọn'} · ${form.dcpType}` : `${c?.dealerCode || '—'} · ${c?.dcpType || '—'}`}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Ngân hàng MD</div>
            <div className="dms-doc-kpi-v">{isNew ? 'Gán sau khi tạo' : (c?.bankCodeMD ? `${c.bankCodeMD}${c.bankNameMD ? ` · ${c.bankNameMD}` : ''}` : 'Chưa gán')}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Tổng giá trị ({isNew ? lines.length : details.length} xe)</div>
            <div className="dms-doc-kpi-v mono brand">{fmtMoney(totalAmt)}</div>
          </div>
        </div>

        {!isNew && c && (
          <WorkflowStepper steps={['Chờ ký ĐL (P)', 'ĐL đã ký (A)', 'HQ Duyệt C1 (A1)', 'Hoàn tất (A2/S)']} currentIdx={stepIdx} />
        )}
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="dms-doc-tabs" role="tablist" aria-label="Phân khu Hợp đồng đại lý">
        {tabs.map(t => {
          const TabIcon = t.icon
          return (
            <button key={t.id} type="button" role="tab" aria-selected={activeTab === t.id}
              className={`dms-doc-tab ${activeTab === t.id ? 'active' : ''}`}
              onClick={() => setActiveTab(t.id)}>
              <TabIcon size={15} />
              <span>{t.label}</span>
              {t.count !== undefined && <span className="dms-doc-tab-badge">{t.count}</span>}
            </button>
          )
        })}
      </div>

      {loading ? (
        <div className="dms-doc-panel muted" style={{ padding: 28 }}>Đang tải hồ sơ Hợp đồng đại lý {dlrCtrNo}...</div>
      ) : (
        <>
          {/* TAB 1: Hợp đồng & Đại lý */}
          {activeTab === 'contract' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <form onSubmit={handleCreate}>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Thông tin chung Hợp đồng đại lý</span>
                    <button type="button" className="btn ghost sm" onClick={() => setActiveTab('vehicles')}>
                      Tiếp theo: Chọn Danh mục Xe / VIN →
                    </button>
                  </div>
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
                      <label>Ghi chú hợp đồng</label>
                      <input value={form.remark} onChange={e => setForm({ ...form, remark: e.target.value })} placeholder="Ghi chú hợp đồng..." />
                    </div>
                  </div>
                </form>
              ) : c ? (
                <div className="lxx-info-grid">
                  <div className="lxx-card">
                    <div className="lxx-card-head"><ClipboardCheck size={15} style={{ color: '#00703c' }} /><span>Thông tin Hợp đồng</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Số HĐ</span><span className="lxx-v mono">{c.dlrCtrNo}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Ngày HĐ</span><span className="lxx-v">{fmtDate(c.contractDate || c.createdDate)}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Loại TT</span><span className="lxx-v"><span className="pill">{c.dcpType || '—'}</span></span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Trạng thái</span><span><StatusBadge value={c.dlrCtrStatus} /></span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><Building2 size={15} style={{ color: '#2563eb' }} /><span>Đại lý &amp; Điều khoản</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Mã đại lý</span><span className="lxx-v mono">{c.dealerCode}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Số lượng xe</span><span className="lxx-v">{details.length} xe</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Tổng giá trị</span><span className="lxx-v mono" style={{ color: 'var(--brand)' }}>{fmtMoney(totalAmt)}</span></div>
                    <div className="lxx-kv"><span className="lxx-k">Ghi chú</span><span className="lxx-v">{c.remark || '—'}</span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><ShieldCheck size={15} style={{ color: '#7c3aed' }} /><span>Tiến độ Ký duyệt</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Trạng thái ký ĐL</span><span className="lxx-v"><StatusBadge value={c.dlrSignStatus || 'P'} /></span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Trạng thái ký HQ</span><span className="lxx-v"><StatusBadge value={c.htcSignStatus || 'P'} /></span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Người tạo</span><span className="lxx-v">{c.createdBy || '—'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Cập nhật gần nhất</span><span className="lxx-v">{fmtDateTime(c.logLUDateTime || c.createdDate)}</span></div>
                  </div>
                </div>
              ) : (
                <div className="muted">Không tìm thấy hợp đồng {dlrCtrNo}.</div>
              )}
            </div>
          )}

          {/* TAB 2: Danh mục Xe / VIN */}
          {activeTab === 'vehicles' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Danh sách xe theo hợp đồng ({lines.length} dòng)</span>
                    <div className="row">
                      <button type="button" className="btn sm" onClick={() => setPicker({ multiCar: true })}>+ Chọn nhiều xe từ Kho (Car_Car)</button>
                      <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyCtrLine()])}>+ Thêm dòng trống</button>
                    </div>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>#</th><th>CarId *</th><th>Xuất xứ *</th><th>Model</th><th>Spec</th><th>Màu</th><th>Năm SX</th><th>Đơn giá</th><th></th></tr>
                      </thead>
                      <tbody>
                        {lines.map((l, idx) => (
                          <tr key={idx}>
                            <td className="center">{idx + 1}</td>
                            <td>
                              <div className="picker-box">
                                <input style={{ width: 135 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} placeholder="CarId" />
                                <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'car' })}>…</button>
                              </div>
                            </td>
                            <td><input style={{ width: 72 }} value={l.originNo} onChange={e => setLine(idx, { originNo: e.target.value })} /></td>
                            <td><input style={{ width: 95 }} value={l.modelCode} onChange={e => setLine(idx, { modelCode: e.target.value })} /></td>
                            <td><input style={{ width: 115 }} value={l.specCode} onChange={e => setLine(idx, { specCode: e.target.value })} /></td>
                            <td><input style={{ width: 85 }} value={l.colorCode} onChange={e => setLine(idx, { colorCode: e.target.value })} /></td>
                            <td><input style={{ width: 70 }} value={l.productionYear} onChange={e => setLine(idx, { productionYear: e.target.value })} /></td>
                            <td><input type="number" style={{ width: 135 }} value={l.unitPrice} onChange={e => setLine(idx, { unitPrice: e.target.value })} /></td>
                            <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Danh mục xe thuộc Hợp đồng ({details.length} xe · Tổng {fmtMoney(totalAmt)})</span>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>#</th><th>CarId</th><th>Xuất xứ</th><th>Model</th><th>Spec</th><th>Màu</th><th>Năm SX</th><th className="right">Đơn giá</th></tr>
                      </thead>
                      <tbody>
                        {details.length === 0 && (
                          <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có xe trong hợp đồng.</td></tr>
                        )}
                        {details.map((d, i) => (
                          <tr key={i}>
                            <td className="center">{i + 1}</td>
                            <td>
                              <Link className="dms-code-link" to={`/vehicles/${encodeURIComponent(d.carId)}`}>{d.carId}</Link>
                            </td>
                            <td>{d.originNo || '—'}</td>
                            <td className="mono"><b>{d.modelCode || '—'}</b></td>
                            <td className="mono">{d.specCode || '—'}</td>
                            <td className="mono">{d.colorCode || '—'}</td>
                            <td className="mono">{d.productionYear || '—'}</td>
                            <td className="right mono"><b>{fmtMoney(d.unitPrice)}</b></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 3: Ngân hàng & Bảo lãnh */}
          {activeTab === 'bank' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Sau khi lưu Hợp đồng đại lý, bạn có thể gán Ngân hàng bảo lãnh MD và theo dõi danh sách chứng thư bảo lãnh của đại lý tại tab này.
                </div>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Gán Ngân hàng bảo lãnh MD cho Hợp đồng</span>
                    <Link to="/finance?tab=guarantees" className="btn ghost sm">Mở Quản lý Bảo lãnh NH →</Link>
                  </div>
                  <div className="card" style={{ padding: 14, background: '#f8fafc', marginBottom: 16 }}>
                    <div className="row" style={{ alignItems: 'flex-end' }}>
                      <div style={{ flex: 1, minWidth: 240 }}>
                        <PickerField label="Ngân hàng MD" type="bank" value={bankCode} onChange={setBankCode}
                          onPickRow={r => setBankName(getPropCI(r, 'bankName') || '')} />
                      </div>
                      <div style={{ flex: 1, minWidth: 220 }}>
                        <label>Tên ngân hàng</label>
                        <input value={bankName} onChange={e => setBankName(e.target.value)} placeholder="Tên ngân hàng bảo lãnh" />
                      </div>
                      <button type="button" className="btn sm" disabled={busy || !bankCode}
                        onClick={() => act(() => api.contractBank(dlrCtrNo, { bankCodeMD: bankCode, bankNameMD: bankName }), `Đã gán ngân hàng ${bankCode}`)}>
                        Cập nhật Ngân hàng MD
                      </button>
                    </div>
                  </div>

                  <div className="section-h">
                    <span>Chứng thư Bảo lãnh ngân hàng của Đại lý {c?.dealerCode || ''} ({guarantees.length})</span>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>Số bảo lãnh</th><th>Ngân hàng</th><th>Ngày phát hành</th><th className="right">Giá trị bảo lãnh</th><th>Trạng thái</th></tr>
                      </thead>
                      <tbody>
                        {guarantees.length === 0 && (
                          <tr><td colSpan={5} className="center muted" style={{ padding: 18 }}>Chưa có chứng thư bảo lãnh cho đại lý này.</td></tr>
                        )}
                        {guarantees.map((g, idx) => (
                          <tr key={g.guaranteeNo || idx}>
                            <td className="mono"><b>{g.guaranteeNo || '—'}</b></td>
                            <td>{g.bankCode || '—'} {g.bankName ? `· ${g.bankName}` : ''}</td>
                            <td>{fmtDate(g.guaranteeDate || g.createdDate)}</td>
                            <td className="right mono"><b>{fmtMoney(g.guaranteeValue ?? g.totalValue)}</b></td>
                            <td><StatusBadge value={g.guaranteeStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 4: Hồ sơ E-Sign / Hủy HĐ */}
          {activeTab === 'esign' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Hồ sơ ký số E-Sign (Đại lý ký → HQ Duyệt C1 → HQ Duyệt C2) và biểu mẫu Thỏa thuận hủy PLHD sẽ kích hoạt sau khi tạo hợp đồng.
                </div>
              ) : c ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Hồ sơ ký số E-Sign &amp; Thỏa thuận hủy PLHD 3 bên</span>
                    <button
                      type="button"
                      className="btn ghost sm"
                      onClick={() => api.templates.thoaThuanHuyPlhdPdf(dlrCtrNo).catch(e => flash(false, e.message))}
                    >
                      <FileText size={14} /> Xem PDF Thỏa thuận hủy PLHD
                    </button>
                  </div>

                  <div className="dms-timeline" style={{ marginBottom: 16 }}>
                    <div className={`dms-timeline-item ${dlrSt === 'A' ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{dlrSt === 'A' ? <Check size={14} /> : '1'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Đại lý ký số E-Sign ({dlrCtrNo}_DL.pdf)</div>
                          <div className="muted">Trạng thái ký ĐL: <StatusBadge value={c.dlrSignStatus || 'P'} /></div>
                        </div>
                      </div>
                      <button type="button" className="btn success xs" disabled={busy}
                        onClick={() => act(() => api.contractApproveDl(dlrCtrNo, { fileName: `${dlrCtrNo}_DL.pdf`, remark: 'Duyệt ĐL qua UI' }), 'Đã duyệt Đại lý!')}>
                        Ký &amp; Duyệt ĐL
                      </button>
                    </div>
                    <div className={`dms-timeline-item ${(htcSt === 'A1' || htcSt === 'A2' || ctrSt === 'S') ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{(htcSt === 'A1' || htcSt === 'A2' || ctrSt === 'S') ? <Check size={14} /> : '2'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Trụ sở chính (HQ) Duyệt cấp 1</div>
                          <div className="muted">Kiểm tra danh mục xe, đơn giá và điều khoản thanh toán</div>
                        </div>
                      </div>
                      <button type="button" className="btn success xs" disabled={busy}
                        onClick={() => act(() => api.contractApprove1Hq(dlrCtrNo, 'Duyệt HQ1 qua UI'), 'Đã duyệt HQ cấp 1!')}>
                        Duyệt HQ 1
                      </button>
                    </div>
                    <div className={`dms-timeline-item ${(htcSt === 'A2' || ctrSt === 'S') ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{(htcSt === 'A2' || ctrSt === 'S') ? <Check size={14} /> : '3'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>HQ Ký số cấp 2 &amp; Phát hành ({dlrCtrNo}_HQ.pdf)</div>
                          <div className="muted">Trạng thái hợp đồng: <StatusBadge value={c.dlrCtrStatus} /></div>
                        </div>
                      </div>
                      <button type="button" className="btn success xs" disabled={busy}
                        onClick={() => act(() => api.contractApprove2Hq(dlrCtrNo, { fileName: `${dlrCtrNo}_HQ.pdf`, remark: 'Duyệt HQ2 qua UI' }), 'Đã duyệt HQ cấp 2!')}>
                        Ký &amp; Duyệt HQ 2
                      </button>
                    </div>
                  </div>

                  <div className="section-h"><span>Từ chối / Hủy hợp đồng</span></div>
                  <div className="row no-print" style={{ gap: 10, flexWrap: 'wrap', alignItems: 'flex-end' }}>
                    <div style={{ flex: 1, minWidth: 240 }}>
                      <label>Lý do từ chối / hủy hợp đồng</label>
                      <input value={cancelRemark} onChange={e => setCancelRemark(e.target.value)} placeholder="Nhập lý do từ chối hoặc đề nghị hủy HĐ..." />
                    </div>
                    <button type="button" className="btn warning sm" disabled={busy}
                      onClick={() => act(() => api.contractRejectHq(dlrCtrNo, cancelRemark || 'Từ chối qua UI'), 'Đã từ chối HQ')}>
                      Từ chối HQ
                    </button>
                    <button type="button" className="btn warning sm" disabled={busy}
                      onClick={() => act(() => api.contractCancelDl(dlrCtrNo, cancelRemark || 'Hủy HĐ qua UI'), 'Đã hủy hợp đồng (ĐL)')}>
                      Hủy HĐ (ĐL)
                    </button>
                    <button type="button" className="btn danger sm" disabled={busy}
                      onClick={() => act(() => api.contractDelete(dlrCtrNo), `Đã xóa HĐ ${dlrCtrNo}`, true)}>
                      <Trash2 size={14} /> Xóa HĐ
                    </button>
                  </div>
                </>
              ) : null}
            </div>
          )}
        </>
      )}

      {isNew && (
        <div className="dms-sticky-bar no-print">
          <span className="muted">Số xe: <b>{lines.length}</b> · Tổng giá trị: <b className="mono">{fmtMoney(totalAmt)}</b></span>
          <div className="row">
            <button type="button" className="btn gray sm" onClick={() => navigate('/dealer-contracts')}>Hủy</button>
            <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Hợp đồng'}
            </button>
          </div>
        </div>
      )}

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
              setLines(prev => [...prev.filter(x => x.carId), ...newRows])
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
      {!isNew && o && (
        <VinaAuditDiffDrawer
          open={auditOpen}
          onClose={() => setAuditOpen(false)}
          title={`Lịch sử thay đổi · ${o.sorCode || sorCode}`}
          subtitle={`Đơn đặt hàng đại lý ${o.dealerCode || ''} (${o.dealerName || 'Đại lý'})`}
          fieldLabels={{
            sorStatus: 'Trạng thái đơn hàng',
            approvedQtyTotal: 'Tổng SL đã duyệt',
            requestedQtyTotal: 'Tổng SL yêu cầu',
            dealerCode: 'Mã đại lý',
            spCode: 'Chính sách giá',
            approvedDate1: 'Ngày duyệt cấp 1',
            approvedDate2: 'Ngày duyệt cấp 2',
            lastUpdatedBy: 'Người cập nhật',
          }}
          entries={[
            ...(st === 'A2' || st === 'F' ? [{
              id: 'step-2',
              actionLabel: st === 'F' ? 'Hoàn tất đơn hàng' : 'Phê duyệt Cấp 2',
              actor: o.logLUBy || o.createdBy || 'Quản lý HQ',
              actorRole: 'HQ Approver (Cấp 2)',
              timestamp: o.logLUDateTime || o.approvedDate2 || o.createdDate,
              note: st === 'F' ? 'Hoàn tất đơn hàng & phân bổ xe cho đại lý.' : 'Đã xác nhận duyệt cấp 2.',
              before: { sorStatus: 'A1', approvedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st, approvedQtyTotal: detailApprQty, approvedDate2: o.approvedDate2 || o.logLUDateTime || '', lastUpdatedBy: o.logLUBy || 'HQ', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            ...(st === 'A' || st === 'A1' || st === 'A2' || st === 'F' ? [{
              id: 'step-1',
              actionLabel: 'Phê duyệt Cấp 1',
              actor: o.approvedBy1 || o.logLUBy || 'Điều phối đơn hàng',
              actorRole: 'Điều phối viên (Cấp 1)',
              timestamp: o.approvedDate1 || o.createdDate,
              note: 'Kiểm tra Quota và duyệt cấp 1.',
              before: { sorStatus: 'P', approvedQtyTotal: 0, requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st === 'A' ? 'A' : 'A1', approvedQtyTotal: detailApprQty, approvedDate1: o.approvedDate1 || '', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            {
              id: 'step-0',
              actionLabel: 'Khởi tạo Đơn đặt hàng',
              actor: o.createdBy || 'Đại lý',
              actorRole: 'Người lập phiếu',
              timestamp: o.createdDate || o.orderDate,
              note: `Tạo đơn ${o.sorCode || sorCode} (${o.soType === 'P' ? 'Theo kế hoạch' : 'Ngoài kế hoạch'})`,
              before: { sorStatus: 'Draft', requestedQtyTotal: 0 },
              after: { sorStatus: 'P', requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
            },
          ]}
        />
      )}
    </div>
  )
}

/* ============================================================================
   3. LỆNH XUẤT XE (Car_DeliveryOrder / LXX) — /delivery-orders/new | :doNo
   4 Tabs: 1. Lệnh xuất xe (LXX) | 2. Danh sách VIN & Xác nhận | 3. Điều phối Xe lồng | 4. Biên bản Giao nhận & PDI
   Giữ nguyên 100% trường thương mại LXX: VinaCore Logistics, người lập/duyệt, xác nhận từng xe, PDF A4 thật, inline edit!
   ============================================================================ */
const emptyDoLine = () => ({
  carId: '', storageCode: '', deliveryOutDate: todayIso(), deliveryExpectedDate: todayIso(), deliveryRemark: ''
})

function DeliveryOrderWorkspace({ isNew }) {
  const { doNo: rawNo } = useParams()
  const doNo = rawNo ? decodeURIComponent(rawNo) : ''
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState('lxx')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [pdfBusy, setPdfBusy] = useState(false)
  const [loading, setLoading] = useState(!isNew)

  // Create state
  const [form, setForm] = useState({
    deliveryOrderNo: '',
    dealerCode: '',
    md_DealerName: '',
    deliveryAddress: '',
    transportCompanyName: 'VinaCore Logistics',
    transportCompanyPhoneNo: '1900-6868',
    transportCompanyFaxNo: ''
  })
  const [lines, setLines] = useState([emptyDoLine()])
  const [picker, setPicker] = useState(null)

  // Detail state
  const [d, setD] = useState(null)
  const [editing, setEditing] = useState(false)
  const [editHdr, setEditHdr] = useState({
    deliveryAddress: '', transportCompanyName: '', transportCompanyPhoneNo: '', transportCompanyFaxNo: ''
  })
  const [editLines, setEditLines] = useState([])

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const loadDetail = useCallback(async () => {
    if (isNew || !doNo) return null
    setLoading(true)
    try {
      const res = await api.deliveryOrderGet(doNo)
      setD(res)
      return res
    } catch (e) {
      flash(false, e.message)
      return null
    } finally {
      setLoading(false)
    }
  }, [isNew, doNo])

  useEffect(() => {
    setActiveTab('lxx')
    setEditing(false)
    if (isNew) {
      setLoading(false)
      api.deliveryOrderSeq().then(r => { if (r?.deliveryOrderNo) setForm(f => ({ ...f, deliveryOrderNo: r.deliveryOrderNo })) }).catch(() => {})
    } else {
      loadDetail()
    }
  }, [isNew, doNo, loadDetail])

  const setLine = (i, p) => setLines(prev => prev.map((x, j) => j === i ? { ...x, ...p } : x))

  const handleCreate = async (e) => {
    if (e) e.preventDefault()
    setMsg(null)
    if (!form.dealerCode) return flash(false, 'Vui lòng chọn Đại lý nhận xe ở Tab 1.')
    const valid = lines.filter(l => l.carId.trim())
    if (valid.length === 0) {
      setActiveTab('vins')
      return flash(false, 'Cần chọn ít nhất 1 xe (Mã xe) ở Tab 2.')
    }
    setBusy(true)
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
      const createdNo = res?.deliveryOrderNo || form.deliveryOrderNo
      if (createdNo) navigate(`/delivery-orders/${encodeURIComponent(createdNo)}`, { replace: true })
      else navigate('/delivery-orders')
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setBusy(false)
    }
  }

  const act = async (fn, t, redirectAfter = false) => {
    setBusy(true); setMsg(null)
    try {
      await fn()
      if (redirectAfter) {
        navigate('/delivery-orders')
        return
      }
      flash(true, t)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const startEdit = () => {
    if (!d) return
    setEditHdr({
      deliveryAddress: d.deliveryAddress || '',
      transportCompanyName: d.transportCompanyName || 'VinaCore Logistics',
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
      await api.deliveryOrderUpdate(doNo, {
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
      flash(true, `Đã cập nhật Lệnh xuất xe ${doNo}`)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const previewPdf = async () => {
    if (!doNo) return
    setPdfBusy(true); setMsg(null)
    try {
      const url = api.deliveryOrderPdfUrl(doNo)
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
      openVinaPdfPreview(blob, `Lệnh xuất xe ${doNo}`, `LenhXuatXe_${doNo}.pdf`)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setPdfBusy(false)
    }
  }

  const st = String(d?.deliveryOrderStatus || 'P').toUpperCase()
  const details = d?.details || []
  const totalValue = details.reduce((acc, x) => acc + (Number(x.unitPriceActual) || 0), 0)
  const confirmedCount = details.filter(x => String(x.confirmStatus || '').toUpperCase() === 'F').length
  const primaryStorages = [...new Set(details.map(x => x.storageCode).filter(Boolean))].join(', ') || '—'
  const canEdit = !isNew && (st === 'P' || st === 'A1')
  const stepLevel = st === 'F' ? 4 : st === 'A2' ? 3 : st === 'A1' ? 2 : st === 'P' ? 1 : 0
  const isTerminated = !isNew && (st === 'R' || st === 'C')

  const steps = [
    { idx: 1, label: '1. Khởi tạo (P)', meta: d?.createdBy ? `${d.createdBy} · ${fmtDateTime(d.createdDate)}` : fmtDateTime(d?.createdDate) },
    { idx: 2, label: '2. Duyệt cấp 1 (A1)', meta: d?.approvedBy1 ? `${d.approvedBy1} · ${fmtDateTime(d.approvedDate1)}` : (d?.approvedDate1 ? fmtDateTime(d.approvedDate1) : 'Chờ Trưởng phòng duyệt') },
    { idx: 3, label: '3. Duyệt cấp 2 (A2)', meta: d?.approvedBy2 ? `${d.approvedBy2} · ${fmtDateTime(d.approvedDate2)}` : (d?.approvedDate2 ? fmtDateTime(d.approvedDate2) : 'Chờ Giám đốc phê duyệt') },
    { idx: 4, label: '4. Hoàn tất giao xe (F)', meta: details.length > 0 ? `Đã xác nhận ${confirmedCount}/${details.length} xe` : 'Chờ đại lý nhận xe' }
  ]

  const tabs = [
    { id: 'lxx', label: '1. Lệnh xuất xe (LXX)', icon: FileText },
    { id: 'vins', label: '2. Danh sách VIN & Xác nhận', icon: Car, count: isNew ? lines.length : details.length },
    { id: 'carrier', label: '3. Điều phối Xe lồng', icon: Truck },
    { id: 'handover', label: '4. Biên bản Giao nhận & PDI', icon: ClipboardCheck, count: isNew ? 0 : confirmedCount },
  ]

  return (
    <div className="dms-doc-page" data-no-row-detail="true">
      {/* Header Workspace */}
      <div className="dms-doc-header">
        <div className="dms-doc-header-top">
          <div className="dms-doc-header-left">
            <button type="button" className="btn ghost sm" onClick={() => navigate('/delivery-orders')}>
              <ArrowLeft size={15} /> Danh sách LXX
            </button>
            <div className="dms-doc-title-wrap">
              <div className="dms-doc-title-row">
                <h1 className="dms-doc-title">
                  {isNew ? 'Tạo mới Lệnh xuất xe (LXX)' : `Lệnh xuất xe (LXX): ${doNo}`}
                </h1>
                {!isNew && d && <StatusBadge value={d.deliveryOrderStatus} />}
                {editing && <span className="badge info">Đang chỉnh sửa trực tiếp</span>}
                {isNew && <span className="badge info">Lập mới (P)</span>}
              </div>
              <div className="dms-doc-sub">
                <span>VinaCore DMS Pro · Điều phối xuất kho &amp; vận chuyển xe lồng · PDF A4 chuẩn thương mại</span>
                {!isNew && d?.dealerCode && (
                  <span className="pill">{d.dealerCode}{d.md_DealerName ? ` · ${d.md_DealerName}` : ''}</span>
                )}
              </div>
            </div>
          </div>

          <div className="dms-doc-actions no-print">
            {isNew ? (
              <>
                <button type="button" className="btn gray sm" onClick={() => navigate('/delivery-orders')}>Hủy</button>
                <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Lệnh xuất xe'}
                </button>
              </>
            ) : (
              <>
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
                {!editing && st === 'P' && (
                  <button type="button" className="btn success sm" disabled={busy}
                    onClick={() => act(() => api.deliveryOrderApprove1(doNo), 'Đã duyệt cấp 1 LXX')}>
                    <CheckCircle2 size={14} /> Duyệt cấp 1
                  </button>
                )}
                {!editing && st === 'A1' && (
                  <button type="button" className="btn success sm" disabled={busy}
                    onClick={() => act(() => api.deliveryOrderApprove2(doNo), 'Đã duyệt cấp 2 LXX')}>
                    <CheckCircle2 size={14} /> Duyệt cấp 2
                  </button>
                )}
                {!editing && (st === 'P' || st === 'A1' || st === 'A2') && (
                  <button type="button" className="btn warning sm" disabled={busy}
                    onClick={() => act(() => api.deliveryOrderCancel(doNo), 'Đã hủy LXX')}>
                    <Ban size={14} /> Hủy LXX
                  </button>
                )}
                {!editing && (st === 'P' || st === 'R' || st === 'C') && (
                  <button type="button" className="btn danger sm" disabled={busy}
                    onClick={() => act(() => api.deliveryOrderDelete(doNo), `Đã xóa LXX ${doNo}`, true)}>
                    <Trash2 size={14} /> Xóa LXX
                  </button>
                )}
              </>
            )}
          </div>
        </div>

        {/* KPI Strip */}
        <div className="dms-doc-kpi-strip">
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Số Lệnh xuất xe</div>
            <div className="dms-doc-kpi-v mono">{isNew ? (form.deliveryOrderNo || 'Tự sinh') : (d?.deliveryOrderNo || doNo)}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Đơn vị vận chuyển</div>
            <div className="dms-doc-kpi-v">{isNew ? (form.transportCompanyName || 'VinaCore Logistics') : (d?.transportCompanyName || 'VinaCore Logistics')}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Số xe &amp; Xác nhận giao</div>
            <div className="dms-doc-kpi-v mono">{isNew ? `${lines.length} xe` : `${confirmedCount}/${details.length} xe đã giao`}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Tổng giá trị lô xe</div>
            <div className="dms-doc-kpi-v mono brand">{isNew ? 'Theo xe chọn' : fmtMoney(totalValue)}</div>
          </div>
        </div>

        {!isNew && d && (
          <>
            {isTerminated && (
              <div className="lxx-alert-banner" style={{ marginBottom: 0 }}>
                <AlertTriangle size={16} />
                <span>
                  {st === 'R' ? 'Lệnh xuất xe đã bị TỪ CHỐI (R)' : 'Lệnh xuất xe đã bị HỦY (C)'}
                  {d.logLUBy ? ` bởi ${d.logLUBy}` : ''} · {fmtDateTime(d.logLUDateTime)}
                </span>
              </div>
            )}
            <div className="lxx-stepper" style={{ marginBottom: 0 }} aria-label="Tiến trình phê duyệt Lệnh xuất xe">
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
          </>
        )}
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* 4 Tabs */}
      <div className="dms-doc-tabs" role="tablist" aria-label="Phân khu Lệnh xuất xe">
        {tabs.map(t => {
          const TabIcon = t.icon
          return (
            <button key={t.id} type="button" role="tab" aria-selected={activeTab === t.id}
              className={`dms-doc-tab ${activeTab === t.id ? 'active' : ''}`}
              onClick={() => setActiveTab(t.id)}>
              <TabIcon size={15} />
              <span>{t.label}</span>
              {t.count !== undefined && <span className="dms-doc-tab-badge">{t.count}</span>}
            </button>
          )
        })}
      </div>

      {loading ? (
        <div className="dms-doc-panel muted" style={{ padding: 28 }}>Đang tải chi tiết Lệnh xuất xe {doNo}...</div>
      ) : (
        <>
          {/* TAB 1: Lệnh xuất xe (LXX) */}
          {activeTab === 'lxx' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <form onSubmit={handleCreate}>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Thông tin đầu phiếu Lệnh xuất xe (LXX)</span>
                    <button type="button" className="btn ghost sm" onClick={() => setActiveTab('vins')}>
                      Tiếp theo: Chọn Danh sách VIN →
                    </button>
                  </div>
                  <div className="form-grid">
                    <div>
                      <label>Số LXX</label>
                      <input value={form.deliveryOrderNo} onChange={e => setForm({ ...form, deliveryOrderNo: e.target.value })} />
                    </div>
                    <PickerField
                      label="Đại lý nhận xe"
                      type="dealer"
                      required
                      value={form.dealerCode}
                      onChange={v => setForm({ ...form, dealerCode: v })}
                      onPickRow={r => setForm(p => ({
                        ...p,
                        md_DealerName: getPropCI(r, 'dealerName') || '',
                        deliveryAddress: getPropCI(r, 'companyAddress') || p.deliveryAddress
                      }))}
                    />
                    <div>
                      <label>Địa chỉ giao xe</label>
                      <input value={form.deliveryAddress} onChange={e => setForm({ ...form, deliveryAddress: e.target.value })} placeholder="Địa chỉ showroom / bãi nhận xe" />
                    </div>
                    <PickerField
                      label="Đơn vị vận chuyển"
                      type="transporter"
                      value={form.transportCompanyName}
                      onChange={v => setForm({ ...form, transportCompanyName: v })}
                      onPickRow={r => setForm(p => ({ ...p, transportCompanyName: getPropCI(r, 'transporterName') || getPropCI(r, 'transporterCode') || 'VinaCore Logistics' }))}
                    />
                    <div>
                      <label>SĐT ĐV vận chuyển</label>
                      <input value={form.transportCompanyPhoneNo} onChange={e => setForm({ ...form, transportCompanyPhoneNo: e.target.value })} placeholder="1900-6868" />
                    </div>
                    <div>
                      <label>Fax ĐV vận chuyển</label>
                      <input value={form.transportCompanyFaxNo} onChange={e => setForm({ ...form, transportCompanyFaxNo: e.target.value })} />
                    </div>
                  </div>
                </form>
              ) : d ? (
                <>
                  <div className="lxx-info-grid">
                    {/* Card 1: Lệnh & Đại lý nhận xe */}
                    <div className="lxx-card">
                      <div className="lxx-card-head">
                        <Building2 size={15} style={{ color: '#2563eb' }} />
                        <span>Thông tin Lệnh &amp; Đại lý nhận xe</span>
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
                          <input className="lxx-edit-input" value={editHdr.deliveryAddress}
                            onChange={e => setEditHdr(p => ({ ...p, deliveryAddress: e.target.value }))}
                            placeholder="Nhập địa chỉ giao xe..." />
                        ) : (
                          <span className="lxx-v">{d.deliveryAddress || '—'}</span>
                        )}
                      </div>
                      <div className="lxx-kv-row" style={{ borderTop: '1px solid #f1f5f9', paddingTop: 6, marginTop: 2 }}>
                        <span className="lxx-k">Tổng số xe &amp; Giá trị</span>
                        <span className="lxx-v" style={{ color: '#1d4ed8' }}>{details.length} xe · {fmtMoney(totalValue)}</span>
                      </div>
                    </div>

                    {/* Card 2: Đơn vị vận chuyển */}
                    <div className="lxx-card">
                      <div className="lxx-card-head">
                        <Truck size={15} style={{ color: '#059669' }} />
                        <span>Đơn vị vận chuyển &amp; Kho xuất</span>
                      </div>
                      <div className="lxx-kv">
                        <span className="lxx-k">Tên ĐV vận chuyển</span>
                        {editing ? (
                          <input className="lxx-edit-input" value={editHdr.transportCompanyName}
                            onChange={e => setEditHdr(p => ({ ...p, transportCompanyName: e.target.value }))}
                            placeholder="VinaCore Logistics" />
                        ) : (
                          <span className="lxx-v">{d.transportCompanyName || 'VinaCore Logistics'}</span>
                        )}
                      </div>
                      <div className="lxx-kv">
                        <span className="lxx-k">SĐT vận chuyển</span>
                        {editing ? (
                          <input className="lxx-edit-input" value={editHdr.transportCompanyPhoneNo}
                            onChange={e => setEditHdr(p => ({ ...p, transportCompanyPhoneNo: e.target.value }))}
                            placeholder="Số điện thoại ĐVVC..." />
                        ) : (
                          <span className="lxx-v mono">{d.transportCompanyPhoneNo || '—'}</span>
                        )}
                      </div>
                      <div className="lxx-kv">
                        <span className="lxx-k">Fax vận chuyển</span>
                        {editing ? (
                          <input className="lxx-edit-input" value={editHdr.transportCompanyFaxNo}
                            onChange={e => setEditHdr(p => ({ ...p, transportCompanyFaxNo: e.target.value }))}
                            placeholder="Số fax ĐVVC..." />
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
                        <span>Nhật ký Người thực hiện &amp; Phê duyệt</span>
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

                  {/* Quick summary of VIN lines on Tab 1 with CTA to Tab 2 */}
                  <div className="section-h">
                    <span>Tóm tắt lô xe xuất kho ({details.length} xe · Đã xác nhận {confirmedCount}/{details.length})</span>
                    <button type="button" className="btn ghost sm" onClick={() => setActiveTab('vins')}>
                      Mở bảng chi tiết VIN &amp; Xác nhận →
                    </button>
                  </div>
                  <div className="table-wrap">
                    <table className="lxx-table">
                      <thead>
                        <tr>
                          <th className="center">#</th>
                          <th>Mã xe &amp; VIN</th>
                          <th>Model · Đặc tả · Màu</th>
                          <th>Kho xuất</th>
                          <th className="right">Giá thực tế</th>
                          <th>Xuất / Giao DK</th>
                          <th>Xác nhận</th>
                        </tr>
                      </thead>
                      <tbody>
                        {details.length === 0 && (
                          <tr><td colSpan={7} className="center muted" style={{ padding: 16 }}>Chưa có xe trong lệnh xuất.</td></tr>
                        )}
                        {details.map((x, i) => {
                          const vinColor = getPropCI(x, 'VIN_Color_VN_Combined') || getPropCI(x, 'colorCode') || '—'
                          const specDesc = getPropCI(x, 'SpecDescription') || getPropCI(x, 'AC_SpecDescription') || ''
                          return (
                            <tr key={x.id || x.carId || i}>
                              <td className="center">{i + 1}</td>
                              <td>
                                <Link className="dms-code-link" to={`/vehicles/${encodeURIComponent(x.carId)}`}>{x.carId}</Link>
                                <div className="mono muted" style={{ fontSize: 11 }}>{x.deliveryVIN || '—'}</div>
                              </td>
                              <td>
                                <b>{x.modelCode || '—'}</b>{specDesc ? ` · ${specDesc}` : ''}
                                <div className="muted" style={{ fontSize: 11 }}>Màu: {vinColor}</div>
                              </td>
                              <td className="mono">{x.storageCode || '—'}</td>
                              <td className="right mono"><b>{fmtMoney(x.unitPriceActual)}</b></td>
                              <td>{fmtDate(x.deliveryOutDate)} → {fmtDate(x.deliveryExpectedDate)}</td>
                              <td><StatusBadge value={x.confirmStatus} /></td>
                            </tr>
                          )
                        })}
                      </tbody>
                    </table>
                  </div>
                </>
              ) : (
                <div className="muted">Không tìm thấy Lệnh xuất xe {doNo}.</div>
              )}
            </div>
          )}

          {/* TAB 2: Danh sách VIN & Xác nhận */}
          {activeTab === 'vins' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Danh sách xe xuất kho ({lines.length} xe)</span>
                    <div className="row">
                      <button type="button" className="btn sm" onClick={() => setPicker({ multiCar: true })}>+ Chọn nhiều xe từ kho</button>
                      <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyDoLine()])}>+ Thêm dòng</button>
                    </div>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>#</th><th>Mã xe *</th><th>Kho xuất</th><th>Ngày xuất</th><th>Ngày giao DK</th><th>Ghi chú</th><th></th></tr>
                      </thead>
                      <tbody>
                        {lines.map((l, idx) => (
                          <tr key={idx}>
                            <td className="center">{idx + 1}</td>
                            <td>
                              <div className="picker-box">
                                <input style={{ width: 145 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} />
                                <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx, type: 'deliverableCar' })}>…</button>
                              </div>
                            </td>
                            <td>
                              <div className="picker-box">
                                <input style={{ width: 105 }} value={l.storageCode} onChange={e => setLine(idx, { storageCode: e.target.value })} />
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
                </>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Chi tiết danh sách xe xuất kho ({details.length} xe · Tổng {fmtMoney(totalValue)})</span>
                    <div className="row">
                      {editing && <span className="badge info">Đang chỉnh sửa trực tiếp</span>}
                      {!editing && canEdit && (
                        <button type="button" className="btn ghost xs" onClick={startEdit}><Pencil size={13} /> Chỉnh sửa dòng xe</button>
                      )}
                    </div>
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
                                <Link className="dms-code-link" style={{ fontSize: 12 }} to={`/vehicles/${encodeURIComponent(x.carId)}`}>{x.carId}</Link>
                                <div className="mono muted" style={{ fontSize: 11.5 }}>{x.deliveryVIN || '—'}</div>
                              </td>
                              <td>
                                <div style={{ fontWeight: 600, fontSize: 12.5 }}>{x.modelCode || '—'}{specDesc ? ` · ${specDesc}` : ''}</div>
                                <div className="muted" style={{ fontSize: 11.5 }}>Màu: {vinColor}</div>
                              </td>
                              <td className="mono" style={{ fontSize: 12 }}>{engineNo}</td>
                              <td>
                                {editing && lineEdit ? (
                                  <input className="lxx-edit-input" style={{ width: 92 }} value={lineEdit.storageCode}
                                    onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, storageCode: e.target.value } : it))} />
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
                                    <input type="date" className="lxx-edit-input" value={lineEdit.deliveryOutDate}
                                      onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryOutDate: e.target.value } : it))} title="Ngày xuất kho" />
                                    <input type="date" className="lxx-edit-input" value={lineEdit.deliveryExpectedDate}
                                      onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryExpectedDate: e.target.value } : it))} title="Ngày giao dự kiến" />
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
                                  <input className="lxx-edit-input" value={lineEdit.deliveryRemark}
                                    onChange={e => setEditLines(prev => prev.map((it, idx) => idx === i ? { ...it, deliveryRemark: e.target.value } : it))} placeholder="Ghi chú giao xe..." />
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
                                      onClick={() => act(
                                        () => api.deliveryOrderConfirmDetail(doNo, x.id, { deliveryEndDate: new Date().toISOString(), confirmRemark: 'Xác nhận đã giao xe cho đại lý' }),
                                        `Đã xác nhận giao xe ${x.carId}`
                                      )}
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
            </div>
          )}

          {/* TAB 3: Điều phối Xe lồng */}
          {activeTab === 'carrier' && (
            <div className="dms-doc-panel">
              <div className="section-h" style={{ marginTop: 0 }}>
                <span>Điều phối Xe lồng &amp; Lộ trình vận tải</span>
                <Link to="/catalog/sto-transp-req-nbs" className="btn ghost sm">Yêu cầu vận chuyển nội bộ →</Link>
              </div>
              <div className="dms-doc-grid-2" style={{ marginBottom: 16 }}>
                <div className="lxx-card">
                  <div className="lxx-card-head"><Truck size={15} style={{ color: '#059669' }} /><span>Nhà vận tải (Carrier)</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Đơn vị vận chuyển</span><span className="lxx-v">{isNew ? (form.transportCompanyName || 'VinaCore Logistics') : (d?.transportCompanyName || 'VinaCore Logistics')}</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Hotline / Điện thoại</span><span className="lxx-v mono">{isNew ? (form.transportCompanyPhoneNo || '—') : (d?.transportCompanyPhoneNo || '—')}</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Fax</span><span className="lxx-v mono">{isNew ? (form.transportCompanyFaxNo || '—') : (d?.transportCompanyFaxNo || '—')}</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Tải trọng xe lồng ước tính</span><span className="lxx-v">{isNew ? lines.length : details.length} xe / chuyến</span></div>
                </div>
                <div className="lxx-card">
                  <div className="lxx-card-head"><Warehouse size={15} style={{ color: '#2563eb' }} /><span>Tuyến xuất kho → Đại lý</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Kho xuất phát</span><span className="lxx-v mono">{isNew ? (lines.map(x => x.storageCode).filter(Boolean).join(', ') || 'Chưa chọn') : primaryStorages}</span></div>
                  <div className="lxx-kv"><span className="lxx-k">Điểm nhận xe (Đại lý)</span><span className="lxx-v">{isNew ? `${form.dealerCode || '—'} · ${form.deliveryAddress || '—'}` : `${d?.dealerCode || '—'} · ${d?.deliveryAddress || '—'}`}</span></div>
                  <div className="lxx-kv-row"><span className="lxx-k">Trạng thái điều vận</span><span><StatusBadge value={isNew ? 'P' : d?.deliveryOrderStatus} /></span></div>
                </div>
              </div>

              <div className="table-wrap">
                <table>
                  <thead>
                    <tr><th>#</th><th>Mã xe / VIN</th><th>Kho xuất</th><th>Vị trí bãi</th><th>Ngày xuất bãi</th><th>Ngày giao dự kiến</th><th>Ngày giao thực tế</th></tr>
                  </thead>
                  <tbody>
                    {(isNew ? lines : details).length === 0 && (
                      <tr><td colSpan={7} className="center muted" style={{ padding: 16 }}>Chưa có xe được gán chuyến.</td></tr>
                    )}
                    {(isNew ? lines : details).map((x, idx) => (
                      <tr key={x.id || x.carId || idx}>
                        <td className="center">{idx + 1}</td>
                        <td className="mono"><b>{x.carId || '—'}</b>{x.deliveryVIN ? ` · ${x.deliveryVIN}` : ''}</td>
                        <td className="mono">{x.storageCode || '—'}</td>
                        <td>{getPropCI(x, 'CVLocation') || 'Bãi xuất chuẩn'}</td>
                        <td>{fmtDate(x.deliveryOutDate)}</td>
                        <td>{fmtDate(x.deliveryExpectedDate)}</td>
                        <td>{x.deliveryEndDate ? <span style={{ color: '#059669', fontWeight: 700 }}>{fmtDate(x.deliveryEndDate)}</span> : <span className="muted">Đang vận chuyển / Chờ giao</span>}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {/* TAB 4: Biên bản Giao nhận & PDI */}
          {activeTab === 'handover' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Biên bản bàn giao xe lồng, kiểm định PDI đầu nhận và lệnh in PDF A4 chuẩn thương mại sẽ sẵn sàng ngay sau khi lưu Lệnh xuất xe.
                </div>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Biên bản Giao nhận xe &amp; Kiểm tra PDI ({confirmedCount}/{details.length} xe hoàn tất)</span>
                    <div className="row no-print">
                      <button type="button" className="btn ghost sm" disabled={pdfBusy} onClick={previewPdf}>
                        <FileText size={14} /> {pdfBusy ? 'Đang tạo PDF...' : 'Xem trước & In PDF A4 LXX'}
                      </button>
                      {st === 'A2' && details.length > 0 && confirmedCount < details.length && (
                        <button
                          type="button"
                          className="btn success sm"
                          disabled={busy}
                          onClick={() => act(
                            () => api.deliveryOrderConfirmEnd(doNo, { deliveryEndDate: new Date().toISOString(), remark: 'Xác nhận hoàn tất giao nhận toàn bộ lô xe' }),
                            `Đã hoàn tất giao nhận toàn bộ LXX ${doNo}`
                          )}
                        >
                          <CheckCircle2 size={14} /> Xác nhận Hoàn tất giao nhận toàn lô
                        </button>
                      )}
                    </div>
                  </div>

                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr><th>#</th><th>Mã xe / VIN</th><th>Model · Màu</th><th>Trạng thái PDI / Bàn giao</th><th>Người xác nhận</th><th>Thời điểm bàn giao</th><th>Ghi chú hiện trường</th></tr>
                      </thead>
                      <tbody>
                        {details.length === 0 && (
                          <tr><td colSpan={7} className="center muted" style={{ padding: 16 }}>Chưa có hạng mục bàn giao.</td></tr>
                        )}
                        {details.map((x, idx) => (
                          <tr key={x.id || x.carId || idx}>
                            <td className="center">{idx + 1}</td>
                            <td className="mono"><b>{x.carId}</b><div className="muted" style={{ fontSize: 11 }}>{x.deliveryVIN || '—'}</div></td>
                            <td>{x.modelCode || '—'} · {getPropCI(x, 'VIN_Color_VN_Combined') || getPropCI(x, 'colorCode') || '—'}</td>
                            <td><StatusBadge value={x.confirmStatus} /></td>
                            <td>{x.confirmBy || <span className="muted">Chưa xác nhận</span>}</td>
                            <td className="mono">{x.confirmDate ? fmtDateTime(x.confirmDate) : (x.deliveryEndDate ? fmtDate(x.deliveryEndDate) : '—')}</td>
                            <td>{x.deliveryRemark || 'Đủ chìa khóa, sổ bảo hành & hồ sơ PDI'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}
        </>
      )}

      {isNew && (
        <div className="dms-sticky-bar no-print">
          <span className="muted">Số xe xuất: <b>{lines.length}</b> xe · ĐVVC: <b>{form.transportCompanyName || 'VinaCore Logistics'}</b></span>
          <div className="row">
            <button type="button" className="btn gray sm" onClick={() => navigate('/delivery-orders')}>Hủy</button>
            <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu Lệnh xuất xe'}
            </button>
          </div>
        </div>
      )}

      {picker && (
        <PopupPickerModal
          type={picker.multiCar ? 'deliverableCar' : picker.type}
          multi={Boolean(picker.multiCar)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multiCar) {
              const rows = sel.map(r => ({
                carId: getPropCI(r, 'carId') || '',
                storageCode: getPropCI(r, 'storageCodeCurrent') || '',
                deliveryOutDate: todayIso(),
                deliveryExpectedDate: todayIso(),
                deliveryRemark: ''
              }))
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
      {!isNew && o && (
        <VinaAuditDiffDrawer
          open={auditOpen}
          onClose={() => setAuditOpen(false)}
          title={`Lịch sử thay đổi · ${o.sorCode || sorCode}`}
          subtitle={`Đơn đặt hàng đại lý ${o.dealerCode || ''} (${o.dealerName || 'Đại lý'})`}
          fieldLabels={{
            sorStatus: 'Trạng thái đơn hàng',
            approvedQtyTotal: 'Tổng SL đã duyệt',
            requestedQtyTotal: 'Tổng SL yêu cầu',
            dealerCode: 'Mã đại lý',
            spCode: 'Chính sách giá',
            approvedDate1: 'Ngày duyệt cấp 1',
            approvedDate2: 'Ngày duyệt cấp 2',
            lastUpdatedBy: 'Người cập nhật',
          }}
          entries={[
            ...(st === 'A2' || st === 'F' ? [{
              id: 'step-2',
              actionLabel: st === 'F' ? 'Hoàn tất đơn hàng' : 'Phê duyệt Cấp 2',
              actor: o.logLUBy || o.createdBy || 'Quản lý HQ',
              actorRole: 'HQ Approver (Cấp 2)',
              timestamp: o.logLUDateTime || o.approvedDate2 || o.createdDate,
              note: st === 'F' ? 'Hoàn tất đơn hàng & phân bổ xe cho đại lý.' : 'Đã xác nhận duyệt cấp 2.',
              before: { sorStatus: 'A1', approvedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st, approvedQtyTotal: detailApprQty, approvedDate2: o.approvedDate2 || o.logLUDateTime || '', lastUpdatedBy: o.logLUBy || 'HQ', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            ...(st === 'A' || st === 'A1' || st === 'A2' || st === 'F' ? [{
              id: 'step-1',
              actionLabel: 'Phê duyệt Cấp 1',
              actor: o.approvedBy1 || o.logLUBy || 'Điều phối đơn hàng',
              actorRole: 'Điều phối viên (Cấp 1)',
              timestamp: o.approvedDate1 || o.createdDate,
              note: 'Kiểm tra Quota và duyệt cấp 1.',
              before: { sorStatus: 'P', approvedQtyTotal: 0, requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st === 'A' ? 'A' : 'A1', approvedQtyTotal: detailApprQty, approvedDate1: o.approvedDate1 || '', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            {
              id: 'step-0',
              actionLabel: 'Khởi tạo Đơn đặt hàng',
              actor: o.createdBy || 'Đại lý',
              actorRole: 'Người lập phiếu',
              timestamp: o.createdDate || o.orderDate,
              note: `Tạo đơn ${o.sorCode || sorCode} (${o.soType === 'P' ? 'Theo kế hoạch' : 'Ngoài kế hoạch'})`,
              before: { sorStatus: 'Draft', requestedQtyTotal: 0 },
              after: { sorStatus: 'P', requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
            },
          ]}
        />
      )}
    </div>
  )
}

/* ============================================================================
   4. GIAO DỊCH BÁN LẺ / BÀN GIAO XE (Dls_Deal) — /deals/new | :dealNo
   4 Tabs: 1. Khách hàng & KYC | 2. Xe & Khuyến mãi | 3. Thu tiền & Ngân hàng | 4. Hóa đơn VAT & Hồ sơ đính kèm
   ============================================================================ */
const emptyDealLine = () => ({ carId: '', ctrCarId: '', price: 650000000, plateNo: '', cusInvoiceNo: '' })
const DEAL_STEPS = ['1. Tạo Deal', '2. Duyệt bán xe', '3. Thanh toán', '4. Xuất Hóa đơn VAT', '5. Bàn giao & Biển số']

function DealWorkspace({ isNew }) {
  const { dealNo: rawNo } = useParams()
  const dealNo = rawNo ? decodeURIComponent(rawNo) : ''
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState('kyc')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [loading, setLoading] = useState(!isNew)

  // Create state
  const [form, setForm] = useState({
    dealNo: '', dealerCode: '', dealerName: '', salesType: 'RETAIL', dealDate: todayIso(),
    customerCodeBuyer: '', buyerName: '', buyerPhone: '', buyerAddress: '', buyerProvince: '',
    bankCode: '', bankName: '', dlrContractNo: '', flagPDIEnabled: true
  })
  const [lines, setLines] = useState([emptyDealLine()])
  const [picker, setPicker] = useState(null)

  // Detail state
  const [d, setD] = useState(null)
  const [carInfo, setCarInfo] = useState(null)
  const [linkedPayments, setLinkedPayments] = useState([])
  const [linkedVats, setLinkedVats] = useState([])
  const [plate, setPlate] = useState('')

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const loadDetail = useCallback(async () => {
    if (isNew || !dealNo) return
    setLoading(true)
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
        setCarInfo(carRes.value.car || carRes.value)
      }
      if (pmtRes.status === 'fulfilled') {
        setLinkedPayments((pmtRes.value.items || []).filter(p => String(p.paymentStatus || '').toUpperCase() !== 'C'))
      }
      if (vatRes.status === 'fulfilled') {
        setLinkedVats((vatRes.value.items || []).filter(v => String(v.vatHTCStatus || '').toUpperCase() !== 'C'))
      }
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [isNew, dealNo])

  useEffect(() => {
    setActiveTab('kyc')
    if (isNew) {
      setLoading(false)
      api.dealSeq().then(r => { if (r?.dealNo) setForm(f => ({ ...f, dealNo: r.dealNo })) }).catch(() => {})
    } else {
      loadDetail()
    }
  }, [isNew, dealNo, loadDetail])

  const setLine = (i, p) => setLines(prev => prev.map((x, j) => j === i ? { ...x, ...p } : x))

  const handleCreate = async (e) => {
    if (e) e.preventDefault()
    setMsg(null)
    if (!form.dealerCode) return flash(false, 'Vui lòng chọn Đại lý bán ở Tab 1.')
    const valid = lines.filter(l => l.carId.trim())
    if (valid.length === 0) {
      setActiveTab('vehicle')
      return flash(false, 'Cần ít nhất 1 dòng xe (Mã xe) ở Tab 2.')
    }
    setBusy(true)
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
      const createdNo = res?.dealNo || form.dealNo
      if (createdNo) navigate(`/deals/${encodeURIComponent(createdNo)}`, { replace: true })
      else navigate('/deals')
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setBusy(false)
    }
  }

  const act = async (fn, t, redirectAfter = false) => {
    setBusy(true); setMsg(null)
    try {
      await fn()
      if (redirectAfter) {
        navigate('/deals')
        return
      }
      flash(true, t)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const firstCar = d?.details?.[0]?.carId
  const d0 = d?.details?.[0]
  const dealStatus = d?.dealStatus || d0?.deliveryStatus || 'P'
  const isCancelled = !isNew && String(dealStatus).toUpperCase() === 'C'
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

  const totalDealPrice = isNew
    ? lines.reduce((s, l) => s + (Number(l.price) || 0), 0)
    : (d?.details || []).reduce((s, l) => s + (Number(l.price) || 0), 0)

  const goToPayment = () => navigate(`/payments?tab=payments&dealNo=${encodeURIComponent(dealNo)}`)
  const goToVatInvoice = () => navigate(`/payments?tab=vat&dealNo=${encodeURIComponent(dealNo)}`)

  const tabs = [
    { id: 'kyc', label: '1. Khách hàng & KYC', icon: UserCheck },
    { id: 'vehicle', label: '2. Xe & Khuyến mãi', icon: Car, count: isNew ? lines.length : (d?.details || []).length },
    { id: 'finance', label: '3. Thu tiền & Ngân hàng', icon: CreditCard, count: isNew ? 0 : linkedPayments.length },
    { id: 'vat', label: '4. Hóa đơn VAT & Hồ sơ đính kèm', icon: FileCheck2, count: isNew ? 0 : linkedVats.length },
  ]

  return (
    <div className="dms-doc-page" data-no-row-detail="true">
      <div className="dms-doc-header">
        <div className="dms-doc-header-top">
          <div className="dms-doc-header-left">
            <button type="button" className="btn ghost sm" onClick={() => navigate('/deals')}>
              <ArrowLeft size={15} /> Danh sách Deal
            </button>
            <div className="dms-doc-title-wrap">
              <div className="dms-doc-title-row">
                <h1 className="dms-doc-title">
                  {isNew ? 'Tạo Giao dịch Bán xe (Deal)' : `Giao dịch bán xe: ${dealNo}`}
                </h1>
                {!isNew && d && <StatusBadge value={dealStatus} />}
                {isNew && <span className="badge info">Lập mới (P)</span>}
              </div>
              <div className="dms-doc-sub">
                <span>VinaCore DMS Pro · Bán lẻ / Bán lô / Bán ngang đại lý · Liên thông Thanh toán &amp; Hóa đơn VAT</span>
                {!isNew && d?.dealerCode && <span className="pill">{d.dealerCode}{d.dealerName ? ` · ${d.dealerName}` : ''}</span>}
              </div>
            </div>
          </div>

          <div className="dms-doc-actions no-print">
            {isNew ? (
              <>
                <button type="button" className="btn gray sm" onClick={() => navigate('/deals')}>Hủy</button>
                <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu giao dịch'}
                </button>
              </>
            ) : (
              <>
                <button type="button" className="btn ghost sm" onClick={goToPayment}>
                  <CreditCard size={14} /> Tạo Phiếu thanh toán →
                </button>
                <button type="button" className="btn sm" onClick={goToVatInvoice}>
                  <FileText size={14} /> Lập Hóa đơn VAT →
                </button>
                {firstCar && dealStatus === 'P' && (
                  <button type="button" className="btn success sm" disabled={busy}
                    onClick={() => act(() => api.dealApprove(dealNo, { carId: firstCar, flagPDI: '1', deliveryDate: todayIso() }), 'Đã duyệt giao xe!')}>
                    <CheckCircle2 size={14} /> Duyệt giao xe
                  </button>
                )}
              </>
            )}
          </div>
        </div>

        <div className="dms-doc-kpi-strip">
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Số giao dịch (DealNo)</div>
            <div className="dms-doc-kpi-v mono">{isNew ? (form.dealNo || 'Tự sinh') : (d?.dealNo || dealNo)}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Khách hàng mua</div>
            <div className="dms-doc-kpi-v">{isNew ? (form.buyerName || form.customerCodeBuyer || 'Chưa chọn') : (d?.buyerName || d?.customerCodeBuyer || '—')}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Loại bán · Ngày GD</div>
            <div className="dms-doc-kpi-v">{isNew ? `${form.salesType} · ${fmtDate(form.dealDate)}` : `${d?.salesType || 'RETAIL'} · ${fmtDate(d?.dealDate)}`}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Giá trị giao dịch</div>
            <div className="dms-doc-kpi-v mono brand">{fmtMoney(totalDealPrice)}</div>
          </div>
        </div>

        {!isNew && d && (
          isCancelled ? (
            <div className="lxx-alert-banner" style={{ marginBottom: 0 }}>
              <AlertTriangle size={16} />
              <span>Giao dịch {dealNo} đã bị hủy (Trạng thái: C).</span>
            </div>
          ) : (
            <WorkflowStepper steps={DEAL_STEPS} currentIdx={stepIdx} />
          )
        )}
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="dms-doc-tabs" role="tablist" aria-label="Phân khu Giao dịch bán xe">
        {tabs.map(t => {
          const TabIcon = t.icon
          return (
            <button key={t.id} type="button" role="tab" aria-selected={activeTab === t.id}
              className={`dms-doc-tab ${activeTab === t.id ? 'active' : ''}`}
              onClick={() => setActiveTab(t.id)}>
              <TabIcon size={15} />
              <span>{t.label}</span>
              {t.count !== undefined && <span className="dms-doc-tab-badge">{t.count}</span>}
            </button>
          )
        })}
      </div>

      {loading ? (
        <div className="dms-doc-panel muted" style={{ padding: 28 }}>Đang tải hồ sơ Giao dịch bán xe {dealNo}...</div>
      ) : (
        <>
          {/* TAB 1: Khách hàng & KYC */}
          {activeTab === 'kyc' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <form onSubmit={handleCreate}>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Hồ sơ Khách hàng &amp; KYC giao dịch</span>
                    <button type="button" className="btn ghost sm" onClick={() => setActiveTab('vehicle')}>
                      Tiếp theo: Chọn Xe &amp; Giá bán →
                    </button>
                  </div>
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
                    <div><label>Tỉnh / Thành phố</label><input value={form.buyerProvince} onChange={e => setForm({ ...form, buyerProvince: e.target.value })} /></div>
                    <div style={{ gridColumn: '1 / -1' }}><label>Địa chỉ khách hàng</label><input value={form.buyerAddress} onChange={e => setForm({ ...form, buyerAddress: e.target.value })} /></div>
                  </div>
                </form>
              ) : d ? (
                <div className="lxx-info-grid">
                  <div className="lxx-card">
                    <div className="lxx-card-head"><UserCheck size={15} style={{ color: '#00703c' }} /><span>Thông tin Khách hàng &amp; KYC</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Mã KH</span><span className="lxx-v mono">{d.customerCodeBuyer || '—'}</span></div>
                    <div className="lxx-kv"><span className="lxx-k">Họ tên / Doanh nghiệp</span><span className="lxx-v">{d.buyerName || d.customerCodeBuyer || '—'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Số điện thoại</span><span className="lxx-v mono">{d.buyerPhone || '—'}</span></div>
                    <div className="lxx-kv"><span className="lxx-k">Địa chỉ</span><span className="lxx-v">{[d.buyerAddress, d.buyerProvince].filter(Boolean).join(', ') || '—'}</span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><Handshake size={15} style={{ color: '#2563eb' }} /><span>Thông tin Giao dịch</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Số Deal</span><span className="lxx-v mono">{d.dealNo}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Đại lý bán</span><span className="lxx-v">{d.dealerCode}{d.dealerName ? ` · ${d.dealerName}` : ''}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Loại bán / HT TT</span><span className="lxx-v">{d.salesType} · {d.pmtType || 'Trực tiếp'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Ngày giao dịch</span><span className="lxx-v">{fmtDate(d.dealDate)}</span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><ShieldCheck size={15} style={{ color: '#7c3aed' }} /><span>Trạng thái &amp; Bàn giao</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Trạng thái Deal</span><span><StatusBadge value={dealStatus} /></span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">PDI bàn giao</span><span className="lxx-v">{isApproved ? 'Đã duyệt giao xe' : 'Chờ duyệt giao'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Thanh toán</span><span className="lxx-v">{isPaid ? 'Đã ghi nhận TT' : 'Chưa thu tiền'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Hóa đơn VAT</span><span className="lxx-v">{hasVat ? 'Đã xuất VAT' : 'Chưa xuất VAT'}</span></div>
                  </div>
                </div>
              ) : (
                <div className="muted">Không tìm thấy giao dịch {dealNo}.</div>
              )}
            </div>
          )}

          {/* TAB 2: Xe & Khuyến mãi */}
          {activeTab === 'vehicle' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Chi tiết xe giao dịch &amp; Giá bán ({lines.length} dòng)</span>
                    <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyDealLine()])}>+ Thêm dòng xe</button>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead><tr><th>#</th><th>Mã xe *</th><th>Mã xe hợp đồng</th><th>Giá bán</th><th>Biển số</th><th>Số HĐ KH</th><th></th></tr></thead>
                      <tbody>
                        {lines.map((l, idx) => (
                          <tr key={idx}>
                            <td className="center">{idx + 1}</td>
                            <td>
                              <div className="picker-box">
                                <input style={{ width: 145 }} value={l.carId} onChange={e => setLine(idx, { carId: e.target.value })} />
                                <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                              </div>
                            </td>
                            <td><input style={{ width: 125 }} value={l.ctrCarId} onChange={e => setLine(idx, { ctrCarId: e.target.value })} placeholder="Mặc định = Mã xe" /></td>
                            <td><input type="number" style={{ width: 140 }} value={l.price} onChange={e => setLine(idx, { price: e.target.value })} /></td>
                            <td><input style={{ width: 115 }} value={l.plateNo} onChange={e => setLine(idx, { plateNo: e.target.value })} placeholder="30K-123.45" /></td>
                            <td><input style={{ width: 115 }} value={l.cusInvoiceNo} onChange={e => setLine(idx, { cusInvoiceNo: e.target.value })} /></td>
                            <td>{lines.length > 1 && <button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, j) => j !== idx))}>×</button>}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Danh sách xe bàn giao &amp; Biển số ({(d?.details || []).length} xe)</span>
                  </div>
                  <div className="table-wrap">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã xe</th>
                          <th>VIN</th>
                          <th>Model / Spec</th>
                          <th className="right">Giá bán</th>
                          <th>Biển số</th>
                          <th>Số HĐ KH</th>
                          <th>Trạng thái giao</th>
                        </tr>
                      </thead>
                      <tbody>
                        {(d?.details || []).map((x, i) => (
                          <tr key={i}>
                            <td>
                              <Link className="dms-code-link" to={`/vehicles/${encodeURIComponent(x.carId)}`}>{x.carId}</Link>
                            </td>
                            <td className="mono">{x.vin || carInfo?.vin || '—'}</td>
                            <td>{x.modelCode || carInfo?.modelCode || '—'}{(x.specCode || carInfo?.specCode) ? ` · ${x.specCode || carInfo?.specCode}` : ''}</td>
                            <td className="right mono"><b>{fmtMoney(x.price)}</b></td>
                            <td className="mono"><b>{x.plateNo || '—'}</b></td>
                            <td className="mono">{x.cusInvoiceNo || '—'}</td>
                            <td><StatusBadge value={x.deliveryStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>

                  {firstCar && (
                    <div className="card" style={{ marginTop: 14, background: '#f8fafc', padding: 14 }}>
                      <div className="row no-print" style={{ alignItems: 'flex-end', flexWrap: 'wrap', gap: 10 }}>
                        <div style={{ minWidth: 200 }}>
                          <label>Cập nhật Biển số xe ({firstCar})</label>
                          <input placeholder="VD: 30K-123.45" value={plate} onChange={e => setPlate(e.target.value)} />
                        </div>
                        <button type="button" className="btn ghost sm" disabled={busy || !plate}
                          onClick={() => act(() => api.dealPlateNo(dealNo, { carId: firstCar, plateNo: plate }), `Đã cập nhật biển số ${plate}`)}>
                          Lưu biển số
                        </button>
                        {dealStatus === 'P' && (
                          <button type="button" className="btn success sm" disabled={busy}
                            onClick={() => act(() => api.dealApprove(dealNo, { carId: firstCar, flagPDI: '1', deliveryDate: todayIso() }), 'Đã duyệt giao xe!')}>
                            ✓ Duyệt giao xe &amp; PDI
                          </button>
                        )}
                      </div>
                    </div>
                  )}
                </>
              )}
            </div>
          )}

          {/* TAB 3: Thu tiền & Ngân hàng */}
          {activeTab === 'finance' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="form-grid">
                  <PickerField label="Ngân hàng vay mua xe (nếu có)" type="bank" value={form.bankCode} onChange={v => setForm({ ...form, bankCode: v })}
                    onPickRow={r => setForm(p => ({ ...p, bankName: getPropCI(r, 'bankName') || '' }))} />
                  <div>
                    <label>Tên ngân hàng</label>
                    <input value={form.bankName} onChange={e => setForm({ ...form, bankName: e.target.value })} />
                  </div>
                  <div>
                    <label>Số hợp đồng đại lý tham chiếu</label>
                    <input value={form.dlrContractNo} onChange={e => setForm({ ...form, dlrContractNo: e.target.value })} />
                  </div>
                </div>
              ) : (
                <>
                  <div className="deal-next-bar no-print" style={{ marginTop: 0, marginBottom: 14 }}>
                    <div>
                      <div style={{ fontWeight: 700, color: 'var(--brand)', fontSize: 13.5 }}>Liên thông Phiếu thanh toán</div>
                      <div className="muted">Chuyển thẳng Khách hàng, Mã xe / VIN và Giá bán sang phân hệ Tài chính chỉ với 1 click.</div>
                    </div>
                    <button type="button" className="btn sm" onClick={goToPayment}>
                      <CreditCard size={14} /> Tạo Phiếu thanh toán cho xe này →
                    </button>
                  </div>

                  <div className="dl">
                    <div className="dl-item"><span className="k">Ngân hàng vay</span><span className="v">{d?.bankCode || 'Không vay NH'}{d?.bankName ? ` · ${d.bankName}` : ''}</span></div>
                    <div className="dl-item"><span className="k">Hình thức thanh toán</span><span className="v">{d?.pmtType || d?.salesType || '—'}</span></div>
                    <div className="dl-item"><span className="k">Trạng thái TT xe</span><span className="v"><StatusBadge value={carInfo?.paymentStatus || (isPaid ? 'F' : 'P')} /></span></div>
                  </div>

                  <div className="section-h"><span>Phiếu thanh toán liên kết ({linkedPayments.length})</span></div>
                  <div className="table-wrap">
                    <table>
                      <thead><tr><th>Số phiếu TT</th><th>Ngày TT</th><th>Ngân hàng</th><th className="right">Số tiền</th><th>Trạng thái</th></tr></thead>
                      <tbody>
                        {linkedPayments.length === 0 && (
                          <tr><td colSpan={5} className="center muted" style={{ padding: 16 }}>Chưa ghi nhận phiếu thanh toán cho xe này.</td></tr>
                        )}
                        {linkedPayments.map(p => (
                          <tr key={p.paymentNo}>
                            <td className="mono"><b>{p.paymentNo}</b></td>
                            <td>{fmtDate(p.paymentDate || p.createdDate)}</td>
                            <td>{p.bankCode || '—'}</td>
                            <td className="right mono"><b>{fmtMoney(p.totalAmount ?? p.paymentAmount)}</b></td>
                            <td><StatusBadge value={p.paymentStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 4: Hóa đơn VAT & Hồ sơ đính kèm */}
          {activeTab === 'vat' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>
                  Sau khi tạo Deal, hệ thống cho phép liên thông 1-click sang lập Hóa đơn VAT và lưu trữ hồ sơ bàn giao xe, đăng ký biển số.
                </div>
              ) : (
                <>
                  <div className="deal-next-bar no-print" style={{ marginTop: 0, marginBottom: 14 }}>
                    <div>
                      <div style={{ fontWeight: 700, color: 'var(--brand)', fontSize: 13.5 }}>Xuất Hóa đơn VAT &amp; Hồ sơ đăng ký xe</div>
                      <div className="muted">Tự động điền Khách hàng, VIN, Model/Spec và Đơn giá bán vào biểu mẫu Hóa đơn VAT.</div>
                    </div>
                    <button type="button" className="btn sm" onClick={goToVatInvoice}>
                      <FileText size={14} /> Lập Hóa đơn VAT cho xe này →
                    </button>
                  </div>

                  <div className="section-h"><span>Hóa đơn VAT liên kết ({linkedVats.length})</span></div>
                  <div className="table-wrap" style={{ marginBottom: 16 }}>
                    <table>
                      <thead><tr><th>Mã hóa đơn VAT</th><th>Số HĐ</th><th>Ngày phát hành</th><th>VIN</th><th>Trạng thái</th></tr></thead>
                      <tbody>
                        {linkedVats.length === 0 && (
                          <tr><td colSpan={5} className="center muted" style={{ padding: 16 }}>Chưa xuất hóa đơn VAT cho giao dịch này.</td></tr>
                        )}
                        {linkedVats.map(v => (
                          <tr key={v.htcInvoiceCode}>
                            <td className="mono"><b>{v.htcInvoiceCode}</b></td>
                            <td className="mono">{v.invoiceNo || '—'}</td>
                            <td>{fmtDate(v.invoiceDate || v.createdDate)}</td>
                            <td className="mono">{v.vin || '—'}</td>
                            <td><StatusBadge value={v.vatHTCStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>

                  <div className="section-h"><span>Hồ sơ đính kèm &amp; Quản trị giao dịch</span></div>
                  <div className="row no-print" style={{ gap: 10, flexWrap: 'wrap' }}>
                    <button type="button" className="btn ghost sm" onClick={() => window.print()}>
                      <Printer size={14} /> In bộ hồ sơ giao xe
                    </button>
                    {!isCancelled && (
                      <button type="button" className="btn warning sm" disabled={busy}
                        onClick={() => act(() => api.dealCancel(dealNo), 'Đã hủy giao dịch')}>
                        <Ban size={14} /> Hủy giao dịch
                      </button>
                    )}
                    <button type="button" className="btn danger sm" style={{ marginLeft: 'auto' }} disabled={busy}
                      onClick={() => act(() => api.dealDelete(dealNo), `Đã xóa ${dealNo}`, true)}>
                      <Trash2 size={14} /> Xóa giao dịch
                    </button>
                  </div>
                </>
              )}
            </div>
          )}
        </>
      )}

      {isNew && (
        <div className="dms-sticky-bar no-print">
          <span className="muted">Số xe: <b>{lines.length}</b> · Tổng giá trị: <b className="mono">{fmtMoney(totalDealPrice)}</b></span>
          <div className="row">
            <button type="button" className="btn gray sm" onClick={() => navigate('/deals')}>Hủy</button>
            <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu giao dịch'}
            </button>
          </div>
        </div>
      )}

      {picker && (
        <PopupPickerModal
          type="car"
          onClose={() => setPicker(null)}
          onSelect={row => setLine(picker.rowIdx, {
            carId: getPropCI(row, 'carId') || '',
            ctrCarId: getPropCI(row, 'carId') || '',
            price: Number(getPropCI(row, 'unitPriceActual') || 650000000)
          })}
        />
      )}
      {!isNew && o && (
        <VinaAuditDiffDrawer
          open={auditOpen}
          onClose={() => setAuditOpen(false)}
          title={`Lịch sử thay đổi · ${o.sorCode || sorCode}`}
          subtitle={`Đơn đặt hàng đại lý ${o.dealerCode || ''} (${o.dealerName || 'Đại lý'})`}
          fieldLabels={{
            sorStatus: 'Trạng thái đơn hàng',
            approvedQtyTotal: 'Tổng SL đã duyệt',
            requestedQtyTotal: 'Tổng SL yêu cầu',
            dealerCode: 'Mã đại lý',
            spCode: 'Chính sách giá',
            approvedDate1: 'Ngày duyệt cấp 1',
            approvedDate2: 'Ngày duyệt cấp 2',
            lastUpdatedBy: 'Người cập nhật',
          }}
          entries={[
            ...(st === 'A2' || st === 'F' ? [{
              id: 'step-2',
              actionLabel: st === 'F' ? 'Hoàn tất đơn hàng' : 'Phê duyệt Cấp 2',
              actor: o.logLUBy || o.createdBy || 'Quản lý HQ',
              actorRole: 'HQ Approver (Cấp 2)',
              timestamp: o.logLUDateTime || o.approvedDate2 || o.createdDate,
              note: st === 'F' ? 'Hoàn tất đơn hàng & phân bổ xe cho đại lý.' : 'Đã xác nhận duyệt cấp 2.',
              before: { sorStatus: 'A1', approvedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st, approvedQtyTotal: detailApprQty, approvedDate2: o.approvedDate2 || o.logLUDateTime || '', lastUpdatedBy: o.logLUBy || 'HQ', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            ...(st === 'A' || st === 'A1' || st === 'A2' || st === 'F' ? [{
              id: 'step-1',
              actionLabel: 'Phê duyệt Cấp 1',
              actor: o.approvedBy1 || o.logLUBy || 'Điều phối đơn hàng',
              actorRole: 'Điều phối viên (Cấp 1)',
              timestamp: o.approvedDate1 || o.createdDate,
              note: 'Kiểm tra Quota và duyệt cấp 1.',
              before: { sorStatus: 'P', approvedQtyTotal: 0, requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
              after: { sorStatus: st === 'A' ? 'A' : 'A1', approvedQtyTotal: detailApprQty, approvedDate1: o.approvedDate1 || '', dealerCode: o.dealerCode, spCode: o.spCode },
            }] : []),
            {
              id: 'step-0',
              actionLabel: 'Khởi tạo Đơn đặt hàng',
              actor: o.createdBy || 'Đại lý',
              actorRole: 'Người lập phiếu',
              timestamp: o.createdDate || o.orderDate,
              note: `Tạo đơn ${o.sorCode || sorCode} (${o.soType === 'P' ? 'Theo kế hoạch' : 'Ngoài kế hoạch'})`,
              before: { sorStatus: 'Draft', requestedQtyTotal: 0 },
              after: { sorStatus: 'P', requestedQtyTotal: detailReqQty, dealerCode: o.dealerCode, spCode: o.spCode },
            },
          ]}
        />
      )}
    </div>
  )
}
