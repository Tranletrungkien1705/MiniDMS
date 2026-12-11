/**
 * IntegrationsTemplatesHubPage.jsx — Trung tâm Tích hợp BI FIS · Thi Online · Mẫu in DMS.
 * Gọi trực tiếp các canonical REST endpoints:
 * - /api/v1/integrations/bi-fis/{sales-summary, inventory-aging, dealer-kpi, sync}
 * - /api/v1/integrations/thi-online/{exams, results, submit}
 * - /api/v1/templates/{mau-in-he-thong.xlsx, bang-ke-von-vay-vietinbank.xlsx, thoa-thuan-huy-plhd/pdf|docx, pivot-hd-ban-le.xlsx, hr-salesman-of-month.xlsx, thong-tin-kh-giao-xe.xlsx}
 * Hỗ trợ Xem trước A4 PDF qua window.__VINACORE_OPEN_PDF_PREVIEW__ và tải Excel/DOCX thật.
 */
import React, { useEffect, useState } from 'react'
import { api, fmtDate, fmtMoney, fmtNum } from '../api'
import { Flash, Modal, Pager, StatusBadge, useRowDetail } from '../components/UiKit'

const OFFICIAL_TEMPLATES = [
  {
    key: 'mau-in-he-thong',
    code: 'MauInHeThong.xlsx',
    title: 'Bảng tổng hợp Mẫu in Hệ thống (Đại lý & HTV)',
    desc: 'Ma trận 37 biểu mẫu in chuẩn giữa hệ thống Đại lý & HTV kèm danh mục mẫu hợp đồng trong CSDL.',
    category: 'Hệ thống',
    hasXlsx: true,
    hasPdf: true,
    hasDocx: false,
    onXlsx: () => api.templates.mauInHeThongXlsx(),
    onPdf: () => api.templates.mauInHeThongPdf(),
  },
  {
    key: 'vietinbank',
    code: 'Bang_ke_su_dung_von_vay_template_final.xlsx',
    title: 'Bảng kê Sử dụng Vốn vay VietinBank (Floorplan VIN)',
    desc: 'Gồm lịch giải ngân thanh toán, bảng kê VIN · Số khế ước · Lãi suất · Hạn mức tín dụng & danh mục ngân hàng.',
    category: 'Ngân hàng / Floorplan',
    hasXlsx: true,
    hasPdf: true,
    hasDocx: false,
    onXlsx: (dc) => api.templates.vietinBankXlsx(dc),
    onPdf: (dc) => api.templates.vietinBankPdf(dc),
  },
  {
    key: 'thoa-thuan-huy-plhd',
    code: 'Thoa_thuan_huy_bo_PLHD (.pdf / .docx)',
    title: 'Thỏa thuận Hủy bỏ Phụ lục Hợp đồng Đại lý',
    desc: 'Văn bản pháp lý chuẩn A4 tiếng Việt xuất trực tiếp dạng PDF xem trước & OpenXML Word (.docx).',
    category: 'Pháp lý / Hợp đồng',
    hasXlsx: false,
    hasPdf: true,
    hasDocx: true,
    onPdf: (_, plhdId) => api.templates.thoaThuanHuyPlhdPdf(plhdId),
    onDocx: (_, plhdId) => api.templates.thoaThuanHuyPlhdDocx(plhdId),
  },
  {
    key: 'pivot-hd-ban-le',
    code: 'Bao_cao_Pivot_HD_Ban_le.xlsx',
    title: 'Báo cáo Pivot Hợp đồng Bán lẻ Đại lý',
    desc: 'Tổng hợp doanh số bán lẻ theo đại lý, dòng xe, trạng thái giao xe & hình thức trả thẳng/trả góp.',
    category: 'Báo cáo Bán lẻ',
    hasXlsx: true,
    hasPdf: true,
    hasDocx: false,
    onXlsx: (dc) => api.templates.pivotHdBanLeXlsx(dc),
    onPdf: (dc) => api.templates.pivotHdBanLePdf(dc),
  },
  {
    key: 'hr-salesman-of-month',
    code: 'Rpt_HR_SalesMan_Of_Month.xlsx',
    title: 'Báo cáo Nhân sự TVBH Đại lý theo Tháng',
    desc: 'Thống kê nhân sự TVBH, chứng chỉ đào tạo và biến động nhân sự theo đại lý hàng tháng.',
    category: 'Nhân sự Đại lý',
    hasXlsx: true,
    hasPdf: true,
    hasDocx: false,
    onXlsx: (dc) => api.templates.hrSalesmanOfMonthXlsx(dc),
    onPdf: (dc) => api.templates.hrSalesmanOfMonthPdf(dc),
  },
  {
    key: 'thong-tin-kh-giao-xe',
    code: 'Thong_tin_KH_giao_xe.xlsx',
    title: 'Báo cáo Thông tin Khách hàng & Giao xe',
    desc: 'Danh sách bàn giao xe cho khách hàng cuối, biển số, số VIN, kiểm chứng CSKH sau bán hàng.',
    category: 'Giao nhận / CSKH',
    hasXlsx: true,
    hasPdf: true,
    hasDocx: false,
    onXlsx: (dc) => api.templates.thongTinKhGiaoXeXlsx(dc),
    onPdf: (dc) => api.templates.thongTinKhGiaoXePdf(dc),
  },
]

