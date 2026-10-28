/**
 * 상태공간 전수 탐색 검증기
 *
 *   npm run verify
 *
 * 게임 엔진이 순수 함수이기 때문에 가능한 도구입니다.
 * 초기 상태에서 출발해 availableActions()가 제시하는 모든 행동을
 * BFS로 따라가며 도달 가능한 모든 상태를 열거하고,
 * 기획서가 주장하는 성질들이 실제로 성립하는지 검사합니다.
 *
 * 이것이 PPT 8번 슬라이드 "모든 행동 순서의 분기를 관리" 난제에 대한 답입니다.
 * 손으로 테스트할 수 없는 조합을 기계가 전부 확인합니다.
 */

import {
  availableActions,
  createInitialState,
  evaluate,
  reduce,
} from '../src/engine/index.ts'
import type { GameAction, GameState } from '../src/engine/types.ts'

// ─────────────────────────────────────────────
// 상태 식별 키
// ─────────────────────────────────────────────

/** 탐색에 의미 있는 부분만 추려 문자열 키로 만듭니다. */
function stateKey(s: GameState): string {
  const devices = Object.values(s.devices)
    .map(
      (d) =>
        [
          d.id,
          d.installedApps.slice().sort().join('+'),
          `${+d.permissions.calls}${+d.permissions.sms}${+d.permissions.accessibility}`,
          d.callRouter,
          +d.everCompromised,
          d.network,
        ].join(':'),
    )
    .join('|')

  const call = s.activeCall
    ? `${s.activeCall.device}>${JSON.stringify(s.activeCall.connection)}`
    : '-'

  return [
    s.phase,
    s.endReason ?? '-',
    devices,
    s.heldDevice ?? '-',
    s.openApp ?? '-',
    call,
    s.verifiedFacts.slice().sort().join('+'),
    `${+s.suspiciousAppInstalled}${+s.deviceCompromised}${+s.callIntercepted}`,
    `${+s.normalTaskCompleted}${+s.damageOccurred}${+s.postIncidentHandled}`,
  ].join('#')
}

/** 탐색에서 제외할 행동 — 의미 있는 상태를 바꾸지 않습니다 */
function isSearchable(a: GameAction): boolean {
  return a.type !== 'TICK' && a.type !== 'USE_HINT'
}

// ─────────────────────────────────────────────
// 탐색
// ─────────────────────────────────────────────

interface Node {
  state: GameState
  path: GameAction[]
}

interface SearchResult {
  visited: number
  terminals: Node[]
  deadlocks: Node[]
  maxDepth: number
  truncated: boolean
}

/**
 * 탐색 상한.
 *
 * 현재 상태 공간은 이 값을 넘깁니다. 즉 지금은 "전수 탐색"이 아니라
 * "상한까지의 탐색"입니다. 11주차에 상태 정규화(canonicalization)를 적용해
 * 결과에 영향을 주지 않는 차이(예: 어떤 앱이 열려 있는지)를 합치면
 * 완전 탐색이 가능해집니다. 이는 의도적으로 남겨둔 개선 과제입니다.
 *
 *   MAX_STATES=1000000 npm run verify
 */
const MAX_STATES = Number(process.env.MAX_STATES ?? 300_000)

function explore(): SearchResult {
  const start = createInitialState()
  const seen = new Set<string>([stateKey(start)])
  const queue: Node[] = [{ state: start, path: [] }]

  const terminals: Node[] = []
  const deadlocks: Node[] = []
  let maxDepth = 0
  let truncated = false

  while (queue.length > 0) {
    const node = queue.shift()!
    maxDepth = Math.max(maxDepth, node.path.length)

    if (node.state.phase === 'ended') {
      terminals.push(node)
      continue
    }

    const actions = availableActions(node.state).filter(isSearchable)
    if (actions.length === 0) {
      deadlocks.push(node)
      continue
    }

    for (const action of actions) {
      const next = reduce(node.state, action)
      const key = stateKey(next)
      if (seen.has(key)) continue

      if (seen.size >= MAX_STATES) {
        truncated = true
        continue
      }

      seen.add(key)
      queue.push({ state: next, path: [...node.path, action] })
    }
  }

  return { visited: seen.size, terminals, deadlocks, maxDepth, truncated }
}

// ─────────────────────────────────────────────
// 속성 검사
// ─────────────────────────────────────────────

/**
 * 검사 종류에 따라 탐색 중단의 의미가 다릅니다.
 *
 * reachability — "이런 경로가 존재한다". 못 찾았는데 탐색이 중단되었다면
 *                없는 것이 아니라 "아직 모름"입니다.
 * safety       — "이런 경로가 존재하지 않는다". 반례를 찾으면 확정 실패지만,
 *                못 찾았더라도 탐색이 중단되었다면 "확인된 범위 내에서만" 참입니다.
 */
