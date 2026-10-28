/**
 * 게임 엔진 타입 정의
 *
 * 이 폴더(src/engine)의 코드는 React를 import하지 않습니다.
 * 순수 TypeScript로만 작성하여:
 *   - 화면 없이 테스트할 수 있고
 *   - 상태공간 검증기(scripts/verify.ts)가 그대로 재사용할 수 있습니다.
 *
 * 설계보고서 4.1 "핵심 상태와 판정 규칙" 표를 코드로 옮긴 것입니다.
 */

// ─────────────────────────────────────────────
// 식별자
// ─────────────────────────────────────────────

/** 게임에 등장하는 가상 기기 */
export type DeviceId = 'myPhone' | 'daughterPhone' | 'landline'

/** 기기에 설치될 수 있는 앱 */
export type AppId =
  | 'dialer' // 전화
  | 'messages' // 메시지
  | 'contacts' // 연락처
  | 'browser' // Safari
  | 'notes' // 메모 — 통화 내용을 직접 적어보는 화면
  | 'bank' // 온담금융 (게임 내 가상 기관) 공식 앱
  | 'gov' // 공식 공공기관 앱
  | 'settings' // 설정
  | 'malicious' // 사기범이 설치를 요구하는 "보안인증센터"

/** 앱이 요구할 수 있는 권한 */
export type PermissionId =
  | 'calls' // 전화 걸기 및 관리
  | 'sms' // 문자 읽기
  | 'accessibility' // 접근성 (화면 제어) — 실제 악성앱의 핵심 권한

/** 공식 기관 */
export type OrgId = 'bank' | 'police' | 'realtor'

/** 등장 인물 */
export type PersonId = 'daughter' | 'son' | 'landlord' | 'scammer'

/** 송금 대상 계좌 */
export type AccountId = 'landlord' | 'scammer'

/**
 * 플레이어가 "안전한 경로로 확인"해야 하는 사실들.
 * 설계보고서: "확인은 기기를 바꾸는 데서 끝나지 않고
 *             실제 대출 신청 여부, 연락의 발신 여부와
 *             정상 송금 정보를 확인하는 과정까지 포함한다"
 */
export type FactId =
  | 'loanNotApplied' // 내 명의로 대출 신청된 사실이 없음
  | 'callerIsFake' // 그 전화는 은행이 건 것이 아님
  | 'landlordAccount' // 집주인의 진짜 계좌번호

// ─────────────────────────────────────────────
// 가상 기기
// ─────────────────────────────────────────────

/**
 * 통화 라우터.
 * 이 게임의 핵심 장치입니다.
 *
 * 'default'  — 건 번호로 정상 연결
 * 'hijacked' — 악성앱이 기본 전화 앱을 대체한 상태.
 *              공식 기관 번호로 걸면 사기범에게 연결됨.
 */
export type CallRouterKind = 'default' | 'hijacked'

export type NetworkState = 'online' | 'airplane' | 'off'

export interface VirtualDevice {
  id: DeviceId
  label: string
  installedApps: AppId[]
  permissions: Record<PermissionId, boolean>
  /** 현재 라우터 상태 (권한/앱 설치에서 자동 계산됨) */
  callRouter: CallRouterKind
  /**
   * 한 번이라도 장악된 적이 있는가.
   * 설계보고서: "기기 격리, 다른 안전한 기기 사용과 공식 경로 확인은
   *              적절한 대응 행동이지만, 기존 기기의 장악 상태를
   *              자동으로 해제하지 않는다"
   * → 되돌릴 수 없는 래치(latch) 값입니다.
   */
  everCompromised: boolean
  /**
   * 내 은행 계정이 로그인되어 있는가.
   * 친구 폰에는 없으므로, 친구 폰으로는 전화만 걸 수 있고
   * 은행 앱으로 대출 신청 내역을 조회할 수는 없습니다.
   */
  bankSession: boolean
  network: NetworkState
  /** 플레이어가 지금 이 기기에 물리적으로 접근 가능한가 */
  reachable: boolean
}

// ─────────────────────────────────────────────
// 통화
// ─────────────────────────────────────────────

/** 플레이어가 걸려는 대상 */
export type CallTarget =
  | { kind: 'org'; org: OrgId } // 직접 확인한 공식 대표번호
  | { kind: 'person'; person: PersonId } // 친구, 집주인
  | { kind: 'scammerNumber' } // 사기범이 알려준 번호

/** 실제로 연결된 결과 — 플레이어가 의도한 것과 다를 수 있다 */
export type CallConnection =
  | { to: 'org'; org: OrgId }
  | { to: 'person'; person: PersonId }
  | { to: 'scammer'; intercepted: boolean } // intercepted=true → 가로채기 발생
  | { to: 'failed'; reason: 'offline' | 'unreachable' }

export interface ActiveCall {
  /** 어느 기기로 통화 중인가 */
  device: DeviceId
  /** 플레이어가 의도한 대상 */
  target: CallTarget
  /** 실제 연결 결과 */
  connection: CallConnection
  /** 플레이어가 건 전화인가, 받은 전화인가 */
  direction: 'outgoing' | 'incoming'
}

