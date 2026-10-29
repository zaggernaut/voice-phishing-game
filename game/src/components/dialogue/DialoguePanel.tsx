import type { EventType } from '../../game/engine'
import { dialogue } from '../../scenarios/stage01/content'
export default function DialoguePanel({ step, send }: { step: number; send: (type: EventType) => void }) {
  return <><p className="eyebrow">온담금융 관계자라고 주장하는 발신자 · 통화 중</p><h2>거래 확인에 관한 전화</h2><p aria-live="polite">{dialogue[step]}</p><div className="actions">
    {step < 4 && <button onClick={() => send('LISTEN')}>설명을 더 듣는다</button>}
    {step !== 3 && <button onClick={() => send('QUESTION')}>요구의 근거를 묻는다</button>}
    {step >= 2 && <button onClick={() => send('RISK')}>안내에 따라 진행한다</button>}
    <button onClick={() => send('END')}>통화를 마친다</button>
  </div></>
}
