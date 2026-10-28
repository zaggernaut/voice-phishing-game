import { useGameState } from '../../store/gameStore.ts'
import { AppScreen } from './AppScreen.tsx'
import { CallScreen } from './CallScreen.tsx'
import { HomeScreen } from './HomeScreen.tsx'
import { IncomingCallScreen } from './IncomingCallScreen.tsx'
import { StatusBar } from './StatusBar.tsx'

/**
 * 가상 휴대전화 화면.
 *
 * 우선순위: 수신 전화 > 통화 중 > 앱 열림 > 홈
 * 화면 전환이 상태에서 파생되므로 별도의 네비게이션 로직이 필요 없습니다.
 */
export function PhoneView() {
  const state = useGameState()

  if (state.incomingCall) return <IncomingCallScreen />
  if (state.activeCall) return <CallScreen />
  if (state.openApp) return <AppScreen />

  return (
    <div className="flex h-full flex-col">
      <div className="bg-[#cfd8e6]">
        <StatusBar />
      </div>
      <div className="min-h-0 flex-1">
        <HomeScreen />
      </div>
    </div>
  )
}
