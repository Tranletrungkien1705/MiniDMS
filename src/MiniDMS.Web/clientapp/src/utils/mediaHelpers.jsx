import React, { useState } from 'react'

export const MEDIA_URL_SPLIT_RE = /(?:\r?\n|;\s*(?=https?:|data:|\/)|(?<!base64),\s*(?=https?:|data:|\/))/i

export function splitMediaUrls(raw) {
  return String(raw || '')
    .split(MEDIA_URL_SPLIT_RE)
    .map(s => s.trim())
    .filter(Boolean)
}

export function classifyMediaUrl(url) {
  const u = String(url || '').trim()
  if (/^data:video\//i.test(u) || /\.(mp4|webm|ogg|mov)(?:[?#].*)?$/i.test(u)) return 'video'
  if (/^data:application\/pdf/i.test(u) || /\.pdf(?:[?#].*)?$/i.test(u)) return 'pdf'
  return 'image'
}

export function buildVehicleSvgDataUrl(code = 'VINACORE', sub = '') {
  const safeCode = String(code || 'XE').slice(0, 18).replace(/[<>&"']/g, '')
  const safeSub = String(sub || 'DMS').slice(0, 18).replace(/[<>&"']/g, '')
  const svg =
    `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 160 96">` +
    `<rect width="160" height="96" rx="10" fill="#f1f5f9"/>` +
    `<path d="M22 64 L36 40 Q46 28 66 28 L104 28 Q122 28 134 44 L142 64 Z" fill="#00703c"/>` +
    `<path d="M48 34 L108 34 L120 48 L40 48 Z" fill="#dbeafe"/>` +
    `<rect x="18" y="60" width="124" height="10" rx="4" fill="#005a30"/>` +
    `<circle cx="44" cy="72" r="10" fill="#0f172a"/><circle cx="44" cy="72" r="4" fill="#cbd5e1"/>` +
    `<circle cx="116" cy="72" r="10" fill="#0f172a"/><circle cx="116" cy="72" r="4" fill="#cbd5e1"/>` +
    `<text x="80" y="16" text-anchor="middle" font-family="Arial,sans-serif" font-size="10" font-weight="700" fill="#0f172a">${safeCode}</text>` +
    `<text x="80" y="90" text-anchor="middle" font-family="Arial,sans-serif" font-size="8.5" fill="#475569">${safeSub}</text>` +
    `</svg>`
  return `data:image/svg+xml;utf8,${encodeURIComponent(svg)}`
}

export function readFileAsDataUrl(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader()
    reader.onload = () => resolve(String(reader.result || ''))
    reader.onerror = () => reject(new Error('Không đọc được tệp đã chọn.'))
    reader.readAsDataURL(file)
  })
}

export function InlineMediaPreview({ value, fallbackCode = 'XE', fallbackSub = '', compact = false }) {
  const items = splitMediaUrls(value)
  const fallback = buildVehicleSvgDataUrl(fallbackCode, fallbackSub)
  const list = items.length > 0 ? items : [fallback]

  return (
    <div style={{ display: 'flex', flexWrap: 'wrap', gap: 8, alignItems: 'center' }}>
      {list.map((url, idx) => {
        const kind = classifyMediaUrl(url)
        if (kind === 'video') {
          return (
            <video
              key={`${idx}-vid`}
              src={url}
              controls
              preload="metadata"
              style={{
                width: compact ? 140 : 240,
                maxHeight: compact ? 84 : 150,
                borderRadius: 8,
                border: '1px solid #cbd5e1',
                background: '#0f172a',
              }}
            />
          )
        }
        if (kind === 'pdf') {
          return (
            <a
              key={`${idx}-pdf`}
              href={url}
              target="_blank"
              rel="noopener noreferrer"
              className="btn ghost xs"
              style={{ borderColor: '#fca5a5', color: '#b91c1c', background: '#fef2f2' }}
            >
              PDF #{idx + 1} ↗
            </a>
          )
        }
        return (
          <img
            key={`${idx}-img`}
            src={url || fallback}
            alt={fallbackCode}
            style={{
              width: compact ? 52 : 84,
              height: compact ? 36 : 56,
              objectFit: 'cover',
              borderRadius: 6,
              border: '1px solid #cbd5e1',
              background: '#f8fafc',
              display: 'block',
            }}
            onError={(e) => {
              if (e.currentTarget.src !== fallback) {
                e.currentTarget.onerror = null
                e.currentTarget.src = fallback
              }
            }}
          />
        )
      })}
    </div>
  )
}

export function InlineMediaPicker({ label = 'Ảnh / Video / PDF (URL hoặc Tải tệp)', value = '', onChange, fallbackCode = 'XE' }) {
  const [urlInput, setUrlInput] = useState('')
  const [err, setErr] = useState('')
  const currentList = splitMediaUrls(value)

  const appendMedia = (entry) => {
    const clean = String(entry || '').trim()
    if (!clean) return
    const next = currentList.includes(clean) ? currentList : [...currentList, clean]
    onChange?.(next.join('\n'))
  }

  const handleFile = async (e) => {
    const file = e.target.files?.[0]
    e.target.value = ''
    if (!file) return
    setErr('')
    if (file.size > 15 * 1024 * 1024) {
      setErr('Tệp vượt quá 15MB.')
      return
    }
    try {
      const dataUrl = await readFileAsDataUrl(file)
      appendMedia(dataUrl)
    } catch (ex) {
      setErr(ex.message)
    }
  }

  return (
    <div style={{ display: 'grid', gap: 8, padding: 10, border: '1px solid #e2e8f0', borderRadius: 8, background: '#f8fafc' }}>
      <label style={{ fontWeight: 600, fontSize: 12.5 }}>{label}</label>
      <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', alignItems: 'center' }}>
        <input
          type="text"
          style={{ flex: 1, minWidth: 200 }}
          value={urlInput}
          onChange={(e) => setUrlInput(e.target.value)}
          placeholder="Dán URL https://..., /api/... hoặc data:image|video|pdf..."
        />
        <button
          type="button"
          className="btn ghost xs"
          onClick={() => {
            if (!urlInput.trim()) return
            const parts = splitMediaUrls(urlInput)
            const next = [...currentList]
            parts.forEach(p => { if (!next.includes(p)) next.push(p) })
            onChange?.(next.join('\n'))
            setUrlInput('')
          }}
        >
          + Thêm URL
        </button>
        <label className="btn xs" style={{ cursor: 'pointer', margin: 0 }}>
          Chọn tệp (Ảnh / Video / PDF)
          <input
            type="file"
            accept="image/*,video/*,application/pdf"
            style={{ display: 'none' }}
            onChange={handleFile}
          />
        </label>
        {currentList.length > 0 && (
          <button type="button" className="btn danger xs" onClick={() => onChange?.('')}>
            Xóa media
          </button>
        )}
      </div>
      {err && <div style={{ color: '#b91c1c', fontSize: 12 }}>{err}</div>}
      <InlineMediaPreview value={value} fallbackCode={fallbackCode} />
    </div>
  )
}
