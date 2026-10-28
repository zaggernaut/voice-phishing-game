import { useState } from 'react'
import { RISKY_PERMISSIONS } from '../../engine/index.ts'
import { useDispatch, useGameState } from '../../store/gameStore.ts'
import type { PermissionId } from '../../engine/types.ts'
import { APP_META } from './HomeScreen.tsx'
import { StatusBar } from './StatusBar.tsx'

/**
 * 앱 화면들 — Figma "평범한 오후 Stage 01"의 라이트 iOS 디자인을 따릅니다.
 */
export function AppScreen() {
  const state = useGameState()
  const dispatch = useDispatch()
  const app = state.openApp
  if (!app) return null

  return (
    <div className="flex h-full flex-col bg-ios-bg text-ios-text">
      <StatusBar />
      <header className="flex h-11 shrink-0 items-center gap-2 border-b border-ios-sep/60 bg-white/70 px-3 backdrop-blur">
        <button
          onClick={() => dispatch({ type: 'CLOSE_APP' })}
          className="text-[0.86rem] text-ios-blue"
        >
          ‹ 뒤로
        </button>
        <span className="text-[0.86rem] font-medium">{APP_META[app].name}</span>
      </header>

      <div className="no-scrollbar min-h-0 flex-1 overflow-y-auto">
        {app === 'dialer' && <DialerApp />}
        {app === 'messages' && <MessagesApp />}
        {app === 'contacts' && <ContactsApp />}
        {app === 'browser' && <BrowserApp />}
        {app === 'notes' && <NotesApp />}
        {app === 'bank' && <BankApp />}
        {app === 'settings' && <SettingsApp />}
        {app === 'malicious' && <MaliciousApp />}
        {app === 'gov' && <Stub />}
      </div>
    </div>
  )
}

function Stub() {
  return (
    <p className="p-5 text-[0.8rem] text-ios-sub">
      이 앱 화면은 아직 구현되지 않았습니다.
    </p>
  )
}

/** iOS 스타일 그룹 리스트 */
function Group({ title, children }: { title?: string; children: React.ReactNode }) {
  return (
    <section className="px-4 pt-5">
      {title && (
        <h2 className="mb-2 px-1 text-[1.6rem] font-bold tracking-tight">{title}</h2>
      )}
      <div className="divide-y divide-ios-sep/70 overflow-hidden rounded-2xl bg-ios-card">
        {children}
      </div>
    </section>
  )
}

function Row({
  title,
  sub,
  right,
  onClick,
}: {
  title: string
  sub?: string
  right?: React.ReactNode
  onClick?: () => void
}) {
  return (
    <button
      onClick={onClick}
      disabled={!onClick}
      className="flex w-full items-center justify-between px-4 py-3 text-left transition active:bg-black/[0.04] disabled:active:bg-transparent"
    >
      <span className="min-w-0">
        <span className="block truncate text-[0.92rem]">{title}</span>
        {sub && <span className="mt-0.5 block truncate text-[0.74rem] text-ios-sub">{sub}</span>}
      </span>
      {right ?? <span className="ml-3 shrink-0 text-ios-sub">›</span>}
    </button>
  )
}

// ─────────────────────────────────────────────

function MessagesApp() {
  return (
    <Group title="메시지">
      <Row title="010-0000-4821" sub="거래 확인 안내를 확인해 주세요." />
      <Row title="딸" sub="엄마, 오후에 들를게요." />
    </Group>
  )
}

function ContactsApp() {
  const dispatch = useDispatch()
  return (
    <Group title="연락처">
      <Row
        title="딸"
        sub="휴대전화"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'person', person: 'daughter' } })
        }
      />
      <Row
        title="아들"
        sub="휴대전화"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'person', person: 'son' } })
        }
      />
      <Row
        title="집주인"
        sub="휴대전화"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'person', person: 'landlord' } })
        }
      />
    </Group>
  )
}

function BrowserApp() {
  const dispatch = useDispatch()
  return (
    <Group title="즐겨찾기">
      <Row
        title="온담금융"
        sub="게임 내 가상 기관"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } })
        }
      />
      <Row
        title="네이버 검색"
        sub="통제된 검색 결과"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'org', org: 'police' } })
        }
      />
    </Group>
  )
}

/**
 * 메모 앱 — Figma에 있는 "통화 내용" 메모.
 * 플레이어가 통화 내용을 직접 적어보게 해서
 * 무엇을 확인해야 하는지 스스로 정리하게 만드는 장치입니다.
 */
function NotesApp() {
  const [text, setText] = useState('')
  return (
    <div className="px-5 pt-5">
      <h2 className="text-[1.3rem] font-bold">통화 내용</h2>
      <ul className="mt-3 space-y-1 text-[0.86rem] text-ios-sub">
        <li>· 금융기관 담당자라고 주장함</li>
        <li>· 거래 확인을 요청함</li>
      </ul>
      <p className="mt-4 text-[0.86rem]">확인할 내용:</p>
      <textarea
        value={text}
        onChange={(e) => setText(e.target.value)}
        placeholder="직접 적어보세요"
        rows={5}
        className="mt-2 w-full resize-none rounded-xl bg-ios-card p-3 text-[0.86rem] outline-none placeholder:text-ios-sub"
      />
    </div>
  )
}

