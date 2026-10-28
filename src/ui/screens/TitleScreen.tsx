import { useUi } from '../../store/uiStore.ts'
import { MenuBackdrop, PrimaryButton, SecondaryButton } from '../kit.tsx'

/** 타이틀 화면 — Figma 1페이지 */
export function TitleScreen() {
  const go = useUi((s) => s.go)
  const openOverlay = useUi((s) => s.openOverlay)
  const setSettingsReturn = useUi((s) => s.setSettingsReturn)

  return (
    <MenuBackdrop>
      <div className="flex h-full flex-col justify-center px-[8%]">
        <p className="text-[0.78rem] tracking-wide text-ink/55">
          일상의 한 장면 · AI 음성 시뮬레이션
        </p>

        <h1 className="mt-3 text-[clamp(2.4rem,6vw,4.2rem)] font-semibold leading-none tracking-tight text-ink">
          평범한 오후
        </h1>

        <p className="mt-4 text-[0.98rem] text-ink/80">
          익숙한 공간에서, 나의 판단으로 이어지는 이야기
        </p>

        <div className="mt-9 flex w-[min(26rem,60%)] flex-col gap-3">
          <PrimaryButton onClick={() => go('stageSelect')}>게임 시작</PrimaryButton>

          <p className="py-1 text-center text-[0.84rem] text-ink/40">
            이어하기 · 저장된 기록 없음
          </p>

          <SecondaryButton
            onClick={() => {
              setSettingsReturn('title')
              openOverlay('settings')
            }}
          >
            설정
          </SecondaryButton>
          <SecondaryButton onClick={() => go('exit')}>종료</SecondaryButton>
        </div>
      </div>

      <p className="absolute bottom-6 left-[8%] text-[0.72rem] text-ink/35">
        캡스톤디자인 5조 · Stage 01 개발 빌드
      </p>
    </MenuBackdrop>
  )
}
