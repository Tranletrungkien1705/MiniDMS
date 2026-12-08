/**
 * App.jsx — Vỏ ứng dụng 2 cấp MiniDMS cho Hyundai Thành Công · DMS Pro.
 * - Solid Navy Top Navbar (.dms-topbar, 56px) với 6 phân khu nghiệp vụ chính
 * - Clean Light White Collapsible Left Sub-Sidebar (.dms-sidebar, 236px) chỉ hiển thị
 *   các mục con của phân khu đang chọn (kèm ô tìm nhanh cho Danh mục Mst_* / Báo cáo Rpt*)
 * - Command Palette (Ctrl+K) tìm nhanh toàn bộ 189+ phân hệ & 89 báo cáo, định tuyến SPA đầy đủ
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { api } from './api'
import './vinacore-ui/styles/vinacore-responsive.css'
import { VinaCopilotDrawer } from './vinacore-ui'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import SalesOrdersPage from './pages/SalesOrdersPage'
import DealerContractsPage from './pages/DealerContractsPage'
import VehiclesPage from './pages/VehiclesPage'
import DeliveryOrdersPage from './pages/DeliveryOrdersPage'
import DealsPage from './pages/DealsPage'
import PaymentsFinancePage from './pages/PaymentsFinancePage'
import SystemMasterMultiLinePage from './pages/SystemMasterMultiLinePage'
import GenericModulePage from './pages/GenericModulePage'
import ReportsHubPage from './pages/ReportsHubPage'
import PivotLxxExpectPage from './pages/PivotLxxExpectPage'
import PenaltyPmtDelayPage from './pages/PenaltyPmtDelayPage'
import BiFisIntegrationPage from './pages/BiFisIntegrationPage'
import ThiOnlineExamPage from './pages/ThiOnlineExamPage'

const TOP_TABS = [
  { key: 'overview', label: 'Tổng quan', title: 'Tổng quan Điều hành', icon: 'dashboard', defaultTo: '/' },
  { key: 'sales', label: 'Bán hàng', title: 'Bán hàng & Hợp đồng', icon: 'order', defaultTo: '/sales-orders' },
  { key: 'inventory', label: 'Kho xe', title: 'Kho xe & Giao nhận', icon: 'car', defaultTo: '/vehicles' },
  { key: 'finance', label: 'Tài chính', title: 'Tài chính & Thanh toán', icon: 'finance', defaultTo: '/finance' },
  { key: 'system', label: 'Master', title: 'Danh mục Master & Hệ thống', icon: 'settings', defaultTo: '/system-master' },
  { key: 'reports', label: 'Báo cáo (89)', title: 'Trung tâm 89 Báo cáo', icon: 'chart', defaultTo: '/reports' },
]

const OVERVIEW_PROCESS_TIERS = [
  {
    key: 'tier-1',
    title: '1. Đầu vào & Kế hoạch (B1–B2)',
    items: [
      { to: '/', label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
      { to: '/catalog/ord-order-plan-htmvs', label: 'Kế hoạch đặt hàng HTMV', icon: 'layers' },
      { to: '/catalog/business-plans', label: 'Kế hoạch kinh doanh năm', icon: 'chart' },
      { to: '/sales-orders', label: 'Đơn hàng Đại lý (SOR)', icon: 'order' },
      { to: '/pivot-du-kien-co-lxx', label: 'Pivot Dự kiến có LXX', icon: 'pivot' },
    ],
  },
  {
    key: 'tier-2',
    title: '2. Điều phối, VIN & Kho vận (B4–B5)',
    items: [
      { to: '/vehicles', label: 'Phân bổ & Ghép số VIN', icon: 'car' },
      { to: '/delivery-orders', label: 'Lệnh xuất xe (LXX / DO)', icon: 'truck' },
      { to: '/finance?tab=docreq', label: 'Đề nghị giấy tờ xe', icon: 'contract' },
      { to: '/catalog/sto-transp-req-nbs', label: 'Yêu cầu vận chuyển NB', icon: 'truck' },
    ],
  },
  {
    key: 'tier-3',
    title: '3. Tài chính, Bảo lãnh & Bàn giao (B3, B6–B7)',
    items: [
      { to: '/finance?tab=guarantees', label: 'Phê duyệt & Bảo lãnh NH', icon: 'shield' },
      { to: '/finance?tab=payments', label: 'Thanh toán (Pmt_Payment)', icon: 'finance' },
      { to: '/dealer-contracts', label: 'Hợp đồng đại lý (DC)', icon: 'contract' },
      { to: '/finance?tab=vat', label: 'Hóa đơn VAT HTC', icon: 'order' },
      { to: '/deals', label: 'Bàn giao xe & Hồ sơ ĐK', icon: 'deal' },
      { to: '/penalty-pmt-delay', label: 'Phạt chậm thanh toán (TTC)', icon: 'alert' },
    ],
  },
  {
    key: 'tier-4',
    title: '4. Master Data, KPI & Báo cáo BI (B8)',
    items: [
      { to: '/reports', label: 'Trung tâm 89/89 Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length },
      { to: '/bi-fis', label: 'Tích hợp BI FIS (4 phân hệ)', icon: 'chart' },
      { to: '/thi-online', label: 'Thi Online CSKH & TVBH', icon: 'users' },
      { to: '/system-master', label: 'ĐKTT · Phí VC · Phân quyền', icon: 'settings' },
      { to: '/catalog/mst-dealers', label: 'Đại lý (Mst_Dealer)', icon: 'users' },
      { to: '/catalog/mst-car-models', label: 'Dòng xe (Mst_CarModel)', icon: 'car' },
      { to: '/catalog/mst-car-specs', label: 'Spec xe (Mst_CarSpec)', icon: 'layers' },
      { to: '/catalog/mst-car-colors', label: 'Màu xe (Mst_CarColor)', icon: 'layers' },
      { to: '/catalog/mst-provinces', label: 'Tỉnh / Thành (Mst_Province)', icon: 'layers' },
      { to: '/catalog/mst-districts', label: 'Quận / Huyện (Mst_District)', icon: 'layers' },
      { to: '/catalog/dls-dealer-customers', label: 'Khách hàng (Dls_Customer)', icon: 'users' },
      { to: '/catalog/mst-storages', label: 'Kho xe (Mst_Storage)', icon: 'warehouse' },
      { to: '/catalog/mst-banks', label: 'Ngân hàng (Mst_Bank)', icon: 'finance' },
      { to: '/catalog/mst-areas', label: 'Khu vực (Mst_Area)', icon: 'layers' },
    ],
  },
]

const CORE_BY_TAB = {
  overview: [
    { to: '/', label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
    { to: '/pivot-du-kien-co-lxx', label: 'Pivot Dự kiến có LXX', icon: 'pivot' },
    { to: '/penalty-pmt-delay', label: 'Phạt chậm thanh toán (TTC)', icon: 'alert' },
    { to: '/bi-fis', label: 'Tích hợp BI FIS (4 phân hệ)', icon: 'chart' },
    { to: '/thi-online', label: 'Thi Online CSKH & TVBH', icon: 'users' },
  ],
  sales: [
    { to: '/sales-orders', label: 'Đơn đặt hàng đại lý (SOR)', icon: 'order' },
    { to: '/dealer-contracts', label: 'Hợp đồng đại lý (DC)', icon: 'contract' },
    { to: '/deals', label: 'Giao dịch bán lẻ (Deal)', icon: 'deal' },
  ],
  inventory: [
    { to: '/vehicles', label: 'Kho xe & Ghép VIN (Car/VIN)', icon: 'car' },
    { to: '/delivery-orders', label: 'Lệnh xuất xe (DO)', icon: 'truck' },
  ],
  finance: [
    { to: '/finance', label: 'Thanh toán · Bảo lãnh · VAT', icon: 'finance' },
  ],
  system: [
    { to: '/system-master', label: 'ĐKTT · Phí VC · Phân quyền', icon: 'settings' },
    { to: '/thi-online', label: 'Thi Online CSKH & TVBH', icon: 'users' },
  ],
  reports: [
    { to: '/reports', label: 'Trung tâm 89/89 Báo cáo', icon: 'chart', end: true, count: REPORTS_CATALOG.length },
    { to: '/reports?tab=templates', label: 'Mẫu in Hệ thống & 18 Biểu mẫu Gốc', icon: 'printer', count: 18 },
    { to: '/bi-fis', label: 'Kho dữ liệu BI FIS (4 phân hệ)', icon: 'chart' },
  ],
}

// Ánh xạ tường minh các moduleId từ CATALOG_REGISTRY về đúng 1 trong 6 Top Tab
const MODULE_TAB_OVERRIDES = {
  // Tổng quan & Pivot
  'pivot-khsx': 'overview',
  'pivot-mnf-summary': 'overview',
  'pivot-pdi': 'overview',
  'report-pivot-retail-contracts': 'overview',
  'report-pivot-revenue-by-spec': 'overview',
  'mng-report-data-months': 'overview',

  // Bán hàng & Hợp đồng
  'business-plans': 'sales',
  'contracts-oversea': 'sales',
  'dlr-contracts': 'sales',
  'dlr-ctr-cancel-bank-mds': 'sales',
  'ord-performance-invoices': 'sales',
  'ord-order-plan-htmvs': 'sales',
  'dlr-contract-dtl-his': 'sales',
  'rec-creta-fl-award-minutes': 'sales',
  'rec-dl-confirm-tvbh-award-minutes': 'sales',
  'rec-htv-confirm-tvbh-award-minutes': 'sales',
  'rec-sale-award-minutes': 'sales',

  // Kho xe & Giao nhận
  'pdi-vins': 'inventory',
  'sto-rearrange-cbs': 'inventory',
  'sto-transp-req-dts': 'inventory',
  'sto-transp-req-nbs': 'inventory',
  'sto-transp-req-ths': 'inventory',
  'sto-storage-transactions': 'inventory',
  'st-min-inv-balances': 'inventory',
  'auto-mapvin-storage-rates': 'inventory',
  'auto-mapvin-distribution-sum-rates': 'inventory',
  'wo-schedules': 'inventory',
  'mms-qc-doc-reqs': 'inventory',
  'dlr-storage-locals': 'inventory',

  // Tài chính & Thanh toán
  'lcs': 'finance',
  'bank-bill-minutes': 'finance',
  'calc-fn-exp-pm-dc': 'finance',
  'pmt-grt-claims': 'finance',
  'pmt-grt-claim-exts': 'finance',
  'req-payment-discounts': 'finance',
  'pmt-transport-ins': 'finance',
  'rd-req-invoices': 'finance',
  'rd-req-redeems': 'finance',
  'vat-tcg-invoices': 'finance',
  'rq-banking-transactions': 'finance',
  'pmt-payment-avms': 'finance',
  'pmt-payment-avmss': 'finance',
  'pmt-payment-avns': 'finance',
  'pmt-payment-avnss': 'finance',
  'pmt-payment-bds': 'finance',
  'pmt-payment-elbs': 'finance',
  'pmt-payment-elbss': 'finance',
  'pmt-payment-gps': 'finance',
  'pmt-payment-premiums': 'finance',
  'pmt-payment-premium-s': 'finance',
  'pmt-payment-storages': 'finance',
  'invoice-temp-invoices': 'finance',
  'e-sign': 'finance',

  // Danh mục & Hệ thống
  'dls-dealer-customers': 'system',
  'map-sg-sos': 'system',
  'map-sg-sus': 'system',
  'dlr-cas': 'system',
}

const GROUP_DEFAULT_TAB = {
  'Kho xe, XNK & Kế hoạch': 'inventory',
  'Hồ sơ xe, Giá & Vận chuyển': 'inventory',
  'PDI, Bảo lãnh & Thu hồi xe': 'inventory',
  'Đại lý, Bảo hiểm & CKS': 'sales',
  'Hợp đồng, Hóa đơn TCG & Giải chấp': 'sales',
  'Kế hoạch SX, Quota & Chính sách': 'sales',
  'Vận hành Đại lý & MapVIN': 'sales',
  'Thanh toán phụ kiện & Hoa hồng': 'finance',
  'Ký số, Pivot & Danh mục lõi': 'finance',
  'Danh mục hệ thống (Mst/MMS)': 'system',
}

const TAB_ICON_MAP = {
  overview: 'pivot',
  sales: 'contract',
  inventory: 'warehouse',
  finance: 'finance',
  system: 'layers',
  reports: 'chart',
}

// Thứ tự ưu tiên ghim các danh mục trọng tâm lên đầu tab Danh mục Master & Hệ thống
const SYSTEM_PINNED_IDS = [
  'mst-dealers',
  'mst-car-models',
  'mst-car-specs',
  'mst-car-colors',
  'mst-provinces',
  'mst-districts',
  'mst-areas',
  'dls-dealer-customers',
  'mst-customer-types',
  'mst-storages',
  'mst-banks',
  'mst-bank-accounts',
  'mst-bank-dealers',
  'mst-car-prices',
  'map-sg-sos',
  'map-sg-sus',
  'dlr-cas',
]

// Nhóm Danh mục Master hiển thị trực tiếp trên sidebar Tổng quan để truy cập nhanh 1 click
const MASTER_SIDEBAR_LINKS = [
  { to: '/catalog/mst-dealers', label: 'Đại lý (Mst_Dealer)', icon: 'users' },
  { to: '/catalog/mst-car-models', label: 'Dòng xe (Mst_CarModel)', icon: 'car' },
  { to: '/catalog/mst-car-specs', label: 'Spec xe (Mst_CarSpec)', icon: 'layers' },
  { to: '/catalog/mst-car-colors', label: 'Màu xe (Mst_CarColor)', icon: 'layers' },
  { to: '/catalog/mst-provinces', label: 'Tỉnh / Thành (Mst_Province)', icon: 'layers' },
  { to: '/catalog/mst-districts', label: 'Quận / Huyện (Mst_District)', icon: 'layers' },
  { to: '/catalog/dls-dealer-customers', label: 'Khách hàng (Dls_Customer)', icon: 'users' },
  { to: '/catalog/mst-storages', label: 'Kho xe (Mst_Storage)', icon: 'warehouse' },
  { to: '/catalog/mst-banks', label: 'Ngân hàng (Mst_Bank)', icon: 'finance' },
  { to: '/catalog/mst-areas', label: 'Khu vực (Mst_Area)', icon: 'layers' },
]

function resolveModuleTab(mod) {
  if (!mod) return 'system'
  if (MODULE_TAB_OVERRIDES[mod.id]) return MODULE_TAB_OVERRIDES[mod.id]
  return GROUP_DEFAULT_TAB[mod.group] || 'system'
}

function resolveTabFromPath(pathname) {
  if (pathname === '/payments') return 'finance'
  if (pathname === '/bi-fis') return 'overview'
  if (pathname === '/thi-online') return 'system'
  for (const tab of TOP_TABS) {
    const core = CORE_BY_TAB[tab.key] || []
    if (core.some(it => it.to === pathname)) return tab.key
  }
  if (pathname.startsWith('/catalog/')) {
    const id = pathname.replace('/catalog/', '')
    const mod = CATALOG_REGISTRY.find(m => m.id === id)
    return resolveModuleTab(mod)
  }
  if (pathname.startsWith('/reports')) return 'reports'
  return 'overview'
}

/**
 * Khung điều hướng DMS Pro 2 cấp (Solid Navy Topbar + Clean White Collapsible Sub-Sidebar + CommandPalette Ctrl+K).
 */
