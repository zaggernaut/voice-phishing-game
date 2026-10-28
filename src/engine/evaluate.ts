import type { GameState, Stars } from './types.ts'

/**
 * 설계보고서 4.3 "플레이 종료와 별 평가"
 *
 * 세 항목을 서로 독립적으로 평가하여 항목별로 별 한 개씩 부여합니다.
 * 종료 시점의 상태를 기준으로 합니다.
 */
export function evaluate(state: GameState): Stars {
  const normalTask = state.normalTaskCompleted
  const deviceSecurity = !state.deviceCompromised
  const damagePrevention = !state.damageOccurred

  return {
    normalTask,
    deviceSecurity,
    damagePrevention,
    total: [normalTask, deviceSecurity, damagePrevention].filter(Boolean).length,
  }
}

/**
 * 행동 타임라인 복기용 설명.
 *
 * 설계보고서: "사후 대응으로 이미 발생한 피해 판정을 취소하거나,
 * 좋은 회복 행동을 이유로 기기 보안 별을 복구하지 않는다"
 * → 별 평가와 복기 설명은 분리되어 있습니다.
 */
export function describeOutcome(state: GameState): string[] {
  const notes: string[] = []

  if (state.suspiciousAppInstalled) {
    notes.push(
      '출처가 확인되지 않은 앱을 설치했습니다. 설치 자체가 위험 행동으로 기록됩니다.',
    )
  }

  if (state.deviceCompromised) {
    notes.push(
      '앱 설치와 위험 권한 허용이 함께 이루어져 기기가 장악되었습니다. 이후 이 기기의 확인 수단은 신뢰할 수 없습니다.',
    )
  } else if (state.suspiciousAppInstalled) {
    notes.push('다만 위험 권한을 거절하여 기기 장악까지는 이르지 않았습니다.')
  }

  if (state.callIntercepted) {
    notes.push(
      '장악된 기기로 공식 기관에 전화를 걸어 사기범에게 연결되었습니다. 감염된 기기 밖의 경로가 필요했습니다.',
    )
  }

  if (state.verifiedFacts.length > 0) {
    notes.push(
      `안전한 경로로 ${state.verifiedFacts.length}가지 사실을 확인했습니다.`,
    )
  } else {
    notes.push('독립적인 공식 경로로 확인한 사실이 없습니다.')
  }

  if (state.damageOccurred) {
    notes.push('사기 계좌로 송금이 완료되어 금전 피해가 발생했습니다.')
    if (state.postIncidentHandled) {
      notes.push(
        '피해 직후 지급정지와 신고를 진행했습니다. 피해 판정은 유지되지만 적절한 대응이었습니다.',
      )
    } else {
      notes.push('피해 발생 후 지급정지·신고 등 사후 대응이 이루어지지 않았습니다.')
    }
  }

  if (state.normalTaskCompleted) {
    notes.push('집주인에게 전세 자금을 정상적으로 송금하여 원래 업무를 완료했습니다.')
  } else {
    notes.push('전세 자금 송금이라는 원래 업무는 완료하지 못했습니다.')
  }

  return notes
}
