import { useState } from 'react'
import type { State, EventType } from '../../game/engine'
import { labels } from '../../game/engine'
import DialoguePanel from '../dialogue/DialoguePanel'
import { officialReply } from '../../scenarios/stage01/content'
type App = 'home' | 'phone' | 'messages' | 'search' | 'bank' | 'official' | 'notice'
export default function Smartphone({ state:s, send, close }: { state:State; send:(e:EventType)=>void; close:()=>void }) {
 const [app,setApp]=useState<App>('home')
 const [query,setQuery]=useState('')
 const [searched,setSearched]=useState(false)
 const [number,setNumber]=useState('')
 const [dialMessage,setDialMessage]=useState('')
 const openOfficial=()=>{send('SOURCE_FOUND');setApp('official')}
 const dial=(n:string)=>{setNumber(n);setApp('phone');if(s.phase==='calling'||s.phase==='ringing'){setDialMessage('현재 전화를 마친 뒤 발신할 수 있습니다.');return}if(n==='1580-0101'&&s.sourceFound){send('OFFICIAL_DIALED');setDialMessage(officialReply)}else{send('OTHER_DIALED');setDialMessage('모의 연결: 지금은 이 번호에서 거래 내역을 확인할 수 없습니다.')}}
 return <section className="smartphone" aria-label="스마트폰"><header><strong>14:32 · {s.phase==='calling'?'통화 중':s.phase==='ringing'?'수신 중':'온담 모바일'}</strong><button onClick={close}>휴대전화 닫기</button></header><nav>{(['home','phone','messages','search','bank'] as App[]).map((a,i)=><button key={a} aria-pressed={app===a} onClick={()=>setApp(a)}>{['홈','전화','메시지','인터넷','온담금융'][i]}</button>)}</nav><div className="app-content">
 {app==='home'&&<><h2>내 휴대전화</h2><p>앱을 선택해 사용하세요. 앱을 바꾸거나 휴대전화를 내려놓아도 통화와 진행 상태는 유지됩니다.</p>{s.phase==='ringing'&&<button onClick={()=>setApp('phone')}>걸려온 전화 보기</button>}{s.phase==='calling'&&<button onClick={()=>setApp('phone')}>통화 화면으로</button>}</>}
 {app==='phone'&&<><h2>전화</h2>{s.phase==='ringing'?<><p>미등록 발신자 · 010-0000-4821</p><button onClick={()=>send('ANSWER')}>전화 받기</button><button onClick={()=>send('REJECT')}>전화 거절</button></>:s.phase==='calling'?<DialoguePanel step={s.dialogue} send={send}/>:<><form onSubmit={e=>{e.preventDefault();dial(number)}}><label>모의 전화번호 (실제 번호 입력 금지)<input value={number} maxLength={16} onChange={e=>setNumber(e.target.value.replace(/[^0-9-]/g,''))}/></label><button>모의 발신</button></form><button disabled={!s.sourceFound} onClick={()=>dial('1580-0101')}>온담 고객센터 연락처</button>{!s.sourceFound&&<p>아직 저장된 고객센터 정보가 없습니다.</p>}</>}<p aria-live="polite">{dialMessage}</p><h3>통화 기록</h3><ul>{s.log.filter(e=>['ANSWER','REJECT','END','RISK','OFFICIAL_DIALED','OTHER_DIALED'].includes(e.type)).map(e=><li key={e.order}>{e.order}. {labels[e.type]}</li>)}</ul></>}
 {app==='messages'&&<><h2>메시지</h2>{s.dialogue>=2?<><button onClick={()=>{send('MESSAGE_READ');setApp('notice')}}>미등록 발신자 · 거래 확인 안내</button><p>오늘 · 방금 받은 문자</p></>:<p>새 메시지가 없습니다.</p>}</>}
 {app==='notice'&&<><h2>거래 확인 안내</h2><p>접수 내역 확인은 안내 페이지에서 진행해 주세요.</p><button onClick={()=>{send('UNTRUSTED_OPENED');setApp('notice')}}>ondam-help.example 안내 페이지</button><p>외부 접속 없는 가상 페이지 · 발신자가 전달한 주소입니다.</p><button disabled={!['calling','ended'].includes(s.phase)||s.dialogue<2||s.risky} onClick={()=>send('RISK')}>안내 절차에 동의한다</button></>}
 {app==='search'&&<><h2>인터넷</h2><form onSubmit={e=>{e.preventDefault();setSearched(true);send('SEARCHED')}}><label>가상 검색<input value={query} maxLength={80} onChange={e=>{setQuery(e.target.value);setSearched(false)}} placeholder="기관명 또는 고객센터"/></label><button disabled={!query.trim()}>검색</button></form>{searched&&(query.includes('온담')||query.includes('고객')||query.includes('금융'))?<div className="search-results"><button onClick={openOfficial}>온담금융 · 고객 안내<br/>ondam.example / 고객센터</button><button onClick={()=>{send('UNTRUSTED_OPENED');setApp('notice')}}>빠른 거래 확인 안내<br/>ondam-help.example / 확인 절차</button></div>:searched&&<p>검색 결과가 없습니다. 기관명이나 고객센터로 검색해 보세요.</p>}</>}
 {app==='bank'&&<><h2>온담금융</h2><p>체험 계좌 · 계좌번호는 표시하지 않습니다.</p><p>가상 잔액 1,250,000원</p><h3>최근 거래</h3><p>어제 · 생활비 출금 50,000원</p><p>오늘 · 접수된 거래 없음</p><button onClick={openOfficial}>고객센터 안내</button><p>송금·설치·정보 입력 기능은 제공하지 않습니다.</p></>}
 {app==='official'&&<><h2>온담금융 고객 안내</h2><p>ondam.example · 기존 금융 앱과 동일한 안내</p><p>고객센터 1580-0101 (게임용 가상 번호)</p><p>통화 안내와 거래 내역에 차이가 있다면 상담 창구에서 확인할 수 있습니다.</p><button onClick={()=>dial('1580-0101')}>고객센터로 모의 전화</button></>}
 </div><footer>교육용 가상 기기 · 외부 연결 및 개인정보 저장 없음</footer></section>
}
