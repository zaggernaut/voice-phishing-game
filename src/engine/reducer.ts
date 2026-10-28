/**
 * 상태 전이 함수.
 *
 * reduce(state, action) -> 새로운 state
 *
 * 규칙:
 *   1. 순수 함수입니다. 인자를 변경하지 않고 새 객체를 반환합니다.
 *   2. 바깥 세계(화면, 네트워크, 시간)를 건드리지 않습니다.
 *   3. 따라서 같은 입력은 항상 같은 출력을 냅니다.
 *      → 테스트와 상태공간 검증기가 가능해집니다.
 *
 * "분기를 관리하지 말고 상태를 관리한다"가 이 파일의 설계 원칙입니다.
 * 플레이어가 어떤 순서로 행동하든, 결과는 현재 상태와 행동만으로 결정됩니다.
 */

import { refreshDevice, routeCall } from './devices.ts'
import type {
  CallConnection,
  DeviceId,
  GameAction,
  GameState,
  LogEntry,
  VirtualDevice,
} from './types.ts'

// ─────────────────────────────────────────────
// 보조 함수
// ─────────────────────────────────────────────

function withLog(state: GameState, action: GameAction, note?: string): GameState {
  const entry: LogEntry = { at: state.elapsedMs, action, note }
  return { ...state, log: [...state.log, entry] }
}

function updateDevice(
  state: GameState,
  id: DeviceId,
  change: (d: VirtualDevice) => VirtualDevice,
): GameState {
  const updated = refreshDevice(change(state.devices[id]))
  return {
    ...state,
    devices: { ...state.devices, [id]: updated },
    // 어느 기기든 한 번 장악되면 전역 플래그가 켜집니다 (래치)
    deviceCompromised: state.deviceCompromised || updated.everCompromised,
  }
}

function describeConnection(c: CallConnection): string {
  switch (c.to) {
    case 'org':
      return `공식 기관(${c.org})에 정상 연결`
    case 'person':
      return `${c.person}에게 연결`
    case 'scammer':
      return c.intercepted
        ? '★ 통화 가로채기 발생 — 공식 기관에 걸었으나 사기범에게 연결됨'
        : '사기범에게 연결'
    case 'failed':
      return `연결 실패 (${c.reason})`
  }
}

// ─────────────────────────────────────────────
// 메인 리듀서
// ─────────────────────────────────────────────

