import FigmaHome from './FigmaHome'
import phoneIcon from '../../assets/figma/phone-imgIconPhone.svg'
import micIcon from '../../assets/figma/phone-imgIconMic.svg'
import speakerIcon from '../../assets/figma/phone-imgIconSpeaker.svg'
import messageIcon from '../../assets/figma/phone-imgIconMessage.svg'
import personIcon from '../../assets/figma/phone-imgIconPerson.svg'
import '../../phone-figma.css'
import { useState } from 'react'
import type { State, EventType } from '../../game/engine'
import { labels } from '../../game/engine'
type App = 'home' | 'phone' | 'messages' | 'search' | 'bank' | 'official' | 'notice' | 'contacts' | 'history' | 'transactions' | 'untrusted' | 'alerts'
export default function Smartphone({ state:s, send, close }: { state:State; send:(e:EventType)=>void; close:()=>void }) {
 const [app,updateApp]=useState<App>('home')
 const [routes,setRoutes]=useState<App[]>([])
 const setApp=(next:App)=>{setRoutes(r=>[...r,app]);updateApp(next)}
 const back=()=>{updateApp(routes.at(-1)??'home');setRoutes(r=>r.slice(0,-1))}
 const [callTools,setCallTools]=useState(false)
 const [query,setQuery]=useState('')
 const [searched,setSearched]=useState(false)
 const [number,setNumber]=useState('')
 const [dialMessage,setDialMessage]=useState('')
 const openOfficial=()=>{send('SOURCE_FOUND');setApp('official')}
 const dial=(n:string)=>{if(!n.trim()) {setDialMessage('번호를 입력하세요.');return}setNumber(n);setApp('phone');if(s.phase==='calling'||s.phase==='ringing'){setDialMessage('현재 전화를 마친 뒤 발신할 수 있습니다.');return}if(n.replace(/-/g,'')==='15800101'&&s.sourceFound&&['ended','checking'].includes(s.phase)){send('OFFICIAL_DIALED');setDialMessage('모의 발신 완료 · 온담금융 고객센터 · 거래 조회: 오늘 접수된 거래 없음')}else{send('OTHER_DIALED');setDialMessage('모의 연결: 지금은 이 번호에서 거래 내역을 확인할 수 없습니다.')}}
 return <section className={'smartphone device '+(app==='home'?'device-home':app==='phone'&&['ringing','calling'].includes(s.phase)?'device-call':'')} aria-label="스마트폰">
 <button className="device-close" onClick={close}>내려놓기</button>
 {app==='home'?<FigmaHome open={a=>setApp(a as App)}/>:<><div className="device-status"><span>14:32</span><i/><span>▮▮▮ ▰</span></div><header className="device-nav"><button aria-label="이전 화면" onClick={back}>‹</button><strong>{({phone:'전화',messages:'메시지',search:'Safari',bank:'온담금융',official:'고객센터',notice:'010-0000-4821',contacts:'연락처',history:'최근 통화',transactions:'거래내역',untrusted:'확인 안내',alerts:'알림 및 안내'})[app]}</strong></header><div className="app-content">
 {app==='phone'&&<><h2>전화</h2>{s.phase==='ringing'?<><div className="incoming-call"><h2>010-0000-4821</h2><p>대한민국</p><div className="incoming-actions"><button className="round-call decline" onClick={()=>send('REJECT')}><img src={phoneIcon} alt=""/>전화 거절</button><button className="round-call accept" onClick={()=>send('ANSWER')}><img src={phoneIcon} alt=""/>전화 받기</button></div></div></>:s.phase==='calling'?<><div className="active-call"><h2>010-0000-4821</h2><p aria-label="통화 시간">{Math.floor(s.callSeconds/60).toString().padStart(2,'0')}:{(s.callSeconds%60).toString().padStart(2,'0')}</p><div className="call-tools"><button disabled><img src={micIcon} alt=""/>음소거</button><button onClick={()=>setCallTools(!callTools)}>⠿<span>키패드</span></button><button disabled><img src={speakerIcon} alt=""/>스피커</button><button disabled>＋<span>통화 추가</span></button><button onClick={()=>setApp('messages')}><img src={messageIcon} alt=""/>메시지</button><button onClick={()=>setApp('contacts')}><img src={personIcon} alt=""/>연락처</button></div>{callTools&&<p>통화 중에는 번호 발신을 사용할 수 없습니다.</p>}</div><button className="end-call" aria-label="통화 종료" onClick={()=>send('END')}><img src={phoneIcon} alt=""/></button></>:<><form onSubmit={e=>{e.preventDefault();dial(number)}}><label>모의 전화번호 (실제 번호 입력 금지)<input value={number} maxLength={16} onChange={e=>setNumber(e.target.value.replace(/[^0-9-]/g,''))}/></label><div className="keypad">{'123456789*0#'.split('').map(d=><button type="button" key={d} onClick={()=>setNumber(n=>(n+d).slice(0,16))}>{d}</button>)}</div><button type="button" onClick={()=>setNumber(n=>n.slice(0,-1))}>지우기</button><button className="dial-button" disabled={!number.trim()}><img src={phoneIcon} alt=""/>모의 발신</button></form><div className="phone-tabs"><button onClick={()=>setApp('history')}>최근 통화</button><button onClick={()=>setApp('contacts')}>연락처</button></div><button disabled={!s.sourceFound} onClick={()=>dial('1580-0101')}>온담 고객센터 연락처</button>{!s.sourceFound&&<p>아직 저장된 고객센터 정보가 없습니다.</p>}</>}<p aria-live="polite">{dialMessage}</p><h3>통화 기록</h3><ul>{s.log.filter(e=>['ANSWER','REJECT','END','RISK','OFFICIAL_DIALED','OTHER_DIALED'].includes(e.type)).map(e=><li key={e.order}>{e.order}. {labels[e.type]}</li>)}</ul></>}
 {app==='messages'&&<><h2>메시지</h2>{s.messageDelivered?<><button onClick={()=>{send('MESSAGE_READ');setApp('notice')}}>미등록 발신자 · 거래 확인 안내</button><p>오늘 · 방금 받은 문자</p></>:<p>새 메시지가 없습니다.</p>}</>}
 {app==='notice'&&<div className="message-thread"><p className="message-time">오늘 오후 2:30</p><div className="message-bubble"><p>[가상 금융기관]<br/>거래 확인 안내입니다.</p><button onClick={()=>{send('UNTRUSTED_OPENED');setApp('untrusted')}}>ondam-help.example 안내 페이지</button></div><p className="message-foot">교육용 메시지 · 외부 접속 없음</p></div>}
 {app==='untrusted'&&<><h2>거래 확인 안내</h2><p>ondam-help.example</p><p>거래 확인을 위한 안내 페이지입니다.</p><p>중간데모에서는 정보 입력과 절차 진행을 제공하지 않습니다.</p><button onClick={back}>이전 페이지</button></>}
 {app==='search'&&<><h2>인터넷</h2><form onSubmit={e=>{e.preventDefault();setSearched(true);send('SEARCHED')}}><label>가상 검색<input value={query} maxLength={80} onChange={e=>{setQuery(e.target.value);setSearched(false)}} placeholder="기관명 또는 고객센터"/></label><button disabled={!query.trim()}>검색</button></form>{searched&&(query.includes('온담')||query.includes('고객')||query.includes('금융'))?<div className="search-results"><button onClick={openOfficial}>온담금융 · 고객 안내<br/>ondam.example / 고객센터</button><button onClick={()=>{send('UNTRUSTED_OPENED');setApp('untrusted')}}>빠른 거래 확인 안내<br/>ondam-help.example / 확인 절차</button></div>:searched&&<p>검색 결과가 없습니다. 기관명이나 고객센터로 검색해 보세요.</p>}</>}
 {app==='contacts'&&<><h2>연락처</h2><button disabled={!s.sourceFound} onClick={()=>dial('1580-0101')}>온담금융 고객센터<br/>1580-0101</button>{!s.sourceFound&&<p>기관 안내에서 연락처를 확인하면 여기에 표시됩니다.</p>}</>}
 {app==='history'&&<><h2>최근 통화</h2>{s.log.filter(e=>['ANSWER','REJECT','END','RISK','OFFICIAL_DIALED','OTHER_DIALED'].includes(e.type)).map(e=><p key={e.order}>{labels[e.type]}</p>)}<button onClick={()=>setApp('phone')}>키패드</button></>}
 {app==='transactions'&&<><h2>거래내역</h2><p>어제 · 생활비 출금 50,000원</p><p>오늘 · 접수된 거래 없음</p></>}
 {app==='bank'&&<><h2>온담금융</h2><h2>안녕하세요</h2><div className="account-card"><p>온담 생활계좌</p><strong>1,250,000원</strong><p>가상 계좌 · 교육용 모의 정보</p></div><button className="bank-row" onClick={()=>setApp('transactions')}>거래내역　›<small>최근 거래 확인</small></button><button onClick={openOfficial}>고객센터 안내</button><button className="bank-row" onClick={()=>setApp('alerts')}>알림 및 안내　›</button></>}
 {app==='alerts'&&<><h2>알림 및 안내</h2><p>오늘 · 새로운 거래 알림이 없습니다.</p><p>계좌 문의는 앱 내 고객센터를 이용하세요.</p><button onClick={openOfficial}>고객센터 안내</button></>}
 {app==='official'&&<><h2>온담금융 고객 안내</h2><p>ondam.example · 기존 금융 앱과 동일한 안내</p><p>고객센터 1580-0101 (게임용 가상 번호)</p><p>통화 안내와 거래 내역에 차이가 있다면 상담 창구에서 확인할 수 있습니다.</p><button onClick={()=>dial('1580-0101')}>고객센터로 모의 전화</button></>}
 </div><button className="home-indicator" aria-label="홈 화면" onClick={()=>setApp('home')}/></>} {app==='home'&&s.phase==='ringing'&&<button className="call-banner" onClick={()=>setApp('phone')}>수신 전화 · 010-0000-4821　›</button>}
 {app==='home'&&s.phase==='calling'&&<button className="call-banner" onClick={()=>setApp('phone')}>통화 화면으로　›</button>}
 </section>
}
