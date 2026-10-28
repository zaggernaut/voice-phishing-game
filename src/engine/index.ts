/**
 * 게임 엔진 공개 API.
 *
 * UI와 검증기는 이 파일만 import하면 됩니다.
 *   import { reduce, createInitialState, availableActions } from '@/engine'
 */

export * from './types.ts'
export { createInitialState } from './initialState.ts'
export { reduce } from './reducer.ts'
export { availableActions, canVerify, RISKY_PERMISSIONS } from './actions.ts'
export { evaluate, describeOutcome } from './evaluate.ts'
export {
  routeCall,
  refreshDevice,
  computeCallRouter,
  isCompromiseConditionMet,
  createInitialDevices,
} from './devices.ts'
