import { evaluate } from './evaluation.ts'
export type Phase = 'waiting' | 'ringing' | 'calling' | 'ended' | 'checking' | 'resolved' | 'result'
export type EventType = 'START' | 'RESTART' | 'PAUSE' | 'RECEIVE' | 'ANSWER' | 'REJECT' | 'LISTEN' | 'QUESTION' | 'END' | 'FAMILY' | 'CHECK' | 'CONFIRM' | 'RISK' | 'COMPLETE'
export type Event = { type: EventType }
export type Log = { order: number; type: string; phase: Phase; dialogue: number }
export type State = { stage: 1; phase: Phase; dialogue: number; paused: boolean; family: boolean; official: boolean; risky: boolean; result: 'A' | 'B' | 'C' | null; log: Log[] }
export const initialState = (): State => ({ stage: 1, phase: 'waiting', dialogue: 0, paused: false, family: false, official: false, risky: false, result: null, log: [] })
export function reduce(s: State, e: Event): State {
  if (e.type === 'START' || e.type === 'RESTART') return { ...initialState(), log: [{ order: 1, type: e.type, phase: 'waiting', dialogue: 0 }] }
  if (e.type === 'PAUSE') return s.phase === 'result' ? s : { ...s, paused: !s.paused }
  if (s.paused || s.phase === 'result') return s
  let next: State
  switch (e.type) {
    case 'RECEIVE': if (s.phase !== 'waiting') return s; next = { ...s, phase: 'ringing' }; break
    case 'ANSWER': if (s.phase !== 'ringing') return s; next = { ...s, phase: 'calling' }; break
    case 'REJECT': if (s.phase !== 'ringing') return s; next = { ...s, phase: 'ended' }; break
    case 'LISTEN': if (s.phase !== 'calling' || s.dialogue >= 2) return s; next = { ...s, dialogue: s.dialogue + 1 }; break
    case 'QUESTION': if (s.phase !== 'calling' || s.dialogue === 2) return s; next = { ...s, dialogue: 2 }; break
    case 'END': if (s.phase !== 'calling') return s; next = { ...s, phase: 'ended' }; break
    case 'FAMILY': if (s.family || s.phase === 'waiting' || s.phase === 'ringing') return s; next = { ...s, family: true }; break
    case 'CHECK': if (s.phase !== 'ended') return s; next = { ...s, phase: 'checking' }; break
    case 'CONFIRM': if (s.phase !== 'checking') return s; next = { ...s, official: true, phase: 'resolved' }; break
    case 'RISK': if (s.phase !== 'calling' || s.dialogue < 1) return s; next = { ...s, risky: true, phase: 'ended' }; break
    case 'COMPLETE': if (!['ended', 'resolved'].includes(s.phase)) return s; next = { ...s, phase: 'result', result: evaluate(s) }; break
    default: return s
  }
  return { ...next, log: [...s.log, { order: s.log.length + 1, type: e.type, phase: next.phase, dialogue: next.dialogue }] }
}
export const labels: Record<string, string> = { START: '거실에 입장함', RESTART: '새 플레이를 시작함', RECEIVE: '전화가 걸려옴', ANSWER: '전화를 받음', REJECT: '수신을 거절함', LISTEN: '설명을 더 들음', QUESTION: '요구의 근거를 질문함', END: '통화를 종료함', FAMILY: '가족에게 상황을 이야기함', CHECK: '독립적인 공식 연락처를 찾음', CONFIRM: '공식 기관에 사실 확인을 완료함', RISK: '정보 제공 요청에 응하려 함 (모의)', COMPLETE: '플레이를 마침' }
