/**
 * 화면 흐름과 설정.
 *
 * 게임 규칙(src/engine)과는 완전히 분리되어 있습니다.
 * 여기에는 "지금 어떤 화면을 보여줄지"만 들어갑니다.
 *
 * 흐름: title → stageSelect → briefing → playing → result
 *       playing 위에 pause / settings / quest / resultPicker 오버레이가 뜹니다.
 */

import { create } from 'zustand'

export type Screen =
  | 'title'
  | 'stageSelect'
  | 'briefing'
  | 'playing'
  | 'result'
  | 'exit'

export type Overlay = null | 'pause' | 'settings' | 'quest' | 'resultPicker'

/** 결과 분기 (Figma: 발표용 결과 화면 확인) */
export type ResultKind = 'safe' | 'incomplete' | 'risky'

export type TextScale = 'small' | 'base' | 'large'

export interface Settings {
  masterVolume: number
  voiceVolume: number
  sfxVolume: number
  subtitles: boolean
  textScale: TextScale
  fullscreen: boolean
}

interface UiStore {
  screen: Screen
  overlay: Overlay
  resultKind: ResultKind
  settings: Settings
  /** 설정 화면을 닫았을 때 돌아갈 곳 */
  settingsReturn: Overlay | 'title'

  go: (screen: Screen) => void
  openOverlay: (overlay: Exclude<Overlay, null>) => void
  closeOverlay: () => void
  setResultKind: (kind: ResultKind) => void
  patchSettings: (patch: Partial<Settings>) => void
  setSettingsReturn: (to: Overlay | 'title') => void
}

export const TEXT_SCALE_PX: Record<TextScale, number> = {
  small: 14,
  base: 16,
  large: 19,
}

export const useUi = create<UiStore>((set) => ({
  screen: 'title',
  overlay: null,
  resultKind: 'safe',
  settingsReturn: 'title',
  settings: {
    masterVolume: 80,
    voiceVolume: 90,
    sfxVolume: 60,
    subtitles: true,
    textScale: 'base',
    fullscreen: false,
  },

  go: (screen) => set({ screen, overlay: null }),
  openOverlay: (overlay) => set({ overlay }),
  closeOverlay: () => set({ overlay: null }),
  setResultKind: (resultKind) => set({ resultKind }),
  patchSettings: (patch) =>
    set((s) => ({ settings: { ...s.settings, ...patch } })),
  setSettingsReturn: (settingsReturn) => set({ settingsReturn }),
}))

/** 개발용 콘솔 훅 — 화면 전환을 콘솔에서 직접 호출할 수 있습니다 */
if (import.meta.env.DEV && typeof window !== 'undefined') {
  ;(window as unknown as Record<string, unknown>).__ui = useUi
}
