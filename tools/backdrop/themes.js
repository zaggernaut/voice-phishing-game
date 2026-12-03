// 테마별 「벽 뒤 공간」. 벽(게임 뒤 벽) = z 0, 뒤로 갈수록 z < 0. 가운데(문 자리)는 기둥 벽으로 막음
import * as THREE from 'three';
import * as K from './kit.js';
const {box, cyl, group, M} = K;
const HX = K.ROOM.HX, HT = K.ROOM.HT;

function shell(root, t, L, gap = null) {
  K.floor(root, t.floor, -HX, HX, 0, -L);
  K.ceiling(root, 0, -L, t.ceil || '#e9e8e3');
  const wm = M.paint(t.wall);
  K.wallPlane(root, L, HT, wm, -HX, HT / 2, -L / 2, Math.PI / 2);
  K.wallPlane(root, L, HT, wm, HX, HT / 2, -L / 2, -Math.PI / 2);
  if (!gap) K.wallPlane(root, HX * 2, HT, M.paint(t.back || t.wall), 0, HT / 2, -L, 0);
  else { const x0 = gap[1], w = HX - x0; K.wallPlane(root, w, HT, M.paint(t.back || t.wall), x0 + w / 2, HT / 2, -L, 0); }
  for (const s of [-1, 1]) box(root, .02, .1, L, M.plastic(t.skirt || '#8d8a84', .6), s * (HX - .01), .05, -L / 2);   // 걸레받이
  box(root, HX * 2, .1, .02, M.plastic(t.skirt || '#8d8a84', .6), 0, .05, -L + .01);
}
function pier(root, mat, w = 1.5, d = .32) { box(root, w, HT, d, mat, 0, HT / 2, -d / 2 - .005, {shadow: true}); }
function outsideTex(kind = 'trees') {
  const c = document.createElement('canvas'); c.width = 1024; c.height = 256; const g = c.getContext('2d');
  const gr = g.createLinearGradient(0, 0, 0, 256); gr.addColorStop(0, '#f4f8fb'); gr.addColorStop(1, '#e3ece6'); g.fillStyle = gr; g.fillRect(0, 0, 1024, 256);
  if (kind === 'trees') for (let i = 0; i < 70; i++) { g.fillStyle = `rgba(${90 + K.R() * 50},${140 + K.R() * 50},${80 + K.R() * 40},.35)`; g.beginPath(); g.arc(K.R() * 1024, 150 + K.R() * 120, 30 + K.R() * 60, 0, 7); g.fill(); }
  if (kind === 'city') for (let i = 0; i < 30; i++) { const w = 40 + K.R() * 90, h = 60 + K.R() * 170; g.fillStyle = `rgba(150,165,185,${.35 + K.R() * .3})`; g.fillRect(K.R() * 1024, 256 - h, w, h); }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t;
}
function windowBand(root, x0, x1, y0, y1, z, blindDown = .35, kind = 'trees') {
  const w = x1 - x0, h = y1 - y0, xc = (x0 + x1) / 2;
  const out = new THREE.Mesh(new THREE.PlaneGeometry(w, h), M.glow('#ffffff', outsideTex(kind))); out.position.set(xc, (y0 + y1) / 2, z - .01); root.add(out);
  const frame = M.metal('#5d6166', .4, .5);
  box(root, w + .08, .06, .1, frame, xc, y0, z); box(root, w + .08, .06, .1, frame, xc, y1, z);
  const n = Math.max(1, Math.round(w / 1.2)); for (let i = 0; i <= n; i++) box(root, .05, h, .1, frame, x0 + i * w / n, (y0 + y1) / 2, z);
  // 롤 블라인드(위에서 조금 내려옴)
  const bl = new THREE.MeshStandardMaterial({color: '#e7e1d4', roughness: .95, transparent: true, opacity: .93});
  for (let i = 0; i < n; i++) { const bh = h * (blindDown + (K.R() - .5) * .25); box(root, w / n - .06, bh, .01, bl, x0 + (i + .5) * w / n, y1 - bh / 2 - .03, z + .06, {shadow: false}); }
  box(root, w + .1, .14, .14, M.paint('#dedcd6'), xc, y1 + .07, z + .02);
}
function hangingSign(root, text, x0, x1, y, z, bg = '#1f5f9e', fg = '#ffffff') {
  const w = x1 - x0, xc = (x0 + x1) / 2, h = .26;
  box(root, w, h, .08, M.plastic('#e9eef3', .4), xc, y, z);
  const face = new THREE.Mesh(new THREE.PlaneGeometry(w - .04, h - .05), M.glow('#ffffff', K.textTex(text, 2048, Math.round(2048 * (h - .05) / (w - .04)), bg, fg, Math.round(2048 * (h - .05) / (w - .04) * .62)))); face.position.set(xc, y, z + .041); root.add(face);
  for (const s of [x0 + .2, x1 - .2]) cyl(root, .006, HT - y - h / 2, M.metal('#9aa0a6'), s, (HT + y + h / 2) / 2, z, {seg: 6});
}

// ───────── 은행: 낮고 열린 상담 책상, 손님 의자, 번호판, 뒤쪽 창 ─────────
function bank(root) {
  const L = 3.3; shell(root, this, L);
  pier(root, M.paint('#73787d'));
  const white = M.plastic('#f2f2ef', .35), woodFront = M.wood('#c9a77a', '#9a7a52', .5), blue = M.plastic('#1f5f9e', .4);
  // 뒤 벽: 왼쪽은 벽(TV·안내판), 오른쪽은 창
  box(root, 1.0, .58, .05, M.plastic('#15171a', .3), -3.1, 1.95, -L + .04);
  const tv = new THREE.Mesh(new THREE.PlaneGeometry(.94, .52), M.screen(3)); tv.position.set(-3.1, 1.95, -L + .066); root.add(tv);
  box(root, .7, .9, .03, M.plastic('#ffffff', .6), -4.4, 1.5, -L + .03); box(root, .6, .1, .02, blue, -4.4, 1.82, -L + .05);
  for (let k = 0; k < 4; k++) box(root, .5, .04, .02, M.plastic('#c8ced6', .6), -4.4, 1.62 - k * .12, -L + .05);
  windowBand(root, 1.0, 5.1, .95, 2.45, -L + .06, .4, 'trees');
  // 뒤쪽 낮은 수납장
  for (const [x0, x1] of [[-5.1, -1.1], [1.0, 5.1]]) { box(root, x1 - x0, .8, .45, white, (x0 + x1) / 2, .4, -L + .25); for (let x = x0 + .5; x < x1; x += .5) box(root, .005, .7, .005, M.plastic('#cfd2d4'), x, .4, -L + .475); }
  box(root, .5, .35, .4, M.plastic('#d9dcdf', .5), -2.2, .98, -L + .25);   // 복합기
  // 상담 책상(왼쪽 4, 오른쪽 4)
  const zf = -1.25, dz = .78; let num = 1;
  for (const [x0, x1] of [[-5.05, -.95], [.95, 5.05]]) {
    const n = 4, w = (x1 - x0) / n;
    for (let i = 0; i < n; i++) {
      const xc = x0 + (i + .5) * w;
      box(root, w - .02, .04, dz, white, xc, .74, zf - dz / 2);                       // 상판
      box(root, w - .06, .62, .03, woodFront, xc, .41, zf - .02);                       // 앞 가림판(나무)
      box(root, .3, .3, .01, blue, xc - w / 2 + .22, .56, zf + .002);                   // 번호판
      const np = new THREE.Mesh(new THREE.PlaneGeometry(.26, .26), M.glow('#ffffff', K.textTex(String(num), 256, 256, '#1f5f9e', '#ffffff', 170))); np.position.set(xc - w / 2 + .22, .56, zf + .009); root.add(np);
      box(root, w * .55, .42, .008, M.glass(), xc + .08, .97, zf - .03, {shadow: false});   // 투명 가림막
      K.monitor(root, xc + .1, .76, zf - .55, Math.PI, .5, num % 3);
      K.keyboard(root, xc + .1, .76, zf - .35, Math.PI);
      box(root, .12, .16, .06, blue, xc - .28, .84, zf - .12);                          // 작은 번호 꽂이
      K.officeChair(root, xc + .14, zf + .55, Math.PI + (K.R() - .5) * .5, '#2a2c30');   // 손님 의자(번호판이 보이게 조금 옆)
      K.officeChair(root, xc + .05, zf - dz - .45, 0, '#2a2c30');                         // 직원 의자
      num++;
    }
    for (let i = 0; i <= n; i++) box(root, .04, .76, dz + .04, white, x0 + i * w, .38, zf - dz / 2);  // 옆판
  }
  hangingSign(root, '상담 창구  ·  예금 · 대출', -4.9, -1.1, 2.62, -1.0);
  hangingSign(root, '빠른 창구  ·  입출금 · 공과금', 1.1, 4.9, 2.62, -1.0);
  K.ledSign(root, '0 1 0 5', 4.75, 1.45, -.75, .46, .15); cyl(root, .02, 1.35, M.metal('#b8bcc0'), 4.75, .68, -.8); cyl(root, .16, .03, M.metal('#b8bcc0'), 4.75, .015, -.8);
  K.plant(root, -4.75, -.55, 1.15);
  K.plant(root, 4.6, -L + .7, .9);
}


