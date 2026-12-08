/**
 * ThiOnlineExamPage.jsx — Hệ thống Thi Online & Cấp chứng chỉ CSKH / TVBH (API.ThiOnline).
 * Tích hợp 100% quy chuẩn iTest + TichHopHeThong.ThiOnline.xlsx:
 * - Quy tắc CMND/CCCD đồng bộ 1 chiều DMS -> ThiOnline: A1, A2, A3, A4, B1 ("Nhóm Xóa"), C1, C2
 * - Môn thi (subj_code [A-Za-z0-9-]+ max 50), ngân hàng câu hỏi, thi trực tuyến, tự động cấp chứng chỉ MstSalesManCertificate + in PDF
 * - Ca thi (importpbt) & Bảng điểm (/api/testscore) + Nhật ký tích hợp iTest.
 */
import React, { useEffect, useState } from 'react'
import { api, fmtDate, fmtNum } from '../api'
import { Flash, Modal, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { Icon } from '../components/EnterprisePrimitives'

function SubjectModal({ initial, onClose, onSaved }) {
  const isEdit = Boolean(initial?.subjectCode)
  const [form, setForm] = useState({
    subjectCode: initial?.subjectCode || '',
    subjectName: initial?.subjectName || '',
    category: initial?.category || 'TVBH',
    durationMinutes: initial?.durationMinutes ?? 30,
    passScore: initial?.passScore ?? 80,
    maxScore: initial?.maxScore ?? 100,
    certificateCode: initial?.certificateCode || 'CC-TVBH-2026',
    description: initial?.description || '',
    flagActive: initial?.flagActive || '1'
  })
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault(); setSaving(true); setErr('')
    try {
      const payload = {
        ...form,
        durationMinutes: Number(form.durationMinutes || 30),
        passScore: Number(form.passScore || 80),
        maxScore: Number(form.maxScore || 100)
      }
      if (isEdit) {
        await api.thiOnline.updateSubject(initial.subjectCode, payload)
        onSaved(`Đã cập nhật môn thi ${initial.subjectCode}!`)
      } else {
        await api.thiOnline.createSubject(payload)
        onSaved(`Đã tạo môn thi ${form.subjectCode}!`)
      }
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={isEdit ? `Cập nhật môn thi — ${initial.subjectCode}` : 'Thêm môn thi CSKH / TVBH (iTest)'}
      onClose={onClose}
      footer={(
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="subj-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu môn thi'}</button>
        </>
      )}
    >
      <form id="subj-form" onSubmit={handleSubmit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div>
            <label>Mã môn thi (subj_code, [A-Za-z0-9-]+, tối đa 50) *</label>
            <input required readOnly={isEdit} maxLength={50} value={form.subjectCode} onChange={e => setForm(p => ({ ...p, subjectCode: e.target.value }))} placeholder="TVBH-2026" />
          </div>
          <div>
            <label>Tên môn thi (subj_name, tối đa 100) *</label>
            <input required maxLength={100} value={form.subjectName} onChange={e => setForm(p => ({ ...p, subjectName: e.target.value }))} />
          </div>
          <div>
            <label>Phân nhóm sát hạch</label>
            <select value={form.category} onChange={e => setForm(p => ({ ...p, category: e.target.value }))}>
              <option value="TVBH">Tư vấn Bán hàng (TVBH)</option>
              <option value="CSKH">Chăm sóc Khách hàng (CSKH)</option>
              <option value="DMS-OPS">Vận hành Hệ thống DMS</option>
            </select>
          </div>
          <div>
            <label>Mã chứng chỉ khi đạt</label>
            <input value={form.certificateCode} onChange={e => setForm(p => ({ ...p, certificateCode: e.target.value }))} />
          </div>
          <div>
            <label>Thời lượng (phút)</label>
            <input type="number" min={5} value={form.durationMinutes} onChange={e => setForm(p => ({ ...p, durationMinutes: e.target.value }))} />
          </div>
          <div>
            <label>Điểm đạt (Pass)</label>
            <input type="number" step="any" value={form.passScore} onChange={e => setForm(p => ({ ...p, passScore: e.target.value }))} />
          </div>
          <div>
            <label>Thang điểm tối đa</label>
            <input type="number" step="any" value={form.maxScore} onChange={e => setForm(p => ({ ...p, maxScore: e.target.value }))} />
          </div>
          <div>
            <label>Trạng thái</label>
            <select value={form.flagActive} onChange={e => setForm(p => ({ ...p, flagActive: e.target.value }))}>
              <option value="1">Đang mở (1)</option>
              <option value="0">Khóa (0)</option>
            </select>
          </div>
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Mô tả nội dung thi</label>
            <input value={form.description} onChange={e => setForm(p => ({ ...p, description: e.target.value }))} />
          </div>
        </div>
      </form>
    </Modal>
  )
}

function QuestionModal({ subjectCode, onClose, onSaved }) {
  const [form, setForm] = useState({
    questionText: '', optionA: '', optionB: '', optionC: '', optionD: '', correctOption: 'A', points: 20, difficulty: 'Cơ bản'
  })
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const submit = async (e) => {
    e.preventDefault(); setSaving(true); setErr('')
    try {
      await api.thiOnline.addQuestion(subjectCode, { ...form, points: Number(form.points || 20) })
      onSaved(`Đã bổ sung câu hỏi cho môn ${subjectCode}!`)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={`Thêm câu hỏi trắc nghiệm — Môn ${subjectCode}`}
      onClose={onClose}
      footer={(
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="q-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Thêm câu hỏi'}</button>
        </>
      )}
    >
      <form id="q-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Nội dung câu hỏi *</label>
            <input required value={form.questionText} onChange={e => setForm(p => ({ ...p, questionText: e.target.value }))} />
          </div>
          <div><label>Phương án A *</label><input required value={form.optionA} onChange={e => setForm(p => ({ ...p, optionA: e.target.value }))} /></div>
          <div><label>Phương án B *</label><input required value={form.optionB} onChange={e => setForm(p => ({ ...p, optionB: e.target.value }))} /></div>
          <div><label>Phương án C</label><input value={form.optionC} onChange={e => setForm(p => ({ ...p, optionC: e.target.value }))} /></div>
          <div><label>Phương án D</label><input value={form.optionD} onChange={e => setForm(p => ({ ...p, optionD: e.target.value }))} /></div>
          <div>
            <label>Đáp án đúng</label>
            <select value={form.correctOption} onChange={e => setForm(p => ({ ...p, correctOption: e.target.value }))}>
              <option value="A">A</option><option value="B">B</option><option value="C">C</option><option value="D">D</option>
            </select>
          </div>
          <div><label>Điểm câu hỏi</label><input type="number" step="any" value={form.points} onChange={e => setForm(p => ({ ...p, points: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

export default function ThiOnlineExamPage() {
  const [tab, setTab] = useState('exam') // exam | candidates | scores | itest
  const [overview, setOverview] = useState(null)
  const [msg, setMsg] = useState(null)
  const [exporting, setExporting] = useState(false)

  // Subjects & Exam runner
  const [subjPage, setSubjPage] = useState(1)
  const [subjPageSize, setSubjPageSize] = useState(15)
  const [subjData, setSubjData] = useState({ items: [], total: 0 })
  const [selectedSubject, setSelectedSubject] = useState('')
  const [questions, setQuestions] = useState([])
  const [subjModal, setSubjModal] = useState(null)
  const [qModalSubj, setQModalSubj] = useState(null)
  const [examSmCode, setExamSmCode] = useState('SM001')
  const [activeExam, setActiveExam] = useState(null) // { attempt, subject, questions }
  const [answers, setAnswers] = useState({})
  const [examResult, setExamResult] = useState(null)

  // Candidates & Sync rules A1-A4/B1/C1-C2
  const [candPage, setCandPage] = useState(1)
  const [candPageSize, setCandPageSize] = useState(15)
  const [candKw, setCandKw] = useState('')
  const [candStatus, setCandStatus] = useState('')
  const [candData, setCandData] = useState({ items: [], total: 0 })
  const [syncForm, setSyncForm] = useState({
    smCode: 'SM901', identityCardNo: '001099008899', fullName: 'Nguyễn Văn Khải',
    dealerCode: 'DL001', mode: 'CREATE', confirmReactivate: false
  })
  const [syncRes, setSyncRes] = useState(null)

  // Attempts & Sessions
  const [attPage, setAttPage] = useState(1)
  const [attPageSize, setAttPageSize] = useState(15)
  const [attData, setAttData] = useState({ items: [], total: 0 })
  const [sessPage, setSessPage] = useState(1)
  const [sessPageSize, setSessPageSize] = useState(15)
  const [sessData, setSessData] = useState({ items: [], total: 0 })

  // Logs
  const [logPage, setLogPage] = useState(1)
  const [logPageSize, setLogPageSize] = useState(15)
  const [logData, setLogData] = useState({ items: [], total: 0 })

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  const loadOverview = async () => {
    try { setOverview(await api.thiOnline.overview()) } catch (e) { flash(false, e.message) }
  }

  const loadSubjects = async (p = subjPage, sz = subjPageSize) => {
    try {
      const r = await api.thiOnline.subjects({ Page: p, PageSize: sz })
      setSubjData(r)
      if (!selectedSubject && r.items.length > 0) setSelectedSubject(r.items[0].subjectCode)
    } catch (e) { flash(false, e.message) }
  }

  const loadQuestions = async (code) => {
    if (!code) return setQuestions([])
    try { setQuestions(await api.thiOnline.questions(code)) } catch (e) { flash(false, e.message) }
  }

  const loadCandidates = async (p = candPage, sz = candPageSize) => {
    try {
      setCandData(await api.thiOnline.candidates({ KeyWord: candKw, Status: candStatus, Page: p, PageSize: sz }))
    } catch (e) { flash(false, e.message) }
  }

  const loadAttemptsAndSessions = async () => {
    try {
      const [a, s] = await Promise.all([
        api.thiOnline.attempts({ Page: attPage, PageSize: attPageSize }),
        api.thiOnline.sessions({ Page: sessPage, PageSize: sessPageSize })
      ])
      setAttData(a); setSessData(s)
    } catch (e) { flash(false, e.message) }
  }

  const loadLogs = async (p = logPage, sz = logPageSize) => {
    try { setLogData(await api.thiOnline.logs({ Page: p, PageSize: sz })) } catch (e) { flash(false, e.message) }
  }

  useEffect(() => { loadOverview() }, [])
  useEffect(() => { if (tab === 'exam') loadSubjects(subjPage, subjPageSize) }, [tab, subjPage, subjPageSize])
  useEffect(() => { if (tab === 'exam' && selectedSubject) loadQuestions(selectedSubject) }, [tab, selectedSubject])
  useEffect(() => { if (tab === 'candidates') loadCandidates(candPage, candPageSize) }, [tab, candPage, candPageSize])
  useEffect(() => { if (tab === 'scores') loadAttemptsAndSessions() }, [tab, attPage, attPageSize, sessPage, sessPageSize])
  useEffect(() => { if (tab === 'itest') loadLogs(logPage, logPageSize) }, [tab, logPage, logPageSize])

  const handleBatchSync = async () => {
    try {
      const r = await api.thiOnline.batchSyncSalesman()
      flash(true, `Đã đồng bộ hàng loạt ${r.synced} nhân sự Mst_SalesMan sang hệ thống ThiOnline!`)
      await loadOverview()
      if (tab === 'candidates') await loadCandidates(1, candPageSize)
    } catch (e) { flash(false, e.message) }
  }

  const handleStartExam = async (subjectCode) => {
    setExamResult(null)
    try {
      const res = await api.thiOnline.startAttempt({ subjectCode, smCode: examSmCode })
      setActiveExam(res)
      const initAns = {}
      for (const q of res.questions || []) initAns[q.id] = 'A'
      setAnswers(initAns)
    } catch (e) { flash(false, e.message) }
  }

  const handleSubmitExam = async () => {
    if (!activeExam) return
    try {
      const payload = {
        answers: Object.entries(answers).map(([qid, opt]) => ({ questionId: Number(qid), selectedOption: opt }))
      }
      const res = await api.thiOnline.submitAttempt(activeExam.attempt.testId, payload)
      setExamResult(res)
      setActiveExam(null)
      flash(res.attempt.passed, `Hoàn thành bài thi ${res.attempt.testId}: ${res.attempt.score}/${res.subject.maxScore} điểm (${res.attempt.passed ? 'ĐẠT & ĐÃ CẤP CHỨNG CHỈ' : 'CHƯA ĐẠT'})`)
      await loadOverview()
    } catch (e) { flash(false, e.message) }
  }

  const handleSyncRuleTest = async (overrideConfirm = null) => {
    try {
      const payload = overrideConfirm === null ? syncForm : { ...syncForm, confirmReactivate: overrideConfirm }
      const r = await api.thiOnline.syncSalesman(payload)
      setSyncRes(r)
      flash(true, `[Rule ${r.ruleCode}] ${r.message}`)
      await loadOverview()
      await loadCandidates(candPage, candPageSize)
    } catch (e) {
      flash(false, e.message)
    }
  }

  const handleExport = async (fmt) => {
    setExporting(true)
    try {
      if (fmt === 'xlsx') await api.thiOnline.exportXlsx()
      else await api.thiOnline.exportPdf()
    } catch (e) { flash(false, e.message) }
    finally { setExporting(false) }
  }

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h1 className="card-title">
              <Icon name="users" size={18} />
              Thi Online CSKH &amp; TVBH — Cấp Chứng chỉ Tự động
              <span className="pill">API.ThiOnline</span>
            </h1>
            <div className="muted">
              Sát hạch nghiệp vụ Hyundai DMS · Tự động cấp chứng chỉ Mst_SalesManCertificate · Tương thích giao thức iTest POST x-www-form-urlencoded
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn sm" disabled={exporting} style={{ background: '#059669', borderColor: '#059669' }} onClick={() => handleExport('xlsx')}>
              Xuất Excel (.xlsx)
            </button>
            <button type="button" className="btn sm" disabled={exporting} style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => handleExport('pdf')}>
              In / Tải PDF
            </button>
            <button type="button" className="btn sm" onClick={handleBatchSync}>
              Đồng bộ hàng loạt Mst_SalesMan
            </button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        {overview && (
          <div className="kpi-grid" style={{ marginBottom: 14 }}>
            <div className="kpi-card">
              <div className="kpi-label">Môn thi / Câu hỏi</div>
              <div className="kpi-value">{overview.totalSubjects} / {overview.totalQuestions}</div>
              <div className="kpi-sub">Chuẩn subj_code [A-Za-z0-9-]+</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Thí sinh Hoạt động / Nhóm Xóa</div>
              <div className="kpi-value">{overview.activeCandidates} / {overview.deletedGroupCandidates}</div>
              <div className="kpi-sub">Kiểm soát duy nhất CMND/CCCD</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Lượt thi hoàn thành / Đạt</div>
              <div className="kpi-value">{overview.completedAttempts} / {overview.passedAttempts}</div>
              <div className="kpi-sub">Tỷ lệ đạt: {overview.passRatePercent}%</div>
            </div>
            <div className="kpi-card">
              <div className="kpi-label">Ca thi &amp; Nhật ký iTest</div>
              <div className="kpi-value">{overview.totalSessions} ca</div>
              <div className="kpi-sub">{overview.totalSyncLogs} log giao dịch API</div>
            </div>
          </div>
        )}

        <div className="row" style={{ marginBottom: 12, gap: 6, flexWrap: 'wrap' }}>
          <button type="button" className={`btn sm ${tab === 'exam' ? '' : 'gray'}`} onClick={() => setTab('exam')}>1. Môn thi &amp; Thi trực tuyến</button>
          <button type="button" className={`btn sm ${tab === 'candidates' ? '' : 'gray'}`} onClick={() => setTab('candidates')}>2. Thí sinh &amp; Quy tắc CMND (A1–C2)</button>
          <button type="button" className={`btn sm ${tab === 'scores' ? '' : 'gray'}`} onClick={() => setTab('scores')}>3. Bảng điểm &amp; Ca thi (testscore)</button>
          <button type="button" className={`btn sm ${tab === 'itest' ? '' : 'gray'}`} onClick={() => setTab('itest')}>4. Nhật ký &amp; Cổng API iTest (7 endpoints)</button>
        </div>

        {tab === 'exam' && (
          <>
            <div className="filter-bar">
              <div className="f-item">
                <label>Mã TVBH dự thi (SMCode)</label>
                <input value={examSmCode} onChange={e => setExamSmCode(e.target.value)} placeholder="VD: SM001" />
              </div>
              <button type="button" className="btn sm" onClick={() => setSubjModal({})}>+ Thêm môn thi mới</button>
            </div>

            {activeExam && (
              <div className="card" style={{ border: '2px solid var(--primary)', background: '#f8fafc', marginBottom: 14 }}>
                <div className="card-header">
                  <div>
                    <h3 className="card-title">BÀI THI TRỰC TUYẾN: {activeExam.subject.subjectName} <span className="pill">{activeExam.attempt.testId}</span></h3>
                    <div className="muted">Thí sinh: <b>{activeExam.attempt.fullName}</b> ({activeExam.attempt.smCode}) · Điểm đạt: {activeExam.subject.passScore}/{activeExam.subject.maxScore}</div>
                  </div>
                  <div className="row">
                    <button type="button" className="btn gray sm" onClick={() => setActiveExam(null)}>Hủy bài thi</button>
                    <button type="button" className="btn sm" onClick={handleSubmitExam}>Nộp bài &amp; Chấm điểm</button>
                  </div>
                </div>
                {activeExam.questions.map((q, idx) => (
                  <div key={q.id} style={{ padding: '10px 12px', marginBottom: 8, background: '#fff', borderRadius: 8, border: '1px solid var(--border)' }}>
                    <div style={{ fontWeight: 700, marginBottom: 6 }}>Câu {idx + 1} ({q.points}đ · {q.difficulty}): {q.questionText}</div>
                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 6 }}>
                      {['A', 'B', 'C', 'D'].map(opt => {
                        const text = q['option' + opt]
                        if (!text) return null
                        return (
                          <label key={opt} style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer', padding: '5px 8px', borderRadius: 6, background: answers[q.id] === opt ? '#eff6ff' : '#f8fafc', border: '1px solid var(--border)' }}>
                            <input type="radio" name={`q_${q.id}`} checked={answers[q.id] === opt} onChange={() => setAnswers(p => ({ ...p, [q.id]: opt }))} />
                            <span><b>{opt}.</b> {text}</span>
                          </label>
                        )
                      })}
                    </div>
                  </div>
                ))}
              </div>
            )}

            {examResult && (
              <div className="card" style={{ border: `2px solid ${examResult.attempt.passed ? '#059669' : '#dc2626'}`, marginBottom: 14 }}>
                <div className="card-header">
                  <div>
                    <h3 className="card-title">
                      KẾT QUẢ CHẤM THI {examResult.attempt.testId} · {examResult.attempt.score}/{examResult.subject.maxScore} điểm
                      <span className={`badge ${examResult.attempt.passed ? 'success' : 'danger'}`}>{examResult.attempt.passed ? 'ĐẠT CHỨNG CHỈ' : 'KHÔNG ĐẠT'}</span>
                    </h3>
                    {examResult.issuedCertificate && (
                      <div className="muted">Số chứng chỉ đã ghi vào Mst_SalesManCertificate: <b className="mono">{examResult.issuedCertificate.smCerNo}</b></div>
                    )}
                  </div>
                  <button type="button" className="btn sm" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => api.thiOnline.downloadCertificatePdf(examResult.attempt.testId)}>
                    In Chứng chỉ (.pdf)
                  </button>
                </div>
              </div>
            )}

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã môn (subj_code)</th>
                    <th>Tên môn thi (subj_name)</th>
                    <th>Nhóm</th>
                    <th>Thời lượng</th>
                    <th>Điểm đạt / Tối đa</th>
                    <th>Mã chứng chỉ</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {subjData.items.map(s => (
                    <tr key={s.subjectCode} style={{ background: selectedSubject === s.subjectCode ? '#f8fafc' : undefined }}>
                      <td className="mono">{s.subjectCode}</td>
                      <td style={{ fontWeight: 600 }}>{s.subjectName}</td>
                      <td>{s.category}</td>
                      <td>{s.durationMinutes} phút</td>
                      <td>{s.passScore} / {s.maxScore}</td>
                      <td className="mono">{s.certificateCode}</td>
                      <td><StatusBadge value={s.flagActive} /></td>
                      <td>
                        <div className="row">
                          <button type="button" className="btn sm" onClick={() => handleStartExam(s.subjectCode)}>Bắt đầu thi</button>
                          <button type="button" className="btn ghost xs" onClick={() => setSelectedSubject(s.subjectCode)}>Xem câu hỏi</button>
                          <button type="button" className="btn ghost xs" onClick={() => setQModalSubj(s.subjectCode)}>+ Câu hỏi</button>
                          <button type="button" className="btn ghost xs" onClick={() => setSubjModal(s)}>Sửa</button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={subjPage} pageSize={subjPageSize} total={subjData.total} onPage={setSubjPage} onPageSize={sz => { setSubjPageSize(sz); setSubjPage(1) }} />

            {selectedSubject && (
              <div className="card" style={{ marginTop: 12 }}>
                <div className="card-header">
                  <h3 className="card-title">Ngân hàng câu hỏi môn <span className="pill">{selectedSubject}</span> ({questions.length} câu)</h3>
                  <button type="button" className="btn sm" onClick={() => setQModalSubj(selectedSubject)}>+ Thêm câu hỏi</button>
                </div>
                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr><th>Mã câu</th><th>Nội dung câu hỏi</th><th>Đáp án A</th><th>Đáp án B</th><th>Đáp án đúng</th><th>Điểm</th><th>Độ khó</th><th>Xóa</th></tr>
                    </thead>
                    <tbody>
                      {questions.map(q => (
                        <tr key={q.id}>
                          <td className="mono">{q.questionCode}</td>
                          <td style={{ maxWidth: 320 }}>{q.questionText}</td>
                          <td>{q.optionA}</td>
                          <td>{q.optionB}</td>
                          <td className="center"><span className="badge success">{q.correctOption}</span></td>
                          <td>{q.points}</td>
                          <td>{q.difficulty}</td>
                          <td><button type="button" className="btn danger xs" onClick={async () => { await api.thiOnline.deleteQuestion(q.id); loadQuestions(selectedSubject) }}>Xóa</button></td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            )}
          </>
        )}

        {tab === 'candidates' && (
          <>
            <div className="card" style={{ background: '#f8fafc', marginBottom: 12 }}>
              <h3 className="card-title" style={{ marginBottom: 8 }}>Đồng bộ 1 chiều từ DMS (Mst_SalesMan) sang ThiOnline — Áp dụng Quy tắc CMND (A1–A4, B1, C1–C2)</h3>
              <div className="form-grid">
                <div><label>Mã TVBH (SMCode)</label><input value={syncForm.smCode} onChange={e => setSyncForm(p => ({ ...p, smCode: e.target.value }))} /></div>
                <div><label>Số CMND/CCCD *</label><input value={syncForm.identityCardNo} onChange={e => setSyncForm(p => ({ ...p, identityCardNo: e.target.value }))} /></div>
                <div><label>Họ tên thí sinh</label><input value={syncForm.fullName} onChange={e => setSyncForm(p => ({ ...p, fullName: e.target.value }))} /></div>
                <div><PickerField label="Đại lý" type="dealer" value={syncForm.dealerCode} onChange={v => setSyncForm(p => ({ ...p, dealerCode: v }))} /></div>
                <div>
                  <label>Thao tác đồng bộ</label>
                  <select value={syncForm.mode} onChange={e => setSyncForm(p => ({ ...p, mode: e.target.value }))}>
                    <option value="CREATE">CREATE (Thêm mới / A1–A4)</option>
                    <option value="INACTIVE">INACTIVE (Chuyển &quot;Nhóm Xóa&quot; / B1)</option>
                    <option value="REACTIVATE">REACTIVATE (Kích hoạt lại / C1–C2)</option>
                    <option value="UPDATE">UPDATE (Cập nhật TT)</option>
                  </select>
                </div>
                <div style={{ display: 'flex', alignItems: 'flex-end', gap: 6 }}>
                  <button type="button" className="btn sm" onClick={() => handleSyncRuleTest()}>Thực thi Đồng bộ</button>
                  <button type="button" className="btn ghost sm" onClick={() => handleSyncRuleTest(true)}>Xác nhận A2 (Mở lại cùng ĐL)</button>
                </div>
              </div>
              {syncRes && <div className="muted" style={{ marginTop: 6 }}>Kết quả gần nhất: <b className="mono">[{syncRes.ruleCode}]</b> {syncRes.message}</div>}
            </div>

            <div className="filter-bar">
              <div className="f-item"><label>Tìm thí sinh / CMND / SMCode</label><input value={candKw} onChange={e => setCandKw(e.target.value)} /></div>
              <div className="f-item">
                <label>Trạng thái thí sinh</label>
                <select value={candStatus} onChange={e => setCandStatus(e.target.value)}>
                  <option value="">Tất cả</option>
                  <option value="ACTIVE">ACTIVE</option>
                  <option value="INACTIVE">INACTIVE (Nhóm Xóa)</option>
                </select>
              </div>
              <button type="button" className="btn sm" onClick={() => { setCandPage(1); loadCandidates(1, candPageSize) }}>Lọc thí sinh</button>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr><th>Mã NV</th><th>Số CMND/CCCD</th><th>Họ tên</th><th>Đại lý</th><th>Nhóm (list_name)</th><th>Chức danh</th><th>SĐT</th><th>Trạng thái</th><th>Cập nhật</th></tr>
                </thead>
                <tbody>
                  {candData.items.map(c => (
                    <tr key={c.id}>
                      <td className="mono">{c.smCode}</td>
                      <td className="mono">{c.identityCardNo}</td>
                      <td style={{ fontWeight: 600 }}>{c.fullName}</td>
                      <td>{c.dealerCode} · {c.dealerName || ''}</td>
                      <td>
                        <span className={`badge ${c.listName === 'Nhóm Xóa' ? 'danger' : 'info'}`}>{c.listName}</span>
                      </td>
                      <td>{c.positionName}</td>
                      <td className="mono">{c.phoneNo || '—'}</td>
                      <td><StatusBadge value={c.status === 'ACTIVE' ? '1' : '0'} /></td>
                      <td>{fmtDate(c.lastSyncedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={candPage} pageSize={candPageSize} total={candData.total} onPage={setCandPage} onPageSize={sz => { setCandPageSize(sz); setCandPage(1) }} />
          </>
        )}

        {tab === 'scores' && (
          <>
            <h3 className="card-title" style={{ marginBottom: 8 }}>Kết quả Thi Online &amp; Cấp Chứng chỉ (/api/testscore)</h3>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr><th>test_id</th><th>test_gid</th><th>Mã NV</th><th>Thí sinh</th><th>CMND</th><th>Môn thi</th><th>Điểm (score)</th><th>Kết quả</th><th>Số Chứng chỉ</th><th>Ngày thi</th><th>In PDF</th></tr>
                </thead>
                <tbody>
                  {attData.items.map(a => (
                    <tr key={a.testId}>
                      <td className="mono">{a.testId}</td>
                      <td className="mono">{a.testGid}</td>
                      <td className="mono">{a.smCode}</td>
                      <td>{a.fullName}</td>
                      <td className="mono">{a.identityCardNo}</td>
                      <td className="mono">{a.subjectCode}</td>
                      <td style={{ fontWeight: 700 }}>{a.scoreDisplay === '-' ? 'Chưa nộp (-)' : `${a.score} / ${a.maxScore}`}</td>
                      <td><span className={`badge ${a.passed ? 'success' : 'warning'}`}>{a.passed ? 'ĐẠT' : a.status}</span></td>
                      <td className="mono">{a.issuedCertificateNo || '—'}</td>
                      <td>{fmtDate(a.submittedAt || a.startedAt)}</td>
                      <td>
                        <button type="button" className="btn xs" style={{ background: '#dc2626', borderColor: '#dc2626' }} onClick={() => api.thiOnline.downloadCertificatePdf(a.testId)}>
                          PDF
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={attPage} pageSize={attPageSize} total={attData.total} onPage={setAttPage} onPageSize={sz => { setAttPageSize(sz); setAttPage(1) }} />

            <h3 className="card-title" style={{ marginTop: 18, marginBottom: 8 }}>Danh sách Ca thi / Kỳ thi (importpbt)</h3>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr><th>test_gid</th><th>Tên ca thi</th><th>Môn thi</th><th>Ngày thi</th><th>Ca</th><th>Phòng</th><th>Số thí sinh</th><th>Trạng thái</th></tr>
                </thead>
                <tbody>
                  {sessData.items.map(ss => (
                    <tr key={ss.id}>
                      <td className="mono">{ss.testGid}</td>
                      <td>{ss.sessionName}</td>
                      <td className="mono">{ss.subjectCode}</td>
                      <td>{ss.examDate}</td>
                      <td>{ss.shiftNo}</td>
                      <td>{ss.roomCode}</td>
                      <td>{fmtNum(ss.contestantCount)}</td>
                      <td><StatusBadge value={ss.status === 'OPEN' ? '1' : '0'} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={sessPage} pageSize={sessPageSize} total={sessData.total} onPage={setSessPage} onPageSize={sz => { setSessPageSize(sz); setSessPage(1) }} />
          </>
        )}

        {tab === 'itest' && (
          <>
            <div className="card" style={{ background: '#f8fafc', marginBottom: 12 }}>
              <h3 className="card-title" style={{ marginBottom: 6 }}>7 Endpoint Tương thích Giao thức iTest (POST x-www-form-urlencoded)</h3>
              <div className="muted" style={{ marginBottom: 8 }}>Header/Form param xác thực: <span className="mono">auth_token</span> · Định dạng CSV: <span className="mono">[cmt, hoten, email, dienthoai, ma_don_vi, don_vi, bo_phan, vi_tri]</span></div>
              <div className="table-wrap">
                <table>
                  <thead><tr><th>Hàm chuẩn iTest</th><th>Endpoint trong MiniDMS</th><th>Tham số chính</th><th>Giá trị trả về</th></tr></thead>
                  <tbody>
                    <tr><td className="mono">/api/createsubj</td><td className="mono">/api/v1/thi-online/itest/createsubj</td><td className="mono">auth_token, subj_name, subj_code</td><td>&quot;1&quot; hoặc chuỗi lỗi</td></tr>
                    <tr><td className="mono">/api/importstd</td><td className="mono">/api/v1/thi-online/itest/importstd</td><td className="mono">auth_token, std_list, list_name</td><td>&quot;1&quot; hoặc bảng JSON cmt lỗi</td></tr>
                    <tr><td className="mono">/api/updatestd</td><td className="mono">/api/v1/thi-online/itest/updatestd</td><td className="mono">auth_token, std_list</td><td>&quot;1&quot; hoặc JSON lỗi</td></tr>
                    <tr><td className="mono">/api/deletestd</td><td className="mono">/api/v1/thi-online/itest/deletestd</td><td className="mono">auth_token, std_list</td><td>&quot;1&quot; hoặc JSON lỗi</td></tr>
                    <tr><td className="mono">/api/chliststd</td><td className="mono">/api/v1/thi-online/itest/chliststd</td><td className="mono">auth_token, std_list, list_name</td><td>&quot;1&quot; hoặc JSON lỗi</td></tr>
                    <tr><td className="mono">/api/importpbt</td><td className="mono">/api/v1/thi-online/itest/importpbt</td><td className="mono">auth_token, contestant_list, subj_code</td><td>&quot;1&quot; hoặc chuỗi lỗi</td></tr>
                    <tr><td className="mono">/api/testscore</td><td className="mono">/api/v1/thi-online/itest/testscore</td><td className="mono">auth_token, test_id, test_gid</td><td>Mảng JSON [{`{test_id, test_gid, cmt, score}`}]</td></tr>
                  </tbody>
                </table>
              </div>
            </div>

            <div className="table-wrap">
              <table>
                <thead><tr><th>ID</th><th>Thao tác</th><th>Quy tắc</th><th>SMCode</th><th>CMND</th><th>Đại lý</th><th>KQ</th><th>Chi tiết</th><th>Thời gian</th></tr></thead>
                <tbody>
                  {logData.items.map(lg => (
                    <tr key={lg.id}>
                      <td className="mono">{lg.id}</td>
                      <td className="mono">{lg.operation}</td>
                      <td className="mono">{lg.ruleCode}</td>
                      <td className="mono">{lg.smCode || '—'}</td>
                      <td className="mono">{lg.identityCardNo || '—'}</td>
                      <td className="mono">{lg.dealerCode || '—'}</td>
                      <td><StatusBadge value={lg.responseStatus === 'SUCCESS' ? '1' : '0'} /></td>
                      <td>{lg.message}</td>
                      <td>{fmtDate(lg.syncedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={logPage} pageSize={logPageSize} total={logData.total} onPage={setLogPage} onPageSize={sz => { setLogPageSize(sz); setLogPage(1) }} />
          </>
        )}
      </div>

      {subjModal && (
        <SubjectModal
          initial={subjModal.subjectCode ? subjModal : null}
          onClose={() => setSubjModal(null)}
          onSaved={(text) => { setSubjModal(null); flash(true, text); loadOverview(); loadSubjects(subjPage, subjPageSize) }}
        />
      )}

      {qModalSubj && (
        <QuestionModal
          subjectCode={qModalSubj}
          onClose={() => setQModalSubj(null)}
          onSaved={(text) => { setQModalSubj(null); flash(true, text); loadOverview(); loadQuestions(selectedSubject) }}
        />
      )}
    </div>
  )
}
