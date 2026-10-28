import { AnimatePresence, motion } from 'motion/react'
import { useEffect } from 'react'
import { useDispatch, useGameState, useViewMode } from '../../store/gameStore.ts'
import { SCAMMER_DISPLAY_NAME } from '../../scenario/stage01.ts'
import { PhoneView } from '../phone/PhoneView.tsx'
import { RoomView } from '../room/RoomView.tsx'
import { ResultView } from '../result/ResultView.tsx'

/** 게임 시작 후 몇 ms 뒤에 전화가 걸려오는가 */
const FIRST_CALL_DELAY = 2600

/**
 * 방 ↔ 폰 전환, 그리고 Stage 01 오프닝.
 *
 * 오프닝: 거실을 잠깐 둘러볼 시간을 준 뒤 탁자 위 휴대전화가 울립니다.
 * 플레이어가 그 지점을 누르면 수신 화면이 올라오고, 받으면 통화가 시작됩니다.
 *
 * 폰을 아래로 끌어내리면 "폰을 내리는" 동작이 되어 방으로 돌아갑니다.
 * 실제로 폰을 내리는 동작과 같아서 설명이 필요 없는 조작입니다.
 */
export function GameView() {
  const state = useGameState()
  const dispatch = useDispatch()
  const view = useViewMode()
  /**
   * 오프닝 — 첫 전화.
   *
   * "이미 울렸는가"를 ref가 아니라 게임 로그에서 판단합니다.
   * ref를 쓰면 React StrictMode가 개발 모드에서 effect를 두 번 실행할 때
   * 첫 실행이 ref를 세우고 cleanup이 타이머를 지워버려, 전화가 영영 오지 않습니다.
   * 로그를 기준으로 삼으면 재시도(restart) 시 자동으로 초기화되기도 합니다.
   */
  const alreadyRang = state.log.some(
    (e) => e.action.type === 'SCENARIO_INCOMING_CALL',
  )

  useEffect(() => {
    if (state.phase !== 'playing' || alreadyRang) return

    const id = setTimeout(() => {
      dispatch({
        type: 'SCENARIO_INCOMING_CALL',
        device: 'myPhone',
        from: 'scammer',
        displayName: SCAMMER_DISPLAY_NAME,
      })
    }, FIRST_CALL_DELAY)
    return () => clearTimeout(id)
  }, [dispatch, state.phase, alreadyRang])

  if (state.phase === 'ended') return <ResultView />

  // 수신 중에는 방에서 폰 지점을 눌러야 화면이 올라옵니다
  const phoneUp = view === 'phone' && (state.heldDevice !== null || !state.incomingCall)

  return (
    <div className="relative h-full w-full overflow-hidden">
      <RoomView />

      <AnimatePresence>
        {phoneUp && (
          <motion.div
            key="phone"
            className="absolute inset-0 z-20"
            initial={{ y: '100%' }}
            animate={{ y: 0 }}
            exit={{ y: '100%' }}
            transition={{ type: 'spring', stiffness: 320, damping: 34 }}
            drag={state.activeCall || state.incomingCall ? false : 'y'}
            dragConstraints={{ top: 0, bottom: 0 }}
            dragElastic={{ top: 0, bottom: 0.6 }}
            onDragEnd={(_, info) => {
              if (info.offset.y > 140 || info.velocity.y > 600) {
                dispatch({ type: 'PUT_DOWN_DEVICE' })
              }
            }}
          >
            {/* 통화 중이 아닐 때만 드래그 손잡이 */}
            {!state.activeCall && !state.incomingCall && (
              <div className="absolute inset-x-0 top-0 z-30 flex justify-center pt-2">
                <div className="h-1 w-10 rounded-full bg-black/25" />
              </div>
            )}
            <PhoneView />
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  )
}