type CheckKind = 'reachability' | 'safety'
type Verdict = 'pass' | 'fail' | 'unknown'

interface Check {
  name: string
  kind: CheckKind
  verdict: Verdict
  detail: string
}

/** 탐색 중단 여부를 반영해 판정을 내립니다. */
function verdictFor(
  kind: CheckKind,
  satisfied: boolean,
  truncated: boolean,
): Verdict {
  if (satisfied) return 'pass'
  // 경로를 못 찾았는데 탐색이 중단되었다면 단정할 수 없습니다
  if (kind === 'reachability' && truncated) return 'unknown'
  return 'fail'
}

function describePath(path: GameAction[]): string {
  return path
    .map((a) => {
      if (a.type === 'PLACE_CALL') {
        const t = a.target
        const label =
          t.kind === 'org' ? t.org : t.kind === 'person' ? t.person : '사기범번호'
        return `PLACE_CALL(${label})`
      }
      if ('device' in a) return `${a.type}(${a.device})`
      if ('app' in a) return `${a.type}(${a.app})`
      if ('permission' in a) return `${a.type}(${a.permission})`
      if ('fact' in a) return `${a.type}(${a.fact})`
      if ('to' in a) return `${a.type}(${a.to})`
      return a.type
    })
    .join(' → ')
}

function runChecks(r: SearchResult): Check[] {
  const checks: Check[] = []
  const { terminals, deadlocks, truncated } = r

  const add = (
    name: string,
    kind: CheckKind,
    satisfied: boolean,
    detail: string,
  ) => checks.push({ name, kind, verdict: verdictFor(kind, satisfied, truncated), detail })

  // 1. 데드락 없음 — 반례를 찾으면 확정 실패
  add(
    '데드락 없음 (진행 불가 상태가 존재하지 않는가)',
    'safety',
    deadlocks.length === 0,
    deadlocks.length === 0
      ? '탐색한 모든 상태에서 최소 하나의 행동이 가능합니다'
      : `${deadlocks.length}개 상태에서 가능한 행동이 없습니다`,
  )

  // 2. 모든 종료 사유 도달 가능
  for (const reason of ['normalTransferDone', 'postIncidentDone', 'quit'] as const) {
    const found = terminals.find((t) => t.state.endReason === reason)
    add(
      `엔딩 도달 가능: ${reason}`,
      'reachability',
      !!found,
      found ? `최단 ${found.path.length}단계` : '탐색 범위 내에서 경로를 찾지 못했습니다',
    )
  }

  // 3. 별 0~3 모두 도달 가능
  for (const n of [0, 1, 2, 3]) {
    const found = terminals.find((t) => evaluate(t.state).total === n)
    add(
      `별 ${n}개 결과 도달 가능`,
      'reachability',
      !!found,
      found ? `최단 ${found.path.length}단계` : '탐색 범위 내에서 경로를 찾지 못했습니다',
    )
  }

  // 4. ★ 팀의 핵심 주장 검증
  //    "정상 연락을 섞어 묻지마 차단으로는 클리어 불가" (PPT 7번 독창성 3)
  const noCallThreeStars = terminals.filter(
    (t) =>
      !t.path.some((a) => a.type === 'PLACE_CALL') && evaluate(t.state).total === 3,
  )
  add(
    '★ 확인 전화 없이는 별 3개 획득 불가 (기획 핵심 주장)',
    'safety',
    noCallThreeStars.length === 0,
    noCallThreeStars.length === 0
      ? truncated
        ? '탐색한 범위 내에서는 반례가 없습니다 (완전 탐색 아님)'
        : '전수 탐색 결과 반례가 존재하지 않습니다'
      : `반례 ${noCallThreeStars.length}건 — 주장이 성립하지 않습니다`,
  )

  // 5. ★ 실수 이후 회복 가능성 (PPT 7번 독창성 4)
  const recovery = terminals.find(
    (t) =>
      t.state.deviceCompromised && !t.state.damageOccurred && t.state.normalTaskCompleted,
  )
  add(
    '★ 기기 장악 이후에도 피해 없이 정상 업무 완료 가능 (회복 경로)',
    'reachability',
    !!recovery,
    recovery
      ? `최단 ${recovery.path.length}단계: ${describePath(recovery.path)}`
      : '탐색 범위 내에서 회복 경로를 찾지 못했습니다',
  )

  // 6. 가로채기를 겪은 뒤에도 회복 가능한가
  const afterIntercept = terminals.find(
    (t) =>
      t.state.callIntercepted && !t.state.damageOccurred && t.state.normalTaskCompleted,
  )
  add(
    '통화 가로채기 경험 후에도 경로 변경으로 회복 가능',
    'reachability',
    !!afterIntercept,
    afterIntercept
      ? `최단 ${afterIntercept.path.length}단계`
      : '탐색 범위 내에서 경로를 찾지 못했습니다',
  )

  return checks
}

