import { useUi } from '../../store/uiStore.ts'
import type { TextScale } from '../../store/uiStore.ts'
import { SecondaryButton } from '../kit.tsx'

/** 설정 — Figma 6페이지 */
export function SettingsPanel() {
  const { settings, patchSettings, settingsReturn, openOverlay, closeOverlay, go } =
    useUi()

  const close = () => {
    if (settingsReturn === 'title') go('title')
    else if (settingsReturn) openOverlay(settingsReturn)
    else closeOverlay()
  }

  const toggleFullscreen = async () => {
    const next = !settings.fullscreen
    try {
      if (next) await document.documentElement.requestFullscreen()
      else if (document.fullscreenElement) await document.exitFullscreen()
      patchSettings({ fullscreen: next })
    } catch {
      // 브라우저가 거부할 수 있습니다 (사용자 제스처 필요 등). 조용히 무시합니다.
      patchSettings({ fullscreen: !!document.fullscreenElement })
    }
  }

  return (
    <div className="absolute inset-0 z-50 bg-black/75 backdrop-blur-[2px]">
      <div className="no-scrollbar h-full overflow-y-auto px-[8%] py-[5%]">
        <h1 className="text-[clamp(1.7rem,4.2vw,2.7rem)] font-semibold tracking-tight text-ink">
          설정
        </h1>
        <p className="mt-2 text-[0.82rem] text-ink/50">
          음량 값은 저장되며, 실제 오디오 적용은 사운드 작업 단계에서 연결합니다.
        </p>

        <div className="mt-9 max-w-[46rem] space-y-6">
          <Slider
            label="전체 음량"
            value={settings.masterVolume}
            onChange={(v) => patchSettings({ masterVolume: v })}
          />
          <Slider
            label="음성 대화 음량"
            value={settings.voiceVolume}
            onChange={(v) => patchSettings({ voiceVolume: v })}
          />
          <Slider
            label="효과음 음량"
            value={settings.sfxVolume}
            onChange={(v) => patchSettings({ sfxVolume: v })}
          />

          <Row label="자막 표시">
            <Toggle
              on={settings.subtitles}
              onClick={() => patchSettings({ subtitles: !settings.subtitles })}
            />
            <span className="ml-3 text-[0.88rem] text-ink/70">
              {settings.subtitles ? '켬' : '끔'}
            </span>
          </Row>

          <Row label="글자 크기">
            <div className="flex overflow-hidden rounded-[0.35rem] bg-panel/85">
              {(
                [
                  ['small', '작게'],
                  ['base', '기본'],
                  ['large', '크게'],
                ] as [TextScale, string][]
              ).map(([v, l]) => (
                <button
                  key={v}
                  onClick={() => patchSettings({ textScale: v })}
                  className={`px-6 py-2.5 text-[0.88rem] transition ${
                    settings.textScale === v
                      ? 'bg-accent text-black/85'
                      : 'text-ink/75 hover:bg-panel-soft'
                  }`}
                >
                  {l}
                </button>
              ))}
            </div>
          </Row>

          <Row label="전체 화면">
            <Toggle on={settings.fullscreen} onClick={toggleFullscreen} />
          </Row>
        </div>

        <div className="mt-10">
          <SecondaryButton onClick={close} className="w-[16rem]">
            닫기 · 이전 화면
          </SecondaryButton>
        </div>
      </div>
    </div>
  )
}

function Row({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div className="grid grid-cols-[9rem_1fr] items-center gap-6">
      <span className="text-[0.98rem] text-ink">{label}</span>
      <div className="flex items-center">{children}</div>
    </div>
  )
}

function Slider({
  label,
  value,
  onChange,
}: {
  label: string
  value: number
  onChange: (v: number) => void
}) {
  return (
    <Row label={label}>
      <input
        type="range"
        min={0}
        max={100}
        value={value}
        onChange={(e) => onChange(Number(e.target.value))}
        aria-label={label}
        className="h-1 w-full max-w-[28rem] cursor-pointer appearance-none rounded-full bg-ink/25 accent-accent"
      />
      <span className="ml-4 w-12 shrink-0 text-right text-[0.9rem] tabular-nums text-ink/80">
        {value}%
      </span>
    </Row>
  )
}

function Toggle({ on, onClick }: { on: boolean; onClick: () => void }) {
  return (
    <button
      onClick={onClick}
      role="switch"
      aria-checked={on}
      className={`relative h-7 w-[3.2rem] rounded-full transition ${
        on ? 'bg-[#7fa88f]' : 'bg-ink/25'
      }`}
    >
      <span
        className={`absolute top-1 h-5 w-5 rounded-full bg-white transition-all ${
          on ? 'left-[1.55rem]' : 'left-1'
        }`}
      />
    </button>
  )
}