// ───────── 카드사 상담 센터: 칸막이 줄, 모니터, 뒤쪽 커튼과 현수막 ─────────
function card(root) {
  const L = 4.4; shell(root, this, L);
  pier(root, M.paint('#d9d4ca'));
  // 뒤 벽: 주름 커튼 + 현수막 + 상황판 화면
  { const c = document.createElement('canvas'); c.width = 2048; c.height = 64; const g = c.getContext('2d');
    for (let x = 0; x < 2048; x++) { const v = 205 + Math.sin(x / 2048 * Math.PI * 2 * 66) * 22 + Math.sin(x / 2048 * Math.PI * 2 * 17) * 6; g.fillStyle = `rgb(${v + 12},${v + 4},${v - 14})`; g.fillRect(x, 0, 1, 64); }
    const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace;
    K.wallPlane(root, 10.45, 2.28, new THREE.MeshStandardMaterial({map: t, roughness: 1}), 0, 1.26, -L + .1); }
  box(root, 10.5, .08, .12, M.paint('#cfc6b5'), 0, 2.42, -L + .1);
  const ban = new THREE.Mesh(new THREE.PlaneGeometry(3.6, .34), M.glow('#ffffff', K.textTex('고객 상담 센터  ·  친절하게 안내해 드립니다', 2400, 227, '#eef3f8', '#2b5d8f', 110)));
  ban.position.set(-2.9, 2.6, -L + .2); root.add(ban);
  box(root, 1.3, .62, .05, M.plastic('#15171a', .3), 3.2, 2.45, -L + .18);
  const dash = new THREE.Mesh(new THREE.PlaneGeometry(1.24, .56), M.screen(3)); dash.position.set(3.2, 2.45, -L + .21); root.add(dash);
  // 칸막이 3줄(앞에서 뒤로). 상담원은 뒤 벽 쪽을 봄 → 모니터 뒷면과 칸막이가 보임
  const fab = M.fabric('#9fa4a9'), cap = M.metal('#c9ccd0', .35, .6), desk = M.plastic('#e9e7e2', .5), blk = M.plastic('#1d1f22', .45);
  let k = 0;
  let row = 0;
  for (const zr of [-.5, -1.95, -3.3]) {
    const facing = row % 2 === 1;   // 가운데 줄은 화면 쪽을 봄 → 모니터 화면이 보임
    for (const [x0, x1] of [[-5.15, -.9], [.9, 5.15]]) {
      const n = Math.round((x1 - x0) / 1.25), w = (x1 - x0) / n;
      const fz = facing ? zr - 1.0 : zr, fh = row === 0 ? .78 : .95;                        // 앞 칸막이는 낮게(뒤가 보이게)
      box(root, x1 - x0, fh, .05, fab, (x0 + x1) / 2, fh / 2, fz);
      box(root, x1 - x0 + .02, .03, .07, cap, (x0 + x1) / 2, fh + .015, fz);
      for (let i = 0; i <= n; i++) box(root, .04, fh, .07, cap, x0 + i * w, fh / 2, fz);
      for (let i = 0; i <= n; i++) { box(root, .05, 1.15, .9, fab, x0 + i * w, .575, zr - .5); box(root, .07, .03, .92, cap, x0 + i * w, 1.165, zr - .5); }
      for (let i = 0; i < n; i++) {
        const xc = x0 + (i + .5) * w, dz = facing ? zr - .62 : zr - .38, my = facing ? zr - .82 : zr - .18, ry = facing ? 0 : Math.PI;
        box(root, w - .08, .03, .7, desk, xc, .73, dz);
        K.monitor(root, xc - .14, .9, my, ry, .52, k % 4); K.monitor(root, xc + .3, .9, my - .02, ry + (facing ? -.25 : .25), .44, (k + 1) % 4);
        cyl(root, .015, .16, M.metal('#8a8f96'), xc + .08, .82, my, {seg: 8});
        box(root, .2, .42, .45, blk, xc - w / 2 + .2, .22, dz);                            // 컴퓨터 본체
        if (K.R() < .75) K.officeChair(root, xc + (K.R() - .5) * .2, facing ? zr - .2 : zr - .95, (facing ? 0 : Math.PI) + (K.R() - .5) * .6, '#3a3d42', K.R() < .5 ? '#cfe07a' : null);
        if (K.R() < .4) { const h = new THREE.Mesh(new THREE.TorusGeometry(.08, .012, 8, 16, Math.PI), blk); h.position.set(xc + .1, 1.3, fz - .02); root.add(h); }   // 칸막이에 건 헤드셋
        if (K.R() < .35) box(root, .2, .26, .06, M.plastic(['#3b6ea5', '#c0392b', '#e1b12c'][k % 3], .6), xc - .3, .88, dz - .25, {rz: .08});   // 파일철
        k++;
      }
    }
    row++;
  }
  K.plant(root, -4.85, -.25, 1.0, '#e8e4dc'); K.plant(root, 4.85, -.25, .9, '#e8e4dc');
}

