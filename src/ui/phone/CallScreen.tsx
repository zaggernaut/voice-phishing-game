import { AnimatePresence, motion } from 'motion/react'
import { useEffect, useRef } from 'react'
import { canVerify } from '../../engine/index.ts'
import { useDispatch, useGameState } from '../../store/gameStore.ts'
import { useCurrentBeat, useDialogue } from '../../store/dialogueStore.ts'
import { StatusBar } from './StatusBar.tsx'
import type { ActiveCall, CallConnection, FactId } from '../../engine/types.ts'

/**
 * 통화 중 화면.
 *
 * 핵심 설계 — 화면은 "실제로 누구에게 연결되었는지" 알려주지 않습니다.
 * 플레이어가 건 상대의 이름을 그대로 표시합니다.
 * 가로채기가 일어났는지는 상대방의 말과 요구로 스스로 눈치채야 합니다.
 *
 * 설계보고서: "기기 장악 사실을 직접 알려주는 대신
 *              화면·알림·전화 연결 등의 간접적인 이상 징후를 제공한다"
 */

function intendedLabel(call: ActiveCall): string {
  const t = call.target
  if (t.kind === 'org') {
    return { bank: '온담금융 고객센터', police: '경찰청', realtor: '행복부동산' }[t.org]
  }
  if (t.kind === 'person') {
    return { daughter: '딸', son: '아들', scammer: '온담금융 보안관리팀' }[t.person]
  }
  return '010-0000-4821'
}

/** 대본이 없는 통화(플레이어가 직접 건 전화)의 한 줄 응답 */
function fallbackLine(c: CallConnection): string {
  switch (c.to) {
    case 'scammer':
      return '고객님, 아까 안내드린 대로 진행해 주셔야 합니다. 지금 처리하지 않으시면 계좌가 정지됩니다.'
    case 'org':
      if (c.org === 'bank')
        return '고객님 명의로 접수된 건은 조회되지 않습니다. 저희가 먼저 전화를 드린 기록도 없습니다.'
      if (c.org === 'police')
        return '그 번호는 저희 공식 번호가 아닙니다. 지금 통화 중이시라면 끊으시고 절대 송금하지 마십시오.'
      return '계약서에 적힌 계좌가 맞습니다. 다시 불러드릴게요.'
    case 'person':
      if (c.person === 'daughter')
        return '엄마, 그거 보이스피싱이야. 아무것도 하지 말고 내 폰으로 같이 확인해보자.'
      if (c.person === 'son') return '어머니, 그런 전화는 일단 끊으세요.'
      return '...'
    case 'failed':
      return c.reason === 'offline'
        ? '네트워크에 연결되어 있지 않습니다.'
        : '연결할 수 없습니다.'
  }
}

const FACTS: { id: FactId; label: string }[] = [
  { id: 'loanNotApplied', label: '내 명의 거래 시도가 없었음을 확인' },
  { id: 'callerIsFake', label: '그 전화가 온담금융 발신이 아님을 확인' },
  { id: 'landlordAccount', label: '정상 송금 계좌를 확인' },
]

export function CallScreen() {
  const state = useGameState()
  const dispatch = useDispatch()
  const beat = useCurrentBeat()
  const choose = useDialogue((s) => s.choose)
  const scrollRef = useRef<HTMLDivElement>(null)

  const call = state.activeCall

  // 새 대사가 오면 아래로 스크롤
  useEffect(() => {
    scrollRef.current?.scrollTo({ top: 999999, behavior: 'smooth' })
  }, [beat?.id])

  if (!call) return null

  const line = beat ? beat.line : fallbackLine(call.connection)
  const verifiable = FACTS.filter((f) => canVerify(state, f.id))

  return (
    <div className="flex h-full flex-col bg-phone-screen">
      <StatusBar dark />

      <div className="shrink-0 px-6 pb-4 pt-6 text-center">
        <p className="text-[0.68rem] tracking-wide text-white/40">통화 중</p>
        <h1 className="mt-1.5 text-[1.3rem] font-medium text-white">
          {intendedLabel(call)}
        </h1>
      </div>

      <div ref={scrollRef} className="no-scrollbar min-h-0 flex-1 overflow-y-auto px-5">
        <AnimatePresence mode="wait">
          <motion.p
            key={beat?.id ?? 'fallback'}
            initial={{ opacity: 0, y: 8 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0 }}
            transition={{ duration: 0.25 }}
            className="rounded-2xl bg-white/[0.07] p-4 text-[0.88rem] leading-relaxed text-white/90"
          >
            {line}
          </motion.p>
        </AnimatePresence>

        {/* 대본 선택지 */}
        {beat?.replies && (
          <div className="mt-4 space-y-2 pb-4">
            {beat.replies.map((r, i) => (
              <motion.button
                key={r.text}
                initial={{ opacity: 0, y: 6 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ delay: 0.15 + i * 0.07 }}
                onClick={() => choose(r)}
                className="w-full rounded-2xl border border-white/12 bg-white/[0.04] px-4 py-3 text-left text-[0.84rem] leading-snug text-white/85 transition active:scale-[0.98]"
              >
                {r.text}
              </motion.button>
            ))}
          </div>
        )}

        {/* 지금 이 통화로 확인 가능한 사실.
            가로채인 통화에서는 아무것도 나타나지 않습니다. */}
        {verifiable.length > 0 && (
          <div className="mt-4 space-y-2 pb-4">
            {verifiable.map((f) => (
              <button
                key={f.id}
                onClick={() => dispatch({ type: 'VERIFY_FACT', fact: f.id })}
                className="w-full rounded-2xl border border-safe/40 bg-safe/10 px-4 py-3 text-left text-[0.84rem] text-white/90 transition active:scale-[0.98]"
              >
                ✓ {f.label}
              </button>
            ))}
          </div>
        )}
      </div>

      <div className="shrink-0 px-8 pb-10 pt-4">
        <button
          onClick={() => dispatch({ type: 'END_CALL' })}
          className="mx-auto grid h-[4.2rem] w-[4.2rem] place-items-center rounded-full bg-ios-red text-2xl text-white transition active:scale-90"
          aria-label="통화 종료"
        >
          ✆
        </button>
      </div>
    </div>
  )
}
