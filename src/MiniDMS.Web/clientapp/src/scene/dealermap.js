// Bàn họp: bản đồ Việt Nam nổi, mỗi cột kính là một đại lý (cao theo số đơn, đoạn cam là đơn chờ duyệt), xe chở ô tô chạy dọc quốc lộ.
// data: [{ name, province, area, total, pending }] tối đa 8 đại lý
import {
  BufferGeometry, CanvasTexture, CatmullRomCurve3, Color, CylinderGeometry, ExtrudeGeometry, Float32BufferAttribute, Group, LatheGeometry, Mesh, MeshBasicMaterial, MeshPhysicalMaterial, MeshStandardMaterial,
  PlaneGeometry, Shape, SphereGeometry, Sprite, SpriteMaterial, SRGBColorSpace, TorusGeometry, TubeGeometry, Vector2, Vector3,
} from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';
import { RoundedBoxGeometry } from 'three/examples/jsm/geometries/RoundedBoxGeometry.js';
import { box, clamp, noise, normalsOf, paint, rnd } from './stage.js';

const FONT = '"Montserrat Variable", "Be Vietnam Pro", Arial, sans-serif';
const K = 0.62; const px = (lon) => (lon - 107.4) * 0.96 * K; const pz = (lat) => (16.1 - lat) * K; // kinh, vĩ độ sang mặt bàn
const COAST = [[102.15, 22.4], [102.5, 22.75], [103, 22.45], [103.6, 22.75], [104, 22.55], [104.4, 22.75], [104.85, 23.15], [105.35, 23.35], [105.9, 23], [106.6, 22.95], [106.75, 22.75], [106.6, 22.35], [107, 21.9], [107.5, 21.6], [108, 21.52], [107.5, 21.2], [107, 20.85], [106.7, 20.5], [106.5, 20.2], [106, 19.9], [105.85, 19.4], [105.65, 18.95], [105.95, 18.5], [106.4, 18.05], [106.5, 17.75], [107, 17.1], [107.6, 16.55], [108.15, 16.2], [108.35, 15.95], [108.85, 15.35], [109.05, 14.5], [109.25, 13.7], [109.3, 13], [109.4, 12.7], [109.2, 12.1], [109.15, 11.6], [108.7, 11.15], [108.1, 10.85], [107.4, 10.4], [107, 10.35], [106.75, 10.35], [106.65, 9.85], [106.2, 9.4], [105.7, 9.1], [105.2, 8.65], [104.75, 8.6], [104.85, 9.3], [104.95, 9.9], [104.5, 10.35], [105, 10.7], [105.35, 10.9], [105.8, 10.95], [106.15, 10.85], [105.85, 11.35], [106.1, 11.75], [106.5, 11.7], [107, 12.1], [107.5, 12.4], [107.6, 12.95], [107.45, 13.6], [107.55, 14.4], [107.5, 15.1], [107.3, 15.45], [107.2, 15.9], [106.85, 16.4], [106.55, 16.7], [106.3, 17.15], [105.8, 17.6], [105.2, 18.3], [104.6, 18.75], [104, 19.2], [104.2, 19.65], [104.6, 19.95], [104.4, 20.4], [103.9, 20.8], [103.2, 20.85], [102.9, 21.25], [102.9, 21.7], [102.5, 21.9]];
// Mã tỉnh trong danh mục đại lý; tỉnh lạ thì đứng ở trung tâm miền
const CITY = { HN: [105.85, 21.03], HNI: [105.85, 21.03], HPH: [106.68, 20.86], HP: [106.68, 20.86], NBI: [105.97, 20.25], QNI: [107.1, 21], THA: [105.78, 19.81], NGA: [105.68, 18.7], NAN: [105.68, 18.7], HTI: [105.9, 18.34], HUE: [107.58, 16.46], DN: [108.2, 16.05], DNA: [108.2, 16.05], QNA: [108.3, 15.6], BDI: [109.15, 13.8], KHA: [109.15, 12.25], DLA: [108.05, 12.68], LDO: [108.44, 11.94], BDG: [106.65, 11.1], BD: [106.65, 11.1], DNI: [106.95, 10.95], HCM: [106.7, 10.78], LAN: [106.4, 10.55], CTO: [105.77, 10.03], CT: [105.77, 10.03], MB: [105.4, 21.4], MT: [108, 15.8], MN: [106.3, 10.9] };
const MAX = 8; const TURN = -0.16; // góc xoay tấm bản đồ, đủ thẳng để Hoàng Sa và Trường Sa luôn nằm trong khung hình

