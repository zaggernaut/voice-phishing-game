import { useUi } from '../../store/uiStore.ts'
import type { ResultKind } from '../../store/uiStore.ts'
import { useGameState, useRestart, useStars } from '../../store/gameStore.ts'
import { useDialogue } from '../../store/dialogueStore.ts'
import { MenuBackdrop, PrimaryButton, SecondaryButton } from '../kit.tsx'
import type { GameState } from '../../engine/types.ts'

/** 결과 화면 — Figma 25~27페이지 */

const COPY: Record<
  ResultKind,
  { title: string; lead: string; analysis: string[]; remember: string }
> = {
  safe: {
    title: '안전하게 상황을 해결했습니다',
    lead: '통화에서 들은 내용을 별도의 정보와 비교하여 확인했습니다.',
    analysis: [
      '독립적인 경로로 확인한 행동을 돌아보세요.',
      '상대가 알려준 연락처만 믿지 않고 확인했는지 살펴봅니다.',
    ],
    remember: '연락을 잠시 중단하고, 직접 확인한 공식 경로로 사실을 확인하세요.',
  },
  incomplete: {
    title: '위험은 피했지만 확인은 끝나지 않았습니다',
    lead: '위험한 요구를 따르지 않았지만, 거래에 대한 사실 확인은 미완료입니다.',
    analysis: [
      '통화 종료와 사실 확인은 서로 다른 행동입니다.',
      '확인하지 못한 정보가 무엇인지 돌아보세요.',
    ],
    remember:
      '의심스러운 요구를 멈춘 뒤 공식 경로에서 안내 내용의 사실 여부를 확인하세요.',
  },
  risky: {
    title: '위험한 대응이 발생했습니다',
    lead: '가상 상황에서 위험한 요구를 따른 행동이 기록되었습니다.',
    analysis: [
      '상대의 주장에 따라 어떤 행동을 했는지 돌아보세요.',
      '독립적으로 확인하기 전에 진행한 단계가 있었나요?',
    ],
    remember:
      '진행을 멈추고 공식 기관에 확인하세요. 실제 정보가 노출된 경우의 대응은 별도 안내로 제공합니다.',
  },
}

/**
 * 실제 플레이 상태에서 결과 분기를 판정합니다.
 *
 * Figma의 "발표용 결과 화면 확인"은 분기를 손으로 고르는 미리보기였지만,
 * 엔진이 이미 상태를 들고 있으므로 실제 플레이에서는 여기서 자동으로 정해집니다.
 */
export function deriveResultKind(s: GameState): ResultKind {
  if (s.damageOccurred || s.deviceCompromised) return 'risky'
  if (s.verifiedFacts.length === 0) return 'incomplete'
  return 'safe'
}

export function ResultScreen() {
  const kind = useUi((s) => s.resultKind)
  const go = useUi((s) => s.go)
  const state = useGameState()
  const stars = useStars()
  const restart = useRestart()
  const stopDialogue = useDialogue((s) => s.stop)
  const copy = COPY[kind]

  const replay = () => {
    restart()
    stopDialogue()
    go('playing')
  }

  const timeline = state.log.filter((e) => e.note)

  return (
    <MenuBackdrop>
      <div className="no-scrollbar h-full overflow-y-auto px-[7%] py-[4%]">
        <p className="text-[0.76rem] tracking-[0.14em] text-ink/55">
          STAGE 01 · 돌아보기
        </p>
        <h1 className="mt-3 text-[clamp(1.7rem,4vw,2.9rem)] font-semibold leading-tight tracking-tight text-ink">
          {copy.title}
        </h1>
        <p className="mt-3 text-[0.95rem] text-ink/75">{copy.lead}</p>

        <div className="mt-7 rounded-[0.5rem] bg-panel/80 p-7 backdrop-blur-sm">
          <p className="text-[0.82rem] text-ink/55">주요 행동 분석</p>
          <div className="mt-3 space-y-1">
            {copy.analysis.map((line) => (
              <p key={line} className="text-[1rem] leading-relaxed text-ink">
                {line}
              </p>
            ))}
          </div>

          <p className="mt-7 text-[0.82rem] text-ink/55">다음에 기억할 점</p>
          <p className="mt-3 text-[1rem] leading-relaxed text-ink">{copy.remember}</p>
        </div>

        {/* 실제 플레이 기록 — 발표용 예시 문구를 대체하는 부분 */}
        <div className="mt-5 grid gap-5 lg:grid-cols-[18rem_1fr]">
          <div className="rounded-[0.5rem] bg-black/35 p-5 backdrop-blur-sm">
            <p className="text-[0.82rem] text-ink/55">항목별 결과</p>
            <ul className="mt-3 space-y-2">
              {[
                ['정상 업무 수행', stars.normalTask],
                ['기기 보안 유지', stars.deviceSecurity],
                ['피해 예방', stars.damagePrevention],
              ].map(([label, got]) => (
                <li
                  key={label as string}
                  className="flex items-center justify-between text-[0.88rem]"
                >
                  <span className="text-ink/80">{label}</span>
                  <span className={got ? 'text-safe' : 'text-ink/35'}>
                    {got ? '획득' : '미획득'}
                  </span>
                </li>
              ))}
            </ul>
          </div>

          <div className="rounded-[0.5rem] bg-black/35 p-5 backdrop-blur-sm">
            <p className="text-[0.82rem] text-ink/55">행동 타임라인</p>
            {timeline.length === 0 ? (
              <p className="mt-3 text-[0.82rem] text-ink/40">기록된 행동이 없습니다.</p>
            ) : (
              <ol className="mt-3 space-y-1">
                {timeline.map((e, i) => (
                  <li key={i} className="text-[0.78rem] leading-relaxed text-ink/70">
                    <span className="tabular-nums text-ink/35">
                      {String(i + 1).padStart(2, '0')}
                    </span>{' '}
                    {e.note}
                  </li>
                ))}
              </ol>
            )}
          </div>
        </div>

        <div className="mt-8 flex flex-wrap gap-3">
          <PrimaryButton onClick={replay} className="w-[14rem]">
            다시 플레이
          </PrimaryButton>
          <SecondaryButton onClick={() => go('stageSelect')} className="w-[14rem]">
            스테이지 선택
          </SecondaryButton>
          <SecondaryButton onClick={() => go('title')} className="w-[14rem]">
            메인 메뉴
          </SecondaryButton>
        </div>
      </div>
    </MenuBackdrop>
  )
}
