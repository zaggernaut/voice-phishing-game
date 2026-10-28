import { useUi } from '../../store/uiStore.ts'
import { MenuBackdrop, SecondaryButton } from '../kit.tsx'

/** 종료 안내 — Figma 17페이지. 웹에서는 앱을 닫을 수 없으므로 안내 화면을 보여줍니다. */
export function ExitScreen() {
  const go = useUi((s) => s.go)

  return (
    <MenuBackdrop>
      <div className="flex h-full flex-col justify-center px-[8%]">
        <h1 className="text-[clamp(1.8rem,4.6vw,3rem)] font-semibold tracking-tight text-ink">
          오늘의 이야기를 마칩니다
        </h1>

        <p className="mt-7 max-w-[38rem] text-[1rem] leading-relaxed text-ink/80">
          플레이해 주셔서 감사합니다.
          <br />
          브라우저 탭을 닫으면 종료됩니다.
        </p>

        <div className="mt-10">
          <SecondaryButton onClick={() => go('title')} className="w-[18rem]">
            메인 메뉴로 돌아가기
          </SecondaryButton>
        </div>
      </div>
    </MenuBackdrop>
  )
}