export default function IntegrationsTemplatesHubPage() {
  const [rowProps, detailModal] = useRowDetail()
  const [tab, setTab] = useState('bi-fis') // bi-fis | thi-online | templates
  const [msg, setMsg] = useState(null)

  // BI FIS State
  const [dealerCode, setDealerCode] = useState('')
  const [biSub, setBiSub] = useState('sales') // sales | aging | kpi
  const [salesData, setSalesData] = useState(null)
  const [agingData, setAgingData] = useState(null)
  const [kpiData, setKpiData] = useState(null)
  const [biLoading, setBiLoading] = useState(false)
  const [syncing, setSyncing] = useState(false)

  // Thi Online State
  const [examsData, setExamsData] = useState(null)
  const [resultsData, setResultsData] = useState(null)
  const [resPage, setResPage] = useState(1)
  const [thiLoading, setThiLoading] = useState(false)
  const [submitModal, setSubmitModal] = useState(null)
  const [submitForm, setSubmitForm] = useState({ smCode: '', answers: {} })
  const [submitting, setSubmitting] = useState(false)

  // Templates State
  const [tplDealer, setTplDealer] = useState('')
  const [plhdId, setPlhdId] = useState('')
  const [tplBusy, setTplBusy] = useState('')

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  const loadBiFis = async () => {
    setBiLoading(true)
    try {
      const [s, a, k] = await Promise.all([
        api.integrations.biFisSalesSummary({ dealerCode }),
        api.integrations.biFisInventoryAging({ dealerCode }),
        api.integrations.biFisDealerKpi({ dealerCode }),
      ])
      setSalesData(s)
      setAgingData(a)
      setKpiData(k)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBiLoading(false)
    }
  }

  const loadThiOnline = async (p = resPage) => {
    setThiLoading(true)
    try {
      const [ex, rs] = await Promise.all([
        api.integrations.thiOnlineExams(),
        api.integrations.thiOnlineResults({ dealerCode, page: p, pageSize: 15 }),
      ])
      setExamsData(ex)
      setResultsData(rs)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setThiLoading(false)
    }
  }

  useEffect(() => {
    if (tab === 'bi-fis') loadBiFis()
    if (tab === 'thi-online') loadThiOnline(resPage)
  }, [tab, resPage])

  const handleBiSync = async () => {
    setSyncing(true)
    try {
      const log = await api.integrations.biFisSync({ domainCode: 'ALL' })
      flash(true, `Đã đồng bộ BI FIS (${log.batchCode || 'OK'}) — ${log.recordCount ?? 0} bản ghi (${log.durationMs ?? 0} ms).`)
      loadBiFis()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setSyncing(false)
    }
  }

  const openQuickSubmit = (exam) => {
    const initAnswers = {}
    for (const q of exam.sampleQuestions || []) initAnswers[q.id] = 'A'
    setSubmitForm({ smCode: 'SM001', answers: initAnswers })
    setSubmitModal(exam)
  }

  const handleSubmitExam = async (e) => {
    e.preventDefault()
    if (!submitModal) return
    setSubmitting(true)
    try {
      const answers = Object.entries(submitForm.answers).map(([qid, selectedOption]) => ({
        questionId: Number(qid),
        selectedOption,
      }))
      const res = await api.integrations.thiOnlineSubmit({
        subjectCode: submitModal.subjectCode,
        smCode: submitForm.smCode,
        answers,
      })
      const certInfo = res?.issuedCertificate?.smCerNo ? ` · Chứng chỉ: ${res.issuedCertificate.smCerNo}` : ''
      flash(true, `Đã chấm bài ${res?.attempt?.testId}: ${res?.attempt?.scoreText}/${res?.attempt?.maxScore} (${res?.attempt?.status})${certInfo}`)
      setSubmitModal(null)
      loadThiOnline(1)
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setSubmitting(false)
    }
  }

  const runTpl = async (tpl, fmt) => {
    setTplBusy(`${tpl.key}:${fmt}`)
    try {
      if (fmt === 'xlsx' && tpl.onXlsx) await tpl.onXlsx(tplDealer, plhdId)
      else if (fmt === 'pdf' && tpl.onPdf) await tpl.onPdf(tplDealer, plhdId)
      else if (fmt === 'docx' && tpl.onDocx) await tpl.onDocx(tplDealer, plhdId)
      flash(true, fmt === 'pdf' ? `Đã mở xem trước A4 PDF: ${tpl.title}` : `Đã tải xuống biểu mẫu: ${tpl.code}`)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setTplBusy('')
    }
  }

  return (
    <div>
      <div className="card" style={{ marginBottom: 14, padding: '12px 16px' }}>
        <div className="card-header" style={{ marginBottom: 0, flexWrap: 'wrap', gap: 10 }}>
          <div>
            <h1 className="card-title">Tích hợp BI FIS · Thi Online · Mẫu in DMS</h1>
            <div className="muted">
              Cổng tích hợp chuẩn API.BI.FIS, API.ThiOnline (TVBH/CSKH) và 6 mẫu in / chứng từ pháp lý chính thức DMS
            </div>
          </div>
          <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
            <button type="button" className={`btn sm ${tab === 'bi-fis' ? '' : 'gray'}`} onClick={() => setTab('bi-fis')}>
              1. BI FIS Analytics &amp; Sync
            </button>
            <button type="button" className={`btn sm ${tab === 'thi-online' ? '' : 'gray'}`} onClick={() => setTab('thi-online')}>
              2. Thi Online TVBH / CSKH
            </button>
            <button type="button" className={`btn sm ${tab === 'templates' ? '' : 'gray'}`} onClick={() => setTab('templates')}>
              3. 6 Mẫu in &amp; Biểu mẫu DMS
            </button>
          </div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {tab === 'bi-fis' && (
        <div className="card">
          <div className="card-header" style={{ flexWrap: 'wrap', gap: 8 }}>
            <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
              <button type="button" className={`btn sm ${biSub === 'sales' ? '' : 'gray'}`} onClick={() => setBiSub('sales')}>
                Doanh số Bán buôn / Bán lẻ
              </button>
              <button type="button" className={`btn sm ${biSub === 'aging' ? '' : 'gray'}`} onClick={() => setBiSub('aging')}>
                Tuổi tồn kho VIN &amp; Bảo lãnh NH
              </button>
              <button type="button" className={`btn sm ${biSub === 'kpi' ? '' : 'gray'}`} onClick={() => setBiSub('kpi')}>
                KPI Đại lý
              </button>
            </div>
            <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
              <input
                value={dealerCode}
                onChange={e => setDealerCode(e.target.value)}
                placeholder="Lọc mã đại lý (VD: DL001)"
                style={{ width: 180 }}
              />
              <button type="button" className="btn sm gray" onClick={loadBiFis} disabled={biLoading}>
                {biLoading ? 'Đang tải...' : 'Tải lại'}
              </button>
              <button type="button" className="btn sm" onClick={handleBiSync} disabled={syncing}>
                {syncing ? 'Đang đồng bộ...' : 'Đồng bộ BI FIS'}
              </button>
            </div>
          </div>

          {biSub === 'sales' && salesData && (
            <>
              <div className="kpi-grid" style={{ marginBottom: 14 }}>
                <div className="kpi-card"><div className="kpi-label">Kỳ báo cáo</div><div className="kpi-val">{salesData.periodCode}</div></div>
                <div className="kpi-card"><div className="kpi-label">Bán buôn (Xe)</div><div className="kpi-val">{fmtNum(salesData.totalWholesaleUnits)}</div></div>
                <div className="kpi-card"><div className="kpi-label">Doanh thu bán buôn</div><div className="kpi-val">{fmtMoney(salesData.totalWholesaleRevenue)}</div></div>
                <div className="kpi-card"><div className="kpi-label">Bán lẻ (Xe)</div><div className="kpi-val">{fmtNum(salesData.totalRetailUnits)}</div></div>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Kỳ</th><th>Mã ĐL</th><th>Tên Đại lý</th><th>Dòng xe</th>
                      <th className="num">Bán buôn</th><th className="num">DT Bán buôn</th>
                      <th className="num">Bán lẻ</th><th className="num">DT Bán lẻ</th>
                      <th className="num">Đã giao</th><th className="num">Tỷ lệ BL/BB</th>
                    </tr>
                  </thead>
                  <tbody>
                    {(salesData.items || []).map((r, i) => (
                      <tr key={i} {...rowProps(r, `BI FIS Doanh số — ${r.dealerCode} / ${r.modelCode}`)}>
                        <td>{r.periodCode}</td><td><b>{r.dealerCode}</b></td><td>{r.dealerName}</td><td>{r.modelCode}</td>
                        <td className="num">{fmtNum(r.wholesaleUnits)}</td><td className="num">{fmtMoney(r.wholesaleRevenue)}</td>
                        <td className="num">{fmtNum(r.retailUnits)}</td><td className="num">{fmtMoney(r.retailRevenue)}</td>
                        <td className="num">{fmtNum(r.deliveredUnits)}</td><td className="num">{r.retailToWholesaleRatio}%</td>
                      </tr>
                    ))}
                    {(!salesData.items || salesData.items.length === 0) && (
                      <tr><td colSpan={10} className="muted" style={{ textAlign: 'center', padding: 18 }}>Chưa có dữ liệu doanh số theo bộ lọc.</td></tr>
                    )}
                  </tbody>
                </table>
              </div>
            </>
          )}

          {biSub === 'aging' && agingData && (
            <>
              <div className="kpi-grid" style={{ marginBottom: 14 }}>
                <div className="kpi-card"><div className="kpi-label">Tổng xe tồn VIN</div><div className="kpi-val">{fmtNum(agingData.totalVins)}</div></div>
                <div className="kpi-card"><div className="kpi-label">Đang thế chấp NH</div><div className="kpi-val">{fmtNum(agingData.mortgagedVins)}</div></div>
                <div className="kpi-card"><div className="kpi-label">Tuổi tồn TB (Ngày)</div><div className="kpi-val">{agingData.avgAgingDays}</div></div>
                <div className="kpi-card"><div className="kpi-label">Dư nợ Bảo lãnh</div><div className="kpi-val">{fmtMoney(agingData.totalGuaranteeExposure)}</div></div>
              </div>
              <div className="table-wrap" style={{ marginBottom: 14 }}>
                <table>
                  <thead>
                    <tr><th>Nhóm tuổi tồn</th><th>Mô tả</th><th className="num">Số VIN</th><th className="num">Đang thế chấp</th><th className="num">Giá trị ước tính</th></tr>
                  </thead>
                  <tbody>
                    {(agingData.buckets || []).map((b) => (
                      <tr key={b.bucketCode}>
                        <td><b>{b.bucketCode}</b></td><td>{b.bucketLabel}</td>
                        <td className="num">{fmtNum(b.vinCount)}</td><td className="num">{fmtNum(b.mortgagedCount)}</td>
                        <td className="num">{fmtMoney(b.estimatedValue)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr><th>Số VIN</th><th>Model</th><th>Kho</th><th>Đại lý</th><th>NH thế chấp</th><th>Ngày nhập</th><th className="num">Tuổi (Ngày)</th><th>Trạng thái BL</th></tr>
                  </thead>
                  <tbody>
                    {(agingData.items || []).slice(0, 25).map((r) => (
                      <tr key={r.vin} {...rowProps(r, `Tuổi tồn VIN — ${r.vin}`)}>
                        <td><b>{r.vin}</b></td><td>{r.modelCode}</td><td>{r.storageCode}</td><td>{r.dealerName}</td>
                        <td>{r.mortageBankCode}</td><td>{r.storeDate}</td><td className="num">{r.agingDays}</td>
                        <td><StatusBadge status={r.guaranteeStatus} /></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </>
          )}

          {biSub === 'kpi' && kpiData && (
            <>
              <div className="kpi-grid" style={{ marginBottom: 14 }}>
                <div className="kpi-card"><div className="kpi-label">Kỳ KPI</div><div className="kpi-val">{kpiData.periodCode}</div></div>
                <div className="kpi-card"><div className="kpi-label">Số đại lý đánh giá</div><div className="kpi-val">{fmtNum(kpiData.totalDealers)}</div></div>
                <div className="kpi-card"><div className="kpi-label">Hoàn thành TB</div><div className="kpi-val">{kpiData.avgFulfillmentPercent}%</div></div>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Hạng</th><th>Mã ĐL</th><th>Tên Đại lý</th><th>Vùng</th>
                      <th className="num">Chỉ tiêu</th><th className="num">Thực đạt</th><th className="num">% Đạt</th>
                      <th className="num">Doanh thu</th><th className="num">TVBH</th><th className="num">Chứng chỉ</th><th>Xếp loại</th>
                    </tr>
                  </thead>
                  <tbody>
                    {(kpiData.items || []).map((r) => (
                      <tr key={r.dealerCode} {...rowProps(r, `KPI Đại lý — ${r.dealerName}`)}>
                        <td><b>#{r.rank}</b></td><td>{r.dealerCode}</td><td>{r.dealerName}</td><td>{r.areaCode}</td>
                        <td className="num">{fmtNum(r.targetUnits)}</td><td className="num">{fmtNum(r.actualUnits)}</td>
                        <td className="num"><b>{r.fulfillmentPercent}%</b></td><td className="num">{fmtMoney(r.wholesaleRevenue)}</td>
                        <td className="num">{fmtNum(r.activeSalesMen)}</td><td className="num">{fmtNum(r.issuedCertificates)}</td>
                        <td><StatusBadge status={r.tier} /></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </>
          )}
        </div>
      )}

      {tab === 'thi-online' && (
        <div style={{ display: 'grid', gap: 14 }}>
          <div className="card">
            <div className="card-header">
              <h2 className="card-title">Danh sách Kỳ thi Nghiệp vụ TVBH / CSKH</h2>
              <button type="button" className="btn sm gray" onClick={() => loadThiOnline(resPage)} disabled={thiLoading}>
                {thiLoading ? 'Đang tải...' : 'Làm mới'}
              </button>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã môn</th><th>Tên kỳ thi / sát hạch</th><th>Nhóm</th><th className="num">Thời lượng</th>
                    <th className="num">Điểm đạt</th><th className="num">Câu hỏi</th><th className="num">Lượt thi</th><th className="num">Tỷ lệ đạt</th><th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {(examsData?.items || []).map((ex) => (
                    <tr key={ex.subjectCode} {...rowProps(ex, `Kỳ thi — ${ex.subjectName}`)}>
                      <td><b>{ex.subjectCode}</b></td><td>{ex.subjectName}</td><td>{ex.category}</td>
                      <td className="num">{ex.durationMinutes} phút</td><td className="num">{ex.passScore}/{ex.maxScore}</td>
                      <td className="num">{ex.questionCount}</td><td className="num">{ex.totalAttempts}</td>
                      <td className="num">{ex.passRatePercent}%</td>
                      <td>
                        <button type="button" className="btn xs" onClick={() => openQuickSubmit(ex)} disabled={!ex.sampleQuestions?.length}>
                          Thi &amp; Chấm điểm
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">Bảng điểm &amp; Chứng chỉ TVBH / CSKH</h2>
                {resultsData && (
                  <div className="muted">
                    Tổng: {resultsData.totalCount} bài · Đạt: {resultsData.passedCount} ({resultsData.passRatePercent}%) · Chứng chỉ đã cấp: {resultsData.certificatesIssued}
                  </div>
                )}
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã bài thi</th><th>Môn thi</th><th>Mã NV</th><th>Họ và tên</th><th>Đại lý</th>
                    <th className="num">Điểm</th><th>Kết quả</th><th>Số Chứng chỉ</th><th>Ngày nộp</th>
                  </tr>
                </thead>
                <tbody>
                  {(resultsData?.items || []).map((r) => (
                    <tr key={r.testId} {...rowProps(r, `Kết quả thi — ${r.fullName}`)}>
                      <td><b>{r.testId}</b></td><td>{r.subjectName}</td><td>{r.smCode}</td><td>{r.fullName}</td><td>{r.dealerName}</td>
                      <td className="num"><b>{r.scoreText}/{r.maxScore}</b></td>
                      <td><StatusBadge status={r.passed ? 'ĐẠT' : r.status} /></td>
                      <td>{r.issuedCertificateNo || '—'}</td>
                      <td>{fmtDate(r.submittedAt || r.startedAt)}</td>
                    </tr>
                  ))}
                  {(!resultsData?.items || resultsData.items.length === 0) && (
                    <tr><td colSpan={9} className="muted" style={{ textAlign: 'center', padding: 18 }}>Chưa có kết quả bài thi.</td></tr>
                  )}
                </tbody>
              </table>
            </div>
            {resultsData && (
              <Pager page={resPage} pageSize={15} total={resultsData.totalCount || 0} onPage={setResPage} />
            )}
          </div>
        </div>
      )}

      {tab === 'templates' && (
        <div className="card">
          <div className="card-header" style={{ flexWrap: 'wrap', gap: 10 }}>
            <div>
              <h2 className="card-title">6 Mẫu in, Bảng kê Ngân hàng &amp; Văn bản Pháp lý DMS</h2>
              <div className="muted">
                Nhấn "Xem trước A4 PDF" để mở trực tiếp trên trình xem PDF tích hợp (VinaCore A4 Preview) hoặc tải Excel (.xlsx) / Word (.docx).
              </div>
            </div>
            <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
              <input value={tplDealer} onChange={e => setTplDealer(e.target.value)} placeholder="Mã đại lý (tùy chọn)" style={{ width: 160 }} />
              <input value={plhdId} onChange={e => setPlhdId(e.target.value)} placeholder="Số/ID hủy PLHĐ (tùy chọn)" style={{ width: 190 }} />
            </div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Biểu mẫu / Tệp gốc</th>
                  <th>Phân nhóm</th>
                  <th>Nội dung chi tiết</th>
                  <th>Xuất file &amp; Xem trước A4</th>
                </tr>
              </thead>
              <tbody>
                {OFFICIAL_TEMPLATES.map((tpl) => (
                  <tr key={tpl.key}>
                    <td>
                      <div style={{ fontWeight: 700 }}>{tpl.title}</div>
                      <div className="muted" style={{ fontSize: 12 }}>{tpl.code}</div>
                    </td>
                    <td><span className="badge">{tpl.category}</span></td>
                    <td style={{ maxWidth: 380 }}>{tpl.desc}</td>
                    <td>
                      <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
                        {tpl.hasPdf && (
                          <button
                            type="button"
                            className="btn sm"
                            style={{ background: '#dc2626', borderColor: '#dc2626' }}
                            disabled={tplBusy === `${tpl.key}:pdf`}
                            onClick={() => runTpl(tpl, 'pdf')}
                          >
                            {tplBusy === `${tpl.key}:pdf` ? 'Đang mở...' : 'Xem trước A4 PDF'}
                          </button>
                        )}
                        {tpl.hasXlsx && (
                          <button
                            type="button"
                            className="btn sm"
                            style={{ background: '#059669', borderColor: '#059669' }}
                            disabled={tplBusy === `${tpl.key}:xlsx`}
                            onClick={() => runTpl(tpl, 'xlsx')}
                          >
                            {tplBusy === `${tpl.key}:xlsx` ? 'Đang tải...' : 'Tải Excel (.xlsx)'}
                          </button>
                        )}
                        {tpl.hasDocx && (
                          <button
                            type="button"
                            className="btn sm"
                            style={{ background: '#2563eb', borderColor: '#2563eb' }}
                            disabled={tplBusy === `${tpl.key}:docx`}
                            onClick={() => runTpl(tpl, 'docx')}
                          >
                            {tplBusy === `${tpl.key}:docx` ? 'Đang tải...' : 'Tải Word (.docx)'}
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {submitModal && (
        <Modal
          title={`Nộp bài & Chấm điểm tự động — ${submitModal.subjectName}`}
          size="wide"
          onClose={() => setSubmitModal(null)}
          footer={(
            <>
              <button type="button" className="btn gray" onClick={() => setSubmitModal(null)}>Đóng</button>
              <button type="submit" form="quick-thi-form" className="btn" disabled={submitting}>
                {submitting ? 'Đang chấm điểm...' : 'Nộp bài & Cấp chứng chỉ'}
              </button>
            </>
          )}
        >
          <form id="quick-thi-form" onSubmit={handleSubmitExam}>
            <div style={{ marginBottom: 12 }}>
              <label>Mã nhân viên TVBH/CSKH (SMCode) *</label>
              <input
                required
                value={submitForm.smCode}
                onChange={e => setSubmitForm(p => ({ ...p, smCode: e.target.value }))}
                placeholder="VD: SM001"
              />
            </div>
            {(submitModal.sampleQuestions || []).map((q, idx) => (
              <div key={q.id} style={{ padding: '10px 12px', border: '1px solid var(--border)', borderRadius: 8, marginBottom: 10 }}>
                <div style={{ fontWeight: 600, marginBottom: 6 }}>Câu {idx + 1} ({q.points}đ): {q.questionText}</div>
                <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 6 }}>
                  {['A', 'B', 'C', 'D'].map((opt) => (
                    <label key={opt} style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer', fontWeight: 400 }}>
                      <input
                        type="radio"
                        name={`q-${q.id}`}
                        checked={submitForm.answers[q.id] === opt}
                        onChange={() => setSubmitForm(p => ({ ...p, answers: { ...p.answers, [q.id]: opt } }))}
                      />
                      <span><b>{opt}.</b> {q[`option${opt}`]}</span>
                    </label>
                  ))}
                </div>
              </div>
            ))}
          </form>
        </Modal>
      )}

      {detailModal}
    </div>
  )
}
