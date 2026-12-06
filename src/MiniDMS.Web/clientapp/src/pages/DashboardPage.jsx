import React, { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtNum } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'

export default function DashboardPage() {
  const nav = useNavigate()
  const [stats, setStats] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.allSettled([
      api.salesOrders({ Page: 1, PageSize: 5 }),
      api.contracts({ Page: 1, PageSize: 5 }),
      api.cars({ Page: 1, PageSize: 5 }),
      api.vins({ Page: 1, PageSize: 5 }),
      api.deliveryOrders({ Page: 1, PageSize: 5 }),
      api.deals({ Page: 1, PageSize: 5 }),
      api.payments({ Page: 1, PageSize: 5 }),
      api.guarantees({ Page: 1, PageSize: 5 }),
      api.vatHtcInvoices({ Page: 1, PageSize: 5 }),
      api.sysUsers({ Page: 1, PageSize: 5 }),
    ]).then(([so, ct, car, vin, dlv, deal, pmt, grt, vat, usr]) => {
      const val = r => r.status === 'fulfilled' ? r.value.total : 0
      setStats({
        salesOrders: val(so),
        contracts: val(ct),
        cars: val(car),
        vins: val(vin),
        deliveryOrders: val(dlv),
        deals: val(deal),
        payments: val(pmt),
        guarantees: val(grt),
        vatHtcInvoices: val(vat),
        sysUsers: val(usr),
      })
    }).catch(e => setErr(e.message))
  }, [])

  const cards = [
    { label: 'Đơn đặt hàng đại lý (Ord_SalesOrderRoot)', val: stats?.salesOrders, to: '/sales-orders', hint: 'Đa dòng · Duyệt 2 cấp' },
    { label: 'Hợp đồng đại lý (Ct_DealerContract)', val: stats?.contracts, to: '/dealer-contracts', hint: 'Đa dòng · Gán NH · Duyệt ĐL/HQ' },
    { label: 'Kho xe đặt hàng (Car_Car)', val: stats?.cars, to: '/vehicles', hint: 'Ghép VIN · UpdateStatusHQ' },
    { label: 'Kho số khung (Car_VIN)', val: stats?.vins, to: '/vehicles', hint: 'Quản lý VIN · Xuất nhập kho' },
    { label: 'Lệnh xuất xe (Car_DeliveryOrder)', val: stats?.deliveryOrders, to: '/delivery-orders', hint: 'Chọn đa VIN · Xác nhận giao' },
    { label: 'Giao dịch bán lẻ / Bán ngang (Dls_Deal)', val: stats?.deals, to: '/deals', hint: 'Chọn KH & VIN · Biển số' },
    { label: 'Phiếu thanh toán (Pmt_Payment)', val: stats?.payments, to: '/finance', hint: 'Đa dòng · Duyệt / Hủy' },
    { label: 'Bảo lãnh ngân hàng (Pmt_Guarantee)', val: stats?.guarantees, to: '/finance', hint: 'Đa dòng · Ngân hàng' },
    { label: 'Hóa đơn VAT HTC (Vat_HTCInvoice)', val: stats?.vatHtcInvoices, to: '/finance', hint: 'Phát hành / Thu hồi' },
    { label: 'Danh mục & Phân hệ nghiệp vụ', val: CATALOG_REGISTRY.length + 14, to: '/catalog/mst-dealers', hint: '189+ API Mst/MMS/Business' },
    { label: 'Trung tâm Báo cáo (Rpt*)', val: REPORTS_CATALOG.length, to: '/reports', hint: '89/89 Báo cáo · Xuất CSV' },
    { label: 'Người dùng hệ thống (Sys_User)', val: stats?.sysUsers, to: '/system-master', hint: 'Phân quyền · Đổi mật khẩu' },
  ]

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Tổng quan Hệ thống MiniDMS (2023.3.DMS.Sales — React SPA)</h2>
            <div className="muted" style={{ marginTop: 4 }}>
              Kết nối trực tiếp 1,581 REST endpoints (/api/v1/*) · 295 bảng nghiệp vụ · 89/89 Báo cáo Rpt* · Form đa dòng & Popup chọn mã trực tiếp.
            </div>
          </div>
          <div className="row">
            <button className="btn sm" onClick={() => nav('/sales-orders')}>+ Tạo Đơn hàng</button>
            <button className="btn ghost sm" onClick={() => nav('/dealer-contracts')}>+ Tạo Hợp đồng</button>
            <button className="btn ghost sm" onClick={() => nav('/reports')}>Mở 89 Báo cáo</button>
          </div>
        </div>
        {err && <div className="flash err">{err}</div>}
      </div>

      <div className="kpi-grid">
        {cards.map((c, i) => (
          <div className="kpi" key={i} onClick={() => nav(c.to)}>
            <div className="l">{c.label}</div>
            <div className="v">{stats ? fmtNum(c.val) : '…'}</div>
            <div className="s">{c.hint} →</div>
          </div>
        ))}
      </div>

      <div className="card">
        <div className="card-header">
          <h3 className="card-title">Quy trình nghiệp vụ chuẩn đầu-cuối (End-to-End DMS Flow)</h3>
        </div>
        <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
          <button className="btn ghost sm" onClick={() => nav('/catalog/mst-dealers')}>1. Danh mục Đại lý / Model / Spec / Màu</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/sales-orders')}>2. Đơn đặt hàng ĐL (Ord_SalesOrderRoot)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/vehicles')}>3. Xe & Ghép VIN (Car_Car / Car_VIN)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/dealer-contracts')}>4. Hợp đồng ĐL (Ct_DealerContract)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/finance')}>5. Bảo lãnh / Thanh toán / HĐ VAT</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/delivery-orders')}>6. Lệnh xuất xe (Car_DeliveryOrder)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/deals')}>7. Giao dịch bán lẻ (Dls_Deal)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/reports')}>8. 89 Báo cáo quản trị (Rpt*)</button>
        </div>
      </div>
    </div>
  )
}
