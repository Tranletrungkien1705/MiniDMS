/**
 * DashboardPage.jsx: bàn họp có bản đồ đại lý. Mỗi cột là một đại lý, cao theo số đơn đặt xe, đoạn cam là đơn còn chờ duyệt.
 */
import React, { useMemo } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, downloadFile, fmtDate, fmtMoney, fmtNum } from '../api'
import { VinaWorkflowMap, useVinaPageExport } from '../vinacore-ui'
import { VinaScene } from '../scene/VinaScene.jsx'
import { Part, useSources } from './useSources.jsx'
import '@fontsource-variable/montserrat/wght.css'
import './dashboard.css'

const SOURCES = {
  funnel: () => api.biWorkflowFunnel(),
  credit: () => api.biCreditUtilization(),
  orders: () => api.salesOrders({ Page: 1, PageSize: 200 }),
  dealers: () => api.dealers(),
  trips: () => api.deliveryOrders({ Page: 1, PageSize: 6 }),
}
const DO_STATUS = { P: 'Chờ duyệt', A1: 'Đã duyệt cấp 1', A2: 'Đã xuất kho', F: 'Đã giao xong', C: 'Đã hủy' }
const waiting = (o) => String(o.sorStatus || '').toUpperCase() === 'P'
const shortName = (name, code) => String(name || code).replace(/^Hyundai\s+/i, '').replace(/\s*\(.*\)$/, '')
const daysSince = (d) => (d ? Math.max(0, Math.floor((Date.now() - new Date(d)) / 864e5)) : null)

