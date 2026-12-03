using Phishing.Core.Mocks;
using UnityEngine;

namespace Phishing
{
    /// <summary>
    /// 카메라 위치 몇 가지(장면)를 정해 두고 그 사이를 부드럽게 옮긴다. GameFlow 가 장면을 고르고, GameRoot.LateUpdate 가 매 프레임 Tick 한다.
    /// 이름표·자막은 매 프레임 캐릭터 발밑을 따라가므로 카메라가 움직여도 같이 따라온다.
    /// 숫자는 1920×1080 기준 화면 위치를 보고 맞췄다(머리 = 키 1.8m 기준).
    /// </summary>
    public class CameraDirector
    {
        public enum Shot
        {
            Wide,   // E-1~E-3 입장(문이 보이게), D 채점: 머리 ≈ 373px, 발 ≈ 629px, 간격 ≈ 310px (예전 카메라 그대로)
            Choose, // C 고르기: 머리 ≈ 338px(위 안내판 밑), 발 ≈ 627px, 간격 ≈ 350px → 발밑 대사 상자가 넓어진다
            Close,  // E-4 안내: 위 안내판(아래 끝 ≈ 287px)과 아래 상자(노란 탭 ≈ 750px) 사이에 이름표·머리·발이 다 들어오게.
                    //        이름표 기준점(발밑 + 2.1m) ≈ 368px, 머리 ≈ 421px, 발 ≈ 732px (12-04. 예전 머리 220·발 558 은 안내판에 머리가 가렸음)
            Focus,  // B 발언 중 말하는 사람 쪽으로 줌인: 키(1.75m) ≈ 653px, 머리 위 끝 ≈ 236px → 윗줄 밑에 붙은 이름표(136~217px) 바로 아래.
                    //        무릎 위가 자막 상자 위로 보임 (12-04: 처음 안보다 1.2배 더, 머리는 이름표에 안 가림)
        }

        /// <summary>말하는 사람 줌인을 끄려면 false. 끄면 발언 중에도 Close 그대로.</summary>
        public static bool FocusEnabled = true;

        const float FieldOfView = 40f;
        const float FocusFieldOfView = 20.6f;   // 12-04: 30 → 20.6 (말하는 사람 예전보다 약 1.45배)
        const float FocusPan = 0.85f;  // 말하는 사람 쪽으로 옮기는 정도(0 = 가운데, 1 = 그 사람 정면). 12-04: 0.6 → 0.85 (화각이 좁아져서)
        const float FocusLookY = 0.944f; // 12-04: 0.7 → 0.944 (머리 위 끝이 이름표 바로 아래에 오게)
        const float Speed = 3.5f;      // 클수록 빨리 따라감 (약 0.8초에 거의 도착)

        readonly Camera cam;
        Vector3 pos, look, targetPos, targetLook;
        float fov, targetFov;

        public Shot Current { get; private set; }

        public CameraDirector(Camera cam)
        {
            this.cam = cam;
            Set(Shot.Wide, null, true);
        }

        /// <summary>장면 바꾸기. slot 은 Focus 에서만 쓴다(0~4). snap = true 면 바로 옮긴다.</summary>
        public void Set(Shot shot, int? slot = null, bool snap = false)
        {
            if (shot == Shot.Focus && (!FocusEnabled || slot == null)) shot = Shot.Close;
            Current = shot;
            switch (shot)
            {
                case Shot.Wide:
                    targetPos = new Vector3(0f, 1.6f, -10.4f); targetLook = new Vector3(0f, 0.63f, 0f); targetFov = FieldOfView;
                    break;
                case Shot.Choose:
                    targetPos = new Vector3(0f, 1.6f, -9.2f); targetLook = new Vector3(0f, 0.55f, 0f); targetFov = FieldOfView;
                    break;
                case Shot.Close:
                    targetPos = new Vector3(0f, 1.6f, -8.525f); targetLook = new Vector3(0f, 1.115f, 0f); targetFov = FieldOfView; // 12-04 (예전 z -7.9, 보는 높이 0.1)
                    break;
                case Shot.Focus:
                    float x = MockStage.SlotX[Mathf.Clamp(slot.Value, 0, 4)] * FocusPan;
                    targetPos = new Vector3(x, 1.6f, -7.9f); targetLook = new Vector3(x, FocusLookY, 0f); targetFov = FocusFieldOfView;
                    break;
            }
            if (snap) { pos = targetPos; look = targetLook; fov = targetFov; Apply(); }
        }

        /// <summary>매 프레임. 멈춤(일시정지)과 상관없이 움직임을 마저 끝낸다.</summary>
        public void Tick(float dt)
        {
            float k = 1f - Mathf.Exp(-Speed * dt);
            pos = Vector3.Lerp(pos, targetPos, k);
            look = Vector3.Lerp(look, targetLook, k);
            fov = Mathf.Lerp(fov, targetFov, k);
            Apply();
        }

        void Apply()
        {
            if (cam == null) return;
            cam.transform.position = pos;
            cam.transform.LookAt(look);
            cam.fieldOfView = fov;
        }
    }
}
