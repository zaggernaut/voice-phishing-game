// 사실적인 배경 만들기 도구: 재질(그린 질감), 가구, 조명. 좌표는 미터, 벽(게임 뒤 벽) = z 0, 벽 뒤 공간 = z < 0, 게임 방 = z > 0
import * as THREE from 'three';
import {RoundedBoxGeometry} from 'three/addons/geometries/RoundedBoxGeometry.js';

export const ROOM = {HX: 5.2, HT: 2.8, DEPTH: 7.5, D: 10.525, EYE: 1.6};   // 12-04: 방 안쪽 면(옆벽 ±5.2, 천장 2.8), 눈 = E-4 카메라(뒷벽에서 10.525m)
let rnd = mulberry(7);
export function seed(n) { rnd = mulberry(n); }
function mulberry(a) { return () => { a |= 0; a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
export const R = () => rnd();

// ───────── 질감(캔버스로 그림) ─────────
function canvas(w, h) { const c = document.createElement('canvas'); c.width = w; c.height = h; return [c, c.getContext('2d')]; }
function tex(c, rep = [1, 1], srgb = true) { const t = new THREE.CanvasTexture(c); if (srgb) t.colorSpace = THREE.SRGBColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; t.repeat.set(...rep); t.anisotropy = 8; return t; }
function noise(g, w, h, amp, alpha = 1) {
  const d = g.getImageData(0, 0, w, h); const a = d.data;
  for (let i = 0; i < a.length; i += 4) { const n = (R() - .5) * amp; a[i] += n; a[i + 1] += n; a[i + 2] += n; }
  g.putImageData(d, 0, 0);
}
function blotch(g, w, h, n, col, rmax) { for (let i = 0; i < n; i++) { const r = rmax * (.3 + R()); const gr = g.createRadialGradient(R() * w, R() * h, 0, R() * w, R() * h, r); g.fillStyle = col; g.globalAlpha = .06 + R() * .06; g.beginPath(); g.arc(R() * w, R() * h, r, 0, 7); g.fill(); } g.globalAlpha = 1; }
const cache = {};
export function paintTex(color, amp = 6) {
  const k = 'p' + color + amp; if (cache[k]) return cache[k];
  const [c, g] = canvas(256, 256); g.fillStyle = color; g.fillRect(0, 0, 256, 256); noise(g, 256, 256, amp); return cache[k] = tex(c, [3, 3]);
}
export function woodTex(c1, c2, vertical = false) {
  const k = 'w' + c1 + c2 + vertical; if (cache[k]) return cache[k];
  const [c, g] = canvas(512, 512); g.fillStyle = c1; g.fillRect(0, 0, 512, 512);
  for (let i = 0; i < 160; i++) { g.strokeStyle = c2; g.globalAlpha = .08 + R() * .18; g.lineWidth = .5 + R() * 2.5; const y = R() * 512; g.beginPath(); g.moveTo(0, y); for (let x = 0; x <= 512; x += 32) g.lineTo(x, y + Math.sin(x / 60 + i) * 3 + (R() - .5) * 2); g.stroke(); }
  g.globalAlpha = 1; noise(g, 512, 512, 10);
  const t = tex(c, [1, 1]); if (vertical) t.rotation = Math.PI / 2; return cache[k] = t;
}
export function fabricTex(color) {
  const k = 'f' + color; if (cache[k]) return cache[k];
  const [c, g] = canvas(256, 256); g.fillStyle = color; g.fillRect(0, 0, 256, 256);
  for (let y = 0; y < 256; y += 2) { g.fillStyle = `rgba(0,0,0,${.03 + R() * .03})`; g.fillRect(0, y, 256, 1); }
  noise(g, 256, 256, 18); return cache[k] = tex(c, [4, 4]);
}
export function floorTex(kind) {
  if (cache['fl' + kind]) return cache['fl' + kind];
  const S = 1024; const [c, g] = canvas(S, S);
  if (kind === 'porcelain' || kind === 'stone' || kind === 'beige' || kind === 'gray') {
    const base = {porcelain: '#c9cac6', stone: '#d6d0c4', beige: '#d9d0bd', gray: '#a9aba9'}[kind];
    g.fillStyle = base; g.fillRect(0, 0, S, S);
    const n = 4, ts = S / n;                                   // 텍스처 1장 = 2.4m, 타일 0.6m
    for (let i = 0; i < n; i++) for (let j = 0; j < n; j++) { g.fillStyle = `rgba(${R() < .5 ? '255,255,255' : '0,0,0'},${R() * .05})`; g.fillRect(i * ts, j * ts, ts, ts); }
    blotch(g, S, S, 60, kind === 'stone' ? '#b8ab95' : '#9a9c98', 60);
    if (kind !== 'gray') for (let i = 0; i < 2500; i++) { g.fillStyle = `rgba(${R() < .5 ? '80,80,80' : '255,255,255'},${.15 + R() * .25})`; g.fillRect(R() * S, R() * S, 1 + R() * 2, 1 + R() * 2); }
    noise(g, S, S, 8);
    g.strokeStyle = 'rgba(70,70,70,.45)'; g.lineWidth = 3;
    for (let i = 0; i <= n; i++) { g.beginPath(); g.moveTo(i * ts, 0); g.lineTo(i * ts, S); g.stroke(); g.beginPath(); g.moveTo(0, i * ts); g.lineTo(S, i * ts); g.stroke(); }
  } else if (kind === 'carpet') {
    g.fillStyle = '#5f646b'; g.fillRect(0, 0, S, S);
    const n = 5, ts = S / n;                                   // 카펫 타일 0.5m (텍스처 2.5m)
    for (let i = 0; i < n; i++) for (let j = 0; j < n; j++) {
      g.fillStyle = `rgba(${(i + j) % 2 ? '0,0,0' : '255,255,255'},.04)`; g.fillRect(i * ts, j * ts, ts, ts);
      for (let k = 0; k < 40; k++) { g.strokeStyle = 'rgba(0,0,0,.08)'; g.beginPath(); const y = j * ts + R() * ts; if ((i + j) % 2) { g.moveTo(i * ts, y); g.lineTo(i * ts + ts, y); } else { const x = i * ts + R() * ts; g.moveTo(x, j * ts); g.lineTo(x, j * ts + ts); } g.stroke(); }
    }
    noise(g, S, S, 26);
  } else if (kind === 'office') {
    g.fillStyle = '#a9acaf'; g.fillRect(0, 0, S, S);
    const n = 5, ts = S / n;
    for (let i = 0; i < n; i++) for (let j = 0; j < n; j++) { g.fillStyle = `rgba(${(i * 3 + j) % 2 ? '0,0,0' : '255,255,255'},${.025 + R() * .03})`; g.fillRect(i * ts, j * ts, ts, ts); }
    for (let i = 0; i < 9000; i++) { g.fillStyle = `rgba(${R() < .5 ? '60,62,66' : '225,227,230'},${.25 + R() * .3})`; g.fillRect(R() * S, R() * S, 1.5, 1.5); }
    noise(g, S, S, 16);
    g.strokeStyle = 'rgba(80,82,86,.18)'; g.lineWidth = 2; for (let i = 0; i <= n; i++) { g.beginPath(); g.moveTo(i * ts, 0); g.lineTo(i * ts, S); g.stroke(); g.beginPath(); g.moveTo(0, i * ts); g.lineTo(S, i * ts); g.stroke(); }
  } else if (kind === 'concrete') {
    g.fillStyle = '#b9b8b2'; g.fillRect(0, 0, S, S);
    blotch(g, S, S, 140, '#8f8d86', 120); blotch(g, S, S, 80, '#e2e0d9', 90); noise(g, S, S, 12);
    g.strokeStyle = 'rgba(60,60,60,.35)'; g.lineWidth = 2; g.beginPath(); g.moveTo(S / 2, 0); g.lineTo(S / 2, S); g.moveTo(0, S / 2); g.lineTo(S, S / 2); g.stroke();
  }
  const t = tex(c); return cache['fl' + kind] = t;
}
export const FLOOR_TILE = {porcelain: 2.4, stone: 2.4, beige: 2.4, gray: 2.4, carpet: 2.5, concrete: 6, office: 2.5};
export function kraftTex(label = true, seedN = 1) {
  const k = 'k' + label + seedN; if (cache[k]) return cache[k];
  const [c, g] = canvas(256, 256); g.fillStyle = ['#b98c5a', '#c29766', '#b08455'][seedN % 3]; g.fillRect(0, 0, 256, 256);
  blotch(g, 256, 256, 20, '#8a6438', 40); noise(g, 256, 256, 14);
  g.fillStyle = 'rgba(214,190,150,.85)'; g.fillRect(0, 112, 256, 30);                // 테이프
  g.fillStyle = 'rgba(255,255,255,.12)'; g.fillRect(0, 114, 256, 4);
  if (label) { g.fillStyle = '#f4f2ec'; g.fillRect(30, 160, 90, 60); g.fillStyle = '#333'; for (let i = 0; i < 18; i++) g.fillRect(36 + i * 4, 196, 2 + (i % 3), 18); g.fillRect(36, 168, 60, 4); g.fillRect(36, 178, 46, 4); }
  if (seedN % 2) { g.strokeStyle = '#3a3a3a'; g.lineWidth = 3; g.beginPath(); g.moveTo(170, 60); g.lineTo(170, 30); g.moveTo(160, 40); g.lineTo(170, 28); g.lineTo(180, 40); g.moveTo(200, 60); g.lineTo(200, 30); g.moveTo(190, 40); g.lineTo(200, 28); g.lineTo(210, 40); g.stroke(); }
  return cache[k] = tex(c);
}
export function textTex(text, w, h, bg, fg, size, font = 'GS', weight = 700, align = 'center') {
  const [c, g] = canvas(w, h); g.fillStyle = bg; g.fillRect(0, 0, w, h);
  g.fillStyle = fg; g.font = `${weight} ${size}px ${font}`; g.textAlign = align; g.textBaseline = 'middle';
  g.fillText(text, align === 'center' ? w / 2 : 30, h / 2 + size * .05); const t = tex(c); t.wrapS = t.wrapT = THREE.ClampToEdgeWrapping; return t;
}
export function screenTex(kind = 0) {
  const k = 'scr' + kind; if (cache[k]) return cache[k];
  const [c, g] = canvas(256, 160);
  if (kind >= 10) {   // 바탕화면: 파란 그라데이션 + 흰 방패 테두리(일반 도형)
    const gr = g.createLinearGradient(0, 0, 0, 160); gr.addColorStop(0, '#2d64c8'); gr.addColorStop(1, '#173f8f'); g.fillStyle = gr; g.fillRect(0, 0, 256, 160);
    g.strokeStyle = 'rgba(255,255,255,.85)'; g.lineWidth = 5; g.beginPath(); g.moveTo(128, 38); g.lineTo(158, 50); g.lineTo(156, 88); g.quadraticCurveTo(150, 112, 128, 124); g.quadraticCurveTo(106, 112, 100, 88); g.lineTo(98, 50); g.closePath(); g.stroke();
    g.fillStyle = 'rgba(255,255,255,.18)'; g.fill();
    if (kind === 11) { g.fillStyle = '#e9eef5'; g.fillRect(150, 20, 96, 120); for (let r = 0; r < 8; r++) { g.fillStyle = 'rgba(40,60,90,.5)'; g.fillRect(156, 28 + r * 14, 40 + R() * 40, 5); } }
    g.fillStyle = 'rgba(0,0,0,.35)'; g.fillRect(0, 150, 256, 10);
    return cache[k] = tex(c);
  }
  const bgs = ['#e9eef5', '#f4f6f8', '#dfe9f3', '#2a3b52'];
  g.fillStyle = bgs[kind % 4]; g.fillRect(0, 0, 256, 160);
  g.fillStyle = kind % 4 === 3 ? '#4f78a8' : '#2f5d8c'; g.fillRect(0, 0, 256, 18);
  for (let r = 0; r < 9; r++) { g.fillStyle = r % 2 ? 'rgba(0,0,0,.07)' : 'rgba(0,0,0,.02)'; g.fillRect(10, 26 + r * 14, 236, 12); g.fillStyle = 'rgba(40,60,90,.55)'; g.fillRect(14, 29 + r * 14, 30 + R() * 80, 5); g.fillRect(140, 29 + r * 14, 20 + R() * 60, 5); }
  if (kind % 3 === 1) { g.fillStyle = '#e8b84a'; g.fillRect(170, 30, 70, 50); }
  return cache[k] = tex(c);
}

// ───────── 재질 ─────────
export const M = {
  paint: (color, rough = .92) => new THREE.MeshStandardMaterial({color: '#ffffff', map: paintTex(color), roughness: rough}),
  wood: (c1, c2, rough = .55) => new THREE.MeshStandardMaterial({color: '#ffffff', map: woodTex(c1, c2), roughness: rough}),
  fabric: (color) => new THREE.MeshStandardMaterial({color: '#ffffff', map: fabricTex(color), roughness: 1}),
  plastic: (color, rough = .45) => new THREE.MeshStandardMaterial({color, roughness: rough}),
  metal: (color, rough = .35, metal = .7) => new THREE.MeshStandardMaterial({color, roughness: rough, metalness: metal}),
  glass: () => new THREE.MeshPhysicalMaterial({color: '#e8f1f2', roughness: .04, metalness: 0, transparent: true, opacity: .1, envMapIntensity: .7, depthWrite: false}),
  glow: (color, map) => new THREE.MeshBasicMaterial({color, map: map || null, toneMapped: false}),
  screen: (kind) => new THREE.MeshStandardMaterial({color: '#000000', emissive: '#ffffff', emissiveMap: screenTex(kind), emissiveIntensity: .9, roughness: .3}),
};

// ───────── 놓기 도우미 ─────────
export function box(parent, w, h, d, mat, x, y, z, opt = {}) {
  const geo = opt.round ? new RoundedBoxGeometry(w, h, d, 3, opt.round) : new THREE.BoxGeometry(w, h, d);
  const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); if (opt.ry) m.rotation.y = opt.ry; if (opt.rx) m.rotation.x = opt.rx; if (opt.rz) m.rotation.z = opt.rz;
  m.castShadow = opt.shadow !== false; m.receiveShadow = true; parent.add(m); return m;
}
export function cyl(parent, r, h, mat, x, y, z, opt = {}) {
  const m = new THREE.Mesh(new THREE.CylinderGeometry(opt.r2 ?? r, r, h, opt.seg || 20), mat); m.position.set(x, y, z);
  if (opt.rx) m.rotation.x = opt.rx; if (opt.rz) m.rotation.z = opt.rz; m.castShadow = true; m.receiveShadow = true; parent.add(m); return m;
}
export function group(parent, x = 0, y = 0, z = 0, ry = 0) { const g = new THREE.Group(); g.position.set(x, y, z); g.rotation.y = ry; parent.add(g); return g; }
// 바닥: 월드 좌표에 맞춘 무늬(게임 방과 벽 뒤 공간이 이어지게)
export function floor(parent, kind, x0, x1, z0, z1) {
  const T = FLOOR_TILE[kind]; const g = new THREE.BufferGeometry();
  const p = [x0, 0, z0, x1, 0, z0, x1, 0, z1, x0, 0, z1], uv = [x0 / T, -z0 / T, x1 / T, -z0 / T, x1 / T, -z1 / T, x0 / T, -z1 / T];
  g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(uv, 2)); g.setIndex(z1 > z0 ? [0, 2, 1, 0, 3, 2] : [0, 1, 2, 0, 2, 3]); g.computeVertexNormals();
  const m = new THREE.Mesh(g, new THREE.MeshStandardMaterial({map: floorTex(kind), roughness: kind === 'carpet' || kind === 'office' ? 1 : kind === 'concrete' ? .55 : .32, envMapIntensity: .8}));
  m.receiveShadow = true; parent.add(m); return m;
}
// 천장: 60cm 격자 + 빛나는 조명판(조명판은 화면에 보이는 것, 실제 빛은 lights())
export function ceiling(parent, z0, z1, color = '#e9e8e3', panels = true) {
  const w = ROOM.HX * 2, d = Math.abs(z1 - z0), zc = (z0 + z1) / 2;
  const [c, g] = canvas(512, 512); g.fillStyle = color; g.fillRect(0, 0, 512, 512); noise(g, 512, 512, 5);
  g.strokeStyle = 'rgba(150,150,145,.9)'; g.lineWidth = 5; for (let i = 0; i <= 4; i++) { g.beginPath(); g.moveTo(i * 128, 0); g.lineTo(i * 128, 512); g.stroke(); g.beginPath(); g.moveTo(0, i * 128); g.lineTo(512, i * 128); g.stroke(); }
  const t = tex(c, [w / 2.4, d / 2.4]);
  const m = new THREE.Mesh(new THREE.PlaneGeometry(w, d), new THREE.MeshStandardMaterial({map: t, roughness: .95})); m.rotation.x = Math.PI / 2; m.position.set(0, ROOM.HT, zc); m.receiveShadow = true; parent.add(m);
  if (panels) for (let x = -4.2; x <= 4.21; x += 2.1) for (let z = Math.min(z0, z1) + .9; z < Math.max(z0, z1) - .3; z += 2.4) {
    const p = new THREE.Mesh(new THREE.PlaneGeometry(.58, 1.18), M.glow('#fffdf6')); p.rotation.x = Math.PI / 2; p.position.set(x, ROOM.HT - .004, z); parent.add(p);
  }
}
export function wallPlane(parent, w, h, mat, x, y, z, ry = 0) { const m = new THREE.Mesh(new THREE.PlaneGeometry(w, h), mat); m.position.set(x, y, z); m.rotation.y = ry; m.receiveShadow = true; parent.add(m); return m; }

