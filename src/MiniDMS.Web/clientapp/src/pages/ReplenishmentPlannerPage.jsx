import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  AlertTriangle,
  CheckCircle2,
  ClipboardList,
  History,
  PackagePlus,
  Plus,
  RefreshCw,
  Settings2,
  ShoppingCart,
} from 'lucide-react'
import { apiFetch, exportTableFile, fmtDateTime, fmtMoney, fmtNum } from '../api'
import {
  VinaAuditDiffDrawer,
  VinaEmptyState,
  VinaFloatingBulkBar,
  VinaKpiStrip,
  VinaListToolbar,
  useVinaPageExport,
} from '../vinacore-ui'

const ABC_BADGE = {
  A: { bg: '#fef2f2', fg: '#b91c1c', bd: '#fecaca', label: 'Nhóm A (Chủ lực)' },
  B: { bg: '#fffbeb', fg: '#b45309', bd: '#fde68a', label: 'Nhóm B (Trung bình)' },
  C: { bg: '#f0f9ff', fg: '#0369a1', bd: '#bae6fd', label: 'Nhóm C (Phụ)' },
}

const PO_STATUS_META = {
  Draft: { label: 'Đơn nháp (Draft)', bg: '#fffbeb', fg: '#b45309', bd: '#fde68a' },
  Confirmed: { label: 'Đã duyệt đặt hàng', bg: '#ecfdf5', fg: '#047857', bd: '#a7f3d0' },
  Cancelled: { label: 'Đã hủy', bg: '#fef2f2', fg: '#b91c1c', bd: '#fecaca' },
}

const POLICY_AUDIT_LABELS = {
  minQty: 'Mức tồn tối thiểu (Min / ROP)',
  maxQty: 'Mức tồn tối đa (Max)',
  safetyStock: 'Tồn an toàn (Safety Stock)',
  leadTimeDays: 'Thời gian giao hàng (Ngày)',
  dailyDemandAvg: 'Nhu cầu bình quân / ngày',
  preferredSupplierId: 'Mã NCC ưu tiên',
  preferredSupplierName: 'Tên NCC ưu tiên',
  abcClass: 'Phân loại ABC',
  onHandQty: 'Tồn thực tế (OnHand)',
  onOrderQty: 'Đang đặt mua (OnOrder)',
  reservedQty: 'Đã giữ chỗ (Reserved)',
  unitCost: 'Đơn giá vốn (VNĐ)',
  poCode: 'Mã Đơn mua nháp',
  isActive: 'Đang kích hoạt',
}

const EMPTY_RULE_FORM = {
  id: null,
  skuCode: '',
  skuName: '',
  warehouseId: 'KHO-HN-01',
  warehouseName: 'Kho Trung tâm Hà Nội',
  onHandQty: 0,
  onOrderQty: 0,
  reservedQty: 0,
  minQty: 15,
  maxQty: 60,
  safetyStock: 8,
  leadTimeDays: 5,
  dailyDemandAvg: 2,
  unitCost: 250000,
  preferredSupplierId: 'SUP-HTMV',
  preferredSupplierName: 'HTMV Spare Parts Logistics',
  abcClass: 'A',
  isActive: true,
}

function DaysOfSupplyGauge({ days, leadTime, isBelowRop }) {
  const safeDays = Number(days || 0)
  const safeLead = Math.max(1, Number(leadTime || 1))
  const maxScale = Math.max(safeLead * 3, 21)
  const pct = Math.max(4, Math.min(100, Math.round((safeDays / maxScale) * 100)))
  const leadMarkPct = Math.min(95, Math.round((safeLead / maxScale) * 100))
  const isDanger = safeDays < safeLead
  const isWarn = !isDanger && (safeDays < safeLead * 1.5 || isBelowRop)
  const barColor = isDanger ? '#dc2626' : isWarn ? '#d97706' : '#059669'
  const textColor = isDanger ? '#b91c1c' : isWarn ? '#b45309' : '#047857'

  return (
    <div style={{ minWidth: 132 }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 11.5, marginBottom: 4 }}>
        <strong className="mono" style={{ color: textColor }}>{safeDays.toLocaleString('vi-VN')} ngày</strong>
        <span style={{ color: '#64748b' }}>LT {safeLead}d</span>
      </div>
      <div style={{ position: 'relative', height: 8, borderRadius: 999, background: '#e2e8f0', overflow: 'hidden' }}>
        <div style={{ width: `${pct}%`, height: '100%', background: barColor, borderRadius: 999, transition: 'width 200ms ease' }} />
        <div
          title={`Ngưỡng Lead Time: ${safeLead} ngày`}
          style={{
            position: 'absolute',
            left: `${leadMarkPct}%`,
            top: 0,
            bottom: 0,
            width: 2,
            background: '#0f172a',
            opacity: 0.45,
          }}
        />
      </div>
    </div>
  )
}

