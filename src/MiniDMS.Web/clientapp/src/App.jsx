import React, { useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation } from 'react-router-dom'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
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

const CORE_GROUPS = [
  {
    key: 'core',
    title: '1. Nghiệp vụ Cốt lõi (Đa dòng & Popup)',
    items: [
      { to: '/', label: 'Tổng quan DMS', end: true },
      { to: '/sales-orders', label: 'Đơn đặt hàng đại lý (SOR)' },
      { to: '/dealer-contracts', label: 'Hợp đồng đại lý (DC)' },
      { to: '/vehicles', label: 'Kho xe & Ghép VIN (Car/VIN)' },
      { to: '/delivery-orders', label: 'Lệnh xuất xe (DO)' },
      { to: '/deals', label: 'Giao dịch bán lẻ (Deal)' },
      { to: '/finance', label: 'Thanh toán · Bảo lãnh · VAT' },
      { to: '/system-master', label: 'ĐKTT · Phí VC · Phân quyền' },
      { to: '/reports', label: 'Trung tâm Báo cáo (Rpt*)', count: REPORTS_CATALOG.length },
    ]
  }
]

function Shell() {
  const [navQuery, setNavQuery] = useState('')
  const [openGroups, setOpenGroups] = useState({ core: true, 'Kho xe, XNK & Kế hoạch': true, 'Danh mục hệ thống (Mst/MMS)': false })
  const loc = useLocation()

  const dynamicGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return Array.from(map.entries()).map(([title, items]) => ({
      key: title,
      title,
      items: items.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code }))
    }))
  }, [])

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
          <h1>MiniDMS</h1>
          <span>React SPA</span>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Tìm nhanh phân hệ (300+ màn)..."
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
              <div key={g.key}>
                <div className="nav-group-title" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </div>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="cnt">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Legacy">Chế độ Razor cũ</a>
          <a href="/Account/Logout">Đăng xuất</a>
        </div>
      </aside>

      <div className="main-col">
        <header className="topbar">
          <div className="topbar-title">
            <span>Hệ thống Quản trị Bán hàng & Đại lý MiniDMS</span>
            <span className="pill">{loc.pathname}</span>
          </div>
          <div className="topbar-actions">
            <NavLink to="/sales-orders" className="btn ghost sm">+ Đơn hàng</NavLink>
            <NavLink to="/vehicles" className="btn ghost sm">Kho xe & VIN</NavLink>
            <NavLink to="/reports" className="btn sm">89 Báo cáo</NavLink>
          </div>
        </header>
        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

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
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
