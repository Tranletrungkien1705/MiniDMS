/**
 * App.jsx — Vỏ ứng dụng 1-Sidebar + Topbar Hub chuẩn VinaCore UI/UX Pro Max cho VinaCore DMS Pro.
 * - Clean White Sticky Topbar (.dms-topbar, 56px): Toggle + VinaAppSwitcherButton + Brand + Context Breadcrumb + Ctrl+K + VinaNotifBell + VinaLanguageSwitcher + User/Logout
 * - Single Collapsible Left Sidebar (.dms-sidebar, 256px) mặc định ĐÓNG toàn bộ nhóm + Mobile Slide-Over Drawer (390x844)
 * - Global VinaRowDetailHost + Command Palette (Ctrl+K) tìm nhanh toàn bộ 189+ phân hệ & 89 báo cáo.
 */
import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import {
  AlertTriangle,
  ArrowLeft,
  BarChart3,
  Building2,
  Car,
  ChevronDown,
  ChevronRight,
  ClipboardCheck,
  CreditCard,
  FileCheck2,
  FileSpreadsheet,
  FileText,
  FolderKanban,
  Handshake,
  Layers,
  LayoutDashboard,
  LogOut,
  Menu,
  PanelLeftClose,
  PanelLeftOpen,
  Printer,
  Search,
  Settings,
  ShieldCheck,
  Table2,
  Truck,
  User,
  Users,
  Warehouse,
  X,
} from 'lucide-react'
import { api } from './api'
import './vinacore-ui/styles/vinacore-responsive.css'
import {
  VinaAppSwitcherButton,
  VinaNotifBell,
  VinaRowDetailHost,
  VinaLanguageSwitcher,
  VinaCopilotDrawer,
  VinaPageExportProvider,
  useVinaPageExportContext,
} from './vinacore-ui'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette } from './components/EnterprisePrimitives'
import { Flash, Modal } from './components/UiKit'
import DashboardPage from './pages/DashboardPage'
import SalesOrdersPage from './pages/SalesOrdersPage'
import DealerContractsPage from './pages/DealerContractsPage'
import VehiclesPage from './pages/VehiclesPage'
import DeliveryOrdersPage from './pages/DeliveryOrdersPage'
import DealsPage from './pages/DealsPage'
import DmsDocumentDetailPage from './pages/DmsDocumentDetailPage'
import VehicleDossierPage from './pages/VehicleDossierPage'
import PaymentsFinancePage from './pages/PaymentsFinancePage'
import SystemMasterMultiLinePage from './pages/SystemMasterMultiLinePage'
import GenericModulePage from './pages/GenericModulePage'
import ReportsHubPage from './pages/ReportsHubPage'
import PivotLxxExpectPage from './pages/PivotLxxExpectPage'
import PenaltyPmtDelayPage from './pages/PenaltyPmtDelayPage'
import BiFisIntegrationPage from './pages/BiFisIntegrationPage'
import ThiOnlineExamPage from './pages/ThiOnlineExamPage'
import IntegrationsTemplatesHubPage from './pages/IntegrationsTemplatesHubPage'

const IC = { size: 18, strokeWidth: 1.85, 'aria-hidden': true }
const DEFAULT_SSO_ORIGIN =
  (typeof import.meta !== 'undefined' && import.meta.env?.VITE_SSO_ORIGIN) ||
  'https://minisso-pw2f.onrender.com'

