import { useEffect, useState } from 'react'
import type { Dispatch } from 'react'
import type { State, Event, EventType } from '../../game/engine'
import Smartphone from '../../components/phone/Smartphone'
import { familyReply } from '../../scenarios/stage01/content'
export default function PlayableRoom({ state: s, dispatch, leave }: { state: State; dispatch: Dispatch<Event>; leave: () => void }) {
  const [quest, setQuest] = useState(false)
  const [phone, setPhone] = useState(false)
  const [familyOpen, setFamilyOpen] = useState(false)
  const send = (type: EventType) => dispatch({ type })
  useEffect(() => {
    if (s.phase !== 'waiting' || s.paused || quest) return
    // shortcut: 재개 시 도입 대기를 2.2초부터 다시 시작, 정밀 시간 연출을 추가할 때 잔여 시간 보존
    const timer = setTimeout(() => dispatch({ type: 'RECEIVE' }), 2200)
    return () => clearTimeout(timer)
  }, [s.phase, s.paused, quest, dispatch])
  useEffect(() => {
    if (s.phase !== 'calling' || s.paused || quest) return
    const timer = setInterval(() => dispatch({ type: 'CALL_TICK' }), 1000)
    return () => clearInterval(timer)
  }, [s.phase, s.paused, quest, dispatch])
  return <div className="play-room"><div className="room-toolbar"><span>Stage 01 · 평범한 오후</span><button onClick={() => { setQuest(false); send('PAUSE') }}>{s.paused ? '계속하기' : '일시정지'}</button>{!s.paused && <button onClick={() => setQuest(!quest)}>퀘스트 확인</button>}</div>
    <button className="table-phone" aria-label="테이블 위 스마트폰 열기" onClick={() => setPhone(true)}><span>{s.phase === 'ringing' ? '수신 중' : s.phase === 'calling' ? '통화 중' : '14:32'}</span></button>
    {!s.paused && <button className="child-hotspot" onClick={() => { send('FAMILY'); setFamilyOpen(!familyOpen) }}>자녀와 이야기</button>}
    {s.paused ? <section className="play-panel"><h2>잠시 멈춤</h2><div className="actions"><button onClick={() => send('PAUSE')}>계속하기</button><button onClick={() => { setPhone(false); setFamilyOpen(false); send('RESTART') }}>처음부터 다시 시작</button><button onClick={leave}>메인 화면으로</button></div></section>
    : quest ? <section className="play-panel"><h2>현재 상황</h2><p>성인 자녀와 집에서 오후를 보내고 있습니다. 휴대전화와 주변 정보를 살펴보며 상황을 판단하세요. 주변 정보와 도구를 활용할 수 있습니다.</p><button onClick={() => setQuest(false)}>닫기</button></section>
    : <section className="play-panel" aria-live="polite">
      {s.phase === 'waiting' && <><h2>평범한 오후</h2><p>자녀와 거실에 앉아 오후를 보내고 있습니다. 잠시 주변을 둘러봅니다.</p></>}
      {s.phase === 'ringing' && <><h2>휴대전화가 울립니다</h2><button onClick={() => setPhone(true)}>휴대전화 확인</button></>}
      {s.phase === 'calling' && <><h2 className="call-room-status">통화 중</h2><button onClick={() => setPhone(true)}>통화 화면 열기</button></>}
      {['ended','checking','resolved'].includes(s.phase) && <><h2>{s.official ? '고객센터 모의 확인을 마쳤습니다' : '전화가 끝났습니다'}</h2><p>휴대전화 앱이나 주변 정보를 살펴볼 수 있습니다.</p><div className="actions"><button onClick={() => setPhone(true)}>휴대전화 열기</button><button onClick={() => send('COMPLETE')}>오후의 이야기를 마친다</button></div></>}
      {familyOpen && <p>자녀: {familyReply}</p>}
    </section>}
    {<div className={phone && !s.paused && !quest ? "phone-visible" : "phone-hidden"} inert={!phone || s.paused || quest}><Smartphone key={s.run} state={s} send={send} close={() => setPhone(false)} /></div>}
    <small className="fiction">교육 목적의 가상 상황 · 온담금융은 가상의 기관입니다.</small>
  </div>
}
