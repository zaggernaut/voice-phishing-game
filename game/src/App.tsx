import { useReducer, useState } from 'react'
import type { Screen } from './state/screens'
import MainMenu from './screens/main-menu/MainMenu'
import StageSelect from './screens/stage-select/StageSelect'
import QuestIntro from './screens/quest-intro/QuestIntro'
import PlayableRoom from './screens/living-room/PlayableRoom'
import Result from './screens/result/Result'
import { initialState, reduce } from './game/engine'
import './design.css'
import './playable.css'
import './phone-device.css'
export default function App() {
  const [screen, setScreen] = useState<Screen>('main-menu')
  const [state, dispatch] = useReducer(reduce, undefined, initialState)
  const navigate = (next: Screen) => {
    if (next === 'living-room') dispatch({ type: 'START' })
    setScreen(next)
  }
  const restart = () => { dispatch({ type: 'RESTART' }); setScreen('living-room') }
  return <main className="viewport"><section className="game-frame" aria-label="평범한 오후">
    {screen === 'main-menu' && <MainMenu navigate={navigate} />}
    {screen === 'stage-select' && <StageSelect navigate={navigate} />}
    {screen === 'quest-intro' && <QuestIntro navigate={navigate} />}
    {screen === 'living-room' && (state.result ? <Result state={state} restart={restart} navigate={navigate} /> : <PlayableRoom state={state} dispatch={dispatch} leave={() => navigate('main-menu')} />)}
  </section></main>
}
