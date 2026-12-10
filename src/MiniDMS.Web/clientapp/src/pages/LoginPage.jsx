import React, { useState } from 'react'
import { api } from '../api'
import { Flash } from '../components/UiKit'
import { Icon } from '../components/EnterprisePrimitives'

/**
 * Màn hình Đăng nhập tập trung qua MiniSSO (OAuth2/OIDC + PKCE) — 0 checkbox NĐ 13 trên màn Login.
 */
export default function LoginPage({ session, ssoError, onClearSsoError, onStartSsoLogin, onSuccess }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [rememberMe, setRememberMe] = useState(true)
  const [showPw, setShowPw] = useState(false)
  const [busy, setBusy] = useState(false)
  const [err, setErr] = useState('')

  const ssoRegisterUrl = session?.ssoRegisterUrl || 'https://minisso.onrender.com/register'
  const ssoPortalUrl = session?.ssoPortalUrl || 'https://minisso.onrender.com/portal'

  const handleLocalLogin = async (e) => {
    e.preventDefault()
    setErr('')
    setBusy(true)
    try {
      const res = await api.authLogin({ email: email.trim(), password, rememberMe })
      if (res?.user) {
        onSuccess({ ...res.user, authSource: 'local' })
      } else {
        const me = await api.authMe()
        if (me?.authenticated && me.user) onSuccess({ ...me.user, authSource: 'local' })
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
      <div className="login-card" style={{ width: 'min(500px, 100%)' }}>
        <div className="login-brand">
          <div className="login-brand-mark">HTC</div>
          <div>
            <h1 className="login-title">Hyundai Thành Công · DMS Pro</h1>
            <div className="muted">Hệ thống Quản trị Phân phối Ô tô &amp; Mạng lưới Đại lý</div>
          </div>
        </div>

        {(ssoError || err) && (
          <Flash
            msg={{ ok: false, text: ssoError || err }}
            onClose={() => { setErr(''); onClearSsoError?.() }}
          />
        )}

        <p className="muted" style={{ margin: '0 0 18px', lineHeight: 1.55, fontSize: 13 }}>
          Hệ thống sử dụng <strong>MiniSSO Tập trung</strong> (đăng nhập một lần qua MiniSSO) để quản lý Tài khoản &amp; Tổ chức dùng chung cho toàn bộ hệ sinh thái VinaCore.
        </p>

        <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
          <button
            type="button"
            className="btn login-submit"
            onClick={onStartSsoLogin}
          >
            <Icon name="shield" size={16} />
            <span>Đăng nhập tập trung qua MiniSSO</span>
          </button>
          <a
            href={ssoRegisterUrl}
            className="btn ghost"
            style={{ width: '100%', textDecoration: 'none', justifyContent: 'center' }}
          >
            Đăng ký tài khoản mới (Lần đầu)
          </a>
        </div>

        <details style={{ marginTop: 16, borderTop: '1px solid var(--border)', paddingTop: 12 }}>
          <summary className="muted" style={{ cursor: 'pointer', fontSize: 12.5, fontWeight: 600 }}>
            Đăng nhập bằng tài khoản nội bộ (Local / Dự phòng)
          </summary>
          <form onSubmit={handleLocalLogin} className="login-form" style={{ marginTop: 12 }}>
            <div>
              <label htmlFor="login-email">Email đăng nhập *</label>
              <input
                id="login-email"
                type="email"
                required
                autoComplete="username"
                placeholder="ten@congty.vn"
                value={email}
                onChange={e => setEmail(e.target.value)}
              />
            </div>
            <div>
              <label htmlFor="login-password">Mật khẩu *</label>
              <div className="pw-wrap">
                <input
                  id="login-password"
                  type={showPw ? 'text' : 'password'}
                  required
                  autoComplete="current-password"
                  placeholder="••••••••"
                  value={password}
                  onChange={e => setPassword(e.target.value)}
                />
                <button
                  type="button"
                  className="pw-eye"
                  onClick={() => setShowPw(s => !s)}
                  aria-label={showPw ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                  title={showPw ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
                >
                  {showPw ? '🙈' : '👁'}
                </button>
              </div>
            </div>
            <label className="login-remember">
              <input
                type="checkbox"
                checked={rememberMe}
                onChange={e => setRememberMe(e.target.checked)}
              />
              <span>Duy trì phiên đăng nhập</span>
            </label>
            <button type="submit" className="btn ghost" disabled={busy}>
              {busy ? 'Đang xác thực...' : 'Đăng nhập nội bộ'}
            </button>
          </form>
        </details>

        <div className="login-foot">
          <a href={ssoPortalUrl} className="muted" style={{ textDecoration: 'underline', fontSize: 12.5 }}>
            ← Quay lại Cổng 39 Ứng dụng VinaCore
          </a>
        </div>
      </div>
    </div>
  )
}
