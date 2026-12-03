using NUnit.Framework;
using Phishing.Core.Mocks;
using Phishing.Stage;
using UnityEngine;

namespace Phishing.Tests
{
    /// <summary>테마 배경 그림, 뒷벽·문 위치, E-4 카메라 (12-04).</summary>
    public class BackdropTests
    {
        static readonly string[] Themes = { "pros", "bank", "card", "deli", "pub" };
        static readonly string[] Parts = { "_back", "_floor", "_wall", "_ceil" };

        [Test]
        public void EveryTheme_HasBackdropPictures()
        {
            foreach (var t in Themes)
                foreach (var p in Parts)
                    Assert.IsNotNull(Resources.Load<Texture2D>(ThemeRoom.Folder + t + p), $"Resources/{ThemeRoom.Folder}{t}{p}.jpg 가 없어요");
        }

        [Test]
        public void EveryTheme_HasFloorTile()
        {
            var table = Resources.Load<TextAsset>(ThemeRoom.Folder + "backdrops");
            Assert.IsNotNull(table, "Resources/Stage/Backdrop/backdrops.json 이 없어요");
            foreach (var t in Themes)
                StringAssert.Contains($"\"{t}\"", table.text, $"backdrops.json 에 {t} 가 없어요");
            foreach (var t in Themes) Assert.Greater(ThemeRoom.FloorTileOf(t), 0f, t);
        }

        [Test]
        public void BakedMaterial_HasShader()
        {
            var m = Resources.Load<Material>(ThemeRoom.Folder + "BakedUnlit");
            Assert.IsNotNull(m, "Resources/Stage/Backdrop/BakedUnlit.mat 이 없어요");
            Assert.IsNotNull(m.shader, "BakedUnlit 재질에 셰이더가 없어요");
            Assert.AreEqual("Phishing/BakedUnlit", m.shader.name);
            Assert.IsTrue(m.HasProperty("_ShadowStrength"), "Phishing/BakedUnlit 셰이더를 못 읽었어요(분홍색으로 보임)");
        }

        [Test]
        public void Door_IsOnBackWall()
        {
            Assert.AreEqual(MockStage.BackWallZ, MockStage.DoorPos.z, 1e-4f);
            Assert.Greater(MockStage.BackWallZ, 0.5f, "뒷벽이 캐릭터 줄(z=0)에 너무 가까워요");
        }

        [Test]
        public void IntroShot_ShowsWholeBodyBetweenBannerAndBox()
        {
            // E-4: 이름표(발밑 + 2.1m 바로 위, 높이 약 57px)는 위 안내판 아래 끝(≈ 287px) 밑,
            //      발은 아래 상자의 노란 탭(≈ 750px) 위. 화면은 1920×1080, 위에서부터 잰 값.
            var go = new GameObject("TestCamera");
            var cam = go.AddComponent<Camera>();
            var rt = new RenderTexture(1920, 1080, 16);
            cam.targetTexture = rt;
            try
            {
                new CameraDirector(cam).Set(CameraDirector.Shot.Close, null, true);
                foreach (float x in MockStage.SlotX)
                {
                    float tagBottom = 1080f - cam.WorldToScreenPoint(new Vector3(x, 2.1f, 0f)).y - 8f;
                    float feet = 1080f - cam.WorldToScreenPoint(new Vector3(x, 0f, 0f)).y;
                    Assert.Greater(tagBottom - 57f, 287f, $"x={x}: 이름표가 위 안내판에 가려요 (이름표 아래 끝 {tagBottom:0}px)");
                    Assert.Less(feet, 745f, $"x={x}: 발이 아래 상자에 가려요 ({feet:0}px)");
                }
            }
            finally
            {
                cam.targetTexture = null;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SpeakingShot_HeadStaysBelowNameTag()
        {
            // B 발언 줌인: 이름표는 윗줄(136px) 밑에 붙고 높이 약 81px(글자 44) → 아래 끝 ≈ 217px.
            // 캐릭터 머리 위 끝(모자 포함 약 1.75m)이 그보다 아래여야 머리가 이름표에 가리지 않는다. 말하는 사람은 화면 안에.
            var go = new GameObject("TestCamera");
            var cam = go.AddComponent<Camera>();
            var rt = new RenderTexture(1920, 1080, 16);
            cam.targetTexture = rt;
            try
            {
                for (int slot = 0; slot < 5; slot++)
                {
                    new CameraDirector(cam).Set(CameraDirector.Shot.Focus, slot, true);
                    var head = cam.WorldToScreenPoint(new Vector3(MockStage.SlotX[slot], 1.75f, 0f));
                    float headTop = 1080f - head.y;
                    Assert.Greater(headTop, 136f + 81f + 5f, $"자리 {slot + 1}: 머리가 이름표에 가려요 ({headTop:0}px)");
                    Assert.Less(headTop, 300f, $"자리 {slot + 1}: 줌인이 너무 작아졌어요 ({headTop:0}px)");
                    Assert.That(head.x, Is.InRange(200f, 1720f), $"자리 {slot + 1}: 말하는 사람이 화면 가장자리에 있어요");
                }
            }
            finally
            {
                cam.targetTexture = null;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(go);
            }
        }
    }
}