const OVERVIEW_PROCESS_TIERS = [
  {
    key: 'tier-1',
    title: '1. Đầu vào & Kế hoạch',
    icon: FolderKanban,
    items: [
      { to: '/', label: 'Tổng quan Điều hành', icon: LayoutDashboard, end: true },
      { to: '/catalog/ord-order-plan-htmvs', label: 'Kế hoạch đặt hàng', icon: Layers },
      { to: '/catalog/business-plans', label: 'Kế hoạch kinh doanh năm', icon: BarChart3 },
      { to: '/sales-orders', label: 'Đơn hàng đại lý', icon: FileText },
      { to: '/pivot-du-kien-co-lxx', label: 'Xe dự kiến xuất kho', icon: Table2 },
    ],
  },
  {
    key: 'tier-2',
    title: '2. Điều phối & Kho vận',
    icon: Truck,
    items: [
      { to: '/vehicles', label: 'Phân bổ & ghép số khung', icon: Car },
      { to: '/delivery-orders', label: 'Lệnh xuất xe', icon: Truck },
      { to: '/finance?tab=docreq', label: 'Đề nghị giấy tờ xe', icon: FileCheck2 },
      { to: '/catalog/sto-transp-req-nbs', label: 'Yêu cầu vận chuyển nội bộ', icon: Truck },
    ],
  },
  {
    key: 'tier-3',
    title: '3. Tài chính, Bảo lãnh & Bàn giao',
    icon: CreditCard,
    items: [
      { to: '/finance?tab=guarantees', label: 'Phê duyệt & Bảo lãnh NH', icon: ShieldCheck },
      { to: '/finance?tab=payments', label: 'Thanh toán', icon: CreditCard },
      { to: '/dealer-contracts', label: 'Hợp đồng đại lý', icon: ClipboardCheck },
      { to: '/finance?tab=vat', label: 'Hóa đơn VAT', icon: FileText },
      { to: '/deals', label: 'Bàn giao xe & Hồ sơ ĐK', icon: Handshake },
      { to: '/penalty-pmt-delay', label: 'Phạt chậm thanh toán', icon: AlertTriangle },
    ],
  },
  {
    key: 'tier-4',
    title: '4. Danh mục & Báo cáo',
    icon: BarChart3,
    items: [
      { to: '/integrations-hub', label: 'Tích hợp BI FIS · Thi Online · Mẫu in DMS', icon: FileSpreadsheet },
      { to: '/reports', label: 'Trung tâm báo cáo', icon: BarChart3, count: REPORTS_CATALOG.length },
      { to: '/reports?tab=templates', label: 'Mẫu in & biểu mẫu', icon: Printer, count: 18 },
      { to: '/bi-fis', label: 'Tích hợp báo cáo BI', icon: BarChart3 },
      { to: '/thi-online', label: 'Thi trực tuyến', icon: Users },
      { to: '/system-master', label: 'Thiết lập hệ thống', icon: Settings },
      { to: '/catalog/mst-dealers', label: 'Đại lý', icon: Building2 },
      { to: '/catalog/mst-car-models', label: 'Dòng xe', icon: Car },
      { to: '/catalog/mst-car-specs', label: 'Spec xe', icon: Layers },
      { to: '/catalog/mst-car-colors', label: 'Màu xe', icon: Layers },
      { to: '/catalog/mst-provinces', label: 'Tỉnh / Thành', icon: Layers },
      { to: '/catalog/mst-districts', label: 'Quận / Huyện', icon: Layers },
      { to: '/catalog/dls-dealer-customers', label: 'Khách hàng', icon: Users },
      { to: '/catalog/mst-storages', label: 'Kho xe', icon: Warehouse },
      { to: '/catalog/mst-banks', label: 'Ngân hàng', icon: CreditCard },
      { to: '/catalog/mst-areas', label: 'Khu vực', icon: Layers },
    ],
  },
]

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

function resolveGroupIcon(groupName = '') {
  const g = groupName.toLowerCase()
  if (g.includes('kho') || g.includes('vận chuyển') || g.includes('pdi')) return Warehouse
  if (g.includes('hợp đồng') || g.includes('đại lý') || g.includes('bán hàng')) return ClipboardCheck
  if (g.includes('thanh toán') || g.includes('tài chính') || g.includes('hoa hồng')) return CreditCard
  if (g.includes('báo cáo') || g.includes('pivot')) return Table2
  return Layers
}

/** Màn hình KHÔNG phải dạng bảng/báo cáo → tuyệt đối không hiển thị nút xuất file. */
const NON_EXPORT_PATHS = ['/', '/system-master', '/bi-fis', '/thi-online']

function resolveActiveGroupKeys(pathname, search) {
  const p = pathname === '/payments' ? '/finance' : pathname
  const cur = new URLSearchParams(search)
  const keys = []
  for (const tier of OVERVIEW_PROCESS_TIERS) {
    const hit = tier.items.some(it => {
      const [base, query] = it.to.split('?')
      if (base !== p) return false
      if (!query) return true
      for (const [k, v] of new URLSearchParams(query).entries()) {
        if (cur.get(k) !== v) return false
      }
      return true
    })
    if (hit) { keys.push(tier.key); break }
  }
  if (p.startsWith('/catalog/')) keys.push('master')
  if (p.startsWith('/reports')) keys.push('reports')
  return keys
}

/**
 * Khung điều hướng DMS Pro 1 menu duy nhất (Clean Topbar + Single Collapsible Left Sidebar + Ctrl+K).
 */
