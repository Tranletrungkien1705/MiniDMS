import React, { useState } from 'react'
import { api } from '../api'
import { Flash } from '../components/UiKit'
import { Icon } from '../components/EnterprisePrimitives'
import { VinaConsentCheckbox, VINACORE_CONSENT_POLICY_VERSION } from '../vinacore-ui'

/**
 * Màn hình Đăng nhập / Đăng ký doanh nghiệp 100% React SPA (không qua Razor MVC).
 */
export default function LoginPage({ onSuccess }) {
  const [mode, setMode] = useState('login') // 'login' | 'register'
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [companyName, setCompanyName] = useState('')
  const [fullName, setFullName] = useState('')
  const [phone, setPhone] = useState('')
  const [rememberMe, setRememberMe] = useState(true)
  const [consentTier1, setConsentTier1] = useState(false)
  const [consentTier2, setConsentTier2] = useState(false)
  const [consentError, setConsentError] = useState(false)
  const [busy, setBusy] = useState(false)
  const [err, setErr] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()
    setErr('')
    if (mode === 'register' && !consentTier1) {
      setConsentError(true)
      setErr('Bạn cần xác nhận đồng ý lưu trữ thông tin cá nhân bắt buộc (Mức 1 theo NĐ 13/2023/NĐ-CP) trước khi đăng ký.')
      return
    }
    setBusy(true)
    try {
      const res = mode === 'login'
        ? await api.authLogin({ email: email.trim(), password, rememberMe })
        : await api.authRegister({
            companyName: companyName.trim(),
            email: email.trim(),
            password,
            fullName: fullName.trim() || companyName.trim(),
            phone: phone.trim() || null,
            consentProfileAndLogin: consentTier1,
            consentPreferencesAndAiHistory: consentTier2,
            policyVersion: VINACORE_CONSENT_POLICY_VERSION
          })
      if (res?.user) {
        onSuccess(res.user)
      } else {
        const me = await api.authMe()
        if (me?.authenticated && me.user) onSuccess(me.user)
        else throw new Error('Không thể khởi tạo phiên đăng nhập.')
      }
    } catch (ex) {
      setErr(ex.message || 'Đăng nhập thất bại.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="login-shell">
      <div className="login-card">
        <div className="login-brand">
          <div className="login-brand-mark">HTC</div>
          <div>
            <h1 className="login-title">Hyundai Thành Công · DMS Pro</h1>
            <div className="muted">Hệ thống Quản trị Phân phối Ô tô &amp; Mạng lưới Đại lý</div>
          </div>
        </div>

        <div className="tabs" style={{ width: '100%', marginBottom: 18 }}>
          <button
            type="button"
            className={`tab-btn ${mode === 'login' ? 'active' : ''}`}
            style={{ flex: 1 }}
            onClick={() => { setMode('login'); setErr('') }}
          >
            Đăng nhập Hệ thống
          </button>
          <button
            type="button"
            className={`tab-btn ${mode === 'register' ? 'active' : ''}`}
            style={{ flex: 1 }}
            onClick={() => { setMode('register'); setErr('') }}
          >
            Đăng ký Doanh nghiệp
          </button>
        </div>

        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

        <form onSubmit={handleSubmit} className="login-form">
          {mode === 'register' && (
            <>
              <div>
                <label htmlFor="login-company">Tên doanh nghiệp / Đại lý *</label>
                <input
                  id="login-company"
                  required
                  placeholder="VD: Hyundai Bắc Việt 3S"
                  value={companyName}
                  onChange={e => setCompanyName(e.target.value)}
                />
              </div>
              <div className="vc-grid-2" style={{ gap: 10 }}>
                <div>
                  <label htmlFor="login-fullname">Họ và tên người đại diện</label>
                  <input
                    id="login-fullname"
                    placeholder="Nguyễn Văn A"
                    value={fullName}
                    onChange={e => setFullName(e.target.value)}
                  />
                </div>
                <div>
                  <label htmlFor="login-phone">Số điện thoại công việc</label>
                  <input
                    id="login-phone"
                    type="tel"
                    placeholder="0901234567"
                    value={phone}
                    onChange={e => setPhone(e.target.value)}
                  />
                </div>
              </div>
            </>
          )}

          <div>
            <label htmlFor="login-email">Email đăng nhập *</label>
            <input
              id="login-email"
              type="email"
              required
              autoComplete="username"
              placeholder="admin@minidms.com"
              value={email}
              onChange={e => setEmail(e.target.value)}
            />
          </div>

          <div>
            <label htmlFor="login-password">Mật khẩu *</label>
            <input
              id="login-password"
              type="password"
              required
              autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
              placeholder="••••••••"
              value={password}
              onChange={e => setPassword(e.target.value)}
            />
          </div>

          {mode === 'login' ? (
            <label className="login-remember">
              <input
                type="checkbox"
                checked={rememberMe}
                onChange={e => setRememberMe(e.target.checked)}
              />
              <span>Duy trì phiên đăng nhập</span>
            </label>
          ) : (
            <VinaConsentCheckbox
              consentProfileAndLogin={consentTier1}
              consentPreferencesAndAiHistory={consentTier2}
              onChangeTier1={(v) => {
                setConsentTier1(v)
                if (v) setConsentError(false)
              }}
              onChangeTier2={setConsentTier2}
              showError={consentError}
              policyVersion={VINACORE_CONSENT_POLICY_VERSION}
              disabled={busy}
            />
          )}

          <button
            type="submit"
            className="btn login-submit"
            disabled={busy || (mode === 'register' && !consentTier1)}
          >
            <Icon name="shield" size={16} />
            <span>{busy ? 'Đang xác thực...' : (mode === 'login' ? 'Đăng nhập vào DMS Pro' : 'Tạo doanh nghiệp & Bắt đầu')}</span>
          </button>
        </form>

        <div className="login-foot">
          <div className="muted">Quản trị tập trung: Đơn hàng SOR · Ghép VIN · Hợp đồng · Bảo lãnh NH · LXX · HĐĐT</div>
        </div>
      </div>
    </div>
  )
}