// ───────── 택배 물류창고: 파랑·주황 선반, 팔레트 위 상자, 비닐 랩, 노란 선 ─────────
function deli(root) {
  const L = 4.8; shell(root, this, L);
  pier(root, M.paint('#c9cccd'));
  for (let x = -5.2; x < 5.25; x += .5) box(root, .02, HT, .02, M.plastic('#b8bcbd', .6), x, HT / 2, -L + .015, {shadow: false});   // 벽 패널 이음
  // 노란 통로선
  const yl = M.plastic('#e6bf2e', .6); box(root, 10.5, .004, .1, yl, 0, .002, -.3, {shadow: false}); box(root, 10.5, .004, .1, yl, 0, .002, -L + .35, {shadow: false});
  const up = M.metal('#2f5ea6', .45, .3), beam = M.metal('#e0602a', .5, .25), deck = M.metal('#9aa1a8', .5, .6), wrap = new THREE.MeshPhysicalMaterial({color: '#f2f5f7', roughness: .25, transparent: true, opacity: .28, envMapIntensity: .9, depthWrite: false});
  function load(x, y, z, kind) {     // 팔레트 한 판에 상자 쌓기
    K.pallet(root, x, z).position.y = y;
    const top = y + .15;
    if (kind === 'crate') { for (let r = 0; r < 3; r++) for (let c = 0; c < 2; c++) box(root, .5, .22, .9, M.plastic('#3f78c0', .5), x - .26 + c * .52, top + .11 + r * .23, z); return; }
    const bw = [.36, .5, .32][kind % 3], bh = [.3, .26, .34][kind % 3], cols = Math.floor(1.05 / (bw + .01)), rows = kind === 1 ? 3 : 4;
    for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) K.cardboard(root, bw, bh, .95, x - .52 + bw / 2 + c * (bw + .01), top + r * (bh + .005), z, 0, (r + c + kind) % 3);
    if (kind === 2) box(root, 1.1, rows * (bh + .005) + .02, 1.0, wrap, x, top + rows * (bh + .005) / 2, z, {shadow: false});
  }
  for (const zr of [-1.0, -3.6]) {
    for (const [x0, x1] of [[-5.15, -.95], [.95, 5.15]]) {
      const bays = 2, bw = (x1 - x0) / bays;
      for (let i = 0; i <= bays; i++) for (const dz of [0, -1.05]) { box(root, .08, HT, .08, up, x0 + i * bw, HT / 2, zr + dz); }
      for (const ly of [1.32, 2.62]) for (const dz of [0, -1.05]) box(root, x1 - x0, .1, .06, beam, (x0 + x1) / 2, ly, zr + dz);
      for (const ly of [1.32]) box(root, x1 - x0 - .1, .02, 1.0, deck, (x0 + x1) / 2, ly + .06, zr - .52);
      for (let i = 0; i < bays; i++) {
        const xc = x0 + (i + .5) * bw;
        const pick = () => { const r = K.R(); return r < .15 ? 'crate' : r < .3 ? 2 : r < .65 ? 0 : 1; };
        load(xc - .52, 0, zr - .52, pick()); load(xc + .55, 0, zr - .52, pick());
        load(xc - .52, 1.38, zr - .52, pick()); load(xc + .55, 1.38, zr - .52, pick());
      }
    }
  }
  // 끝 보호대(노랑·검정)
  const st = new THREE.MeshStandardMaterial({map: K.textTex('', 64, 64, '#e6bf2e', '#e6bf2e', 10), roughness: .6});
  for (const s of [-1, 1]) { box(root, .12, .5, 1.2, M.plastic('#e6bf2e', .5), s * 1.05, .25, -1.52); for (let k = 0; k < 4; k++) box(root, .125, .06, 1.21, M.plastic('#1f1f1f', .6), s * 1.05, .08 + k * .12, -1.52, {rz: 0}); }
  // 구역 표지(맨 위)
  for (const [x, t] of [[-3.05, 'B 구역  ·  12'], [3.05, 'B 구역  ·  13']]) {
    const sg = new THREE.Mesh(new THREE.PlaneGeometry(1.3, .26), M.glow('#ffffff', K.textTex(t, 1024, 205, '#f2cf3a', '#1f2328', 120))); sg.position.set(x, 2.58, -.9); root.add(sg);
  }
  // 앞 통로에 놓인 팔레트와 손수레
  load(-3.9, 0, -.0 - .55 + .0 - 0, 1);
  load(3.7, 0, -.55, 0);
}

// ───────── 공공기관 민원실: 낮은 창구(나무 앞판·흰 상판), 투명 가림막, 손님 의자, 창구 이름 띠, 호출 번호 ─────────
function pub(root) {
  const L = 3.5; shell(root, this, L);
  pier(root, M.wood('#c9ab7d', '#987a50', .6));
  const top = M.plastic('#f3f2ee', .3), front = M.wood('#d8bf94', '#a98b5d', .55), mon = M.plastic('#1b1d20', .4);
  // 뒤쪽: 키 큰 수납장 + 사무 책상 + 화면
  for (const [x0, x1] of [[-5.15, -1.0], [1.0, 5.15]]) {
    const n = Math.round((x1 - x0) / .9), w = (x1 - x0) / n;
    for (let i = 0; i < n; i++) {
      const xc = x0 + (i + .5) * w;
      const cab = M.plastic('#f0efeb', .45);
      box(root, w - .02, 1.9, .02, cab, xc, .95, -L + .03); box(root, .02, 1.9, .45, cab, xc - w / 2 + .01, .95, -L + .25); box(root, .02, 1.9, .45, cab, xc + w / 2 - .01, .95, -L + .25);
      box(root, w - .02, .03, .45, cab, xc, 1.9, -L + .25); box(root, w - .02, .86, .43, cab, xc, .43, -L + .24);
      box(root, w - .06, .82, .02, M.wood('#cdb48a', '#9b8059', .55), xc, .45, -L + .48);                 // 아래 나무 문
      box(root, .02, .2, .02, M.metal('#9aa0a6'), xc + w * .3, .7, -L + .5);
      for (let b = 0; b < 7; b++) box(root, .09, .3 + K.R() * .06, .25, M.plastic(['#3b6ea5', '#2e7d5b', '#c9a227', '#8e44ad', '#d35400'][(i + b) % 5], .7), xc - w / 2 + .1 + b * .11, 1.08 + .16, -L + .3);
      for (let b = 0; b < 6; b++) box(root, .09, .28 + K.R() * .06, .25, M.plastic(['#e8e3d8', '#3b6ea5', '#d6d0c0'][(i + b) % 3], .7), xc - w / 2 + .12 + b * .12, 1.5 + .15, -L + .3);
      box(root, w - .06, .03, .4, M.plastic('#e3e2de', .5), xc, 1.45, -L + .27);
      box(root, w - .06, .95, .015, M.glass(), xc, 1.42, -L + .48, {shadow: false});                         // 위 유리 문
    }
    for (let x = x0 + .7; x < x1 - .5; x += 1.4) { box(root, 1.2, .03, .7, top, x, .73, -2.3); K.monitor(root, x - .2, .745, -2.45, 0, .45, 2); K.officeChair(root, x, -1.75, Math.PI * .95, '#3a3d42'); }
  }
  box(root, 1.0, .56, .05, M.plastic('#15171a', .3), -3.0, 2.25, -L + .5); const sc = new THREE.Mesh(new THREE.PlaneGeometry(.94, .5), M.screen(0)); sc.position.set(-3.0, 2.25, -L + .53); root.add(sc);
  K.plant(root, 4.7, -L + .75, .8);
  // 창구
  const zf = -1.05, names = ['① 민원 접수', '② 증명서 발급', '③ 복지 상담', '④ 전입 신고', '⑤ 세무 상담', '⑥ 여권 접수', '⑦ 자동차 등록', '⑧ 기타 민원'];
  let i8 = 0;
  for (const [x0, x1] of [[-5.15, -.95], [.95, 5.15]]) {
    const n = 4, w = (x1 - x0) / n;
    box(root, x1 - x0, .7, .55, front, (x0 + x1) / 2, .35, zf - .3);                           // 나무 앞판
    box(root, x1 - x0 + .04, .05, .78, top, (x0 + x1) / 2, .74, zf - .36);                      // 흰 상판
    box(root, x1 - x0, .05, .25, top, (x0 + x1) / 2, .99, zf - .55);                            // 서류 받침 턱
    for (let i = 0; i < n; i++) {
      const xc = x0 + (i + .5) * w;
      box(root, w - .14, .55, .008, M.glass(), xc, 1.3, zf - .62, {shadow: false});              // 투명 가림막
      K.monitor(root, xc + .18, .77, zf - .85, Math.PI * .85, .42, i8 % 3);
      box(root, .26, .02, .2, M.plastic('#f7f7f4', .6), xc - .2, 1.025, zf - .5);              // 서류
      K.shellChair(root, xc + (K.R() - .5) * .15, zf + .42, Math.PI + (K.R() - .5) * .4, '#7c9b3a');
      const lab = new THREE.Mesh(new THREE.PlaneGeometry(w - .06, .2), M.glow('#ffffff', K.textTex(names[i8], 1024, Math.round(1024 * .2 / (w - .06)), '#f4f7fb', '#1f4f8f', Math.round(1024 * .2 / (w - .06) * .62))));
      lab.position.set(xc, 2.66, zf - .25); root.add(lab);
      i8++;
    }
    box(root, x1 - x0 + .04, .28, .08, M.plastic('#dfe6ee', .4), (x0 + x1) / 2, 2.66, zf - .3);  // 창구 이름 띠(조명)
  }
  K.ledSign(root, '1 1 5 7', -4.35, 2.33, zf - .25, .5, .16);
  K.plant(root, -4.9, -.35, .85, '#ecebe6');
}

