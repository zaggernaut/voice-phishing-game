# Unity Smart Merge(UnityYAMLMerge) 를 이 저장소의 git 에 연결한다. 컴퓨터마다 한 번만. (Windows PowerShell)
# 사용: 저장소 폴더에서  powershell -ExecutionPolicy Bypass -File tools\setup-unity-merge.ps1
git lfs install
$found = Get-ChildItem "C:\Program Files\Unity\Hub\Editor\*\Editor\Data\Tools\UnityYAMLMerge.exe" -ErrorAction SilentlyContinue | Select-Object -Last 1
if (-not $found) { Write-Host "UnityYAMLMerge 를 찾지 못했어요. Unity Hub 로 Unity 6 를 먼저 설치해 주세요."; exit 1 }
$path = $found.FullName -replace '\\', '/'
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "`"$path`" merge -p %O %B %A %A"
git config merge.unityyamlmerge.recursive binary
Write-Host "연결 완료: $path"
