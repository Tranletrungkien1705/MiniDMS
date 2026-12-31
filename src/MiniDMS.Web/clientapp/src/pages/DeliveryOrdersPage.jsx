/**
 * Delivery order queue: same native read/detail/create/export contracts, truthful page ownership.
 */
import React, { useEffect, useLayoutEffect, useRef, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { api, downloadCsv, exportTableFile, fetchAllPages, fmtDate } from '../api'
import { viStatus } from '../data/catalogRegistry'
import { Flash, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'
import './delivery-orders-workspace.css'

export const DELIVERY_FILTERS = { KeyWord: '', DealerCode: '', DeliveryOrderStatus: '' }
export const DELIVERY_STATUSES = [
  ['P', 'Chờ duyệt'], ['A', 'Đã duyệt'], ['A1', 'Đã duyệt cấp 1'], ['A2', 'Đã duyệt cấp 2'],
  ['F', 'Hoàn tất'], ['R', 'Từ chối'], ['C', 'Đã hủy']
]
const sizes = [15, 25, 50]
const pos = v => Number.isSafeInteger(v) && v > 0
const field = (obj, name) => {
  if (!obj || typeof obj !== 'object' || Array.isArray(obj)) return undefined
  const keys = Object.keys(obj).filter(k => k.toLowerCase() === name.toLowerCase())
  return keys.length === 1 ? obj[keys[0]] : undefined
}
const str = v => typeof v === 'string' ? v : ''
export const validDeliveryStatus = v => DELIVERY_STATUSES.some(([code]) => code === v)
export const normalizedDeliveryFilters = f => ({
  KeyWord: str(f?.KeyWord).trim(),
  DealerCode: str(f?.DealerCode).trim(),
  DeliveryOrderStatus: str(f?.DeliveryOrderStatus)
})
export const sameDeliveryFilters = (a, b) => {
  const x = normalizedDeliveryFilters(a), y = normalizedDeliveryFilters(b)
  return x.KeyWord === y.KeyWord && x.DealerCode === y.DealerCode && x.DeliveryOrderStatus === y.DeliveryOrderStatus
}
export const sameDeliveryQuery = (a, b) => sameDeliveryFilters(a, b) && a?.Page === b?.Page && a?.PageSize === b?.PageSize
export const deliveryExportQuery = f => {
  const a = normalizedDeliveryFilters(f)
  return { DeliveryOrderNo: a.KeyWord, DealerCode: a.DealerCode, DeliveryOrderStatus: a.DeliveryOrderStatus }
}
export const validDeliveryQuery = q => Boolean(q && pos(q.Page) && pos(q.PageSize) &&
  (q.DeliveryOrderStatus === '' || validDeliveryStatus(q.DeliveryOrderStatus)))
export const deliveryRouteKey = () => window.location.pathname + window.location.search + window.location.hash

// The original endpoint returns PagedResult<CarDeliveryOrder>. Do not let the generic list fallback
// turn HTTP 200 with an invalid body, a wrong page or ambiguous native identities into an empty ledger.
export function deliveryPageReceipt(raw, query) {
  if (!validDeliveryQuery(query)) return null
  const items = field(raw, 'items'), total = field(raw, 'totalCount')
  const size = Math.min(query.PageSize, 200), index = query.Page - 1
  if (!Array.isArray(items) || !Number.isSafeInteger(total) || total < 0 ||
      field(raw, 'pageIndex') !== index || field(raw, 'pageSize') !== size ||
      field(raw, 'pageCount') !== Math.ceil(total / size) ||
      items.length !== Math.min(size, Math.max(0, total - index * size))) return null
  const ids = new Set(), codes = new Set(), rows = []
  let org = null
  for (const row of items) {
    const id = field(row, 'id'), code = field(row, 'deliveryOrderNo'), rawOrg = field(row, 'orgId')
    if (!pos(id) || ids.has(id) || typeof code !== 'string' || !code || code !== code.trim() ||
        code.length > 50 || /[\u0000-\u001f\u007f]/.test(code) || codes.has(code) ||
        typeof rawOrg !== 'string' || !/^[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}$/i.test(rawOrg) ||
        rawOrg === '00000000-0000-0000-0000-000000000000') return null
    if (org !== null && org !== rawOrg.toLowerCase()) return null
    org = rawOrg.toLowerCase(); ids.add(id); codes.add(code)
    const status = str(field(row, 'deliveryOrderStatus'))
    if (query.DeliveryOrderStatus && status !== query.DeliveryOrderStatus) return null
    rows.push({
      deliveryOrderNo: code, dealerCode: str(field(row, 'dealerCode')),
      md_DealerName: str(field(row, 'md_DealerName')), deliveryAddress: str(field(row, 'deliveryAddress')),
      transportCompanyName: str(field(row, 'transportCompanyName')), createdDate: str(field(row, 'createdDate')),
      deliveryOrderStatus: status
    })
  }
  return { rows, total, org, page: query.Page, size }
}

export default function DeliveryOrdersPage() {
  const navigate = useNavigate()
  const loc = useLocation()
  const first = { ...DELIVERY_FILTERS, Page: 1, PageSize: 15 }
  const [draft, setDraft] = useState(DELIVERY_FILTERS)
  const draftRef = useRef(DELIVERY_FILTERS)
  const [request, setRequest] = useState(first)
  const requestRef = useRef(first)
  const [state, setState] = useState({ phase: 'loading', receipt: null })
  const [msg, setMsg] = useState(null)
  const [exporting, setExporting] = useState(false)
  const epoch = useRef(0), route = useRef(null), receipt = useRef(null), pending = useRef(null), exportRead = useRef(null)
  const alive = () => route.current !== null && route.current === deliveryRouteKey() && !document.hidden
  const current = owner => Boolean(owner && receipt.current === owner && owner.epoch === epoch.current && alive())
  const canExport = owner => current(owner) && sameDeliveryFilters(draftRef.current, owner.query)
  const flash = (ok, text) => {
    const next = { ok, text }; setMsg(next)
    if (ok) setTimeout(() => setMsg(cur => cur === next ? null : cur), 4500)
  }
  const clearWork = () => {
    epoch.current++; pending.current?.controller.abort(); pending.current = null
    exportRead.current?.abort(); exportRead.current = null
    receipt.current = null
  }
  const hold = () => {
    clearWork(); setState({ phase: 'held', receipt: null }); setExporting(false); setMsg(null)
  }
  const load = async query => {
    if (!alive() || !validDeliveryQuery(query)) return
    if (pending.current && sameDeliveryQuery(pending.current.query, query)) return
    clearWork(); setExporting(false); setMsg(null)
    const id = epoch.current, controller = new AbortController()
    pending.current = { id, controller, query }
    requestRef.current = query; setRequest(query); setState({ phase: 'loading', receipt: null })
    try {
      const r = await api.deliveryOrders(query, { cache: 'no-store', signal: controller.signal })
      if (!alive() || epoch.current !== id || controller.signal.aborted) return
      const page = deliveryPageReceipt(r.raw, query)
      if (!page) { setState({ phase: 'invalid', receipt: null }); return }
      const owner = { epoch: id, query, ...page }
      receipt.current = owner; setState({ phase: 'ready', receipt: owner })
    } catch (_) {
      if (alive() && epoch.current === id && !controller.signal.aborted) setState({ phase: 'error', receipt: null })
    } finally {
      if (pending.current?.id === id) pending.current = null
    }
  }

  useLayoutEffect(() => {
    route.current = deliveryRouteKey()
    const hidden = () => { if (document.hidden) hold() }
    const routeChanged = () => { if (route.current !== deliveryRouteKey()) hold() }
    window.addEventListener('hashchange', routeChanged)
    window.addEventListener('pagehide', hold)
    window.addEventListener('vina:auth-changed', hold)
    window.addEventListener('minidms:unauthorized', hold)
    window.addEventListener('storage', hold)
    document.addEventListener('visibilitychange', hidden)
    return () => {
      route.current = null; clearWork()
      window.removeEventListener('hashchange', routeChanged)
      window.removeEventListener('pagehide', hold)
      window.removeEventListener('vina:auth-changed', hold)
      window.removeEventListener('minidms:unauthorized', hold)
      window.removeEventListener('storage', hold)
      document.removeEventListener('visibilitychange', hidden)
    }
  }, [loc.key, loc.pathname])
  useEffect(() => { load(requestRef.current) }, [loc.key, loc.pathname])

  const changeDraft = (key, value) => {
    const next = { ...draftRef.current, [key]: value }
    draftRef.current = next; setDraft(next)
    exportRead.current?.abort()
  }
  const submit = e => {
    e.preventDefault()
    load({ ...normalizedDeliveryFilters(draftRef.current), Page: 1, PageSize: requestRef.current.PageSize })
  }
  const filterKey = e => {
    if (e.key !== 'Enter' || e.repeat || e.nativeEvent?.isComposing) return
    const input = e.target
    // PopupPickerModal already handles its own Enter. Only the inline two filter inputs submit the queue.
    if (input?.id === 'dms-delivery-keyword' || input?.closest?.('.picker-box')?.querySelector('input') === input) submit(e)
  }
  const accepted = state.phase === 'ready' && current(state.receipt) ? state.receipt : null
  const dirty = !sameDeliveryFilters(draft, request)
  const rows = accepted?.rows || []
  const exportReady = Boolean(accepted && !dirty && !exporting)
  const loadPage = p => {
    const owner = receipt.current
    if (current(owner) && pos(p) && (p < owner.query.Page || p <= Math.max(1, Math.ceil(owner.total / owner.size)))) load({ ...owner.query, Page: p })
  }
  const resize = size => {
    if (sizes.includes(size)) load({ ...requestRef.current, Page: 1, PageSize: size })
  }

  // Preserve the legacy export endpoints and batch size. A stale/draft filter cannot launch them.
  // The old native list export requests 500 but the server caps each response at 200.
  const exportList = async (fmt, owner) => {
    if (!canExport(owner) || exportRead.current) return false
    const controller = new AbortController()
    exportRead.current = controller; setExporting(true)
    const guard = () => {
      if (!canExport(owner) || controller.signal.aborted) throw new Error('Danh sách đã thay đổi; chưa gửi yêu cầu xuất.')
    }
    try {
      const { Page: _p, PageSize: _ps, ...baseFilter } = owner.query
      const all = await fetchAllPages(async (p, sz) => {
        guard()
        const query = { ...baseFilter, Page: p, PageSize: sz }
        const r = await api.deliveryOrders(query, { cache: 'no-store', signal: controller.signal })
        guard()
        const page = deliveryPageReceipt(r.raw, query)
        if (!page || page.total !== owner.total || (page.org && page.org !== owner.org))
          throw new Error('Nguồn dữ liệu đã thay đổi hoặc không đủ xác nhận; chưa xuất tệp.')
        return { items: page.rows, total: page.total }
      })
      guard()
      const list = all.items
      if (all.truncated) flash(false, `Chỉ xuất ${list.length.toLocaleString('vi-VN')}/${all.total.toLocaleString('vi-VN')} dòng (vượt giới hạn xuất). Vui lòng thu hẹp bộ lọc.`)
      await exportTableFile(fmt, {
        title: 'Danh sách Lệnh xuất xe',
        sheetName: 'LenhXuatXe',
        fileName: `MiniDMS_LenhXuatXe.${fmt}`,
        columns: ['Số lệnh xuất', 'Mã ĐL', 'Tên đại lý', 'Địa chỉ giao', 'ĐV vận chuyển', 'Ngày tạo', 'Trạng thái'],
        rows: list.map(r => [r.deliveryOrderNo, r.dealerCode, r.md_DealerName || '', r.deliveryAddress || '', r.transportCompanyName || '', fmtDate(r.createdDate), viStatus(r.deliveryOrderStatus)])
      })
      if (current(owner) && !all.truncated) flash(true, `Đã xuất ${list.length.toLocaleString('vi-VN')} dòng theo bộ lọc.`)
    } catch (e) {
      if (!current(owner)) return false
      flash(false, e.message)
      return false
    } finally {
      if (exportRead.current === controller) { exportRead.current = null; setExporting(false) }
    }
  }
  useVinaPageExport(exportReady ? {
    title: 'Danh sách Lệnh xuất xe',
    onExportExcel: () => exportList('xlsx', accepted),
    onExportPdf: () => exportList('pdf', accepted)
  } : null, [accepted, dirty, exporting])
  const nativeExport = owner => {
    if (!canExport(owner) || exportRead.current) return
    downloadCsv('/delivery-orders/export', deliveryExportQuery(owner.query))
  }
  const openDetail = (no, owner) => {
    if (!no || !current(owner) || !owner.rows.some(x => x.deliveryOrderNo === no)) return
    navigate(`/delivery-orders/${encodeURIComponent(no)}`)
  }
  const routeLink = (e, owner) => { e.stopPropagation(); if (!current(owner)) e.preventDefault() }
  const phase = accepted ? 'ready' : state.phase === 'ready' ? 'held' : state.phase
  const status = phase === 'loading' ? 'Đang đọc danh sách' : phase === 'error' ? 'Không đọc được danh sách' : phase === 'invalid' ? 'Phản hồi không khớp trang yêu cầu' : phase === 'held' ? 'Cần đọc lại danh sách' : 'Danh sách đã nhận'
  const limit = accepted ? Math.max(1, Math.ceil(accepted.total / accepted.size)) : null

  return (
    <section className="dms-delivery-workspace" data-no-row-detail="true" aria-label="Lệnh xuất xe">
      <header className="dms-delivery-head">
        <div>
          <p className="dms-delivery-eyebrow">Kho vận & Điều phối</p>
          <h2>Lệnh xuất xe</h2>
          <p>Tra cứu lệnh, đối chiếu đơn vị vận chuyển và mở hồ sơ để thực hiện quy trình duyệt.</p>
        </div>
        <div className="dms-delivery-actions">
          <button type="button" className="btn ghost sm" disabled={!exportReady} onClick={() => nativeExport(accepted)}>Xuất Excel gốc (tối đa 200 dòng)</button>
          <button type="button" className="btn sm" onClick={() => navigate('/delivery-orders/new')}>+ Tạo lệnh xuất xe</button>
        </div>
      </header>

      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="dms-delivery-filter" onKeyDown={filterKey}>
        <div className="dms-delivery-field"><label htmlFor="dms-delivery-keyword">Số LXX / Từ khóa</label><input id="dms-delivery-keyword" value={draft.KeyWord} onChange={e => changeDraft('KeyWord', e.target.value)} /></div>
        <div className="dms-delivery-field"><PickerField label="Đại lý" type="dealer" value={draft.DealerCode} onChange={v => changeDraft('DealerCode', v)} /></div>
        <div className="dms-delivery-field">
          <label htmlFor="dms-delivery-status">Trạng thái</label>
          <select id="dms-delivery-status" value={draft.DeliveryOrderStatus} onChange={e => changeDraft('DeliveryOrderStatus', e.target.value)}>
            <option value="">Tất cả</option>{DELIVERY_STATUSES.map(([code, label]) => <option key={code} value={code}>{label}</option>)}
          </select>
        </div>
        <button type="button" className="btn sm" onClick={submit}>Tìm kiếm</button>
      </div>
      <div className="dms-delivery-rail" role="status" aria-live="polite">
        <div className="dms-delivery-phase"><span className={'dms-delivery-dot dms-delivery-dot--' + phase} aria-hidden="true" />{status}</div>
        <div className="dms-delivery-applied">Bộ lọc đã gửi: <b data-no-translate="true">{request.KeyWord || 'Không lọc số lệnh'}</b> / <b data-no-translate="true">{request.DealerCode || 'Không lọc mã đại lý'}</b> / <b>{DELIVERY_STATUSES.find(([v]) => v === request.DeliveryOrderStatus)?.[1] || 'Tất cả trạng thái'}</b></div>
        <div className="dms-delivery-count">{accepted ? `${rows.length} dòng trên trang · ${accepted.total.toLocaleString('vi-VN')} dòng theo bộ lọc` : 'Chưa xác nhận số dòng'}</div>
      </div>
      {dirty && <p className="dms-delivery-draft" role="status">Có bộ lọc chưa áp dụng. Bấm Tìm kiếm để đổi danh sách; phân trang vẫn dùng bộ lọc đã gửi. Xuất tệp tạm giữ.</p>}
      <div className="dms-delivery-ledger" aria-busy={phase === 'loading'}>
        <div className="dms-delivery-list">
          <table role="table" data-no-row-detail="true" aria-label="Danh sách lệnh xuất xe">
            <thead role="rowgroup"><tr role="row">{['Số lệnh xuất','Đại lý','Địa chỉ giao','ĐV vận chuyển','Ngày tạo','Trạng thái','Thao tác'].map(t => <th role="columnheader" scope="col" key={t}>{t}</th>)}</tr></thead>
            <tbody role="rowgroup">
              {!accepted && <tr role="row" className="dms-delivery-state"><td role="cell" colSpan={7}>
                <strong>{status}</strong><span>{phase === 'loading' ? 'Đang chờ dữ liệu của trang này.' : 'Không sử dụng dòng cũ. Bấm Tìm kiếm để đọc lại bộ lọc đang nhập.'}</span>
              </td></tr>}
              {accepted && rows.length === 0 && <tr role="row" className="dms-delivery-state"><td role="cell" colSpan={7}><strong>Trang này không có lệnh xuất xe.</strong><span>{accepted.total > 0 ? 'Quay về trang trước để xem các dòng còn lại.' : 'Thử bộ lọc khác nếu cần.'}</span></td></tr>}
              {rows.map(r => (
                <tr role="row" key={r.deliveryOrderNo} className="clickable dms-delivery-row" title="Nhấp đúp để mở Lệnh xuất xe toàn trang" onDoubleClick={() => openDetail(r.deliveryOrderNo, accepted)}>
                  <td role="cell" data-label="Số lệnh xuất" className="mono" data-no-translate="true">
                    <Link className="dms-code-link" to={`/delivery-orders/${encodeURIComponent(r.deliveryOrderNo)}`} onClick={e => routeLink(e, accepted)}>{r.deliveryOrderNo}</Link>
                  </td>
                  <td role="cell" data-label="Đại lý" data-no-translate="true"><b>{r.dealerCode || '—'}</b> {r.md_DealerName ? `· ${r.md_DealerName}` : ''}</td>
                  <td role="cell" data-label="Địa chỉ giao" data-no-translate="true">{r.deliveryAddress || '—'}</td>
                  <td role="cell" data-label="ĐV vận chuyển" data-no-translate="true">{r.transportCompanyName || <span className="dms-delivery-unknown">Chưa ghi nhận</span>}</td>
                  <td role="cell" data-label="Ngày tạo">{fmtDate(r.createdDate)}</td>
                  <td role="cell" data-label="Trạng thái">{validDeliveryStatus(r.deliveryOrderStatus) ? <StatusBadge value={r.deliveryOrderStatus} /> : <span className="dms-delivery-unknown">Chưa xác định</span>}</td>
                  <td role="cell" data-label="Thao tác"><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); openDetail(r.deliveryOrderNo, accepted) }}>Xem chi tiết</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <footer className="dms-delivery-footer">
          <strong>Trang {request.Page}{limit === null ? '' : '/' + limit}</strong>
          <div className="dms-delivery-page-actions">
            <label className="dms-delivery-size"><span>Số dòng mỗi trang</span><select aria-label="Số dòng mỗi trang" value={request.PageSize} onChange={e => resize(Number(e.target.value))}>{sizes.map(n => <option key={n} value={n}>{n} dòng/trang</option>)}</select></label>
            <button type="button" className="btn sm gray" disabled={!accepted || request.Page <= 1} onClick={() => loadPage(request.Page - 1)}>‹ Trước</button>
            <button type="button" className="btn sm gray" disabled={!accepted || request.Page >= limit} onClick={() => loadPage(request.Page + 1)}>Sau ›</button>
          </div>
        </footer>
      </div>
    </section>
  )
}
