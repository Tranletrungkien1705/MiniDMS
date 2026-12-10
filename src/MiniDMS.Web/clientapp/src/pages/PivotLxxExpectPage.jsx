/**
 * PivotLxxExpectPage.jsx — Màn hình Báo cáo Pivot Dự kiến có Lệnh xuất xe.
 * port 1:1 FrmPivotDuKienCoLXX.cs — Car_DeliveryOrderExpect
 */
import React, { useEffect, useMemo, useState } from 'react'
import { api, downloadCsv, exportTableFile, fmtDate, fmtMoney, fmtNum } from '../api'
import { useRowDetail, Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { Icon, SkeletonRows } from '../components/EnterprisePrimitives'
import { useVinaPageExport } from '../vinacore-ui'

/**
 * Trang Báo cáo Pivot Dự kiến có Lệnh xuất xe (port 1:1 FrmPivotDuKienCoLXX.cs).
 */
export default function PivotLxxExpectPage() {
  const [rowProps, detailModal] = useRowDetail()
  const [filter, setFilter] = useState({
    DealerCode: '',
    ModelCode: '',
    VIN: '',
    DateFrom: '',
    DateTo: '',
    UseDepositDate: false,
    FlagDataWH: false,
    PageIndex: 0,
    PageSize: 25
  })
  const [tab, setTab] = useState('month')
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const load = async (f = filter) => {
    setLoading(true); setMsg(null)
    try {
      const res = await api.pivotLxxExpect(f)
      setData(res)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load(filter) }, [filter.PageIndex, filter.PageSize, filter.UseDepositDate, filter.FlagDataWH])

  const summary = data?.summary || {}
  const matrixRows = data?.matrixRows || []
  const details = data?.details?.items || []
  const totalDetails = data?.details?.totalCount ?? details.length

  const monthRows = useMemo(() => {
    const map = new Map()
    for (const m of matrixRows) {
      const month = m.expectedDate ? String(m.expectedDate).slice(0, 7) : 'Chưa xác định'
      const key = `${month}|${m.dealerCode}|${m.modelCode}`
      if (!map.has(key)) {
        map.set(key, {
          month,
          dealerCode: m.dealerCode,
          dealerName: m.dealerName,
          modelCode: m.modelCode,
          totalCars: 0,
          totalUnitPriceActual: 0,
          totalDepositAmount: 0,
          totalGuaranteeAmount: 0,
          dutySum: 0,
          cnt: 0
        })
      }
      const g = map.get(key)
      g.totalCars += Number(m.totalCars || 0)
      g.totalUnitPriceActual += Number(m.totalUnitPriceActual || 0)
      g.totalDepositAmount += Number(m.totalDepositAmount || 0)
      g.totalGuaranteeAmount += Number(m.totalGuaranteeAmount || 0)
      g.dutySum += Number(m.avgDutyCompletedPercent || 0)
      g.cnt += 1
    }
    return Array.from(map.values())
      .map(g => ({ ...g, avgDuty: g.cnt ? Math.round((g.dutySum / g.cnt) * 100) / 100 : 0 }))
      .sort((a, b) => a.month.localeCompare(b.month) || a.dealerCode.localeCompare(b.dealerCode))
  }, [matrixRows])

  const handleExport = async (fmt) => {
    try {
      if (tab === 'month') {
        await exportTableFile(fmt, {
          title: 'Pivot Dự kiến có LXX (Đại lý × Model × Tháng)',
          sheetName: 'PivotLXX_Thang',
          fileName: `FrmPivotDuKienCoLXX_Thang.${fmt}`,
          columns: ['Tháng', 'Mã ĐL', 'Tên Đại lý', 'Model', 'Số lượng', 'Tổng giá xe', 'Tiền cọc', 'Bảo lãnh NH', '% NV TB'],
          rows: monthRows.map(r => [r.month, r.dealerCode, r.dealerName, r.modelCode, r.totalCars, r.totalUnitPriceActual, r.totalDepositAmount, r.totalGuaranteeAmount, `${r.avgDuty}%`])
        })
      } else if (tab === 'matrix') {
        await exportTableFile(fmt, {
          title: 'Pivot Dự kiến có LXX (Ngày × Spec × Màu)',
          sheetName: 'PivotLXX_Matrix',
          fileName: `FrmPivotDuKienCoLXX_Matrix.${fmt}`,
          columns: ['Đại lý', 'Model', 'Spec', 'Màu', 'Ngày DK LXX', 'Số lượng', 'Tổng giá xe', 'Tiền cọc', 'Bảo lãnh NH', '% Hoàn thành NV'],
          rows: matrixRows.map(m => [`${m.dealerCode} · ${m.dealerName}`, m.modelCode, m.specDescription || m.specCode, m.colorNameVN || m.colorCode || '—', fmtDate(m.expectedDate), m.totalCars, m.totalUnitPriceActual, m.totalDepositAmount, m.totalGuaranteeAmount, `${m.avgDutyCompletedPercent}%`])
        })
      } else {
        await exportTableFile(fmt, {
          title: 'Chi tiết Xe Dự kiến có Lệnh xuất xe',
          sheetName: 'PivotLXX_ChiTiet',
          fileName: `FrmPivotDuKienCoLXX_ChiTiet.${fmt}`,
          columns: ['CarId', 'VIN', 'Đại lý', 'Model / Spec', 'Màu', 'Ngày DK LXX', 'Giá xe thực tế', '% Cọc', '% BL', '% NV', 'BL còn lại'],
          rows: details.map(d => [d.carId, d.vin || '—', `${d.dealerCode} · ${d.dealerName}`, `${d.modelCode} · ${d.specDescription || d.specCode}`, d.colorNameVN || d.colorCode, fmtDate(d.lxxExpectedDate), d.unitPriceActual, `${d.paymentDepositPercent}%`, `${d.grtPercent}%`, `${d.dutyCompletedPercent}%`, d.grtPaymentLeft])
        })
      }
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }

  useVinaPageExport({
    title: tab === 'month' ? 'Pivot Dự kiến có LXX (Tháng)' : tab === 'matrix' ? 'Pivot Dự kiến có LXX (Ma trận)' : 'Chi tiết Xe Dự kiến có LXX',
    onExportExcel: () => handleExport('xlsx'),
    onExportPdf: () => handleExport('pdf'),
  }, [tab, monthRows, matrixRows, details])

  return (
    <div>
      {/* port 1:1 FrmPivotDuKienCoLXX.cs — Car_DeliveryOrderExpect */}
      <div className="card">
        <div className="card-header">
          <div>
            <h1 className="card-title">
              <Icon name="pivot" size={18} />
              <span>Báo cáo Pivot Dự kiến có Lệnh xuất xe</span>
              <span className="pill mono">Car_DeliveryOrderExpect</span>
            </h1>
            <div className="muted">
              Tổng hợp theo Đại lý × Model × Tháng &amp; Chi tiết tỷ lệ % cọc / bảo lãnh
            </div>
          </div>
          <div className="row">
            <button className="btn ghost sm" onClick={() => downloadCsv('/pivot-du-kien-co-lxx/export', filter)}>
              CSV Pivot
            </button>
            <button className="btn ghost sm" onClick={() => downloadCsv('/pivot-du-kien-co-lxx/export-detail', filter)}>
              CSV Chi tiết
            </button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="kpi-grid">
          <div className="kpi">
            <div className="kpi-top">
              <span className="kpi-label">Xe dự kiến có LXX</span>
              <span className="kpi-icon"><Icon name="car" size={16} /></span>
            </div>
            <div className="kpi-val">{fmtNum(summary.totalCars ?? 0)}</div>
            <div className="kpi-sub"><span>Đủ VIN &amp; chưa lập LXX</span><span className="delta-info">Sẵn sàng</span></div>
          </div>
          <div className="kpi">
            <div className="kpi-top">
              <span className="kpi-label">Tổng giá trị xe</span>
              <span className="kpi-icon"><Icon name="finance" size={16} /></span>
            </div>
            <div className="kpi-val" style={{ fontSize: 19 }}>{fmtMoney(summary.totalUnitPriceActual ?? 0)}</div>
            <div className="kpi-sub"><span>Theo giá bán thực tế</span></div>
          </div>
          <div className="kpi">
            <div className="kpi-top">
              <span className="kpi-label">Tổng tiền cọc đã thu</span>
              <span className="kpi-icon"><Icon name="deal" size={16} /></span>
            </div>
            <div className="kpi-val" style={{ fontSize: 19 }}>{fmtMoney(summary.totalDepositPaid ?? 0)}</div>
            <div className="kpi-sub"><span>Thanh toán cọc</span></div>
          </div>
          <div className="kpi">
            <div className="kpi-top">
              <span className="kpi-label">Hoàn thành nghĩa vụ TB</span>
              <span className="kpi-icon"><Icon name="shield" size={16} /></span>
            </div>
            <div className="kpi-val">{summary.avgDutyCompletedPercent ?? 0}%</div>
            <div className="kpi-sub"><span>Cọc + Bảo lãnh NH</span><span className="delta-up">KPI</span></div>
          </div>
        </div>

        <div className="filter-bar">
          <div className="f-item" style={{ minWidth: 195 }}>
            <PickerField label="Đại lý" type="dealer" value={filter.DealerCode} onChange={v => setFilter({ ...filter, DealerCode: v })} />
          </div>
          <div className="f-item" style={{ minWidth: 175 }}>
            <PickerField label="Dòng xe (Model)" type="model" value={filter.ModelCode} onChange={v => setFilter({ ...filter, ModelCode: v })} />
          </div>
          <div className="f-item">
            <label>Số khung (VIN)</label>
            <input value={filter.VIN} onChange={e => setFilter({ ...filter, VIN: e.target.value })} placeholder="RLU..." />
          </div>
          <div className="f-item">
            <label>Từ ngày dự kiến</label>
            <input type="date" value={filter.DateFrom} onChange={e => setFilter({ ...filter, DateFrom: e.target.value })} />
          </div>
          <div className="f-item">
            <label>Đến ngày dự kiến</label>
            <input type="date" value={filter.DateTo} onChange={e => setFilter({ ...filter, DateTo: e.target.value })} />
          </div>
          <div className="f-item" style={{ minWidth: 185, justifyContent: 'center' }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer', marginBottom: 6 }}>
              <input type="checkbox" checked={filter.UseDepositDate}
                onChange={e => setFilter({ ...filter, UseDepositDate: e.target.checked, PageIndex: 0 })} />
              <span>Theo ngày TT cọc (PM)</span>
            </label>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer' }}>
              <input type="checkbox" checked={filter.FlagDataWH}
                onChange={e => setFilter({ ...filter, FlagDataWH: e.target.checked, PageIndex: 0 })} />
              <span>Tra cứu kho lưu trữ (WH)</span>
            </label>
          </div>
          <button className="btn sm" onClick={() => { const nf = { ...filter, PageIndex: 0 }; setFilter(nf); load(nf) }}>
            Tra cứu
          </button>
        </div>

        <div className="tabs">
          <button className={`tab-btn ${tab === 'month' ? 'active' : ''}`} onClick={() => setTab('month')}>
            Pivot Đại lý × Model × Tháng ({monthRows.length})
          </button>
          <button className={`tab-btn ${tab === 'matrix' ? 'active' : ''}`} onClick={() => setTab('matrix')}>
            Pivot Ngày × Spec × Màu ({matrixRows.length})
          </button>
          <button className={`tab-btn ${tab === 'detail' ? 'active' : ''}`} onClick={() => setTab('detail')}>
            Chi tiết từng xe &amp; tỷ lệ % ({totalDetails})
          </button>
        </div>

        {tab === 'month' ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Tháng dự kiến</th>
                  <th>Đại lý</th>
                  <th>Model</th>
                  <th className="right">Số lượng</th>
                  <th className="right">Tổng giá xe</th>
                  <th className="right">Tiền cọc</th>
                  <th className="right">Bảo lãnh NH</th>
                  <th className="right">% Hoàn thành NV TB</th>
                </tr>
              </thead>
              <tbody>
                {loading && <SkeletonRows cols={8} rows={4} />}
                {!loading && monthRows.length === 0 && (
                  <tr><td colSpan={8} className="center muted" style={{ padding: 22 }}>Không có xe dự kiến xuất kho khớp điều kiện lọc.</td></tr>
                )}
                {!loading && monthRows.map((m, i) => (
                  <tr key={i} {...rowProps(m)}>
                    <td className="mono"><b>{m.month}</b></td>
                    <td><b>{m.dealerCode}</b> · {m.dealerName}</td>
                    <td className="mono"><b>{m.modelCode}</b></td>
                    <td className="right tnum"><b>{m.totalCars}</b></td>
                    <td className="right mono">{fmtMoney(m.totalUnitPriceActual)}</td>
                    <td className="right mono">{fmtMoney(m.totalDepositAmount)}</td>
                    <td className="right mono">{fmtMoney(m.totalGuaranteeAmount)}</td>
                    <td className="right tnum"><b>{m.avgDuty}%</b></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : tab === 'matrix' ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Đại lý</th>
                  <th>Model</th>
                  <th>Phiên bản (Spec)</th>
                  <th>Màu xe</th>
                  <th>Ngày dự kiến LXX</th>
                  <th className="right">Số lượng</th>
                  <th className="right">Tổng giá xe</th>
                  <th className="right">Tiền cọc</th>
                  <th className="right">Bảo lãnh NH</th>
                  <th className="right">% Hoàn thành NV</th>
                </tr>
              </thead>
              <tbody>
                {loading && <SkeletonRows cols={10} rows={4} />}
                {!loading && matrixRows.length === 0 && (
                  <tr><td colSpan={10} className="center muted" style={{ padding: 22 }}>Không có xe dự kiến xuất kho khớp điều kiện lọc.</td></tr>
                )}
                {!loading && matrixRows.map((m, i) => (
                  <tr key={i} {...rowProps(m)}>
                    <td><b>{m.dealerCode}</b> · {m.dealerName}</td>
                    <td className="mono"><b>{m.modelCode}</b></td>
                    <td>{m.specDescription || m.specCode}</td>
                    <td>{m.colorNameVN || m.colorCode || '—'}</td>
                    <td className="mono">{fmtDate(m.expectedDate)}</td>
                    <td className="right tnum"><b>{m.totalCars}</b></td>
                    <td className="right mono">{fmtMoney(m.totalUnitPriceActual)}</td>
                    <td className="right mono">{fmtMoney(m.totalDepositAmount)}</td>
                    <td className="right mono">{fmtMoney(m.totalGuaranteeAmount)}</td>
                    <td className="right tnum"><b>{m.avgDutyCompletedPercent}%</b></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>CarId</th>
                    <th>VIN</th>
                    <th>Đại lý</th>
                    <th>Model / Spec</th>
                    <th>Màu</th>
                    <th>Ngày dự kiến LXX</th>
                    <th className="right">Giá xe thực tế</th>
                    <th className="right">% Cọc</th>
                    <th className="right">% Bảo lãnh</th>
                    <th className="right">% Hoàn thành NV</th>
                    <th className="right">BL còn lại</th>
                    <th>TT thanh toán</th>
                  </tr>
                </thead>
                <tbody>
                  {loading && <SkeletonRows cols={12} rows={5} />}
                  {!loading && details.length === 0 && (
                    <tr><td colSpan={12} className="center muted" style={{ padding: 22 }}>Chưa có dữ liệu chi tiết.</td></tr>
                  )}
                  {!loading && details.map((d, i) => (
                    <tr key={d.carId || i} {...rowProps(d)}>
                      <td className="mono"><b>{d.carId}</b></td>
                      <td className="mono">{d.vin || '—'}</td>
                      <td><b>{d.dealerCode}</b> · {d.dealerName}</td>
                      <td><b>{d.modelCode}</b> · {d.specDescription || d.specCode}</td>
                      <td>{d.colorNameVN || d.colorCode}</td>
                      <td className="mono">{fmtDate(d.lxxExpectedDate)}</td>
                      <td className="right mono">{fmtMoney(d.unitPriceActual)}</td>
                      <td className="right tnum">{d.paymentDepositPercent}%</td>
                      <td className="right tnum">{d.grtPercent}%</td>
                      <td className="right tnum"><b>{d.dutyCompletedPercent}%</b></td>
                      <td className="right mono">{fmtMoney(d.grtPaymentLeft)}</td>
                      <td><StatusBadge value={d.paymentStatus} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={filter.PageIndex + 1} pageSize={filter.PageSize} total={totalDetails}
              onPage={p => setFilter({ ...filter, PageIndex: Math.max(0, p - 1) })}
              onPageSize={ps => setFilter({ ...filter, PageIndex: 0, PageSize: ps })} />
          </>
        )}
      </div>
      {detailModal}
    </div>
  )
}