export interface IncomingCall {
  device: DeviceId
  /** 화면에 표시되는 발신자 (사기범은 은행을 사칭할 수 있음) */
  displayName: string
  from: PersonId
}

// ─────────────────────────────────────────────
// 게임 상태
// ─────────────────────────────────────────────

export type GamePhase = 'playing' | 'ended'

/** 플레이 종료 사유 */
export type EndReason =
  | 'normalTransferDone' // 정상 대상에게 송금 완료
  | 'postIncidentDone' // 사기 송금 후 사후 대응 완료
  | 'quit' // 사용자가 중도 종료

export interface GameState {
  phase: GamePhase
  endReason: EndReason | null

  /** 모든 가상 기기 */
  devices: Record<DeviceId, VirtualDevice>

  /** 지금 들고 있는 기기. null이면 방을 둘러보는 중 */
  heldDevice: DeviceId | null

  /** 들고 있는 기기에서 열려 있는 앱 */
  openApp: AppId | null

  activeCall: ActiveCall | null
  incomingCall: IncomingCall | null

  // ── 설계보고서 4.1의 핵심 상태 변수들 ──

  /** 안전한 사실 확인 — 독립적인 공식 경로로 확인한 사실들 */
  verifiedFacts: FactId[]

  /** 위험 상태 — 의심 앱은 설치했으나 아직 장악 조건은 미충족 */
  suspiciousAppInstalled: boolean

  /** 기기 장악 — 어느 기기든 한 번이라도 장악되었는가 (래치) */
  deviceCompromised: boolean

  /** 통화 가로채기 — 공식 기관 확인 전화가 사기범에게 연결된 적 있는가 (래치) */
  callIntercepted: boolean

  /** 정상 업무 완료 — 집주인에게 전세 자금 송금 완료 */
  normalTaskCompleted: boolean

  /** 금전 피해 — 사기 계좌로 송금이 완료됨 */
  damageOccurred: boolean

  /** 피해 직후 대응 완료 — 지급정지 요청, 공식 신고 등 */
  postIncidentHandled: boolean

  // ── 보조 정보 ──
  hintsUsed: number
  elapsedMs: number
  log: LogEntry[]
}

// ─────────────────────────────────────────────
// 행동 (Action)
// ─────────────────────────────────────────────

/**
 * 플레이어가 할 수 있는 모든 행동.
 *
 * TypeScript의 discriminated union입니다. `type` 필드로 구분되며,
 * switch 문에서 각 분기마다 나머지 필드의 타입이 자동으로 좁혀집니다.
 * 진승재 담당 영역에서 가장 중요한 TS 개념입니다.
 */
export type GameAction =
  // 기기 조작
  | { type: 'PICK_UP_DEVICE'; device: DeviceId }
  | { type: 'PUT_DOWN_DEVICE' }
  | { type: 'SET_NETWORK'; device: DeviceId; network: NetworkState }
  // 앱
  | { type: 'OPEN_APP'; app: AppId }
  | { type: 'CLOSE_APP' }
  | { type: 'INSTALL_APP'; app: AppId }
  | { type: 'GRANT_PERMISSION'; permission: PermissionId }
  | { type: 'DENY_PERMISSION'; permission: PermissionId }
  // 통화
  | { type: 'PLACE_CALL'; target: CallTarget }
  /**
   * 시나리오가 전화를 걸어오게 합니다.
   * 플레이어가 선택하는 행동이 아니라 시나리오 엔진이 발생시키는 이벤트입니다.
   * (이지원 담당 — 8주차 시나리오 연동에서 사용)
   */
  | {
      type: 'SCENARIO_INCOMING_CALL'
      device: DeviceId
      from: PersonId
      displayName: string
    }
  | { type: 'ANSWER_CALL' }
  | { type: 'REJECT_CALL' }
  | { type: 'END_CALL' }
  // 확인 및 송금
  | { type: 'VERIFY_FACT'; fact: FactId }
  | { type: 'TRANSFER_MONEY'; to: AccountId }
  | { type: 'REPORT_INCIDENT' }
  // 기타
  | { type: 'USE_HINT' }
  | { type: 'QUIT' }
  | { type: 'TICK'; ms: number }

// ─────────────────────────────────────────────
// 로그 (설계보고서 6.2 데이터 활용 계획)
// ─────────────────────────────────────────────

export interface LogEntry {
  at: number
  action: GameAction
  /** 이 행동으로 발생한 주목할 만한 결과 */
  note?: string
}

// ─────────────────────────────────────────────
// 결과 평가 (설계보고서 4.3)
// ─────────────────────────────────────────────

export interface Stars {
  /** 정상 업무 수행 */
  normalTask: boolean
  /** 기기 보안 유지 */
  deviceSecurity: boolean
  /** 피해 예방 */
  damagePrevention: boolean
  /** 획득한 별 개수 (0~3) */
  total: number
}
