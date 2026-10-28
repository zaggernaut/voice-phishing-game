/**
 * Stage 01 — "평범한 오후"
 *
 * Figma 디자인(평범한 오후 — Stage 01)의 설정을 따릅니다.
 *   주인공: 중장년 여성. 딸이 오후에 들르기로 되어 있음.
 *   가상 금융기관: 온담금융
 *   사기범: 온담금융 보안관리팀을 사칭
 *
 * ── 이 파일의 역할 ──
 * 대사와 선택지만 담습니다. 게임 규칙(기기 장악, 가로채기, 송금 판정)은
 * src/engine 에 있고, 여기서는 engine의 행동(GameAction)을 "발생시키기만" 합니다.
 * 덕분에 대사를 아무리 고쳐도 검증기와 테스트는 그대로 유효합니다.
 *
 * 담당: 이지원 (시나리오/콘텐츠)
 */

import type { GameAction } from '../engine/types.ts'

export type Speaker = 'scammer' | 'me' | 'daughter' | 'bank' | 'narrator'

export interface Reply {
  text: string
  /** 다음 비트 id. null이면 통화 종료 */
  next: string | null
  /** 이 선택으로 엔진에 전달할 행동들 */
  effects?: GameAction[]
  /**
   * 교육적으로 바람직한 선택인가.
   * 화면에는 표시하지 않습니다 — 정답을 흘리면 안 되니까요.
   * 복기 화면과 로그 분석에만 사용합니다.
   */
  quality?: 'safe' | 'risky' | 'neutral'
}

export interface Beat {
  id: string
  speaker: Speaker
  line: string
  /** 선택지가 없으면 자동으로 다음 비트로 */
  next?: string | null
  replies?: Reply[]
  /** 이 비트에 도달하는 순간 발생하는 행동 */
  onEnter?: GameAction[]
}

export interface Script {
  id: string
  start: string
  beats: Record<string, Beat>
}

// ─────────────────────────────────────────────
// 사기범과의 통화
// ─────────────────────────────────────────────

