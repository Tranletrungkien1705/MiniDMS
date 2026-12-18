/**
 * App.jsx — Vỏ ứng dụng Horizontal Priority+ Topbar (SkyCS Gold Standard) + Full-Width 100% cho VinaCore DMS Pro.
 * - VinaSkyTopbar (56px): App Switcher + Brand + Priority+ Horizontal Groups (hover dropdown, click không rời màn) + Ctrl+K + Notif + i18n + User/Logout
 * - Full-Width Workspace (.vsky-shell / .vsky-main) + Mobile Slide-Over Drawer (390x844)
 * - Global VinaRowDetailHost + Command Palette (Ctrl+K) tìm nhanh toàn bộ phân hệ & báo cáo.
 */
import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import {
  FileSpreadsheet,
  LogOut,
  Printer,
  Search,
  User,
} from 'lucide-react'
import { api } from './api'
import './vinacore-ui/styles/vinacore-responsive.css'
import {
  VinaNotifBell,
  VinaRowDetailHost,
  VinaLanguageSwitcher,
  VinaCopilotDrawer,
  VinaPageExportProvider,
  useVinaPageExportContext,
} from './vinacore-ui'
import { VinaSkyTopbar } from './vinacore-ui/components/VinaSkyTopbar.jsx'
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
const ApprovalMatrixPage = React.lazy(() => import('./pages/ApprovalMatrixPage'))
const ReplenishmentPlannerPage = React.lazy(() => import('./pages/ReplenishmentPlannerPage'))
const CycleCountSessionPage = React.lazy(() => import('./pages/CycleCountSessionPage'))
const LotGenealogyPage = React.lazy(() => import('./pages/LotGenealogyPage'))
const AuditInspectorPage = React.lazy(() => import('./pages/AuditInspectorPage'))

const IC = { size: 18, strokeWidth: 1.85, 'aria-hidden': true }
const DEFAULT_SSO_ORIGIN =
  (typeof import.meta !== 'undefined' && import.meta.env?.VITE_SSO_ORIGIN) ||
  'https://vinacore-minisso.vercel.app'

