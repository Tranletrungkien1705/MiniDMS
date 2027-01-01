import React from 'react'
import { SuitePendingStage, useSuiteChrome, useSuiteMotionPolicy } from './suiteMotion.jsx'
import './dmsMotion.css'

export function DmsChrome({ children }) {
  const ref = useSuiteChrome()
  const policy = useSuiteMotionPolicy()
  return <div ref={ref} className="vsky-shell dms-shell" data-suite-motion-root="" data-dms-motion={(policy & 2) ? 'on' : 'off'}>{children}</div>
}
export function DmsPending({ full = false, compact = false, height, scene = 'data', label }) {
  return <SuitePendingStage full={full} compact={compact} scene={scene} label={label} brand={full ? 'VinaCore DMS Pro' : undefined} className="dms-pending" style={Number.isFinite(height) ? {'--dms-slot-height': height + 'px'} : undefined} />
}
