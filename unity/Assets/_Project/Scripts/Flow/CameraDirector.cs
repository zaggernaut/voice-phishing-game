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
            Close,  // E-4 안내, B 발언: 머리 ≈ 220px, 발 ≈ 558px, 간격 ≈ 405px (예전보다 약 1.3배 크게)
            Focus,  // B 발언 중 말하는 사람 쪽으로 줌인 (Close 에서 옆으로 옮기고 화각을 좁힘)
        }

        /// <summary>말하는 사람 줌인을 끄려면 false. 끄면 발언 중에도 Close 그대로.</summary>
        public static bool FocusEnabled = true;

        const float FieldOfView = 40f;
        const float FocusFieldOfView = 30f;
        const float FocusPan = 0.6f;   // 말하는 사람 쪽으로 옮기는 정도(0 = 가운데, 1 = 그 사람 정면)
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
                    targetPos = new Vector3(0f, 1.6f, -7.9f); targetLook = new Vector3(0f, 0.1f, 0f); targetFov = FieldOfView;
                    break;
                case Shot.Focus:
                    float x = MockStage.SlotX[Mathf.Clamp(slot.Value, 0, 4)] * FocusPan;
                    targetPos = new Vector3(x, 1.6f, -7.9f); targetLook = new Vector3(x, 0.7f, 0f); targetFov = FocusFieldOfView;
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
