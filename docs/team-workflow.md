> **11/23부터 Unity로 진행합니다. 지금 규칙은 [CONTRIBUTING.md](../CONTRIBUTING.md)를 보세요.** 아래는 예전 React 시험판(game/) 때 규칙입니다.

# 3인 Feature Branch 협업

main은 실행 가능한 코드만 유지합니다. 직접 push하지 않고 PR로 통합합니다.
A: feature/main-menu / B: feature/game-scene / C: feature/navigation.
초기 세 브랜치는 같은 main에서 시작합니다. 후속 작업은 최신 main에서 새 짧은 feature 브랜치를 만듭니다.

## 각자 시작
README의 clone·설치 후 저장소 루트에서 본인 브랜치를 선택합니다.

```sh
git fetch origin
git switch --track origin/feature/main-menu
```

B와 C는 마지막 브랜치명을 본인 담당으로 바꿉니다. 이미 로컬에 있으면 git switch 브랜치명만 사용합니다.
작업 전 git fetch origin 후 git merge origin/main으로 최신 통합 내용을 반영합니다.
공통 파일(App.tsx, package.json, lockfile, 공통 컴포넌트)은 C와 먼저 조율합니다.
각 화면은 자기 폴더 안에서 개발하고 기본 export 컴포넌트로 전달합니다.

## PR과 병합
```sh
git add 변경한파일경로
git commit -m "feat: 메인 화면 구현"
git push -u origin HEAD
```

GitHub의 Compare & pull request에서 base를 main으로 선택합니다.
목적, 변경 화면, 실행 확인, 스크린샷, Figma 링크를 양식에 작성합니다.
다른 팀원 1명이 리뷰하고 lint/build 성공 후 Squash and merge합니다.
초기 담당 브랜치는 데모까지 유지하고, 이후 작업 단위 브랜치는 병합 후 삭제합니다.
병합 후 다른 담당자는 origin/main을 자신의 브랜치에 merge합니다.
충돌은 파일 담당자와 함께 해결하고 다시 lint/build합니다. 공유 브랜치 force push는 하지 않습니다.

## 비밀 정보와 보호 규칙
.env와 API 키, 개인정보, 실제 통화 녹음은 커밋하지 않습니다.
키가 유출되면 파일 삭제만 하지 말고 즉시 키를 폐기·재발급합니다.
main 보호 권장: PR 필수, 승인 1명, lint-build 필수, force push 금지.
Private 저장소의 강제 보호 기능은 계정 요금제에 따라 제한될 수 있습니다.
보호 설정 적용 여부는 GitHub Settings에서 확인합니다.
