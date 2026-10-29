import { useState } from 'react'
import type { Screen } from './state/screens'
import MainMenu from './screens/main-menu/MainMenu'
import StageSelect from './screens/stage-select/StageSelect'
import QuestIntro from './screens/quest-intro/QuestIntro'
import LivingRoom from './screens/living-room/LivingRoom'
import './design.css'

const screens = { 'main-menu': MainMenu, 'stage-select': StageSelect, 'quest-intro': QuestIntro, 'living-room': LivingRoom }

export default function App() {
  const [screen, navigate] = useState<Screen>('main-menu')
  const CurrentScreen = screens[screen]
  return <main className="viewport"><section className="game-frame" aria-label="평범한 오후" key={screen}><CurrentScreen navigate={navigate} /></section></main>
}
