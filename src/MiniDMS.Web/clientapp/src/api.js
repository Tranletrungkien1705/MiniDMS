const BASE = '/api/v1'

export function qs(params = {}) {
  const sp = new URLSearchParams()
  for (const [k, v] of Object.entries(params)) {
    if (v !== undefined && v !== null && String(v).trim() !== '') {
      sp.set(k, String(v).trim())
    }
  }
  const s = sp.toString()
  return s ? `?${s}` : ''
}

function notifyUnauthorized() {
  window.dispatchEvent(new CustomEvent('minidms:unauthorized'))
}

export async function apiFetch(path, opts = {}) {
  const url = path.startsWith('/api/') ? path : BASE + path
  const documentNoReplay = opts._vcRefreshRetried === true && opts.redirect === 'error'
  const res = await fetch(url, {
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json', ...(opts.headers || {}) },
    ...opts,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined
  }).catch(error => {
    if (documentNoReplay) throw new Error("Chưa xác minh được kết quả. Yêu cầu không tự gửi lại; hãy tải lại đúng chứng từ và kiểm tra kết quả trước khi thao tác lại.")
    throw error
  })
  if (res.status === 401) {
    if (!opts.skipAuthEvent) notifyUnauthorized()
    let errText = 'Phiên đăng nhập hết hạn, vui lòng đăng nhập lại.'
    try {
      const errBody = await res.json()
      if (errBody?.error) errText = errBody.error
    } catch { /* ignore */ }
    if (documentNoReplay) errText += " Yêu cầu không tự gửi lại; đăng nhập lại và kiểm tra kết quả trước khi thao tác."
    throw Object.assign(new Error(errText), { status: res.status })
  }
  const text = await res.text()
  let data = null
  try { data = text ? JSON.parse(text) : null } catch { data = text }
  if (!res.ok) {
    const code = data?.errorCode ? `[${data.errorCode}] ` : ''
    const msg = data?.error || data?.title || (typeof data === 'string' && data) || `Lỗi HTTP ${res.status}`
    throw Object.assign(new Error(code + msg + (documentNoReplay && res.status >= 500 ? " Chưa xác minh được kết quả; hãy tải lại đúng chứng từ và kiểm tra trước khi thao tác lại. Yêu cầu không tự gửi lại." : '')), { status: res.status })
  }
  return data
}

export function normalizeItem(item) {
  if (!item || typeof item !== 'object') return item
  // CarCarJoinedRow: { car: CarCar, vin: CarVin | null }
  if (item.car && typeof item.car === 'object' && !item.carId) {
    const vinStr = typeof item.car.vin === 'string' && item.car.vin
      ? item.car.vin
      : (typeof item.vin === 'object' ? (item.vin?.vin || '') : (item.vin || ''))
    return { ...item.car, vinObj: item.vin && typeof item.vin === 'object' ? item.vin : null, vin: vinStr }
  }
  return item
}

export function extractList(data) {
  if (!data) return { items: [], total: 0, page: 1, pageSize: 20 }
  if (Array.isArray(data)) return { items: data.map(normalizeItem), total: data.length, page: 1, pageSize: data.length || 20 }
  const rawItems = data.items || data.Items || data.data || data.Data || data.rows || data.Rows || data.results || []
  const items = Array.isArray(rawItems) ? rawItems.map(normalizeItem) : []
  const total = data.total ?? data.Total ?? data.totalCount ?? data.TotalCount ?? items.length
  const page = data.page ?? data.Page ?? (data.pageIndex !== undefined ? data.pageIndex + 1 : 1)
  const pageSize = data.pageSize ?? data.PageSize ?? 20
  return { items, total, page, pageSize, raw: data }
}

export async function downloadFile(path, fallbackName = 'MiniDMS_Export') {
  const url = path.startsWith('/api/') ? path : BASE + path
  const res = await fetch(url, { credentials: 'same-origin' })
  if (res.status === 401) {
    notifyUnauthorized()
    throw new Error('Phiên đăng nhập hết hạn, vui lòng đăng nhập lại.')
  }
  if (!res.ok) {
    let msg = `Lỗi tải tệp (${res.status})`
    try {
      const txt = await res.text()
      if (txt) {
        try { msg = JSON.parse(txt)?.error || txt } catch { msg = txt }
      }
    } catch { /* ignore */ }
    throw new Error(msg)
  }
  const disp = res.headers.get('content-disposition') || ''
  const matchUtf8 = /filename\*=UTF-8''([^;]+)/i.exec(disp)
  const matchPlain = /filename="?([^";]+)"?/i.exec(disp)
  const resolvedName = matchUtf8
    ? decodeURIComponent(matchUtf8[1])
    : (matchPlain ? matchPlain[1] : fallbackName)

  const blob = await res.blob()
  const objUrl = URL.createObjectURL(blob)
  const finalName = resolvedName || fallbackName
  const isPdf = /\.pdf(\?|$)/i.test(finalName || '') || /(\.pdf|\/pdf)(\?|$)/i.test(path || '') || blob.type === 'application/pdf'
  if (isPdf && typeof window !== 'undefined' && typeof window.__VINACORE_OPEN_PDF_PREVIEW__ === 'function') {
    window.__VINACORE_OPEN_PDF_PREVIEW__({ url: objUrl, title: finalName, fileName: finalName, revokeOnClose: true })
    return finalName
  }
  const a = document.createElement('a')
  a.href = objUrl
  a.download = finalName
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  setTimeout(() => URL.revokeObjectURL(objUrl), 1500)
  return finalName
}

