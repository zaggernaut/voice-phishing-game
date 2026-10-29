import { feedback } from '../../game/evaluation'
import { labels, type State } from '../../game/engine'
export default function Result({ state, restart, navigate }: { state: State; restart: () => void; navigate: (screen: 'main-menu' | 'stage-select') => void }) {
  const [title, reason] = feedback[state.result!]
  return <div className="result-screen"><p>STAGE 01 · 돌아보기 · 결과 {state.result}</p><h1>{title}</h1><p>{reason}</p><section className="review">
    <div><h2>플레이 기록</h2><ol>{state.log.map(entry => <li key={entry.order}>{labels[entry.type]}</li>)}</ol></div>
    <div><h2>행동 복기</h2><p>{state.risky ? '주의: 정보 제공 의사를 선택했습니다. 이후 사실을 확인해도 이 위험 기록은 남습니다.' : '위험 행동이 기록되지 않았습니다. 이번 데모는 음성 의사를 분석하지 않습니다.'}</p><p>{state.family ? '가족과 상황을 공유했습니다.' : '가족에게 상황을 공유하지 않았습니다.'}</p><p>{state.official ? '독립적인 공식 창구에서 사실 확인을 완료했습니다.' : '추가 절차: 통화 상대가 준 연락처 대신 별도로 확인한 공식 창구에서 사실을 확인하세요.'}</p><h2>다음에 기억할 점</h2><p>연락을 잠시 중단하고 공식 경로로 확인하세요. 가족의 조언과 기관의 사실 확인은 서로 다른 행동입니다.</p></div>
  </section><div className="actions"><button onClick={restart}>재도전</button><button onClick={() => navigate('stage-select')}>스테이지 선택</button><button onClick={() => navigate('main-menu')}>메인 메뉴</button></div><small>교육 목적의 가상 시나리오 · 실제 개인정보·금융 거래는 처리하지 않았습니다.</small></div>
}