// ───────── 가구 ─────────
export function officeChair(parent, x, z, ry, col = '#26282c', accent = null) {
  const g = group(parent, x, 0, z, ry); const blk = M.plastic('#1d1f22', .5), fab = M.fabric(col), met = M.metal('#8a8f96', .3, .8);
  for (let k = 0; k < 5; k++) { const a = k * Math.PI * 2 / 5; const leg = box(g, .03, .03, .3, blk, Math.sin(a) * .15, .07, Math.cos(a) * .15, {ry: a}); const w = new THREE.Mesh(new THREE.SphereGeometry(.025, 10, 8), blk); w.position.set(Math.sin(a) * .29, .025, Math.cos(a) * .29); w.castShadow = true; g.add(w); }
  cyl(g, .025, .32, met, 0, .24, 0); box(g, .5, .07, .48, fab, 0, .45, 0, {round: .03});
  box(g, .46, .5, .05, accent ? M.fabric(accent) : fab, 0, .78, -.24, {round: .02, rx: -.08});
  box(g, .04, .03, .12, blk, 0, .55, -.2);
  for (const s of [-1, 1]) { box(g, .04, .2, .04, blk, s * .25, .56, -.02); box(g, .06, .03, .26, blk, s * .25, .66, .0); }
  return g;
}
export function shellChair(parent, x, z, ry, seatCol = '#7a9a3a') {
  const g = group(parent, x, 0, z, ry); const white = M.plastic('#eceeee', .35), seat = M.fabric(seatCol), blk = M.plastic('#2a2c2f', .5);
  for (let k = 0; k < 5; k++) { const a = k * Math.PI * 2 / 5; box(g, .03, .03, .3, blk, Math.sin(a) * .15, .07, Math.cos(a) * .15, {ry: a}); }
  cyl(g, .025, .32, M.metal('#9aa0a6'), 0, .24, 0);
  box(g, .5, .06, .48, white, 0, .43, 0, {round: .025}); box(g, .44, .05, .42, seat, 0, .47, .02, {round: .02});
  box(g, .48, .55, .05, white, 0, .78, -.24, {round: .03, rx: -.12}); box(g, .4, .3, .02, M.fabric('#c9ccce'), 0, .8, -.21, {rx: -.12});
  for (const s of [-1, 1]) box(g, .04, .03, .3, white, s * .26, .64, -.02);
  return g;
}
export function monitor(parent, x, y, z, ry = 0, w = .55, kind = 0) {
  const g = group(parent, x, y, z, ry); const blk = M.plastic('#17191c', .4);
  box(g, w, w * .6, .03, blk, 0, .1 + w * .3, 0, {round: .006}); const s = new THREE.Mesh(new THREE.PlaneGeometry(w - .03, w * .6 - .03), M.screen(kind)); s.position.set(0, .1 + w * .3, .016); g.add(s);
  box(g, .04, .12, .03, blk, 0, .06, -.02); box(g, .2, .012, .14, blk, 0, .006, -.02);
  return g;
}
export function keyboard(parent, x, y, z, ry = 0) { const g = group(parent, x, y, z, ry); box(g, .42, .02, .14, M.plastic('#2b2d31', .6), 0, .01, 0); box(g, .07, .02, .1, M.plastic('#2b2d31', .6), .3, .01, 0, {round: .008}); return g; }
export function deskLamp(parent, x, y, z, ry = 0) {
  const g = group(parent, x, y, z, ry); const m = M.metal('#4b4f55', .45, .6);
  cyl(g, .07, .025, m, 0, .012, 0); const a1 = cyl(g, .012, .42, m, 0, .21, 0); a1.rotation.z = .35; a1.position.set(-.07, .21, 0);
  const a2 = cyl(g, .012, .38, m, 0, 0, 0); a2.rotation.z = -1.15; a2.position.set(.02, .5, 0);
  const sh = cyl(g, .09, .13, m, .2, .48, 0, {r2: .035}); sh.rotation.z = -.55;
  return g;
}
export function plant(parent, x, z, s = 1, pot = '#d8d4cc') {
  const g = group(parent, x, 0, z); cyl(g, .19 * s, .42 * s, M.plastic(pot, .6), 0, .21 * s, 0, {r2: .22 * s, seg: 24}); cyl(g, .19 * s, .02, M.plastic('#3d3326', 1), 0, .41 * s, 0);
  const greens = ['#3f6b35', '#4e7d3f', '#355a2d', '#5a8a46'];
  for (let i = 0; i < 26; i++) {
    const leaf = new THREE.Mesh(new THREE.SphereGeometry(.12 * s, 10, 8), new THREE.MeshStandardMaterial({color: greens[i % 4], roughness: .7, side: THREE.DoubleSide}));
    leaf.scale.set(.35, 1.5, .08); const a = R() * Math.PI * 2, r = .05 + R() * .18 * s, hgt = .55 * s + R() * .75 * s;
    leaf.position.set(Math.cos(a) * r, hgt, Math.sin(a) * r); leaf.rotation.set((R() - .5) * 1.1, a, (R() - .5) * 1.1); leaf.castShadow = true; g.add(leaf);
  }
  return g;
}
export function cardboard(parent, w, h, d, x, y, z, ry = 0, k = 0) {
  const mats = [M.plastic('#b98c5a', .9), M.plastic('#b98c5a', .9), new THREE.MeshStandardMaterial({map: kraftTex(false, k), roughness: .95}), M.plastic('#b98c5a', .9), new THREE.MeshStandardMaterial({map: kraftTex(true, k), roughness: .95}), M.plastic('#b98c5a', .9)];
  const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mats); m.position.set(x, y + h / 2, z); m.rotation.y = ry; m.castShadow = m.receiveShadow = true; parent.add(m); return m;
}
export function pallet(parent, x, z, w = 1.1, d = 1.0) {
  const g = group(parent, x, 0, z); const wd = M.wood('#a98a63', '#6d5638', .9);
  for (let i = 0; i < 5; i++) box(g, .1, .02, d, wd, -w / 2 + .05 + i * (w - .1) / 4, .13, 0);
  for (let i = 0; i < 3; i++) box(g, w, .08, .1, wd, 0, .07, -d / 2 + .05 + i * (d - .1) / 2);
  return g;
}
export function ledSign(parent, text, x, y, z, w = .5, h = .16, color = '#ff3b2f') {
  const g = group(parent, x, y, z); box(g, w, h, .06, M.plastic('#121314', .4), 0, 0, 0);
  const p = new THREE.Mesh(new THREE.PlaneGeometry(w - .04, h - .04), M.glow('#ffffff', textTex(text, 512, Math.round(512 * (h - .04) / (w - .04)), '#140404', color, Math.round(512 * (h - .04) / (w - .04) * .78), 'GS', 700))); p.position.z = .031; g.add(p);
  return g;
}

