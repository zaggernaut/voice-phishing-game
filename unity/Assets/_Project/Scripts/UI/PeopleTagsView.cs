using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// 캐릭터 5명 발밑에 붙는 이름표 줄. 위치는 매 프레임 무대 좌표(IStage.GetSlotAnchor)를 화면 좌표로 바꿔 맞춘다.
    /// - Names   : 「수사관 1」 + (말하는 사람만) 전화 아이콘 + 「말하는 중」 같은 상태
    /// - Choose  : 이름 버튼 + 그 사람 대사(계속 표시) + [▶ 다시 듣기], 누르면 체크. 캐릭터 몸을 눌러도 고른다
    /// - Verdict : 「내가 고름」 + 「사기꾼」/「진짜 수사관」
    /// </summary>
    public class PeopleTagsView
    {
        public enum Mode { Hidden, Names, Choose, Verdict }

        public readonly VisualElement Root;
        public event Action<int> Picked;
        public event Action<int> ReplayPressed;

        const float ColumnWidth = 300f;
        const float VerdictHeight = 150f;
        const float NamesHeight = 84f;
        const float CharacterHeight = 2.1f;

        readonly VisualElement[] columns = new VisualElement[5];
        readonly VisualElement[] hits = new VisualElement[5];
        readonly Label[] names = new Label[5];
        readonly Label[] phones = new Label[5];
        readonly Label[] status = new Label[5];
        readonly Label[] lineText = new Label[5];
        readonly Button[] replay = new Button[5];
        readonly Label[] pickChip = new Label[5];
        readonly Label[] verdictChip = new Label[5];
        Mode mode;
        int? picked;

        public PeopleTagsView()
        {
            Root = Ui.Box("Tags");
            Ui.Fill(Root);
            Root.pickingMode = PickingMode.Ignore;

            for (int i = 0; i < 5; i++)
            {
                int slot = i;

                var hit = Ui.Box($"Hit{i + 1}");
                hit.style.position = Position.Absolute;
                hit.style.width = 240;
                hit.RegisterCallback<ClickEvent>(_ => { if (mode == Mode.Choose) Picked?.Invoke(slot); });
                hits[i] = hit;
                Root.Add(hit);

                var col = Ui.Box($"Tag{i + 1}");
                col.style.position = Position.Absolute;
                col.style.width = ColumnWidth;
                col.style.alignItems = Align.Center;
                col.pickingMode = PickingMode.Ignore;
                col.RegisterCallback<ClickEvent>(_ => { if (mode == Mode.Choose) Picked?.Invoke(slot); });

                var nameRow = Ui.Row();
                phones[i] = Ui.Text("☎", 44, Ui.Yellow, true);
                phones[i].style.marginRight = 10;
                nameRow.Add(phones[i]);
                names[i] = Ui.Text("", Ui.Small, Ui.Ink, true);
                names[i].style.whiteSpace = WhiteSpace.NoWrap;
                names[i].style.backgroundColor = Ui.Paper;
                Ui.Radius(names[i], 22); Ui.Pad(names[i], 8, 22);
                Ui.Border(names[i], 4, Ui.Paper);
                nameRow.Add(names[i]);
                col.Add(nameRow);

                status[i] = Chip(Ui.Yellow, Ui.Ink);
                col.Add(status[i]);

                pickChip[i] = Chip(Ui.Blue, Ui.Paper);
                pickChip[i].text = "✓ " + Txt.MyPick;
                col.Add(pickChip[i]);
                verdictChip[i] = Chip(Ui.Green, Ui.Paper);
                col.Add(verdictChip[i]);

                lineText[i] = Ui.Words(Ui.Text("", 30, Ui.Ink));
                lineText[i].style.backgroundColor = new Color(1f, 1f, 1f, 0.94f);
                Ui.Radius(lineText[i], 16); Ui.Pad(lineText[i], 10, 12);
                lineText[i].style.marginTop = 8;
                lineText[i].style.unityTextAlign = TextAnchor.UpperLeft;
                lineText[i].style.alignSelf = Align.Stretch;
                lineText[i].style.marginLeft = 6; lineText[i].style.marginRight = 6;
                col.Add(lineText[i]);

                replay[i] = Ui.Btn(Txt.ReplayOne, () => ReplayPressed?.Invoke(slot), Ui.Kind.Secondary, Ui.Small, 280, Ui.ButtonHeight - 20);
                replay[i].style.marginTop = 12;
                replay[i].style.paddingLeft = 20; replay[i].style.paddingRight = 20;
                col.Add(replay[i]);

                columns[i] = col;
                Root.Add(col);
            }
            SetMode(Mode.Hidden);
        }

        static Label Chip(Color bg, Color fg)
        {
            var l = Ui.Text("", Ui.Tiny + 2, fg, true);
            l.style.backgroundColor = bg;
            Ui.Radius(l, 16); Ui.Pad(l, 6, 16);
            l.style.marginTop = 8;
            return l;
        }

        public void SetNames(string job)
        {
            // 「공공기관 직원 1」처럼 긴 이름표가 두 줄로 꺾이거나 옆 사람과 겹치지 않게 길이에 따라 글자를 줄인다(최소 36px).
            int len = Txt.Person(job, 0).Length;
            int size = len >= 9 ? Ui.Tiny : len >= 8 ? 40 : Ui.Small;
            for (int i = 0; i < 5; i++)
            {
                names[i].text = Txt.Person(job, i);
                names[i].style.fontSize = Ui.F(size);
                names[i].style.paddingLeft = len >= 8 ? 14 : 22;
                names[i].style.paddingRight = len >= 8 ? 14 : 22;
            }
        }

        public void SetLines(string[] texts)
        {
            for (int i = 0; i < 5; i++) Ui.SetText(lineText[i], texts[i]);
        }

        public void SetMode(Mode m)
        {
            mode = m;
            Ui.Show(Root, m != Mode.Hidden);
            for (int i = 0; i < 5; i++)
            {
                bool choose = m == Mode.Choose;
                columns[i].pickingMode = choose ? PickingMode.Position : PickingMode.Ignore;
                hits[i].pickingMode = choose ? PickingMode.Position : PickingMode.Ignore;
                Ui.Show(lineText[i], false); // 11-26: 고르기 화면 발밑 대사는 없애고 [다시 듣기]만 남김
                Ui.Show(replay[i], choose);
                Ui.Show(verdictChip[i], m == Mode.Verdict);
                Ui.Show(phones[i], false);
                Ui.Show(status[i], false);
                names[i].style.opacity = 1f;
            }
            RefreshPick();
        }

        /// <summary>말하는 사람 표시. slot 이 null 이면 모두 보통.</summary>
        public void SetSpeaker(int? slot, string statusText)
        {
            for (int i = 0; i < 5; i++)
            {
                bool me = slot == i;
                Ui.Show(phones[i], me && mode == Mode.Names);
                // 발언 중(Names)에는 상태 글자를 아래 자막 상자의 이름 옆에 쓰므로 여기서는 고르기 화면에서만 보인다.
                Ui.Show(status[i], me && mode == Mode.Choose && !string.IsNullOrEmpty(statusText));
                status[i].text = statusText ?? "";
                names[i].style.opacity = slot == null || me ? 1f : 0.55f;
            }
        }

        public void SetPicked(int? slot)
        {
            picked = slot;
            RefreshPick();
        }

        public void SetReplayEnabled(bool on)
        {
            for (int i = 0; i < 5; i++) Ui.Enable(replay[i], on);
        }

        public void ShowVerdict(int scamSlot, string job)
        {
            SetMode(Mode.Verdict);
            for (int i = 0; i < 5; i++)
            {
                bool scam = i == scamSlot;
                verdictChip[i].text = scam ? "× " + Txt.Scammer : "○ " + Txt.Real(job);
                verdictChip[i].style.backgroundColor = scam ? Ui.Red : Ui.Green;
            }
        }

        void RefreshPick()
        {
            for (int i = 0; i < 5; i++)
            {
                bool me = picked == i;
                Ui.Show(pickChip[i], me && (mode == Mode.Choose || mode == Mode.Verdict));
                Ui.Border(names[i], 4, me && mode != Mode.Names ? Ui.Blue : (mode == Mode.Choose ? Ui.BlueSoft : Ui.Paper));
                names[i].style.backgroundColor = me && mode == Mode.Choose ? Ui.BlueSoft : Ui.Paper;
            }
        }

        /// <summary>매 프레임: 캐릭터 발밑(월드) → 패널 좌표로 이름표를 옮긴다.</summary>
        public void UpdatePositions(Camera cam, Func<int, Vector3> anchor)
        {
            if (mode == Mode.Hidden || cam == null || Root.panel == null) return;
            for (int i = 0; i < 5; i++)
            {
                Vector3 feet = anchor(i);
                Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, feet, cam);
                Vector2 head = RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, feet + Vector3.up * CharacterHeight, cam);
                columns[i].style.left = p.x - ColumnWidth / 2f;
                // 발언 중(Names)에는 아래쪽을 자막 상자가 쓰므로 이름표를 머리 위에 둔다.
                // 고르기(Choose)에서는 자막 상자가 위로 올라가고 발밑에 대사를 보여 주므로 발밑에 둔다.
                columns[i].style.top = mode == Mode.Choose ? p.y + 6f
                                     : mode == Mode.Verdict ? head.y - VerdictHeight
                                     : head.y - NamesHeight;
                hits[i].style.left = p.x - 120f;
                hits[i].style.top = head.y;
                hits[i].style.height = Mathf.Max(10f, p.y - head.y);
            }
        }
    }
}
