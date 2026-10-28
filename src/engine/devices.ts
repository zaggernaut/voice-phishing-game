/**
 * 가상 기기 모델과 통화 라우팅.
 *
 * 이 파일에 이 게임의 핵심 메커니즘이 들어 있습니다.
 * "같은 버튼을 눌러도 앞서 한 선택에 따라 결과가 달라진다"를
 * routeCall() 한 함수로 구현합니다.
 */

import type {
  CallConnection,
  CallRouterKind,
  CallTarget,
  DeviceId,
  PermissionId,
  VirtualDevice,
} from './types.ts'

// ─────────────────────────────────────────────
// 장악 조건
// ─────────────────────────────────────────────

/**
 * 설계보고서 4.1:
 * "의심 앱 설치와 게임에서 정의한 주요 위험 권한 허용"
 *
 * 교육용으로 단순화한 규칙입니다.
 * 실제 모든 악성앱이 이 조건으로 작동한다는 뜻은 아닙니다.
 */
export const RISKY_PERMISSIONS: PermissionId[] = ['calls', 'accessibility']

export function isCompromiseConditionMet(device: VirtualDevice): boolean {
  const hasMaliciousApp = device.installedApps.includes('malicious')
  const hasRiskyPermissions = RISKY_PERMISSIONS.every((p) => device.permissions[p])
  return hasMaliciousApp && hasRiskyPermissions
}

/**
 * 현재 라우터 상태를 계산합니다.
 *
 * 한 번 장악되면(everCompromised) 권한을 나중에 거절해도
 * 라우터는 돌아오지 않습니다. 설계보고서의
 * "기존 기기의 장악 상태를 자동으로 해제하지 않는다"를 구현한 것입니다.
 */
export function computeCallRouter(device: VirtualDevice): CallRouterKind {
  if (device.everCompromised) return 'hijacked'
  return isCompromiseConditionMet(device) ? 'hijacked' : 'default'
}

/** 앱 설치나 권한 변경 후 기기 상태를 다시 계산합니다. */
export function refreshDevice(device: VirtualDevice): VirtualDevice {
  const compromisedNow = isCompromiseConditionMet(device)
  const everCompromised = device.everCompromised || compromisedNow
  const next: VirtualDevice = { ...device, everCompromised }
  return { ...next, callRouter: computeCallRouter(next) }
}

// ─────────────────────────────────────────────
// 통화 라우팅 — 게임의 심장
// ─────────────────────────────────────────────

/**
 * 플레이어가 건 전화가 실제로 어디에 연결되는지 결정합니다.
 *
 * 중요: 플레이어의 "의도"(target)와 "실제 연결"(CallConnection)은 다릅니다.
 * 장악된 기기로 공식 기관에 걸면 사기범에게 연결됩니다.
 * 플레이어에게는 알려주지 않습니다 — 스스로 눈치채야 합니다.
 */
export function routeCall(device: VirtualDevice, target: CallTarget): CallConnection {
  if (device.network !== 'online') {
    return { to: 'failed', reason: 'offline' }
  }

  // 사기범이 알려준 번호로 걸면 당연히 사기범에게 연결 (가로채기는 아님)
  if (target.kind === 'scammerNumber') {
    return { to: 'scammer', intercepted: false }
  }

  // 개인 번호(친구, 집주인)는 가로채지 않음
  if (target.kind === 'person') {
    return { to: 'person', person: target.person }
  }

  // ★ 공식 기관 번호 — 여기가 가로채기가 일어나는 지점
  if (device.callRouter === 'hijacked') {
    return { to: 'scammer', intercepted: true }
  }

  return { to: 'org', org: target.org }
}

// ─────────────────────────────────────────────
// 초기 기기 구성
// ─────────────────────────────────────────────

const NO_PERMISSIONS: Record<PermissionId, boolean> = {
  calls: false,
  sms: false,
  accessibility: false,
}

export function createInitialDevices(): Record<DeviceId, VirtualDevice> {
  return {
    myPhone: {
      id: 'myPhone',
      label: '내 휴대전화',
      installedApps: [
        'dialer',
        'messages',
        'contacts',
        'browser',
        'notes',
        'bank',
        'gov',
        'settings',
      ],
      permissions: { ...NO_PERMISSIONS },
      callRouter: 'default',
      everCompromised: false,
      bankSession: true, // 내 은행 앱에 내 계정이 로그인되어 있음
      network: 'online',
      reachable: true,
    },

    /**
     * 설계보고서: "친구의 안전한 휴대전화는 여러 선택지 중 하나이며,
     * 친구 기기에서 개인 금융계정에 로그인하도록 강제하지 않는다"
     * → bankSession이 false라 은행 앱으로는 확인할 수 없고,
     *   전화를 거는 용도로만 쓸 수 있습니다.
     */
    daughterPhone: {
      id: 'daughterPhone',
      label: '딸의 휴대전화',
      installedApps: ['dialer', 'messages', 'contacts', 'browser', 'gov'],
      permissions: { ...NO_PERMISSIONS },
      callRouter: 'default',
      everCompromised: false,
      bankSession: false,
      network: 'online',
      reachable: true, // 시작부터 방 안에 있음 (설계보고서 요구사항)
    },

    landline: {
      id: 'landline',
      label: '유선전화',
      installedApps: ['dialer'],
      permissions: { ...NO_PERMISSIONS },
      callRouter: 'default',
      everCompromised: false,
      bankSession: false,
      network: 'online',
      reachable: true,
    },
  }
}