// ───────── 검찰·경찰: 관공서 복도(흰 벽, 회색 바닥, 조사실 문, 대기 의자, 게시판, 소화전, 옆으로 이어지는 복도) ─────────
function pros(root) {
  const L = 1.9, ox0 = -HX, ox1 = -4.05; shell(root, this, L, [ox0, ox1]);
  pier(root, M.paint('#d8d8d4'));
  const rail = M.wood('#9b7a55', '#6e5236', .5), doorW = M.wood('#8a6a48', '#5e4630', .5), frame = M.plastic('#5a5f66', .4);
  box(root, HX - ox1 + .02, .1, .05, rail, (ox1 + HX) / 2, .95, -L + .03);              // 손잡이 띠
  box(root, HX - ox1 + .02, .15, .03, M.plastic('#7c7f84', .5), (ox1 + HX) / 2, .075, -L + .02);
  for (const [cx, n] of [[-3.3, 1], [3.95, 2]]) {                                         // 조사실 문
    box(root, 1.2, 2.3, .12, frame, cx, 1.15, -L + .06); box(root, 1.0, 2.15, .05, doorW, cx, 1.075, -L + .1);
    box(root, .55, .35, .02, M.plastic('#c9d3db', .2), cx, 1.6, -L + .13);
    box(root, .16, .03, .05, M.metal('#c9ccd0', .25, .8), cx + .36, 1.02, -L + .15);
    const plate = new THREE.Mesh(new THREE.PlaneGeometry(.5, .14), M.glow('#ffffff', K.textTex(`조사실 ${n}`, 512, 143, '#f4f4f1', '#2d3238', 80))); plate.position.set(cx, 2.42, -L + .035); root.add(plate);
  }
  // 왼쪽 끝: 옆으로 이어지는 복도
  box(root, ox1 - ox0, .45, .12, M.paint(this.wall), (ox0 + ox1) / 2, HT - .225, -L + .02);
  box(root, .12, HT, .12, M.paint(this.wall), ox1 + .06, HT / 2, -L + .02);
  K.floor(root, this.floor, ox0, ox1, -L, -L - 5);
  K.wallPlane(root, 5, HT, M.paint('#dedfdb'), ox1, HT / 2, -L - 2.5, -Math.PI / 2);
  K.wallPlane(root, 5, HT, M.paint('#e4e4e0'), ox0, HT / 2, -L - 2.5, Math.PI / 2);          // 옆 복도 왼쪽 벽(카메라에서 이쪽이 보임)
  box(root, .02, .1, 5, M.plastic('#7c7f84', .5), ox0 + .01, .05, -L - 2.5);
  for (const z of [-L - 1.4, -L - 3.6]) { box(root, .05, 2.15, .95, M.wood('#8a6a48', '#5e4630', .5), ox0 + .03, 1.075, z); box(root, .06, 2.3, 1.1, M.plastic('#5a5f66', .4), ox0 + .02, 1.15, z); }
  const far = new THREE.Mesh(new THREE.PlaneGeometry(ox1 - ox0, HT), M.paint('#cfd0cc')); far.position.set((ox0 + ox1) / 2, HT / 2, -L - 5); root.add(far);
  const cc = new THREE.Mesh(new THREE.PlaneGeometry(ox1 - ox0, 5), new THREE.MeshStandardMaterial({color: '#e6e6e2', roughness: .9})); cc.rotation.x = Math.PI / 2; cc.position.set((ox0 + ox1) / 2, HT, -L - 2.5); root.add(cc);
  for (let z = -L - .8; z > -L - 5; z -= 1.6) {
    const lp = new THREE.Mesh(new THREE.PlaneGeometry(.4, 1.0), M.glow('#fffdf6')); lp.rotation.x = Math.PI / 2; lp.position.set((ox0 + ox1) / 2, HT - .005, z); root.add(lp);
    const l = new THREE.RectAreaLight('#fff6ea', 4, .4, 1.0); l.position.set((ox0 + ox1) / 2, HT - .02, z); l.lookAt((ox0 + ox1) / 2, 0, z); root.add(l);
  }
  const pl = new THREE.PointLight('#fff4e6', 3, 6, 1.5); pl.position.set((ox0 + ox1) / 2, 2.2, -L - 1.2); root.add(pl);
  box(root, .05, 2.15, .95, doorW, ox1 - .03, 1.075, -L - 2.4); box(root, .05, 2.15, .95, doorW, ox1 - .03, 1.075, -L - 4.0);
  const corridorSign = new THREE.Mesh(new THREE.PlaneGeometry(1.0, .22), M.glow('#ffffff', K.textTex('대기실 →', 700, 154, '#2f3b4a', '#ffffff', 80))); corridorSign.position.set((ox0 + ox1) / 2, 2.4, -L - 3.2); root.add(corridorSign);
  // 대기 의자(금속 타공 3인)
  for (const x of [-1.75, 1.6]) {
    const g = group(root, x, 0, -L + .45); const seat = M.metal('#7b8189', .45, .6);
    box(g, 1.7, .04, .05, M.metal('#5b6067', .4, .7), 0, .38, .05); for (const s2 of [-.75, .75]) box(g, .05, .4, .4, M.metal('#5b6067', .4, .7), s2, .2, 0);
    for (let k = 0; k < 3; k++) { box(g, .5, .04, .42, seat, -.56 + k * .56, .44, 0, {round: .015}); box(g, .5, .4, .03, seat, -.56 + k * .56, .7, -.22, {round: .012, rx: -.12}); }
  }
  // 게시판(왼쪽 의자 위) + 포스터(오른쪽 의자 위)
  box(root, 1.5, .8, .04, M.wood('#c49a6c', '#8a6640', .8), -1.75, 1.65, -L + .04);
  for (let k = 0; k < 4; k++) box(root, .3, .4, .01, M.plastic(['#ffffff', '#fdf3e1', '#e8f1f9', '#f0f7ee'][k], .8), -2.28 + k * .35, 1.65 + (k % 2 ? .07 : -.05), -L + .065);
  const pst = new THREE.Mesh(new THREE.PlaneGeometry(.5, .68), M.glow('#ffffff', K.textTex('전화로 돈 요구 = 사기', 512, 696, '#fdf3e1', '#b45309', 46))); pst.position.set(1.6, 1.62, -L + .03); root.add(pst);
  // 정수기·화분·소화전
  box(root, .34, .95, .34, M.plastic('#e8ebee', .4), 2.72, .475, -L + .25); box(root, .28, .3, .3, M.plastic('#a9cbe6', .2), 2.72, 1.1, -L + .25);
  K.plant(root, 3.15, -L + .35, .8);
  box(root, .55, .75, .14, M.plastic('#c0392b', .4), 4.95, .85, -L + .08); const fh = new THREE.Mesh(new THREE.PlaneGeometry(.46, .17), M.glow('#ffffff', K.textTex('소화전', 512, 189, '#c0392b', '#ffffff', 110))); fh.position.set(4.95, 1.05, -L + .155); root.add(fh);
  // 천장에 매단 안내 표지
  const sg = new THREE.Mesh(new THREE.PlaneGeometry(2.2, .26), M.glow('#ffffff', K.textTex('←  조사실 · 대기실        민원실  →', 1600, 189, '#2f3b4a', '#ffffff', 88))); sg.position.set(2.6, 2.66, -.8); root.add(sg);
  for (const s2 of [1.6, 3.6]) cyl(root, .006, .1, M.metal('#9aa0a6'), s2, 2.83, -.8, {seg: 6});
}

