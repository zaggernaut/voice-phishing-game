# AI 음성 기반 보이스피싱 예방 시리어스 게임

3인 캡스톤 팀의 PC 웹 게임. 중간데모용 메인 → 스테이지 선택 → Stage 01 안내 → 거실 화면을 제공합니다.

## 시작
Node.js 22.22.3 이상(22 계열 권장), npm, Git이 필요합니다.
저장소 소유자가 Settings → Collaborators에서 팀원을 초대한 뒤 각자 초대를 수락합니다.

```sh
git clone https://github.com/zaggernaut/voice-phishing-game.git
cd voice-phishing-game
nvm use
cd game
npm ci
npm run dev
```

터미널에 표시된 로컬 주소를 브라우저에서 엽니다.
검증: `npm run lint`, `npm run build`. 빌드 확인: `npm run preview`.
nvm을 쓰지 않으면 해당 Node 버전을 직접 설치합니다.

## 구조와 기술
React + TypeScript + Vite. 고정 시점 배경과 클릭 UI에 적합합니다.
3D 이동이나 복잡한 물리 구현이 필요해지면 게임 엔진을 별도 검토합니다.
추가 라우팅·전역 상태 라이브러리는 아직 도입하지 않습니다. 구현 범위는 [데모 안내](docs/demo-implementation.md)를 참고합니다.

- game/src/screens/: main-menu, stage-select(A), quest-intro, living-room(B)
- game/src/components/: 공통 UI(C)
- game/src/assets/: 번들에 포함할 이미지와 Figma 내보내기
- game/src/data/: 스테이지·퀘스트 데이터
- game/src/state/: 향후 화면 전환·게임 상태(C)
- prototype/: 실험 공간, 현재 실행 프로젝트 없음
- docs/: 디자인·범위·협업 규칙
- .github/: PR 양식 및 자동 lint/build

상세 규칙은 [협업 안내](docs/team-workflow.md), [범위와 디자인](docs/README.md)을 참고합니다.
환경 설정 예시는 game/.env.example이며 필요한 경우 .env.local로 복사합니다.
VITE_ 환경 변수는 공개됩니다. ElevenLabs 키는 향후 서버에서만 보관하며 이 프로젝트에 넣지 않습니다.

## Stage 01 First Playable
전체 플레이 및 테스트 방법: [First Playable 안내](docs/first-playable.md). game에서 npm test로 게임 상태와 결과 판정을 검증합니다.
