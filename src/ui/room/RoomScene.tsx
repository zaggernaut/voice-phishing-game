import { AnimatePresence, motion } from 'motion/react'
import { useEffect } from 'react'
import { useDispatch, useGameState } from '../../store/gameStore.ts'
import { useUi } from '../../store/uiStore.ts'
import { SCAMMER_DISPLAY_NAME } from '../../scenario/stage01.ts'
import { PhoneView } from '../phone/PhoneView.tsx'
import { Subtitle } from '../Subtitle.tsx'

/** 게임이 시작되고 몇 ms 뒤에 전화가 걸려오는가 */
const FIRST_CALL_DELAY = 3200

/**
 * 인게임 화면 — Figma 4페이지 이후.
 *
 * 거실을 테이블 앞에 앉은 시점에서 바라봅니다.
 * 휴대전화는 방 안의 "물건"으로 탁자 위에 놓여 있고,
 * 누르면 손에 든 것처럼 확대됩니다.
 */
export function RoomScene() {
  const state = useGameState()
  const dispatch = useDispatch()
  const openOverlay = useUi((s) => s.openOverlay)

  /**
   * 전화기를 손에 들고 있는가.
   *
   * 전화가 울리는 동안에도 전화기는 탁자 위에 그대로 있습니다.
   * 플레이어가 직접 집어들어야 수신 화면을 크게 볼 수 있습니다.
   */
  const held = state.heldDevice !== null
  const ringing = !!state.incomingCall

  /**
   * 오프닝 — 첫 전화.
   * "이미 울렸는가"를 ref가 아니라 게임 로그에서 판단합니다.
   * ref를 쓰면 React StrictMode가 개발 모드에서 effect를 두 번 실행할 때
   * 첫 실행이 ref를 세우고 cleanup이 타이머를 지워, 전화가 영영 오지 않습니다.
   */
  const alreadyRang = state.log.some((e) => e.action.type === 'SCENARIO_INCOMING_CALL')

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

  const pickUp = () => dispatch({ type: 'PICK_UP_DEVICE', device: 'myPhone' })
  const putDown = () => dispatch({ type: 'PUT_DOWN_DEVICE' })

  return (
    <div className="relative h-full w-full overflow-hidden bg-room-bg">
      <img
        src="/photos/room.webp"
        alt=""
        draggable={false}
        className="pointer-events-none absolute inset-0 h-full w-full select-none object-cover"
      />

      {/* 폰을 들고 있는 동안에는 방을 살짝 어둡게 — 시선이 화면에 모입니다 */}
      <motion.div
        aria-hidden
        className="pointer-events-none absolute inset-0 bg-black"
        animate={{ opacity: held ? 0.5 : 0 }}
        transition={{ duration: 0.35 }}
      />

      {/* 들고 있을 때 바깥을 누르면 내려놓기 */}
      {held && (
        <button
          onClick={putDown}
          aria-label="휴대전화 내려놓기"
          className="absolute inset-0 z-10 cursor-default"
        />
      )}

      {/* 탁자 위 전화기 ↔ 손에 든 전화기 */}
      <PhoneObject held={held} ringing={ringing} onPickUp={pickUp} />

      {/* 일시정지 */}
      <button
        onClick={() => openOverlay('pause')}
        aria-label="일시정지"
        className="absolute right-5 top-5 z-30 grid h-10 w-10 place-items-center rounded-[0.35rem] bg-panel/85 text-ink backdrop-blur-sm transition hover:bg-panel-soft"
      >
        <span className="text-[0.9rem] tracking-[0.1em]">II</span>
      </button>

      {/* 상황 안내 (전화 오기 전) */}
      <AnimatePresence>
        {!held && !ringing && !state.activeCall && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            className="pointer-events-none absolute inset-x-0 top-0 bg-gradient-to-b from-black/45 to-transparent px-8 pb-16 pt-7"
          >
            <p className="text-[0.68rem] tracking-[0.2em] text-ink/45">
              STAGE 01 · 평범한 오후
            </p>
            <p className="mt-2 text-[1.05rem] text-ink drop-shadow">
              테이블 앞에 앉아 오후를 보내고 있습니다.
            </p>
          </motion.div>
        )}
      </AnimatePresence>

      <Subtitle />
    </div>
  )
}

/**
 * 휴대전화 오브젝트.
 *
 * 기준 크기는 "손에 든 상태"이고, 탁자 위 상태는 그것을 축소·회전·이동한 것입니다.
 * 크기를 바꾸는 대신 scale을 쓰기 때문에 전환이 부드럽고,
 * 안에 들어 있는 화면 레이아웃이 전환 중에 다시 계산되지 않습니다.
 */
function PhoneObject({
  held,
  ringing,
  onPickUp,
}: {
  held: boolean
  ringing: boolean
  onPickUp: () => void
}) {
  return (
    <motion.div
      className="absolute left-1/2 top-1/2 z-20"
      style={{
        // 스테이지(1600x900) 기준 고정 크기. vh/vw를 쓰면 창 크기에 따라 어긋납니다.
        height: 700,
        aspectRatio: '9 / 19.5',
        translateX: '-50%',
        translateY: '-50%',
      }}
      initial={false}
      animate={
        held
          ? { scale: 1, x: 0, y: 0, rotate: -1.5 }
          : { scale: 0.168, x: -62, y: 268, rotate: -11 }
      }
      transition={{ type: 'spring', stiffness: 170, damping: 24 }}
    >
      {/* 울릴 때 눈에 띄도록 */}
      {!held && ringing && (
        <motion.div
          aria-hidden
          className="absolute -inset-[30%] rounded-[50%]"
          style={{ background: 'radial-gradient(circle, rgba(52,199,89,0.5), transparent 62%)' }}
          animate={{ scale: [1, 1.25, 1], opacity: [0.85, 0.25, 0.85] }}
          transition={{ duration: 1.1, repeat: Infinity, ease: 'easeOut' }}
        />
      )}

      <div
        className="relative h-full w-full overflow-hidden rounded-[2.2rem] bg-phone-bezel p-[0.5rem]"
        style={{
          boxShadow:
            '0 2rem 4rem -1rem rgba(0,0,0,0.6), 0 0 0 1px rgba(255,255,255,0.08)',
        }}
      >
        <div className="h-full w-full overflow-hidden rounded-[1.85rem] bg-phone-screen">
          <PhoneView />
        </div>
      </div>

      {/* 탁자 위에 있을 때만 누를 수 있는 넓은 터치 영역 */}
      {!held && (
        <button
          onClick={onPickUp}
          aria-label="휴대전화 집어들기"
          className="absolute -inset-[40%] z-10"
        />
      )}
    </motion.div>
  )
}