// ───────── 검찰·경찰: 수사팀 사무실(칸막이 책상 두 줄, 파란 화면, 스탠드, 서류 더미, 걸이 팀 표지, 천장 에어컨·매단 조명, 기둥 선반, 왼쪽 철창, 오른쪽 방범 창) ─────────
function police(root) {
  const L = 4.7; shell(root, this, L);
  pier(root, M.paint('#eef0f1'));
  const topM = M.wood('#ddc9a6', '#b49b74', .5), frameM = M.metal('#b9bdc2', .35, .7), whiteP = M.plastic('#f1f2f2', .45), pedM = M.wood('#d9c29c', '#ad9067', .55);
  const glassF = new THREE.MeshPhysicalMaterial({color: '#e3ecef', roughness: .45, transparent: true, opacity: .5, depthWrite: false});
  const paperCols = ['#f4f4f0', '#e9eef6', '#eef5ea', '#fbf2e2', '#f6e9ea'], binderCols = ['#2f5d9a', '#3d8c5a', '#c9a227', '#b03a2e', '#5b6a7a', '#7a4fa0', '#e8e4da'];
  // 책상 하나: facing = 사람이 바라보는 쪽(+1 = 카메라 쪽, -1 = 뒤 벽 쪽)
  function desk(xc, zc, facing, w = 1.36) {
    const back = zc + facing * .3;                                  // 모니터는 사람이 바라보는 쪽 끝
    box(root, w, .035, .72, topM, xc, .74, zc);
    for (const s2 of [-1, 1]) box(root, .04, .72, .66, frameM, xc + s2 * (w / 2 - .03), .36, zc);
    box(root, .42, .62, .6, pedM, xc + w / 2 - .27, .32, zc);                            // 서랍장
    for (let d = 0; d < 3; d++) box(root, .38, .005, .02, M.metal('#999', .4, .6), xc + w / 2 - .27, .18 + d * .19, zc - facing * .3);
    const ry = facing < 0 ? 0 : Math.PI;                             // 화면이 사람 쪽
    K.monitor(root, xc - .22, .757, back, ry, .55, 10); K.monitor(root, xc + .3, .757, back - facing * .02, ry + facing * .22, .5, 11);
    K.keyboard(root, xc, .757, zc - facing * .1, ry);
    K.deskLamp(root, xc - w / 2 + .12, .757, back, facing < 0 ? -.5 : Math.PI + .5);
    // 서류 더미 + 세운 파일
    let y = .757; const px = xc - w / 2 + .32;
    for (let k = 0; k < 3 + Math.floor(K.R() * 6); k++) { const h = .02 + K.R() * .03; box(root, .3, h, .23, M.plastic(paperCols[k % 5], .9), px + (K.R() - .5) * .03, y + h / 2, zc + facing * .12 + (K.R() - .5) * .03, {ry: (K.R() - .5) * .12}); y += h; }
    for (let k = 0; k < 4 + Math.floor(K.R() * 5); k++) box(root, .055, .28 + K.R() * .04, .24, M.plastic(binderCols[(k + Math.floor(xc * 7)) % 7], .7), xc + .05 + k * .062, .757 + .15, back + facing * .02);
    if (K.R() < .6) { box(root, .24, .1, .12, M.plastic('#ffffff', .6), xc + w / 2 - .2, .81, zc + facing * .2); box(root, .1, .04, .06, M.plastic('#f2b6c3', .8), xc + w / 2 - .2, .875, zc + facing * .2); }   // 휴지
    if (K.R() < .7) cyl(root, .04, .1, M.plastic(['#ffffff', '#2f5d9a', '#c0392b'][Math.floor(K.R() * 3)], .4), xc + .45, .81, zc + facing * .18);       // 컵
    box(root, .18, .06, .2, M.plastic('#2b2d31', .5), xc - w / 2 + .36, .787, zc + facing * .22);   // 전화기
    K.officeChair(root, xc + (K.R() - .5) * .15, zc - facing * .62, (facing > 0 ? 0 : Math.PI) + (K.R() - .5) * .5, '#46494e');
  }
  for (const [x0, x1] of [[-5.15, -.85], [.85, 5.15]]) {
    const n = 3, w = (x1 - x0) / n;
    for (let i = 0; i < n; i++) { desk(x0 + (i + .5) * w, -.95, -1, w - .04); desk(x0 + (i + .5) * w, -2.15, 1, w - .04); }
    // 두 줄 사이 칸막이(아래 흰 판 + 위 불투명 유리)
    box(root, x1 - x0, .98, .05, whiteP, (x0 + x1) / 2, .49, -1.55); box(root, x1 - x0, .34, .015, glassF, (x0 + x1) / 2, 1.15, -1.55, {shadow: false});
    box(root, x1 - x0 + .03, .03, .06, frameM, (x0 + x1) / 2, 1.33, -1.55);
    for (let i = 0; i <= n; i++) box(root, .04, 1.33, .07, frameM, x0 + i * w, .665, -1.55);
  }
  // 옷걸이에 걸린 겉옷(칸막이 끝)
  box(root, .04, .5, .3, M.fabric('#2e3440'), .9, .95, -1.35, {rz: .05});
  // ── 뒤 벽: 철창(왼쪽), 문, 표어 띠, 수납장, 기둥과 선반, 달력·포스터, 방범 창(오른쪽)
  const cz = -3.0, cx1 = -3.6;
  const bar = M.metal('#9aa6b1', .35, .7);
  for (let x = -5.2; x < cx1; x += .13) cyl(root, .014, 2.62, bar, x, 1.31, cz, {seg: 8});
  for (let z = cz; z > -L; z -= .13) cyl(root, .014, 2.62, bar, cx1, 1.31, z, {seg: 8});
  for (const yy of [.12, 1.1, 2.6]) { box(root, cx1 + 5.27, .05, .05, bar, (cx1 - 5.27) / 2, yy, cz); box(root, .05, .05, L + cz, bar, cx1, yy, (cz - L) / 2); }
  box(root, .9, .05, .05, M.metal('#7d8a96', .35, .7), -4.6, 1.15, cz + .03); box(root, .12, .2, .08, M.metal('#555', .4, .7), -4.22, 1.05, cz + .04);   // 철창 문 손잡이
  box(root, 1.1, .42, .4, M.plastic('#a7adb3', .6), -4.7, .21, -L + .3);                                          // 안쪽 의자
  K.wallPlane(root, cx1 + HX, HT, M.paint('#c3c8cc'), (cx1 - HX) / 2, HT / 2, -L + .005);   // 보호실 안쪽 벽(회색)
  box(root, HX + cx1 - .02, .01, L + cz - .02, M.plastic('#9da3a8', .8), (cx1 - HX) / 2, .005, (cz - L) / 2, {shadow: false});
  const cp = new THREE.Mesh(new THREE.PlaneGeometry(.5, .16), M.glow('#ffffff', K.textTex('보호실', 512, 164, '#f4f4f1', '#2d3238', 92))); cp.position.set(-4.9, 2.42, cz + .04); root.add(cp);
  const ban = new THREE.Mesh(new THREE.PlaneGeometry(2.3, .29), M.glow('#ffffff', K.textTex('시민의 안전을 먼저 생각합니다', 2048, 256, '#2a5db0', '#ffffff', 128)));
  ban.position.set(-2.3, 2.32, -L + .02); root.add(ban);
  // 뒤쪽 파란 문(유리)
  box(root, 1.0, 2.2, .06, M.plastic('#3a6fb5', .4), -2.6, 1.1, -L + .03); box(root, .7, 1.2, .02, M.glass(), -2.6, 1.35, -L + .07, {shadow: false}); box(root, .14, .03, .05, M.metal('#ccc', .3, .8), -2.25, 1.05, -L + .08);
  // 수납장 + 파일
  for (const [x0, x1] of [[-2.0, -.9], [.9, 2.0]]) {
    box(root, x1 - x0, 1.8, .4, M.plastic('#eff0ef', .45), (x0 + x1) / 2, .9, -L + .22);
    for (let r = 0; r < 3; r++) for (let k = 0; k < Math.floor((x1 - x0) / .065); k++) box(root, .055, .26 + K.R() * .05, .3, M.plastic(binderCols[(k + r * 3) % 7], .7), x0 + .05 + k * .065, .95 + r * .32 + .14, -L + .4);
    box(root, x1 - x0 - .04, 1.0, .01, M.glass(), (x0 + x1) / 2, 1.38, -L + .43, {shadow: false});
  }
  // 기둥 + 둘레 선반 + 위 상자
  box(root, .62, HT, .62, M.paint('#f2f2f0'), 2.75, HT / 2, -3.55);
  box(root, .9, 2.05, .38, M.plastic('#e7e8e8', .5), 2.75 - .75, 1.025, -3.55 + .1);
  for (let r = 0; r < 4; r++) { box(root, .86, .02, .34, M.plastic('#d5d7d8', .5), 2.0, .4 + r * .45, -3.45); for (let k = 0; k < 11; k++) box(root, .055, .3, .26, M.plastic(binderCols[(k + r) % 7], .7), 1.62 + k * .075, .4 + r * .45 + .16, -3.45); }
  K.cardboard(root, .5, .32, .4, 2.0, 2.05, -3.45, .1, 1); K.cardboard(root, .44, .28, .36, 2.02, 2.37, -3.45, -.15, 2);
  // 달력·포스터·시계·화이트보드
  const cal = new THREE.Mesh(new THREE.PlaneGeometry(.4, .56), new THREE.MeshStandardMaterial({map: K.textTex('12월', 256, 358, '#ffffff', '#c0392b', 60), roughness: .9})); cal.position.set(3.7, 1.55, -L + .01); root.add(cal);
  for (let r = 0; r < 5; r++) for (let c2 = 0; c2 < 7; c2++) box(root, .04, .03, .005, M.plastic('#555', .8), 3.56 + c2 * .047, 1.4 - r * .05, -L + .016);
  const pst = new THREE.Mesh(new THREE.PlaneGeometry(.42, .58), M.glow('#ffffff', K.textTex('전화로 돈 요구 = 사기', 512, 707, '#fdf3e1', '#b45309', 46))); pst.position.set(4.3, 1.55, -L + .01); root.add(pst);
  box(root, 1.2, .8, .03, M.plastic('#f7f8f8', .3), -.2 + 0, 1.55, -L + .02);   // 화이트보드(가운데, 문 뒤라 거의 안 보임)
  // 오른쪽 방범 창
  windowBand(root, 3.05, 5.15, 1.1, 2.4, -L + .06, .25, 'city');
  for (let x = 3.1; x < 5.15; x += .1) box(root, .012, 1.3, .012, M.metal('#6d757c', .4, .6), x, 1.75, -L + .14);
  // ── 천장: 가로 보, 매단 긴 조명, 천장 에어컨, 걸이 팀 표지
  box(root, HX * 2, .28, .4, M.paint('#ececea'), 0, HT - .14, -2.9);
  for (const z of [-1.0, -2.3, -3.8]) for (const x of [-3.6, -1.6, 1.6, 3.6]) {
    box(root, 1.25, .06, .16, M.metal('#cfd2d5', .4, .6), x, HT - .34, z); const lp = new THREE.Mesh(new THREE.PlaneGeometry(1.2, .12), M.glow('#fffcf2')); lp.rotation.x = Math.PI / 2; lp.position.set(x, HT - .372, z); root.add(lp);
    for (const s2 of [-.5, .5]) cyl(root, .005, .3, M.metal('#aaa'), x + s2, HT - .16, z, {seg: 6});
  }
  for (const [x, z] of [[-2.4, -1.75], [3.4, -3.3]]) {
    box(root, .9, .06, .9, M.plastic('#f2f2f0', .5), x, HT - .03, z); box(root, .56, .065, .56, M.plastic('#cfd1d1', .6), x, HT - .03, z);
    for (let k = 0; k < 6; k++) box(root, .5, .005, .012, M.plastic('#8f9496', .6), x, HT - .066, z - .2 + k * .08);
  }
  for (const [x, z, t] of [[-3.6, -1.55, '수사 1팀'], [1.88, -1.55, '수사 2팀']]) {
    const sg = new THREE.Mesh(new THREE.PlaneGeometry(.8, .3), M.glow('#ffffff', K.textTex(t, 800, 300, '#ffffff', '#1f4f9a', 130))); sg.position.set(x, 2.38, z + .01); root.add(sg);
    box(root, .84, .34, .02, M.plastic('#2a5db0', .5), x, 2.38, z - .005);
    for (const s2 of [-.3, .3]) cyl(root, .004, HT - 2.55, M.metal('#aaa'), x + s2, (HT + 2.55) / 2, z, {seg: 6});
  }
  for (let k = 0; k < 8; k++) { const sp = new THREE.Mesh(new THREE.CylinderGeometry(.03, .03, .02, 10), M.metal('#ddd', .3, .8)); sp.position.set(-4.5 + k * 1.3, HT - .01, -.6 - (k % 3) * 1.3); root.add(sp); }
  // 앞쪽 큰 화분(작은 나무)
  K.plant(root, -4.85, -.3, 1.25, '#9c6b4e');
}


