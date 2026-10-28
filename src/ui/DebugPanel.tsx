import { useState } from 'react'
import { useAvailableActions, useDispatch, useGameState } from '../store/gameStore.ts'
import type { GameAction } from '../engine/types.ts'

/**
 * 개발용 디버그 패널. 개발 중에만 보입니다 (import.meta.env.DEV).
 *
 * availableActions()가 지금 무엇을 허용하는지 그대로 보여줍니다.
 * UI가 아직 없는 기능도 여기서 눌러 테스트할 수 있어서,
 * 화면 구현을 기다리지 않고 게임 로직을 검증할 수 있습니다.
 */
export function DebugPanel() {
  const [open, setOpen] = useState(false)
  const state = useGameState()
  const dispatch = useDispatch()
  const actions = useAvailableActions()

  if (!import.meta.env.DEV) return null

  return (
    <div className="fixed bottom-3 right-3 z-50 max-w-[22rem] text-[0.65rem]">
      <button
        onClick={() => setOpen((v) => !v)}
        className="rounded-full bg-black/80 px-3 py-1.5 text-white/70 ring-1 ring-white/15"
      >
        {open ? '디버그 닫기' : '디버그'}
      </button>

      {open && (
        <div className="no-scrollbar mt-2 max-h-[70vh] overflow-y-auto rounded-xl bg-black/90 p-3 text-white/75 ring-1 ring-white/15">
          <Flags state={state} />

          <p className="mb-1 mt-3 text-white/40">
            가능한 행동 ({actions.length}개)
          </p>
          <div className="flex flex-wrap gap-1">
            {actions.map((a, i) => (
              <button
                key={i}
                onClick={() => dispatch(a)}
                className="rounded bg-white/10 px-1.5 py-0.5 hover:bg-white/20"
              >
                {summarize(a)}
              </button>
            ))}
          </div>
        </div>
      )}
    </div>
  )
}

function Flags({ state }: { state: ReturnType<typeof useGameState> }) {
  const flags: [string, boolean][] = [
    ['앱설치', state.suspiciousAppInstalled],
    ['기기장악', state.deviceCompromised],
    ['가로채기', state.callIntercepted],
    ['정상완료', state.normalTaskCompleted],
    ['피해', state.damageOccurred],
    ['사후대응', state.postIncidentHandled],
  ]
  return (
    <>
      <div className="flex flex-wrap gap-1">
        {flags.map(([label, on]) => (
          <span
            key={label}
            className={`rounded px-1.5 py-0.5 ${
              on ? 'bg-danger/30 text-white' : 'bg-white/5 text-white/35'
            }`}
          >
            {label}
          </span>
        ))}
      </div>
      <p className="mt-2 text-white/40">
        확인한 사실: {state.verifiedFacts.join(', ') || '없음'}
      </p>
      <p className="text-white/40">
        들고 있는 기기: {state.heldDevice ?? '없음'} / 라우터:{' '}
        {state.heldDevice ? state.devices[state.heldDevice].callRouter : '-'}
      </p>
    </>
  )
}

function summarize(a: GameAction): string {
  if (a.type === 'PLACE_CALL') {
    const t = a.target
    return `CALL:${t.kind === 'org' ? t.org : t.kind === 'person' ? t.person : '사기범'}`
  }
  if ('device' in a) return `${a.type}:${a.device}`
  if ('app' in a) return `${a.type}:${a.app}`
  if ('permission' in a) return `${a.type}:${a.permission}`
  if ('fact' in a) return `VERIFY:${a.fact}`
  if ('to' in a) return `SEND:${a.to}`
  return a.type
}
