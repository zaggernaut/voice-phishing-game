# ============================================================
#  프로젝트 구조 정리 스크립트 (1회용)
#
#  하는 일
#   1. game/ 안의 빈 스캐폴드(팀원이 만든 템플릿)를 치움
#   2. 레포 루트에 있던 우리 프로젝트를 game/ 안으로 옮김
#   3. 더 이상 쓰지 않는 옛 파일들을 삭제
#   4. 루트의 node_modules 제거 (game/ 에서 다시 설치해야 함)
#
#  왜 필요한가
#   팀의 CI(.github/workflows/ci.yml)가 game/ 폴더에서만
#   npm ci → lint → build 를 돌리도록 돼 있습니다.
#   코드가 루트에 있으면 검사 대상에서 빠집니다.
#
#  실행 방법 (프로젝트 폴더에서)
#   powershell -ExecutionPolicy Bypass -File .\restructure.ps1
# ============================================================

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

Write-Host ""
Write-Host "프로젝트 구조를 정리합니다..." -ForegroundColor Cyan
Write-Host "위치: $PSScriptRoot"
Write-Host ""

# ── 안전 확인 ───────────────────────────────────────────────
if (-not (Test-Path 'game')) {
    throw "game 폴더가 없습니다. 레포 루트에서 실행하세요."
}
if (-not (Test-Path 'src')) {
    Write-Host "루트에 src 폴더가 없습니다. 이미 정리된 것 같습니다." -ForegroundColor Yellow
    exit 0
}

# ── 1. game/ 안의 템플릿 제거 ────────────────────────────────
Write-Host "[1/4] game/ 안의 빈 스캐폴드 제거" -ForegroundColor Green

$scaffold = @(
    'game\src', 'game\public',
    'game\package.json', 'game\package-lock.json', 'game\index.html',
    'game\vite.config.ts', 'game\tsconfig.json', 'game\tsconfig.app.json',
    'game\tsconfig.node.json', 'game\.oxlintrc.json', 'game\.env.example',
    'game\README.md', 'game\.gitignore'
)
foreach ($p in $scaffold) {
    if (Test-Path $p) {
        Remove-Item -Recurse -Force $p
        Write-Host "      제거: $p"
    }
}

# ── 2. 우리 프로젝트를 game/ 으로 이동 ───────────────────────
Write-Host "[2/4] 프로젝트를 game/ 으로 이동" -ForegroundColor Green

$move = @(
    'src', 'public', 'scripts',
    'index.html', 'vite.config.ts',
    'tsconfig.json', 'tsconfig.app.json', 'tsconfig.node.json',
    'package.json', 'package-lock.json',
    '.oxlintrc.json', '.env.example'
)
foreach ($p in $move) {
    if (Test-Path $p) {
        Move-Item -Path $p -Destination 'game\' -Force
        Write-Host "      이동: $p  ->  game\$p"
    }
}

# ── 3. 더 이상 쓰지 않는 옛 파일 제거 ────────────────────────
# 세로형 모바일 레이아웃 시절의 화면들입니다.
# 지금은 GameStage + RoomScene + ResultScreen 으로 대체됐습니다.
Write-Host "[3/4] 사용하지 않는 옛 파일 제거" -ForegroundColor Green

$dead = @(
    'game\src\ui\shell',          # AppShell.tsx, GameView.tsx
    'game\src\ui\result',         # ResultView.tsx
    'game\src\ui\room\RoomView.tsx'
)
foreach ($p in $dead) {
    if (Test-Path $p) {
        Remove-Item -Recurse -Force $p
        Write-Host "      제거: $p"
    }
}

# ── 4. node_modules 정리 ────────────────────────────────────
Write-Host "[4/4] 루트 node_modules 제거 (game/ 에서 재설치 필요)" -ForegroundColor Green
if (Test-Path 'node_modules') {
    Remove-Item -Recurse -Force 'node_modules'
    Write-Host "      제거: node_modules"
}

# ── 완료 ────────────────────────────────────────────────────
Write-Host ""
Write-Host "정리 완료." -ForegroundColor Cyan
Write-Host ""
Write-Host "다음 순서로 진행하세요:" -ForegroundColor White
Write-Host ""
Write-Host "  cd game"
Write-Host "  npm install"
Write-Host "  npm run lint"
Write-Host "  npm run build"
Write-Host "  npm run dev        (브라우저에서 확인)"
Write-Host ""
Write-Host "확인되면:" -ForegroundColor White
Write-Host ""
Write-Host "  cd .."
Write-Host "  git switch -c feat/stage01"
Write-Host "  git add -A"
Write-Host '  git commit -m "feat: Stage 01 평범한 오후 구현"'
Write-Host "  git push -u origin feat/stage01"
Write-Host ""