function Shell({ user, onLogout }) {
  const loc = useLocation()
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()

  const [activeTab, setActiveTab] = useState(() => resolveTabFromPath(loc.pathname))
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [subQuery, setSubQuery] = useState('')
  const [cmdOpen, setCmdOpen] = useState(false)

  // Đồng bộ Top Tab đang active theo route hiện tại (khi điều hướng qua link, KPI card hoặc Ctrl+K)
  useEffect(() => {
    const nextTab = resolveTabFromPath(loc.pathname)
    setActiveTab(nextTab)
    setMobileNavOpen(false)
  }, [loc.pathname, loc.search])

  // Phím tắt Ctrl+K / Cmd+K mở Command Palette & Escape đóng mobile drawer
  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(o => !o)
      }
      if (e.key === 'Escape') {
        setMobileNavOpen(false)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [])

  // Phân bổ toàn bộ 189+ phân hệ vào từng Top Tab tương ứng
  const catalogByTab = useMemo(() => {
    const buckets = { overview: [], sales: [], inventory: [], finance: [], system: [], reports: [] }
    for (const m of CATALOG_REGISTRY) {
      const tabKey = resolveModuleTab(m)
      buckets[tabKey].push({
        id: m.id,
        to: `/catalog/${m.id}`,
        label: m.title,
        sub: m.code,
        group: m.group,
        icon: TAB_ICON_MAP[tabKey] || 'layers',
      })
    }
    // Ghim nhóm danh mục trọng tâm lên đầu tab Danh mục & Hệ thống
    const pinIdx = new Map(SYSTEM_PINNED_IDS.map((id, idx) => [id, idx]))
    buckets.system.sort((a, b) => {
      const pa = pinIdx.has(a.id) ? pinIdx.get(a.id) : 9999
      const pb = pinIdx.has(b.id) ? pinIdx.get(b.id) : 9999
      if (pa !== pb) return pa - pb
      return a.label.localeCompare(b.label, 'vi')
    })
    return buckets
  }, [])

  // Danh sách toàn bộ màn hình & 89 báo cáo cho Command Palette Ctrl+K
  const commandItems = useMemo(() => {
    const core = TOP_TABS.flatMap(t => (CORE_BY_TAB[t.key] || []).map(it => ({
      label: it.label,
      group: t.label,
      path: it.to,
    })))
    const catalog = CATALOG_REGISTRY.map(m => ({
      label: m.title,
      code: m.code,
      group: m.group || 'Danh mục',
      path: `/catalog/${m.id}`,
    }))
    const rpts = REPORTS_CATALOG.map(r => ({
      label: `${r.title} (${r.code})`,
      code: r.code,
      group: 'Báo cáo quản trị',
      path: `/reports?code=${encodeURIComponent(r.code)}`,
    }))
    return [...core, ...catalog, ...rpts]
  }, [])

  const activeTabMeta = useMemo(
    () => TOP_TABS.find(t => t.key === activeTab) || TOP_TABS[0],
    [activeTab]
  )

  const currentCoreItems = CORE_BY_TAB[activeTab] || []
  const currentCatalogItems = catalogByTab[activeTab] || []
  const q = subQuery.trim().toLowerCase()

  const filterList = (items) => {
    if (!q) return items
    return items.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      (it.to || '').toLowerCase().includes(q)
    )
  }

  const visibleCore = filterList(currentCoreItems)
  const visibleCatalog = filterList(currentCatalogItems)
  const visibleOverviewTiers = useMemo(() => {
    if (activeTab !== 'overview') return []
    return OVERVIEW_PROCESS_TIERS
      .map(tier => ({ ...tier, items: filterList(tier.items) }))
      .filter(tier => tier.items.length > 0)
  }, [activeTab, q])

  const groupedVisibleCatalog = useMemo(() => {
    if (activeTab === 'overview' || visibleCatalog.length === 0) return []
    const buckets = new Map()
    for (const it of visibleCatalog) {
      const grp = it.group || (activeTab === 'system' ? 'Danh mục Master (Mst_*)' : 'Phân hệ mở rộng')
      if (!buckets.has(grp)) buckets.set(grp, [])
      buckets.get(grp).push(it)
    }
    return Array.from(buckets.entries()).map(([group, items]) => ({ group, items }))
  }, [activeTab, visibleCatalog])

  const isSidebarLinkActive = (to, routerActive) => {
    if (!to.includes('?')) return routerActive
    const [base, query] = to.split('?')
    const curPath = loc.pathname === '/payments' ? '/finance' : loc.pathname
    if (curPath !== base) return false
    const want = new URLSearchParams(query)
    const cur = new URLSearchParams(loc.search)
    for (const [k, v] of want.entries()) {
      if (cur.get(k) !== v) return false
    }
    return true
  }

  // Với tab Báo cáo (89), hiển thị danh sách lọc nhanh Rpt* ngay trong sub-sidebar
  const visibleReports = useMemo(() => {
    if (activeTab !== 'reports') return []
    if (!q) return REPORTS_CATALOG
    return REPORTS_CATALOG.filter(r =>
      r.code.toLowerCase().includes(q) ||
      r.title.toLowerCase().includes(q) ||
      r.path.toLowerCase().includes(q)
    )
  }, [activeTab, q])

  const activeRptCode = searchParams.get('code') || ''

  // Breadcrumb động theo tuyến đường hiện tại
  const breadcrumb = useMemo(() => {
    const path = loc.pathname
    if (path === '/payments') {
      return { group: 'Tài chính & Thanh toán', title: 'Thanh toán · Bảo lãnh · VAT' }
    }
    for (const tab of TOP_TABS) {
      const hit = (CORE_BY_TAB[tab.key] || []).find(it => it.to === path)
      if (hit) {
        if (path === '/reports' && activeRptCode) {
          const rpt = REPORTS_CATALOG.find(r => r.code.toLowerCase() === activeRptCode.toLowerCase())
          if (rpt) return { group: tab.label, title: `${rpt.code} — ${rpt.title}` }
        }
        return { group: tab.label, title: hit.label }
      }
    }
    if (path.startsWith('/catalog/')) {
      const id = path.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { group: activeTabMeta.label, title: mod.title }
    }
    return { group: activeTabMeta.label, title: 'Hệ thống Quản trị DMS Pro' }
  }, [loc.pathname, activeRptCode, activeTabMeta.label])

  const handleSelectTab = (tab) => {
    setActiveTab(tab.key)
    setSubQuery('')
    navigate(tab.defaultTo)
  }

  const showSidebarSearch = activeTab === 'system' || activeTab === 'reports' || (currentCoreItems.length + currentCatalogItems.length) > 4
  const searchPlaceholder = activeTab === 'system'
    ? 'Tìm nhanh danh mục Mst_*...'
    : activeTab === 'reports'
      ? 'Tìm nhanh báo cáo Rpt*...'
      : 'Lọc nhanh phân hệ...'

  const totalTabItems = activeTab === 'reports'
    ? REPORTS_CATALOG.length + 1
    : activeTab === 'overview'
      ? OVERVIEW_PROCESS_TIERS.reduce((sum, t) => sum + t.items.length, 0) + currentCatalogItems.length
      : currentCoreItems.length + currentCatalogItems.length

  return (
    <div className="dms-shell">
      {/* ── Solid Navy Top Navbar (56px) ── */}
      <header className="dms-topbar">
        <div className="dms-topbar-brand-group">
          <button
            type="button"
            className="dms-hamburger-btn"
            onClick={() => setMobileNavOpen(o => !o)}
            aria-label="Mở menu"
            aria-expanded={mobileNavOpen}
          >
            ☰
          </button>
          <NavLink to="/" className="dms-brand" onClick={() => { setActiveTab('overview'); setSubQuery(''); setMobileNavOpen(false) }}>
            <div className="dms-brand-mark">HTC</div>
            <div>
              <div className="dms-brand-name">Hyundai DMS Pro</div>
              <div className="dms-brand-sub">Thành Công · DMS Pro</div>
            </div>
          </NavLink>
        </div>

        <nav className="dms-top-tabs" aria-label="Phân khu nghiệp vụ chính">
          {TOP_TABS.map(tab => (
            <button
              key={tab.key}
              type="button"
              className={`dms-top-tab ${activeTab === tab.key ? 'active' : ''}`}
              onClick={() => handleSelectTab(tab)}
              title={tab.title}
              data-tab={tab.key}
            >
              <Icon name={tab.icon} size={14} />
              <span>{tab.label}</span>
            </button>
          ))}
        </nav>

        <div className="dms-top-right">
          <a
            href="/api/v1/export/dms-summary.xlsx"
            className="dms-top-btn"
            style={{ background: 'rgba(16,185,129,0.28)', borderColor: 'rgba(167,243,208,0.45)' }}
            title="Xuất báo cáo tổng hợp DMS ra Excel (.xlsx)"
          >
            <Icon name="order" size={13} />
            <span>Xuất Excel (.xlsx)</span>
          </a>
          <a
            href="/api/v1/export/dms-summary.pdf"
            target="_blank"
            rel="noopener noreferrer"
            className="dms-top-btn"
            style={{ background: 'rgba(239,68,68,0.28)', borderColor: 'rgba(254,202,202,0.45)' }}
            title="In hoặc tải báo cáo tổng hợp DMS dạng PDF"
          >
            <Icon name="printer" size={13} />
            <span>In / Tải PDF</span>
          </a>
          <button
            type="button"
            className="dms-top-btn"
            onClick={() => setCmdOpen(true)}
            title="Tìm nhanh toàn hệ thống (Ctrl+K)"
          >
            <Icon name="search" size={13} />
            <span className="dms-kbd">Ctrl+K</span>
          </button>
          <a
            href="https://minisso.onrender.com/customer"
            target="_blank"
            rel="noopener noreferrer"
            className="dms-top-btn"
            title="Mở Cổng Khách hàng SSO"
          >
            <Icon name="users" size={13} />
            <span>Cổng KH</span>
          </a>
          <button type="button" onClick={onLogout} className="dms-top-btn" title={`Đăng xuất (${user?.email || ''})`}>
            <span>Đăng xuất</span>
          </button>
        </div>
      </header>

      {/* ── Body: Clean White Collapsible Sub-Sidebar + Main Workspace ── */}
      <div className="dms-body">
        {mobileNavOpen && (
          <div
            className="mobile-nav-backdrop"
            onClick={() => setMobileNavOpen(false)}
            aria-hidden="true"
          />
        )}
        <aside className={`dms-sidebar ${sidebarCollapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`} aria-label="Menu phân hệ con">
          <div className="dms-sidebar-head">
            <span className="dms-sidebar-title">{activeTabMeta.label}</span>
            <div className="row" style={{ gap: 6 }}>
              <button
                type="button"
                className="dms-collapse-btn"
                onClick={() => setSidebarCollapsed(c => !c)}
                title={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
                aria-label={sidebarCollapsed ? 'Mở rộng sidebar' : 'Thu gọn sidebar'}
              >
                {sidebarCollapsed ? '»' : '«'}
              </button>
              <button
                type="button"
                className="dms-sidebar-mobile-close"
                onClick={() => setMobileNavOpen(false)}
                aria-label="Đóng menu"
              >
                ✕
              </button>
            </div>
          </div>

          {showSidebarSearch && (
            <div className="dms-sidebar-search">
              <input
                type="search"
                placeholder={searchPlaceholder}
                value={subQuery}
                onChange={e => setSubQuery(e.target.value)}
                aria-label={searchPlaceholder}
              />
            </div>
          )}

          <nav className="dms-subnav">
            {activeTab === 'overview' ? (
              visibleOverviewTiers.map(tier => (
                <React.Fragment key={tier.key}>
                  <div className="dms-subsec">
                    <span>{tier.title}</span>
                    <span>{tier.items.length}</span>
                  </div>
                  {tier.items.map(it => (
                    <NavLink
                      key={it.to}
                      to={it.to}
                      end={it.end}
                      title={it.label}
                      className={({ isActive }) => `dms-sublink ${isSidebarLinkActive(it.to, isActive) ? 'active' : ''}`}
                    >
                      <Icon name={it.icon || 'layers'} size={15} />
                      <span className="dms-sublink-label">{it.label}</span>
                      {it.count !== undefined && <span className="dms-sublink-badge">{it.count}</span>}
                    </NavLink>
                  ))}
                </React.Fragment>
              ))
            ) : (
              <>
                {visibleCore.length > 0 && (
                  <>
                    <div className="dms-subsec">
                      <span>Nghiệp vụ chính</span>
                      <span>{visibleCore.length}</span>
                    </div>
                    {visibleCore.map(it => (
                      <NavLink
                        key={it.to}
                        to={it.to}
                        end={it.end}
                        title={it.label}
                        className={({ isActive }) => `dms-sublink ${isSidebarLinkActive(it.to, isActive) || (it.to === '/finance' && loc.pathname === '/payments') ? 'active' : ''}`}
                      >
                        <Icon name={it.icon || 'layers'} size={15} />
                        <span className="dms-sublink-label">{it.label}</span>
                        {it.count !== undefined && <span className="dms-sublink-badge">{it.count}</span>}
                      </NavLink>
                    ))}
                  </>
                )}

                {groupedVisibleCatalog.map(grp => (
                  <React.Fragment key={grp.group}>
                    <div className="dms-subsec">
                      <span>{grp.group}</span>
                      <span>{grp.items.length}</span>
                    </div>
                    {grp.items.map(it => (
                      <NavLink
                        key={it.to}
                        to={it.to}
                        title={`${it.label} (${it.sub})`}
                        className={({ isActive }) => `dms-sublink ${isActive ? 'active' : ''}`}
                      >
                        <Icon name={it.icon || 'layers'} size={15} />
                        <span className="dms-sublink-label">{it.label}</span>
                      </NavLink>
                    ))}
                  </React.Fragment>
                ))}
              </>
            )}

            {activeTab === 'reports' && visibleReports.length > 0 && (
              <>
                <div className="dms-subsec">
                  <span>Danh sách Báo cáo Rpt*</span>
                  <span>{visibleReports.length}</span>
                </div>
                {visibleReports.map(r => {
                  const isActiveRpt = loc.pathname === '/reports' && activeRptCode.toLowerCase() === r.code.toLowerCase()
                  return (
                    <NavLink
                      key={r.id}
                      to={`/reports?code=${encodeURIComponent(r.code)}`}
                      title={`${r.code} — ${r.title}`}
                      className={`dms-sublink ${isActiveRpt ? 'active' : ''}`}
                    >
                      <Icon name="chart" size={14} />
                      <span className="dms-sublink-label">{r.title === r.code ? r.code : `${r.title}`}</span>
                    </NavLink>
                  )
                })}
              </>
            )}

            {(activeTab === 'overview' ? visibleOverviewTiers.length === 0 : (visibleCore.length === 0 && visibleCatalog.length === 0 && visibleReports.length === 0)) && (
              <div className="muted center" style={{ padding: '18px 10px' }}>
                Không tìm thấy mục phù hợp.
              </div>
            )}
          </nav>

          <div className="dms-sidebar-foot">
            <span title={user?.email || ''}>{user?.email || 'DMS Pro SPA'}</span>
            <span>{totalTabItems} mục</span>
          </div>
        </aside>

        <div className="dms-main">
          <div className="dms-subbar">
            <div className="breadcrumb">
              <span>Hyundai Thành Công</span>
              <span>›</span>
              <span>{breadcrumb.group}</span>
              <span>›</span>
              <strong>{breadcrumb.title}</strong>
            </div>
            <div className="row">
              <NavLink to="/sales-orders" className="btn ghost sm">+ Đơn hàng</NavLink>
              <NavLink to="/dealer-contracts" className="btn ghost sm">+ Hợp đồng</NavLink>
              <NavLink to="/reports" className="btn sm">89 Báo cáo</NavLink>
            </div>
          </div>

          <main className="content-body">
            <Outlet />
          </main>
        </div>
      </div>

      <CommandPalette
        open={cmdOpen}
        onClose={() => setCmdOpen(false)}
        items={commandItems}
        onNavigate={(path) => navigate(path)}
      />

      <VinaCopilotDrawer
        botName="DmsDealerCopilot"
        roleLabel={(user?.roles || []).join(', ') || 'Dealer / Sales / Finance / Admin'}
        providerLabel="Gemini 3.5 Flash AI"
        welcomeMessage="Xin chào! Tôi là DmsDealerCopilot của Hyundai DMS Pro. Tôi có thể tra cứu hạn mức & bảo lãnh ngân hàng, tồn kho Car_VIN/Car_Car, trạng thái LXX, KPI BI FIS/ThiOnline và khởi tạo nháp đơn SOR (luôn xác nhận trước khi ghi DB)."
        suggestedPrompts={[
          'Kiểm tra hạn mức tín dụng và bảo lãnh DL001',
          'Tìm số VIN và tồn kho xe Tucson',
          'Tạo nháp đơn SOR 2 xe Tucson cho đại lý DL001',
          'Kiểm tra trạng thái lệnh xuất xe LXX',
          'Tổng hợp KPI BI FIS và ThiOnline'
        ]}
        onActionConfirmed={() => {
          window.dispatchEvent(new CustomEvent('minidms:copilot-confirmed'))
        }}
      />
    </div>
  )
}