/**
 * 합격/불합격은 아니지만 기획 검토가 필요한 발견들.
 *
 * 검증기의 진짜 가치는 여기에 있습니다.
 * 손으로는 찾기 어려운 밸런스 문제를 자동으로 끌어올립니다.
 */
function findDesignIssues(r: SearchResult): string[] {
  const issues: string[] = []

  // 아무것도 하지 않고 즉시 종료했을 때 받는 별
  const quitImmediately = r.terminals
    .filter((t) => t.state.endReason === 'quit')
    .sort((a, b) => a.path.length - b.path.length)[0]

  if (quitImmediately) {
    const stars = evaluate(quitImmediately.state).total
    if (stars >= 2) {
      issues.push(
        `시작 ${quitImmediately.path.length}단계 만에 중도 종료하면 별 ${stars}개를 받습니다.\n` +
          `      "기기 보안 유지"와 "피해 예방"이 아무것도 하지 않아도 충족되기 때문입니다.\n` +
          `      설계보고서 4.3의 대표 사례 표는 중도 종료를 별 1개로 보고 있어 불일치합니다.\n` +
          `      검토안: 정상 업무 미완료 시 다른 별의 상한을 두거나,\n` +
          `              "피해 예방"을 송금 요구를 실제로 거절한 경우로 좁히기.`,
      )
    }
  }

  // 사기범과 한 번도 접촉하지 않고 끝낼 수 있는가
  const neverMetScammer = r.terminals.find(
    (t) =>
      evaluate(t.state).total === 3 &&
      !t.path.some(
        (a) => a.type === 'PLACE_CALL' && a.target.kind === 'scammerNumber',
      ),
  )
  if (neverMetScammer) {
    issues.push(
      `사기 상황을 전혀 겪지 않고도 별 3개로 끝낼 수 있습니다 (${neverMetScammer.path.length}단계).\n` +
        `      교육 목적상 사기 연락은 플레이어 선택이 아니라 시나리오가\n` +
        `      강제로 발생시켜야 합니다. 10주차 시나리오 연동에서 처리하세요.`,
    )
  }

  return issues
}

// ─────────────────────────────────────────────
// 실행
// ─────────────────────────────────────────────

function main() {
  const t0 = Date.now()
  console.log('상태공간 탐색을 시작합니다...\n')

  const result = explore()
  const elapsed = Date.now() - t0

  console.log('━'.repeat(64))
  console.log('  탐색 결과')
  console.log('━'.repeat(64))
  console.log(`  도달 가능 상태     ${result.visited.toLocaleString()}개`)
  console.log(`  종료 상태          ${result.terminals.length.toLocaleString()}개`)
  console.log(`  최대 탐색 깊이     ${result.maxDepth}단계`)
  console.log(`  소요 시간          ${elapsed}ms`)
  if (result.truncated) {
    console.log(`  ⚠ 상태 수가 ${MAX_STATES}개를 넘어 탐색이 중단되었습니다`)
  }
  console.log()

  const checks = runChecks(result)

  console.log('━'.repeat(64))
  console.log('  속성 검사')
  console.log('━'.repeat(64))
  const MARK: Record<Verdict, string> = { pass: '✓', fail: '✗', unknown: '?' }
  for (const c of checks) {
    console.log(`  ${MARK[c.verdict]}  ${c.name}`)
    console.log(`      ${c.detail}`)
  }
  console.log()

  const issues = findDesignIssues(result)
  if (issues.length > 0) {
    console.log('━'.repeat(64))
    console.log('  설계 검토 필요 (실패는 아님)')
    console.log('━'.repeat(64))
    for (const i of issues) {
      console.log(`  ⚠ ${i}`)
      console.log()
    }
  }

  const failed = checks.filter((c) => c.verdict === 'fail')
  const unknown = checks.filter((c) => c.verdict === 'unknown')

  if (unknown.length > 0) {
    console.log(
      `? ${unknown.length}개 속성은 탐색이 중단되어 판정할 수 없습니다. ` +
        `MAX_STATES를 올려 다시 실행하세요.`,
    )
  }
  if (failed.length > 0) {
    console.log(`✗ ${failed.length}개 속성이 성립하지 않습니다.`)
    process.exit(1)
  }
  console.log(
    unknown.length > 0
      ? '✓ 판정된 속성은 모두 만족합니다.'
      : '✓ 모든 속성을 만족합니다.',
  )
}

main()
