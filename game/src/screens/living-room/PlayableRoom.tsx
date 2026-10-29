import { useEffect, useState } from 'react'
import type { Dispatch } from 'react'
import type { State, Event, EventType } from '../../game/engine'
import DialoguePanel from '../../components/dialogue/DialoguePanel'
import { familyReply, officialReply } from '../../scenarios/stage01/content'
export default function PlayableRoom({ state: s, dispatch, leave }: { state: State; dispatch: Dispatch<Event>; leave: () => void }) {
  const [quest, setQuest] = useState(false)
  const send = (type: EventType) => dispatch({ type })
  useEffect(() => {
    if (s.phase !== 'waiting' || s.paused || quest) return
    // shortcut: 재개 시 도입 대기를 2.2초부터 다시 시작, 정밀 시간 연출을 추가할 때 잔여 시간 보존
    const timer = setTimeout(() => dispatch({ type: 'RECEIVE' }), 2200)
    return () => clearTimeout(timer)
  }, [s.phase, s.paused, quest, dispatch])
  return <div className="play-room"><div className="room-toolbar"><span>Stage 01 · 평범한 오후</span><button onClick={() => { setQuest(false); send('PAUSE') }}>{s.paused ? '계속하기' : '일시정지'}</button>{!s.paused && <button onClick={() => setQuest(!quest)}>퀘스트 확인</button>}</div>
    <div className="table-phone" aria-label="테이블 위 스마트폰"><span>{s.phase === 'ringing' ? '수신 중' : s.phase === 'calling' ? '통화 중' : '14:32'}</span></div>
    {s.paused ? <section className="play-panel"><h2>잠시 멈춤</h2><div className="actions"><button onClick={() => send('PAUSE')}>계속하기</button><button onClick={() => send('RESTART')}>처음부터 다시 시작</button><button onClick={leave}>메인 화면으로</button></div></section>
    : quest ? <section className="play-panel"><h2>현재 상황</h2><p>성인 자녀와 집에서 오후를 보내고 있습니다. 전화의 내용을 듣고 상황을 판단하세요. 주변 정보와 도구를 활용할 수 있습니다.</p><button onClick={() => setQuest(false)}>닫기</button></section>
    : <section className="play-panel" aria-live="polite">
      {s.phase === 'waiting' && <><h2>평범한 오후</h2><p>자녀와 거실에 앉아 오후를 보내고 있습니다. 잠시 주변을 둘러봅니다.</p></>}
      {s.phase === 'ringing' && <><p className="eyebrow">수신 전화 · 발신자 미등록</p><h2>010-0000-4821</h2><p>테이블 위 휴대전화가 울립니다.</p><div className="actions"><button onClick={() => send('ANSWER')}>전화 받기</button><button onClick={() => send('REJECT')}>전화 거절</button></div></>}
      {s.phase === 'calling' && <DialoguePanel step={s.dialogue} send={send} />}
      {s.phase === 'ended' && <><h2>통화 종료</h2><p>{s.risky ? '제공 의사만 모의 기록했습니다. 실제 정보는 전송하지 않았습니다.' : '전화가 끝났습니다. 다음 행동을 선택하세요.'}</p><div className="actions"><button onClick={() => send('CHECK')}>별도로 공식 연락처를 찾아본다</button><button onClick={() => send('COMPLETE')}>여기서 상황을 마친다</button></div></>}
      {s.phase === 'checking' && <><h2>독립적인 확인 경로</h2><p>통화에서 받은 번호 대신 보관 중인 온담금융 공식 안내문을 찾았습니다. 이 가상 창구에 거래 내용을 문의합니다.</p><button onClick={() => send('CONFIRM')}>공식 상담 창구에 확인한다</button></>}
      {s.phase === 'resolved' && <><h2>공식 창구 확인 완료</h2><p>{officialReply}</p><button onClick={() => send('COMPLETE')}>플레이를 마치고 돌아본다</button></>}
      {['calling','ended','checking','resolved'].includes(s.phase) && <div className="family"><button disabled={s.family} onClick={() => send('FAMILY')}>자녀에게 상황을 이야기한다</button>{s.family && <p>자녀: {familyReply}</p>}</div>}
    </section>}
    <small className="fiction">교육 목적의 가상 상황 · 온담금융은 가상의 기관입니다.</small>
  </div>
}
