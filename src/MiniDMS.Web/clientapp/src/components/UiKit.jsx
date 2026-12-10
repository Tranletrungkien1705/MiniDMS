import React, { useEffect, useRef, useState } from 'react'
import { lookups } from '../api'
import { viFieldLabel } from '../data/catalogRegistry'

export function Flash({ msg, onClose }) {
  if (!msg) return null
  return (
    <div className={`flash ${msg.ok ? 'ok' : 'err'}`} role="alert">
      <span>{msg.text}</span>
      {onClose && <button className="btn xs gray" onClick={onClose}>×</button>}
    </div>
  )
}

export function StatusBadge({ value }) {
  const v = String(value ?? '').toUpperCase()
  const map = {
    P: ['warning', 'Chờ duyệt (P)'],
    A: ['success', 'Đã duyệt (A)'],
    A1: ['info', 'Duyệt cấp 1 (A1)'],
    A2: ['success', 'Duyệt cấp 2 (A2)'],
    F: ['primary', 'Hoàn tất (F)'],
    C: ['dark', 'Đã hủy (C)'],
    R: ['danger', 'Từ chối (R)'],
    '1': ['success', 'Hoạt động (1)'],
    '0': ['danger', 'Ngưng (0)'],
    ISSUED: ['success', 'Đã phát hành'],
    DRAFT: ['warning', 'Nháp'],
    NEW: ['warning', 'Mới tạo'],
    U: ['info', 'Ngoài KH (U)'],
    P_PLAN: ['primary', 'Theo KH (P)'],
  }
  const [css, text] = map[v] || ['secondary', value || '—']
  return <span className={`badge ${css}`}>{text}</span>
}

