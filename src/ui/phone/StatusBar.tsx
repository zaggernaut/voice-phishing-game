import { useGameState } from '../../store/gameStore.ts'

/**
 * 가상 휴대전화의 상태 표시줄.
 *
 * 시계가 실제로 흐릅니다 (App.tsx의 TICK).
 * Figma 디자인의 시작 시각 14:32에 맞췄습니다.
 */
export function StatusBar({ dark = false }: { dark?: boolean }) {
  const state = useGameState()
  const device = state.heldDevice ? state.devices[state.heldDevice] : null

  const base = 14 * 60 + 32
  const minutes = base + Math.floor(state.elapsedMs / 60000)
  const hh = String(Math.floor(minutes / 60) % 24).padStart(2, '0')
  const mm = String(minutes % 60).padStart(2, '0')
  const battery = Math.max(12, 78 - Math.floor(state.elapsedMs / 150000))

  return (
    <div
      className={`flex h-12 shrink-0 items-center justify-between px-6 text-[0.78rem] font-semibold ${
        dark ? 'text-white/90' : 'text-ios-text'
      }`}
    >
      <span className="tabular-nums">
        {hh}:{mm}
      </span>
      <div className="flex items-center gap-1.5 text-[0.7rem] font-normal">
        {device?.network === 'airplane' ? <span>✈</span> : <span>LTE</span>}
        <span className="tabular-nums">{battery}%</span>
      </div>
    </div>
  )
}
