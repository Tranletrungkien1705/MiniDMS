/**
 * App.jsx — Vỏ ứng dụng 1 menu thống nhất cho Hyundai Thành Công · DMS Pro.
 * - Solid Navy Top Navbar (.dms-topbar, 56px): Brand + Context Breadcrumb + Context-Aware Excel/PDF Export + Ctrl+K + MiniSSO User/Logout
 * - Clean Light White Collapsible Left Sidebar (.dms-sidebar, 248px) + Mobile Slide-Over Drawer (390x844)
 *   hiển thị toàn bộ 4 tầng quy trình lõi, Phân hệ & Danh mục Mst_* (189+) và 89 Báo cáo Rpt*.
 * - Command Palette (Ctrl+K) tìm nhanh toàn bộ 189+ phân hệ & 89 báo cáo.
 */
import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { api } from './api'
import './vinacore-ui/styles/vinacore-responsive.css'
import { VinaAppRail, VinaCopilotDrawer, VinaPageExportProvider, useVinaPageExportContext } from './vinacore-ui'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { Flash, Modal } from './components/UiKit'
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
      { to: '/reports?tab=templates', label: 'Mẫu in & 18 Biểu mẫu Gốc', icon: 'printer', count: 18 },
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
  if (g.includes('kho') || g.includes('vận chuyển') || g.includes('pdi')) return 'warehouse'
  if (g.includes('hợp đồng') || g.includes('đại lý') || g.includes('bán hàng')) return 'contract'
  if (g.includes('thanh toán') || g.includes('tài chính') || g.includes('hoa hồng')) return 'finance'
  if (g.includes('báo cáo') || g.includes('pivot')) return 'pivot'
  return 'layers'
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
  const [openGroups, setOpenGroups] = useState(() => {
    const keys = resolveActiveGroupKeys(loc.pathname, loc.search)
    const init = {}
    ;(keys.length ? keys : ['tier-1']).forEach(k => { init[k] = true })
    return init
  })
  const [cmdOpen, setCmdOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [exportBusy, setExportBusy] = useState('')
  const [exportErr, setExportErr] = useState('')

  useEffect(() => {
    setMobileNavOpen(false)
    const activeKeys = resolveActiveGroupKeys(loc.pathname, loc.search)
    if (activeKeys.length) {
      setOpenGroups(prev => {
        const next = { ...prev }
        activeKeys.forEach(k => { next[k] = true })
        return next
      })
    }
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
    if (path === '/payments') {
      return { group: 'Tài chính & Thanh toán', title: 'Thanh toán · Bảo lãnh · VAT' }
    }
    if (path === '/reports' && activeRptCode) {
      const rpt = REPORTS_CATALOG.find(r => r.code.toLowerCase() === activeRptCode.toLowerCase())
      if (rpt) return { group: 'Trung tâm 89 Báo cáo', title: `${rpt.code} — ${rpt.title}` }
    }
    for (const tier of OVERVIEW_PROCESS_TIERS) {
      const hit = tier.items.find(it => isSidebarLinkActive(it.to, loc.pathname === it.to.split('?')[0]))
      if (hit) return { group: tier.title, title: hit.label }
    }
    if (path.startsWith('/catalog/')) {
      const id = path.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { group: mod.group || 'Danh mục Master', title: mod.title }
    }
    return { group: 'Hyundai DMS Pro', title: 'Hệ thống Quản trị DMS Pro' }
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

  const ssoAuthority = session?.ssoAuthority || 'https://minisso.onrender.com'
  const ssoPortalUrl = session?.ssoPortalUrl || `${ssoAuthority}/portal`
  const tenantName = session?.tenant || user?.tenant || 'VinaCore'
  const displayName = user?.userName || session?.name || user?.email || session?.email || 'Tài khoản'
  const totalNavCount = OVERVIEW_PROCESS_TIERS.reduce((s, t) => s + t.items.length, 0) + CATALOG_REGISTRY.length + REPORTS_CATALOG.length

  return (
    <div className="dms-root">
    <VinaAppRail activeKey="DMS" />
    <div className={`dms-shell ${sidebarCollapsed ? 'sidebar-collapsed' : ''}`}>
      <header className="dms-topbar">
        <div className="dms-topbar-brand-group">
          <button
            type="button"
            className="dms-hamburger-btn"
            onClick={() => setMobileNavOpen(o => !o)}
            aria-label="Mở menu điều hướng"
            aria-expanded={mobileNavOpen}
          >
            ☰
          </button>
          <button
            type="button"
            className="dms-top-btn dms-sidebar-toggle-btn"
            onClick={() => setSidebarCollapsed(c => !c)}
            title={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
            aria-label={sidebarCollapsed ? 'Mở rộng sidebar' : 'Thu gọn sidebar'}
            aria-pressed={sidebarCollapsed}
          >
            {sidebarCollapsed ? '☰' : '⇄'}
          </button>
          <NavLink to="/" className="dms-brand" onClick={() => { setSubQuery(''); setMobileNavOpen(false) }}>
            <div className="dms-brand-mark">HTC</div>
            <div>
              <div className="dms-brand-name">Hyundai DMS Pro</div>
              <div className="dms-brand-sub">Thành Công · DMS Pro</div>
            </div>
          </NavLink>
        </div>

        <div className="vc-top-context">
          <span style={{ fontSize: 12, color: '#64748b', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
            {breadcrumb.group}
          </span>
          <span style={{ color: '#94a3b8' }}>/</span>
          <strong style={{ fontSize: 13, color: '#0e223d', whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
            {breadcrumb.title}
          </strong>
        </div>

        <div className="dms-top-right">
          <button
            type="button"
            className="dms-top-btn"
            onClick={() => setCmdOpen(true)}
            title="Tìm nhanh toàn hệ thống (Ctrl+K)"
          >
            <Icon name="search" size={13} />
            <span className="dms-kbd">Ctrl+K</span>
          </button>
          <button
            type="button"
            className="dms-top-btn"
            onClick={() => setSessionModalOpen(true)}
            title={`Tổ chức: ${tenantName} · ${user?.email || session?.email || ''}`}
          >
            <Icon name="users" size={13} />
            <span>{`[${tenantName}] ${displayName}`}</span>
          </button>
          <button type="button" onClick={onLogout} className="dms-top-btn" title={`Đăng xuất (${user?.email || session?.email || ''})`}>
            <span>Đăng xuất</span>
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
            <span className="dms-sidebar-title">Điều hướng DMS Pro</span>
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

          <div className="dms-sidebar-search">
            <input
              type="search"
              placeholder="Lọc phân hệ, Mst_*, Rpt*..."
              value={subQuery}
              onChange={e => setSubQuery(e.target.value)}
              aria-label="Lọc nhanh menu DMS"
            />
          </div>

          <nav className="dms-subnav">
            {visibleTiers.map(tier => (
              <React.Fragment key={tier.key}>
                <div className="dms-subsec">
                  <button
                    type="button"
                    className="dms-group-btn"
                    aria-expanded={isGroupOpen(tier.key)}
                    onClick={() => toggleGroup(tier.key)}
                  >
                    <span>{tier.title}</span>
                    <span>{isGroupOpen(tier.key) ? '▾' : '▸'}</span>
                  </button>
                  <span>{tier.items.length}</span>
                </div>
                {isGroupOpen(tier.key) && tier.items.map(it => (
                  <NavLink
                    key={it.to}
                    to={it.to}
                    end={it.end}
                    title={it.label}
                    onClick={() => setMobileNavOpen(false)}
                    className={({ isActive }) => `dms-sublink ${isSidebarLinkActive(it.to, isActive) || (it.to === '/finance?tab=payments' && loc.pathname === '/payments') ? 'active' : ''}`}
                  >
                    <Icon name={it.icon || 'layers'} size={15} />
                    <span className="dms-sublink-label">{it.label}</span>
                    {it.count !== undefined && <span className="dms-sublink-badge">{it.count}</span>}
                  </NavLink>
                ))}
              </React.Fragment>
            ))}

            <button
              type="button"
              className="dms-subsec"
              style={{ width: '100%', background: 'transparent', border: 'none', cursor: 'pointer', marginTop: 8 }}
              onClick={() => toggleGroup('master')}
              aria-expanded={isGroupOpen('master')}
            >
              <span>5. Danh mục Master ({CATALOG_REGISTRY.length})</span>
              <span>{isGroupOpen('master') ? '▾' : '▸'}</span>
            </button>
            {isGroupOpen('master') && visibleCatalogGroups.map(grp => (
              <React.Fragment key={grp.group}>
                <div className="dms-subsec" style={{ paddingLeft: 14, opacity: 0.85 }}>
                  <span>{grp.group}</span>
                  <span>{grp.items.length}</span>
                </div>
                {grp.items.map(it => (
                  <NavLink
                    key={it.to}
                    to={it.to}
                    title={`${it.label} (${it.sub})`}
                    onClick={() => setMobileNavOpen(false)}
                    className={({ isActive }) => `dms-sublink ${isActive ? 'active' : ''}`}
                  >
                    <Icon name={it.icon || 'layers'} size={14} />
                    <span className="dms-sublink-label">{it.label}</span>
                  </NavLink>
                ))}
              </React.Fragment>
            ))}

            <button
              type="button"
              className="dms-subsec"
              style={{ width: '100%', background: 'transparent', border: 'none', cursor: 'pointer', marginTop: 8 }}
              onClick={() => toggleGroup('reports')}
              aria-expanded={isGroupOpen('reports')}
            >
              <span>6. Báo cáo Rpt* ({REPORTS_CATALOG.length})</span>
              <span>{isGroupOpen('reports') ? '▾' : '▸'}</span>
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
                  <Icon name="chart" size={14} />
                  <span className="dms-sublink-label">{r.title === r.code ? r.code : r.title}</span>
                </NavLink>
              )
            })}

            {visibleTiers.length === 0 && visibleCatalogGroups.length === 0 && visibleReports.length === 0 && (
              <div className="muted center" style={{ padding: '18px 10px' }}>
                Không tìm thấy mục phù hợp.
              </div>
            )}
          </nav>

          <div className="dms-sidebar-foot">
            <a href={ssoPortalUrl} target="_blank" rel="noreferrer">← Cổng 39 App</a>
            <span>{totalNavCount} mục</span>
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
                    <Icon name="order" size={13} />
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
                    <Icon name="printer" size={13} />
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
            <div className="dl-item"><span className="k">Tổ chức (Tenant)</span><span className="v"><b>{tenantName}</b></span></div>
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
        welcomeMessage="Xin chào! Tôi là DmsDealerCopilot của Hyundai DMS Pro. Tôi có thể tra cứu hạn mức & bảo lãnh ngân hàng, tồn kho Car_VIN/Car_Car, trạng thái LXX, KPI BI FIS/ThiOnline và lập nháp đơn SOR (luôn xác nhận trước khi ghi DB)."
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
    </div>
  )
}

/**
 * Thành phần gốc định tuyến toàn bộ ứng dụng Hyundai Thành Công DMS Pro (100% React SPA).
 */
export default function App() {
  const [user, setUser] = useState(null)
  const [session, setSession] = useState({
    authenticated: false,
    checked: false,
    ssoAuthority: 'https://minisso.onrender.com',
    ssoLoginUrl: '/api/auth/sso/login',
    ssoRegisterUrl: 'https://minisso.onrender.com/register',
    ssoPortalUrl: 'https://minisso.onrender.com/portal',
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
        if (ssoRes?.authenticated) {
          const u = meRes?.authenticated && meRes.user ? meRes.user : {}
          setUser({
            ...u,
            email: ssoRes.email || u.email || 'user',
            userName: ssoRes.name || u.userName || ssoRes.email || 'user',
            tenant: ssoRes.tenant || 'VinaCore',
            roles: (ssoRes.roles && ssoRes.roles.length > 0) ? ssoRes.roles : (u.roles || []),
            authSource: 'sso',
          })
        } else if (meRes?.authenticated) {
          setUser({ ...(meRes.user || { email: 'user' }), tenant: 'VinaCore', authSource: 'local' })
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

  useEffect(() => {
    if (session.checked && !user && !ssoError) {
      const base = session?.ssoLoginUrl || '/api/auth/sso/login'
      window.location.assign(`${base}?returnTo=${encodeURIComponent(window.location.pathname + window.location.search)}`)
    }
  }, [session.checked, session?.ssoLoginUrl, user, ssoError])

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

  if (!session.checked || (!user && !ssoError)) {
    return (
      <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a' }}>
        <div style={{ textAlign: 'center', padding: 24 }}>
          <div className="login-brand-mark" style={{ margin: '0 auto 12px' }}>HTC</div>
          <div style={{ fontWeight: 700, color: '#e2e8f0' }}>Đang đồng bộ phiên đăng nhập tập trung MiniSSO...</div>
        </div>
      </div>
    )
  }

  if (!user) {
    return (
      <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', padding: 16 }}>
        <div className="login-card" style={{ textAlign: 'center' }}>
          <div className="login-brand-mark" style={{ margin: '0 auto 12px' }}>HTC</div>
          <div style={{ fontWeight: 700, color: 'var(--brand)', marginBottom: 8 }}>Hyundai DMS Pro</div>
          <p className="muted" style={{ marginBottom: 16 }}>{ssoError}</p>
          <button type="button" className="btn login-submit" onClick={startSsoLogin}>
            Đăng nhập tập trung qua MiniSSO
          </button>
          <div className="login-foot">
            <a href={session?.ssoRegisterUrl || 'https://minisso.onrender.com/register'} target="_blank" rel="noreferrer">
              Đăng ký tài khoản mới
            </a>
          </div>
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
    </VinaPageExportProvider>
  )
}
