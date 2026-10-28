import { useDispatch, useGameState } from '../../store/gameStore.ts'
import type { AppId } from '../../engine/types.ts'

/**
 * 홈 화면.
 *
 * Figma "평범한 오후 Stage 01"의 앱 구성을 따릅니다.
 * 악성앱은 '보안인증센터'라는 그럴듯한 이름과 정상적인 아이콘으로 위장해
 * 목록에서 눈에 띄지 않습니다.
 */

export const APP_META: Record<AppId, { name: string; color: string; glyph: string }> = {
  dialer: { name: '전화', color: '#34c759', glyph: '✆' },
  messages: { name: '메시지', color: '#34c759', glyph: '💬' },
  bank: { name: '온담금융', color: '#1f6feb', glyph: '온' },
  gov: { name: '정부24', color: '#5856d6', glyph: '정' },
  browser: { name: 'Safari', color: '#0a84ff', glyph: '🧭' },
  notes: { name: '메모', color: '#ffd60a', glyph: '📝' },
  contacts: { name: '연락처', color: '#8e8e93', glyph: '👤' },
  settings: { name: '설정', color: '#636366', glyph: '⚙' },
  malicious: { name: '보안인증센터', color: '#0a84ff', glyph: '🛡' },
}

export function HomeScreen() {
  const state = useGameState()
  const dispatch = useDispatch()
  const device = state.heldDevice ? state.devices[state.heldDevice] : null
  if (!device) return null

  return (
    <div
      className="flex h-full flex-col"
      style={{
        background:
          'linear-gradient(170deg, #cfd8e6 0%, #e7e3ee 45%, #f3ece8 100%)',
      }}
    >
      <div className="grid grid-cols-4 gap-x-4 gap-y-5 px-6 pt-4">
        {device.installedApps.map((app) => (
          <button
            key={app}
            onClick={() => dispatch({ type: 'OPEN_APP', app })}
            className="flex flex-col items-center gap-1.5 transition active:scale-90"
          >
            <span
              className="grid h-[3.4rem] w-[3.4rem] place-items-center rounded-[1.1rem] text-xl text-white shadow-sm"
              style={{ background: APP_META[app].color }}
            >
              {APP_META[app].glyph}
            </span>
            <span className="text-[0.62rem] leading-tight text-black/75">
              {APP_META[app].name}
            </span>
          </button>
        ))}
      </div>

      <div className="mt-auto px-6 pb-8">
        <button
          onClick={() => dispatch({ type: 'PUT_DOWN_DEVICE' })}
          className="w-full rounded-2xl bg-black/15 py-3 text-[0.8rem] text-black/70 backdrop-blur-sm transition active:scale-[0.98]"
        >
          ↓ 휴대전화 내려놓기
        </button>
      </div>
    </div>
  )
}
