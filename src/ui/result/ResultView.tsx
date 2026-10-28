import { useGameState, useOutcome, useRestart, useStars } from '../../store/gameStore.ts'

/**
 * 결과 및 행동 복기 화면 (설계보고서 4.3, 6.1).
 *
 * 별 평가와 행동 타임라인은 분리되어 있습니다.
 * 사후 대응을 잘했다고 해서 이미 발생한 피해 판정이 취소되지는 않지만,
 * 복기에서는 그 행동을 따로 설명합니다.
 */
export function ResultView() {
  const state = useGameState()
  const stars = useStars()
  const outcome = useOutcome()
  const restart = useRestart()

  const items = [
    { label: '정상 업무 수행', got: stars.normalTask },
    { label: '기기 보안 유지', got: stars.deviceSecurity },
    { label: '피해 예방', got: stars.damagePrevention },
  ]

  return (
    <div className="no-scrollbar h-full overflow-y-auto px-6 pb-10 pt-12">
      <p className="text-xs text-white/40">플레이 종료</p>
      <h1 className="mt-1 text-2xl font-medium">
        {'★'.repeat(stars.total)}
        <span className="text-white/20">{'★'.repeat(3 - stars.total)}</span>
      </h1>

      <ul className="mt-6 space-y-2">
        {items.map((i) => (
          <li
            key={i.label}
            className="flex items-center justify-between rounded-xl bg-white/5 px-4 py-3 text-sm"
          >
            <span className="text-white/80">{i.label}</span>
            <span className={i.got ? 'text-safe' : 'text-white/30'}>
              {i.got ? '획득' : '미획득'}
            </span>
          </li>
        ))}
      </ul>

      <section className="mt-8">
        <h2 className="mb-3 text-sm text-white/60">무슨 일이 있었나</h2>
        <ul className="space-y-2">
          {outcome.map((note, i) => (
            <li key={i} className="text-xs leading-relaxed text-white/65">
              · {note}
            </li>
          ))}
        </ul>
      </section>

      <section className="mt-8">
        <h2 className="mb-3 text-sm text-white/60">행동 타임라인</h2>
        <ol className="space-y-1">
          {state.log
            .filter((e) => e.note)
            .map((e, i) => (
              <li key={i} className="text-[0.7rem] leading-relaxed text-white/45">
                <span className="tabular-nums text-white/25">
                  {String(i + 1).padStart(2, '0')}
                </span>{' '}
                {e.note}
              </li>
            ))}
        </ol>
      </section>

      <button
        onClick={restart}
        className="mt-10 w-full rounded-full bg-white/10 py-4 text-sm transition active:scale-[0.98]"
      >
        다시 시도
      </button>
    </div>
  )
}
