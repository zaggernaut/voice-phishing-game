import { createInitialDevices } from './devices.ts'
import type { GameState } from './types.ts'

/**
 * 새 플레이의 초기 상태.
 *
 * 재시도는 이 함수를 다시 호출하기만 하면 됩니다.
 * PPT 8번 슬라이드의 "재시도 시 상태 초기화" 난제가
 * 상태를 한 객체로 모아둔 덕분에 한 줄로 해결됩니다.
 */
export function createInitialState(): GameState {
  return {
    phase: 'playing',
    endReason: null,

    devices: createInitialDevices(),
    heldDevice: null, // 방을 둘러보는 상태로 시작
    openApp: null,

    activeCall: null,
    incomingCall: null,

    verifiedFacts: [],
    suspiciousAppInstalled: false,
    deviceCompromised: false,
    callIntercepted: false,
    normalTaskCompleted: false,
    damageOccurred: false,
    postIncidentHandled: false,

    hintsUsed: 0,
    elapsedMs: 0,
    log: [],
  }
}