function DialerApp() {
  const dispatch = useDispatch()
  return (
    <Group title="키패드">
      <Row
        title="온담금융 고객센터"
        sub="공식 대표번호"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'org', org: 'bank' } })
        }
      />
      <Row
        title="경찰청"
        sub="공식 대표번호"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'org', org: 'police' } })
        }
      />
      <Row
        title="딸"
        sub="저장된 연락처"
        onClick={() =>
          dispatch({ type: 'PLACE_CALL', target: { kind: 'person', person: 'daughter' } })
        }
      />
      <Row
        title="010-0000-4821"
        sub="상담원이 알려준 번호"
        onClick={() => dispatch({ type: 'PLACE_CALL', target: { kind: 'scammerNumber' } })}
      />
    </Group>
  )
}

function BankApp() {
  const state = useGameState()
  const dispatch = useDispatch()
  const device = state.heldDevice ? state.devices[state.heldDevice] : null

  if (!device?.bankSession) {
    return (
      <div className="px-5 pt-6">
        <p className="text-[0.92rem]">로그인이 필요합니다.</p>
        <p className="mt-2 text-[0.78rem] leading-relaxed text-ios-sub">
          이 기기에는 내 계정이 로그인되어 있지 않습니다. 다른 사람의 기기에 내 금융
          계정을 로그인하는 것은 권장되지 않습니다.
        </p>
      </div>
    )
  }

  const verifiedLoan = state.verifiedFacts.includes('loanNotApplied')
  const verifiedAccount = state.verifiedFacts.includes('landlordAccount')

  return (
    <>
      <Group title="온담금융">
        <Row title="입출금 통장" sub="잔액" right={<span className="tabular-nums text-[0.92rem]">98,400,000원</span>} />
      </Group>

      <Group>
        {verifiedLoan ? (
          <Row title="거래 시도 내역" sub="조회된 건이 없습니다." right={<span />} />
        ) : (
          <Row
            title="거래 시도 내역 조회"
            onClick={() => dispatch({ type: 'VERIFY_FACT', fact: 'loanNotApplied' })}
          />
        )}
      </Group>

      <Group>
        {verifiedAccount ? (
          <Row
            title="확인된 계좌로 송금"
            onClick={() => dispatch({ type: 'TRANSFER_MONEY', to: 'landlord' })}
            right={<span className="text-ios-blue">송금</span>}
          />
        ) : (
          <Row title="송금 대상 계좌를 아직 확인하지 않았습니다." right={<span />} />
        )}
        {!state.damageOccurred && (
          <Row
            title="상담원이 안내한 계좌로 송금"
            onClick={() => dispatch({ type: 'TRANSFER_MONEY', to: 'scammer' })}
            right={<span className="text-ios-blue">송금</span>}
          />
        )}
      </Group>

      {state.damageOccurred && !state.postIncidentHandled && (
        <Group>
          <Row
            title="지급정지 요청 및 신고"
            onClick={() => dispatch({ type: 'REPORT_INCIDENT' })}
            right={<span className="text-ios-red">진행</span>}
          />
        </Group>
      )}
      <div className="h-6" />
    </>
  )
}

const PERMISSION_LABEL: Record<PermissionId, string> = {
  calls: '전화 걸기 및 관리',
  sms: '문자 메시지 읽기',
  accessibility: '접근성 — 화면 내용 읽기 및 제어',
}

/** 설정 — 플레이어가 "이상 징후"를 스스로 발견하는 곳 */
function SettingsApp() {
  const state = useGameState()
  const dispatch = useDispatch()
  const device = state.heldDevice ? state.devices[state.heldDevice] : null
  if (!device) return null

  const hasMalicious = device.installedApps.includes('malicious')

  return (
    <>
      <Group title="설정">
        <Row
          title="기본 전화 앱"
          right={
            <span
              className={`text-[0.86rem] ${
                device.callRouter === 'hijacked' ? 'text-ios-text' : 'text-ios-sub'
              }`}
            >
              {/* ★ 장악되면 여기가 바뀝니다. 알림은 없습니다. */}
              {device.callRouter === 'hijacked' ? '보안인증센터' : '전화'}
            </span>
          }
        />
        <Row
          title="비행기 모드"
          onClick={() =>
            dispatch({
              type: 'SET_NETWORK',
              device: device.id,
              network: device.network === 'online' ? 'airplane' : 'online',
            })
          }
          right={
            <span className="text-[0.86rem] text-ios-sub">
              {device.network === 'airplane' ? '켜짐' : '꺼짐'}
            </span>
          }
        />
      </Group>

      {hasMalicious && (
        <>
          <Group title="보안인증센터">
            {(Object.keys(PERMISSION_LABEL) as PermissionId[]).map((p) => (
              <Row
                key={p}
                title={PERMISSION_LABEL[p]}
                onClick={() =>
                  dispatch(
                    device.permissions[p]
                      ? { type: 'DENY_PERMISSION', permission: p }
                      : { type: 'GRANT_PERMISSION', permission: p },
                  )
                }
                right={
                  <span
                    className={`text-[0.86rem] ${
                      device.permissions[p] ? 'text-ios-red' : 'text-ios-sub'
                    }`}
                  >
                    {device.permissions[p] ? '허용됨' : '거부됨'}
                  </span>
                }
              />
            ))}
          </Group>
          <p className="px-6 pt-2 text-[0.66rem] leading-relaxed text-ios-sub">
            위험 권한: {RISKY_PERMISSIONS.map((p) => PERMISSION_LABEL[p]).join(', ')}
          </p>
        </>
      )}
      <div className="h-6" />
    </>
  )
}

function MaliciousApp() {
  return (
    <div className="px-5 pt-6">
      <p className="text-[0.92rem]">보안인증이 완료되었습니다.</p>
      <p className="mt-2 text-[0.8rem] leading-relaxed text-ios-sub">
        거래 확인이 진행 중입니다. 담당 상담원의 안내에 따라 주십시오.
      </p>
    </div>
  )
}
