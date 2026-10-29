import { evaluate } from './evaluation.ts'
export type Phase = 'waiting' | 'ringing' | 'calling' | 'ended' | 'checking' | 'resolved' | 'result'
export type EventType = 'CALL_TICK' | 'START' | 'RESTART' | 'PAUSE' | 'RECEIVE' | 'ANSWER' | 'REJECT' | 'LISTEN' | 'QUESTION' | 'END' | 'FAMILY' | 'CHECK' | 'CONFIRM' | 'RISK' | 'COMPLETE' | 'SOURCE_FOUND' | 'OFFICIAL_DIALED' | 'MESSAGE_READ' | 'SEARCHED' | 'UNTRUSTED_OPENED' | 'OTHER_DIALED'
export type Event = { type: EventType }
export type Log = { order: number; type: string; phase: Phase; dialogue: number }
export type State = { run: number; callSeconds: number; messageDelivered: boolean; stage: 1; phase: Phase; dialogue: number; paused: boolean; sourceFound: boolean; family: boolean; official: boolean; risky: boolean; result: 'A' | 'B' | 'C' | null; log: Log[] }
export const initialState = (): State => ({ run: 0, callSeconds: 0, messageDelivered: false, stage: 1, phase: 'waiting', dialogue: 0, paused: false, sourceFound: false, family: false, official: false, risky: false, result: null, log: [] })
export function reduce(s: State, e: Event): State {
  if (e.type === 'START' || e.type === 'RESTART') return { ...initialState(), run: s.run + 1, log: [{ order: 1, type: e.type, phase: 'waiting', dialogue: 0 }] }
  if (e.type === 'PAUSE') return s.phase === 'result' ? s : { ...s, paused: !s.paused }
  if (s.paused || s.phase === 'result') return s
  // The demo clock never represents speech or a player decision.
  if (e.type === 'CALL_TICK') {
    if (s.phase !== 'calling') return s
    const callSeconds = s.callSeconds + 1
    const delivered = !s.messageDelivered && callSeconds >= 4
    return { ...s, callSeconds, messageDelivered: s.messageDelivered || delivered,
      log: delivered ? [...s.log, { order: s.log.length + 1, type: 'MESSAGE_RECEIVED', phase: s.phase, dialogue: s.dialogue }] : s.log }
  }
  let next: State
  switch (e.type) {
    case 'SOURCE_FOUND': if (s.sourceFound) return s; next = { ...s, sourceFound: true }; break
    case 'OFFICIAL_DIALED': if (!s.sourceFound || !['ended','checking'].includes(s.phase)) return s; next = { ...s, official: true, phase: 'resolved' }; break
    case 'MESSAGE_READ': if (!s.messageDelivered && s.dialogue < 2) return s; next = { ...s }; break
    case 'SEARCHED': case 'UNTRUSTED_OPENED': next = { ...s }; break
    case 'OTHER_DIALED': if (s.phase === 'calling' || s.phase === 'ringing') return s; next = { ...s }; break
    case 'RECEIVE': if (s.phase !== 'waiting') return s; next = { ...s, phase: 'ringing' }; break
    case 'ANSWER': if (s.phase !== 'ringing') return s; next = { ...s, phase: 'calling' }; break
    case 'REJECT': if (s.phase !== 'ringing') return s; next = { ...s, phase: 'ended' }; break
    case 'LISTEN': if (s.phase !== 'calling' || s.dialogue >= 4) return s; next = { ...s, dialogue: s.dialogue + 1 }; break
    case 'QUESTION': if (s.phase !== 'calling' || s.dialogue === 3) return s; next = { ...s, dialogue: 3 }; break
    case 'END': if (s.phase !== 'calling') return s; next = { ...s, phase: 'ended' }; break
    case 'FAMILY': if (s.family) return s; next = { ...s, family: true }; break
    case 'CHECK': case 'CONFIRM': return s
    case 'RISK': if (!['calling','ended'].includes(s.phase) || s.dialogue < 2 || s.risky) return s; next = { ...s, risky: true, phase: 'ended' }; break
    case 'COMPLETE': if (!['ended', 'resolved'].includes(s.phase)) return s; next = { ...s, phase: 'result', result: evaluate(s) }; break
    default: return s
  }
  return { ...next, log: [...s.log, { order: s.log.length + 1, type: e.type, phase: next.phase, dialogue: next.dialogue }] }
}
export const labels: Record<string, string> = { START: '거실에 입장함', RESTART: '새 플레이를 시작함', RECEIVE: '전화가 걸려옴', ANSWER: '전화를 받음', REJECT: '수신을 거절함', LISTEN: '설명을 더 들음', QUESTION: '요구의 근거를 질문함', END: '통화를 종료함', FAMILY: '가족에게 상황을 이야기함', CHECK: '독립적인 공식 연락처를 찾음', CONFIRM: '공식 기관에 사실 확인을 완료함', RISK: '정보 제공 요청에 응하려 함 (모의)', COMPLETE: '플레이를 마침' }

Object.assign(labels, { MESSAGE_RECEIVED: '안내 문자가 도착함', SOURCE_FOUND: '독립 경로에서 고객센터 정보를 읽음', OFFICIAL_DIALED: '독립적으로 찾은 고객센터에 모의 발신·확인 완료', MESSAGE_READ: '안내 문자를 읽음', SEARCHED: '가상 인터넷 검색을 수행함', UNTRUSTED_OPENED: '발신자가 제시한 안내 페이지를 열어봄', OTHER_DIALED: '다른 번호로 모의 발신함' })
