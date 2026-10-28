import { motion, useMotionValue } from 'motion/react'
import { useEffect, useRef, useState } from 'react'
import { useDispatch, useGameState } from '../../store/gameStore.ts'
import type { DeviceId } from '../../engine/types.ts'

/**
 * 거실 1인칭 화면.
 *
 * 사진이 세로 화면보다 가로로 넓기 때문에, 좌우로 끌어서 둘러봅니다.
 * "고개를 돌린다"는 동작과 같아서 설명이 필요 없고,
 * 가로 사진을 세로 화면에 억지로 욱여넣는 문제도 함께 해결됩니다.
 *
 * 핫스팟 좌표는 사진 기준 퍼센트입니다. 사진을 교체하면 이 값만 맞추면 됩니다.
 */

interface Hotspot {
  id: string
  device?: DeviceId
  label: string
  /** 사진 속 중심 위치 (%) */
  cx: number
  cy: number
}

const HOTSPOTS: Hotspot[] = [
  { id: 'myPhone', device: 'myPhone', label: '내 휴대전화', cx: 52.4, cy: 55.4 },
  {
    id: 'daughterPhone',
    device: 'daughterPhone',
    label: '딸에게 말 걸기',
    cx: 39.5,
    cy: 49.5,
  },
]

export function RoomView() {
  const state = useGameState()
  const dispatch = useDispatch()
  const containerRef = useRef<HTMLDivElement>(null)
  const [bounds, setBounds] = useState({ left: 0, right: 0 })
  const [imgW, setImgW] = useState(0)
  const x = useMotionValue(0)

  /**
   * 사진이 화면보다 얼마나 넓은지 계산해 좌우 이동 범위를 정하고,
   * 시작 시점에는 탁자 위 휴대전화가 보이도록 시야를 맞춥니다.
   * (그냥 x=0으로 두면 사진 왼쪽 끝 현관만 보입니다)
   */
  useEffect(() => {
    const update = () => {
      const el = containerRef.current
      if (!el) return
      const h = el.clientHeight
      const w = h * (1920 / 1280) // 사진 가로세로비
      setImgW(w)
      const overflow = Math.max(0, w - el.clientWidth)
      setBounds({ left: -overflow, right: 0 })

      // 내 휴대전화 핫스팟을 화면 가운데로
      const focus = HOTSPOTS[0].cx / 100
      const want = -(w * focus - el.clientWidth / 2)
      x.set(Math.min(0, Math.max(-overflow, want)))
    }
    update()
    window.addEventListener('resize', update)
    return () => window.removeEventListener('resize', update)
  }, [x])

  const ringing = state.incomingCall?.device === 'myPhone'

  return (
    <div ref={containerRef} className="relative h-full w-full overflow-hidden bg-black">
      <motion.div
        className="absolute inset-y-0 left-0"
        style={{ width: imgW || '100%', x }}
        drag="x"
        dragConstraints={bounds}
        dragElastic={0.06}
        dragMomentum={false}
      >
        <img
          src="/photos/living-room.webp"
          alt=""
          draggable={false}
          className="h-full w-full object-cover select-none"
        />

        {HOTSPOTS.map((h) => {
          const device = h.device ? state.devices[h.device] : null
          if (device && !device.reachable) return null
          const isRingingPhone = h.id === 'myPhone' && ringing

          return (
            <button
              key={h.id}
              onClick={() => {
                if (h.device) dispatch({ type: 'PICK_UP_DEVICE', device: h.device })
              }}
              className="absolute grid -translate-x-1/2 -translate-y-1/2 place-items-center"
              style={{ left: `${h.cx}%`, top: `${h.cy}%`, width: 64, height: 64 }}
              aria-label={h.label}
            >
              {/* 전화가 울리는 중이면 눈에 띄게 */}
              {isRingingPhone && (
                <motion.span
                  className="absolute rounded-full"
                  style={{
                    width: 64,
                    height: 64,
                    background: 'rgba(52,199,89,0.35)',
                    boxShadow: '0 0 2rem 0.5rem rgba(52,199,89,0.35)',
                  }}
                  animate={{ scale: [1, 1.5, 1], opacity: [0.9, 0.1, 0.9] }}
                  transition={{ duration: 1.1, repeat: Infinity, ease: 'easeOut' }}
                />
              )}
              <span
                className="relative h-3.5 w-3.5 rounded-full ring-2 ring-white/70"
                style={{
                  background: isRingingPhone ? '#34c759' : 'rgba(255,255,255,0.55)',
                }}
              />
              <span className="absolute top-[70%] whitespace-nowrap rounded-full bg-black/55 px-2 py-0.5 text-[0.6rem] text-white/90 backdrop-blur-sm">
                {h.label}
              </span>
            </button>
          )
        })}
      </motion.div>

      {/* 상황 안내 */}
      <div className="pointer-events-none absolute inset-x-0 top-0 bg-gradient-to-b from-black/55 to-transparent px-5 pb-12 pt-6">
        <p className="text-[0.6rem] tracking-[0.2em] text-white/50">평범한 오후</p>
        <p className="mt-1.5 text-[0.95rem] leading-snug text-white drop-shadow">
          {ringing ? '휴대전화가 울리고 있습니다.' : '거실에서 쉬고 있습니다.'}
        </p>
      </div>

      <div className="pointer-events-none absolute inset-x-0 bottom-0 bg-gradient-to-t from-black/55 to-transparent pb-5 pt-10 text-center">
        <p className="text-[0.62rem] text-white/50">
          좌우로 끌어서 둘러보고, 물건을 눌러 사용하세요
        </p>
      </div>
    </div>
  )
}
