import { useUi } from '../../store/uiStore.ts'
import type { ResultKind } from '../../store/uiStore.ts'
import { SecondaryButton } from '../kit.tsx'

/** 발표용 결과 화면 분기 선택 — Figma 11페이지 */
const OPTIONS: [ResultKind, string][] = [
  ['safe', '안전하게 해결'],
  ['incomplete', '사실 확인 미완료'],
  ['risky', '위험한 대응'],
]

export function ResultPicker() {
  const { setResultKind, go, openOverlay } = useUi()

  return (
    <div className="absolute inset-0 z-50 bg-black/75 backdrop-blur-[2px]">
      <div className="flex h-full flex-col justify-center px-[8%]">
        <h1 className="text-[clamp(1.7rem,4.2vw,2.7rem)] font-semibold tracking-tight text-ink">
          결과 화면 확인
        </h1>
        <p className="mt-3 text-[0.92rem] text-ink/65">
          발표용 분기 선택입니다. 실제 게임의 결과 판정 기능이 아닙니다.
        </p>

        <div className="mt-9 flex w-[min(34rem,70%)] flex-col gap-3">
          {OPTIONS.map(([kind, label]) => (
            <SecondaryButton
              key={kind}
              onClick={() => {
                setResultKind(kind)
                go('result')
              }}
            >
              {label}
            </SecondaryButton>
          ))}
        </div>

        <div className="mt-8">
          <button
            onClick={() => openOverlay('pause')}
            className="text-[0.84rem] text-ink/45 underline-offset-4 hover:underline"
          >
            일시정지 메뉴로 돌아가기
          </button>
        </div>
      </div>
    </div>
  )
}
