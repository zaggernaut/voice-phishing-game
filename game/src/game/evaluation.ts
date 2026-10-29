export function evaluate(state: { risky: boolean; official: boolean }): 'A' | 'B' | 'C' {
  return state.risky ? 'C' : state.official ? 'A' : 'B'
}
export const feedback = {
  A: ['안전하게 상황을 해결했습니다', '위험 행동 기록 없이 별도의 공식 경로에서 모의 확인을 완료했습니다.'],
  B: ['추가 확인이 남아 있습니다', '위험 행동 기록은 없지만 공식 경로의 모의 확인은 완료하지 않았습니다.'],
  C: ['위험한 대응이 기록되었습니다', '정보 제공 요청에 응하려는 선택이 기록되었습니다. 실제 정보 제공이나 금융 거래는 실행되지 않았습니다.'],
}