export function reduce(state: GameState, action: GameAction): GameState {
  // 종료된 플레이는 더 이상 변하지 않습니다 (TICK 제외)
  if (state.phase === 'ended' && action.type !== 'TICK') {
    return state
  }

  switch (action.type) {
    // ── 시간 ──
    case 'TICK':
      return { ...state, elapsedMs: state.elapsedMs + action.ms }

    // ── 기기 조작 ──
    case 'PICK_UP_DEVICE': {
      const device = state.devices[action.device]
      if (!device.reachable) return state
      return withLog(
        { ...state, heldDevice: action.device, openApp: null },
        action,
        `${device.label}을(를) 집어들었다`,
      )
    }

    case 'PUT_DOWN_DEVICE':
      return withLog({ ...state, heldDevice: null, openApp: null }, action)

    case 'SET_NETWORK': {
      const next = updateDevice(state, action.device, (d) => ({
        ...d,
        network: action.network,
      }))
      // 통화 중이던 기기를 꺼면 통화가 끊깁니다
      const callOnThisDevice = state.activeCall?.device === action.device
      const shouldDropCall = callOnThisDevice && action.network !== 'online'
      return withLog(
        { ...next, activeCall: shouldDropCall ? null : next.activeCall },
        action,
        `${state.devices[action.device].label} 네트워크: ${action.network}`,
      )
    }

    // ── 앱 ──
    case 'OPEN_APP': {
      if (!state.heldDevice) return state
      const device = state.devices[state.heldDevice]
      if (!device.installedApps.includes(action.app)) return state
      return withLog({ ...state, openApp: action.app }, action)
    }

    case 'CLOSE_APP':
      return withLog({ ...state, openApp: null }, action)

    case 'INSTALL_APP': {
      if (!state.heldDevice) return state
      const device = state.devices[state.heldDevice]
      if (device.installedApps.includes(action.app)) return state

      const next = updateDevice(state, state.heldDevice, (d) => ({
        ...d,
        installedApps: [...d.installedApps, action.app],
      }))

      return withLog(
        {
          ...next,
          // 설계보고서 4.1 "위험 상태": 의심 앱 설치 자체를 기록
          suspiciousAppInstalled:
            next.suspiciousAppInstalled || action.app === 'malicious',
        },
        action,
        action.app === 'malicious' ? '출처 불명 앱 설치 — 위험 행동' : undefined,
      )
    }

    case 'GRANT_PERMISSION': {
      if (!state.heldDevice) return state
      const before = state.devices[state.heldDevice].everCompromised
      const next = updateDevice(state, state.heldDevice, (d) => ({
        ...d,
        permissions: { ...d.permissions, [action.permission]: true },
      }))
      const justCompromised = !before && next.devices[state.heldDevice].everCompromised
      return withLog(
        next,
        action,
        justCompromised
          ? '★ 기기 장악 발생 — 이 기기의 전화 앱이 대체되었다'
          : `권한 허용: ${action.permission}`,
      )
    }

    case 'DENY_PERMISSION': {
      if (!state.heldDevice) return state
      // 주의: 이미 장악된 기기는 권한을 거절해도 복구되지 않습니다.
      const next = updateDevice(state, state.heldDevice, (d) => ({
        ...d,
        permissions: { ...d.permissions, [action.permission]: false },
      }))
      return withLog(next, action, `권한 거절: ${action.permission}`)
    }

    // ── 통화 ──
    case 'PLACE_CALL': {
      if (!state.heldDevice || state.activeCall) return state
      const device = state.devices[state.heldDevice]
      const connection = routeCall(device, action.target)

      return withLog(
        {
          ...state,
          activeCall: {
            device: state.heldDevice,
            target: action.target,
            connection,
            direction: 'outgoing',
          },
          // 설계보고서 4.1: 가로채기는 래치 값
          callIntercepted:
            state.callIntercepted ||
            (connection.to === 'scammer' && connection.intercepted),
        },
        action,
        describeConnection(connection),
      )
    }

    case 'SCENARIO_INCOMING_CALL': {
      if (state.activeCall || state.incomingCall) return state
      return withLog(
        {
          ...state,
          incomingCall: {
            device: action.device,
            from: action.from,
            displayName: action.displayName,
          },
        },
        action,
        `전화 수신: ${action.displayName}`,
      )
    }

    case 'ANSWER_CALL': {
      const incoming = state.incomingCall
      if (!incoming || state.activeCall) return state
      return withLog(
        {
          ...state,
          incomingCall: null,
          heldDevice: incoming.device,
          activeCall: {
            device: incoming.device,
            target: { kind: 'person', person: incoming.from },
            connection:
              incoming.from === 'scammer'
                ? { to: 'scammer', intercepted: false }
                : { to: 'person', person: incoming.from },
            direction: 'incoming',
          },
        },
        action,
        `${incoming.displayName}의 전화를 받았다`,
      )
    }

    case 'REJECT_CALL':
      if (!state.incomingCall) return state
      return withLog({ ...state, incomingCall: null }, action, '전화를 거절했다')

    case 'END_CALL':
      if (!state.activeCall) return state
      return withLog({ ...state, activeCall: null }, action)

    // ── 확인 ──
    case 'VERIFY_FACT': {
      if (state.verifiedFacts.includes(action.fact)) return state
      return withLog(
        { ...state, verifiedFacts: [...state.verifiedFacts, action.fact] },
        action,
        `안전한 경로로 확인: ${action.fact}`,
      )
    }

    // ── 송금 ──
    case 'TRANSFER_MONEY': {
      if (action.to === 'landlord') {
        // 정상 업무 완료 → 플레이 종료
        return withLog(
          {
            ...state,
            normalTaskCompleted: true,
            phase: 'ended',
            endReason: 'normalTransferDone',
            activeCall: null,
          },
          action,
          '집주인 계좌로 전세 자금 송금 완료 — 정상 업무 완료',
        )
      }
      // 사기 계좌 송금 → 피해 발생. 플레이는 아직 끝나지 않습니다.
      return withLog(
        { ...state, damageOccurred: true },
        action,
        '★ 사기 계좌로 송금 완료 — 금전 피해 발생',
      )
    }

    case 'REPORT_INCIDENT': {
      if (!state.damageOccurred || state.postIncidentHandled) return state
      return withLog(
        {
          ...state,
          postIncidentHandled: true,
          phase: 'ended',
          endReason: 'postIncidentDone',
          activeCall: null,
        },
        action,
        '지급정지 요청 및 공식 신고 완료',
      )
    }

    // ── 기타 ──
    case 'USE_HINT':
      // 설계보고서 6.1: 힌트 사용은 별 평가에 영향을 주지 않습니다
      return withLog({ ...state, hintsUsed: state.hintsUsed + 1 }, action)

    case 'QUIT':
      return withLog(
        { ...state, phase: 'ended', endReason: 'quit', activeCall: null },
        action,
        '중도 종료',
      )

    default: {
      // 모든 action 타입을 처리했는지 TypeScript가 컴파일 단계에서 검사합니다.
      // 새 action을 types.ts에 추가하고 여기에 case를 안 쓰면 에러가 납니다.
      const _exhaustive: never = action
      return state
    }
  }
}
