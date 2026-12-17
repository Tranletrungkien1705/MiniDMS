/**
 * VehiclesPage.jsx — Quản lý Kho xe đặt hàng (Car_Car) & Kho số khung thực tế (Car_VIN).
 * Mở Hồ sơ xe 4 tab toàn trang (/vehicles/:carId và /vehicles/new).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportTableFile, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'
import { InlineMediaPicker, InlineMediaPreview, buildVehicleSvgDataUrl } from '../utils/mediaHelpers'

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
    console.warn('Không thể lưu ảnh xe vào localStorage:', err)
  }
}

export default function VehiclesPage() {
  const [tab, setTab] = useState('cars')
  return (
    <div data-no-row-detail="true">
      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'cars' ? 'active' : ''}`} onClick={() => setTab('cars')}>
          Kho xe đặt hàng (Ghép VIN · Cập nhật trạng thái HQ)
        </button>
        <button type="button" className={`tab-btn ${tab === 'vins' ? 'active' : ''}`} onClick={() => setTab('vins')}>
          Kho số khung thực tế
        </button>
      </div>
      {tab === 'cars' ? <CarCarTab /> : <CarVinTab />}
    </div>
  )
}

function CarCarTab() {
  const navigate = useNavigate()
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', ModelCode: '', Page: 1, PageSize: 15 })
  const [selected, setSelected] = useState({})
  const [msg, setMsg] = useState(null)
  const [mapCar, setMapCar] = useState(null)
  const [mediaCar, setMediaCar] = useState(null)
  const [mediaVal, setMediaVal] = useState('')
  const [modelImg, setModelImg] = useState({})

  useEffect(() => {
    api.models().then(l => setModelImg(Object.fromEntries((l?.items || []).map(m => [m.modelCode, m.imageUrl])))).catch(() => {})
  }, [])

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.cars(f); setRows(Array.isArray(r?.items) ? r.items : []); setTotal(Number(r?.total || 0)) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportCars = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Danh sách xe phân phối',
        sheetName: 'DanhSachXe',
        fileName: `MiniDMS_CarCar.${fmt}`,
        columns: ['Mã xe', 'Số VIN', 'Đại lý', 'Dòng xe', 'Phiên bản', 'Màu', 'Đơn giá thực', 'Đã chậm thanh toán', 'Trạng thái'],
        rows: rows.map(r => {
          const vinStr = typeof r.vin === 'object' ? (r.vin?.vin || '') : (r.vin || '')
          return [r.carId, vinStr, r.dealerCode, r.modelCode, r.specCode, r.colorCode, r.unitPriceActual ?? r.unitPriceInit ?? 0, r.flagPmtDelayDone || '0', r.carStatus || r.flagActive]
        })
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Danh sách xe phân phối',
    onExportExcel: () => exportCars('xlsx'),
    onExportPdf: () => exportCars('pdf'),
  }, [rows])

  const selectedIds = Object.keys(selected).filter(k => selected[k])

  const batchFlagPmtDelay = async (val) => {
    if (selectedIds.length === 0) return flash(false, 'Chọn ít nhất 1 xe để cập nhật FlagPmtDelayDone.')
    try {
      const res = await api.carUpdateStatusHq({ items: selectedIds.map(carId => ({ carId, flagPmtDelayDone: val })) })
      flash(true, `Đã cập nhật FlagPmtDelayDone="${val}" cho ${res?.updatedCount ?? selectedIds.length} xe!`)
      setSelected({})
      load(filter)
    } catch (e) { flash(false, e.message) }
  }

  const openDossier = (carId) => {
    if (!carId) return
    navigate(`/vehicles/${encodeURIComponent(carId)}`)
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Danh sách xe</h2>
          <div className="muted">Quản lý mã xe · Ghép / Hủy ghép số khung VIN · Cập nhật hàng loạt trạng thái HQ (đã chậm thanh toán)</div>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" disabled={selectedIds.length === 0} onClick={() => batchFlagPmtDelay('1')}>
            Đánh dấu chậm thanh toán ({selectedIds.length})
          </button>
          <button type="button" className="btn sm" onClick={() => navigate('/vehicles/new')}>+ Tạo xe</button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        <div className="f-item">
          <label>Từ khóa (Mã xe / VIN / Mã đơn hàng)</label>
          <input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="CAR / VIN..." />
        </div>
        <div className="f-item" style={{ minWidth: 190 }}>
          <PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} />
        </div>
        <div className="f-item" style={{ minWidth: 180 }}>
          <PickerField label="Model" type="model" value={filter.ModelCode} onChange={v => setFilter({ ...filter, ModelCode: v })} />
        </div>
        <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th style={{ width: 34 }}>Chọn</th>
              <th>Ảnh xe</th>
              <th>Mã xe</th>
              <th>VIN đã ghép</th>
              <th>Đại lý</th>
              <th>Model / Spec / Màu</th>
              <th className="right">Đơn giá thực</th>
              <th>Chậm thanh toán</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={10} className="center muted" style={{ padding: 20 }}>Chưa có xe.</td></tr>}
            {rows.map(r => {
              const vinStr = typeof r.vin === 'object' ? (r.vin?.vin || '') : (r.vin || '')
              return (
                <tr key={r.carId} className="clickable" title="Nhấp đúp để mở Hồ sơ xe 4 tab toàn trang" onDoubleClick={() => openDossier(r.carId)}>
                  <td className="center" onClick={e => e.stopPropagation()}>
                    <input type="checkbox" checked={Boolean(selected[r.carId])}
                      onChange={e => setSelected({ ...selected, [r.carId]: e.target.checked })} />
                  </td>
                  <td>
                    <InlineMediaPreview
                      value={[modelImg[r.modelCode], readVehicleMedia(r.carId)].filter(Boolean).join('\n')}
                      fallbackCode={r.modelCode || r.carId}
                      fallbackSub={r.colorCode || ''}
                      compact
                    />
                  </td>
                  <td className="mono">
                    <Link className="dms-code-link" to={`/vehicles/${encodeURIComponent(r.carId)}`} onClick={e => e.stopPropagation()}>
                      {r.carId}
                    </Link>
                  </td>
                  <td className="mono">{vinStr || <span className="muted">Chưa ghép</span>}</td>
                  <td>{r.dealerCode}</td>
                  <td><b>{r.modelCode}</b> · {r.specCode} · {r.colorCode}</td>
                  <td className="right mono">{fmtMoney(r.unitPriceActual ?? r.unitPriceInit)}</td>
                  <td className="center"><StatusBadge value={r.flagPmtDelayDone || '0'} /></td>
                  <td><StatusBadge value={r.carStatus || r.flagActive} /></td>
                  <td>
                    <div className="row">
                      <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDossier(r.carId) }}>Xem chi tiết</button>
                      <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setMediaCar(r); setMediaVal(readVehicleMedia(r.carId) || modelImg[r.modelCode] || '') }}>Media</button>
                      {!vinStr ? (
                        <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setMapCar(r) }}>Ghép VIN</button>
                      ) : (
                        <button type="button" className="btn warning xs" onClick={async e => {
                          e.stopPropagation()
                          try { await api.carUnmapVin([r.carId]); flash(true, `Đã hủy ghép VIN xe ${r.carId}`); load(filter) }
                          catch (err) { flash(false, err.message) }
                        }}>Hủy VIN</button>
                      )}
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />

      {mapCar && (
        <PopupPickerModal
          type="availVin"
          title={`Chọn VIN để ghép cho xe ${mapCar.carId} (${mapCar.modelCode} / ${mapCar.specCode})`}
          onClose={() => setMapCar(null)}
          onSelect={async (vinRow) => {
            try {
              const vin = getPropCI(vinRow, 'vin')
              await api.carMapVin([{ carId: mapCar.carId, vin }])
              flash(true, `Đã ghép VIN ${vin} vào xe ${mapCar.carId}!`)
              load(filter)
            } catch (e) { flash(false, e.message) }
          }}
        />
      )}

      {mediaCar && (
        <Modal
          title={`Thư viện Ảnh / Video / PDF — Xe ${mediaCar.carId} (${mediaCar.modelCode})`}
          size="wide"
          onClose={() => setMediaCar(null)}
          footer={
            <>
              <button type="button" className="btn gray sm" onClick={() => setMediaCar(null)}>Đóng</button>
              <button type="button" className="btn sm" onClick={() => {
                writeVehicleMedia(mediaCar.carId, mediaVal)
                flash(true, `Đã lưu media cho xe ${mediaCar.carId}.`)
                setMediaCar(null)
              }}>Lưu Media</button>
            </>
          }
        >
          <InlineMediaPicker
            label="Ảnh, Video (.mp4/.webm) hoặc PDF hồ sơ xe (URL hoặc chọn tệp data: URI)"
            value={mediaVal}
            fallbackCode={mediaCar.modelCode || mediaCar.carId}
            onChange={setMediaVal}
          />
        </Modal>
      )}
    </div>
  )
}

function CarVinTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', ModelCode: '', Page: 1, PageSize: 15 })
  const [showCreate, setShowCreate] = useState(false)
  const [detailVin, setDetailVin] = useState(null)
  const [msg, setMsg] = useState(null)
  const [modelImg, setModelImg] = useState({})

  useEffect(() => {
    api.models().then(l => setModelImg(Object.fromEntries((l?.items || []).map(m => [m.modelCode, m.imageUrl])))).catch(() => {})
  }, [])

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.vins(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page, filter.PageSize])

  const exportVins = async (fmt) => {
    try {
      await exportTableFile(fmt, {
        title: 'Kho số khung thực tế (Car_VIN)',
        sheetName: 'SoKhung',
        fileName: `MiniDMS_CarVIN.${fmt}`,
        columns: ['VIN', 'Số máy', 'Model', 'Spec', 'Màu', 'Kho hiện tại', 'Ngày lưu kho', 'Ngày CQ', 'Trạng thái'],
        rows: rows.map(r => [r.vin, r.engineNo || '', r.modelCode, r.specCode, r.colorCode, r.storageCodeCurrent || r.storageCodeInit || '', fmtDate(r.storeDate), fmtDate(r.cqStartDate), r.flagActive])
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Kho số khung thực tế (Car_VIN)',
    onExportExcel: () => exportVins('xlsx'),
    onExportPdf: () => exportVins('pdf'),
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Kho số khung thực tế (Car_VIN)</h2>
          <div className="muted">Quản lý số khung, số máy, ngày CQ, ngày lưu kho, kho hiện tại</div>
        </div>
        <div className="row">
          <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Nhập VIN mới</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>VIN / Số máy</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 180 }}><PickerField label="Model" type="model" value={filter.ModelCode} onChange={v => setFilter({ ...filter, ModelCode: v })} /></div>
        <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Ảnh xe</th><th>VIN</th><th>Số máy</th><th>Model / Spec / Màu</th><th>Kho hiện tại</th><th>Ngày lưu kho</th><th>Ngày CQ</th><th>Trạng thái</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có số khung nào phù hợp bộ lọc.</td></tr>}
            {rows.map(r => {
              const fallback = buildVehicleSvgDataUrl(r.modelCode, r.colorCode)
              return (
              <tr key={r.vin} className="clickable" title="Nhấp đúp để xem chi tiết VIN" onDoubleClick={() => setDetailVin(r.vin)}>
                <td>
                  <img
                    src={modelImg[r.modelCode] || fallback}
                    alt={r.modelCode || r.vin}
                    style={{ width: 52, height: 34, objectFit: 'cover', borderRadius: 6, border: '1px solid #cbd5e1', display: 'block' }}
                    onError={(e) => { e.currentTarget.onerror = null; e.currentTarget.src = fallback }}
                  />
                </td>
                <td className="mono"><b>{r.vin}</b></td>
                <td className="mono">{r.engineNo || '—'}</td>
                <td><b>{r.modelCode}</b> · {r.specCode} · {r.colorCode}</td>
                <td>{r.storageCodeCurrent || r.storageCodeInit || '—'}</td>
                <td>{fmtDate(r.storeDate)}</td>
                <td>{fmtDate(r.cqStartDate)}</td>
                <td><StatusBadge value={r.flagActive} /></td>
              </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} onPageSize={ps => setFilter({ ...filter, Page: 1, PageSize: ps })} />
      {showCreate && <VinCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã nhập số khung thành công!'); load(filter) }} />}
      {detailVin && <VinDetailModal vin={detailVin} onClose={() => setDetailVin(null)} />}
    </div>
  )
}

function VinDetailModal({ vin, onClose }) {
  const [v, setV] = useState(null)
  const [err, setErr] = useState('')
  useEffect(() => { api.get('/car-vins', vin).then(setV).catch(e => setErr(e.message)) }, [vin])

  return (
    <Modal title={`Chi tiết Số khung VIN: ${vin}`} size="wide" onClose={onClose}
      footer={<button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>}>
      {err && <Flash msg={{ ok: false, text: err }} />}
      {!v ? <div className="muted">Đang tải thông tin VIN...</div> : (
        <div className="dl">
          <div className="dl-item"><span className="k">Số khung VIN</span><span className="v mono">{v.vin}</span></div>
          <div className="dl-item"><span className="k">Số máy (EngineNo)</span><span className="v mono">{v.engineNo || '—'}</span></div>
          <div className="dl-item"><span className="k">Model / Spec / Màu</span><span className="v">{v.modelCode} · {v.specCode} · {v.colorCode}</span></div>
          <div className="dl-item"><span className="k">ActualSpec / Năm SX</span><span className="v">{v.actualSpec || '—'} · {v.productionYearActual || v.vinYear || '—'}</span></div>
          <div className="dl-item"><span className="k">Kho nhập / Kho hiện tại</span><span className="v">{v.storageCodeInit || '—'} → <b>{v.storageCodeCurrent || '—'}</b></span></div>
          <div className="dl-item"><span className="k">Ngày lưu kho / CQ / Thông quan</span><span className="v">{fmtDate(v.storeDate)} · {fmtDate(v.cqStartDate)} · {fmtDate(v.customsClearanceDate)}</span></div>
          <div className="dl-item"><span className="k">Giá TCG / T-Invoice</span><span className="v mono">{fmtMoney(v.tcgUnitPrice)} / {fmtMoney(v.tInvoicePrice)}</span></div>
          <div className="dl-item"><span className="k">Trạng thái hồ sơ / Cấm bán</span><span className="v">{v.documentsStatus || '—'} · {v.typeCB || '—'}</span></div>
          <div className="dl-item"><span className="k">NH cầm cố / Trạng thái</span><span className="v">{v.mortageBankCode || '—'} · <StatusBadge value={v.flagActive} /></span></div>
        </div>
      )}
    </Modal>
  )
}

function VinCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    vin: `RLU${Date.now().toString().slice(-14)}`,
    engineNo: `G4FL${Date.now().toString().slice(-6)}`,
    modelCode: '', specCode: '', colorCode: '',
    storageCodeInit: '', storageCodeCurrent: '',
    storeDate: todayIso(), cqStartDate: todayIso(), flagActive: '1'
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try { await api.vinCreate(f); onSaved() }
    catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Nhập mới Số khung (Car_VIN)" size="wide" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="vin-form" className="btn" disabled={saving}>Lưu VIN</button></>}>
      <form id="vin-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>VIN (17 ký tự) *</label><input required value={f.vin} onChange={e => setF({ ...f, vin: e.target.value })} /></div>
          <div><label>Số máy (EngineNo)</label><input value={f.engineNo} onChange={e => setF({ ...f, engineNo: e.target.value })} /></div>
          <PickerField label="Model" type="model" required value={f.modelCode} onChange={v => setF({ ...f, modelCode: v })} />
          <PickerField label="Spec" type="spec" required value={f.specCode} onChange={v => setF({ ...f, specCode: v })}
            onPickRow={r => setF(p => ({ ...p, modelCode: getPropCI(r, 'modelCode') || p.modelCode }))} />
          <PickerField label="Màu" type="color" required value={f.colorCode} onChange={v => setF({ ...f, colorCode: v })} />
          <PickerField label="Kho nhập" type="storage" value={f.storageCodeInit} onChange={v => setF({ ...f, storageCodeInit: v, storageCodeCurrent: v })} />
          <div><label>Ngày nhập kho</label><input type="date" value={f.storeDate} onChange={e => setF({ ...f, storeDate: e.target.value })} /></div>
          <div><label>Ngày cấp CQ</label><input type="date" value={f.cqStartDate} onChange={e => setF({ ...f, cqStartDate: e.target.value })} /></div>
        </div>
      </form>
    </Modal>
  )
}