export function Modal({ title, onClose, size = '', top = false, footer, children }) {
  const downOnBackdrop = useRef(false)
  useEffect(() => {
    const onKey = (e) => {
      if (e.key === 'Escape') onClose?.()
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onClose])

  return (
    <div
      className={`modal-bg ${top ? 'top' : ''}`}
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
      role="dialog"
      aria-modal="true"
      aria-label={title}
    >
      <div className={`modal ${size}`}>
        <div className="modal-head">
          <h2>{title}</h2>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </div>
        <div className="modal-body">{children}</div>
        {footer && <div className="modal-foot">{footer}</div>}
      </div>
    </div>
  )
}

export function Pager({ page, pageSize, total, onPage, onPageSize }) {
  const size = pageSize || 15
  const pages = Math.max(1, Math.ceil((total || 0) / size))
  const sizeChoices = [15, 25, 50]
  if (!sizeChoices.includes(size)) sizeChoices.push(size)
  sizeChoices.sort((a, b) => a - b)

  return (
    <div className="pager">
      <span>Tổng <b>{total}</b> bản ghi · Trang <b>{page}/{pages}</b></span>
      <div className="row">
        {onPageSize && (
          <select
            aria-label="Số dòng mỗi trang"
            value={size}
            onChange={e => onPageSize(Number(e.target.value))}
            style={{ width: 'auto', padding: '4px 8px', fontSize: 12.5 }}
          >
            {sizeChoices.map(n => (
              <option key={n} value={n}>{n} dòng/trang</option>
            ))}
          </select>
        )}
        <button type="button" className="btn sm gray" disabled={page <= 1} onClick={() => onPage(page - 1)}>← Trước</button>
        <button type="button" className="btn sm gray" disabled={page >= pages} onClick={() => onPage(page + 1)}>Sau →</button>
      </div>
    </div>
  )
}

// Config for every reusable Popup Picker across MiniDMS
export const PICKER_CONFIGS = {
  dealer: {
    title: 'Chọn Đại lý (Mst_Dealer)',
    fetch: lookups.dealers,
    keyField: 'dealerCode',
    labelField: 'dealerName',
    cols: [
      { k: 'dealerCode', l: 'Mã ĐL' },
      { k: 'dealerName', l: 'Tên đại lý' },
      { k: 'provinceCode', l: 'Tỉnh' },
      { k: 'dealerType', l: 'Loại ĐL' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  model: {
    title: 'Chọn Dòng xe (Mst_CarModel)',
    fetch: lookups.models,
    keyField: 'modelCode',
    labelField: 'modelName',
    cols: [
      { k: 'modelCode', l: 'Mã Model' },
      { k: 'modelName', l: 'Tên Model' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  spec: {
    title: 'Chọn Phiên bản xe (Mst_CarSpec)',
    fetch: lookups.specs,
    keyField: 'specCode',
    labelField: 'specDescription',
    cols: [
      { k: 'specCode', l: 'Mã Spec' },
      { k: 'modelCode', l: 'Model' },
      { k: 'specDescription', l: 'Mô tả Spec' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  color: {
    title: 'Chọn Màu xe (Mst_CarColor)',
    fetch: lookups.colors,
    keyField: 'colorCode',
    labelField: 'colorExtNameVN',
    cols: [
      { k: 'colorCode', l: 'Mã màu' },
      { k: 'colorExtNameVN', l: 'Màu ngoại thất (VN)' },
      { k: 'colorExtNameEN', l: 'Màu (EN)' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  bank: {
    title: 'Chọn Ngân hàng (Mst_Bank)',
    fetch: lookups.banks,
    keyField: 'bankCode',
    labelField: 'bankName',
    cols: [
      { k: 'bankCode', l: 'Mã NH' },
      { k: 'bankName', l: 'Tên ngân hàng' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  province: {
    title: 'Chọn Tỉnh / Thành phố (Mst_Province)',
    fetch: lookups.provinces,
    keyField: 'provinceCode',
    labelField: 'provinceName',
    cols: [
      { k: 'provinceCode', l: 'Mã tỉnh' },
      { k: 'provinceName', l: 'Tên tỉnh/TP' },
      { k: 'areaCode', l: 'Vùng' },
    ]
  },
  district: {
    title: 'Chọn Quận / Huyện (Mst_District)',
    fetch: lookups.districts,
    keyField: 'districtCode',
    labelField: 'districtName',
    cols: [
      { k: 'districtCode', l: 'Mã huyện' },
      { k: 'districtName', l: 'Tên quận/huyện' },
      { k: 'provinceCode', l: 'Tỉnh' },
    ]
  },
  storage: {
    title: 'Chọn Kho xe (Mst_Storage)',
    fetch: lookups.storages,
    keyField: 'storageCode',
    labelField: 'storageName',
    cols: [
      { k: 'storageCode', l: 'Mã kho' },
      { k: 'storageName', l: 'Tên kho' },
      { k: 'storageType', l: 'Loại kho' },
    ]
  },
  transporter: {
    title: 'Chọn Đơn vị vận chuyển (Mst_Transporter)',
    fetch: lookups.transporters,
    keyField: 'transporterCode',
    labelField: 'transporterName',
    cols: [
      { k: 'transporterCode', l: 'Mã ĐVVC' },
      { k: 'transporterName', l: 'Tên đơn vị vận chuyển' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  car: {
    title: 'Chọn Xe trong kho (Car_Car)',
    fetch: lookups.cars,
    keyField: 'carId',
    labelField: 'vin',
    cols: [
      { k: 'carId', l: 'CarId' },
      { k: 'vin', l: 'VIN' },
      { k: 'dealerCode', l: 'Đại lý' },
      { k: 'modelCode', l: 'Model' },
      { k: 'specCode', l: 'Spec' },
      { k: 'colorCode', l: 'Màu' },
      { k: 'unitPriceActual', l: 'Giá xe' },
    ]
  },
  deliverableCar: {
    title: 'Chọn Xe đủ điều kiện xuất kho (DeliveryStatus = P)',
    fetch: lookups.deliverableCars,
    keyField: 'carId',
    labelField: 'vin',
    cols: [
      { k: 'carId', l: 'CarId' },
      { k: 'vin', l: 'VIN' },
      { k: 'dealerCode', l: 'Đại lý' },
      { k: 'modelCode', l: 'Model' },
      { k: 'specCode', l: 'Spec' },
      { k: 'colorCode', l: 'Màu' },
      { k: 'deliveryStatus', l: 'TT Giao' },
    ]
  },
  vin: {
    title: 'Chọn Số khung VIN (Car_VIN)',
    fetch: lookups.vins,
    keyField: 'vin',
    labelField: 'modelCode',
    cols: [
      { k: 'vin', l: 'VIN' },
      { k: 'modelCode', l: 'Model' },
      { k: 'specCode', l: 'Spec' },
      { k: 'colorCode', l: 'Màu' },
      { k: 'engineNo', l: 'Số máy' },
      { k: 'storageCodeCurrent', l: 'Kho' },
    ]
  },
  availVin: {
    title: 'Chọn VIN trống để ghép xe (Car_VIN Avail)',
    fetch: lookups.availVins,
    keyField: 'vin',
    labelField: 'modelCode',
    cols: [
      { k: 'vin', l: 'VIN' },
      { k: 'modelCode', l: 'Model' },
      { k: 'specCode', l: 'Spec' },
      { k: 'colorCode', l: 'Màu' },
      { k: 'storageCodeCurrent', l: 'Kho' },
    ]
  },
  customer: {
    title: 'Chọn Khách hàng đại lý (Dls_DealerCustomer)',
    fetch: lookups.dealerCustomers,
    keyField: 'customerCode',
    labelField: 'fullName',
    cols: [
      { k: 'customerCode', l: 'Mã KH' },
      { k: 'fullName', l: 'Họ tên' },
      { k: 'phoneNo', l: 'SĐT' },
      { k: 'dealerCode', l: 'Đại lý' },
      { k: 'address', l: 'Địa chỉ' },
    ]
  },
  sysUser: {
    title: 'Chọn Người dùng (Sys_User)',
    fetch: lookups.sysUsers,
    keyField: 'userCode',
    labelField: 'userName',
    cols: [
      { k: 'userCode', l: 'UserCode' },
      { k: 'userName', l: 'Họ tên' },
      { k: 'dealerCode', l: 'Đại lý' },
      { k: 'email', l: 'Email' },
    ]
  },
  contract: {
    title: 'Chọn Hợp đồng đại lý (Ct_DealerContract)',
    fetch: lookups.dealerContracts,
    keyField: 'dlrCtrNo',
    labelField: 'dealerCode',
    cols: [
      { k: 'dlrCtrNo', l: 'Số HĐ' },
      { k: 'dealerCode', l: 'Đại lý' },
      { k: 'bankCodeMD', l: 'Ngân hàng' },
      { k: 'dlrCtrStatus', l: 'Trạng thái' },
    ]
  }
}

export function getPropCI(obj, key) {
  if (!obj || !key) return undefined
  let val = obj[key]
  if (val === undefined) {
    const low = key.toLowerCase()
    for (const k of Object.keys(obj)) {
      if (k.toLowerCase() === low) { val = obj[k]; break }
    }
  }
  if (val && typeof val === 'object') {
    return val.vin ?? val.carId ?? val.code ?? val.name ?? ''
  }
  return val
}

export function PopupPickerModal({ type, multi = false, onSelect, onClose, title }) {
  const cfg = PICKER_CONFIGS[type]
  const [q, setQ] = useState('')
  const [rows, setRows] = useState([])
  const [loading, setLoading] = useState(true)
  const [err, setErr] = useState('')
  const [picked, setPicked] = useState({})

  const load = async (kw = q) => {
    setLoading(true); setErr('')
    try {
      const r = await cfg.fetch(kw)
      setRows(r.items || [])
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load('') }, [type])

  const toggle = (row) => {
    const k = String(getPropCI(row, cfg.keyField) ?? '')
    setPicked(prev => {
      const next = { ...prev }
      if (next[k]) delete next[k]
      else next[k] = row
      return next
    })
  }

  const confirmMulti = () => {
    const arr = Object.values(picked)
    if (arr.length > 0) onSelect(arr)
    onClose()
  }

  return (
    <Modal
      title={title || cfg.title}
      size="wide"
      top
      onClose={onClose}
      footer={multi ? (
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>Đã chọn: <b>{Object.keys(picked).length}</b> dòng</span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="button" className="btn" disabled={Object.keys(picked).length === 0} onClick={confirmMulti}>
            Áp dụng ({Object.keys(picked).length})
          </button>
        </>
      ) : null}
    >
      <div className="toolbar">
        <input
          style={{ flex: 1 }}
          placeholder="Nhập mã / tên để lọc nhanh..."
          value={q}
          onChange={e => setQ(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && load(q)}
          autoFocus
        />
        <button type="button" className="btn sm" onClick={() => load(q)}>Tìm kiếm</button>
      </div>
      {err && <Flash msg={{ ok: false, text: err }} />}
      <div className="table-wrap" style={{ maxHeight: 420, overflowY: 'auto' }}>
        <table>
          <thead>
            <tr>
              {multi && <th style={{ width: 34 }}>Chọn</th>}
              {cfg.cols.map(c => <th key={c.k}>{c.l}</th>)}
              {!multi && <th style={{ width: 76 }}>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Đang tải dữ liệu thực từ API...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Không có dữ liệu phù hợp.</td></tr>}
            {!loading && rows.map((row, idx) => {
              const kv = String(getPropCI(row, cfg.keyField) ?? idx)
              const isSel = Boolean(picked[kv])
              return (
                <tr key={kv + '_' + idx} className="clickable" onClick={() => multi ? toggle(row) : (onSelect(row), onClose())}>
                  {multi && <td className="center"><input type="checkbox" checked={isSel} onChange={() => toggle(row)} onClick={e => e.stopPropagation()} /></td>}
                  {cfg.cols.map(c => <td key={c.k} className={c.k === cfg.keyField ? 'mono' : ''}>{String(getPropCI(row, c.k) ?? '—')}</td>)}
                  {!multi && (
                    <td>
                      <button type="button" className="btn xs" onClick={e => { e.stopPropagation(); onSelect(row); onClose() }}>Chọn</button>
                    </td>
                  )}
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </Modal>
  )
}

export function PickerField({ label, type, value, onChange, onPickRow, placeholder, required, readOnly }) {
  const [open, setOpen] = useState(false)
  const cfg = PICKER_CONFIGS[type]
  return (
    <div>
      {label && <label>{label}{required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>}
      <div className="picker-box">
        <input
          value={value ?? ''}
          onChange={e => onChange(e.target.value)}
          placeholder={placeholder || `Nhập hoặc chọn ${label || type}...`}
          readOnly={readOnly}
          required={required}
        />
        <button type="button" className="btn ghost sm" title={`Mở popup chọn ${cfg?.title || type}`} onClick={() => setOpen(true)}>
          Chọn
        </button>
      </div>
      {open && (
        <PopupPickerModal
          type={type}
          onClose={() => setOpen(false)}
          onSelect={(row) => {
            const val = getPropCI(row, cfg.keyField) ?? ''
            onChange(String(val))
            if (onPickRow) onPickRow(row)
          }}
        />
      )}
    </div>
  )
}

// Nhấp đúp một dòng bảng -> modal chi tiết (chỉ đọc). Dùng: const [rowProps, detailModal] = useRowDetail(); <tr {...rowProps(r)}> ... {detailModal}
export function useRowDetail(title = 'Chi tiết') {
  const [row, setRow] = useState(null)
  const rowProps = (r) => ({ className: 'clickable', title: 'Nhấp đúp để xem chi tiết', onDoubleClick: () => setRow(r) })
  const modal = row && (
    <Modal title={title} onClose={() => setRow(null)} footer={<button type="button" className="btn gray" onClick={() => setRow(null)}>Đóng</button>}>
      <table><tbody>
        {Object.entries(row).filter(([, v]) => v === null || typeof v !== 'object').map(([k, v]) => (
          <tr key={k}><th style={{ width: '35%' }}>{viFieldLabel(k)}</th><td>{v === null || v === '' ? '—' : String(v)}</td></tr>
        ))}
      </tbody></table>
    </Modal>
  )
  return [rowProps, modal]
}