// ───────── 검찰·경찰(2판): 팀별 「섬」 책상(마주 보기) + 팀장 책상(앞을 봄) + 진술인 의자 + 보호실 철창 + 조사실 문 ─────────
function policeIsland(root) {
  const L = 4.7; shell(root, this, L);
  pier(root, M.paint('#eef0f1'));
  const topM = M.wood('#ddc9a6', '#b49b74', .5), frameM = M.metal('#b9bdc2', .35, .7), whiteP = M.plastic('#f1f2f2', .45), pedM = M.wood('#d9c29c', '#ad9067', .55);
  const glassF = new THREE.MeshPhysicalMaterial({color: '#e3ecef', roughness: .45, transparent: true, opacity: .5, depthWrite: false});
  const steel = M.plastic('#b7bcc0', .5), steelD = M.plastic('#9ea4a9', .5);
  const paperCols = ['#f4f4f0', '#e9eef6', '#eef5ea', '#fbf2e2', '#f6e9ea'], binderCols = ['#2f5d9a', '#3d8c5a', '#c9a227', '#b03a2e', '#5b6a7a', '#7a4fa0', '#e8e4da'];
  // 책상 하나(자기 좌표: 사람은 -z를 봄, 의자는 +z 쪽). ry로 돌려 놓음: -π/2 = 사람이 +x를 봄, π/2 = -x, π = 카메라(+z)
  function desk(xc, zc, ry, w = 1.15, o = {}) {
    const g = K.group(root, xc, 0, zc, ry);
    box(g, w, .035, .72, topM, 0, .74, 0);
    for (const s2 of [-1, 1]) box(g, .04, .72, .66, frameM, s2 * (w / 2 - .03), .36, 0);
    box(g, w - .1, .5, .02, frameM, 0, .45, -.34);                                         // 앞가림판
    box(g, .42, .62, .6, pedM, w / 2 - .27, .32, 0);
    for (let d = 0; d < 3; d++) box(g, .38, .005, .02, M.metal('#999', .4, .6), w / 2 - .27, .18 + d * .19, .3);
    K.monitor(g, -.2, .757, -.27, 0, .52, 10); if (w > 1.1) K.monitor(g, .3, .757, -.25, -.25, .48, 11);
    K.keyboard(g, 0, .757, .1, 0);
    if (o.lamp !== false) K.deskLamp(g, -w / 2 + .1, .757, -.26, -.5);
    let y = .757; const px = -w / 2 + .3;
    for (let k = 0; k < 3 + Math.floor(K.R() * 6); k++) { const h = .02 + K.R() * .03; box(g, .3, h, .23, M.plastic(paperCols[k % 5], .9), px + (K.R() - .5) * .03, y + h / 2, .05 + (K.R() - .5) * .04, {ry: (K.R() - .5) * .14}); y += h; }
    if (K.R() < .65) cyl(g, .04, .1, M.plastic(['#ffffff', '#2f5d9a', '#c0392b'][Math.floor(K.R() * 3)], .4), w / 2 - .12, .81, .15);
    box(g, .18, .06, .2, M.plastic('#2b2d31', .5), w / 2 - .2, .787, -.12);                // 전화기
    if (o.radio) { box(g, .06, .14, .035, M.plastic('#1b1c1f', .5), w / 2 - .4, .83, .12); cyl(g, .006, .1, M.plastic('#1b1c1f', .5), w / 2 - .385, .95, .12); }   // 무전기
    if (o.plate) { const p = new THREE.Mesh(new THREE.PlaneGeometry(.3, .07), M.glow('#ffffff', K.textTex(o.plate, 512, 120, '#2a3442', '#f2f2f2', 70))); p.position.set(0, .8, -.37); p.rotation.y = Math.PI; g.add(p); box(g, .32, .09, .03, M.plastic('#2a3442', .4), 0, .8, -.35); }
    if (o.chair !== false) { const ch = K.officeChair(g, (K.R() - .5) * .12, .6, Math.PI + (K.R() - .5) * .45, o.chairCol || '#46494e');
      if (o.jacket) { box(ch, .5, .42, .05, M.fabric(o.jacket), 0, .74, -.28, {rx: -.08}); box(ch, .14, .3, .05, M.fabric(o.jacket), -.25, .58, -.25, {rz: .1}); } }
    return g;
  }
  function stool(x, z, ry, col = '#5d6f86') {   // 진술인 의자(다리 넷)
    const g = K.group(root, x, 0, z, ry); const m = M.metal('#8b9096', .35, .7);
    for (const [a, b] of [[-.19, -.18], [.19, -.18], [-.19, .18], [.19, .18]]) cyl(g, .012, .45, m, a, .225, b, {seg: 8});
    box(g, .44, .04, .42, M.plastic(col, .5), 0, .46, 0, {round: .015}); box(g, .42, .3, .03, M.plastic(col, .5), 0, .74, -.21, {round: .012, rx: -.08});
    for (const s2 of [-.19, .19]) cyl(g, .01, .3, m, s2, .6, -.2, {seg: 8});
  }
  // 섬 하나: 가운데 칸막이(앞뒤로 길게) + 양쪽에 마주 보는 책상 2개씩 + 맨 뒤 팀장 책상(카메라 쪽을 봄)
  function island(X, side) {
    const z0 = -.55, z1 = -2.95, zm = (z0 + z1) / 2, len = z0 - z1;
    box(root, .05, .98, len, whiteP, X, .49, zm); box(root, .015, .34, len, glassF, X, 1.15, zm, {shadow: false});
    box(root, .06, .03, len + .03, frameM, X, 1.33, zm);
    for (const z of [z0, zm, z1]) box(root, .07, 1.33, .04, frameM, X, .665, z);
    for (const [zc, i] of [[-1.15, 0], [-2.35, 1]]) {
      desk(X - .39, zc, -Math.PI / 2, 1.15, {radio: i === 0 && side < 0, jacket: i === 1 && side < 0 ? '#2b3346' : null});
      desk(X + .39, zc, Math.PI / 2, 1.15, {radio: i === 1 && side > 0, jacket: i === 0 && side > 0 ? '#3a3f47' : null, chairCol: '#3f4348'});
    }
    // 진술인 의자: 통로 쪽 책상 끝
    stool(X - side * 1.0, -.25, Math.PI + side * .25);
  }
  island(-3.0, -1); island(3.0, 1);
  // 팀장 책상: 섬 뒤쪽 가운데 가까이, 카메라(들어오는 사람) 쪽을 봄
  for (const x of [-1.95, 1.95]) desk(x, -3.6, Math.PI, 1.6, {plate: '팀장', chairCol: '#2c2f34', lamp: false});
  // ── 왼쪽 옆벽: 철제 서류함 + 위에 상자, 정수기 / 오른쪽 옆벽: 기둥과 선반, 겉옷 걸이(형광 조끼)
  for (let i = 0; i < 4; i++) { const z = -.75 - i * .52;
    box(root, .46, 1.32, .5, steel, -HX + .25, .66, z); for (let d = 0; d < 4; d++) { box(root, .01, .3, .46, steelD, -HX + .485, .17 + d * .32, z); box(root, .012, .025, .14, M.metal('#777', .4, .6), -HX + .495, .26 + d * .32, z); }
    if (i % 2 === 0) K.cardboard(root, .4, .26, .44, -HX + .25, 1.32, z, 0, i); else for (let k = 0; k < 5; k++) box(root, .26, .28, .055, M.plastic(binderCols[(k + i) % 7], .7), -HX + .25, 1.46, z - .14 + k * .065); }
  box(root, .32, 1.05, .32, M.plastic('#f3f4f4', .4), -HX + .22, .525, -2.95); cyl(root, .13, .36, M.plastic('#cfe3f2', .15), -HX + .22, 1.23, -2.95);   // 정수기
  const pst = new THREE.Mesh(new THREE.PlaneGeometry(.62, .42), M.glow('#ffffff', K.textTex('전화로 돈 요구 = 사기', 900, 610, '#fdf3e1', '#b45309', 92))); pst.position.set(4.72, 2.18, -L + .02); root.add(pst);
  // 옆벽 철제 선반: 바인더 + 맨 위 상자
  { const x = HX - .19, za = -1.0, zb = -2.7, zm = (za + zb) / 2, len = za - zb;
    for (const z of [za, zb]) box(root, .36, 2.0, .03, M.metal('#8d949b', .4, .6), x, 1.0, z);
    for (let r = 0; r < 4; r++) { box(root, .36, .02, len, M.metal('#c4c8cc', .4, .5), x, .4 + r * .5, zm); for (let k = 0; k < Math.floor(len / .07) - 1; k++) box(root, .26, .3 + K.R() * .04, .055, M.plastic(binderCols[(k + r * 2) % 7], .7), x, .4 + r * .5 + .17, za - .07 - k * .07); }
    K.cardboard(root, .34, .3, .5, x, 2.01, -1.35, .06, 3); K.cardboard(root, .32, .26, .44, x, 2.01, -1.95, -.1, 4); K.cardboard(root, .3, .22, .4, x, 2.31, -1.4, .12, 5); }
  // 겉옷 걸이(오른쪽 구석): 형광 조끼 + 남색 점퍼
  { const x = HX - .4, z = -3.05, m = M.metal('#55595e', .4, .6), g = K.group(root, x, 0, z, -Math.PI / 2 + .35);
    cyl(g, .02, 1.8, m, 0, .9, 0, {seg: 10}); cyl(g, .22, .02, m, 0, .01, 0, {seg: 16}); for (const s2 of [-1, 1]) cyl(g, .008, .14, m, s2 * .06, 1.74, .04, {rx: .9, seg: 6});
    box(g, .46, .72, .12, M.fabric('#26314a'), 0, 1.32, -.06, {round: .03});
    const vest = new THREE.MeshStandardMaterial({color: '#9fd000', roughness: .95}), refl = M.metal('#d6dadd', .25, .6);
    for (const s2 of [-1, 1]) { box(g, .19, .5, .03, vest, s2 * .105, 1.33, .05, {rz: s2 * .04}); box(g, .07, .16, .03, vest, s2 * .12, 1.64, .05); for (const yy of [1.2, 1.4]) box(g, .19, .035, .032, refl, s2 * .105, yy, .052, {rz: s2 * .04}); }
  }
  // ── 뒤 벽 왼쪽: 보호실 철창
  const cz = -3.0, cx1 = -3.6;
  const bar = M.metal('#9aa6b1', .35, .7);
  for (let x = -5.2; x < cx1; x += .13) cyl(root, .014, 2.62, bar, x, 1.31, cz, {seg: 8});
  for (let z = cz; z > -L; z -= .13) cyl(root, .014, 2.62, bar, cx1, 1.31, z, {seg: 8});
  for (const yy of [.12, 1.1, 2.6]) { box(root, cx1 + 5.27, .05, .05, bar, (cx1 - 5.27) / 2, yy, cz); box(root, .05, .05, L + cz, bar, cx1, yy, (cz - L) / 2); }
  box(root, .9, .05, .05, M.metal('#7d8a96', .35, .7), -4.6, 1.15, cz + .03); box(root, .12, .2, .08, M.metal('#555', .4, .7), -4.22, 1.05, cz + .04);
  box(root, 1.1, .42, .4, M.plastic('#a7adb3', .6), -4.7, .21, -L + .3);
  K.wallPlane(root, cx1 + HX, HT, M.paint('#c3c8cc'), (cx1 - HX) / 2, HT / 2, -L + .005);
  box(root, HX + cx1 - .02, .01, L + cz - .02, M.plastic('#9da3a8', .8), (cx1 - HX) / 2, .005, (cz - L) / 2, {shadow: false});
  const cp = new THREE.Mesh(new THREE.PlaneGeometry(.5, .16), M.glow('#ffffff', K.textTex('보호실', 512, 164, '#f4f4f1', '#2d3238', 92))); cp.position.set(-4.9, 2.42, cz + .04); root.add(cp);
  // ── 뒤 벽 가운데 왼쪽: 팀장 뒤 상황판 + 표어 띠 + 수납장
  const ban = new THREE.Mesh(new THREE.PlaneGeometry(2.3, .29), M.glow('#ffffff', K.textTex('시민의 안전을 먼저 생각합니다', 2048, 256, '#2a5db0', '#ffffff', 128)));
  ban.position.set(-2.3, 2.3, -L + .02); root.add(ban);
  { const wx = -2.35; box(root, 1.5, .85, .03, M.plastic('#f7f8f8', .3), wx, 1.62, -L + .02); box(root, 1.54, .89, .02, M.metal('#b0b5ba', .35, .7), wx, 1.62, -L + .01);
    for (let r = 0; r < 4; r++) box(root, 1.4, .006, .005, M.plastic('#9fb3c8', .6), wx, 1.37 + r * .17, -L + .037);
    for (let k = 0; k < 10; k++) { box(root, .16 + K.R() * .06, .13, .004, M.plastic(paperCols[k % 5], .9), wx - .55 + (k % 5) * .27, 1.42 + Math.floor(k / 5) * .32 + K.R() * .04, -L + .039, {rz: (K.R() - .5) * .1}); cyl(root, .014, .01, M.plastic(['#c0392b', '#2f5d9a', '#d4a017'][k % 3], .5), wx - .55 + (k % 5) * .27, 1.48 + Math.floor(k / 5) * .32, -L + .044, {rx: Math.PI / 2, seg: 10}); } }
  for (const [x0, x1] of [[4.25, 5.2]]) {
    box(root, x1 - x0, 1.8, .4, M.plastic('#eff0ef', .45), (x0 + x1) / 2, .9, -L + .22);
    for (let r = 0; r < 3; r++) for (let k = 0; k < Math.floor((x1 - x0) / .065); k++) box(root, .055, .26 + K.R() * .05, .3, M.plastic(binderCols[(k + r * 3) % 7], .7), x0 + .05 + k * .065, .95 + r * .32 + .14, -L + .4);
    box(root, x1 - x0 - .04, 1.0, .01, M.glass(), (x0 + x1) / 2, 1.38, -L + .43, {shadow: false});
  }
  // 시계
  cyl(root, .16, .03, M.plastic('#ffffff', .4), 2.0, 2.62, -L + .03, {rx: Math.PI / 2, seg: 32}); box(root, .012, .1, .005, M.plastic('#222', .5), 2.0, 2.65, -L + .05); box(root, .07, .012, .005, M.plastic('#222', .5), 2.03, 2.62, -L + .05);
  // ── 뒤 벽 오른쪽: 방범 창(팀장 뒤) + 조사실 문
  windowBand(root, 1.15, 2.85, 1.1, 2.4, -L + .06, .25, 'city');
  for (let x = 1.2; x < 2.85; x += .1) box(root, .012, 1.3, .012, M.metal('#6d757c', .4, .6), x, 1.75, -L + .14);
  box(root, 1.0, 2.15, .06, M.plastic('#8b98a6', .45), 3.55, 1.075, -L + .03); box(root, 1.1, 2.22, .04, M.metal('#6f7780', .4, .6), 3.55, 1.11, -L + .01);
  box(root, .3, .22, .02, M.glass(), 3.55, 1.6, -L + .07, {shadow: false}); box(root, .14, .03, .05, M.metal('#ccc', .3, .8), 3.2, 1.02, -L + .08);
  const dp = new THREE.Mesh(new THREE.PlaneGeometry(.42, .13), M.glow('#ffffff', K.textTex('조사실', 512, 158, '#2d3238', '#ffffff', 90))); dp.position.set(3.55, 1.88, -L + .065); root.add(dp);
  // ── 천장: 가로 보, 매단 긴 조명, 천장 에어컨, 걸이 팀 표지, 스프링클러
  box(root, HX * 2, .28, .4, M.paint('#ececea'), 0, HT - .14, -2.95);
  for (const z of [-1.5, -2.4, -3.85]) for (const x of [-3.6, -1.6, 1.6, 3.6]) {
    box(root, 1.25, .06, .16, M.metal('#cfd2d5', .4, .6), x, HT - .34, z); const lp = new THREE.Mesh(new THREE.PlaneGeometry(1.2, .12), M.glow('#fffcf2')); lp.rotation.x = Math.PI / 2; lp.position.set(x, HT - .372, z); root.add(lp);
    for (const s2 of [-.5, .5]) cyl(root, .005, .3, M.metal('#aaa'), x + s2, HT - .16, z, {seg: 6});
  }
  for (const [x, z] of [[-3.0, -1.95], [3.0, -3.5]]) {
    box(root, .9, .06, .9, M.plastic('#f2f2f0', .5), x, HT - .03, z); box(root, .56, .065, .56, M.plastic('#cfd1d1', .6), x, HT - .03, z);
    for (let k = 0; k < 6; k++) box(root, .5, .005, .012, M.plastic('#8f9496', .6), x, HT - .066, z - .2 + k * .08);
  }
  for (const [x, t] of [[-1.95, '수사 1팀'], [1.95, '수사 2팀']]) {
    const z = -.9;
    const sg = new THREE.Mesh(new THREE.PlaneGeometry(.8, .3), M.glow('#ffffff', K.textTex(t, 800, 300, '#ffffff', '#1f4f9a', 130))); sg.position.set(x, 2.38, z + .01); root.add(sg);
    box(root, .84, .34, .02, M.plastic('#2a5db0', .5), x, 2.38, z - .005);
    for (const s2 of [-.3, .3]) cyl(root, .004, HT - 2.55, M.metal('#aaa'), x + s2, (HT + 2.55) / 2, z, {seg: 6});
  }
  for (let k = 0; k < 8; k++) { const sp = new THREE.Mesh(new THREE.CylinderGeometry(.03, .03, .02, 10), M.metal('#ddd', .3, .8)); sp.position.set(-4.5 + k * 1.3, HT - .01, -.6 - (k % 3) * 1.3); root.add(sp); }
  K.plant(root, -4.85, -.3, 1.25, '#9c6b4e');
}

