/**
 * PenaltyPmtDelayPage.jsx — Màn hình Báo cáo tính phạt chậm thanh toán theo Đơn hàng & Chi tiết xe.
 * port 1:1 FrmRptPenaltyPmtDelay.cs — Rpt_Ord_SalesOrder_CalcPmtDelayPenalty
 */
import React, { useEffect, useState } from 'react'
import { api, downloadCsv, exportTableFile, fmtDate, fmtMoney } from '../api'
import { useRowDetail, Flash, Pager, PickerField } from '../components/UiKit'
import { Icon, SkeletonRows } from '../components/EnterprisePrimitives'
import { useVinaPageExport } from '../vinacore-ui'

/**
 * Trang Báo cáo tính phạt chậm thanh toán (port 1:1 FrmRptPenaltyPmtDelay.cs).
 */
export default function PenaltyPmtDelayPage() {
  const [rowProps, detailModal] = useRowDetail()
  const [filter, setFilter] = useState({
    ApprovedDate2From: '',
    ApprovedDate2To: '',
    PaymentEndDateTo: '',
    TTCStatus: '',
    SOCode: '',
    DealerCodeInput: '',
    FlagisHTC: '',
    FlagDataWH: '0',
    PageIndex: 0,
    PageSize: 15
  })
  const [tab, setTab] = useState('master')
  const [masterRows, setMasterRows] = useState([])
  const [masterTotal, setMasterTotal] = useState(0)
  const [detailRows, setDetailRows] = useState([])
  const [detailTotal, setDetailTotal] = useState(0)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const load = async (f = filter) => {
    setLoading(true); setMsg(null)
    try {
      const [mRes, dRes] = await Promise.all([
        api.penaltyPmtDelay(f),
        api.penaltyPmtDelayDetail(f)
      ])
      setMasterRows(mRes.items || [])
      setMasterTotal(mRes.total || 0)
      setDetailRows(dRes.items || [])
      setDetailTotal(dRes.total || 0)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load(filter) }, [filter.PageIndex, filter.PageSize])

  const totalPenalty = masterRows.reduce((s, r) => s + (Number(r.amountpenaltyttc ?? r.AMOUNTPENALTYTTC) || 0), 0)

  const handleExport = async (fmt) => {
    try {
      if (tab === 'master') {
        await exportTableFile(fmt, {
          title: 'Báo cáo Phạt chậm thanh toán (Tổng hợp Đơn hàng)',
          sheetName: 'PenaltyMaster',
          fileName: `FrmRptPenaltyPmtDelay_Master.${fmt}`,
          columns: ['Đại lý', 'Số đơn hàng', 'Ngày XN ĐH', 'SL duyệt', 'Tổng GT xe', 'Chậm cọc', 'Chậm mở BL', 'Chậm TT BL', 'Chậm 100%', 'Tổng ngày phạt', 'Lãi suất %', 'Tiền phạt TTC'],
          rows: masterRows.map(r => [
            `${r.dealercode || r.DEALERCODE || ''} · ${r.dealername || r.DEALERNAME || ''}`,
            r.socode || r.SOCODE || '',
            fmtDate(r.osO_APPROVEDDATE2 || r.OSO_APPROVEDDATE2),
            r.totalapprovedquantity ?? r.TOTALAPPROVEDQUANTITY ?? 0,
            r.totalunitpriceactual ?? r.TOTALUNITPRICEACTUAL ?? 0,
            r.maX_QTYDATEDELAYPMTCOC ?? r.MAX_QTYDATEDELAYPMTCOC ?? 0,
            r.maX_QTYDATEDELAYOPENGRM ?? r.MAX_QTYDATEDELAYOPENGRM ?? 0,
            r.maX_QTYDATEDELAYPMTGRM ?? r.MAX_QTYDATEDELAYPMTGRM ?? 0,
            r.maX_QTYDATEDELAY100PMT ?? r.MAX_QTYDATEDELAY100PMT ?? 0,
            r.totaldatepenalty ?? r.TOTALDATEPENALTY ?? 0,
            `${r.mdC_PENALTYPERCENT ?? r.MDC_PENALTYPERCENT ?? 0}%`,
            r.amountpenaltyttc ?? r.AMOUNTPENALTYTTC ?? 0
          ])
        })
      } else {
        await exportTableFile(fmt, {
          title: 'Báo cáo Phạt chậm thanh toán (Chi tiết từng xe)',
          sheetName: 'PenaltyDetail',
          fileName: `FrmRptPenaltyPmtDelay_Detail.${fmt}`,
          columns: ['CarId', 'VIN', 'Đơn hàng', 'Đại lý', 'Hạn cọc', 'Ngày TT 100%', 'Giá xe thực', 'Chậm cọc', 'Chậm BL', 'Chậm 100%', 'Tổng ngày', '% Chậm cọc', 'Tiền phạt TTC'],
          rows: detailRows.map(d => [
            d.carId, d.vin || '—', d.soCode, d.dealerCode, fmtDate(d.osoD_DepositDutyEndDate), fmtDate(d.totalCompletedDate),
            d.cC_UnitPriceActual, d.qtyDateDelayPmtCoc, (d.qtyDateDelayOpenGrm || 0) + (d.qtyDateDelayPmtGrm || 0),
            d.qtyDateDelay100Pmt, d.totalDatePenalty, `${d.totalPercentDelayPmtCoc}%`, d.amountPenaltyTTC
          ])
        })
      }
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }

  useVinaPageExport({
    title: tab === 'master' ? 'Phạt chậm thanh toán (Tổng hợp Đơn hàng)' : 'Phạt chậm thanh toán (Chi tiết từng xe)',
    onExportExcel: () => handleExport('xlsx'),
    onExportPdf: () => handleExport('pdf'),
  }, [tab, masterRows, detailRows])

  return (
    <div>
      {/* port 1:1 FrmRptPenaltyPmtDelay.cs — Rpt_Ord_SalesOrder_CalcPmtDelayPenalty */}
      <div className="card">
        <div className="card-header">
          <div>
            <h1 className="card-title">
              <Icon name="alert" size={18} />
              <span>Báo cáo Tính phạt chậm thanh toán (TTC)</span>
              <span className="pill mono">Rpt_Ord_SalesOrder_CalcPmtDelayPenalty</span>
            </h1>
            <div className="muted">
              Đối soát số ngày chậm cọc, chậm mở bảo lãnh, chậm tất toán 100% &amp; chi tiết từng xe
            </div>
          </div>
          <div className="row">
            <button className="btn ghost sm" onClick={() => downloadCsv('/penalty-pmt-delay/export', filter)}>
              CSV Tổng hợp
            </button>
            <button className="btn ghost sm" onClick={() => downloadCsv('/penalty-pmt-delay/export-detail', filter)}>
              CSV Chi tiết xe
            </button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item">
            <label>Ngày xác nhận ĐH từ</label>
            <input type="date" value={filter.ApprovedDate2From} onChange={e => setFilter({ ...filter, ApprovedDate2From: e.target.value })} />
          </div>
          <div className="f-item">
            <label>Ngày xác nhận ĐH đến</label>
            <input type="date" value={filter.ApprovedDate2To} onChange={e => setFilter({ ...filter, ApprovedDate2To: e.target.value })} />
          </div>
          <div className="f-item">
            <label>Ngày xem báo cáo (TT đến)</label>
            <input type="date" value={filter.PaymentEndDateTo} onChange={e => setFilter({ ...filter, PaymentEndDateTo: e.target.value })} />
          </div>
          <div className="f-item" style={{ minWidth: 190 }}>
            <PickerField label="Đại lý" type="dealer" value={filter.DealerCodeInput} onChange={v => setFilter({ ...filter, DealerCodeInput: v })} />
          </div>
          <div className="f-item">
            <label>Số đơn hàng (SOCode)</label>
            <input value={filter.SOCode} onChange={e => setFilter({ ...filter, SOCode: e.target.value })} placeholder="2606SOP..." />
          </div>
          <div className="f-item">
            <label>Trạng thái TTC</label>
            <select value={filter.TTCStatus} onChange={e => setFilter({ ...filter, TTCStatus: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="0">Chưa tính thanh toán chậm (0)</option>
              <option value="1">Đã tính thanh toán chậm (1)</option>
            </select>
          </div>
          <div className="f-item">
            <label>Pháp nhân</label>
            <select value={filter.FlagisHTC} onChange={e => setFilter({ ...filter, FlagisHTC: e.target.value })}>
              <option value="">Tất cả (HTC &amp; HTV)</option>
              <option value="HTC">HTC — Hyundai Thành Công</option>
              <option value="HTV">HTV — Xe thương mại</option>
            </select>
          </div>
          <button className="btn sm" onClick={() => { const nf = { ...filter, PageIndex: 0 }; setFilter(nf); load(nf) }}>
            Tính phạt TTC
          </button>
        </div>

        <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
          <div className="tabs" style={{ marginBottom: 0 }}>
            <button className={`tab-btn ${tab === 'master' ? 'active' : ''}`} onClick={() => setTab('master')}>
              Tổng hợp theo Đơn hàng ({masterTotal})
            </button>
            <button className={`tab-btn ${tab === 'detail' ? 'active' : ''}`} onClick={() => setTab('detail')}>
              Chi tiết từng xe — Rpt_Car_Car_CalcDateTTC ({detailTotal})
            </button>
          </div>
          <div className="muted">
            Tổng tiền phạt hiển thị: <b className="mono">{fmtMoney(totalPenalty)}</b>
          </div>
        </div>

        {tab === 'master' ? (
          <>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Đại lý</th>
                    <th>Số đơn hàng</th>
                    <th>Ngày XN ĐH</th>
                    <th className="right">SL duyệt</th>
                    <th className="right">Tổng GT xe</th>
                    <th className="right">Chậm cọc</th>
                    <th className="right">Chậm mở BL</th>
                    <th className="right">Chậm TT BL</th>
                    <th className="right">Chậm 100%</th>
                    <th className="right">Tổng ngày phạt</th>
                    <th className="right">Lãi suất</th>
                    <th className="right">Tiền phạt TTC</th>
                  </tr>
                </thead>
                <tbody>
                  {loading && <SkeletonRows cols={12} rows={4} />}
                  {!loading && masterRows.length === 0 && (
                    <tr><td colSpan={12} className="center muted" style={{ padding: 22 }}>Không có đơn hàng phát sinh dữ liệu phạt chậm thanh toán theo bộ lọc.</td></tr>
                  )}
                  {!loading && masterRows.map((r, i) => (
                    <tr key={r.socode || r.SOCODE || i} className="clickable" title="Nhấp đúp để xem chi tiết" onDoubleClick={() => setTab('detail')}>
                      <td><b>{r.dealercode || r.DEALERCODE}</b> · {r.dealername || r.DEALERNAME}</td>
                      <td className="mono"><b>{r.socode || r.SOCODE}</b></td>
                      <td className="mono">{fmtDate(r.osO_APPROVEDDATE2 || r.OSO_APPROVEDDATE2)}</td>
                      <td className="right tnum">{r.totalapprovedquantity ?? r.TOTALAPPROVEDQUANTITY}</td>
                      <td className="right mono">{fmtMoney(r.totalunitpriceactual ?? r.TOTALUNITPRICEACTUAL)}</td>
                      <td className="right tnum">{r.maX_QTYDATEDELAYPMTCOC ?? r.MAX_QTYDATEDELAYPMTCOC}</td>
                      <td className="right tnum">{r.maX_QTYDATEDELAYOPENGRM ?? r.MAX_QTYDATEDELAYOPENGRM}</td>
                      <td className="right tnum">{r.maX_QTYDATEDELAYPMTGRM ?? r.MAX_QTYDATEDELAYPMTGRM}</td>
                      <td className="right tnum">{r.maX_QTYDATEDELAY100PMT ?? r.MAX_QTYDATEDELAY100PMT}</td>
                      <td className="right tnum"><b>{r.totaldatepenalty ?? r.TOTALDATEPENALTY}</b></td>
                      <td className="right tnum">{r.mdC_PENALTYPERCENT ?? r.MDC_PENALTYPERCENT}%</td>
                      <td className="right mono"><b style={{ color: 'var(--err)' }}>{fmtMoney(r.amountpenaltyttc ?? r.AMOUNTPENALTYTTC)}</b></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={filter.PageIndex + 1} pageSize={filter.PageSize} total={masterTotal}
              onPage={p => setFilter({ ...filter, PageIndex: Math.max(0, p - 1) })}
              onPageSize={ps => setFilter({ ...filter, PageIndex: 0, PageSize: ps })} />
          </>
        ) : (
          <>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>CarId</th>
                    <th>VIN</th>
                    <th>Đơn hàng</th>
                    <th>Đại lý</th>
                    <th>Hạn cọc</th>
                    <th>Ngày TT 100%</th>
                    <th className="right">Giá xe thực</th>
                    <th className="right">Chậm cọc</th>
                    <th className="right">Chậm BL</th>
                    <th className="right">Chậm 100%</th>
                    <th className="right">Tổng ngày</th>
                    <th className="right">% Chậm cọc</th>
                    <th className="right">Tiền phạt TTC</th>
                  </tr>
                </thead>
                <tbody>
                  {loading && <SkeletonRows cols={13} rows={4} />}
                  {!loading && detailRows.length === 0 && (
                    <tr><td colSpan={13} className="center muted" style={{ padding: 22 }}>Chưa có chi tiết xe phát sinh.</td></tr>
                  )}
                  {!loading && detailRows.map((d, i) => (
                    <tr key={d.carId || i} {...rowProps(d)}>
                      <td className="mono"><b>{d.carId}</b></td>
                      <td className="mono">{d.vin || '—'}</td>
                      <td className="mono">{d.soCode}</td>
                      <td>{d.dealerCode}</td>
                      <td className="mono">{fmtDate(d.osoD_DepositDutyEndDate)}</td>
                      <td className="mono">{fmtDate(d.totalCompletedDate)}</td>
                      <td className="right mono">{fmtMoney(d.cC_UnitPriceActual)}</td>
                      <td className="right tnum">{d.qtyDateDelayPmtCoc}</td>
                      <td className="right tnum">{d.qtyDateDelayOpenGrm + d.qtyDateDelayPmtGrm}</td>
                      <td className="right tnum">{d.qtyDateDelay100Pmt}</td>
                      <td className="right tnum"><b>{d.totalDatePenalty}</b></td>
                      <td className="right tnum">{d.totalPercentDelayPmtCoc}%</td>
                      <td className="right mono"><b style={{ color: 'var(--err)' }}>{fmtMoney(d.amountPenaltyTTC)}</b></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={filter.PageIndex + 1} pageSize={filter.PageSize} total={detailTotal}
              onPage={p => setFilter({ ...filter, PageIndex: Math.max(0, p - 1) })}
              onPageSize={ps => setFilter({ ...filter, PageIndex: 0, PageSize: ps })} />
          </>
        )}
      </div>
      {detailModal}
    </div>
  )
}