function ReorderRulesModal({ open, form, setForm, busy, onClose, onSave }) {
  if (!open) return null
  const isEdit = Boolean(form.id)

  return (
    <div
      style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.48)', display: 'grid', placeItems: 'center', zIndex: 1200, padding: 12 }}
      onClick={onClose}
    >
      <form
        className="card"
        onSubmit={onSave}
        onClick={(e) => e.stopPropagation()}
        style={{ width: '100%', maxWidth: 'min(700px, calc(100vw - 24px))', maxHeight: '90dvh', overflowY: 'auto', padding: 20, margin: 0 }}
      >
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 10, marginBottom: 14 }}>
          <div>
            <h3 style={{ margin: 0, fontSize: 17, fontWeight: 800 }}>
              {isEdit ? `Cập nhật Quy tắc Đặt hàng lại · ${form.skuCode}` : 'Thêm mới Quy tắc Điểm đặt lại (ROP)'}
            </h3>
            <div style={{ fontSize: 12.5, color: '#64748b', marginTop: 2 }}>
              Thiết lập ngưỡng Min/Max, Tồn an toàn (Safety Stock), Lead Time và Nhà cung cấp ưu tiên
            </div>
          </div>
          <button type="button" className="btn ghost xs" onClick={onClose}>Đóng</button>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: 10 }}>
          <div>
            <label>Mã SKU *</label>
            <input
              required
              disabled={isEdit}
              value={form.skuCode}
              onChange={(e) => setForm({ ...form, skuCode: e.target.value.toUpperCase() })}
              placeholder="VD: PT-LOC-DAU-001"
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tên hàng hóa / Phụ tùng *</label>
            <input
              required
              value={form.skuName}
              onChange={(e) => setForm({ ...form, skuName: e.target.value })}
              placeholder="VD: Lọc dầu động cơ chính hãng"
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Mã kho *</label>
            <input
              required
              disabled={isEdit}
              value={form.warehouseId}
              onChange={(e) => setForm({ ...form, warehouseId: e.target.value.toUpperCase() })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tên kho</label>
            <input
              value={form.warehouseName}
              onChange={(e) => setForm({ ...form, warehouseName: e.target.value })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tồn thực tế (OnHand)</label>
            <input
              type="number"
              min="0"
              step="1"
              value={form.onHandQty}
              onChange={(e) => setForm({ ...form, onHandQty: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Đang đặt mua (OnOrder)</label>
            <input
              type="number"
              min="0"
              step="1"
              value={form.onOrderQty}
              onChange={(e) => setForm({ ...form, onOrderQty: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Đã giữ chỗ (Reserved)</label>
            <input
              type="number"
              min="0"
              step="1"
              value={form.reservedQty}
              onChange={(e) => setForm({ ...form, reservedQty: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Điểm đặt lại (Min / ROP) *</label>
            <input
              type="number"
              min="0"
              step="1"
              required
              value={form.minQty}
              onChange={(e) => setForm({ ...form, minQty: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Mức tồn tối đa (Max) *</label>
            <input
              type="number"
              min="0"
              step="1"
              required
              value={form.maxQty}
              onChange={(e) => setForm({ ...form, maxQty: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tồn an toàn (Safety Stock)</label>
            <input
              type="number"
              min="0"
              step="1"
              value={form.safetyStock}
              onChange={(e) => setForm({ ...form, safetyStock: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Lead Time (Ngày)</label>
            <input
              type="number"
              min="1"
              step="1"
              value={form.leadTimeDays}
              onChange={(e) => setForm({ ...form, leadTimeDays: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tiêu thụ TB / ngày</label>
            <input
              type="number"
              min="0.1"
              step="0.1"
              value={form.dailyDemandAvg}
              onChange={(e) => setForm({ ...form, dailyDemandAvg: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Đơn giá vốn (VNĐ)</label>
            <input
              type="number"
              min="0"
              step="1000"
              value={form.unitCost}
              onChange={(e) => setForm({ ...form, unitCost: Number(e.target.value) })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Mã NCC ưu tiên *</label>
            <input
              required
              value={form.preferredSupplierId}
              onChange={(e) => setForm({ ...form, preferredSupplierId: e.target.value.toUpperCase() })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Tên Nhà cung cấp ưu tiên</label>
            <input
              value={form.preferredSupplierName}
              onChange={(e) => setForm({ ...form, preferredSupplierName: e.target.value })}
              style={{ fontSize: 15 }}
            />
          </div>
          <div>
            <label>Phân loại ABC</label>
            <select value={form.abcClass} onChange={(e) => setForm({ ...form, abcClass: e.target.value })} style={{ fontSize: 15 }}>
              <option value="A">Nhóm A (Giá trị cao)</option>
              <option value="B">Nhóm B (Trung bình)</option>
              <option value="C">Nhóm C (Tiêu hao thấp)</option>
            </select>
          </div>
        </div>

        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 16 }}>
          <button type="button" className="btn ghost sm" onClick={onClose}>Hủy</button>
          <button type="submit" className="btn sm" disabled={busy}>
            {busy ? 'Đang lưu...' : (isEdit ? 'Lưu thay đổi' : 'Tạo quy tắc ROP')}
          </button>
        </div>
      </form>
    </div>
  )
}

export default function ReplenishmentPlannerPage() {
  const [tab, setTab] = useState('suggestions')
  const [items, setItems] = useState([])
  const [draftOrders, setDraftOrders] = useState([])
  const [warehouses, setWarehouses] = useState([])
  const [suppliers, setSuppliers] = useState([])
  const [summary, setSummary] = useState({
    totalPolicies: 0,
    belowRopCount: 0,
    criticalCount: 0,
    suggestedTotalQty: 0,
    suggestedTotalValue: 0,
    draftPoCount: 0,
  })
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [flash, setFlash] = useState(null)

  // Filters
  const [q, setQ] = useState('')
  const [includeAll, setIncludeAll] = useState(false)
  const [warehouseFilter, setWarehouseFilter] = useState('')
  const [abcFilter, setAbcFilter] = useState('ALL')
  const [supplierFilter, setSupplierFilter] = useState('')

  // Editable order qty & selection
  const [orderQtyMap, setOrderQtyMap] = useState({})
  const [selectedIds, setSelectedIds] = useState([])

  // Modal & Audit Drawer
  const [ruleModalOpen, setRuleModalOpen] = useState(false)
  const [ruleForm, setRuleForm] = useState(EMPTY_RULE_FORM)
  const [auditState, setAuditState] = useState({ open: false, title: '', subtitle: '', entries: [] })

  const notify = useCallback((ok, text) => {
    setFlash({ ok, text })
    if (ok) {
      setTimeout(() => setFlash((cur) => (cur?.text === text ? null : cur)), 5000)
    }
  }, [])

  const loadData = useCallback(async () => {
    setLoading(true)
    try {
      const sp = new URLSearchParams()
      if (includeAll) sp.set('includeAll', 'true')
      if (warehouseFilter) sp.set('warehouseId', warehouseFilter)
      if (abcFilter && abcFilter !== 'ALL') sp.set('abcClass', abcFilter)
      if (supplierFilter) sp.set('supplierId', supplierFilter)
      if (q.trim()) sp.set('q', q.trim())

      const res = await apiFetch(`/replenishment/suggestions${sp.toString() ? `?${sp}` : ''}`)
      const list = res?.items || []
      setItems(list)
      if (res?.summary) setSummary(res.summary)
      setDraftOrders(res?.draftOrders || [])
      setWarehouses(res?.warehouses || [])
      setSuppliers(res?.suppliers || [])

      setOrderQtyMap((prev) => {
        const next = { ...prev }
        for (const row of list) {
          if (next[row.id] === undefined) {
            next[row.id] = row.suggestedOrderQty > 0 ? row.suggestedOrderQty : Math.max(1, row.maxQty - row.netAvailableQty)
          }
        }
        return next
      })
      setSelectedIds((prev) => prev.filter((id) => list.some((r) => r.id === id)))
    } catch (e) {
      notify(false, e?.message || 'Không tải được dữ liệu hoạch định đặt hàng lại.')
    } finally {
      setLoading(false)
    }
  }, [includeAll, warehouseFilter, abcFilter, supplierFilter, q, notify])

  useEffect(() => {
    loadData()
  }, [loadData])

  const exportRows = useCallback(async (fmt) => {
    if (tab === 'pos') {
      await exportTableFile(fmt, {
        title: 'Danh sách Đơn mua nháp Tự động (Draft PO) — MiniDMS',
        sheetName: 'DraftPO',
        fileName: `MiniDMS_DraftPO.${fmt}`,
        columns: ['Mã PO', 'Nhà cung cấp', 'Kho nhận', 'Số SKU', 'Tổng SL', 'Giá trị dự kiến', 'Trạng thái', 'Ngày tạo'],
        rows: draftOrders.map((o) => [
          o.poCode,
          o.preferredSupplierName,
          o.warehouseName,
          o.totalSkus,
          o.totalQty,
          o.estimatedAmount,
          PO_STATUS_META[o.status]?.label || o.status,
          fmtDateTime(o.createdAtUtc),
        ]),
      })
      return
    }

    await exportTableFile(fmt, {
      title: 'Đề xuất Đặt hàng lại Tự động (ROP) — MiniDMS',
      sheetName: 'ReplenishmentROP',
      fileName: `MiniDMS_ReplenishmentROP.${fmt}`,
      columns: ['Mã SKU', 'Tên hàng hóa', 'Kho', 'Nhóm ABC', 'Tồn kho', 'Đang đặt', 'Giữ chỗ', 'Khả dụng ròng', 'Min/Max', 'Số ngày tồn', 'SL đề xuất', 'Nhà cung cấp'],
      rows: items.map((r) => [
        r.skuCode,
        r.skuName,
        r.warehouseName,
        r.abcClass,
        r.onHandQty,
        r.onOrderQty,
        r.reservedQty,
        r.netAvailableQty,
        `${r.minQty}/${r.maxQty}`,
        r.daysOfSupply,
        orderQtyMap[r.id] ?? r.suggestedOrderQty,
        r.preferredSupplierName,
      ]),
    })
  }, [tab, items, draftOrders, orderQtyMap])

  useVinaPageExport({
    title: 'Đặt hàng lại Tự động (ROP) — MiniDMS',
    onExportExcel: () => exportRows('xlsx'),
    onExportPdf: () => exportRows('pdf'),
  }, [exportRows])

  const belowRopSelectableIds = useMemo(
    () => items.filter((r) => (orderQtyMap[r.id] ?? r.suggestedOrderQty) > 0).map((r) => r.id),
    [items, orderQtyMap]
  )

  const toggleSelect = (id) => {
    setSelectedIds((prev) => (prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]))
  }

  const toggleSelectAll = () => {
    if (selectedIds.length === belowRopSelectableIds.length && belowRopSelectableIds.length > 0) {
      setSelectedIds([])
    } else {
      setSelectedIds(belowRopSelectableIds)
    }
  }

  const handleGeneratePo = async () => {
    const targetIds = selectedIds.length > 0
      ? selectedIds
      : items.filter((r) => r.isBelowRop).map((r) => r.id)

    if (targetIds.length === 0) {
      notify(false, 'Vui lòng chọn ít nhất 1 SKU dưới ngưỡng ROP để tạo đơn mua nháp.')
      return
    }

    setBusy(true)
    try {
      const quantities = {}
      for (const id of targetIds) {
        const val = Number(orderQtyMap[id] || 0)
        if (val > 0) quantities[id] = val
      }
      const res = await apiFetch('/replenishment/generate-po', {
        method: 'POST',
        body: { suggestionIds: targetIds, quantities },
      })
      notify(true, `Đã gom nhóm theo Nhà cung cấp và tạo ${res.createdCount} đơn mua nháp (${fmtNum(res.totalQty)} đơn vị, ${fmtMoney(res.totalEstimatedAmount)}).`)
      setSelectedIds([])
      setTab('pos')
      await loadData()
    } catch (e) {
      notify(false, e?.message || 'Tạo đơn mua nháp thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const openRuleModal = (row = null) => {
    if (!row) {
      setRuleForm({ ...EMPTY_RULE_FORM })
    } else {
      setRuleForm({
        id: row.id,
        skuCode: row.skuCode,
        skuName: row.skuName,
        warehouseId: row.warehouseId,
        warehouseName: row.warehouseName,
        onHandQty: row.onHandQty,
        onOrderQty: row.onOrderQty,
        reservedQty: row.reservedQty,
        minQty: row.minQty,
        maxQty: row.maxQty,
        safetyStock: row.safetyStock,
        leadTimeDays: row.leadTimeDays,
        dailyDemandAvg: row.dailyDemandAvg,
        unitCost: row.unitCost,
        preferredSupplierId: row.preferredSupplierId,
        preferredSupplierName: row.preferredSupplierName,
        abcClass: row.abcClass || 'B',
        isActive: row.isActive !== false,
      })
    }
    setRuleModalOpen(true)
  }

  const saveRule = async (e) => {
    e.preventDefault()
    setBusy(true)
    try {
      if (ruleForm.id) {
        await apiFetch(`/reorder-points/${ruleForm.id}`, { method: 'PUT', body: ruleForm })
        notify(true, `Đã cập nhật quy tắc đặt hàng lại cho ${ruleForm.skuCode}.`)
      } else {
        await apiFetch('/reorder-points', { method: 'POST', body: ruleForm })
        notify(true, `Đã thêm quy tắc điểm đặt lại cho ${ruleForm.skuCode}.`)
      }
      setRuleModalOpen(false)
      await loadData()
    } catch (err) {
      notify(false, err?.message || 'Lưu quy tắc thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const openPolicyAudit = async (row) => {
    try {
      const res = await apiFetch(`/replenishment/audit/${row.id}`)
      setAuditState({
        open: true,
        title: `Lịch sử thay đổi · ${res.skuCode}`,
        subtitle: res.skuName,
        entries: res.entries || [],
      })
    } catch (e) {
      notify(false, e?.message || 'Không tải được nhật ký thay đổi.')
    }
  }

  const updatePoStatus = async (po, status) => {
    setBusy(true)
    try {
      await apiFetch(`/replenishment/draft-pos/${po.id}/status`, { method: 'POST', body: { status } })
      notify(true, `Đã chuyển đơn ${po.poCode} sang trạng thái ${PO_STATUS_META[status]?.label || status}.`)
      await loadData()
    } catch (e) {
      notify(false, e?.message || 'Cập nhật trạng thái đơn mua nháp thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const kpiItems = useMemo(() => [
    {
      key: 'below-rop',
      label: 'SKU dưới điểm đặt lại (ROP)',
      value: summary.belowRopCount ?? 0,
      tone: 'warn',
      delta: `${fmtNum(summary.suggestedTotalQty ?? 0)} đv cần nhập`,
      deltaType: 'neutral',
      subtext: `Ước tính ${fmtMoney(summary.suggestedTotalValue ?? 0)}`,
      active: tab === 'suggestions' && !includeAll,
      onClick: () => { setTab('suggestions'); setIncludeAll(false) },
    },
    {
      key: 'critical',
      label: 'Nguy cấp (< Lead Time)',
      value: summary.criticalCount ?? 0,
      tone: 'danger',
      delta: (summary.criticalCount ?? 0) > 0 ? 'Nguy cơ đứt hàng' : 'Ổn định',
      deltaType: (summary.criticalCount ?? 0) > 0 ? 'down' : 'up',
      subtext: 'Số ngày tồn thấp hơn thời gian giao',
      active: false,
      onClick: () => { setTab('suggestions'); setIncludeAll(false) },
    },
    {
      key: 'total-policies',
      label: 'Tổng SKU định mức ROP',
      value: summary.totalPolicies ?? 0,
      tone: 'brand',
      subtext: 'Bấm để xem toàn bộ danh mục định mức',
      active: tab === 'suggestions' && includeAll,
      onClick: () => { setTab('suggestions'); setIncludeAll(true) },
    },
    {
      key: 'draft-pos',
      label: 'Đơn mua nháp (Draft PO)',
      value: summary.draftPoCount ?? 0,
      tone: 'info',
      subtext: `Tổng ${summary.totalPoCount ?? 0} PO tự động đã tạo`,
      active: tab === 'pos',
      onClick: () => setTab('pos'),
    },
  ], [summary, tab, includeAll])

  const selectedEstimatedTotal = useMemo(() => {
    return items
      .filter((r) => selectedIds.includes(r.id))
      .reduce((acc, r) => acc + (Number(orderQtyMap[r.id] ?? r.suggestedOrderQty) || 0) * (Number(r.unitCost) || 0), 0)
  }, [items, selectedIds, orderQtyMap])

  return (
    <div data-no-row-detail="true" style={{ width: '100%', maxWidth: '100%', overflowX: 'hidden' }}>
      <div style={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 12, marginBottom: 14 }}>
        <div style={{ minWidth: 0 }}>
          <h1 style={{ margin: 0, fontSize: 21, fontWeight: 800, color: '#0f172a' }}>
            Hoạch định Đặt hàng lại Tự động (Auto-Replenishment)
          </h1>
          <div style={{ fontSize: 13, color: '#64748b', marginTop: 2 }}>
            Theo dõi mức tồn khả dụng (OnHand + OnOrder - Reserved &lt; MinQty), số ngày tồn kho và gom nhóm tạo Đơn mua nháp theo Nhà cung cấp
          </div>
        </div>
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <button type="button" className={`btn sm ${tab === 'suggestions' ? '' : 'ghost'}`} onClick={() => setTab('suggestions')}>
            <PackagePlus size={15} /> Đề xuất đặt hàng ({items.length})
          </button>
          <button type="button" className={`btn sm ${tab === 'pos' ? '' : 'ghost'}`} onClick={() => setTab('pos')}>
            <ClipboardList size={15} /> Đơn mua nháp ({draftOrders.length})
          </button>
          <button type="button" className="btn ghost sm" onClick={() => openRuleModal(null)}>
            <Plus size={15} /> Thêm định mức ROP
          </button>
        </div>
      </div>

      {flash && (
        <div className={`flash ${flash.ok ? 'ok' : 'err'}`} role="status">
          <span>{flash.text}</span>
          <button type="button" className="btn xs gray" onClick={() => setFlash(null)}>Đóng</button>
        </div>
      )}

      <VinaKpiStrip items={kpiItems} loading={loading && items.length === 0} />

      {tab === 'suggestions' ? (
        <div className="card" style={{ padding: 14 }}>
          <VinaListToolbar
            searchValue={q}
            onSearchChange={setQ}
            searchPlaceholder="Tìm mã SKU, tên phụ tùng, nhà cung cấp, kho..."
            filters={[
              { key: 'below', label: 'Dưới ngưỡng ROP', count: summary.belowRopCount, active: !includeAll, onClick: () => setIncludeAll(false) },
              { key: 'all', label: 'Tất cả định mức', count: summary.totalPolicies, active: includeAll, onClick: () => setIncludeAll(true) },
              { key: 'A', label: 'Nhóm A', active: abcFilter === 'A', onClick: () => setAbcFilter(abcFilter === 'A' ? 'ALL' : 'A') },
              { key: 'B', label: 'Nhóm B', active: abcFilter === 'B', onClick: () => setAbcFilter(abcFilter === 'B' ? 'ALL' : 'B') },
              { key: 'C', label: 'Nhóm C', active: abcFilter === 'C', onClick: () => setAbcFilter(abcFilter === 'C' ? 'ALL' : 'C') },
            ]}
            primaryAction={{
              label: selectedIds.length > 0
                ? `Tạo đơn mua nháp (Draft PO · ${selectedIds.length})`
                : 'Tạo đơn mua nháp (Draft PO)',
              onClick: handleGeneratePo,
              disabled: busy,
            }}
          />

          <div className="row" style={{ marginTop: 10, marginBottom: 12, gap: 10 }}>
            <div style={{ minWidth: 180, flex: '0 1 230px' }}>
              <select value={warehouseFilter} onChange={(e) => setWarehouseFilter(e.target.value)} aria-label="Lọc theo kho">
                <option value="">Tất cả kho hàng</option>
                {warehouses.map((w) => <option key={w.id} value={w.id}>{w.name} ({w.id})</option>)}
              </select>
            </div>
            <div style={{ minWidth: 190, flex: '0 1 260px' }}>
              <select value={supplierFilter} onChange={(e) => setSupplierFilter(e.target.value)} aria-label="Lọc theo nhà cung cấp">
                <option value="">Tất cả Nhà cung cấp ưu tiên</option>
                {suppliers.map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
              </select>
            </div>
            <button type="button" className="btn ghost sm" onClick={loadData} disabled={loading}>
              <RefreshCw size={14} /> Làm mới
            </button>
          </div>

          {items.length === 0 && !loading ? (
            <VinaEmptyState
              title="Không có SKU nào dưới ngưỡng đặt hàng lại"
              description="Chuyển sang chế độ Tất cả định mức hoặc điều chỉnh bộ lọc để kiểm tra danh mục tồn kho."
              action={{ label: 'Xem tất cả định mức', onClick: () => { setIncludeAll(true); setWarehouseFilter(''); setSupplierFilter(''); setAbcFilter('ALL'); setQ('') } }}
            />
          ) : (
            <div className="table-wrap">
              <table style={{ minWidth: 980 }}>
                <thead>
                  <tr>
                    <th className="center" style={{ width: 38 }}>
                      <input
                        type="checkbox"
                        aria-label="Chọn tất cả SKU cần đặt mua"
                        checked={belowRopSelectableIds.length > 0 && selectedIds.length === belowRopSelectableIds.length}
                        onChange={toggleSelectAll}
                      />
                    </th>
                    <th>SKU &amp; Kho</th>
                    <th className="right">Tồn / Đặt / Giữ</th>
                    <th className="right">Khả dụng ròng</th>
                    <th className="right">Min / Max / An toàn</th>
                    <th>Số ngày tồn (DOS)</th>
                    <th style={{ width: 120 }}>SL đặt dự kiến</th>
                    <th>Nhà cung cấp ưu tiên</th>
                    <th className="right">Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {items.map((r) => {
                    const abc = ABC_BADGE[r.abcClass] || ABC_BADGE.B
                    const editQty = orderQtyMap[r.id] ?? r.suggestedOrderQty
                    const lineEst = (Number(editQty) || 0) * (Number(r.unitCost) || 0)
                    return (
                      <tr key={r.id}>
                        <td className="center">
                          <input
                            type="checkbox"
                            checked={selectedIds.includes(r.id)}
                            onChange={() => toggleSelect(r.id)}
                            aria-label={`Chọn ${r.skuCode}`}
                          />
                        </td>
                        <td>
                          <div style={{ display: 'flex', alignItems: 'center', gap: 6, flexWrap: 'wrap' }}>
                            <span className="mono" style={{ fontWeight: 700 }}>{r.skuCode}</span>
                            <span style={{ padding: '1px 7px', borderRadius: 999, fontSize: 10.5, fontWeight: 700, background: abc.bg, color: abc.fg, border: `1px solid ${abc.bd}` }}>
                              {r.abcClass}
                            </span>
                            {r.isCritical && (
                              <span className="badge danger" style={{ fontSize: 10.5 }}>
                                <AlertTriangle size={11} /> Nguy cấp
                              </span>
                            )}
                          </div>
                          <div style={{ fontWeight: 600, color: '#0f172a', marginTop: 2 }}>{r.skuName}</div>
                          <div className="muted">{r.warehouseName} ({r.warehouseId})</div>
                        </td>
                        <td className="right mono">
                          <div>Tồn: <b>{fmtNum(r.onHandQty)}</b></div>
                          <div className="muted">Đặt: {fmtNum(r.onOrderQty)} · Giữ: {fmtNum(r.reservedQty)}</div>
                        </td>
                        <td className="right mono">
                          <span style={{ fontWeight: 800, fontSize: 14, color: r.isBelowRop ? '#b91c1c' : '#047857' }}>
                            {fmtNum(r.netAvailableQty)}
                          </span>
                          <div>
                            <span className={`badge ${r.isBelowRop ? 'warning' : 'success'}`} style={{ marginTop: 2, fontSize: 10.5 }}>
                              {r.isBelowRop ? 'Dưới ROP' : 'An toàn'}
                            </span>
                          </div>
                        </td>
                        <td className="right mono">
                          <div><b>{fmtNum(r.minQty)}</b> / {fmtNum(r.maxQty)}</div>
                          <div className="muted">An toàn: {fmtNum(r.safetyStock)}</div>
                        </td>
                        <td>
                          <DaysOfSupplyGauge days={r.daysOfSupply} leadTime={r.leadTimeDays} isBelowRop={r.isBelowRop} />
                        </td>
                        <td>
                          <input
                            type="number"
                            min="0"
                            step="1"
                            aria-label={`Số lượng đặt mua cho ${r.skuCode}`}
                            value={editQty}
                            onChange={(e) => setOrderQtyMap((prev) => ({ ...prev, [r.id]: Number(e.target.value) }))}
                            style={{ width: 92, fontWeight: 700, textAlign: 'right' }}
                          />
                          <div className="muted mono" style={{ fontSize: 11, marginTop: 2 }}>
                            {fmtMoney(lineEst)}
                          </div>
                        </td>
                        <td>
                          <div style={{ fontWeight: 600 }}>{r.preferredSupplierName}</div>
                          <div className="muted mono">{r.preferredSupplierId} · {fmtMoney(r.unitCost)}/đv</div>
                        </td>
                        <td className="right" style={{ whiteSpace: 'nowrap' }}>
                          <div className="row" style={{ justifyContent: 'flex-end', gap: 5 }}>
                            <button type="button" className="btn ghost xs" onClick={() => openRuleModal(r)} title="Cấu hình ngưỡng Min/Max">
                              <Settings2 size={13} /> Ngưỡng
                            </button>
                            <button type="button" className="btn ghost xs" onClick={() => openPolicyAudit(r)} title="Xem nhật ký thay đổi">
                              <History size={13} /> Lịch sử
                            </button>
                          </div>
                        </td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}
        </div>
      ) : (
        <div className="card" style={{ padding: 14 }}>
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh sách Đơn mua nháp tự động (Draft Purchase Orders)</h2>
              <div className="muted">Các SKU được tự động gom nhóm theo Nhà cung cấp ưu tiên và cập nhật tồn đang đặt (OnOrderQty)</div>
            </div>
            <button type="button" className="btn ghost sm" onClick={() => setTab('suggestions')}>
              ← Quay lại Đề xuất ROP
            </button>
          </div>

          {draftOrders.length === 0 ? (
            <VinaEmptyState
              title="Chưa có đơn mua nháp nào"
              description="Chọn các SKU dưới ngưỡng ROP ở tab Đề xuất đặt hàng và bấm Tạo đơn mua nháp (Draft PO)."
              action={{ label: 'Về tab Đề xuất đặt hàng', onClick: () => setTab('suggestions') }}
            />
          ) : (
            <div className="table-wrap">
              <table style={{ minWidth: 860 }}>
                <thead>
                  <tr>
                    <th>Mã PO</th>
                    <th>Nhà cung cấp &amp; Kho nhận</th>
                    <th>Chi tiết SKU đặt mua</th>
                    <th className="right">Tổng SL</th>
                    <th className="right">Giá trị dự kiến</th>
                    <th>Trạng thái</th>
                    <th className="right">Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {draftOrders.map((po) => {
                    const st = PO_STATUS_META[po.status] || PO_STATUS_META.Draft
                    const lines = Array.isArray(po.lines) ? po.lines : []
                    return (
                      <tr key={po.id}>
                        <td>
                          <div className="mono" style={{ fontWeight: 800 }}>{po.poCode}</div>
                          <div className="muted">{fmtDateTime(po.createdAtUtc)}</div>
                          <div className="muted">Bởi: {po.createdBy}</div>
                        </td>
                        <td>
                          <div style={{ fontWeight: 700 }}>{po.preferredSupplierName}</div>
                          <div className="muted mono">{po.preferredSupplierId}</div>
                          <div className="muted">{po.warehouseName}</div>
                        </td>
                        <td>
                          <div style={{ display: 'flex', flexDirection: 'column', gap: 3 }}>
                            {lines.map((ln, i) => (
                              <div key={i} style={{ fontSize: 12 }}>
                                <span className="mono" style={{ fontWeight: 700 }}>{ln.skuCode}</span> · {ln.skuName} — <b>{fmtNum(ln.orderQty)} đv</b>
                              </div>
                            ))}
                          </div>
                        </td>
                        <td className="right mono"><b>{fmtNum(po.totalQty)}</b></td>
                        <td className="right mono"><b>{fmtMoney(po.estimatedAmount)}</b></td>
                        <td>
                          <span style={{ display: 'inline-block', padding: '3px 9px', borderRadius: 999, fontSize: 11.5, fontWeight: 700, background: st.bg, color: st.fg, border: `1px solid ${st.bd}`, whiteSpace: 'nowrap' }}>
                            {st.label}
                          </span>
                        </td>
                        <td className="right" style={{ whiteSpace: 'nowrap' }}>
                          {po.status === 'Draft' ? (
                            <div className="row" style={{ justifyContent: 'flex-end', gap: 6 }}>
                              <button type="button" className="btn success xs" disabled={busy} onClick={() => updatePoStatus(po, 'Confirmed')}>
                                <CheckCircle2 size={13} /> Duyệt đặt
                              </button>
                              <button type="button" className="btn ghost xs" disabled={busy} onClick={() => updatePoStatus(po, 'Cancelled')}>
                                Hủy
                              </button>
                            </div>
                          ) : (
                            <span className="muted">—</span>
                          )}
                        </td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      <VinaFloatingBulkBar
        selectedCount={selectedIds.length}
        itemLabel={`SKU · Ước tính ${fmtMoney(selectedEstimatedTotal)}`}
        onClear={() => setSelectedIds([])}
        actions={[
          {
            key: 'create-po',
            label: `Tạo đơn mua nháp (Draft PO)`,
            tone: 'primary',
            icon: <ShoppingCart size={14} />,
            disabled: busy,
            onClick: handleGeneratePo,
          },
        ]}
      />

      <ReorderRulesModal
        open={ruleModalOpen}
        form={ruleForm}
        setForm={setRuleForm}
        busy={busy}
        onClose={() => setRuleModalOpen(false)}
        onSave={saveRule}
      />

      <VinaAuditDiffDrawer
        open={auditState.open}
        onClose={() => setAuditState((s) => ({ ...s, open: false }))}
        title={auditState.title}
        subtitle={auditState.subtitle}
        entries={auditState.entries}
        fieldLabels={POLICY_AUDIT_LABELS}
      />
    </div>
  )
}
