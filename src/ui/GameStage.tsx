import { useEffect, useState } from 'react'
import type { ReactNode } from 'react'

/**
 * 고정 해상도 스테이지.
 *
 * 이 게임의 화면들은 Figma의 1600×900 레이아웃을 기준으로 그려져 있습니다.
 * 브라우저 창 크기와 확대 비율(125% 등)은 사용자마다 다르기 때문에,
 * 레이아웃을 창에 맞춰 늘이는 대신 **화면 전체를 통째로 축소**합니다.
 *
 *   - 어떤 창 크기에서도 Figma와 똑같은 배치가 유지됩니다
 *   - 버튼이 화면 밖으로 밀려 잘리는 일이 없습니다
 *   - 남는 영역은 검은 레터박스가 됩니다 (게임에서 흔한 방식)
 *
 * 이 안에서는 % 단위가 항상 1600×900 기준이므로 좌표 계산이 안정적입니다.
 * 반대로 vw/vh는 실제 창 기준이라 스테이지 안에서 쓰면 어긋납니다 — 쓰지 마세요.
 *
 * 주의: 가운데 정렬을 flex/grid의 center에 맡기면 안 됩니다.
 *       요소가 컨테이너보다 클 때 브라우저가 위쪽으로 붙여버려 아래가 잘립니다.
 *       그래서 위치를 직접 계산해 absolute로 배치합니다.
 */

export const STAGE_W = 1600
export const STAGE_H = 900

interface Fit {
  scale: number
  left: number
  top: number
}

export function GameStage({ children }: { children: ReactNode }) {
  const [fit, setFit] = useState<Fit>({ scale: 1, left: 0, top: 0 })

  useEffect(() => {
    const calc = () => {
      const w = window.innerWidth
      const h = window.innerHeight
      const scale = Math.min(w / STAGE_W, h / STAGE_H)
      setFit({
        scale,
        left: (w - STAGE_W * scale) / 2,
        top: (h - STAGE_H * scale) / 2,
      })
    }
    calc()
    window.addEventListener('resize', calc)
    // 브라우저 확대/축소와 전체화면 전환도 resize를 발생시킵니다
    return () => window.removeEventListener('resize', calc)
  }, [])

  return (
    <div className="relative h-full w-full overflow-hidden bg-black">
      <div
        className="absolute overflow-hidden"
        style={{
          left: fit.left,
          top: fit.top,
          width: STAGE_W,
          height: STAGE_H,
          transform: `scale(${fit.scale})`,
          transformOrigin: 'top left',
        }}
      >
        {children}
      </div>
    </div>
  )
}