function Shell({ user, session, onLogout }) {
  const loc = useLocation()
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const { exportConfig } = useVinaPageExportContext()

  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [subQuery, setSubQuery] = useState('')
  // Mặc định ĐÓNG tất cả nhóm menu khi mới vào.
  const [openGroups, setOpenGroups] = useState({})
  const [cmdOpen, setCmdOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [exportBusy, setExportBusy] = useState('')
  const [exportErr, setExportErr] = useState('')

  useEffect(() => {
    setMobileNavOpen(false)
    setExportErr('')
  }, [loc.pathname, loc.search])

  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(o => !o)
      }
      if (e.key === 'Escape') {
        setMobileNavOpen(false)
        setSessionModalOpen(false)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [])

  const groupedCatalog = useMemo(() => {
    const pinIdx = new Map(SYSTEM_PINNED_IDS.map((id, idx) => [id, idx]))
    const buckets = new Map()
    for (const m of CATALOG_REGISTRY) {
      const grp = m.group || 'Danh mục & Phân hệ'
      if (!buckets.has(grp)) buckets.set(grp, [])
      buckets.get(grp).push({
        id: m.id,
        to: `/catalog/${m.id}`,
        label: m.title,
        sub: m.code,
        group: grp,
        icon: resolveGroupIcon(grp),
      })
    }
    return Array.from(buckets.entries()).map(([group, items]) => {
      items.sort((a, b) => {
        const pa = pinIdx.has(a.id) ? pinIdx.get(a.id) : 9999
        const pb = pinIdx.has(b.id) ? pinIdx.get(b.id) : 9999
        if (pa !== pb) return pa - pb
        return a.label.localeCompare(b.label, 'vi')
      })
      return { group, items }
    })
  }, [])

  const commandItems = useMemo(() => {
    const core = OVERVIEW_PROCESS_TIERS.flatMap(t => t.items.map(it => ({
      label: it.label,
      group: t.title,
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

  const q = subQuery.trim().toLowerCase()
  const isGroupOpen = (key) => Boolean(q) || Boolean(openGroups[key])
  const toggleGroup = (key) => setOpenGroups(prev => ({ ...prev, [key]: !prev[key] }))
  const filterList = (items) => {
    if (!q) return items
    return items.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      (it.to || '').toLowerCase().includes(q)
    )
  }

  const visibleTiers = useMemo(() => (
    OVERVIEW_PROCESS_TIERS
      .map(tier => ({ ...tier, items: filterList(tier.items) }))
      .filter(tier => tier.items.length > 0)
  ), [q])

  const visibleCatalogGroups = useMemo(() => (
    groupedCatalog
      .map(g => ({ ...g, items: filterList(g.items) }))
      .filter(g => g.items.length > 0)
  ), [groupedCatalog, q])

  const visibleReports = useMemo(() => {
    if (!q) return REPORTS_CATALOG
    return REPORTS_CATALOG.filter(r =>
      r.code.toLowerCase().includes(q) ||
      r.title.toLowerCase().includes(q) ||
      r.path.toLowerCase().includes(q)
    )
  }, [q])

  const activeRptCode = searchParams.get('code') || ''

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

  const breadcrumb = useMemo(() => {
    const path = loc.pathname
    if (path === '/sales-orders/new') return { group: '1. Đầu vào & Kế hoạch', title: 'Tạo mới Đơn đặt hàng đại lý' }
    if (path.startsWith('/sales-orders/')) return { group: '1. Đầu vào & Kế hoạch', title: `Đơn đặt hàng ${decodeURIComponent(path.replace('/sales-orders/', ''))}` }
    if (path === '/dealer-contracts/new') return { group: '3. Tài chính, Bảo lãnh & Bàn giao', title: 'Tạo mới Hợp đồng đại lý' }
    if (path.startsWith('/dealer-contracts/')) return { group: '3. Tài chính, Bảo lãnh & Bàn giao', title: `Hợp đồng đại lý ${decodeURIComponent(path.replace('/dealer-contracts/', ''))}` }
    if (path === '/delivery-orders/new') return { group: '2. Điều phối & Kho vận', title: 'Tạo mới Lệnh xuất xe (LXX)' }
    if (path.startsWith('/delivery-orders/')) return { group: '2. Điều phối & Kho vận', title: `Lệnh xuất xe ${decodeURIComponent(path.replace('/delivery-orders/', ''))}` }
    if (path === '/deals/new') return { group: '3. Tài chính, Bảo lãnh & Bàn giao', title: 'Tạo Giao dịch bán xe' }
    if (path.startsWith('/deals/')) return { group: '3. Tài chính, Bảo lãnh & Bàn giao', title: `Giao dịch ${decodeURIComponent(path.replace('/deals/', ''))}` }
    if (path === '/vehicles/new') return { group: '2. Điều phối & Kho vận', title: 'Thêm mới Hồ sơ xe' }
    if (path.startsWith('/vehicles/')) return { group: '2. Điều phối & Kho vận', title: `Hồ sơ xe ${decodeURIComponent(path.replace('/vehicles/', ''))}` }
    if (path === '/payments') {
      return { group: 'Tài chính & Thanh toán', title: 'Thanh toán · Bảo lãnh · VAT' }
    }
    if (path === '/reports' && activeRptCode) {
      const rpt = REPORTS_CATALOG.find(r => r.code.toLowerCase() === activeRptCode.toLowerCase())
      if (rpt) return { group: 'Trung tâm báo cáo', title: `${rpt.code} — ${rpt.title}` }
    }
    for (const tier of OVERVIEW_PROCESS_TIERS) {
      const hit = tier.items.find(it => isSidebarLinkActive(it.to, loc.pathname === it.to.split('?')[0]))
      if (hit) return { group: tier.title, title: hit.label }
    }
    if (path.startsWith('/catalog/')) {
      const id = path.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { group: mod.group || 'Danh mục dùng chung', title: mod.title }
    }
    return { group: 'VinaCore DMS Pro', title: 'Hệ thống quản trị bán xe' }
  }, [loc.pathname, loc.search, activeRptCode])

  async function handleTopExport(kind) {
    if (exportBusy) return
    const fn = kind === 'xlsx' ? exportConfig?.onExportExcel : exportConfig?.onExportPdf
    if (!fn) {
      setExportErr(`Màn hình "${breadcrumb.title}" đang tải dữ liệu để xuất ${kind.toUpperCase()}.`)
      return
    }
    setExportBusy(kind)
    setExportErr('')
    try {
      await fn()
    } catch (e) {
      setExportErr(e?.message || 'Xuất tệp thất bại.')
    } finally {
      setExportBusy('')
    }
  }

  const pageExport = exportConfig
  const exportAllowed = !NON_EXPORT_PATHS.includes(loc.pathname)
  const hasPageExport = exportAllowed && Boolean(pageExport?.onExportExcel || pageExport?.onExportPdf)

  const ssoAuthority = session?.ssoAuthority || DEFAULT_SSO_ORIGIN
  const ssoPortalUrl = session?.ssoPortalUrl || `${ssoAuthority}/portal`
  const tenantName = session?.tenant || user?.tenant || ''
  const displayName = user?.userName || session?.name || user?.email || session?.email || 'Tài khoản'
  const totalNavCount = OVERVIEW_PROCESS_TIERS.reduce((s, t) => s + t.items.length, 0) + CATALOG_REGISTRY.length + REPORTS_CATALOG.length

  return (
    <div className={`dms-shell ${sidebarCollapsed ? 'sidebar-collapsed' : ''}`}>
      <VinaRowDetailHost />
      <header className="dms-topbar vc-topbar">
        <div className="dms-topbar-brand-group">
          <button
            type="button"
            className="dms-hamburger-btn"
            onClick={() => setMobileNavOpen(o => !o)}
            aria-label="Mở menu điều hướng"
            aria-expanded={mobileNavOpen}
          >
            <Menu {...IC} />
          </button>
          <button
            type="button"
            className="vc-tb-btn vc-tb-icon dms-sidebar-toggle-btn"
            onClick={() => setSidebarCollapsed(c => !c)}
            title={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
            aria-label={sidebarCollapsed ? 'Mở rộng sidebar' : 'Thu gọn sidebar'}
            aria-pressed={sidebarCollapsed}
          >
            {sidebarCollapsed ? <PanelLeftOpen {...IC} /> : <PanelLeftClose {...IC} />}
          </button>
          <VinaAppSwitcherButton />
          <NavLink to="/" className="dms-brand" onClick={() => { setSubQuery(''); setMobileNavOpen(false) }}>
            <div className="dms-brand-mark">VC</div>
            <div className="dms-brand-copy">
              <div className="dms-brand-name">VinaCore DMS Pro</div>
              <div className="dms-brand-sub">VinaCore · DMS Pro</div>
            </div>
          </NavLink>
        </div>

        <div className="vc-top-context">
          <span className="dms-ctx-group">{breadcrumb.group}</span>
          <span className="dms-ctx-sep">/</span>
          <strong className="dms-ctx-title">{breadcrumb.title}</strong>
        </div>

        <div className="dms-top-right">
          <button
            type="button"
            className="vc-tb-btn dms-cmd-trigger"
            onClick={() => setCmdOpen(true)}
            title="Tìm nhanh toàn hệ thống (Ctrl+K)"
            aria-label="Tìm nhanh toàn hệ thống"
          >
            <Search {...IC} />
            <span className="dms-kbd">Ctrl+K</span>
          </button>
          <VinaNotifBell />
          <VinaLanguageSwitcher />
          <button
            type="button"
            className="vc-tb-btn dms-user-btn"
            onClick={() => setSessionModalOpen(true)}
            title={`Tổ chức: ${tenantName} · ${user?.email || session?.email || ''}`}
          >
            <User {...IC} />
            <span className="dms-user-text">{tenantName ? `[${tenantName}] ` : ''}{displayName}</span>
          </button>
          <button
            type="button"
            onClick={onLogout}
            className="vc-tb-btn dms-logout-btn"
            title={`Đăng xuất (${user?.email || session?.email || ''})`}
            aria-label="Đăng xuất"
          >
            <LogOut {...IC} />
            <span className="dms-logout-label">Đăng xuất</span>
          </button>
        </div>
      </header>

      <div className="dms-body">
        {mobileNavOpen && (
          <div
            className="mobile-nav-backdrop"
            onClick={() => setMobileNavOpen(false)}
            aria-hidden="true"
          />
        )}
        <aside className={`dms-sidebar ${sidebarCollapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`} aria-label="Menu điều hướng DMS">
          <div className="dms-sidebar-head">
            <span className="dms-sidebar-title">Điều hướng</span>
            <div className="row" style={{ gap: 6 }}>
              <button
                type="button"
                className="dms-collapse-btn"
                onClick={() => setSidebarCollapsed(c => !c)}
                title={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
                aria-label={sidebarCollapsed ? 'Mở rộng sidebar' : 'Thu gọn sidebar'}
              >
                {sidebarCollapsed ? <PanelLeftOpen {...IC} /> : <PanelLeftClose {...IC} />}
              </button>
              <button
                type="button"
                className="dms-sidebar-mobile-close"
                onClick={() => setMobileNavOpen(false)}
                aria-label="Đóng menu"
              >
                <X {...IC} />
              </button>
            </div>
          </div>

          <div className="dms-sidebar-search">
            <input
              type="search"
              placeholder="Tìm chức năng, danh mục, báo cáo..."
              value={subQuery}
              onChange={e => setSubQuery(e.target.value)}
              aria-label="Lọc nhanh menu DMS"
            />
          </div>

          <nav className="dms-subnav">
            {visibleTiers.map(tier => {
              const TierIcon = tier.icon || Layers
              const expanded = isGroupOpen(tier.key)
              return (
                <div key={tier.key} className="dms-nav-group">
                  <button
                    type="button"
                    className="dms-subsec dms-group-btn"
                    aria-expanded={expanded}
                    onClick={() => toggleGroup(tier.key)}
                  >
                    <span className="dms-group-label">
                      <span className="dms-nav-ico"><TierIcon {...IC} /></span>
                      <span className="dms-group-text">{tier.title}</span>
                    </span>
                    <span className="dms-group-meta">
                      <span className="dms-group-count">{tier.items.length}</span>
                      <span className="dms-group-chev" aria-hidden="true">
                        {expanded ? <ChevronDown size={16} strokeWidth={1.85} /> : <ChevronRight size={16} strokeWidth={1.85} />}
                      </span>
                    </span>
                  </button>
                  {expanded && tier.items.map(it => {
                    const ItemIcon = it.icon || Layers
                    return (
                      <NavLink
                        key={it.to}
                        to={it.to}
                        end={it.end}
                        title={it.label}
                        onClick={() => setMobileNavOpen(false)}
                        className={({ isActive }) => `dms-sublink ${isSidebarLinkActive(it.to, isActive) || (it.to === '/finance?tab=payments' && loc.pathname === '/payments') ? 'active' : ''}`}
                      >
                        <span className="dms-nav-ico"><ItemIcon {...IC} /></span>
                        <span className="dms-sublink-label">{it.label}</span>
                        {it.count !== undefined && <span className="dms-sublink-badge">{it.count}</span>}
                      </NavLink>
                    )
                  })}
                </div>
              )
            })}

            <div className="dms-nav-group">
              <button
                type="button"
                className="dms-subsec dms-group-btn"
                onClick={() => toggleGroup('master')}
                aria-expanded={isGroupOpen('master')}
              >
                <span className="dms-group-label">
                  <span className="dms-nav-ico"><Layers {...IC} /></span>
                  <span className="dms-group-text">5. Danh mục dùng chung</span>
                </span>
                <span className="dms-group-meta">
                  <span className="dms-group-count">{CATALOG_REGISTRY.length}</span>
                  <span className="dms-group-chev" aria-hidden="true">
                    {isGroupOpen('master') ? <ChevronDown size={16} strokeWidth={1.85} /> : <ChevronRight size={16} strokeWidth={1.85} />}
                  </span>
                </span>
              </button>
              {isGroupOpen('master') && visibleCatalogGroups.map(grp => (
                <React.Fragment key={grp.group}>
                  <div className="dms-subcat-label">
                    <span>{grp.group}</span>
                    <span className="dms-group-count">{grp.items.length}</span>
                  </div>
                  {grp.items.map(it => {
                    const ItemIcon = it.icon || Layers
                    return (
                      <NavLink
                        key={it.to}
                        to={it.to}
                        title={`${it.label} (${it.sub})`}
                        onClick={() => setMobileNavOpen(false)}
                        className={({ isActive }) => `dms-sublink ${isActive ? 'active' : ''}`}
                      >
                        <span className="dms-nav-ico"><ItemIcon {...IC} /></span>
                        <span className="dms-sublink-label">{it.label}</span>
                      </NavLink>
                    )
                  })}
                </React.Fragment>
              ))}
            </div>

            <div className="dms-nav-group">
              <button
                type="button"
                className="dms-subsec dms-group-btn"
                onClick={() => toggleGroup('reports')}
                aria-expanded={isGroupOpen('reports')}
              >
                <span className="dms-group-label">
                  <span className="dms-nav-ico"><BarChart3 {...IC} /></span>
                  <span className="dms-group-text">6. Báo cáo</span>
                </span>
                <span className="dms-group-meta">
                  <span className="dms-group-count">{REPORTS_CATALOG.length}</span>
                  <span className="dms-group-chev" aria-hidden="true">
                    {isGroupOpen('reports') ? <ChevronDown size={16} strokeWidth={1.85} /> : <ChevronRight size={16} strokeWidth={1.85} />}
                  </span>
                </span>
              </button>
              {isGroupOpen('reports') && visibleReports.map(r => {
                const isActiveRpt = loc.pathname === '/reports' && activeRptCode.toLowerCase() === r.code.toLowerCase()
                return (
                  <NavLink
                    key={r.id}
                    to={`/reports?code=${encodeURIComponent(r.code)}`}
                    title={`${r.code} — ${r.title}`}
                    onClick={() => setMobileNavOpen(false)}
                    className={`dms-sublink ${isActiveRpt ? 'active' : ''}`}
                  >
                    <span className="dms-nav-ico"><BarChart3 {...IC} /></span>
                    <span className="dms-sublink-label">{r.title === r.code ? r.code : r.title}</span>
                  </NavLink>
                )
              })}
            </div>

            {visibleTiers.length === 0 && visibleCatalogGroups.length === 0 && visibleReports.length === 0 && (
              <div className="muted center" style={{ padding: '18px 10px' }}>
                Không tìm thấy mục phù hợp.
              </div>
            )}
          </nav>

          <div className="dms-sidebar-foot">
            <a href={ssoPortalUrl} target="_blank" rel="noreferrer" className="dms-foot-link">
              <ArrowLeft size={15} strokeWidth={1.85} aria-hidden="true" />
              <span>Cổng ứng dụng</span>
            </a>
            <span>{totalNavCount} mục</span>
          </div>
        </aside>

        <div className="dms-main">
          <div className="dms-subbar">
            <div className="breadcrumb">
              <span>VinaCore DMS</span>
              <span>›</span>
              <span>{breadcrumb.group}</span>
              <span>›</span>
              <strong>{breadcrumb.title}</strong>
            </div>
            <div className="row">
              <NavLink to="/sales-orders/new" className="btn ghost sm">+ Đơn hàng</NavLink>
              <NavLink to="/dealer-contracts/new" className="btn ghost sm">+ Hợp đồng</NavLink>
              <NavLink to="/reports" className="btn sm">89 Báo cáo</NavLink>
            </div>
          </div>

          <main className="content-body">
            {exportErr && <Flash msg={{ ok: false, text: exportErr }} onClose={() => setExportErr('')} />}
            {hasPageExport && (
              <div className="dms-page-export-bar no-print">
                {pageExport?.onExportExcel && (
                  <button
                    type="button"
                    className="btn ghost sm"
                    disabled={Boolean(exportBusy)}
                    onClick={() => handleTopExport('xlsx')}
                    title={`Xuất Excel (.xlsx) · ${pageExport?.title || breadcrumb.title}`}
                  >
                    <FileSpreadsheet size={15} strokeWidth={1.85} aria-hidden="true" />
                    <span>{exportBusy === 'xlsx' ? 'Đang xuất...' : 'Xuất Excel (.xlsx)'}</span>
                  </button>
                )}
                {pageExport?.onExportPdf && (
                  <button
                    type="button"
                    className="btn ghost sm"
                    disabled={Boolean(exportBusy)}
                    onClick={() => handleTopExport('pdf')}
                    title={`In / Tải PDF · ${pageExport?.title || breadcrumb.title}`}
                  >
                    <Printer size={15} strokeWidth={1.85} aria-hidden="true" />
                    <span>{exportBusy === 'pdf' ? 'Đang tạo...' : 'In / Tải PDF'}</span>
                  </button>
                )}
              </div>
            )}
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

      {sessionModalOpen && (
        <Modal
          title="Tài khoản & Tổ chức (MiniSSO Tập trung)"
          size="sm"
          onClose={() => setSessionModalOpen(false)}
          footer={(
            <>
              <button
                type="button"
                className="btn danger sm"
                onClick={() => {
                  setSessionModalOpen(false)
                  onLogout()
                }}
              >
                Đăng xuất SSO
              </button>
              <a
                href={`${ssoAuthority}/privacy-consent`}
                target="_blank"
                rel="noreferrer"
                className="btn ghost sm"
                style={{ textDecoration: 'none' }}
              >
                Quản trị tài khoản &amp; NĐ 13
              </a>
            </>
          )}
        >
          <div className="dl">
            <div className="dl-item"><span className="k">Tổ chức</span><span className="v"><b>{tenantName}</b></span></div>
            <div className="dl-item"><span className="k">Người dùng</span><span className="v">{displayName}</span></div>
            <div className="dl-item"><span className="k">Email</span><span className="v">{user?.email || session?.email || '—'}</span></div>
            <div className="dl-item"><span className="k">Vai trò</span><span className="v mono">{(user?.roles || session?.roles || []).join(', ') || 'Dealer'}</span></div>
          </div>
        </Modal>
      )}

      <VinaCopilotDrawer
        key={user?.email || session?.email || 'dms'}
        apiBase=""
        botName="DmsDealerCopilot"
        ssoLoginUrl="/api/auth/sso/login"
        roleLabel={(user?.roles || session?.roles || []).join(', ') || 'Dealer / Sales / Finance / Admin'}
        providerLabel="Gemini 3.5 Flash AI"
        welcomeMessage="Xin chào! Tôi là DmsDealerCopilot của VinaCore DMS Pro. Tôi có thể tra cứu hạn mức & bảo lãnh ngân hàng, tồn kho xe VIN, trạng thái LXX, KPI BI FIS/ThiOnline và lập nháp đơn SOR (luôn xác nhận trước khi ghi DB)."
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
 * Thành phần gốc định tuyến toàn bộ ứng dụng VinaCore DMS Pro (100% React SPA).
 */
export default function App() {
  const [user, setUser] = useState(null)
  const [session, setSession] = useState({
    authenticated: false,
    checked: false,
    ssoAuthority: DEFAULT_SSO_ORIGIN,
    ssoLoginUrl: '/api/auth/sso/login',
    ssoRegisterUrl: `${DEFAULT_SSO_ORIGIN}/register`,
    ssoPortalUrl: `${DEFAULT_SSO_ORIGIN}/portal`,
  })
  const [ssoError, setSsoError] = useState('')

  useEffect(() => {
    const params = new URLSearchParams(window.location.search)
    const errCode = params.get('sso_error')
    if (errCode) {
      setSsoError(`Đăng nhập tập trung MiniSSO chưa hoàn tất (${errCode}). Vui lòng bấm Đăng nhập tập trung qua MiniSSO để thử lại.`)
      params.delete('sso_error')
      const clean = `${window.location.pathname}${params.toString() ? `?${params}` : ''}${window.location.hash}`
      window.history.replaceState({}, '', clean)
    }
  }, [])

  const startSsoLogin = useCallback(() => {
    const returnTo = `${window.location.pathname}${window.location.search}${window.location.hash}`
    const base = session?.ssoLoginUrl || '/api/auth/sso/login'
    window.location.assign(`${base}?returnTo=${encodeURIComponent(returnTo || '/')}`)
  }, [session?.ssoLoginUrl])

  useEffect(() => {
    let active = true
    Promise.all([
      api.ssoSession().catch(() => null),
      api.authMe().catch(() => null),
    ])
      .then(([ssoRes, meRes]) => {
        if (!active) return
        if (ssoRes) setSession(prev => ({ ...prev, ...ssoRes }))
        if (ssoRes?.authenticated && !ssoRes.tenant) {
          console.error('SSO claim thiếu tổ chức (tenant); từ chối đăng nhập.')
          setUser(null)
        } else if (ssoRes?.authenticated) {
          const u = meRes?.authenticated && meRes.user ? meRes.user : {}
          setUser({
            ...u,
            email: ssoRes.email || u.email || 'user',
            userName: ssoRes.name || u.userName || ssoRes.email || 'user',
            tenant: ssoRes.tenant,
            roles: (ssoRes.roles && ssoRes.roles.length > 0) ? ssoRes.roles : (u.roles || []),
            authSource: 'sso',
          })
        } else {
          setUser(null)
        }
      })
      .finally(() => {
        if (active) setSession(prev => ({ ...prev, checked: true }))
      })

    const onUnauthorized = () => setUser(null)
    window.addEventListener('minidms:unauthorized', onUnauthorized)
    return () => {
      active = false
      window.removeEventListener('minidms:unauthorized', onUnauthorized)
    }
  }, [])

  const ssoRetrying = Boolean(
    ssoError &&
      (() => {
        try {
          return sessionStorage.getItem('vc_sso_retried') !== '1'
        } catch {
          return false
        }
      })()
  )

  useEffect(() => {
    if (user) {
      try { sessionStorage.removeItem('vc_sso_retried') } catch {}
      return
    }
    if (!session.checked) return
    if (!ssoError) {
      startSsoLogin()
      return
    }
    try {
      if (sessionStorage.getItem('vc_sso_retried') !== '1') {
        const t = setTimeout(() => {
          try { sessionStorage.setItem('vc_sso_retried', '1') } catch {}
          startSsoLogin()
        }, 1200)
        return () => clearTimeout(t)
      }
    } catch {}
  }, [session.checked, user, ssoError, startSsoLogin])

  const handleLogout = async () => {
    const wasSso = user?.authSource === 'sso'
    let ssoLogoutUrl = null
    try {
      const [ssoOut] = await Promise.all([
        api.ssoLogout().catch(() => null),
        api.authLogout().catch(() => null),
      ])
      ssoLogoutUrl = ssoOut?.ssoLogoutUrl || null
    } catch { /* ignore */ }
    setUser(null)
    if (wasSso && ssoLogoutUrl) {
      window.location.assign(ssoLogoutUrl)
    }
  }

  if (!session.checked || (!user && (!ssoError || ssoRetrying))) {
    return (
      <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a' }}>
        <div style={{ textAlign: 'center', padding: 24 }}>
          <div className="login-brand-mark" style={{ margin: '0 auto 12px' }}>VC</div>
          <div style={{ fontWeight: 700, color: '#e2e8f0' }}>Đang đồng bộ phiên đăng nhập tập trung MiniSSO...</div>
        </div>
      </div>
    )
  }

  if (!user) {
    return (
      <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', padding: 16 }}>
        <div className="login-card" style={{ textAlign: 'center' }}>
          <div className="login-brand-mark" style={{ margin: '0 auto 12px' }}>VC</div>
          <div style={{ fontWeight: 700, color: 'var(--brand)', marginBottom: 8 }}>VinaCore DMS Pro</div>
          <p className="muted" style={{ marginBottom: 16 }}>{ssoError}</p>
          <button type="button" className="btn login-submit" onClick={startSsoLogin}>
            Đăng nhập qua MiniSSO
          </button>
        </div>
      </div>
    )
  }

  return (
    <VinaPageExportProvider>
      <Routes>
        <Route element={<Shell user={user} session={session} onLogout={handleLogout} />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/sales-orders" element={<SalesOrdersPage />} />
          <Route path="/sales-orders/new" element={<DmsDocumentDetailPage kind="sales-order" isNew />} />
          <Route path="/sales-orders/:sorCode" element={<DmsDocumentDetailPage kind="sales-order" />} />
          <Route path="/dealer-contracts" element={<DealerContractsPage />} />
          <Route path="/dealer-contracts/new" element={<DmsDocumentDetailPage kind="dealer-contract" isNew />} />
          <Route path="/dealer-contracts/:dlrCtrNo" element={<DmsDocumentDetailPage kind="dealer-contract" />} />
          <Route path="/vehicles" element={<VehiclesPage />} />
          <Route path="/vehicles/new" element={<VehicleDossierPage isNew />} />
          <Route path="/vehicles/:carId" element={<VehicleDossierPage />} />
          <Route path="/delivery-orders" element={<DeliveryOrdersPage />} />
          <Route path="/delivery-orders/new" element={<DmsDocumentDetailPage kind="delivery-order" isNew />} />
          <Route path="/delivery-orders/:doNo" element={<DmsDocumentDetailPage kind="delivery-order" />} />
          <Route path="/deals" element={<DealsPage />} />
          <Route path="/deals/new" element={<DmsDocumentDetailPage kind="deal" isNew />} />
          <Route path="/deals/:dealNo" element={<DmsDocumentDetailPage kind="deal" />} />
          <Route path="/finance" element={<PaymentsFinancePage />} />
          <Route path="/payments" element={<PaymentsFinancePage />} />
          <Route path="/system-master" element={<SystemMasterMultiLinePage />} />
          <Route path="/pivot-du-kien-co-lxx" element={<PivotLxxExpectPage />} />
          <Route path="/penalty-pmt-delay" element={<PenaltyPmtDelayPage />} />
          <Route path="/bi-fis" element={<BiFisIntegrationPage />} />
          <Route path="/thi-online" element={<ThiOnlineExamPage />} />
          <Route path="/integrations-hub" element={<IntegrationsTemplatesHubPage />} />
          <Route path="/reports" element={<ReportsHubPage />} />
          <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
          <Route path="*" element={<DashboardPage />} />
        </Route>
      </Routes>
    </VinaPageExportProvider>
  )
}
