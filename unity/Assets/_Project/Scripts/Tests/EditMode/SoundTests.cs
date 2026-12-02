using System;
using NUnit.Framework;
using Phishing.Content;
using UnityEngine;

namespace Phishing.Tests
{
    /// <summary>배경음악·효과음 파일이 이름 규칙대로 있는지 (12-02).</summary>
    public class SoundTests
    {
        [Test]
        public void EverySfx_HasFile()
        {
            foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
            {
                string file = GameSound.FileOf(s);
                Assert.IsNotNull(Resources.Load<AudioClip>("Audio/" + file), $"Resources/Audio/{file}.mp3 가 없어요 ({s})");
            }
        }

        [Test]
        public void Bgm_HasFile()
        {
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/" + GameSound.BgmFile), $"Resources/Audio/{GameSound.BgmFile}.mp3 가 없어요");
        }

        [Test]
        public void Ring_HasFile()
        {
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/" + GameSound.RingFile), $"Resources/Audio/{GameSound.RingFile}.mp3 가 없어요");
        }
    }
}
