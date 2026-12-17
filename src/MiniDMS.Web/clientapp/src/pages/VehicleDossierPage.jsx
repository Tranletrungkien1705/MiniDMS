/**
 * VehicleDossierPage.jsx — Hồ sơ Xe / VIN toàn trang 4 tab cho VinaCore DMS Pro.
 * Route: /vehicles/new | /vehicles/:carId
 * 4 Tabs:
 *  1. Thông số & Kho
 *  2. MapVIN & PDI
 *  3. Chứng từ XNK / Hồ sơ xe
 *  4. Lịch sử luân chuyển
 */
import React, { useCallback, useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import {
  ArrowLeft,
  Car,
  Check,
  FileCheck2,
  History,
  Link2,
  Printer,
  Save,
  ShieldCheck,
  Unlink,
  Warehouse,
} from 'lucide-react'
import { api, fmtDate, fmtDateTime, fmtMoney } from '../api'
import { Flash, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { InlineMediaPicker, buildVehicleSvgDataUrl } from '../utils/mediaHelpers'

function readVehicleMedia(carId) {
  if (!carId) return ''
  try { return window.localStorage.getItem(`minidms_vehicle_media_${carId}`) || '' } catch { return '' }
}

function writeVehicleMedia(carId, val) {
  if (!carId) return
  try {
    if (val) window.localStorage.setItem(`minidms_vehicle_media_${carId}`, val)
    else window.localStorage.removeItem(`minidms_vehicle_media_${carId}`)
  } catch (err) {
    console.warn('Không thể lưu ảnh hồ sơ xe vào localStorage:', err)
  }
}

export default function VehicleDossierPage({ isNew = false }) {
  const { carId: rawCarId } = useParams()
  const carId = rawCarId ? decodeURIComponent(rawCarId) : ''
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState('spec')
  const [msg, setMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const [loading, setLoading] = useState(!isNew)

  // Detail state
  const [data, setData] = useState(null)
  const [modelImg, setModelImg] = useState('')
  const [mediaUrls, setMediaUrls] = useState('')
  const [mapModalOpen, setMapModalOpen] = useState(false)
  const [moveStorageCode, setMoveStorageCode] = useState('')
  const [linkedPayments, setLinkedPayments] = useState([])
  const [linkedVats, setLinkedVats] = useState([])
  const [linkedDos, setLinkedDos] = useState([])

  // Create state
  const [form, setForm] = useState({
    carId: `CAR-${Date.now().toString().slice(-6)}`,
    dealerCode: '', modelCode: '', specCode: '', colorCode: '',
    soCode: '', unitPriceInit: 620000000, unitPriceActual: 620000000,
    deliveryStatus: 'P', flagCarDeliveryOrder: '0', flagActive: '1'
  })

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const loadDetail = useCallback(async () => {
    if (isNew || !carId) return
    setLoading(true)
    try {
      const res = await api.carGet(carId)
      setData(res)
      const car = res?.car || res
      const vinObj = res?.vin || null
      const vinStr = (typeof car?.vin === 'string' && car.vin) ? car.vin : (vinObj?.vin || '')
      setMoveStorageCode(vinObj?.storageCodeCurrent || car?.mapVINStorage || '')

      const [modelsRes, pmtRes, vatRes, doRes] = await Promise.allSettled([
        api.models(),
        api.payments({ CarId: carId, PageIndex: 0, PageSize: 10 }),
        vinStr ? api.vatHtcInvoices({ VIN: vinStr, PageIndex: 0, PageSize: 10 }) : Promise.resolve({ items: [] }),
        car?.dealerCode ? api.deliveryOrders({ DealerCode: car.dealerCode, Page: 1, PageSize: 15 }) : Promise.resolve({ items: [] }),
      ])
      if (modelsRes.status === 'fulfilled') {
        const hit = (modelsRes.value?.items || []).find(m => m.modelCode === car?.modelCode)
        if (hit?.imageUrl) setModelImg(hit.imageUrl)
      }
      const savedMedia = readVehicleMedia(carId)
      if (savedMedia) setMediaUrls(savedMedia)
      else if (modelsRes.status === 'fulfilled') {
        const hit = (modelsRes.value?.items || []).find(m => m.modelCode === car?.modelCode)
        setMediaUrls(hit?.imageUrl || buildVehicleSvgDataUrl(car?.modelCode || carId, car?.colorCode || ''))
      }
      if (pmtRes.status === 'fulfilled') setLinkedPayments(pmtRes.value?.items || [])
      if (vatRes.status === 'fulfilled') setLinkedVats(vatRes.value?.items || [])
      if (doRes.status === 'fulfilled') setLinkedDos(doRes.value?.items || [])
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [isNew, carId])

  useEffect(() => {
    setActiveTab('spec')
    if (isNew) setLoading(false)
    else loadDetail()
  }, [isNew, carId, loadDetail])

  const handleCreate = async (e) => {
    if (e) e.preventDefault()
    setMsg(null)
    if (!form.carId.trim() || !form.dealerCode.trim() || !form.modelCode.trim() || !form.specCode.trim() || !form.colorCode.trim()) {
      return flash(false, 'Vui lòng nhập đầy đủ Mã xe, Đại lý, Model, Spec và Màu.')
    }
    setBusy(true)
    try {
      await api.carCreate({
        ...form,
        unitPriceInit: Number(form.unitPriceInit),
        unitPriceActual: Number(form.unitPriceActual)
      })
      navigate(`/vehicles/${encodeURIComponent(form.carId.trim())}`, { replace: true })
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setBusy(false)
    }
  }

  const handleUnmapVin = async () => {
    if (!car?.carId) return
    setBusy(true); setMsg(null)
    try {
      await api.carUnmapVin([car.carId])
      flash(true, `Đã hủy ghép VIN xe ${car.carId}`)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const handleMoveStorage = async () => {
    if (!vinStr || !moveStorageCode.trim()) return
    setBusy(true); setMsg(null)
    try {
      await api.vinMoveStorage([{ vin: vinStr, storageCodeTo: moveStorageCode.trim() }])
      flash(true, `Đã chuyển kho VIN ${vinStr} sang ${moveStorageCode.trim()}`)
      await loadDetail()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const car = data?.car || data
  const vinObj = data?.vin || null
  const vinStr = (typeof car?.vin === 'string' && car.vin) ? car.vin : (vinObj?.vin || '')

  const tabs = [
    { id: 'spec', label: '1. Thông số & Kho', icon: Car },
    { id: 'mapvin', label: '2. MapVIN & PDI', icon: Link2 },
    { id: 'xnk', label: '3. Chứng từ XNK / Hồ sơ xe', icon: FileCheck2 },
    { id: 'history', label: '4. Lịch sử luân chuyển', icon: History },
  ]

  return (
    <div className="dms-doc-page" data-no-row-detail="true">
      <div className="dms-doc-header">
        <div className="dms-doc-header-top">
          <div className="dms-doc-header-left">
            <button type="button" className="btn ghost sm" onClick={() => navigate('/vehicles')}>
              <ArrowLeft size={15} /> Kho xe &amp; VIN
            </button>
            {!isNew && car && (() => {
              const thumbFallback = buildVehicleSvgDataUrl(car.modelCode || car.carId, car.colorCode || '')
              return (
                <img
                  src={modelImg || thumbFallback}
                  alt={car.modelCode || car.carId}
                  style={{ width: 64, height: 44, objectFit: 'cover', borderRadius: 8, border: '1px solid #cbd5e1', background: '#f8fafc', flexShrink: 0 }}
                  onError={(e) => { e.currentTarget.onerror = null; e.currentTarget.src = thumbFallback }}
                />
              )
            })()}
            <div className="dms-doc-title-wrap">
              <div className="dms-doc-title-row">
                <h1 className="dms-doc-title">
                  {isNew ? 'Thêm mới Hồ sơ Xe (Car_Car)' : `Hồ sơ Xe / VIN: ${carId}`}
                </h1>
                {!isNew && car && <StatusBadge value={car.deliveryStatus || car.flagActive} />}
                {!isNew && vinStr && <span className="badge primary mono">VIN: {vinStr}</span>}
              </div>
              <div className="dms-doc-sub">
                <span>VinaCore DMS Pro · Hồ sơ 360° Xe đặt hàng, Số khung VIN, XNK &amp; Luân chuyển kho</span>
                {!isNew && car?.dealerCode && <span className="pill">Đại lý: {car.dealerCode}</span>}
              </div>
            </div>
          </div>

          <div className="dms-doc-actions no-print">
            {isNew ? (
              <>
                <button type="button" className="btn gray sm" onClick={() => navigate('/vehicles')}>Hủy</button>
                <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu hồ sơ xe'}
                </button>
              </>
            ) : (
              <>
                <button type="button" className="btn ghost sm" onClick={() => window.print()}>
                  <Printer size={14} /> In hồ sơ xe
                </button>
                {car && !vinStr && (
                  <button type="button" className="btn sm" disabled={busy} onClick={() => setMapModalOpen(true)}>
                    <Link2 size={14} /> Ghép VIN ngay
                  </button>
                )}
                {car && vinStr && (
                  <button type="button" className="btn warning sm" disabled={busy} onClick={handleUnmapVin}>
                    <Unlink size={14} /> Hủy ghép VIN
                  </button>
                )}
              </>
            )}
          </div>
        </div>

        <div className="dms-doc-kpi-strip">
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Mã xe (CarId)</div>
            <div className="dms-doc-kpi-v mono">{isNew ? form.carId : (car?.carId || carId)}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Model · Spec · Màu</div>
            <div className="dms-doc-kpi-v">
              {isNew ? `${form.modelCode || '—'} · ${form.specCode || '—'} · ${form.colorCode || '—'}` : `${car?.modelCode || '—'} · ${car?.specCode || '—'} · ${car?.colorCode || '—'}`}
            </div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Kho hiện tại</div>
            <div className="dms-doc-kpi-v mono">{isNew ? '—' : (vinObj?.storageCodeCurrent || car?.mapVINStorage || 'Chưa vào kho')}</div>
          </div>
          <div className="dms-doc-kpi">
            <div className="dms-doc-kpi-k">Đơn giá thực tế</div>
            <div className="dms-doc-kpi-v mono brand">{fmtMoney(isNew ? form.unitPriceActual : (car?.unitPriceActual ?? car?.unitPriceInit))}</div>
          </div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="dms-doc-tabs" role="tablist" aria-label="Phân khu Hồ sơ xe">
        {tabs.map(t => {
          const TabIcon = t.icon
          return (
            <button key={t.id} type="button" role="tab" aria-selected={activeTab === t.id}
              className={`dms-doc-tab ${activeTab === t.id ? 'active' : ''}`}
              onClick={() => setActiveTab(t.id)}>
              <TabIcon size={15} />
              <span>{t.label}</span>
            </button>
          )
        })}
      </div>

      {loading ? (
        <div className="dms-doc-panel muted" style={{ padding: 28 }}>Đang tải hồ sơ xe {carId}...</div>
      ) : (
        <>
          {/* TAB 1: Thông số & Kho */}
          {activeTab === 'spec' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <form onSubmit={handleCreate}>
                  <div className="section-h" style={{ marginTop: 0 }}><span>Thông tin xe mới (Car_Car)</span></div>
                  <div className="form-grid">
                    <div><label>Mã xe *</label><input required value={form.carId} onChange={e => setForm({ ...form, carId: e.target.value })} /></div>
                    <PickerField label="Đại lý" type="dealer" required value={form.dealerCode} onChange={v => setForm({ ...form, dealerCode: v })} />
                    <PickerField label="Model" type="model" required value={form.modelCode} onChange={v => setForm({ ...form, modelCode: v })} />
                    <PickerField label="Spec" type="spec" required value={form.specCode} onChange={v => setForm({ ...form, specCode: v })}
                      onPickRow={r => setForm(p => ({ ...p, modelCode: getPropCI(r, 'modelCode') || p.modelCode }))} />
                    <PickerField label="Màu" type="color" required value={form.colorCode} onChange={v => setForm({ ...form, colorCode: v })} />
                    <div><label>Số SO (nếu có)</label><input value={form.soCode} onChange={e => setForm({ ...form, soCode: e.target.value })} /></div>
                    <div><label>Đơn giá niêm yết</label><input type="number" value={form.unitPriceInit} onChange={e => setForm({ ...form, unitPriceInit: e.target.value })} /></div>
                    <div><label>Đơn giá thực</label><input type="number" value={form.unitPriceActual} onChange={e => setForm({ ...form, unitPriceActual: e.target.value })} /></div>
                    <div>
                      <label>Trạng thái giao xe</label>
                      <select value={form.deliveryStatus} onChange={e => setForm({ ...form, deliveryStatus: e.target.value })}>
                        <option value="P">P — Sẵn sàng xuất kho (LXX)</option>
                        <option value="N">N — Chưa đủ ĐK xuất kho</option>
                      </select>
                    </div>
                  </div>
                </form>
              ) : car ? (
                <div className="lxx-info-grid">
                  <div className="lxx-card">
                    <div className="lxx-card-head"><Car size={15} style={{ color: '#00703c' }} /><span>Thông số kỹ thuật xe</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Mã xe (CarId)</span><span className="lxx-v mono">{car.carId}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Số khung VIN</span><span className="lxx-v mono">{vinStr || 'Chưa ghép'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Model / Spec</span><span className="lxx-v">{car.modelCode} · {car.specCode}</span></div>
                    <div className="lxx-kv"><span className="lxx-k">Mô tả Spec</span><span className="lxx-v">{car.specDescription || '—'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Mã màu / Số máy</span><span className="lxx-v mono">{car.colorCode || '—'} · {vinObj?.engineNo || '—'}</span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><Warehouse size={15} style={{ color: '#2563eb' }} /><span>Phân bổ Đại lý &amp; Kho vận</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Đại lý</span><span className="lxx-v mono">{car.dealerCode || '—'}</span></div>
                    <div className="lxx-kv-row">
                      <span className="lxx-k">Số đơn hàng (SO)</span>
                      <span className="lxx-v mono">{car.soCode || '—'}</span>
                    </div>
                    <div className="lxx-kv-row"><span className="lxx-k">Kho nhập / Kho hiện tại</span><span className="lxx-v mono">{vinObj?.storageCodeInit || '—'} → {vinObj?.storageCodeCurrent || car.mapVINStorage || '—'}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Trạng thái giao / LXX</span><span className="lxx-v"><StatusBadge value={car.deliveryStatus} /> <span className="pill">LXX={car.flagCarDeliveryOrder || '0'}</span></span></div>
                  </div>
                  <div className="lxx-card">
                    <div className="lxx-card-head"><ShieldCheck size={15} style={{ color: '#7c3aed' }} /><span>Giá &amp; Tình trạng Tài chính</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Đơn giá niêm yết</span><span className="lxx-v mono">{fmtMoney(car.unitPriceInit)}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Đơn giá thực tế</span><span className="lxx-v mono" style={{ color: 'var(--brand)' }}>{fmtMoney(car.unitPriceActual)}</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">Thanh toán / Hoàn thành</span><span className="lxx-v"><StatusBadge value={car.paymentStatus} /> · {car.dutyCompletePercent ?? 0}%</span></div>
                    <div className="lxx-kv-row"><span className="lxx-k">PmtDelayDone / Active</span><span className="lxx-v"><StatusBadge value={car.flagPmtDelayDone || '0'} /> <StatusBadge value={car.flagActive} /></span></div>
                  </div>
                  <div className="lxx-card" style={{ gridColumn: '1 / -1' }}>
                    <div className="lxx-card-head"><Car size={15} style={{ color: '#00703c' }} /><span>Thư viện Ảnh, Video &amp; Tài liệu PDF Xe</span></div>
                    <InlineMediaPicker
                      label="Đính kèm Ảnh / Video (.mp4/.webm) / PDF hồ sơ xe (URL hoặc Chọn tệp data: URI)"
                      value={mediaUrls}
                      fallbackCode={car.modelCode || car.carId}
                      onChange={(nextVal) => {
                        setMediaUrls(nextVal)
                        writeVehicleMedia(car.carId, nextVal)
                      }}
                    />
                  </div>
                </div>
              ) : (
                <div className="muted">Không tìm thấy hồ sơ xe {carId}.</div>
              )}
            </div>
          )}

          {/* TAB 2: MapVIN & PDI */}
          {activeTab === 'mapvin' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>Lưu hồ sơ xe trước khi thực hiện Ghép số khung (MapVIN) và điều chuyển kho.</div>
              ) : car ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Trạng thái Ghép số khung (MapVIN) &amp; Kiểm định PDI</span>
                    <div className="row no-print">
                      {!vinStr ? (
                        <button type="button" className="btn sm" disabled={busy} onClick={() => setMapModalOpen(true)}>
                          <Link2 size={14} /> Chọn VIN ghép vào xe
                        </button>
                      ) : (
                        <button type="button" className="btn warning sm" disabled={busy} onClick={handleUnmapVin}>
                          <Unlink size={14} /> Hủy ghép VIN
                        </button>
                      )}
                    </div>
                  </div>

                  <div className="dl">
                    <div className="dl-item"><span className="k">Số khung VIN</span><span className="v mono">{vinStr || 'Chưa ghép VIN'}</span></div>
                    <div className="dl-item"><span className="k">Số máy (EngineNo)</span><span className="v mono">{vinObj?.engineNo || '—'}</span></div>
                    <div className="dl-item"><span className="k">ActualSpec / Năm SX</span><span className="v">{vinObj?.actualSpec || car.specCode || '—'} · {vinObj?.productionYearActual || vinObj?.vinYear || '—'}</span></div>
                    <div className="dl-item"><span className="k">Ngày ghép VIN</span><span className="v">{fmtDate(car.mapVINDate)}</span></div>
                    <div className="dl-item"><span className="k">Kho ghép VIN</span><span className="v mono">{car.mapVINStorage || vinObj?.storageCodeCurrent || '—'}</span></div>
                    <div className="dl-item"><span className="k">Trạng thái Cấm bán (CB)</span><span className="v">{vinObj?.typeCB || 'Bình thường'}</span></div>
                  </div>

                  {vinStr && (
                    <div className="card" style={{ background: '#f8fafc', padding: 14 }}>
                      <div className="row no-print" style={{ alignItems: 'flex-end', flexWrap: 'wrap' }}>
                        <div style={{ flex: 1, minWidth: 220 }}>
                          <PickerField label="Chuyển kho lưu trữ cho số khung VIN" type="storage" value={moveStorageCode} onChange={setMoveStorageCode} />
                        </div>
                        <button type="button" className="btn sm" disabled={busy || !moveStorageCode.trim()} onClick={handleMoveStorage}>
                          Xác nhận chuyển kho
                        </button>
                      </div>
                    </div>
                  )}
                </>
              ) : null}
            </div>
          )}

          {/* TAB 3: Chứng từ XNK / Hồ sơ xe */}
          {activeTab === 'xnk' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>Thông tin XNK, CQ, thông quan và Hóa đơn VAT sẽ hiển thị sau khi xe được tạo và ghép số khung.</div>
              ) : (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Chứng từ XNK · Đăng kiểm CQ · Thông quan</span>
                    <Link to="/finance?tab=docreq" className="btn ghost sm">Đề nghị giấy tờ xe →</Link>
                  </div>
                  <div className="dl">
                    <div className="dl-item"><span className="k">Ngày nhập kho</span><span className="v">{fmtDate(vinObj?.storeDate)}</span></div>
                    <div className="dl-item"><span className="k">Ngày cấp CQ</span><span className="v">{fmtDate(vinObj?.cqStartDate)}</span></div>
                    <div className="dl-item"><span className="k">Ngày thông quan</span><span className="v">{fmtDate(vinObj?.customsClearanceDate)}</span></div>
                    <div className="dl-item"><span className="k">Trạng thái hồ sơ xe</span><span className="v">{vinObj?.documentsStatus || '—'}</span></div>
                    <div className="dl-item"><span className="k">Giá TCG / T-Invoice</span><span className="v mono">{fmtMoney(vinObj?.tcgUnitPrice)} / {fmtMoney(vinObj?.tInvoicePrice)}</span></div>
                    <div className="dl-item"><span className="k">Ngân hàng cầm cố</span><span className="v">{vinObj?.mortageBankCode || 'Không cầm cố'}</span></div>
                  </div>

                  <div className="section-h"><span>Hóa đơn VAT &amp; Phiếu thanh toán gắn với xe ({linkedVats.length} VAT · {linkedPayments.length} TT)</span></div>
                  <div className="table-wrap">
                    <table>
                      <thead><tr><th>Loại chứng từ</th><th>Số chứng từ</th><th>Ngày</th><th className="right">Giá trị</th><th>Trạng thái</th></tr></thead>
                      <tbody>
                        {linkedPayments.length === 0 && linkedVats.length === 0 && (
                          <tr><td colSpan={5} className="center muted" style={{ padding: 16 }}>Chưa có chứng từ tài chính / VAT gắn trực tiếp.</td></tr>
                        )}
                        {linkedPayments.map(p => (
                          <tr key={`pmt-${p.paymentNo}`}>
                            <td><span className="badge info">Thanh toán</span></td>
                            <td className="mono"><b>{p.paymentNo}</b></td>
                            <td>{fmtDate(p.paymentDate || p.createdDate)}</td>
                            <td className="right mono">{fmtMoney(p.totalAmount ?? p.paymentAmount)}</td>
                            <td><StatusBadge value={p.paymentStatus} /></td>
                          </tr>
                        ))}
                        {linkedVats.map(v => (
                          <tr key={`vat-${v.htcInvoiceCode}`}>
                            <td><span className="badge success">Hóa đơn VAT</span></td>
                            <td className="mono"><b>{v.htcInvoiceCode}</b></td>
                            <td>{fmtDate(v.invoiceDate || v.createdDate)}</td>
                            <td className="right mono">{fmtMoney(v.totalAmount)}</td>
                            <td><StatusBadge value={v.vatHTCStatus} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </>
              )}
            </div>
          )}

          {/* TAB 4: Lịch sử luân chuyển */}
          {activeTab === 'history' && (
            <div className="dms-doc-panel">
              {isNew ? (
                <div className="muted" style={{ padding: 14 }}>Nhật ký luân chuyển vòng đời xe sẽ tự động ghi nhận ngay sau khi lưu hồ sơ.</div>
              ) : car ? (
                <>
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Dòng thời gian luân chuyển &amp; chứng từ liên quan</span>
                  </div>
                  <div className="dms-timeline" style={{ marginBottom: 16 }}>
                    <div className="dms-timeline-item done">
                      <div className="row">
                        <span className="dms-timeline-dot"><Check size={14} /></span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Khởi tạo phân bổ xe ({car.carId})</div>
                          <div className="muted">Đại lý: <b>{car.dealerCode || '—'}</b> · SO: <span className="mono">{car.soCode || '—'}</span></div>
                        </div>
                      </div>
                      <div className="mono muted">{fmtDateTime(car.createdDate)}</div>
                    </div>
                    <div className={`dms-timeline-item ${vinStr ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{vinStr ? <Check size={14} /> : '2'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Ghép số khung VIN thực tế</div>
                          <div className="muted">{vinStr ? `VIN: ${vinStr} · Kho: ${vinObj?.storageCodeCurrent || car.mapVINStorage || '—'}` : 'Chưa ghép số khung VIN'}</div>
                        </div>
                      </div>
                      <div className="mono muted">{fmtDate(car.mapVINDate || vinObj?.storeDate)}</div>
                    </div>
                    <div className={`dms-timeline-item ${car.flagCarDeliveryOrder === '1' ? 'done' : ''}`}>
                      <div className="row">
                        <span className="dms-timeline-dot">{car.flagCarDeliveryOrder === '1' ? <Check size={14} /> : '3'}</span>
                        <div>
                          <div style={{ fontWeight: 700 }}>Lệnh xuất xe (LXX) &amp; Vận chuyển</div>
                          <div className="muted">Cờ LXX: <b>{car.flagCarDeliveryOrder || '0'}</b> · Trạng thái giao: <StatusBadge value={car.deliveryStatus} /></div>
                        </div>
                      </div>
                      <Link to="/delivery-orders" className="btn ghost xs">Xem LXX →</Link>
                    </div>
                  </div>

                  {linkedDos.length > 0 && (
                    <>
                      <div className="section-h"><span>Lệnh xuất xe của đại lý {car.dealerCode}</span></div>
                      <div className="table-wrap">
                        <table>
                          <thead><tr><th>Số LXX</th><th>Địa chỉ giao</th><th>ĐV vận chuyển</th><th>Ngày tạo</th><th>Trạng thái</th></tr></thead>
                          <tbody>
                            {linkedDos.slice(0, 8).map(doRow => (
                              <tr key={doRow.deliveryOrderNo}>
                                <td>
                                  <Link className="dms-code-link" to={`/delivery-orders/${encodeURIComponent(doRow.deliveryOrderNo)}`}>{doRow.deliveryOrderNo}</Link>
                                </td>
                                <td>{doRow.deliveryAddress || '—'}</td>
                                <td>{doRow.transportCompanyName || 'VinaCore Logistics'}</td>
                                <td>{fmtDate(doRow.createdDate)}</td>
                                <td><StatusBadge value={doRow.deliveryOrderStatus} /></td>
                              </tr>
                            ))}
                          </tbody>
                        </table>
                      </div>
                    </>
                  )}
                </>
              ) : null}
            </div>
          )}
        </>
      )}

      {isNew && (
        <div className="dms-sticky-bar no-print">
          <span className="muted">Mã xe: <b className="mono">{form.carId}</b> · Giá thực: <b className="mono">{fmtMoney(form.unitPriceActual)}</b></span>
          <div className="row">
            <button type="button" className="btn gray sm" onClick={() => navigate('/vehicles')}>Hủy</button>
            <button type="button" className="btn sm" disabled={busy} onClick={handleCreate}>
              <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu hồ sơ xe'}
            </button>
          </div>
        </div>
      )}

      {mapModalOpen && car && (
        <PopupPickerModal
          type="availVin"
          title={`Chọn VIN để ghép cho xe ${car.carId} (${car.modelCode} / ${car.specCode})`}
          onClose={() => setMapModalOpen(false)}
          onSelect={async (vinRow) => {
            try {
              const vin = getPropCI(vinRow, 'vin')
              await api.carMapVin([{ carId: car.carId, vin }])
              flash(true, `Đã ghép VIN ${vin} vào xe ${car.carId}!`)
              await loadDetail()
            } catch (e) {
              flash(false, e.message)
            }
          }}
        />
      )}
    </div>
  )
}
