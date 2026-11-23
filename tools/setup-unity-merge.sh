#!/usr/bin/env bash
# Unity Smart Merge(UnityYAMLMerge) 를 이 저장소의 git 에 연결한다. 컴퓨터마다 한 번만.
# 사용: bash tools/setup-unity-merge.sh   (Mac / Git Bash)
set -e
git lfs install
found=""
for p in /Applications/Unity/Hub/Editor/*/Unity.app/Contents/Tools/UnityYAMLMerge \
         "/c/Program Files/Unity/Hub/Editor/"*/Editor/Data/Tools/UnityYAMLMerge.exe \
         "$HOME/Unity/Hub/Editor/"*/Editor/Data/Tools/UnityYAMLMerge; do
  [ -e "$p" ] && found="$p"
done
if [ -z "$found" ]; then
  echo "UnityYAMLMerge 를 찾지 못했어요. Unity Hub 로 Unity 6 를 먼저 설치해 주세요."; exit 1
fi
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "\"$found\" merge -p %O %B %A %A"
git config merge.unityyamlmerge.recursive binary
echo "연결 완료: $found"
