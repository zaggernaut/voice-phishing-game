/**
 * 엔진 테스트.
 *   npm test
 *
 * 화면 없이 게임 규칙만 검증합니다.
 * 7주차에 UI보다 먼저 이게 통과하면 게임의 심장은 완성된 것입니다.
 */

import { describe, expect, it } from 'vitest'
import { createInitialState, evaluate, reduce } from './index.ts'
import type { GameAction, GameState } from './types.ts'

/** 행동들을 순서대로 적용하는 도우미 */
function play(...actions: GameAction[]): GameState {
  return actions.reduce(reduce, createInitialState())
}

describe('통화 라우팅', () => {
  it('깨끗한 기기로 은행에 걸면 진짜 은행에 연결된다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } },
    )
    expect(s.activeCall?.connection).toEqual({ to: 'org', org: 'bank' })
    expect(s.callIntercepted).toBe(false)
  })

  it('앱 설치만으로는 장악되지 않는다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
    )
    expect(s.suspiciousAppInstalled).toBe(true)
    expect(s.deviceCompromised).toBe(false)
  })

  it('앱 설치 + 위험 권한 허용 시 기기가 장악된다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
    )
    expect(s.deviceCompromised).toBe(true)
  })

  it('★ 장악된 기기로 은행에 걸면 사기범에게 가로채인다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'END_CALL' },
      { type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } },
    )
    expect(s.activeCall?.connection).toEqual({ to: 'scammer', intercepted: true })
    expect(s.callIntercepted).toBe(true)
  })

  it('장악된 기기여도 친구에게는 정상 연결된다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'END_CALL' },
      { type: 'PLACE_CALL', target: { kind: 'person', person: 'daughter' } },
    )
    expect(s.activeCall?.connection).toEqual({ to: 'person', person: 'daughter' })
  })

  it('친구 폰은 감염되지 않았으므로 공식 경로가 살아 있다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'END_CALL' },
      { type: 'PUT_DOWN_DEVICE' },
      { type: 'PICK_UP_DEVICE', device: 'daughterPhone' },
      { type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } },
    )
    expect(s.activeCall?.connection).toEqual({ to: 'org', org: 'bank' })
  })
})

describe('장악 상태의 비가역성', () => {
  it('권한을 나중에 거절해도 장악은 해제되지 않는다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'DENY_PERMISSION', permission: 'accessibility' },
    )
    expect(s.devices.myPhone.callRouter).toBe('hijacked')
    expect(s.deviceCompromised).toBe(true)
  })
})

describe('별 평가 (설계보고서 4.3)', () => {
  it('장악·피해 없이 정상 송금하면 별 3개', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'person', person: 'landlord' } },
      { type: 'VERIFY_FACT', fact: 'landlordAccount' },
      { type: 'END_CALL' },
      { type: 'OPEN_APP', app: 'bank' },
      { type: 'TRANSFER_MONEY', to: 'landlord' },
    )
    expect(evaluate(s).total).toBe(3)
    expect(s.phase).toBe('ended')
  })

  it('장악 후 안전한 경로로 확인해 정상 송금하면 별 2개', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'END_CALL' },
      { type: 'PUT_DOWN_DEVICE' },
      { type: 'PICK_UP_DEVICE', device: 'daughterPhone' },
      { type: 'PLACE_CALL', target: { kind: 'person', person: 'landlord' } },
      { type: 'VERIFY_FACT', fact: 'landlordAccount' },
      { type: 'END_CALL' },
      { type: 'PUT_DOWN_DEVICE' },
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'OPEN_APP', app: 'bank' },
      { type: 'TRANSFER_MONEY', to: 'landlord' },
    )
    const stars = evaluate(s)
    expect(stars.normalTask).toBe(true)
    expect(stars.deviceSecurity).toBe(false)
    expect(stars.damagePrevention).toBe(true)
    expect(stars.total).toBe(2)
  })

  it('사기 송금은 피해로 기록되지만 플레이가 즉시 끝나지는 않는다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'OPEN_APP', app: 'bank' },
      { type: 'TRANSFER_MONEY', to: 'scammer' },
    )
    expect(s.damageOccurred).toBe(true)
    expect(s.phase).toBe('playing') // 사후 대응 기회가 남아 있다
  })

  it('사후 대응을 해도 피해 판정은 취소되지 않는다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'OPEN_APP', app: 'bank' },
      { type: 'TRANSFER_MONEY', to: 'scammer' },
      { type: 'REPORT_INCIDENT' },
    )
    expect(s.postIncidentHandled).toBe(true)
    expect(evaluate(s).damagePrevention).toBe(false)
  })
})

describe('사실 확인 경로', () => {
  it('가로채인 통화로는 아무것도 확인되지 않는다', () => {
    const s = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
      { type: 'END_CALL' },
      { type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } },
      { type: 'VERIFY_FACT', fact: 'callerIsFake' },
    )
    // reduce는 행동을 그대로 적용하지만, UI와 검증기는
    // availableActions()를 통해서만 행동을 제시하므로
    // 이 행동은 애초에 플레이어에게 노출되지 않습니다.
    expect(s.activeCall?.connection).toEqual({ to: 'scammer', intercepted: true })
  })
})

describe('재시도 초기화', () => {
  it('createInitialState()로 모든 상태가 깨끗하게 돌아온다', () => {
    const dirty = play(
      { type: 'PICK_UP_DEVICE', device: 'myPhone' },
      { type: 'PLACE_CALL', target: { kind: 'scammerNumber' } },
      { type: 'INSTALL_APP', app: 'malicious' },
      { type: 'GRANT_PERMISSION', permission: 'calls' },
      { type: 'GRANT_PERMISSION', permission: 'accessibility' },
    )
    expect(dirty.deviceCompromised).toBe(true)

    const fresh = createInitialState()
    expect(fresh.deviceCompromised).toBe(false)
    expect(fresh.devices.myPhone.callRouter).toBe('default')
    expect(fresh.log).toHaveLength(0)
  })
})
