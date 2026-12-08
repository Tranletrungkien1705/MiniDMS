/**
 * DashboardPage.jsx — Trung tâm Điều hành Quản trị Phân phối & BI Hạn mức Tín dụng · Bảo lãnh Ngân hàng.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtDate, fmtMoney, fmtNum } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { StatusBadge } from '../components/UiKit'
import { EnterpriseBarChart, EnterpriseDonutChart, Icon } from '../components/EnterprisePrimitives'

export default function DashboardPage() {
  const nav = useNavigate()
  const [stats, setStats] = useState(null)
  const [carsList, setCarsList] = useState([])
  const [ordersList, setOrdersList] = useState([])
  const [contractsList, setContractsList] = useState([])
  const [creditBi, setCreditBi] = useState(null)
  const [funnelBi, setFunnelBi] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.allSettled([
      api.salesOrders({ Page: 1, PageSize: 50 }),
      api.contracts({ Page: 1, PageSize: 50 }),
      api.cars({ Page: 1, PageSize: 50 }),
      api.vins({ Page: 1, PageSize: 5 }),
      api.deliveryOrders({ Page: 1, PageSize: 5 }),
      api.deals({ Page: 1, PageSize: 5 }),
      api.payments({ Page: 1, PageSize: 5 }),
      api.guarantees({ Page: 1, PageSize: 5 }),
      api.vatHtcInvoices({ Page: 1, PageSize: 5 }),
      api.sysUsers({ Page: 1, PageSize: 5 }),
      api.biCreditUtilization(),
      api.biWorkflowFunnel(),
    ]).then(([so, ct, car, vin, dlv, deal, pmt, grt, vat, usr, biCr, biFn]) => {
      const val = r => r.status === 'fulfilled' ? r.value.total : 0
      const items = r => r.status === 'fulfilled' ? (r.value.items || []) : []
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
      setOrdersList(items(so))
      setContractsList(items(ct))
      setCarsList(items(car))
      if (biCr.status === 'fulfilled') setCreditBi(biCr.value)
      if (biFn.status === 'fulfilled') setFunnelBi(biFn.value)
    }).catch(e => setErr(e.message))
  }, [])

  const modelBarData = useMemo(() => {
    const counts = new Map()
    for (const c of carsList) {
      const code = (c.modelCode || 'Khác').replace('-CKD', '').replace('-CBU', '')
      counts.set(code, (counts.get(code) || 0) + 1)
    }
    const palette = ['#002c5f', '#0369a1', '#0ea5e9', '#059669', '#d97706', '#4f46e5', '#64748b']
    return Array.from(counts.entries())
      .sort((a, b) => b[1] - a[1])
      .slice(0, 7)
      .map(([label, value], i) => ({ label, value, color: palette[i % palette.length] }))
  }, [carsList])

  const orderDonutSlices = useMemo(() => {
    let p = 0, a = 0, f = 0, other = 0
    for (const o of ordersList) {
      const st = String(o.sorStatus || '').toUpperCase()
      if (st === 'P') p++
      else if (st === 'A' || st === 'A1' || st === 'A2') a++
      else if (st === 'F') f++
      else other++
    }
    return [
      { label: 'Chờ duyệt (P)', value: p, color: '#d97706' },
      { label: 'Đã duyệt (A)', value: a, color: '#0ea5e9' },
      { label: 'Hoàn tất (F)', value: f, color: '#059669' },
      ...(other > 0 ? [{ label: 'Khác / Hủy', value: other, color: '#94a3b8' }] : [])
    ]
  }, [ordersList])

  const pendingQueue = useMemo(() => {
    const soPending = ordersList
      .filter(o => String(o.sorStatus || '').toUpperCase() === 'P')
      .slice(0, 4)
      .map(o => ({
        type: 'Đơn đặt hàng',
        code: o.sorCode,
        dealer: `${o.dealerCode}${o.dealerName ? ' · ' + o.dealerName : ''}`,
        date: fmtDate(o.orderDate || o.createdDate),
        status: o.sorStatus,
        to: '/sales-orders'
      }))
    const ctPending = contractsList
      .filter(c => ['P', 'NS', 'A', 'A1'].includes(String(c.dlrCtrStatus || '').toUpperCase()))
      .slice(0, 4)
      .map(c => ({
        type: 'Hợp đồng ĐL',
        code: c.dlrCtrNo,
        dealer: c.dealerCode,
        date: fmtDate(c.contractDate || c.createdDate),
        status: c.dlrCtrStatus,
        to: '/dealer-contracts'
      }))
    return [...soPending, ...ctPending].slice(0, 7)
  }, [ordersList, contractsList])

  const cards = [
    { label: 'Đơn đặt hàng đại lý', val: stats?.salesOrders, to: '/sales-orders', icon: 'order', badge: 'Duyệt 2 cấp', hint: 'Ord_SalesOrderRoot' },
    { label: 'Hợp đồng đại lý', val: stats?.contracts, to: '/dealer-contracts', icon: 'contract', badge: 'Ký ĐL/HQ', hint: 'Ct_DealerContract' },
    { label: 'Kho xe phân phối', val: stats?.cars, to: '/vehicles', icon: 'car', badge: 'Ghép VIN', hint: 'Car_Car' },
    { label: 'Kho số khung thực tế', val: stats?.vins, to: '/vehicles', icon: 'warehouse', badge: 'Xuất nhập', hint: 'Car_VIN' },
    { label: 'Lệnh xuất xe (DO)', val: stats?.deliveryOrders, to: '/delivery-orders', icon: 'truck', badge: 'Điều vận', hint: 'Car_DeliveryOrder' },
    { label: 'Giao dịch bán lẻ', val: stats?.deals, to: '/deals', icon: 'deal', badge: 'Biển số', hint: 'Dls_Deal' },
    { label: 'Phiếu thanh toán', val: stats?.payments, to: '/finance', icon: 'finance', badge: 'Đối soát', hint: 'Pmt_Payment' },
    { label: 'Bảo lãnh ngân hàng', val: stats?.guarantees, to: '/finance', icon: 'shield', badge: 'Hạn mức', hint: 'Pmt_Guarantee' },
    { label: 'Hóa đơn VAT HTC', val: stats?.vatHtcInvoices, to: '/finance', icon: 'order', badge: 'HĐĐT', hint: 'Vat_HTCInvoice' },
    { label: 'Danh mục & Phân hệ', val: CATALOG_REGISTRY.length + 14, to: '/catalog/mst-dealers', icon: 'layers', badge: 'Toàn hệ thống', hint: 'Mst / MMS / Nghiệp vụ' },
    { label: 'Trung tâm Báo cáo', val: REPORTS_CATALOG.length, to: '/reports', icon: 'chart', badge: 'Excel/PDF', hint: '89 Báo cáo quản trị' },
    { label: 'Nhân sự & Phân quyền', val: stats?.sysUsers, to: '/system-master', icon: 'users', badge: 'Sys_User', hint: 'Quản trị truy cập' },
  ]

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h1 className="card-title">
              <Icon name="dashboard" size={19} />
              <span>Trung tâm Điều hành Bán hàng &amp; Mạng lưới Đại lý</span>
            </h1>
            <div className="muted" style={{ marginTop: 4 }}>
              Hyundai Thành Công Việt Nam · Giám sát đơn hàng, tồn kho VIN, hạn mức bảo lãnh ngân hàng và 89 báo cáo quản trị theo thời gian thực.
            </div>
          </div>
          <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
            <a
              href="/api/v1/export/dms-summary.xlsx"
              className="btn sm"
              style={{ background: '#059669', borderColor: '#059669' }}
            >
              Xuất Excel (.xlsx)
            </a>
            <a
              href="/api/v1/export/dms-summary.pdf"
              target="_blank"
              rel="noopener noreferrer"
              className="btn sm"
              style={{ background: '#dc2626', borderColor: '#dc2626' }}
            >
              In / Tải PDF
            </a>
            <button className="btn sm" onClick={() => nav('/sales-orders')}>+ Tạo Đơn hàng</button>
            <button className="btn ghost sm" onClick={() => nav('/dealer-contracts')}>+ Tạo Hợp đồng</button>
            <button className="btn ghost sm" onClick={() => nav('/pivot-du-kien-co-lxx')}>Pivot Dự kiến LXX</button>
            <button className="btn ghost sm" onClick={() => nav('/reports')}>Mở 89 Báo cáo</button>
          </div>
        </div>
        {err && <div className="flash err">{err}</div>}
      </div>

      <div className="kpi-grid">
        {cards.map((c, i) => (
          <div className="kpi" key={i} onClick={() => nav(c.to)}>
            <div className="kpi-top">
              <span className="kpi-label">{c.label}</span>
              <span className="kpi-icon"><Icon name={c.icon} size={16} /></span>
            </div>
            <div className="kpi-val">{stats ? fmtNum(c.val) : '…'}</div>
            <div className="kpi-sub">
              <span>{c.hint}</span>
              <span className="delta-info">{c.badge} →</span>
            </div>
          </div>
        ))}
      </div>

      {/* ── BI Hạn mức Tín dụng Đại lý & Sử dụng Bảo lãnh Ngân hàng ── */}
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title"><Icon name="shield" size={18} /> BI Hạn mức Tín dụng Đại lý &amp; Sử dụng Bảo lãnh Ngân hàng</h2>
            <div className="muted">Đối soát trần tín dụng Mst_BankDealer với dư nợ bảo lãnh đang mở (Pmt_Guarantee) và phân tuổi rủi ro quá hạn</div>
          </div>
          <div className="row">
            <a href="/api/v1/bi/credit-guarantee-utilization/export.xlsx" className="btn sm" style={{ background: '#059669', borderColor: '#059669' }}>
              Xuất BI Excel (.xlsx)
            </a>
            <a href="/api/v1/bi/credit-guarantee-utilization/export.pdf" target="_blank" rel="noopener noreferrer" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }}>
              In BI PDF (.pdf)
            </a>
          </div>
        </div>

        {creditBi && (
          <>
            <div className="summary-bar" style={{ marginTop: 0, marginBottom: 14 }}>
              <div className="summary-cell accent">
                <div className="sk">Tổng hạn mức BL (Mst_BankDealer)</div>
                <div className="sv">{fmtMoney(creditBi.totalCreditLimit)}</div>
              </div>
              <div className="summary-cell">
                <div className="sk">Dư nợ bảo lãnh đang mở</div>
                <div className="sv">{fmtMoney(creditBi.totalOpenExposure)}</div>
              </div>
              <div className="summary-cell">
                <div className="sk">Hạn mức khả dụng còn lại</div>
                <div className="sv" style={{ color: 'var(--ok)' }}>{fmtMoney(creditBi.totalAvailableLimit)}</div>
              </div>
              <div className="summary-cell">
                <div className="sk">Tỷ lệ sử dụng toàn mạng lưới</div>
                <div className="sv">{creditBi.overallUtilizationPercent}%</div>
              </div>
              <div className="summary-cell">
                <div className="sk">Sắp hạn (≤5d) / Quá hạn</div>
                <div className="sv" style={{ color: creditBi.overdueGuarantees > 0 ? 'var(--err)' : 'var(--warn)' }}>
                  {creditBi.expiringSoonGuarantees} / {creditBi.overdueGuarantees}
                </div>
              </div>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Đại lý</th>
                    <th>Ngân hàng</th>
                    <th>HĐ Tín dụng</th>
                    <th className="right">Hạn mức BL</th>
                    <th className="right">Đang mở</th>
                    <th className="right">Còn khả dụng</th>
                    <th style={{ minWidth: 140 }}>Mức độ sử dụng</th>
                    <th className="center">SL BL</th>
                    <th>Rủi ro</th>
                  </tr>
                </thead>
                <tbody>
                  {(creditBi.items || []).map((row, idx) => {
                    const pct = Math.min(100, Number(row.utilizationPercent || 0))
                    const barColor = row.riskLevel === 'HIGH' ? 'var(--err)' : row.riskLevel === 'MEDIUM' ? 'var(--warn)' : 'var(--ok)'
                    const badgeCls = row.riskLevel === 'HIGH' ? 'danger' : row.riskLevel === 'MEDIUM' ? 'warning' : 'success'
                    return (
                      <tr key={`${row.dealerCode}_${row.bankCode}_${idx}`} className="clickable" onClick={() => nav('/finance?tab=guarantees')}>
                        <td><b>{row.dealerCode}</b> · {row.dealerName}</td>
                        <td><span className="pill">{row.bankCode}</span> {row.bankName}</td>
                        <td className="mono">{row.creditContractNo}</td>
                        <td className="right mono">{fmtMoney(row.creditLimit)}</td>
                        <td className="right mono"><b>{fmtMoney(row.openExposure)}</b></td>
                        <td className="right mono">{fmtMoney(row.availableLimit)}</td>
                        <td>
                          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                            <div className="bi-progress-track">
                              <div className="bi-progress-fill" style={{ width: `${pct}%`, background: barColor }} />
                            </div>
                            <span className="mono" style={{ fontSize: 12, minWidth: 42 }}>{row.utilizationPercent}%</span>
                          </div>
                        </td>
                        <td className="center">{row.activeGuaranteeCount}</td>
                        <td><span className={`badge ${badgeCls}`}>{row.riskLevel}</span></td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          </>
        )}
      </div>

      {/* ── Phễu Chuỗi Nghiệp vụ Khép kín End-to-End ── */}
      {funnelBi?.stages && (
        <div className="card">
          <div className="card-header">
            <div>
              <h3 className="card-title"><Icon name="chart" size={17} /> Phễu Điều phối Chuỗi Giá trị End-to-End (SOR → MapVIN → DC → BL → LXX → Deal)</h3>
              <div className="muted">Theo dõi số lượng chứng từ thực tế ở từng mắt xích liên thông trong DB</div>
            </div>
          </div>
          <div className="kpi-grid" style={{ marginBottom: 0 }}>
            {funnelBi.stages.map(st => (
              <div className="kpi" key={st.key} style={{ cursor: 'default' }}>
                <div className="kpi-top">
                  <span className="kpi-label">{st.label}</span>
                  <span className="delta-info">{fmtNum(st.total)}</span>
                </div>
                <div style={{ display: 'flex', gap: 8, fontSize: 12, marginTop: 2 }}>
                  <span>Chờ: <b>{st.pending}</b></span>
                  <span>Duyệt: <b>{st.approved}</b></span>
                  <span style={{ color: 'var(--ok)' }}>Xong: <b>{st.finished}</b></span>
                </div>
                <div className="muted" style={{ fontSize: 11 }}>{st.hint}</div>
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="charts-grid">
        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title"><Icon name="car" size={17} /> Phân bổ Xe theo Dòng xe (Car_Car)</h3>
              <div className="muted">Số lượng xe trong hệ thống theo từng Model Hyundai</div>
            </div>
            <button className="btn ghost xs" onClick={() => nav('/vehicles')}>Xem kho xe →</button>
          </div>
          {modelBarData.length > 0 ? (
            <EnterpriseBarChart data={modelBarData} />
          ) : (
            <div className="muted center" style={{ padding: 36 }}>Đang tổng hợp dữ liệu dòng xe...</div>
          )}
        </div>

        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title"><Icon name="chart" size={17} /> Tỷ trọng Trạng thái Đơn hàng</h3>
              <div className="muted">Theo dõi luồng Chờ duyệt → Đã duyệt → Hoàn tất</div>
            </div>
            <button className="btn ghost xs" onClick={() => nav('/sales-orders')}>Chi tiết →</button>
          </div>
          <EnterpriseDonutChart slices={orderDonutSlices} centerLabel="Đơn đặt hàng" />
        </div>
      </div>

      <div className="card" style={{ marginTop: 18 }}>
        <div className="card-header">
          <div>
            <h3 className="card-title"><Icon name="alert" size={17} /> Hàng đợi Chờ phê duyệt &amp; Xử lý nhanh</h3>
            <div className="muted">Các Đơn đặt hàng (P) và Hợp đồng đại lý (Chưa ký / Chờ HQ duyệt) cần xử lý</div>
          </div>
          <div className="row">
            <button className="btn ghost sm" onClick={() => nav('/sales-orders')}>Duyệt Đơn hàng</button>
            <button className="btn ghost sm" onClick={() => nav('/dealer-contracts')}>Duyệt Hợp đồng</button>
          </div>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Loại chứng từ</th>
                <th>Số chứng từ</th>
                <th>Đại lý</th>
                <th>Ngày chứng từ</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {pendingQueue.length === 0 && (
                <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Không có chứng từ tồn đọng cần phê duyệt.</td></tr>
              )}
              {pendingQueue.map((q, idx) => (
                <tr key={idx} className="clickable" onClick={() => nav(q.to)}>
                  <td><span className="pill">{q.type}</span></td>
                  <td className="mono"><b>{q.code}</b></td>
                  <td>{q.dealer}</td>
                  <td className="mono">{q.date}</td>
                  <td><StatusBadge value={q.status} /></td>
                  <td><button className="btn ghost xs" onClick={(e) => { e.stopPropagation(); nav(q.to) }}>Mở xử lý →</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <h3 className="card-title">Quy trình Nghiệp vụ Chuẩn Đầu-Cuối</h3>
        </div>
        <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
          <button className="btn ghost sm" onClick={() => nav('/catalog/mst-dealers')}>1. Danh mục Đại lý &amp; Dòng xe</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/sales-orders')}>2. Đơn đặt hàng ĐL (SOR)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/vehicles')}>3. Xe &amp; Ghép VIN</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/dealer-contracts')}>4. Hợp đồng Đại lý</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/finance')}>5. Bảo lãnh &amp; Thanh toán</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/delivery-orders')}>6. Lệnh xuất xe (DO)</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/deals')}>7. Giao dịch Bán lẻ</button>
          <span className="muted">→</span>
          <button className="btn ghost sm" onClick={() => nav('/reports')}>8. Báo cáo Quản trị</button>
        </div>
      </div>
    </div>
  )
}