export function downloadCsv(path, params = {}) {
  const url = (path.startsWith('/api/') ? path : BASE + path) + qs(params)
  window.open(url, '_blank')
}

export async function exportTableFile(format, { title, sheetName, columns, rows, fileName }) {
  const isPdf = format === 'pdf'
  const url = isPdf ? '/api/v1/export/table.pdf' : '/api/v1/export/table.xlsx'
  const payload = isPdf
    ? { title, subtitle: `MiniDMS · ${rows.length} dòng`, columns, rows: rows.map(r => r.map(x => String(x ?? ''))) }
    : { title, sheetName: sheetName || title, columns, rows: rows.map(r => r.map(x => String(x ?? ''))) }
  const res = await fetch(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    credentials: 'same-origin',
    body: JSON.stringify(payload)
  })
  if (res.status === 401) {
    notifyUnauthorized()
    throw new Error('Phiên đăng nhập hết hạn, vui lòng đăng nhập lại.')
  }
  if (!res.ok) throw new Error(await res.text() || `Lỗi xuất tệp (${res.status})`)
  const blob = await res.blob()
  const objUrl = URL.createObjectURL(blob)
  const outName = fileName || `MiniDMS_Export.${isPdf ? 'pdf' : 'xlsx'}`
  if (isPdf && typeof window !== 'undefined' && typeof window.__VINACORE_OPEN_PDF_PREVIEW__ === 'function') {
    window.__VINACORE_OPEN_PDF_PREVIEW__({ url: objUrl, title: title || outName, fileName: outName, revokeOnClose: true })
    return
  }
  const a = document.createElement('a')
  a.href = objUrl
  a.download = outName
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  setTimeout(() => URL.revokeObjectURL(objUrl), 1500)
}

/**
 * Lấy TOÀN BỘ kết quả theo bộ lọc (duyệt từng trang) để xuất file.
 * fetchPage(pageNo, pageSize) → Promise<{items,total}>. Trả về { items, total, truncated }.
 */
export async function fetchAllPages(fetchPage, { pageSize = 500, max = 50000 } = {}) {
  const all = []
  let total = 0
  for (let p = 1; all.length < max; p++) {
    const r = await fetchPage(p, pageSize)
    const items = r?.items || []
    total = r?.total ?? total
    all.push(...items)
    if (items.length < pageSize || all.length >= total) break
  }
  const truncated = total > all.length
  return { items: all.slice(0, max), total: Math.max(total, all.length), truncated }
}

export function fmtMoney(n) {
  if (n === null || n === undefined || n === '') return '—'
  const v = Number(n)
  return Number.isNaN(v) ? String(n) : v.toLocaleString('vi-VN') + ' đ'
}

export function fmtNum(n) {
  if (n === null || n === undefined || n === '') return '—'
  const v = Number(n)
  return Number.isNaN(v) ? String(n) : v.toLocaleString('vi-VN')
}

export function fmtDate(s) {
  if (!s) return '—'
  const d = new Date(s)
  return Number.isNaN(d.getTime()) ? String(s) : d.toLocaleDateString('vi-VN')
}

export function fmtDateTime(s) {
  if (!s) return '—'
  const d = new Date(s)
  if (Number.isNaN(d.getTime())) return String(s)
  const pad = n => String(n).padStart(2, '0')
  return `${pad(d.getDate())}/${pad(d.getMonth() + 1)}/${d.getFullYear()} ${pad(d.getHours())}:${pad(d.getMinutes())}`
}

export function todayIso() {
  return new Date().toISOString().slice(0, 10)
}

export function monthIso() {
  return new Date().toISOString().slice(0, 7)
}

export function addDaysIso(days) {
  const d = new Date()
  d.setDate(d.getDate() + days)
  return d.toISOString().slice(0, 10)
}

