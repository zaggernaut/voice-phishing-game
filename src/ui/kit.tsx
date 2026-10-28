import type { ReactNode } from 'react'

/**
 * Figma "평범한 오후" 메뉴 화면에서 반복되는 요소들.
 * 버튼 두 종류와 어두운 배경 레이어가 전부입니다.
 */

/** 크림색 주 버튼 */
export function PrimaryButton({
  children,
  onClick,
  className = '',
}: {
  children: ReactNode
  onClick?: () => void
  className?: string
}) {
  return (
    <button
      onClick={onClick}
      className={`rounded-[0.35rem] bg-accent px-6 py-3 text-[0.95rem] text-black/85 transition hover:brightness-105 active:scale-[0.985] ${className}`}
    >
      {children}
    </button>
  )
}

/** 딥그린 보조 버튼 */
export function SecondaryButton({
  children,
  onClick,
  disabled,
  className = '',
}: {
  children: ReactNode
  onClick?: () => void
  disabled?: boolean
  className?: string
}) {
  return (
    <button
      onClick={onClick}
      disabled={disabled}
      className={`rounded-[0.35rem] bg-panel/85 px-6 py-3 text-[0.95rem] text-ink transition hover:bg-panel-soft/90 active:scale-[0.985] disabled:cursor-not-allowed disabled:opacity-45 disabled:hover:bg-panel/85 ${className}`}
    >
      {children}
    </button>
  )
}

/**
 * 메뉴 화면 공통 배경.
 * 거실 사진을 어둡게 깔아 "같은 공간 안에서 메뉴를 연다"는 느낌을 유지합니다.
 */
export function MenuBackdrop({ children }: { children: ReactNode }) {
  return (
    <div className="relative h-full w-full overflow-hidden bg-room-bg">
      <img
        src="/photos/room-dim.webp"
        alt=""
        draggable={false}
        className="pointer-events-none absolute inset-0 h-full w-full select-none object-cover"
      />
      <div className="pointer-events-none absolute inset-0 bg-black/25" />
      <div className="relative h-full w-full">{children}</div>
    </div>
  )
}