const OVERVIEW_PROCESS_TIERS = [
  {
    key: 'tier-1',
    title: 'Kế hoạch & Đơn hàng',
    items: [
      { to: '/', label: 'Tổng quan Điều hành', end: true },
      { to: '/catalog/ord-order-plan-htmvs', label: 'Kế hoạch đặt hàng' },
      { to: '/catalog/business-plans', label: 'Kế hoạch kinh doanh năm' },
      { to: '/sales-orders', label: 'Đơn hàng đại lý' },
      { to: '/pivot-du-kien-co-lxx', label: 'Xe dự kiến xuất kho' },
    ],
  },
  {
    key: 'tier-2',
    title: 'Kho vận & Điều phối',
    items: [
      { to: '/vehicles', label: 'Phân bổ & ghép số khung' },
      { to: '/delivery-orders', label: 'Lệnh xuất xe' },
      { to: '/replenishment', label: 'Đặt hàng lại tự động (ROP)' },
      { to: '/cycle-counts', label: 'Kiểm kê chu kỳ kho' },
      { to: '/genealogy', label: 'Truy vết Phả hệ Lô & VIN' },
      { to: '/mock-recall', label: 'Mô phỏng Thu hồi & Cách ly' },
      { to: '/finance?tab=docreq', label: 'Đề nghị giấy tờ xe' },
      { to: '/catalog/sto-transp-req-nbs', label: 'Yêu cầu vận chuyển nội bộ' },
    ],
  },
  {
    key: 'tier-3',
    title: 'Tài chính & Bàn giao',
    items: [
      { to: '/finance?tab=guarantees', label: 'Phê duyệt & Bảo lãnh NH' },
      { to: '/approval-matrix', label: 'Ma trận Duyệt đa cấp' },
      { to: '/finance?tab=payments', label: 'Thanh toán' },
      { to: '/dealer-contracts', label: 'Hợp đồng đại lý' },
      { to: '/finance?tab=vat', label: 'Hóa đơn VAT' },
      { to: '/deals', label: 'Bàn giao xe & Hồ sơ ĐK' },
      { to: '/penalty-pmt-delay', label: 'Phạt chậm thanh toán' },
    ],
  },
  {
    key: 'tier-4',
    title: 'Tích hợp & Hệ thống',
    items: [
      { to: '/integrations-hub', label: 'Tích hợp BI FIS · Thi Online · Mẫu in DMS' },
      { to: '/reports', label: 'Trung tâm báo cáo', count: REPORTS_CATALOG.length },
      { to: '/reports?tab=templates', label: 'Mẫu in & biểu mẫu', count: 18 },
      { to: '/bi-fis', label: 'Tích hợp báo cáo BI' },
      { to: '/thi-online', label: 'Thi trực tuyến' },
      { to: '/audit-trail', label: 'Thanh tra Nhật ký & Audit Diff' },
      { to: '/system-master', label: 'Thiết lập hệ thống' },
      { to: '/catalog/mst-dealers', label: 'Đại lý' },
      { to: '/catalog/mst-car-models', label: 'Dòng xe' },
      { to: '/catalog/mst-car-specs', label: 'Spec xe' },
      { to: '/catalog/mst-car-colors', label: 'Màu xe' },
      { to: '/catalog/mst-provinces', label: 'Tỉnh / Thành' },
      { to: '/catalog/mst-districts', label: 'Quận / Huyện' },
      { to: '/catalog/dls-dealer-customers', label: 'Khách hàng' },
      { to: '/catalog/mst-storages', label: 'Kho xe' },
      { to: '/catalog/mst-banks', label: 'Ngân hàng' },
      { to: '/catalog/mst-areas', label: 'Khu vực' },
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

/** Màn hình KHÔNG phải dạng bảng/báo cáo → tuyệt đối không hiển thị nút xuất file. */
const NON_EXPORT_PATHS = ['/', '/system-master', '/bi-fis', '/thi-online']

/**
 * Khung điều hướng DMS Pro Horizontal Priority+ Topbar (VinaSkyTopbar) + Full-Width 100% + Ctrl+K.
 */
function Shell({ user, session, onLogout }) {
  const loc = useLocation()
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const { exportConfig } = useVinaPageExportContext()

  const [cmdOpen, setCmdOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [exportBusy, setExportBusy] = useState('')
  const [exportErr, setExportErr] = useState('')

  useEffect(() => {
    setExportErr('')
  }, [loc.pathname, loc.search])

  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(o => !o)
      }
      if (e.key === 'Escape') {
        setSessionModalOpen(false)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [])

  const sortedCatalogItems = useMemo(() => {
    const pinIdx = new Map(SYSTEM_PINNED_IDS.map((id, idx) => [id, idx]))
    return [...CATALOG_REGISTRY]
      .sort((a, b) => {
        const pa = pinIdx.has(a.id) ? pinIdx.get(a.id) : 9999
        const pb = pinIdx.has(b.id) ? pinIdx.get(b.id) : 9999
        if (pa !== pb) return pa - pb
        return a.title.localeCompare(b.title, 'vi')
      })
      .map(m => ({
        id: `cat-${m.id}`,
        to: `/catalog/${m.id}`,
        label: m.title,
      }))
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
      label: r.title,
      group: 'Báo cáo quản trị',
      path: `/reports?code=${encodeURIComponent(r.code)}`,
    }))
    return [...core, ...catalog, ...rpts]
  }, [])

  const activeRptCode = searchParams.get('code') || ''

  const isRouteMatch = useCallback((to, end = false) => {
    const curPath = loc.pathname === '/payments' ? '/finance' : loc.pathname
    if (to.includes('?')) {
      const [base, query] = to.split('?')
      if (curPath !== base) return false
      const want = new URLSearchParams(query)
      const cur = new URLSearchParams(loc.search)
      for (const [k, v] of want.entries()) {
        if (cur.get(k) !== v) return false
      }
      return true
    }
    if (end || to === '/') return curPath === to
    if (to === '/reports') return curPath === '/reports' && !loc.search
    return curPath === to || curPath.startsWith(`${to}/`)
  }, [loc.pathname, loc.search])

  const topbarGroups = useMemo(() => {
    const coreGroups = OVERVIEW_PROCESS_TIERS.map(tier => ({
      id: tier.key,
      label: tier.title,
      items: tier.items.map(it => ({
        id: it.to,
        label: it.label,
        to: it.to,
        end: it.end,
        badge: it.count,
        active: isRouteMatch(it.to, it.end) || (it.to === '/finance?tab=payments' && loc.pathname === '/payments'),
      })),
    }))
    const masterGroup = {
      id: 'master',
      label: 'Danh mục',
      items: sortedCatalogItems.map(it => ({
        ...it,
        active: loc.pathname === it.to,
      })),
    }
    const reportsGroup = {
      id: 'reports',
      label: 'Báo cáo',
      items: [
        {
          id: '/reports',
          label: `Trung tâm báo cáo (${REPORTS_CATALOG.length})`,
          to: '/reports',
          active: loc.pathname === '/reports' && !activeRptCode && searchParams.get('tab') !== 'templates',
        },
        ...REPORTS_CATALOG.map(r => ({
          id: `rpt-${r.id}`,
          label: r.title,
          to: `/reports?code=${encodeURIComponent(r.code)}`,
          active: loc.pathname === '/reports' && activeRptCode.toLowerCase() === r.code.toLowerCase(),
        })),
      ],
    }
    return [...coreGroups, masterGroup, reportsGroup]
  }, [isRouteMatch, loc.pathname, sortedCatalogItems, activeRptCode, searchParams])

  const breadcrumb = useMemo(() => {
    const path = loc.pathname
    if (path === '/sales-orders/new') return { group: 'Kế hoạch & Đơn hàng', title: 'Tạo mới Đơn đặt hàng đại lý' }
    if (path.startsWith('/sales-orders/')) return { group: 'Kế hoạch & Đơn hàng', title: `Đơn đặt hàng ${decodeURIComponent(path.replace('/sales-orders/', ''))}` }
    if (path === '/dealer-contracts/new') return { group: 'Tài chính & Bàn giao', title: 'Tạo mới Hợp đồng đại lý' }
    if (path.startsWith('/dealer-contracts/')) return { group: 'Tài chính & Bàn giao', title: `Hợp đồng đại lý ${decodeURIComponent(path.replace('/dealer-contracts/', ''))}` }
    if (path === '/delivery-orders/new') return { group: 'Kho vận & Điều phối', title: 'Tạo mới Lệnh xuất xe (LXX)' }
    if (path.startsWith('/delivery-orders/')) return { group: 'Kho vận & Điều phối', title: `Lệnh xuất xe ${decodeURIComponent(path.replace('/delivery-orders/', ''))}` }
    if (path === '/deals/new') return { group: 'Tài chính & Bàn giao', title: 'Tạo Giao dịch bán xe' }
    if (path.startsWith('/deals/')) return { group: 'Tài chính & Bàn giao', title: `Giao dịch ${decodeURIComponent(path.replace('/deals/', ''))}` }
    if (path === '/vehicles/new') return { group: 'Kho vận & Điều phối', title: 'Thêm mới Hồ sơ xe' }
    if (path.startsWith('/vehicles/')) return { group: 'Kho vận & Điều phối', title: `Hồ sơ xe ${decodeURIComponent(path.replace('/vehicles/', ''))}` }
    if (path === '/payments') {
      return { group: 'Tài chính & Bàn giao', title: 'Thanh toán · Bảo lãnh · VAT' }
    }
    if (path === '/reports' && activeRptCode) {
      const rpt = REPORTS_CATALOG.find(r => r.code.toLowerCase() === activeRptCode.toLowerCase())
      if (rpt) return { group: 'Báo cáo', title: rpt.title }
    }
    for (const tier of OVERVIEW_PROCESS_TIERS) {
      const hit = tier.items.find(it => isRouteMatch(it.to, it.end))
      if (hit) return { group: tier.title, title: hit.label }
    }
    if (path.startsWith('/catalog/')) {
      const id = path.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { group: mod.group || 'Danh mục dùng chung', title: mod.title }
    }
    return { group: 'VinaCore DMS Pro', title: 'Hệ thống quản trị bán xe' }
  }, [loc.pathname, activeRptCode, isRouteMatch])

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

  return (
    <div className="vsky-shell dms-shell">
      <VinaRowDetailHost />
      <VinaSkyTopbar
        brandName="VinaCore"
        brandSub="DMS Pro"
        brandMark="VC"
        onBrandClick={() => navigate('/')}
        groups={topbarGroups}
        onNavigate={(item) => { if (item?.to) navigate(item.to) }}
        showAppSwitcher={true}
        rightSlot={
          <>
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
          </>
        }
      />

      <main className="vsky-main">
        <div className="dms-subbar">
          <div className="breadcrumb">
            <span>VinaCore DMS</span>
            <span>›</span>
            <span>{breadcrumb.group}</span>
            <span>›</span>
            <strong>{breadcrumb.title}</strong>
          </div>
          <div className="row">
            {hasPageExport && pageExport?.onExportExcel && (
              <button
                type="button"
                className="btn ghost sm no-print"
                disabled={Boolean(exportBusy)}
                onClick={() => handleTopExport('xlsx')}
                title={`Xuất Excel (.xlsx) · ${pageExport?.title || breadcrumb.title}`}
              >
                <FileSpreadsheet size={15} strokeWidth={1.85} aria-hidden="true" />
                <span>{exportBusy === 'xlsx' ? 'Đang xuất...' : 'Xuất Excel (.xlsx)'}</span>
              </button>
            )}
            {hasPageExport && pageExport?.onExportPdf && (
              <button
                type="button"
                className="btn ghost sm no-print"
                disabled={Boolean(exportBusy)}
                onClick={() => handleTopExport('pdf')}
                title={`In / Tải PDF · ${pageExport?.title || breadcrumb.title}`}
              >
                <Printer size={15} strokeWidth={1.85} aria-hidden="true" />
                <span>{exportBusy === 'pdf' ? 'Đang tạo...' : 'In / Tải PDF'}</span>
              </button>
            )}
            <NavLink to="/sales-orders/new" className="btn ghost sm">+ Đơn hàng</NavLink>
            <NavLink to="/dealer-contracts/new" className="btn ghost sm">+ Hợp đồng</NavLink>
            <NavLink to="/reports" className="btn sm">89 Báo cáo</NavLink>
          </div>
        </div>

        <div className="content-body">
          {exportErr && <Flash msg={{ ok: false, text: exportErr }} onClose={() => setExportErr('')} />}
          <Outlet />
        </div>
      </main>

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
                href={ssoPortalUrl}
                target="_blank"
                rel="noreferrer"
                className="btn ghost sm"
                style={{ textDecoration: 'none' }}
              >
                Cổng ứng dụng
              </a>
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
        if (ssoRes) {
          setSession(prev => ({ ...prev, ...ssoRes, unreachable: false }))
        } else {
          setSession(prev => ({ ...prev, unreachable: true }))
          setSsoError(prev => prev || 'Không thể kết nối máy chủ xác thực MiniSSO. Vui lòng thử lại.')
        }
        if (ssoRes?.authenticated && !ssoRes.tenant) {
          console.error('SSO claim thiếu tổ chức (tenant); từ chối đăng nhập.')
          setSsoError('Tài khoản MiniSSO thiếu thông tin tổ chức (tenant). Vui lòng đăng nhập lại hoặc liên hệ quản trị viên.')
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
      try {
        sessionStorage.removeItem('vc_sso_retried')
      } catch (err) {
        console.warn('Không thể xóa trạng thái thử lại SSO trong sessionStorage:', err)
      }
      return
    }
    if (!session.checked || session.unreachable) return
    if (!ssoError) {
      startSsoLogin()
      return
    }
    try {
      if (sessionStorage.getItem('vc_sso_retried') !== '1') {
        const t = setTimeout(() => {
          try {
            sessionStorage.setItem('vc_sso_retried', '1')
          } catch (err) {
            console.warn('Không thể lưu trạng thái thử lại SSO trong sessionStorage:', err)
          }
          startSsoLogin()
        }, 1200)
        return () => clearTimeout(t)
      }
    } catch (err) {
      console.warn('Không thể đọc trạng thái SSO từ sessionStorage:', err)
    }
  }, [session.checked, session.unreachable, user, ssoError, startSsoLogin])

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

  if (!session.checked || (!user && !session.unreachable && (!ssoError || ssoRetrying))) {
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
          <Route path="/approval-matrix" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Ma trận Duyệt đa cấp...</div>}><ApprovalMatrixPage /></React.Suspense>} />
          <Route path="/replenishment" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Hoạch định Đặt hàng lại (ROP)...</div>}><ReplenishmentPlannerPage /></React.Suspense>} />
          <Route path="/cycle-counts" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Kiểm kê Chu kỳ Kho...</div>}><CycleCountSessionPage /></React.Suspense>} />
          <Route path="/genealogy" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Truy vết Phả hệ Lô...</div>}><LotGenealogyPage defaultTab="genealogy" /></React.Suspense>} />
          <Route path="/mock-recall" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Mô phỏng Thu hồi &amp; Cách ly...</div>}><LotGenealogyPage defaultTab="recall" /></React.Suspense>} />
          <Route path="/audit-trail" element={<React.Suspense fallback={<div className="card" style={{ padding: 16 }}>Đang tải Thanh tra Nhật ký Kiểm toán...</div>}><AuditInspectorPage /></React.Suspense>} />
          <Route path="/reports" element={<ReportsHubPage />} />
          <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
          <Route path="*" element={<DashboardPage />} />
        </Route>
      </Routes>
    </VinaPageExportProvider>
  )
}