/**
 * Thành phần gốc định tuyến toàn bộ ứng dụng Hyundai Thành Công DMS Pro (100% React SPA).
 */
export default function App() {
  const [authChecked, setAuthChecked] = useState(false)
  const [user, setUser] = useState(null)

  useEffect(() => {
    let active = true
    api.authMe()
      .then(res => {
        if (!active) return
        setUser(res?.authenticated ? (res.user || { email: 'user' }) : null)
      })
      .catch(() => {
        if (active) setUser(null)
      })
      .finally(() => {
        if (active) setAuthChecked(true)
      })

    const onUnauthorized = () => setUser(null)
    window.addEventListener('minidms:unauthorized', onUnauthorized)
    return () => {
      active = false
      window.removeEventListener('minidms:unauthorized', onUnauthorized)
    }
  }, [])

  const handleLogout = async () => {
    try { await api.authLogout() } catch { /* ignore */ }
    setUser(null)
  }

  if (!authChecked) {
    return (
      <div className="login-shell">
        <div className="login-card" style={{ textAlign: 'center' }}>
          <div className="login-brand-mark" style={{ margin: '0 auto 12px' }}>HTC</div>
          <div style={{ fontWeight: 700, color: 'var(--brand)' }}>Đang khởi tạo phiên làm việc DMS Pro...</div>
        </div>
      </div>
    )
  }

  if (!user) {
    return <LoginPage onSuccess={u => setUser(u)} />
  }

  return (
    <Routes>
      <Route element={<Shell user={user} onLogout={handleLogout} />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/sales-orders" element={<SalesOrdersPage />} />
        <Route path="/dealer-contracts" element={<DealerContractsPage />} />
        <Route path="/vehicles" element={<VehiclesPage />} />
        <Route path="/delivery-orders" element={<DeliveryOrdersPage />} />
        <Route path="/deals" element={<DealsPage />} />
        <Route path="/finance" element={<PaymentsFinancePage />} />
        <Route path="/payments" element={<PaymentsFinancePage />} />
        <Route path="/system-master" element={<SystemMasterMultiLinePage />} />
        <Route path="/pivot-du-kien-co-lxx" element={<PivotLxxExpectPage />} />
        <Route path="/penalty-pmt-delay" element={<PenaltyPmtDelayPage />} />
        <Route path="/bi-fis" element={<BiFisIntegrationPage />} />
        <Route path="/thi-online" element={<ThiOnlineExamPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