export const THEMES = {
  pros: {name: '검찰·경찰', job: '수사관', floor: 'office', wall: '#eceeef', skirt: '#8a8e93', suit: 0x1f2a44, build: policeIsland, depth: 4.7},
  pros_corridor: {name: '검찰·경찰', job: '수사관', floor: 'gray', wall: '#e4e4e0', skirt: '#7c7f84', suit: 0x1f2a44, build: pros, depth: 1.9},
  bank: {name: '은행·대출', job: '은행 직원', floor: 'porcelain', wall: '#e8e6e1', back: '#efeeea', skirt: '#8e9092', suit: 0x23304d, build: bank, depth: 3.3},
  card: {name: '카드사', job: '카드사 직원', floor: 'carpet', wall: '#e6e1d7', skirt: '#77736c', suit: 0x3a3f4a, build: card, depth: 4.4},
  deli: {name: '택배·등기', job: '배송 기사', floor: 'concrete', wall: '#d9dcdc', ceil: '#d6d8d8', skirt: '#8f9496', suit: 0x2f3e4e, build: deli, depth: 4.8},
  pub: {name: '공공기관', job: '공공기관 직원', floor: 'beige', wall: '#ebe8e1', skirt: '#a69e89', suit: 0x2c3b55, build: pub, depth: 3.5},
};
export {shell};
