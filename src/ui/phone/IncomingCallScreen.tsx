import { motion } from 'motion/react'
import { useDispatch, useGameState } from '../../store/gameStore.ts'
import { useDialogue } from '../../store/dialogueStore.ts'
import { stage01Call } from '../../scenario/stage01.ts'

/**
 * 수신 전화 화면 (iOS 스타일).
 *
 * 화면에 뜨는 이름은 사기범이 사칭한 이름입니다.
 * 실제 발신자가 누구인지 게임은 알려주지 않습니다.
 */
export function IncomingCallScreen() {
  const state = useGameState()
  const dispatch = useDispatch()
  const startDialogue = useDialogue((s) => s.start)
  const call = state.incomingCall
  if (!call) return null

  const answer = () => {
    dispatch({ type: 'ANSWER_CALL' })
    startDialogue(stage01Call)
  }

  return (
    <div className="relative flex h-full flex-col items-center justify-between overflow-hidden bg-phone-screen px-8 pb-16 pt-24">
      {/* 배경 그라데이션 */}
      <div
        aria-hidden
        className="absolute inset-0"
        style={{
          background:
            'radial-gradient(ellipse 90% 55% at 50% 18%, #3a3a3e 0%, #1c1c1e 60%, #121214 100%)',
        }}
      />

      <div className="relative text-center">
        <p className="text-[0.72rem] tracking-wide text-white/45">휴대전화</p>
        <h1 className="mt-3 text-[1.65rem] font-medium leading-tight text-white">
          {call.displayName}
        </h1>
        <p className="mt-2 text-[0.82rem] text-white/40">010-0000-4821</p>
      </div>

      <motion.div
        aria-hidden
        className="relative h-24 w-24 rounded-full border border-white/12"
        animate={{ scale: [1, 1.14, 1], opacity: [0.55, 0.12, 0.55] }}
        transition={{ duration: 1.5, repeat: Infinity, ease: 'easeInOut' }}
      />

      <div className="relative flex w-full items-center justify-between px-2">
        <button
          onClick={() => dispatch({ type: 'REJECT_CALL' })}
          className="flex flex-col items-center gap-2.5"
        >
          <span className="grid h-[4.2rem] w-[4.2rem] place-items-center rounded-full bg-ios-red text-2xl text-white transition active:scale-90">
            ✕
          </span>
          <span className="text-[0.72rem] text-white/60">거절</span>
        </button>

        <button onClick={answer} className="flex flex-col items-center gap-2.5">
          <motion.span
            className="grid h-[4.2rem] w-[4.2rem] place-items-center rounded-full bg-ios-green text-2xl text-white"
            animate={{ scale: [1, 1.06, 1] }}
            transition={{ duration: 1.5, repeat: Infinity, ease: 'easeInOut' }}
          >
            ✆
          </motion.span>
          <span className="text-[0.72rem] text-white/60">받기</span>
        </button>
      </div>
    </div>
  )
}
