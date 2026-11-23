using UnityEngine;

namespace Phishing.Core
{
    /// <summary>시연용 단축키만 읽는다. 새 Input System 만 켜진 프로젝트에서도 오류가 나지 않게 감싼다.
    /// 게임 조작은 전부 화면 버튼(UI Toolkit)으로 한다.</summary>
    public static class SafeInput
    {
        static bool broken;

        public static bool KeyDown(KeyCode key)
        {
            if (broken) return false;
            try { return Input.GetKeyDown(key); }
            catch (System.InvalidOperationException) { broken = true; return false; }
        }

        public static bool Key(KeyCode key)
        {
            if (broken) return false;
            try { return Input.GetKey(key); }
            catch (System.InvalidOperationException) { broken = true; return false; }
        }
    }
}
