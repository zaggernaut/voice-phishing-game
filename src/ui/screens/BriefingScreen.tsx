import { useUi } from '../../store/uiStore.ts'
import { useRestart } from '../../store/gameStore.ts'
import { useDialogue } from '../../store/dialogueStore.ts'
import { MenuBackdrop, PrimaryButton, SecondaryButton } from '../kit.tsx'

/** 스테이지 브리핑 — Figma 3페이지 */
export function BriefingScreen() {
  const go = useUi((s) => s.go)
  const restart = useRestart()
  const stopDialogue = useDialogue((s) => s.stop)

  const start = () => {
    restart()
    stopDialogue()
    go('playing')
  }

  return (
    <MenuBackdrop>
      <div className="flex h-full flex-col justify-center px-[8%]">
        <p className="text-[0.76rem] tracking-[0.18em] text-ink/55">STAGE 01</p>
        <h1 className="mt-2 text-[clamp(2rem,5vw,3.4rem)] font-semibold leading-none tracking-tight text-ink">
          평범한 오후
        </h1>

        <p className="mt-7 text-[0.84rem] text-ink/55">장소 · 집 안 거실</p>

        <p className="mt-4 max-w-[40rem] text-[1rem] leading-relaxed text-ink/90">
          당신은 집에서 오후를 보내고 있습니다.
          <br />
          성인 자녀가 방문해 함께 시간을 보내는 중입니다.
        </p>

        <p className="mt-8 text-[0.76rem] tracking-wide text-ink/50">당신의 역할</p>
        <p className="mt-2 text-[1rem] text-ink/90">
          테이블 앞에 앉아 있는 부모 세대의 인물
        </p>

        <p className="mt-8 max-w-[40rem] text-[1rem] leading-relaxed text-ink/90">
          전화의 내용을 듣고 상황을 판단하세요.
          <br />
          주변의 정보와 도구를 활용하여 안전하게 문제를 해결하세요.
        </p>

        <div className="mt-10 flex gap-3">
          <PrimaryButton onClick={start} className="w-[14rem]">
            시작하기
          </PrimaryButton>
          <SecondaryButton onClick={() => go('stageSelect')} className="w-[14rem]">
            스테이지 선택
          </SecondaryButton>
        </div>
      </div>
    </MenuBackdrop>
  )
}