// ───────── 빛 ─────────
export function lights(scene, renderer, z0, z1, warm = '#fff6ea') {
  const pm = new THREE.PMREMGenerator(renderer);
  return import('three/addons/environments/RoomEnvironment.js').then(({RoomEnvironment}) => {
    scene.environment = pm.fromScene(new RoomEnvironment(renderer), .04).texture;
    scene.add(new THREE.HemisphereLight('#ffffff', '#8c8478', .4));
    const sun = new THREE.DirectionalLight(warm, 1.15); sun.position.set(-2.5, 9, 6); sun.target.position.set(0, 0, -1);
    sun.castShadow = true; sun.shadow.mapSize.set(4096, 4096); Object.assign(sun.shadow.camera, {left: -8, right: 8, top: 10, bottom: -10, near: 1, far: 30});
    sun.shadow.radius = 6; sun.shadow.bias = -.0004; sun.shadow.normalBias = .02; scene.add(sun, sun.target);
    return import('three/addons/lights/RectAreaLightUniformsLib.js').then(({RectAreaLightUniformsLib}) => {
      RectAreaLightUniformsLib.init();
      for (let x = -4.2; x <= 4.21; x += 4.2) for (let z = Math.min(z0, z1) + 1; z < Math.max(z0, z1); z += 2.6) {
        const l = new THREE.RectAreaLight(warm, 2.6, 1.2, 2.4); l.position.set(x, ROOM.HT - .02, z); l.lookAt(x, 0, z); scene.add(l);
      }
    });
  });
}
