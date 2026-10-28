import type { ReactNode } from 'react'

/**
 * 반응형 셸.
 *
 *   모바일 — 화면을 꽉 채웁니다. 프레임이 없어 "내 폰이 곧 게임 속 폰"이 됩니다.
 *   데스크톱 — 가운데에 휴대전화 기기 모양 프레임을 그리고 그 안에 게임을 넣습니다.
 *
 * 레이아웃을 두 벌 만들지 않고 하나로 양쪽을 커버합니다.
 * 최종 데모와 발표는 노트북으로 하게 되므로 데스크톱 표현도 중요합니다.
 */
export function AppShell({ children }: { children: ReactNode }) {
  return (
    <div className="h-full w-full bg-room-bg">
      {/* ── 모바일: 전체화면 ── */}
      <div className="h-full w-full md:hidden">
        <SafeArea>{children}</SafeArea>
      </div>

      {/* ── 데스크톱: 폰 프레임 ── */}
      <div className="hidden h-full w-full place-items-center md:grid">
        <DesktopBackdrop />
        <PhoneFrame>{children}</PhoneFrame>
      </div>
    </div>
  )
}

/** 아이폰 노치·홈 인디케이터 영역을 피합니다 */
function SafeArea({ children }: { children: ReactNode }) {
  return (
    <div
      className="h-full w-full"
      style={{
        paddingTop: 'env(safe-area-inset-top)',
        paddingBottom: 'env(safe-area-inset-bottom)',
      }}
    >
      {children}
    </div>
  )
}

/** 데스크톱에서 폰 뒤에 깔리는 배경 (나중에 방 사진으로 교체) */
function DesktopBackdrop() {
  return (
    <div
      aria-hidden
      className="pointer-events-none absolute inset-0"
      style={{
        background:
          'radial-gradient(ellipse 80% 60% at 50% 40%, #23242b 0%, #15161a 60%, #0d0e11 100%)',
      }}
    />
  )
}

/**
 * 데스크톱용 휴대전화 기기 프레임.
 * 베젤, 그림자, 둥근 모서리로 "손에 든 물건"처럼 보이게 합니다.
 */
function PhoneFrame({ children }: { children: ReactNode }) {
  return (
    <div className="relative" style={{ perspective: '1600px' }}>
      <div
        className="relative box-content overflow-hidden rounded-[2.4rem] bg-phone-bezel p-[0.55rem]"
        style={{
          // 높이를 먼저 정하고 가로세로비로 너비를 계산합니다.
          // box-content 이므로 패딩은 이 크기에 더해집니다.
          height: 'min(46rem, 84vh)',
          aspectRatio: '9 / 19.5',
          boxShadow:
            '0 2.5rem 5rem -1rem rgba(0,0,0,0.75), 0 0 0 1px rgba(255,255,255,0.07), inset 0 0 0 1px rgba(255,255,255,0.04)',
          transform: 'rotateX(1.5deg)',
        }}
      >
        <div className="h-full w-full overflow-hidden rounded-[2rem] bg-phone-screen">
          {children}
        </div>
        {/* 하단 홈 인디케이터 */}
        <div className="pointer-events-none absolute bottom-[1.1rem] left-1/2 z-30 h-1 w-[28%] -translate-x-1/2 rounded-full bg-white/25" />
      </div>
    </div>
  )
}
