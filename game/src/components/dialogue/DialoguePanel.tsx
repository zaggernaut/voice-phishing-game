import type { EventType } from '../../game/engine'
import { dialogue } from '../../scenarios/stage01/content'
export default function DialoguePanel({ step, send }: { step: number; send: (type: EventType) => void }) {
  return <><p className="eyebrow">온담금융 관계자라고 주장하는 발신자 · 통화 중</p><h2>거래 확인에 관한 전화</h2><p aria-live="polite">{dialogue[step]}</p><div className="actions">
    {step < 2 && <button onClick={() => send('LISTEN')}>설명을 더 듣는다</button>}
    {step !== 2 && <button onClick={() => send('QUESTION')}>요구의 근거를 묻는다</button>}
    {step > 0 && <button onClick={() => send('RISK')}>정보 제공에 동의한다 (모의)</button>}
    <button onClick={() => send('END')}>요구에 응하지 않고 통화를 마친다</button>
  </div></>
}
