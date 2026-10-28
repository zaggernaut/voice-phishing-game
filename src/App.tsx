import { useEffect } from 'react'
import { useDispatch, useGameState } from './store/gameStore.ts'
import { useUi, TEXT_SCALE_PX } from './store/uiStore.ts'
import { TitleScreen } from './ui/screens/TitleScreen.tsx'
import { StageSelectScreen } from './ui/screens/StageSelectScreen.tsx'
import { BriefingScreen } from './ui/screens/BriefingScreen.tsx'
import { ResultScreen, deriveResultKind } from './ui/screens/ResultScreen.tsx'
import { ExitScreen } from './ui/screens/ExitScreen.tsx'
import { RoomScene } from './ui/room/RoomScene.tsx'
import { PauseMenu } from './ui/overlays/PauseMenu.tsx'
import { SettingsPanel } from './ui/overlays/SettingsPanel.tsx'
import { QuestPanel } from './ui/overlays/QuestPanel.tsx'
import { ResultPicker } from './ui/overlays/ResultPicker.tsx'
import { DebugPanel } from './ui/DebugPanel.tsx'
import { GameStage } from './ui/GameStage.tsx'

export default function App() {
  const dispatch = useDispatch()
  const state = useGameState()
  const { screen, overlay, settings, go, setResultKind, openOverlay } = useUi()

  const paused = overlay !== null

  /** 게임 내 시간 — 일시정지 중에는 멈춥니다 */
  useEffect(() => {
    if (screen !== 'playing' || paused || state.phase === 'ended') return
    const id = setInterval(() => dispatch({ type: 'TICK', ms: 1000 }), 1000)
    return () => clearInterval(id)
  }, [dispatch, screen, paused, state.phase])

  /** 플레이가 끝나면 결과 화면으로 */
  useEffect(() => {
    if (screen === 'playing' && state.phase === 'ended') {
      setResultKind(deriveResultKind(state))
      go('result')
    }
  }, [screen, state, go, setResultKind])

  /** Esc = 일시정지 */
  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key !== 'Escape' || screen !== 'playing') return
      if (overlay === null) openOverlay('pause')
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [screen, overlay, openOverlay])

  /** 글자 크기 설정을 루트 폰트 크기로 반영 */
  useEffect(() => {
    document.documentElement.style.fontSize = `${TEXT_SCALE_PX[settings.textScale]}px`
  }, [settings.textScale])

  return (
    <GameStage>
      {screen === 'title' && <TitleScreen />}
      {screen === 'stageSelect' && <StageSelectScreen />}
      {screen === 'briefing' && <BriefingScreen />}
      {screen === 'playing' && <RoomScene />}
      {screen === 'result' && <ResultScreen />}
      {screen === 'exit' && <ExitScreen />}

      {overlay === 'pause' && <PauseMenu />}
      {overlay === 'quest' && <QuestPanel />}
      {overlay === 'resultPicker' && <ResultPicker />}
      {overlay === 'settings' && <SettingsPanel />}

      <DebugPanel />
    </GameStage>
  )
}