export default function DashboardPage() {
  const nav = useNavigate()
  const { data, part } = useSources(SOURCES)

  useVinaPageExport({
    title: 'Báo cáo Tổng hợp Điều hành DMS',
    onExportExcel: () => downloadFile('/api/v1/export/dms-summary.xlsx', 'MiniDMS_BaoCaoTongHop.xlsx'),
    onExportPdf: () => downloadFile('/api/v1/export/dms-summary.pdf', 'MiniDMS_BaoCaoTongHop.pdf'),
  }, [])

  const stage = useMemo(() => Object.fromEntries((data.funnel?.stages || []).map((s) => [s.key, s])), [data.funnel])
  const names = useMemo(() => new Map((data.dealers?.items || []).map((d) => [d.dealerCode, d])), [data.dealers])
  const dealers = useMemo(() => {
    if (!data.orders || !data.dealers) return undefined
    const m = new Map((data.dealers.items || []).filter((d) => d.flagActive !== '0').map((d) => [d.dealerCode, { code: d.dealerCode, name: shortName(d.dealerName, d.dealerCode), province: d.provinceCode, area: d.areaCode, total: 0, pending: 0 }]))
    for (const o of data.orders.items || []) {
      const d = m.get(o.dealerCode); if (!d) continue
      d.total += 1; if (waiting(o)) d.pending += 1
    }
    return [...m.values()].sort((a, b) => b.pending - a.pending || b.total - a.total).slice(0, 8)
  }, [data.orders, data.dealers])
  const queue = useMemo(() => (data.orders?.items || []).filter(waiting).sort((a, b) => new Date(a.orderDate || a.createdDate) - new Date(b.orderDate || b.createdDate)), [data.orders])
  const credit = useMemo(() => [...(data.credit?.items || [])].sort((a, b) => b.overdueAmount - a.overdueAmount || (b.creditLimit > 0) - (a.creditLimit > 0) || b.utilizationPercent - a.utilizationPercent).slice(0, 7), [data.credit])

  const todos = [
    [stage.CAR?.pending, 'xe chưa ghép số khung', '/vehicles'],
    [stage.CTR?.pending, 'hợp đồng chờ ký', '/dealer-contracts'],
    [(data.credit?.overdueGuarantees || 0) + (data.credit?.expiringSoonGuarantees || 0), 'bảo lãnh sắp hoặc đã quá hạn', '/finance?tab=guarantees'],
    [stage.DO?.pending, 'lệnh xuất xe chờ duyệt', '/delivery-orders'],
    [stage.DEAL?.pending, 'giao dịch bán lẻ chờ duyệt', '/deals'],
  ].filter(([n]) => n > 0)

  const step = (stepNo, phase, title, subtitle, role, key, countLabel, to, more) => ({
    id: `dms-b${stepNo}`, stepNo, phase, title, subtitle, role, to, countLabel: data.funnel ? countLabel : '',
    count: data.funnel ? fmtNum(stage[key]?.total) : '…', pendingCount: stage[key]?.pending, status: stage[key]?.pending > 0 ? 'warn' : undefined, ...more,
  })
  const workflowSteps = [
    step(1, 'input', 'Đơn đặt xe của đại lý', 'Đại lý lập đơn, hãng duyệt hai cấp', 'Bán hàng', 'SOR', 'đơn', '/sales-orders', { passLabel: 'Đã duyệt: ghép số khung', passRoute: '/vehicles' }),
    step(2, 'process', 'Phân bổ và ghép số khung', 'Kho xe, số khung và ghép xe cho đơn', 'Điều phối', 'CAR', 'xe', '/vehicles', { passLabel: 'Đủ xe: ký hợp đồng', passRoute: '/dealer-contracts' }),
    step(3, 'finance', 'Hợp đồng đại lý', 'Đại lý ký trước, hãng ký sau', 'Kế toán', 'CTR', 'hợp đồng', '/dealer-contracts'),
    step(4, 'approve', 'Bảo lãnh ngân hàng', 'Đối chiếu hạn mức tín dụng từng đại lý', 'Tài chính', 'GRT', 'bảo lãnh', '/finance?tab=guarantees', { failLabel: 'Quá hạn: phạt chậm trả', failRoute: '/penalty-pmt-delay' }),
    step(5, 'process', 'Lệnh xuất xe và vận tải', 'Xuất kho, giao xe tới đại lý', 'Kho vận', 'DO', 'lệnh', '/delivery-orders'),
    step(6, 'done', 'Bán lẻ và bàn giao', 'Giao xe cho khách, hồ sơ đăng ký', 'Showroom', 'DEAL', 'giao dịch', '/deals'),
  ]

  return (
    <div className="dm" data-dash="nen-ban-do">
      <section className="dm-table">
        <div className="dm-hero">
          <Part of={part('funnel')} height={250} label="Đang tải số đơn đại lý chờ duyệt…">
            <h1><b>{fmtNum(stage.SOR?.pending)}</b>đơn đại lý chờ duyệt</h1>
            <p>trong {fmtNum(stage.SOR?.total)} đơn đặt xe, {fmtNum(stage.SOR?.finished)} đơn đã hoàn tất</p>
            <button type="button" className="dm-go" onClick={() => nav('/sales-orders')}>Mở danh sách đơn</button>
          </Part>
        </div>
        <nav className="dm-todo" aria-label="Việc cần làm">
          <Part of={part('funnel')} height={280} label="Đang tải việc cần làm…">
            {todos.length === 0 ? <p>Không còn việc chờ.</p> : todos.map(([n, label, to]) => <button type="button" key={to} onClick={() => nav(to)}><b>{fmtNum(n)}</b><span>{label}</span></button>)}
          </Part>
        </nav>
        <VinaScene className="dm-scene" load={() => import('../scene/dealermap.js')} data={dealers} label="Đơn đặt xe theo đại lý" onPick={() => nav('/sales-orders')}
          items={(dealers || []).map((d) => ({ label: d.name, note: `${fmtNum(d.total)} đơn${d.pending ? `, ${d.pending} chờ duyệt` : ''}` }))} />
        {(part('orders').failed || part('dealers').failed) && <Part of={part('orders').failed ? part('orders') : part('dealers')} />}
      </section>

      <div className="dm-below">
        <section className="dm-queue">
          <header><h2>Đơn chờ lâu nhất</h2><button type="button" onClick={() => nav('/sales-orders')}>Tất cả đơn</button></header>
          <Part of={part('orders')} height={320} label="Đang tải danh sách đơn chờ…">
            {queue.length === 0 ? <p>Không có đơn nào chờ duyệt.</p> : (
              <ol>{queue.slice(0, 7).map((o) => {
                const d = daysSince(o.orderDate || o.createdDate)
                return (
                  <li key={o.sorCode} onClick={() => nav('/sales-orders')}>
                    <em className={d > 7 ? 'late' : ''}>{d === null ? 'chưa rõ' : d === 0 ? 'hôm nay' : `${fmtNum(d)} ngày`}</em>
                    <strong>{shortName(names.get(o.dealerCode)?.dealerName || o.dealerName, o.dealerCode)}</strong>
                    <span>{o.sorCode}</span><span>{fmtDate(o.orderDate || o.createdDate)}</span>
                  </li>
                )
              })}</ol>
            )}
          </Part>
        </section>

        <section className="dm-credit">
          <header><h2>Hạn mức bảo lãnh</h2><button type="button" onClick={() => nav('/finance?tab=guarantees')}>Mở bảo lãnh</button></header>
          <Part of={part('credit')} height={320} label="Đang tải hạn mức bảo lãnh…">
            <p className="dm-sum">Đang dùng <strong>{fmtMoney(data.credit?.totalOpenExposure)}</strong> trên {fmtMoney(data.credit?.totalCreditLimit)}.</p>
            <ul>{credit.map((r) => (
              <li key={`${r.dealerCode}_${r.bankCode}`} className={!(r.creditLimit > 0) ? 'none' : r.riskLevel === 'HIGH' ? 'high' : r.riskLevel === 'MEDIUM' ? 'mid' : ''}>
                <strong>{shortName(r.dealerName, r.dealerCode)}</strong><small>{r.bankName}</small>
                <i style={{ '--w': `${r.creditLimit > 0 ? Math.min(100, Number(r.utilizationPercent) || 0) : 0}%` }} />
                <span>{r.creditLimit > 0 ? `${fmtNum(r.utilizationPercent)}%` : `chưa cấp hạn mức, mở ${fmtMoney(r.openExposure)}`}{r.overdueCount > 0 ? `, ${r.overdueCount} quá hạn` : r.expiringSoonCount > 0 ? `, ${r.expiringSoonCount} sắp hạn` : ''}</span>
              </li>
            ))}</ul>
            <p className="dm-files"><button type="button" onClick={() => downloadFile('/api/v1/bi/credit-guarantee-utilization/export.xlsx', 'MiniDMS_HanMucBaoLanh.xlsx')}>Tải bảng Excel</button> <button type="button" onClick={() => downloadFile('/api/v1/bi/credit-guarantee-utilization/export.pdf', 'MiniDMS_HanMucBaoLanh.pdf')}>Tải bản PDF</button></p>
          </Part>
        </section>
      </div>

      <section className="dm-trips">
        <header><h2>Xe đang giao</h2><button type="button" onClick={() => nav('/delivery-orders')}>Lệnh xuất xe</button></header>
        <Part of={part('trips')} height={150} label="Đang tải lệnh giao xe…">
          {(data.trips?.items || []).length === 0 ? <p>Chưa có lệnh xuất xe.</p> : (
            <div>{data.trips.items.slice(0, 6).map((t) => (
              <button type="button" key={t.deliveryOrderNo} onClick={() => nav('/delivery-orders')}>
                <small>{fmtDate(t.deliveryDate || t.createdDate)}</small><strong>{shortName(names.get(t.dealerCode)?.dealerName, t.dealerCode)}</strong><span>{t.deliveryOrderNo}</span><em>{DO_STATUS[String(t.deliveryOrderStatus || '').toUpperCase()] || t.deliveryOrderStatus}</em>
              </button>
            ))}</div>
          )}
        </Part>
      </section>

      <VinaWorkflowMap title="Từ đơn đặt đến bàn giao xe" subtitle="" steps={workflowSteps} activeStepId="dms-b1" onSelectStep={(s) => { const to = s?.route || s?.to; if (to) nav(to) }} />
    </div>
  )
}