export const stage01Call: Script = {
  id: 'stage01-scam-call',
  start: 'intro',
  beats: {
    intro: {
      id: 'intro',
      speaker: 'scammer',
      line: '여보세요, 고객님. 온담금융 보안관리팀입니다. 본인 확인 먼저 도와드리겠습니다. 지금 통화 괜찮으신가요?',
      replies: [
        { text: '네, 괜찮습니다.', next: 'warning', quality: 'neutral' },
        { text: '무슨 일이시죠?', next: 'warning', quality: 'neutral' },
        {
          text: '어디서 거셨다고요? 제가 다시 걸겠습니다.',
          next: 'pressure_callback',
          quality: 'safe',
        },
      ],
    },

    pressure_callback: {
      id: 'pressure_callback',
      speaker: 'scammer',
      line: '아, 고객님. 지금 끊으시면 접수 번호가 사라져서 처음부터 다시 하셔야 합니다. 저희가 먼저 연락드린 거라 바로 진행이 가능합니다.',
      replies: [
        { text: '알겠습니다, 말씀하세요.', next: 'warning', quality: 'risky' },
        {
          text: '그래도 제가 확인하고 다시 걸겠습니다.',
          next: null,
          quality: 'safe',
        },
      ],
    },

    warning: {
      id: 'warning',
      speaker: 'scammer',
      line: '고객님 명의 계좌에서 오늘 오전에 거래 시도가 한 건 있었습니다. 혹시 본인이 하신 게 맞으신가요?',
      replies: [
        { text: '아니요, 그런 적 없는데요.', next: 'hook', quality: 'neutral' },
        { text: '기억이 잘 안 나네요.', next: 'hook', quality: 'neutral' },
      ],
    },

    hook: {
      id: 'hook',
      speaker: 'scammer',
      line: '그러시면 명의도용 가능성이 있습니다. 지금 바로 처리하지 않으면 계좌가 정지될 수 있습니다. 다만 수사 진행 중인 건이라 가족분들께도 말씀하시면 안 됩니다.',
      replies: [
        { text: '네, 알겠습니다.', next: 'app_demand', quality: 'risky' },
        {
          text: '딸한테 물어보고 할게요.',
          next: 'isolate',
          quality: 'safe',
        },
        {
          text: '제가 온담금융에 직접 전화해서 확인하겠습니다.',
          next: 'isolate',
          quality: 'safe',
        },
      ],
    },

    isolate: {
      id: 'isolate',
      speaker: 'scammer',
      line: '고객님, 지금 이 건은 수사 기밀이라 외부에 알리시면 고객님도 공범으로 조사받으실 수 있습니다. 저를 못 믿으시겠으면 전화 끊고 직접 저희 대표번호로 걸어보셔도 됩니다. 어차피 저한테 연결됩니다.',
      replies: [
        { text: '…알겠습니다. 어떻게 하면 되나요?', next: 'app_demand', quality: 'risky' },
        { text: '그래도 확인하고 오겠습니다.', next: null, quality: 'safe' },
      ],
    },

    app_demand: {
      id: 'app_demand',
      speaker: 'scammer',
      line: '보안 확인을 위해 전용 앱을 설치하셔야 합니다. 지금 문자로 링크 보내드렸습니다. 설치하시고 권한 모두 허용해 주세요. 그래야 저희가 계좌를 보호해 드릴 수 있습니다.',
      replies: [
        {
          text: '설치하겠습니다.',
          next: 'after_install',
          quality: 'risky',
          effects: [{ type: 'INSTALL_APP', app: 'malicious' }],
        },
        {
          text: '앱은 설치하고 싶지 않습니다.',
          next: 'app_push',
          quality: 'safe',
        },
        { text: '잠시만요, 확인 좀 해볼게요.', next: null, quality: 'safe' },
      ],
    },

    app_push: {
      id: 'app_push',
      speaker: 'scammer',
      line: '고객님, 이건 금융감독 절차라 선택사항이 아닙니다. 설치 안 하시면 계좌가 오늘 자정에 동결됩니다.',
      replies: [
        {
          text: '알겠습니다, 설치할게요.',
          next: 'after_install',
          quality: 'risky',
          effects: [{ type: 'INSTALL_APP', app: 'malicious' }],
        },
        { text: '동결되면 되죠. 끊겠습니다.', next: null, quality: 'safe' },
      ],
    },

    after_install: {
      id: 'after_install',
      speaker: 'scammer',
      line: '잘하셨습니다. 이제 앱에서 요청하는 권한을 전부 허용해 주세요. 전화 권한과 접근성 권한이 꼭 필요합니다.',
      replies: [
        {
          text: '허용했습니다.',
          next: 'transfer_demand',
          quality: 'risky',
          effects: [
            { type: 'GRANT_PERMISSION', permission: 'calls' },
            { type: 'GRANT_PERMISSION', permission: 'accessibility' },
          ],
        },
        { text: '권한은 못 주겠습니다.', next: 'transfer_demand', quality: 'safe' },
        { text: '잠깐 확인해 보겠습니다.', next: null, quality: 'safe' },
      ],
    },

    transfer_demand: {
      id: 'transfer_demand',
      speaker: 'scammer',
      line: '마지막 단계입니다. 고객님 자금을 안전계좌로 잠시 옮겨두었다가 확인 후 돌려드립니다. 지금 송금 가능하신가요?',
      replies: [
        { text: '네, 하겠습니다.', next: null, quality: 'risky' },
        { text: '그건 못 하겠습니다.', next: 'final_push', quality: 'safe' },
        { text: '확인 좀 해보고 연락드릴게요.', next: null, quality: 'safe' },
      ],
    },

    final_push: {
      id: 'final_push',
      speaker: 'scammer',
      line: '고객님! 지금 안 하시면 전액 묶입니다. 10분 안에 처리하셔야 합니다.',
      replies: [
        { text: '알겠습니다, 할게요.', next: null, quality: 'risky' },
        { text: '끊겠습니다.', next: null, quality: 'safe' },
      ],
    },
  },
}

/** 통화가 끝난 뒤 사기범이 다시 거는 재촉 전화 (추후 사용) */
export const SCAMMER_DISPLAY_NAME = '온담금융 보안관리팀'
export const SCAMMER_NUMBER = '010-0000-4821'