// Lookups used by Popup Pickers across all DMS workflows
export const lookups = {
  dealers: (q = '') => apiFetch('/mst-dealers' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  models: (q = '') => apiFetch('/mst-car-models' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  specs: (q = '') => apiFetch('/mst-car-specs' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  colors: (q = '') => apiFetch('/mst-car-colors' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  banks: (q = '') => apiFetch('/mst-banks' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  provinces: (q = '') => apiFetch('/mst-provinces' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  districts: (q = '') => apiFetch('/mst-districts' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  storages: (q = '') => apiFetch('/mst-storages' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  transporters: (q = '') => apiFetch('/mst-transporters' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  cars: (q = '') => apiFetch('/car-cars' + qs({ CarId: q, PageIndex: 0, PageSize: 100 })).then(extractList),
  deliverableCars: (q = '') => apiFetch('/car-cars' + qs({ CarId: q, DeliveryStatus: 'P', FlagCarDeliveryOrder: '0', PageIndex: 0, PageSize: 100 })).then(extractList),
  vins: (q = '') => apiFetch('/car-vins' + qs({ VIN: q, PageIndex: 0, PageSize: 100 })).then(extractList),
  availVins: (q = '') => apiFetch('/car-vins/search-avail-map-vin', { method: 'POST', body: { KeyWord: q, Page: 1, PageSize: 100 } }).then(extractList),
  dealerCustomers: (q = '') => apiFetch('/dls-dealer-customers' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  sysUsers: (q = '') => apiFetch('/sys-users' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  salesPolicies: (q = '') => apiFetch('/mst-sales-policies' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  dealerContracts: (q = '') => apiFetch('/dealer-contracts' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  guarantees: (q = '') => apiFetch('/pmt-guarantees' + qs({ KeyWord: q, Page: 1, PageSize: 100 })).then(extractList),
  deals: (q = '') => apiFetch('/dls-deals' + qs({ DealNo: q, PageIndex: 0, PageSize: 100 })).then(extractList),
}

function normFilter(f = {}, kwKey) {
  const p = { ...f }
  if (p.KeyWord !== undefined) {
    const kw = String(p.KeyWord || '').trim()
    if (kwKey && kwKey !== 'KeyWord') {
      if (kw && !p[kwKey]) p[kwKey] = kw
      delete p.KeyWord
    } else if (kw) {
      p.KeyWord = kw
    } else {
      delete p.KeyWord
    }
  }
  if (p.Page !== undefined && p.PageIndex === undefined) {
    p.PageIndex = Math.max(0, Number(p.Page) - 1)
    delete p.Page
  }
  return p
}

// Only the document workspace opts in; existing callers (including Payment) are unchanged.
const documentMutationOptions = enabled => enabled === true ? { _vcRefreshRetried: true, redirect: 'error' } : {}

export const api = {
  models: lookups.models,
  dealers: lookups.dealers,
  specs: lookups.specs,
  colors: lookups.colors,
  // Auth (MiniSSO OIDC + React SPA JSON Identity)
  ssoSession: () => apiFetch('/api/auth/session', { skipAuthEvent: true }),
  ssoLogout: () => apiFetch('/api/auth/logout', { method: 'POST', skipAuthEvent: true }),
  authMe: () => apiFetch('/auth/me', { skipAuthEvent: true }),
  authLogin: (b) => apiFetch('/auth/login', { method: 'POST', body: b, skipAuthEvent: true }),
  authRegister: (b) => apiFetch('/auth/register', { method: 'POST', body: b, skipAuthEvent: true }),
  authLogout: () => apiFetch('/auth/logout', { method: 'POST', skipAuthEvent: true }),

  // Dashboard & BI Analytics
  dashboard: () => apiFetch('/dashboard'),
  biCreditUtilization: (f = {}) => apiFetch('/bi/credit-guarantee-utilization' + qs(f)),
  biWorkflowFunnel: () => apiFetch('/bi/workflow-funnel'),

  // 1. Sales Orders (Ord_SalesOrderRoot)
  salesOrders: (f) => apiFetch('/sales-orders' + qs(normFilter(f, 'SORCode'))).then(extractList),
  salesOrderSeq: (soType = 'U') => apiFetch('/sales-orders/seq' + qs({ soType })),
  salesOrderGet: (code) => apiFetch(`/sales-orders/${encodeURIComponent(code)}`),
  salesOrderCheckQuota: (code, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/check-quota`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  salesOrderCreate: (b, documentNoReplay = false) => apiFetch('/sales-orders', { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  salesOrderUpdate: (code, b) => apiFetch(`/sales-orders/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  salesOrderDelete: (code, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}`, { ...documentMutationOptions(documentNoReplay), method: 'DELETE' }),
  salesOrderApprove1: (code, b, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/approve1`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  salesOrderApprove2: (code, b, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/approve2`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  salesOrderFinish: (code, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/finish`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  salesOrderCancel1: (code, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/cancel1`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  salesOrderCancel2: (code, documentNoReplay = false) => apiFetch(`/sales-orders/${encodeURIComponent(code)}/cancel2`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),

  // 2. Dealer Contracts (Ct_DealerContract) & 3-Party Bank Guarantee Cancellation
  contracts: (f) => apiFetch('/dealer-contracts' + qs(normFilter(f, 'DlrCtrNo'))).then(extractList),
  contractSeq: () => apiFetch('/dealer-contracts/seq'),
  contractGet: (no) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}`),
  contractCreate: (b, documentNoReplay = false) => apiFetch('/dealer-contracts', { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  contractDelete: (no, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}`, { ...documentMutationOptions(documentNoReplay), method: 'DELETE' }),
  contractBank: (no, b, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/bank`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  contractApproveDl: (no, b, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/approve-dl`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  contractApprove1Hq: (no, remark, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/approve1-hq` + qs({ remark }), { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  contractApprove2Hq: (no, b, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/approve2-hq`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  contractRejectHq: (no, remark, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/reject-hq` + qs({ remark }), { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  contractCancelDl: (no, remark, documentNoReplay = false) => apiFetch(`/dealer-contracts/${encodeURIComponent(no)}/cancel-dl` + qs({ remark }), { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  cancelBankMdBankApprove: (no, remark) => apiFetch(`/dlr-ctr-cancel-bank-mds/${encodeURIComponent(no)}/bank-approve`, { method: 'POST', body: { remark } }),
  cancelBankMdBankReject: (no, remark) => apiFetch(`/dlr-ctr-cancel-bank-mds/${encodeURIComponent(no)}/bank-reject`, { method: 'POST', body: { remark } }),

  // 3. Cars & VINs
  cars: (f = {}) => apiFetch('/car-cars' + qs(normFilter(f))).then(extractList),
  carGet: (carId) => apiFetch(`/car-cars/${encodeURIComponent(carId)}`),
  carCreate: (b) => apiFetch('/car-cars', { method: 'POST', body: b }),
  carUpdate: (carId, b) => apiFetch(`/car-cars/${encodeURIComponent(carId)}`, { method: 'PUT', body: b }),
  carMapVin: (pairs) => apiFetch('/car-cars/map-vin', { method: 'POST', body: pairs }),
  carUnmapVin: (carIds) => apiFetch('/car-cars/unmap-vin', { method: 'POST', body: carIds }),
  carUpdateStatusHq: (b) => apiFetch('/ord-sales-orders/update-status-hq', { method: 'POST', body: b }),
  vins: (f) => apiFetch('/car-vins' + qs(normFilter(f))).then(extractList),
  vinCreate: (b) => apiFetch('/car-vins', { method: 'POST', body: b }),
  vinUpdate: (vin, b) => apiFetch(`/car-vins/${encodeURIComponent(vin)}`, { method: 'PUT', body: b }),

  // 4. Delivery Orders (Car_DeliveryOrder)
  deliveryOrders: (f, readOptions) => apiFetch('/delivery-orders' + qs(normFilter(f, 'DeliveryOrderNo')), readOptions?.cache === 'no-store' ? { cache: 'no-store', signal: readOptions.signal } : undefined).then(extractList),
  deliveryOrderSeq: () => apiFetch('/delivery-orders/seq'),
  deliveryOrderGet: (no) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}`),
  deliveryOrderCreate: (b, documentNoReplay = false) => apiFetch('/delivery-orders', { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  deliveryOrderUpdate: (no, b, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}`, { ...documentMutationOptions(documentNoReplay), method: 'PUT', body: b }),
  deliveryOrderApprove1: (no, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}/approve1`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  deliveryOrderApprove2: (no, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}/approve2`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  deliveryOrderConfirmDetail: (no, detailId, b, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}/details/${encodeURIComponent(detailId)}/confirm`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b || {} }),
  deliveryOrderConfirmEnd: (no, b, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}/confirm-end`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  deliveryOrderCancel: (no, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}/cancel`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  deliveryOrderDelete: (no, documentNoReplay = false) => apiFetch(`/delivery-orders/${encodeURIComponent(no)}`, { ...documentMutationOptions(documentNoReplay), method: 'DELETE' }),
  deliveryOrderPdfUrl: (no) => `${BASE}/delivery-orders/${encodeURIComponent(no)}/pdf`,

  // 5. Deals (Dls_Deal)
  deals: (f) => apiFetch('/dls-deals' + qs(normFilter(f, 'DealNo'))).then(extractList),
  dealSeq: () => apiFetch('/dls-deals/seq'),
  dealGet: (no) => apiFetch(`/dls-deals/${encodeURIComponent(no)}`),
  dealCreate: (b, documentNoReplay = false) => apiFetch('/dls-deals', { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  dealApprove: (no, b, documentNoReplay = false) => apiFetch(`/dls-deals/${encodeURIComponent(no)}/approve`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),
  dealCancel: (no, documentNoReplay = false) => apiFetch(`/dls-deals/${encodeURIComponent(no)}/cancel`, { ...documentMutationOptions(documentNoReplay), method: 'POST' }),
  dealDelete: (no, documentNoReplay = false) => apiFetch(`/dls-deals/${encodeURIComponent(no)}`, { ...documentMutationOptions(documentNoReplay), method: 'DELETE' }),
  dealPlateNo: (no, b, documentNoReplay = false) => apiFetch(`/dls-deals/${encodeURIComponent(no)}/plate-no`, { ...documentMutationOptions(documentNoReplay), method: 'POST', body: b }),

  // 6. Payments, Guarantees, VAT HTC Invoices, DocReq
  payments: (f) => apiFetch('/pmt-payments' + qs(normFilter(f, 'PaymentNo'))).then(extractList),
  paymentSeq: () => apiFetch('/pmt-payments/seq'),
  paymentGet: (no) => apiFetch(`/pmt-payments/${encodeURIComponent(no)}`),
  paymentCreate: (b) => apiFetch('/pmt-payments', { method: 'POST', body: b }),
  paymentApprove: (no, b) => apiFetch(`/pmt-payments/${encodeURIComponent(no)}/approve`, { method: 'POST', body: b || {} }),
  paymentReject: (no, b) => apiFetch(`/pmt-payments/${encodeURIComponent(no)}/reject`, { method: 'POST', body: b || { remarkReason: 'Từ chối qua UI' } }),
  paymentCancel: (no, b) => apiFetch(`/pmt-payments/${encodeURIComponent(no)}/cancel`, { method: 'POST', body: b || { remarkReason: 'Hủy qua UI' } }),

  guarantees: (f) => apiFetch('/pmt-guarantees' + qs(normFilter(f, 'GuaranteeNo'))).then(extractList),
  guaranteeSeq: () => apiFetch('/pmt-guarantees/seq'),
  guaranteeGet: (no) => apiFetch(`/pmt-guarantees/${encodeURIComponent(no)}`),
  guaranteeCreate: (b) => apiFetch('/pmt-guarantees', { method: 'POST', body: b }),
  guaranteeApprove: (no, b) => apiFetch(`/pmt-guarantees/${encodeURIComponent(no)}/approve`, { method: 'POST', body: b || { term: 30, termActual: 30 } }),
  guaranteeReject: (no, b) => apiFetch(`/pmt-guarantees/${encodeURIComponent(no)}/reject`, { method: 'POST', body: b || { remarkReject: 'Từ chối qua UI' } }),

  vatHtcInvoices: (f) => apiFetch('/vat-htc-invoices' + qs(normFilter(f, 'HTCInvoiceCode'))).then(extractList),
  vatHtcSeq: () => apiFetch('/vat-htc-invoices/seq'),
  vatHtcGet: (code) => apiFetch(`/vat-htc-invoices/${encodeURIComponent(code)}`),
  vatHtcCreate: (b) => apiFetch('/vat-htc-invoices', { method: 'POST', body: b }),
  vatHtcIssue: (code, b) => apiFetch(`/vat-htc-invoices/${encodeURIComponent(code)}/issue`, { method: 'POST', body: b || {} }),
  vatHtcRetrieve: (code, b) => apiFetch(`/vat-htc-invoices/${encodeURIComponent(code)}/retrieve`, { method: 'POST', body: b || { remark: 'Thu hồi qua UI' } }),
  vatHtcDelete: (code) => apiFetch(`/vat-htc-invoices/${encodeURIComponent(code)}`, { method: 'DELETE' }),

  docReqs: (f) => apiFetch('/doc-req-lists' + qs(normFilter(f, 'DRListCode'))).then(extractList),
  docReqSeq: () => apiFetch('/doc-req-lists/seq'),
  docReqGet: (code) => apiFetch(`/doc-req-lists/${encodeURIComponent(code)}`),
  docReqCreate: (b) => apiFetch('/doc-req-lists', { method: 'POST', body: b }),
  docReqApprove1: (code) => apiFetch(`/doc-req-lists/${encodeURIComponent(code)}/approve1`, { method: 'POST' }),
  docReqCancel: (code) => apiFetch(`/doc-req-lists/${encodeURIComponent(code)}/cancel`, { method: 'POST' }),

  // 7. System & Complex Multi-line Masters (Wave 18-19)
  paymentTerms: (f) => apiFetch('/mst-payment-terms' + qs(f)).then(extractList),
  paymentTermSeq: () => apiFetch('/mst-payment-terms/seq'),
  paymentTermGet: (no) => apiFetch(`/mst-payment-terms/${encodeURIComponent(no)}`),
  paymentTermCreate: (b) => apiFetch('/mst-payment-terms', { method: 'POST', body: b }),
  paymentTermUpdate: (no, b) => apiFetch(`/mst-payment-terms/${encodeURIComponent(no)}`, { method: 'PUT', body: b }),
  paymentTermDelete: (no) => apiFetch(`/mst-payment-terms/${encodeURIComponent(no)}`, { method: 'DELETE' }),

  transpFees: (f) => apiFetch('/mst-transp-fees' + qs(f)).then(extractList),
  transpFeeGet: (code) => apiFetch(`/mst-transp-fees/${encodeURIComponent(code)}`),
  transpFeeCreate: (b) => apiFetch('/mst-transp-fees', { method: 'POST', body: b }),
  transpFeeUpdate: (code, b) => apiFetch(`/mst-transp-fees/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  transpFeeDelete: (code) => apiFetch(`/mst-transp-fees/${encodeURIComponent(code)}`, { method: 'DELETE' }),

  sysGroups: (f) => apiFetch('/sys-groups' + qs(f)).then(extractList),
  sysGroupGet: (code) => apiFetch(`/sys-groups/${encodeURIComponent(code)}`),
  sysGroupCreate: (b) => apiFetch('/sys-groups', { method: 'POST', body: b }),
  sysGroupUpdate: (code, b) => apiFetch(`/sys-groups/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  sysGroupDelete: (code) => apiFetch(`/sys-groups/${encodeURIComponent(code)}`, { method: 'DELETE' }),

  sysUsers: (f) => apiFetch('/sys-users' + qs(f)).then(extractList),
  sysUserGet: (code) => apiFetch(`/sys-users/${encodeURIComponent(code)}`),
  sysUserCreate: (b) => apiFetch('/sys-users', { method: 'POST', body: b }),
  sysUserUpdate: (code, b) => apiFetch(`/sys-users/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
  sysUserDelete: (code) => apiFetch(`/sys-users/${encodeURIComponent(code)}`, { method: 'DELETE' }),
  sysUserChangePwd: (code, b) => apiFetch(`/sys-users/${encodeURIComponent(code)}/change-password`, { method: 'POST', body: b }),

  // 8. Generic & Reports
  list: (path, f) => apiFetch(path + qs(f)).then(extractList),
  get: (path, key) => apiFetch(`${path}/${encodeURIComponent(key)}`),
  create: (path, b) => apiFetch(path, { method: 'POST', body: b }),
  update: (path, key, b) => apiFetch(`${path}/${encodeURIComponent(key)}`, { method: 'PUT', body: b }),
  remove: (path, key) => apiFetch(`${path}/${encodeURIComponent(key)}`, { method: 'DELETE' }),
  action: (path, key, act, b) => apiFetch(`${path}/${encodeURIComponent(key)}/${act}`, { method: 'POST', body: b }),
  report: (path, f) => apiFetch(path + qs(f)),

  // 9. Specialized Analytics & Pivot Reports
  pivotLxxExpect: (f) => apiFetch('/pivot-du-kien-co-lxx' + qs(f)),
  penaltyPmtDelay: (f) => apiFetch('/penalty-pmt-delay' + qs(f)).then(extractList),
  penaltyPmtDelayDetail: (f) => apiFetch('/penalty-pmt-delay/detail' + qs(f)).then(extractList),

  // 10. CarVIN, MstSalesMan KPI/Certificates & SysUser/SysGroup Lifecycle Extensions
  vinSearchByMode: (mode, f = {}) => apiFetch(`/car-vins/search-wh/${encodeURIComponent(mode)}` + qs(f)).then(extractList),
  vinBatchActualSpec: (b) => apiFetch('/car-vins/batch-actual-spec', { method: 'POST', body: b }),
  vinBatchTypeCb: (b) => apiFetch('/car-vins/batch-type-cb', { method: 'POST', body: b }),
  vinMoveStorage: (b) => apiFetch('/car-vins/move-storage', { method: 'POST', body: b }),
  vinExportXlsx: (f = {}) => downloadFile('/api/v1/car-vins/export.xlsx' + qs(f), 'MiniDMS_CarVIN.xlsx'),

  salesManKpi: (smCode) => apiFetch(`/salesmen/${encodeURIComponent(smCode)}/kpi`),
  salesManHistory: (f = {}) => apiFetch('/salesmen/history' + qs(f)).then(extractList),
  salesManCertificates: (f = {}) => apiFetch('/salesmen/certificates' + qs(f)).then(extractList),
  salesManAddCert: (smCode, b) => apiFetch(`/salesmen/${encodeURIComponent(smCode)}/certificates`, { method: 'POST', body: b }),
  salesManDeleteCert: (smCerNo) => apiFetch(`/salesmen/certificates/${encodeURIComponent(smCerNo)}`, { method: 'DELETE' }),

  sysGroupAssignObjects: (groupCode, accesses) => apiFetch(`/sys-groups/${encodeURIComponent(groupCode)}/objects`, { method: 'POST', body: accesses }),
  sysGroupAssignUsers: (groupCode, users) => apiFetch(`/sys-groups/${encodeURIComponent(groupCode)}/users`, { method: 'POST', body: users }),
  sysUserAssignGroups: (userCode, groupCodes) => apiFetch(`/sys-users/${encodeURIComponent(userCode)}/groups`, { method: 'PUT', body: groupCodes }),
  sysUserActivate: (userCode, flagActive, role) => apiFetch(`/sys-users/${encodeURIComponent(userCode)}/activate`, { method: 'POST', body: { flagActive, role } }),

  // 11. BI FIS Integration (API.BI.FIS: TCKT, BHMKT, DICHVU, PTDL_CSKH)
  biFis: {
    overview: () => apiFetch('/bi-fis/overview'),
    indicators: (f = {}) => apiFetch('/bi-fis/indicators' + qs(f)).then(extractList),
    createIndicator: (b) => apiFetch('/bi-fis/indicators', { method: 'POST', body: b }),
    updateIndicator: (id, b) => apiFetch(`/bi-fis/indicators/${id}`, { method: 'PUT', body: b }),
    deleteIndicator: (id) => apiFetch(`/bi-fis/indicators/${id}`, { method: 'DELETE' }),
    feed: (domainCode, f = {}) => apiFetch(`/bi-fis/feeds/${encodeURIComponent(domainCode)}` + qs(f)),
    sync: (b = {}) => apiFetch('/bi-fis/sync', { method: 'POST', body: b }),
    logs: (f = {}) => apiFetch('/bi-fis/logs' + qs(f)).then(extractList),
    exportXlsx: (f = {}) => downloadFile('/api/v1/bi-fis/export.xlsx' + qs(f), 'MiniDMS_BI_FIS.xlsx'),
    exportPdf: (f = {}) => downloadFile('/api/v1/bi-fis/export.pdf' + qs(f), 'MiniDMS_BI_FIS.pdf'),
  },

  // 12. ThiOnline Exam & CSKH/TVBH Certification (API.ThiOnline)
  thiOnline: {
    overview: () => apiFetch('/thi-online/overview'),
    subjects: (f = {}) => apiFetch('/thi-online/subjects' + qs(f)).then(extractList),
    createSubject: (b) => apiFetch('/thi-online/subjects', { method: 'POST', body: b }),
    updateSubject: (code, b) => apiFetch(`/thi-online/subjects/${encodeURIComponent(code)}`, { method: 'PUT', body: b }),
    deleteSubject: (code) => apiFetch(`/thi-online/subjects/${encodeURIComponent(code)}`, { method: 'DELETE' }),
    questions: (subjectCode) => apiFetch(`/thi-online/subjects/${encodeURIComponent(subjectCode)}/questions`),
    addQuestion: (subjectCode, b) => apiFetch(`/thi-online/subjects/${encodeURIComponent(subjectCode)}/questions`, { method: 'POST', body: b }),
    deleteQuestion: (id) => apiFetch(`/thi-online/questions/${id}`, { method: 'DELETE' }),
    candidates: (f = {}) => apiFetch('/thi-online/candidates' + qs(f)).then(extractList),
    syncSalesman: (b) => apiFetch('/thi-online/candidates/sync-salesman', { method: 'POST', body: b }),
    batchSyncSalesman: () => apiFetch('/thi-online/candidates/batch-sync', { method: 'POST' }),
    sessions: (f = {}) => apiFetch('/thi-online/sessions' + qs(f)).then(extractList),
    createSession: (b) => apiFetch('/thi-online/sessions', { method: 'POST', body: b }),
    attempts: (f = {}) => apiFetch('/thi-online/attempts' + qs(f)).then(extractList),
    startAttempt: (b) => apiFetch('/thi-online/attempts/start', { method: 'POST', body: b }),
    submitAttempt: (testId, b) => apiFetch(`/thi-online/attempts/${encodeURIComponent(testId)}/submit`, { method: 'POST', body: b }),
    downloadCertificatePdf: (testId) => downloadFile(`/api/v1/thi-online/attempts/${encodeURIComponent(testId)}/certificate.pdf`, `ChungChi_ThiOnline_${testId}.pdf`),
    logs: (f = {}) => apiFetch('/thi-online/logs' + qs(f)).then(extractList),
    exportXlsx: (f = {}) => downloadFile('/api/v1/thi-online/export.xlsx' + qs(f), 'MiniDMS_ThiOnline.xlsx'),
    exportPdf: (f = {}) => downloadFile('/api/v1/thi-online/export.pdf' + qs(f), 'MiniDMS_ThiOnline.pdf'),
  },

  // 13. Unconverted Print & Legacy Report Templates (MauInHeThong, PLHD, VietinBank, 14 XLS/XLSX)
  templateExports: {
    catalog: () => apiFetch('/export/templates/catalog'),
    cancelPlhdCandidates: () => apiFetch('/export/thoa-thuan-huy-plhd/candidates'),
    downloadMauInHeThong: (fmt = 'xlsx') => downloadFile(`/api/v1/export/mau-in-he-thong.${fmt}`, `MauInHeThong.${fmt}`),
    downloadCancelPlhd: (idOrNo, fmt = 'pdf') => downloadFile(`/api/v1/export/thoa-thuan-huy-plhd/${encodeURIComponent(idOrNo)}.${fmt}`, `ThoaThuanHuyPLHD_${idOrNo}.${fmt}`),
    downloadVietinBank: (fmt = 'xlsx', dealerCode = '') => downloadFile(`/api/v1/export/bang-ke-von-vay-vietinbank.${fmt}` + qs({ dealerCode }), `BangKeVonVay_VietinBank.${fmt}`),
    downloadLegacy: (slug, fmt = 'xlsx', dealerCode = '') => downloadFile(`/api/v1/export/legacy/${encodeURIComponent(slug)}.${fmt}` + qs({ dealerCode }), `${slug}.${fmt}`),
  },

  // 14. Canonical Integrations (API.BI.FIS & API.ThiOnline) + Official 6 Templates (/api/v1/templates/*)
  integrations: {
    biFisSalesSummary: (f = {}) => apiFetch('/integrations/bi-fis/sales-summary' + qs(f)),
    biFisInventoryAging: (f = {}) => apiFetch('/integrations/bi-fis/inventory-aging' + qs(f)),
    biFisDealerKpi: (f = {}) => apiFetch('/integrations/bi-fis/dealer-kpi' + qs(f)),
    biFisSync: (b = {}) => apiFetch('/integrations/bi-fis/sync', { method: 'POST', body: b }),
    thiOnlineExams: (f = {}) => apiFetch('/integrations/thi-online/exams' + qs(f)),
    thiOnlineResults: (f = {}) => apiFetch('/integrations/thi-online/results' + qs(f)),
    thiOnlineSubmit: (b) => apiFetch('/integrations/thi-online/submit', { method: 'POST', body: b }),
  },

  templates: {
    mauInHeThongXlsx: () => downloadFile('/api/v1/templates/mau-in-he-thong.xlsx', 'MauInHeThong.xlsx'),
    mauInHeThongPdf: () => downloadFile('/api/v1/templates/mau-in-he-thong.pdf', 'MauInHeThong.pdf'),
    vietinBankXlsx: (dealerCode = '') => downloadFile('/api/v1/templates/bang-ke-von-vay-vietinbank.xlsx' + qs({ dealerCode }), 'Bang_ke_von_vay_VietinBank.xlsx'),
    vietinBankPdf: (dealerCode = '') => downloadFile('/api/v1/templates/bang-ke-von-vay-vietinbank.pdf' + qs({ dealerCode }), 'Bang_ke_von_vay_VietinBank.pdf'),
    thoaThuanHuyPlhdPdf: (id = '') => downloadFile('/api/v1/templates/thoa-thuan-huy-plhd/pdf' + qs({ id }), 'ThoaThuanHuyPLHD.pdf'),
    thoaThuanHuyPlhdDocx: (id = '') => downloadFile('/api/v1/templates/thoa-thuan-huy-plhd/docx' + qs({ id }), 'ThoaThuanHuyPLHD.docx'),
    pivotHdBanLeXlsx: (dealerCode = '') => downloadFile('/api/v1/templates/pivot-hd-ban-le.xlsx' + qs({ dealerCode }), 'Bao_cao_Pivot_HD_Ban_le.xlsx'),
    pivotHdBanLePdf: (dealerCode = '') => downloadFile('/api/v1/templates/pivot-hd-ban-le.pdf' + qs({ dealerCode }), 'Bao_cao_Pivot_HD_Ban_le.pdf'),
    hrSalesmanOfMonthXlsx: (dealerCode = '') => downloadFile('/api/v1/templates/hr-salesman-of-month.xlsx' + qs({ dealerCode }), 'Rpt_HR_SalesMan_Of_Month.xlsx'),
    hrSalesmanOfMonthPdf: (dealerCode = '') => downloadFile('/api/v1/templates/hr-salesman-of-month.pdf' + qs({ dealerCode }), 'Rpt_HR_SalesMan_Of_Month.pdf'),
    thongTinKhGiaoXeXlsx: (dealerCode = '') => downloadFile('/api/v1/templates/thong-tin-kh-giao-xe.xlsx' + qs({ dealerCode }), 'Thong_tin_KH_giao_xe.xlsx'),
    thongTinKhGiaoXePdf: (dealerCode = '') => downloadFile('/api/v1/templates/thong-tin-kh-giao-xe.pdf' + qs({ dealerCode }), 'Thong_tin_KH_giao_xe.pdf'),
  },
}
