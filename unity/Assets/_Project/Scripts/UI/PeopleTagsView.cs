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

        const float ColumnWidth = 330f;     // 고르기 화면 사람 간격(약 350px)보다 조금 좁게 → 옆 상자와 20px 띄움
        const float LineBorder = 4f;
        const float LinePadV = 10f, LinePadH = 12f;
        const float BottomMargin = 12f;      // 고르기 화면에서 [다시 듣기]가 화면 밑으로 잘리지 않게 남기는 여백
        const float VerdictHeight = 150f;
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

                lineText[i] = Ui.Text("", 26, Ui.Ink);
                lineText[i].style.backgroundColor = new Color(1f, 1f, 1f, 0.94f);
                Ui.Radius(lineText[i], 16); Ui.Pad(lineText[i], LinePadV, LinePadH);
                Ui.Border(lineText[i], LineBorder, Ui.Ink); // 진한 테두리: 옆 사람 대사와 헷갈리지 않게
                lineText[i].RegisterCallback<GeometryChangedEvent>(_ => EqualizeLineHeights());
                lineText[i].style.marginTop = 8;
                lineText[i].style.unityTextAlign = TextAnchor.UpperLeft;
                lineText[i].style.alignSelf = Align.Stretch;
                lineText[i].style.marginLeft = 6; lineText[i].style.marginRight = 6;
                col.Add(lineText[i]);

                replay[i] = Ui.Btn(Txt.ReplayOne, () => ReplayPressed?.Invoke(slot), Ui.Kind.Secondary, Ui.Tiny, 240, 90);
                replay[i].style.marginTop = 8;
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
            for (int i = 0; i < 5; i++) names[i].text = Txt.Person(job, i);
        }

        public void SetLines(string[] texts)
        {
            for (int i = 0; i < 5; i++) lineText[i].text = texts[i];
            EqualizeLineHeights();
        }

        /// <summary>다섯 대사 상자 높이를 가장 긴 대사에 맞춘다(상자 크기가 들쭉날쭉하지 않게).</summary>
        void EqualizeLineHeights()
        {
            if (mode != Mode.Choose) return;
            float max = 0f;
            for (int i = 0; i < 5; i++)
            {
                float w = lineText[i].layout.width - (LinePadH + LineBorder) * 2f;
                if (float.IsNaN(w) || w <= 0f) return; // 아직 배치 전: 배치가 끝나면 GeometryChangedEvent 로 다시 온다
                var size = lineText[i].MeasureTextSize(lineText[i].text, w, VisualElement.MeasureMode.Exactly, 0f, VisualElement.MeasureMode.Undefined);
                max = Mathf.Max(max, size.y);
            }
            float h = Mathf.Ceil(max + (LinePadV + LineBorder) * 2f);
            for (int i = 0; i < 5; i++)
            {
                var cur = lineText[i].style.height;
                if (cur.keyword == StyleKeyword.Undefined && Mathf.Abs(cur.value.value - h) < 0.5f) continue;
                lineText[i].style.height = h;
            }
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
                Ui.Show(lineText[i], choose);
                Ui.Show(replay[i], choose);
                Ui.Show(verdictChip[i], m == Mode.Verdict);
                Ui.Show(phones[i], false);
                Ui.Show(status[i], false);
                names[i].style.opacity = 1f;
            }
            RefreshPick();
            EqualizeLineHeights();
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
                Ui.Border(lineText[i], LineBorder, me ? Ui.Blue : Ui.Ink); // 고른 사람 대사는 파란 테두리
            }
        }

        /// <summary>매 프레임: 캐릭터 발밑(월드) → 패널 좌표로 이름표를 옮긴다.</summary>
        public void UpdatePositions(Camera cam, Func<int, Vector3> anchor)
        {
            if (mode == Mode.Hidden || cam == null || Root.panel == null) return;
            float panelW = Root.layout.width, panelH = Root.layout.height;
            // 고르기 화면: 가장 긴 줄(「내가 고름」·「다시 듣는 중」 표시 포함) 기준으로 다섯 줄을 똑같이 올려 높이를 맞춘다.
            float colH = 0f;
            if (mode == Mode.Choose)
                for (int i = 0; i < 5; i++) { float h = columns[i].layout.height; if (!float.IsNaN(h)) colH = Mathf.Max(colH, h); }
            for (int i = 0; i < 5; i++)
            {
                Vector3 feet = anchor(i);
                Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, feet, cam);
                Vector2 head = RuntimePanelUtils.CameraTransformWorldToPanel(Root.panel, feet + Vector3.up * CharacterHeight, cam);
                float left = p.x - ColumnWidth / 2f;
                // 채점 화면에서는 아래쪽을 채점 판이 쓰므로 이름표를 머리 위로 올린다.
                float top = mode == Mode.Verdict ? head.y - VerdictHeight : p.y + 6f;
                if (mode == Mode.Choose)
                {
                    // 고르기 화면: 이름표 + 대사 + [다시 듣기]가 화면 안에 다 들어오게 아래·옆 끝을 막는다.
                    if (colH > 0f && !float.IsNaN(panelH)) top = Mathf.Min(top, panelH - colH - BottomMargin);
                    if (!float.IsNaN(panelW)) left = Mathf.Clamp(left, 8f, Mathf.Max(8f, panelW - ColumnWidth - 8f));
                }
                columns[i].style.left = left;
                columns[i].style.top = top;
                hits[i].style.left = p.x - 120f;
                hits[i].style.top = head.y;
                hits[i].style.height = Mathf.Max(10f, p.y - head.y);
            }
        }
    }
}
