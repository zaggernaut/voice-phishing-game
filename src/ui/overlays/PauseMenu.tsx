import { useUi } from '../../store/uiStore.ts'
import { useGameState, useRestart } from '../../store/gameStore.ts'
import { useDialogue } from '../../store/dialogueStore.ts'
import { PrimaryButton, SecondaryButton } from '../kit.tsx'
import { deriveResultKind } from '../screens/ResultScreen.tsx'

/** 일시정지 — Figma 5페이지 */
export function PauseMenu() {
  const { closeOverlay, openOverlay, go, setSettingsReturn, setResultKind } =
    useUi()
  const restart = useRestart()
  const stopDialogue = useDialogue((s) => s.stop)
  const state = useGameState()

  const restartStage = () => {
    restart()
    stopDialogue()
    closeOverlay()
  }

  return (
    <div className="absolute inset-0 z-40 bg-black/65 backdrop-blur-[2px]">
      <div className="flex h-full flex-col justify-center px-[8%]">
        <h1 className="text-[clamp(1.8rem,4.4vw,2.9rem)] font-semibold tracking-tight text-ink">
          잠시 멈춤
        </h1>
        <p className="mt-3 text-[0.92rem] text-ink/65">
          현재 통화와 앱 상태는 유지됩니다.
        </p>

        <div className="mt-8 flex w-[min(26rem,60%)] flex-col gap-3">
          <PrimaryButton onClick={closeOverlay}>계속하기</PrimaryButton>
          <SecondaryButton onClick={() => openOverlay('quest')}>
            퀘스트 확인
          </SecondaryButton>
          <SecondaryButton
            onClick={() => {
              setSettingsReturn('pause')
              openOverlay('settings')
            }}
          >
            설정
          </SecondaryButton>
          <SecondaryButton onClick={restartStage}>스테이지 다시 시작</SecondaryButton>
          <SecondaryButton onClick={() => go('title')}>
            메인 메뉴로 나가기
          </SecondaryButton>
        </div>

        {/*
          Figma의 "발표용 결과 화면 확인".
          실제 플레이 중에도 현재 상태 기준 결과를 미리 볼 수 있어
          시연 중 어떤 결말이든 바로 보여줄 수 있습니다.
        */}
        <div className="absolute bottom-[12%] right-[8%] flex flex-col items-end gap-2">
          <SecondaryButton onClick={() => openOverlay('resultPicker')} className="w-[18rem]">
            발표용 결과 화면 확인
          </SecondaryButton>
          <button
            onClick={() => {
              setResultKind(deriveResultKind(state))
              go('result')
            }}
            className="text-[0.74rem] text-ink/40 underline-offset-4 hover:underline"
          >
            지금 상태로 결과 보기
          </button>
        </div>
      </div>
    </div>
  )
}
