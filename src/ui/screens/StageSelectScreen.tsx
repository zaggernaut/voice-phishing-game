import { useUi } from '../../store/uiStore.ts'
import { MenuBackdrop, PrimaryButton, SecondaryButton } from '../kit.tsx'

/** 스테이지 선택 — Figma 2페이지 */

interface StageCard {
  no: string
  title: string
  note: string
  playable: boolean
  thumb?: string
}

const STAGES: StageCard[] = [
  {
    no: 'STAGE 01',
    title: '평범한 오후',
    note: '플레이 가능 · 아직 플레이하지 않음',
    playable: true,
    thumb: '/photos/stage01-thumb.webp',
  },
  { no: 'STAGE 02', title: '기다리던 택배', note: '추후 개발 예정', playable: false },
  { no: 'STAGE 03', title: '가족의 연락', note: '추후 개발 예정', playable: false },
  { no: 'STAGE 04', title: '혼자 있는 날', note: '추후 개발 예정', playable: false },
]

export function StageSelectScreen() {
  const go = useUi((s) => s.go)

  return (
    <MenuBackdrop>
      <div className="flex h-full flex-col px-[7%] py-[5%]">
        <h1 className="text-[clamp(1.6rem,3.4vw,2.4rem)] font-semibold tracking-tight text-ink">
          어떤 하루를 만나볼까요?
        </h1>
        <p className="mt-2 text-[0.84rem] text-ink/55">일상 속 에피소드</p>

        <div className="no-scrollbar mt-8 grid flex-1 grid-cols-4 content-start gap-4 overflow-y-auto">
          {STAGES.map((s) => (
            <article
              key={s.no}
              className="flex flex-col rounded-[0.5rem] bg-panel/75 p-3 backdrop-blur-sm"
            >
              <div className="mb-3 aspect-video overflow-hidden rounded-[0.3rem] bg-black/25">
                {s.thumb ? (
                  <img
                    src={s.thumb}
                    alt=""
                    className="h-full w-full object-cover"
                    draggable={false}
                  />
                ) : (
                  <div className="grid h-full w-full place-items-center text-[0.75rem] text-ink/35">
                    이미지 제작 예정
                  </div>
                )}
              </div>

              <p className="text-[0.7rem] tracking-wide text-ink/50">{s.no}</p>
              <h2 className="mt-1 text-[1.05rem] font-medium text-ink">{s.title}</h2>
              <p className="mt-1.5 text-[0.72rem] text-ink/50">{s.note}</p>

              <div className="mt-4">
                {s.playable ? (
                  <PrimaryButton onClick={() => go('briefing')} className="w-full">
                    에피소드 선택
                  </PrimaryButton>
                ) : (
                  <p className="py-3 text-center text-[0.84rem] text-ink/35">
                    개발 예정
                  </p>
                )}
              </div>
            </article>
          ))}
        </div>

        <div className="mt-6">
          <SecondaryButton onClick={() => go('title')} className="w-[14rem]">
            메인 메뉴
          </SecondaryButton>
        </div>
      </div>
    </MenuBackdrop>
  )
}
