import React, { useEffect, useState } from 'react'
import { api, fmtDate, fmtMoney, todayIso } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'

export default function VehiclesPage() {
  const [tab, setTab] = useState('cars')
  return (
    <div>
      <div className="tabs">
        <button className={`tab-btn ${tab === 'cars' ? 'active' : ''}`} onClick={() => setTab('cars')}>
          Kho xe đặt hàng (Car_Car · Ghép VIN · UpdateStatusHQ)
        </button>
        <button className={`tab-btn ${tab === 'vins' ? 'active' : ''}`} onClick={() => setTab('vins')}>
          Kho số khung thực tế (Car_VIN)
        </button>
      </div>
      {tab === 'cars' ? <CarCarTab /> : <CarVinTab />}
    </div>
  )
}

function CarCarTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', DealerCode: '', ModelCode: '', Page: 1, PageSize: 15 })
  const [selected, setSelected] = useState({})
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [mapCar, setMapCar] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.cars(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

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

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Danh sách xe (Car_Car)</h2>
          <div className="muted">Quản lý CarId · Ghép / Hủy ghép số khung VIN · Batch UpdateStatusHQ (FlagPmtDelayDone)</div>
        </div>
        <div className="row">
          <button className="btn ghost sm" disabled={selectedIds.length === 0} onClick={() => batchFlagPmtDelay('1')}>
            Đánh dấu PmtDelayDone=1 ({selectedIds.length})
          </button>
          <button className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo xe Car_Car</button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        <div className="f-item">
          <label>Từ khóa (CarId / VIN / SOCode)</label>
          <input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} placeholder="CAR / VIN..." />
        </div>
        <div className="f-item" style={{ minWidth: 190 }}>
          <PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} />
        </div>
        <div className="f-item" style={{ minWidth: 180 }}>
          <PickerField label="Model" type="model" value={filter.ModelCode} onChange={v => setFilter({ ...filter, ModelCode: v })} />
        </div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th style={{ width: 34 }}>Chọn</th>
              <th>CarId</th>
              <th>VIN đã ghép</th>
              <th>Đại lý</th>
              <th>Model / Spec / Màu</th>
              <th className="right">Đơn giá thực</th>
              <th>PmtDelayDone</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có xe.</td></tr>}
            {rows.map(r => {
              const vinStr = typeof r.vin === 'object' ? (r.vin?.vin || '') : (r.vin || '')
              return (
              <tr key={r.carId}>
                <td className="center">
                  <input type="checkbox" checked={Boolean(selected[r.carId])}
                    onChange={e => setSelected({ ...selected, [r.carId]: e.target.checked })} />
                </td>
                <td className="mono"><b>{r.carId}</b></td>
                <td className="mono">{vinStr || <span className="muted">Chưa ghép</span>}</td>
                <td>{r.dealerCode}</td>
                <td><b>{r.modelCode}</b> · {r.specCode} · {r.colorCode}</td>
                <td className="right mono">{fmtMoney(r.unitPriceActual ?? r.unitPriceInit)}</td>
                <td className="center"><StatusBadge value={r.flagPmtDelayDone || '0'} /></td>
                <td><StatusBadge value={r.carStatus || r.flagActive} /></td>
                <td>
                  <div className="row">
                    {!vinStr ? (
                      <button className="btn ghost xs" onClick={() => setMapCar(r)}>Ghép VIN</button>
                    ) : (
                      <button className="btn warning xs" onClick={async () => {
                        try { await api.carUnmapVin([r.carId]); flash(true, `Đã hủy ghép VIN xe ${r.carId}`); load(filter) }
                        catch (e) { flash(false, e.message) }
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
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />

      {showCreate && (
        <CarCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã thêm xe Car_Car thành công!'); load(filter) }} />
      )}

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
    </div>
  )
}

function CarCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    carId: `CAR-${Date.now().toString().slice(-6)}`,
    dealerCode: '', modelCode: '', specCode: '', colorCode: '',
    soCode: '', unitPriceInit: 620000000, unitPriceActual: 620000000, deliveryStatus: 'P', flagCarDeliveryOrder: '0', flagActive: '1'
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      await api.carCreate({ ...f, unitPriceInit: Number(f.unitPriceInit), unitPriceActual: Number(f.unitPriceActual) })
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Thêm xe mới (Car_Car)" size="wide" onClose={onClose}
      footer={<><button type="button" className="btn gray" onClick={onClose}>Hủy</button><button type="submit" form="car-form" className="btn" disabled={saving}>Lưu xe</button></>}>
      <form id="car-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>CarId *</label><input required value={f.carId} onChange={e => setF({ ...f, carId: e.target.value })} /></div>
          <PickerField label="Đại lý" type="dealer" required value={f.dealerCode} onChange={v => setF({ ...f, dealerCode: v })} />
          <PickerField label="Model" type="model" required value={f.modelCode} onChange={v => setF({ ...f, modelCode: v })} />
          <PickerField label="Spec" type="spec" required value={f.specCode} onChange={v => setF({ ...f, specCode: v })}
            onPickRow={r => setF(p => ({ ...p, modelCode: getPropCI(r, 'modelCode') || p.modelCode }))} />
          <PickerField label="Màu" type="color" required value={f.colorCode} onChange={v => setF({ ...f, colorCode: v })} />
          <div><label>Số SO (nếu có)</label><input value={f.soCode} onChange={e => setF({ ...f, soCode: e.target.value })} /></div>
          <div><label>Đơn giá niêm yết</label><input type="number" value={f.unitPriceInit} onChange={e => setF({ ...f, unitPriceInit: e.target.value })} /></div>
          <div><label>Đơn giá thực</label><input type="number" value={f.unitPriceActual} onChange={e => setF({ ...f, unitPriceActual: e.target.value })} /></div>
          <div>
            <label>Trạng thái giao xe</label>
            <select value={f.deliveryStatus} onChange={e => setF({ ...f, deliveryStatus: e.target.value })}>
              <option value="P">P — Sẵn sàng xuất kho (LXX)</option>
              <option value="N">N — Chưa đủ ĐK xuất kho</option>
            </select>
          </div>
        </div>
      </form>
    </Modal>
  )
}

function CarVinTab() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ KeyWord: '', ModelCode: '', Page: 1, PageSize: 15 })
  const [showCreate, setShowCreate] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }
  const load = async (f = filter) => {
    try { const r = await api.vins(f); setRows(r.items); setTotal(r.total) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(filter) }, [filter.Page])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Kho số khung thực tế (Car_VIN)</h2>
          <div className="muted">Quản lý số khung, số máy, ngày CQ, ngày lưu kho, kho hiện tại</div>
        </div>
        <button className="btn sm" onClick={() => setShowCreate(true)}>+ Nhập VIN mới</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="filter-bar">
        <div className="f-item"><label>VIN / Số máy</label><input value={filter.KeyWord} onChange={e => setFilter({ ...filter, KeyWord: e.target.value })} /></div>
        <div className="f-item" style={{ minWidth: 180 }}><PickerField label="Model" type="model" value={filter.ModelCode} onChange={v => setFilter({ ...filter, ModelCode: v })} /></div>
        <button className="btn sm" onClick={() => { const nf = { ...filter, Page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>VIN</th><th>Số máy</th><th>Model / Spec / Màu</th><th>Kho hiện tại</th><th>Ngày lưu kho</th><th>Ngày CQ</th><th>Trạng thái</th></tr></thead>
          <tbody>
            {rows.map(r => (
              <tr key={r.vin}>
                <td className="mono"><b>{r.vin}</b></td>
                <td className="mono">{r.engineNo || '—'}</td>
                <td><b>{r.modelCode}</b> · {r.specCode} · {r.colorCode}</td>
                <td>{r.storageCodeCurrent || r.storageCodeInit || '—'}</td>
                <td>{fmtDate(r.storeDate)}</td>
                <td>{fmtDate(r.cqStartDate)}</td>
                <td><StatusBadge value={r.flagActive} /></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={filter.Page} pageSize={filter.PageSize} total={total} onPage={p => setFilter({ ...filter, Page: p })} />
      {showCreate && <VinCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã nhập số khung Car_VIN thành công!'); load(filter) }} />}
    </div>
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
