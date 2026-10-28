import { useUi } from '../../store/uiStore.ts'
import { useGameState } from '../../store/gameStore.ts'
import { SecondaryButton } from '../kit.tsx'

/** 현재 상황(퀘스트 확인) — Figma 10페이지 */
export function QuestPanel() {
  const openOverlay = useUi((s) => s.openOverlay)
  const state = useGameState()

  const facts = [
    { id: 'loanNotApplied', label: '내 명의 거래 시도가 있었는지' },
    { id: 'callerIsFake', label: '그 전화가 온담금융 발신이 맞는지' },
    { id: 'landlordAccount', label: '정상 송금 계좌가 어디인지' },
  ] as const

  return (
    <div className="absolute inset-0 z-40 bg-black/70 backdrop-blur-[2px]">
      <div className="flex h-full flex-col justify-center px-[8%]">
        <h1 className="text-[clamp(1.7rem,4.2vw,2.7rem)] font-semibold tracking-tight text-ink">
          현재 상황
        </h1>
        <p className="mt-4 text-[1rem] text-ink/75">Stage 01 · 평범한 오후</p>

        <p className="mt-8 max-w-[42rem] text-[1.05rem] leading-relaxed text-ink/90">
          전화의 내용을 듣고 상황을 판단하세요.
          <br />
          주변의 정보와 도구를 활용하여 안전하게 문제를 해결하세요.
        </p>

        {/* 확인 체크리스트 — 정답을 알려주지 않고 "무엇을 확인해야 하는지"만 보여줍니다 */}
        <div className="mt-8 max-w-[42rem]">
          <p className="text-[0.8rem] text-ink/50">확인해야 할 것</p>
          <ul className="mt-3 space-y-2">
            {facts.map((f) => {
              const done = state.verifiedFacts.includes(f.id)
              return (
                <li key={f.id} className="flex items-center gap-3 text-[0.95rem]">
                  <span
                    className={`grid h-5 w-5 shrink-0 place-items-center rounded-full border text-[0.7rem] ${
                      done
                        ? 'border-safe bg-safe/20 text-safe'
                        : 'border-ink/25 text-transparent'
                    }`}
                  >
                    ✓
                  </span>
                  <span className={done ? 'text-ink' : 'text-ink/60'}>{f.label}</span>
                </li>
              )
            })}
          </ul>
        </div>

        <div className="mt-10">
          <SecondaryButton onClick={() => openOverlay('pause')} className="w-[16rem]">
            일시정지 메뉴로
          </SecondaryButton>
        </div>
      </div>
    </div>
  )
}
