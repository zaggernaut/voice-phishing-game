import { AnimatePresence, motion } from 'motion/react'
import { useGameState } from '../store/gameStore.ts'
import { useCurrentBeat } from '../store/dialogueStore.ts'
import { useUi } from '../store/uiStore.ts'
import type { Speaker } from '../scenario/stage01.ts'

/**
 * 화면 하단 자막 — Figma 21~22페이지의 "자녀 · 대사" 형식.
 *
 * 13주차에 음성(ElevenLabs)을 붙이면 들리는 말과 같은 내용이 여기 표시됩니다.
 * 지금은 대본 텍스트를 그대로 보여주고, 설정에서 끌 수 있습니다.
 */

const SPEAKER_LABEL: Record<Speaker, string> = {
  scammer: '상담원',
  me: '나',
  daughter: '자녀',
  bank: '온담금융',
  narrator: '',
}

export function Subtitle() {
  const subtitlesOn = useUi((s) => s.settings.subtitles)
  const beat = useCurrentBeat()
  const state = useGameState()

  const show = subtitlesOn && !!beat && !!state.activeCall
  const label = beat ? SPEAKER_LABEL[beat.speaker] : ''

  return (
    <div className="pointer-events-none absolute inset-x-0 bottom-0 z-30 flex justify-center pb-8">
      <AnimatePresence mode="wait">
        {show && (
          <motion.p
            key={beat.id}
            initial={{ opacity: 0, y: 6 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0 }}
            transition={{ duration: 0.22 }}
            className="max-w-[70%] rounded-[0.35rem] bg-black/55 px-5 py-2.5 text-center text-[0.95rem] leading-relaxed text-ink backdrop-blur-sm"
          >
            {label && <span className="text-ink/55">{label} · </span>}
            {beat.line}
          </motion.p>
        )}
      </AnimatePresence>
    </div>
  )
}
