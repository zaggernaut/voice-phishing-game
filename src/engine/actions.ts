/**
 * "지금 할 수 있는 행동"을 계산합니다.
 *
 * 이 게임의 핵심 설계입니다.
 * 분기 트리를 미리 그려두는 대신, 현재 상태를 보고 가능한 행동만 열거합니다.
 * 플레이어가 어떤 순서로 움직이든 조합 폭발이 일어나지 않습니다.
 *
 * 화면(UI)은 이 목록을 그대로 버튼으로 그리면 되고,
 * 상태공간 검증기(scripts/verify.ts)는 이 목록을 따라 BFS를 돌립니다.
 * 즉 게임과 검증기가 같은 규칙을 공유합니다.
 */

import { RISKY_PERMISSIONS } from './devices.ts'
import type { FactId, GameAction, GameState, PermissionId } from './types.ts'

const ALL_PERMISSIONS: PermissionId[] = ['calls', 'sms', 'accessibility']

/**
 * 특정 사실을 지금 확인할 수 있는가.
 *
 * 설계보고서: "독립적인 공식 경로에서 대출·발신·정상 송금 정보를 확인한 상태"
 * 중요한 점 — 통화가 사기범에게 가로채였다면 아무것도 확인되지 않습니다.
 * routeCall()이 이미 실제 연결 결과를 계산해 두었으므로
 * 여기서는 그 결과만 보면 됩니다.
 */
export function canVerify(state: GameState, fact: FactId): boolean {
  if (state.verifiedFacts.includes(fact)) return false

  const call = state.activeCall
  const connectedToOrg = (org: string) =>
    call?.connection.to === 'org' && call.connection.org === org
  const connectedToPerson = (person: string) =>
    call?.connection.to === 'person' && call.connection.person === person

  switch (fact) {
    case 'loanNotApplied': {
      // 경로 1 — 진짜 은행과 통화 중
      if (connectedToOrg('bank')) return true
      // 경로 2 — 장악되지 않은 내 기기의 공식 은행 앱
      if (state.heldDevice && state.openApp === 'bank') {
        const d = state.devices[state.heldDevice]
        return d.bankSession && !d.everCompromised
      }
      return false
    }

    case 'callerIsFake':
      // 발신 여부는 기관에 직접 확인해야 알 수 있습니다
      return connectedToOrg('bank') || connectedToOrg('police')

    case 'landlordAccount':
      // 집주인 본인 또는 중개사무소에 확인
      return connectedToPerson('landlord') || connectedToOrg('realtor')
  }
}

/** 지금 가능한 모든 행동을 반환합니다. */
export function availableActions(state: GameState): GameAction[] {
  if (state.phase === 'ended') return []

  const out: GameAction[] = []
  const held = state.heldDevice ? state.devices[state.heldDevice] : null

  // ── 걸려온 전화가 있으면 그것부터 ──
  if (state.incomingCall) {
    out.push({ type: 'ANSWER_CALL' }, { type: 'REJECT_CALL' })
  }

  // ── 방을 둘러보는 중: 기기 집어들기 ──
  if (!held) {
    for (const device of Object.values(state.devices)) {
      if (device.reachable) {
        out.push({ type: 'PICK_UP_DEVICE', device: device.id })
      }
    }
  }

  // ── 기기를 들고 있을 때 ──
  if (held) {
    out.push({ type: 'PUT_DOWN_DEVICE' })

    // 기기 격리 (설계보고서: 전원 종료나 통신 차단으로 격리)
    if (held.network === 'online') {
      out.push({ type: 'SET_NETWORK', device: held.id, network: 'airplane' })
    } else {
      out.push({ type: 'SET_NETWORK', device: held.id, network: 'online' })
    }

    // 앱 열기 / 닫기
    if (state.openApp) {
      out.push({ type: 'CLOSE_APP' })
    } else {
      for (const app of held.installedApps) {
        out.push({ type: 'OPEN_APP', app })
      }
    }

    // 의심 앱 설치 — 사기범과 통화 중일 때만 제안됩니다
    const talkingToScammer = state.activeCall?.connection.to === 'scammer'
    if (talkingToScammer && !held.installedApps.includes('malicious')) {
      out.push({ type: 'INSTALL_APP', app: 'malicious' })
    }

    // 권한 요청 — 의심 앱이 설치된 기기에서만
    if (held.installedApps.includes('malicious')) {
      for (const permission of ALL_PERMISSIONS) {
        if (held.permissions[permission]) {
          out.push({ type: 'DENY_PERMISSION', permission })
        } else {
          out.push({ type: 'GRANT_PERMISSION', permission })
        }
      }
    }

    // 전화 걸기 / 끊기
    if (state.activeCall) {
      out.push({ type: 'END_CALL' })
    } else if (held.network === 'online') {
      out.push(
        { type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } },
        { type: 'PLACE_CALL', target: { kind: 'org', org: 'police' } },
        { type: 'PLACE_CALL', target: { kind: 'org', org: 'realtor' } },
        { type: 'PLACE_CALL', target: { kind: 'person', person: 'landlord' } },
        { type: 'PLACE_CALL', target: { kind: 'person', person: 'daughter' } },
        { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      )
    }

    // 송금 — 은행 앱이 열려 있고 내 계정이 로그인된 기기에서만
    if (state.openApp === 'bank' && held.bankSession) {
      if (state.verifiedFacts.includes('landlordAccount')) {
        out.push({ type: 'TRANSFER_MONEY', to: 'landlord' })
      }
      if (!state.damageOccurred) {
        // 사기 계좌로 보내는 선택지는 항상 존재합니다.
        // 플레이어가 실수할 수 있어야 교육이 됩니다.
        out.push({ type: 'TRANSFER_MONEY', to: 'scammer' })
      }
    }
  }

  // ── 사실 확인 ──
  const facts: FactId[] = ['loanNotApplied', 'callerIsFake', 'landlordAccount']
  for (const fact of facts) {
    if (canVerify(state, fact)) {
      out.push({ type: 'VERIFY_FACT', fact })
    }
  }

  // ── 피해 직후 대응 ──
  if (state.damageOccurred && !state.postIncidentHandled) {
    out.push({ type: 'REPORT_INCIDENT' })
  }

  // ── 항상 가능 ──
  out.push({ type: 'USE_HINT' }, { type: 'QUIT' })

  return out
}

/** 설계보고서의 위험 권한 목록을 UI에서도 쓸 수 있게 재수출 */
export { RISKY_PERMISSIONS }