export function build({ scene, key, lamp, redraw }) {
  scene.traverse((o) => { if (o.isMesh && o.material.type === 'ShadowMaterial') o.visible = false; }); scene.environmentIntensity = 0.3;
  key.color.set('#fff3e0'); key.intensity = 2.3; key.position.set(-9, 10, -6); Object.assign(key.shadow.camera, { left: -11, right: 11, top: 9, bottom: -9, far: 40 }); key.shadow.mapSize.set(2048, 2048); key.shadow.radius = 4; key.shadow.camera.updateProjectionMatrix();
  const std = (o) => new MeshStandardMaterial(o); const put = (geo, mat, parent = scene, cast = true) => { const m = new Mesh(geo, mat); m.castShadow = cast; m.receiveShadow = true; parent.add(m); return m; };

  /* ---- mặt bàn gỗ tần bì, nắng qua rèm sáo ---- */
  const grain = paint(1024, 1024, (g, w, h) => {
    g.fillStyle = '#c9ae88'; g.fillRect(0, 0, w, h);
    for (let b = 0; b < 4; b++) { g.fillStyle = `rgba(${b % 2 ? '120,84,48' : '255,244,224'},${0.05 + rnd() * 0.08})`; g.fillRect(0, b * 256, w, 256); g.save(); g.beginPath(); g.rect(0, b * 256, w, 255); g.clip(); for (let i = 0; i < 170; i++) { const y = b * 256 + rnd() * 256; const a = rnd() * 9; const s = rnd() * 6; g.strokeStyle = `rgba(${rnd() > 0.4 ? '128,88,48' : '250,236,212'},${rnd() * 0.2})`; g.lineWidth = 0.5 + rnd() * 2; g.beginPath(); for (let x = 0; x <= w; x += 32) g.lineTo(x, y + Math.sin((x / w) * Math.PI * 2 + s) * a); g.stroke(); } g.restore(); g.fillStyle = 'rgba(92,62,32,.38)'; g.fillRect(0, b * 256 + 254, w, 2); }
  }, { repeat: [4, 4] });
  put(new PlaneGeometry(60, 60).rotateX(-Math.PI / 2), std({ map: grain, roughness: 0.46 }), scene, false);
  const blind = put(mergeGeometries(Array.from({ length: 16 }, (_, i) => box(34, 0.02, 0.44, 0, 0, i * 1.02))), new MeshBasicMaterial({ colorWrite: false, depthWrite: false })); blind.position.set(-9, 11, -21); blind.rotation.y = 0.5; blind.receiveShadow = false;

  /* ---- tấm biển: lưới kinh vĩ, vòng độ sâu, chữ khắc ---- */
  const map = new Group(); map.rotation.y = TURN; map.position.set(-0.1, 0, 0.3); scene.add(map); const BW = 9.4; const BH = 10.8; const BX = 1.05;
  const poly = COAST.map(([a, b]) => [px(a), pz(b)]);
  const seaTex = paint(1400, Math.round((1400 * BH) / BW), (g, w, h) => {
    const X = (v) => ((v - BX) / BW + 0.5) * w; const Y = (v) => (v / BH + 0.5) * h; const m = g.createLinearGradient(0, 0, w, h); m.addColorStop(0, '#3d9a9e'); m.addColorStop(0.5, '#137880'); m.addColorStop(1, '#034c56'); g.fillStyle = m; g.fillRect(0, 0, w, h);
    g.lineJoin = 'round'; for (let i = 9; i > 0; i--) { g.strokeStyle = `rgba(214,244,240,${0.05 + (9 - i) * 0.012})`; g.lineWidth = i * i * 2.6 + 6; g.beginPath(); poly.forEach(([x, y]) => g.lineTo(X(x), Y(y))); g.closePath(); g.stroke(); }
    g.strokeStyle = 'rgba(240,252,250,.24)'; g.lineWidth = 1.4; g.fillStyle = 'rgba(240,252,250,.75)'; g.font = `500 20px ${FONT}`; for (let lo = 100; lo < 118; lo += 2) { g.beginPath(); g.moveTo(X(px(lo)), 0); g.lineTo(X(px(lo)), h); g.stroke(); g.fillText(`${lo}°Đ`, X(px(lo)) + 7, h - 16); } for (let la = 8; la < 26; la += 2) { g.beginPath(); g.moveTo(0, Y(pz(la))); g.lineTo(w, Y(pz(la))); g.stroke(); g.fillText(`${la}°B`, 14, Y(pz(la)) - 8); }
    g.save(); g.translate(X(px(113)), Y(pz(13.15))); g.rotate(-0.12); g.fillStyle = 'rgba(244,254,252,.86)'; g.font = `600 62px ${FONT}`; g.letterSpacing = '16px'; g.textAlign = 'center'; g.fillText('BIỂN ĐÔNG', 0, 0); g.restore();
    g.fillStyle = '#fff'; g.textAlign = 'center'; g.font = `600 46px ${FONT}`; g.fillText('Quần đảo Hoàng Sa', X(px(112.4)), Y(pz(17.75))); g.fillText('Quần đảo Trường Sa', X(px(113.6)), Y(pz(11.6)));
  });
  put(new RoundedBoxGeometry(BW + 0.5, 0.26, BH + 0.5, 4, 0.07).translate(BX, 0.13, 0), std({ color: '#7a5533', map: grain, roughness: 0.5 }), map);
  put(new PlaneGeometry(BW, BH).rotateX(-Math.PI / 2).translate(BX, 0.266, 0), new MeshPhysicalMaterial({ map: seaTex, roughness: 0.32, clearcoat: 0.7, clearcoatRoughness: 0.22, normalMap: normalsOf(noise(256, 14, 4), 256, 1.1, { repeat: [5, 6] }), normalScale: new Vector2(0.35, 0.35) }), map, false);

  /* ---- đất liền: bậc dưới + địa hình nổi ---- */
  const BASE = 0.27; const TOP = 0.44; const slab = (pts, d) => { const s = new Shape(); pts.forEach(([x, z], i) => (i ? s.lineTo(x, -z) : s.moveTo(x, -z))); return new ExtrudeGeometry(s, { depth: d, bevelSize: 0.025, bevelThickness: 0.02, bevelSegments: 2 }).rotateX(-Math.PI / 2); };
  const cliff = std({ color: '#cdbf9d', roughness: 0.85 }); put(slab(poly, TOP - BASE - 0.022).translate(0, BASE, 0), cliff, map);
  const edge = (x, z) => { let best = 9; let inside = false; for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) { const [ax, az] = poly[i]; const [bx, bz] = poly[j]; const dx = bx - ax; const dz = bz - az; const t = clamp(((x - ax) * dx + (z - az) * dz) / (dx * dx + dz * dz), 0, 1); best = Math.min(best, Math.hypot(x - ax - dx * t, z - az - dz * t)); if (az > z !== bz > z && x < ((bx - ax) * (z - az)) / (bz - az) + ax) inside = !inside; } return inside ? best : -best; };
  const N = noise(256, 9, 5); const at = (x, z) => { const u = ((((x * 34) % 256) + 256) % 256) | 0; const v = ((((z * 34) % 256) + 256) % 256) | 0; return N[v * 256 + u]; };
  const plains = [[106.1, 20.6, 0.85], [105.7, 10, 1.25], [106.8, 11, 0.7], [105.7, 19.4, 0.35]].map(([a, b, r]) => [px(a), pz(b), r]);
  const height = (x, z) => { const e = edge(x, z); if (e <= 0) return -0.05; let flat = 1; for (const [a, b, r] of plains) flat = Math.min(flat, clamp((Math.hypot(x - a, z - b) - r * 0.6) / r, 0, 1)); const n = at(x, z); return Math.min(1, e / 0.22) * (0.012 + flat * (0.1 + Math.pow(n, 2.1) * 1.15)); };
  {
    const S = 0.045; const x0 = px(101.9); const z0 = pz(23.6); const W = Math.ceil((px(109.7) - x0) / S); const H = Math.ceil((pz(8.3) - z0) / S); const pos = []; const col = []; const idx = []; const stops = [[0, '#5f9f6a'], [0.06, '#8fb468'], [0.16, '#c9b160'], [0.3, '#a8713a'], [0.52, '#efe4d2']].map(([v, c]) => [v, new Color(c)]); const c = new Color();
    for (let j = 0; j <= H; j++) for (let i = 0; i <= W; i++) { const x = x0 + i * S; const z = z0 + j * S; const h = height(x, z); pos.push(x, TOP + h, z); let k = 0; while (k < stops.length - 2 && h > stops[k + 1][0]) k++; c.copy(stops[k][1]).lerp(stops[k + 1][1], clamp((h - stops[k][0]) / (stops[k + 1][0] - stops[k][0]), 0, 1)).offsetHSL(0, 0, (rnd() - 0.5) * 0.035); col.push(c.r, c.g, c.b); }
    for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { const a = j * (W + 1) + i; const b = a + 1; const d = a + W + 1; const e = d + 1; if (Math.max(pos[a * 3 + 1], pos[b * 3 + 1], pos[d * 3 + 1], pos[e * 3 + 1]) > TOP) idx.push(a, d, b, b, d, e); }
    const g = new BufferGeometry(); g.setAttribute('position', new Float32BufferAttribute(pos, 3)); g.setAttribute('color', new Float32BufferAttribute(col, 3)); g.setIndex(idx); g.computeVertexNormals(); put(g, std({ vertexColors: true, roughness: 0.9 }), map);
  }
  const isles = []; for (const [lo, la, n, r] of [[112.2, 16.4, 11, 0.9], [113.7, 9.6, 18, 1.55], [104, 10.22, 1, 0], [106.62, 8.68, 1, 0], [107.35, 20.75, 5, 0.4]]) for (let i = 0; i < n; i++) { const s = n === 1 ? 0.11 : 0.03 + rnd() * 0.05; isles.push(new CylinderGeometry(s * 0.7, s, 0.09, 9).scale(1, 1, 1.4).translate(px(lo + (rnd() - 0.5) * 2 * r), BASE + 0.04, pz(la + (rnd() - 0.5) * 2 * r))); } put(mergeGeometries(isles), cliff, map);

  /* ---- quốc lộ và xe chở ô tô ---- */
  const road = new CatmullRomCurve3([[106.68, 20.86], [105.85, 21.03], [105.97, 20.25], [105.7, 19.4], [105.68, 18.7], [106.35, 17.9], [107.05, 16.8], [107.6, 16.35], [108.15, 16], [108.65, 15.1], [109, 14], [109.08, 13], [109.02, 12], [108.4, 11.2], [107.3, 10.9], [106.7, 10.78], [106.3, 10.35], [105.77, 10.03]].map(([a, b]) => { const x = px(a); const z = pz(b); return new Vector3(x, TOP + Math.max(0, height(x, z)) * 0.7 + 0.055, z); }));
  put(new TubeGeometry(road, 320, 0.05, 6).scale(1, 1, 1), std({ color: '#f7f4ea', roughness: 0.5 }), map); const flow = paint(256, 8, (g, w, h) => { g.fillStyle = '#02525a'; g.fillRect(0, 0, w, h); g.fillStyle = '#ffd27a'; g.fillRect(0, 0, 90, h); }, { repeat: [46, 1] }); put(new TubeGeometry(road, 320, 0.028, 6).translate(0, 0.032, 0), new MeshBasicMaterial({ map: flow }), map, false);
  const chrome = std({ color: '#cfd6d8', roughness: 0.25, metalness: 0.9 }); const rubber = std({ color: '#1d2224', roughness: 0.8 }); const cabM = ['#036169', '#d06a1f', '#f4f6f6', '#036169'].map((c) => new MeshPhysicalMaterial({ color: c, roughness: 0.35, clearcoat: 0.6 })); const glass = std({ color: '#17303a', roughness: 0.1, metalness: 0.4 }); const paints = ['#b3261e', '#f2f4f4', '#2b4d8c', '#8b9398', '#1c1f22', '#c9a14f'].map((c) => new MeshPhysicalMaterial({ color: c, roughness: 0.3, clearcoat: 1 }));
  const carBody = mergeGeometries([new RoundedBoxGeometry(0.17, 0.045, 0.085, 2, 0.015), new RoundedBoxGeometry(0.095, 0.045, 0.074, 2, 0.018).translate(-0.008, 0.035, 0)]);
  const trucks = [0, 1, 2, 3].map((n) => { // xe đi dọc trục x, đầu xe ở phía +x
    const g = new Group(); map.add(g); const inner = new Group(); inner.scale.setScalar(1.18); g.add(inner);
    put(new RoundedBoxGeometry(0.15, 0.19, 0.15, 3, 0.025).translate(0.4, 0.15, 0), cabM[n], inner); put(box(0.012, 0.075, 0.125, 0.474, 0.18, 0), glass, inner, false); put(box(0.07, 0.06, 0.153, 0.42, 0.185, 0), glass, inner, false);
    put(mergeGeometries([box(0.74, 0.014, 0.15, -0.07, 0.085, 0), box(0.74, 0.012, 0.15, -0.07, 0.215, 0), ...[-0.43, -0.2, 0.05, 0.28].flatMap((x) => [-0.074, 0.074].map((z) => box(0.012, 0.15, 0.012, x, 0.15, z)))]), chrome, inner);
    put(mergeGeometries([-0.38, -0.29, 0.2, 0.42].flatMap((x) => [-0.066, 0.066].map((z) => new CylinderGeometry(0.036, 0.036, 0.026, 14).rotateX(Math.PI / 2).translate(x, 0.036, z)))), rubber, inner);
    [-0.32, -0.1, 0.13].forEach((x, i) => { put(carBody.clone().translate(x, 0.125, 0), paints[(n * 2 + i) % 6], inner); put(carBody.clone().translate(x + 0.02, 0.252, 0), paints[(n + i * 2 + 1) % 6], inner); });
    for (const z of [-0.05, 0.05]) lamp(0.5, 0.1, z, 0.1, '#ffe6ae', inner); return { g, at: n * 0.25, pace: 0.0135 + n * 0.0013 };
  });

  /* ---- cột đại lý ---- */
  const crystal = new MeshPhysicalMaterial({ color: '#0b8590', roughness: 0.12, metalness: 0.05, clearcoat: 1, transparent: true, opacity: 0.88, emissive: '#02474d', emissiveIntensity: 0.35 }); const amber = new MeshPhysicalMaterial({ color: '#f08a24', roughness: 0.18, clearcoat: 1, emissive: '#a34b00', emissiveIntensity: 0.4 }); const hex = new CylinderGeometry(0.17, 0.185, 1, 6).translate(0, 0.5, 0); const capG = new CylinderGeometry(0.2, 0.2, 0.045, 6); const footG = new CylinderGeometry(0.25, 0.28, 0.07, 6).translate(0, 0.035, 0);
  const posts = Array.from({ length: MAX }, (_, i) => {
    const g = new Group(); g.userData.i = i; map.add(g); put(footG, chrome, g); const low = put(hex, amber, g); const high = put(hex, crystal, g); const cap = put(capG, chrome, g); const c = document.createElement('canvas'); c.width = 512; c.height = 256; const tex = new CanvasTexture(c); tex.colorSpace = SRGBColorSpace; tex.anisotropy = 8; const tag = new Sprite(new SpriteMaterial({ map: tex, toneMapped: false })); tag.renderOrder = 5; g.add(tag); const stem = put(new CylinderGeometry(0.012, 0.012, 1, 6).translate(0, 0.5, 0), chrome, g, false);
    const halo = put(new TorusGeometry(0.33, 0.018, 8, 40).rotateX(Math.PI / 2).translate(0, 0.04, 0), new MeshBasicMaterial({ color: '#ffb35c', transparent: true }), g, false); const q = { g, low, high, cap, c, tex, tag, stem, halo, h: 0, want: 0, share: 0, lift: 0, up: 0, side: 0 };
    const foot = new Vector3(); const head = new Vector3(); const reach = new Group(); g.add(reach); // cột sát nhau: rê chuột ở đâu thì chọn cột hoặc nhãn gần con trỏ nhất
    reach.raycast = (ray, list) => { if (!g.visible) return; g.getWorldPosition(foot); head.copy(foot); head.y += q.h; let d = Math.sqrt(ray.ray.distanceSqToSegment(foot, head)); if (q.tag.visible) { head.y += 0.5 + q.up; for (const s of [0.1, 0.6, 1.1]) d = Math.min(d, ray.ray.distanceToPoint(foot.copy(head).setX(head.x + q.side * s)) + 0.25); } if (d < 0.8) list.push({ distance: d, point: head, object: reach }); };
    return q;
  });
  const draw = (p, it) => { const g = p.c.getContext('2d'); g.clearRect(0, 0, 512, 256); g.fillStyle = 'rgba(2,42,47,.93)'; g.beginPath(); g.roundRect(6, 6, 500, 196, 30); g.fill(); g.beginPath(); const tip = 256 - p.side * 206; g.moveTo(tip - 26, 200); g.lineTo(tip + 26, 200); g.lineTo(tip, 246); g.fill(); g.textAlign = 'left'; g.fillStyle = '#fff'; let f = 58; do { g.font = `600 ${f}px ${FONT}`; f -= 2; } while (g.measureText(it.name).width > 440); g.fillText(it.name, 34, 80); g.font = `700 82px ${FONT}`; g.fillText(it.total, 34, 174); const w = g.measureText(it.total).width; g.font = `500 44px ${FONT}`; g.fillStyle = it.pending ? '#ffbf73' : '#a9dcd9'; g.fillText(it.pending ? `${it.pending} chờ duyệt` : 'đơn, đã xong', 52 + w, 170); p.tex.needsUpdate = true; };

  /* ---- đồ trên bàn họp ---- */
  const paper = paint(512, 724, (g, w, h) => { g.fillStyle = '#fdfdfb'; g.fillRect(0, 0, w, h); g.fillStyle = '#036169'; g.fillRect(40, 44, 190, 20); g.fillStyle = '#c3cbcc'; for (let y = 110; y < 330; y += 24) g.fillRect(40, y, 260 + rnd() * 170, 7); for (let i = 0; i < 7; i++) { g.fillStyle = i % 3 ? '#8cc3c4' : '#e8a35a'; const b = 60 + rnd() * 170; g.fillRect(48 + i * 60, 640 - b, 38, b); } g.fillStyle = '#9aa5a7'; g.fillRect(40, 644, 432, 3); });
  const sheet = (x, z, r, lift = 0.006) => { const m = put(new RoundedBoxGeometry(2, 0.012, 2.83, 1, 0.004), [cliff, cliff, std({ map: paper, roughness: 0.75 }), cliff, cliff, cliff]); m.position.set(x, lift, z); m.rotation.y = r; return m; }; sheet(-6.3, 2.5, 0.42); sheet(-6.1, 2.9, 0.2, 0.02);
  const pen = put(mergeGeometries([new CylinderGeometry(0.055, 0.055, 1.5, 18), new CylinderGeometry(0.012, 0.055, 0.22, 18).rotateX(Math.PI).translate(0, -0.86, 0)]), new MeshPhysicalMaterial({ color: '#036169', roughness: 0.25, clearcoat: 1 })); pen.rotation.set(Math.PI / 2, 0, 0.7); pen.position.set(-5.7, 0.09, 2.6); put(new CylinderGeometry(0.058, 0.058, 0.2, 18).translate(0, 0.35, 0), chrome, pen);
  const cup = new Group(); cup.position.set(-5.6, 0, -4.3); scene.add(cup); const china = new MeshPhysicalMaterial({ color: '#f6f3ec', roughness: 0.22, clearcoat: 0.8, side: 2 }); put(new LatheGeometry([[0, 0.04], [0.5, 0.05], [0.95, 0.14], [0.97, 0.17], [0.5, 0.1], [0, 0.09]].map((p) => new Vector2(...p)), 56), china, cup); put(new LatheGeometry([[0, 0.12], [0.34, 0.12], [0.5, 0.3], [0.58, 0.82], [0.55, 0.82], [0.46, 0.32], [0, 0.2]].map((p) => new Vector2(...p)), 56), china, cup); put(new TorusGeometry(0.2, 0.045, 12, 30, Math.PI * 1.2).rotateZ(-Math.PI * 0.6).translate(0.62, 0.52, 0), china, cup); put(new CylinderGeometry(0.545, 0.545, 0.01, 40).translate(0, 0.7, 0), std({ color: '#3a1f12', roughness: 0.12 }), cup, false);
  const puff = paint(64, 64, (g) => { const r = g.createRadialGradient(32, 32, 0, 32, 32, 32); r.addColorStop(0, 'rgba(255,255,255,.5)'); r.addColorStop(1, 'rgba(255,255,255,0)'); g.fillStyle = r; g.fillRect(0, 0, 64, 64); }); const steam = Array.from({ length: 7 }, () => { const s = new Sprite(new SpriteMaterial({ map: puff, transparent: true, depthWrite: false })); cup.add(s); return s; });
  const balls = put(mergeGeometries(Array.from({ length: 9 }, (_, i) => new SphereGeometry(0.075, 16, 12).translate(6.2 + rnd() * 1.6, 0.075, -4.2 + rnd() * 0.9 + i * 0.02))), amber); balls.castShadow = true;

  const slot = []; let used = 0; const tan = new Vector3();
  return {
    eye: [0.7, 15.6, 9.4], look: [0.7, 0, -0.1], fov: 38, aspect: 1.75, sway: 1.7, hot: posts.map((p) => p.g),
    setData(list) {
      const items = (list || []).slice(0, MAX); const top = Math.max(1, ...items.map((i) => i.total)); used = items.length; slot.length = 0;
      items.forEach((it) => { const [a, b] = CITY[it.province] || CITY[it.area] || CITY.MT; slot.push([px(a) + (rnd() - 0.5) * 0.1, pz(b) + (rnd() - 0.5) * 0.1]); });
      for (let k = 0; k < 60; k++) for (let i = 0; i < used; i++) for (let j = 0; j < i; j++) { const dx = slot[i][0] - slot[j][0]; const dz = slot[i][1] - slot[j][1]; const d = Math.hypot(dx, dz) || 0.01; const push = (1.12 - d) / 2; if (push > 0) { slot[i][0] += (dx / d) * push; slot[i][1] += (dz / d) * push; slot[j][0] -= (dx / d) * push; slot[j][1] -= (dz / d) * push; } } // cùng tỉnh thì tách nhau ra
      // Xếp nhãn trên mặt phẳng nhìn: đại lý có đơn chờ được chọn chỗ trước, không còn chỗ trống thì nhãn chỉ hiện khi rê chuột vào cột.
      const c = Math.cos(TURN); const s = Math.sin(TURN); const seen = (x, y, z) => [x * c + z * s, (x * s - z * c) * 0.86 + y * 0.52]; const taken = [[112.4, 17.9], [113.6, 11.8]].map(([a, b]) => { const [x, y] = seen(px(a), BASE, pz(b)); return [x - 1.6, y - 0.15, x + 1.6, y + 0.35]; });
      const tall = (it) => (it.total ? 0.35 + 1.25 * Math.sqrt(it.total / top) : 0.12);
      items.map((_, i) => i).sort((a, b) => !!items[b].pending - !!items[a].pending || items[b].total - items[a].total).forEach((i) => {
        const p = posts[i]; const [x, y] = seen(slot[i][0], TOP + tall(items[i]), slot[i][1]); p.shown = false;
        for (const up of [0, 0.7, 1.4, 2.1]) for (const side of [-1, 1, 0]) { if (p.shown) break; const l = x - 0.82 + side * 0.61; const b = y - 0.1 + up * 0.52; const box4 = [l, b, l + 1.64, b + 0.7]; if (taken.some((o) => box4[0] < o[2] && box4[2] > o[0] && box4[1] < o[3] && box4[3] > o[1])) continue; taken.push(box4); Object.assign(p, { shown: true, up, side }); }
        if (!p.shown) Object.assign(p, { up: 0, side: 0 }); p.tag.center.set(0.5 - p.side * 0.4, 0.5);
      });
      posts.forEach((p, i) => { const it = items[i]; p.g.visible = !!it; if (!it) return; p.want = tall(it); p.share = it.total ? it.pending / it.total : 0; const [x, z] = slot[i]; p.g.position.set(x, edge(x, z) > 0 ? TOP + Math.max(0, height(x, z)) * 0.5 : BASE, z); p.halo.visible = it.pending > 0; draw(p, it); });
      document.fonts?.load?.(`700 90px ${FONT}`).then(() => items.forEach((it, i) => draw(posts[i], it)), () => {}); redraw();
    },
    update(t, dt, { open, live, mouse }) {
      const e = 1 - Math.pow(0.93, dt); flow.offset.x = -t * 0.5; map.rotation.y = TURN + (live ? mouse.x * 0.1 : 0);
      posts.forEach((p, i) => { if (i >= used) return; p.h += (p.want * clamp(t * 1.5 - i * 0.14, 0, 1) - p.h) * e; p.lift += ((open === i ? 1 : 0) - p.lift) * e; p.tag.renderOrder = open === i ? 7 : 5; p.tag.visible = p.stem.visible = p.shown || p.lift > 0.05; const h = Math.max(0.02, p.h * (1 + p.lift * 0.3)); const a = h * p.share; p.low.visible = a > 0.01; p.low.scale.set(1, Math.max(0.01, a), 1); p.low.position.y = 0.06; p.high.scale.set(1, Math.max(0.01, h - a), 1); p.high.position.y = 0.06 + a; p.cap.position.y = 0.08 + h; p.stem.position.y = h; p.stem.scale.y = 0.2 + p.up; p.tag.position.y = h + 0.5 + p.up + p.lift * 0.12 + Math.sin(t * 1.2 + i) * 0.015; p.tag.scale.set(1.52 + p.lift * 0.3, 0.76 + p.lift * 0.15, 1); const w = (t * 0.6 + i * 0.21) % 1; p.halo.scale.setScalar(0.7 + w); p.halo.material.opacity = 1 - w; });
      trucks.forEach((k) => { const u = (k.at + t * k.pace) % 1; road.getPointAt(u, k.g.position); road.getTangentAt(u, tan); k.g.position.y += 0.035; k.g.rotation.set(0, Math.atan2(-tan.z, tan.x), Math.asin(clamp(tan.y, -0.5, 0.5)), 'YZX'); k.g.scale.setScalar(clamp(Math.min(u, 1 - u) * 30, 0.01, 1)); });
      steam.forEach((s, i) => { const u = (t * 0.16 + i / 7) % 1; s.position.set(Math.sin(u * 5 + i) * 0.12, 0.8 + u * 1.5, Math.cos(u * 4 + i) * 0.08); s.scale.setScalar(0.3 + u * 0.7); s.material.opacity = Math.sin(u * Math.PI) * 0.34; }); redraw();
    },
  };
}
