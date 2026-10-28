/**
 * React와 게임 엔진을 연결하는 얇은 층.
 *
 * 규칙이 하나 있습니다 — 게임 규칙은 여기에 쓰지 마세요.
 * 이 파일은 engine의 reduce()를 호출하고 결과를 보관하기만 합니다.
 * 규칙을 여기에 쓰면 검증기와 테스트가 그 규칙을 못 보게 됩니다.
 */

import { useMemo } from 'react'
import { create } from 'zustand'
import {
  availableActions,
  createInitialState,
  describeOutcome,
  evaluate,
  reduce,
} from '../engine/index.ts'
import type { GameAction, GameState } from '../engine/types.ts'

/** 화면이 "방 모드"인지 "폰 모드"인지 */
export type ViewMode = 'room' | 'phone'

interface GameStore {
  state: GameState
  /** 행동을 엔진에 전달합니다 */
  dispatch: (action: GameAction) => void
  /** 처음부터 다시 */
  restart: () => void
}

export const useGame = create<GameStore>((set) => ({
  state: createInitialState(),
  dispatch: (action) => set((s) => ({ state: reduce(s.state, action) })),
  restart: () => set({ state: createInitialState() }),
}))

// ─────────────────────────────────────────────
// 선택자
// ─────────────────────────────────────────────

export const useGameState = () => useGame((s) => s.state)
export const useDispatch = () => useGame((s) => s.dispatch)
export const useRestart = () => useGame((s) => s.restart)

/**
 * 파생 값은 셀렉터 안에서 계산하면 안 됩니다.
 *
 * useGame((s) => s.actions()) 처럼 쓰면 매 렌더마다 새 배열이 만들어지고,
 * zustand는 스냅샷이 바뀐 것으로 보아 다시 렌더링합니다 → 무한 루프.
 *
 * state는 dispatch 때만 새 객체가 되므로, state를 구독하고
 * useMemo로 계산하는 것이 올바른 방법입니다.
 */

/** 지금 가능한 행동 목록 */
export function useAvailableActions(): GameAction[] {
  const state = useGameState()
  return useMemo(() => availableActions(state), [state])
}

/** 별 평가 */
export function useStars() {
  const state = useGameState()
  return useMemo(() => evaluate(state), [state])
}

/** 복기 문구 */
export function useOutcome(): string[] {
  const state = useGameState()
  return useMemo(() => describeOutcome(state), [state])
}

/** 방을 보고 있는지, 폰을 들고 있는지 */
export function useViewMode(): ViewMode {
  const state = useGameState()
  // 전화가 걸려오면 기기를 들고 있지 않아도 폰 화면이 올라옵니다
  return state.heldDevice || state.incomingCall ? 'phone' : 'room'
}

/**
 * 개발용 콘솔 훅.
 *
 * 브라우저 콘솔에서 게임 상태를 직접 조작할 수 있습니다:
 *   __game.getState().dispatch({ type: 'PICK_UP_DEVICE', device: 'myPhone' })
 *   __game.getState().state
 *
 * 특정 상황을 재현해 화면을 확인할 때 유용합니다. 개발 모드에서만 동작합니다.
 */
if (import.meta.env.DEV && typeof window !== 'undefined') {
  ;(window as unknown as Record<string, unknown>).__game = useGame
}
