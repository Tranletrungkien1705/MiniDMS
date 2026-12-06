/**
 * App.jsx — Vỏ ứng dụng trung tâm Hyundai Thành Công · DMS Pro.
 * Cung cấp Sidebar phân cấp với SVG Icon, Topbar breadcrumb động, Command Palette (Ctrl+K)
 * tìm nhanh toàn bộ 189+ phân hệ & 89 báo cáo, và định tuyến SPA.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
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

const CORE_GROUPS = [
  {
    key: 'core',
    title: 'Nghiệp vụ Cốt lõi',
    items: [
      { to: '/', label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
      { to: '/sales-orders', label: 'Đơn đặt hàng đại lý (SOR)', icon: 'order' },
      { to: '/dealer-contracts', label: 'Hợp đồng đại lý (DC)', icon: 'contract' },
      { to: '/vehicles', label: 'Kho xe & Ghép VIN (Car/VIN)', icon: 'car' },
      { to: '/delivery-orders', label: 'Lệnh xuất xe (DO)', icon: 'truck' },
      { to: '/deals', label: 'Giao dịch bán lẻ (Deal)', icon: 'deal' },
      { to: '/finance', label: 'Thanh toán · Bảo lãnh · VAT', icon: 'finance' },
      { to: '/system-master', label: 'ĐKTT · Phí VC · Phân quyền', icon: 'settings' },
      { to: '/pivot-du-kien-co-lxx', label: 'Pivot Dự kiến có LXX', icon: 'pivot' },
      { to: '/penalty-pmt-delay', label: 'Phạt chậm thanh toán (TTC)', icon: 'alert' },
      { to: '/reports', label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length },
    ]
  }
]

const GROUP_ICON_MAP = {
  'Kho xe, XNK & Kế hoạch': 'warehouse',
  'Danh mục hệ thống (Mst/MMS)': 'layers',
  'Tài chính, Bảo lãnh & Thu chi': 'finance',
  'Bán lẻ, Đại lý & Giao nhận': 'car',
}

/**
 * Khung điều hướng chính (Sidebar + Topbar + CommandPalette Ctrl+K + Nội dung).
 */
function Shell() {
  const [navQuery, setNavQuery] = useState('')
  const [cmdOpen, setCmdOpen] = useState(false)
  const [openGroups, setOpenGroups] = useState({ core: true, 'Kho xe, XNK & Kế hoạch': true, 'Danh mục hệ thống (Mst/MMS)': false })
  const loc = useLocation()
  const navigate = useNavigate()

  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(o => !o)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [])

  const dynamicGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return Array.from(map.entries()).map(([title, items]) => ({
      key: title,
      title,
      items: items.map(m => ({
        to: `/catalog/${m.id}`,
        label: m.title,
        sub: m.code,
        icon: GROUP_ICON_MAP[title] || 'layers'
      }))
    }))
  }, [])

  // Danh sách toàn bộ 189+ màn hình & 89 báo cáo cho Command Palette Ctrl+K
  const commandItems = useMemo(() => {
    const core = CORE_GROUPS.flatMap(g => g.items.map(it => ({
      label: it.label,
      group: g.title,
      path: it.to
    })))
    const catalog = CATALOG_REGISTRY.map(m => ({
      label: m.title,
      code: m.code,
      group: m.group || 'Danh mục',
      path: `/catalog/${m.id}`
    }))
    const rpts = REPORTS_CATALOG.map(r => ({
      label: `${r.title} (${r.code})`,
      code: r.code,
      group: 'Báo cáo quản trị',
      path: `/reports?code=${encodeURIComponent(r.code)}`
    }))
    return [...core, ...catalog, ...rpts]
  }, [])

  // Breadcrumb động theo tuyến đường hiện tại
  const breadcrumb = useMemo(() => {
    const path = loc.pathname
    for (const g of CORE_GROUPS) {
      const hit = g.items.find(it => it.to === path)
      if (hit) return { group: g.title, title: hit.label }
    }
    if (path.startsWith('/catalog/')) {
      const id = path.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { group: mod.group, title: mod.title }
    }
    return { group: 'Hyundai Thành Công', title: 'Hệ thống Quản trị DMS Pro' }
  }, [loc.pathname])

  const q = navQuery.trim().toLowerCase()
  const filterItems = (items) => {
    if (!q) return items
    return items.filter(it => it.label.toLowerCase().includes(q) || (it.sub || '').toLowerCase().includes(q) || it.to.toLowerCase().includes(q))
  }

  const toggleGroup = (k) => setOpenGroups(p => ({ ...p, [k]: !p[k] }))

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <div className="brand-mark">HTC</div>
          <div className="brand-info">
            <div className="brand-title">Hyundai Thành Công · DMS Pro</div>
            <div className="brand-sub">Quản trị Phân phối &amp; Đại lý</div>
          </div>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Tìm nhanh phân hệ (189+ màn)..."
            value={navQuery}
            onChange={e => setNavQuery(e.target.value)}
          />
        </div>
        <nav className="sidebar-nav">
          {[...CORE_GROUPS, ...dynamicGroups].map(g => {
            const visible = filterItems(g.items)
            if (visible.length === 0) return null
            const isOpen = q ? true : Boolean(openGroups[g.key])
            return (
              <div key={g.key} className="nav-group">
                <button type="button" className="nav-group-btn" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </button>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <Icon name={it.icon || 'layers'} size={15} />
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="nav-badge">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Legacy">Bảng điều khiển nhanh</a>
          <a href="/Account/Logout">Đăng xuất</a>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <div className="topbar-left">
            <div className="breadcrumb">
              <span>Hyundai Thành Công</span>
              <span>›</span>
              <span>{breadcrumb.group}</span>
              <span>›</span>
              <strong>{breadcrumb.title}</strong>
            </div>
          </div>
          <div className="topbar-right">
            <button type="button" className="cmd-trigger" onClick={() => setCmdOpen(true)} title="Tìm nhanh toàn hệ thống">
              <Icon name="search" size={14} />
              <span>Tìm nhanh chức năng &amp; báo cáo</span>
              <span className="kbd">Ctrl+K</span>
            </button>
            <NavLink to="/sales-orders" className="btn ghost sm">+ Đơn hàng</NavLink>
            <NavLink to="/dealer-contracts" className="btn ghost sm">+ Hợp đồng</NavLink>
            <NavLink to="/reports" className="btn sm">89 Báo cáo</NavLink>
          </div>
        </header>
        <main className="content-body">
          <Outlet />
        </main>
      </div>

      <CommandPalette
        open={cmdOpen}
        onClose={() => setCmdOpen(false)}
        items={commandItems}
        onNavigate={(path) => navigate(path)}
      />
    </div>
  )
}

/**
 * Thành phần gốc định tuyến toàn bộ ứng dụng Hyundai Thành Công DMS Pro.
 */
export default function App() {
  return (
    <Routes>
      <Route element={<Shell />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/sales-orders" element={<SalesOrdersPage />} />
        <Route path="/dealer-contracts" element={<DealerContractsPage />} />
        <Route path="/vehicles" element={<VehiclesPage />} />
        <Route path="/delivery-orders" element={<DeliveryOrdersPage />} />
        <Route path="/deals" element={<DealsPage />} />
        <Route path="/finance" element={<PaymentsFinancePage />} />
        <Route path="/system-master" element={<SystemMasterMultiLinePage />} />
        <Route path="/pivot-du-kien-co-lxx" element={<PivotLxxExpectPage />} />
        <Route path="/penalty-pmt-delay" element={<PenaltyPmtDelayPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
