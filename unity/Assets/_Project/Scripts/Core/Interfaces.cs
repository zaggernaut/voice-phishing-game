using System;
using UnityEngine;

namespace Phishing.Core
{
    /// <summary>무대(캐릭터·방·문). 강주희 구현 = Scripts/Stage/StageView, 가짜 = Core/Mocks/MockStage.</summary>
    public interface IStage
    {
        /// <summary>그 테마의 캐릭터 5명을 문 앞(입장 전 위치)에 배치. 이전 테마의 캐릭터는 지운다.</summary>
        void LoadTheme(string themeId);
        /// <summary>같은데, 자리마다 세울 캐릭터 번호(0~4 = Char_{테마}_1~5)를 정해 준다. charOfSlot[자리] = 캐릭터. (목소리 성별 맞추기, Core/Casting)</summary>
        void LoadTheme(string themeId, int[] charOfSlot);
        /// <summary>E-2 문 열림(1초) + E-3 다섯 명이 자리로 걸어감(2.5초). 코루틴으로 기다린다.</summary>
        System.Collections.IEnumerator PlayEntrance(Func<bool> isPaused);
        /// <summary>그 자리(0~4)만 밝게 + 말하기 동작. null 이면 모두 대기 자세, 모두 보통 밝기.</summary>
        void SetSpeaker(int? slot);
        /// <summary>C 화면: 다섯 명 모두 고를 수 있게 표시(파란 점선 대신 발밑 파란 고리).</summary>
        void SetSelectable(bool selectable);
        /// <summary>C 화면: 고른 사람(0~4) 표시. null 이면 해제.</summary>
        void SetSelected(int? slot);
        /// <summary>D 화면: 사기꾼은 빨갛게 + Reveal 동작, 나머지는 끄덕임.</summary>
        void Reveal(int scamSlot, int pickedSlot);
        /// <summary>자리(0~4)의 발밑 월드 좌표. UI가 이름표·자막을 캐릭터 아래에 붙일 때 쓴다.</summary>
        Vector3 GetSlotAnchor(int slot);
        /// <summary>모든 표시를 지우고 캐릭터를 치운다(그만두기, 테마 끝).</summary>
        void Clear();
    }

    /// <summary>음성 재생. 이지원 구현 = Scripts/Content/VoicePlayer, 가짜 = Core/Mocks/MockVoice.</summary>
    public interface IVoice
    {
        /// <summary>재생 시작. 끝나면 onEnd(true), 파일이 없거나 3초 안에 소리가 안 나면 onEnd(false).
        /// Stop() 으로 끊으면 onEnd 는 불리지 않는다. fallbackText 는 가짜 음성이 길이 계산에 쓴다.</summary>
        void Play(string audioId, string fallbackText, Action<bool> onEnd);
        void Pause();
        void Resume();
        void Stop();
    }

    /// <summary>대본 데이터. 이지원 구현 = Scripts/Content/ContentDB (Resources/Content/script.json).</summary>
    public interface IContent
    {
        ScriptData Data { get; }
        ThemeData GetTheme(string themeId);
    }
}
