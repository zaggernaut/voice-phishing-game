/**
 * 통화 대사 진행 상태.
 *
 * 게임 엔진(src/engine)과 분리되어 있습니다.
 *   엔진   — 기기 장악, 가로채기, 송금 판정 등 "규칙". 순수 함수, 검증 가능
 *   여기   — 어떤 대사를 몇 번째로 보여줄지 같은 "연출". 규칙이 아님
 *
 * 선택지를 고르면 effects에 적힌 GameAction을 엔진에 전달합니다.
 * 즉 대사는 엔진을 호출할 뿐, 상태를 직접 바꾸지 않습니다.
 */

import { create } from 'zustand'
import { stage01Call } from '../scenario/stage01.ts'
import type { Beat, Reply, Script } from '../scenario/stage01.ts'
import { useGame } from './gameStore.ts'

interface DialogueStore {
  script: Script | null
  beatId: string | null
  /** 플레이어가 고른 선택지 기록 (복기·분석용) */
  history: { beatId: string; reply: string; quality: Reply['quality'] }[]

  start: (script?: Script) => void
  choose: (reply: Reply) => void
  stop: () => void
}

export const useDialogue = create<DialogueStore>((set, get) => ({
  script: null,
  beatId: null,
  history: [],

  start: (script = stage01Call) =>
    set({ script, beatId: script.start, history: [] }),

  choose: (reply) => {
    const { script, beatId, history } = get()
    if (!script || !beatId) return

    // 선택에 달린 행동을 엔진에 전달
    const dispatch = useGame.getState().dispatch
    for (const action of reply.effects ?? []) dispatch(action)

    const nextHistory = [
      ...history,
      { beatId, reply: reply.text, quality: reply.quality },
    ]

    if (reply.next === null) {
      // 통화 종료
      dispatch({ type: 'END_CALL' })
      set({ beatId: null, history: nextHistory })
      return
    }

    const nextBeat = script.beats[reply.next]
    if (!nextBeat) {
      console.warn(`[dialogue] 존재하지 않는 비트: ${reply.next}`)
      set({ beatId: null, history: nextHistory })
      return
    }

    for (const action of nextBeat.onEnter ?? []) dispatch(action)
    set({ beatId: reply.next, history: nextHistory })
  },

  stop: () => set({ script: null, beatId: null }),
}))

/** 지금 보여줄 비트 */
export function useCurrentBeat(): Beat | null {
  const script = useDialogue((s) => s.script)
  const beatId = useDialogue((s) => s.beatId)
  if (!script || !beatId) return null
  return script.beats[beatId] ?? null
}
