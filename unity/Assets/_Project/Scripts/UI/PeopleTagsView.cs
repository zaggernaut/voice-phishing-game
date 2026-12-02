using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// 캐릭터 5명에 붙는 이름표 줄. 위치는 매 프레임 무대 좌표(IStage.GetSlotAnchor)를 화면 좌표로 바꿔 맞춘다.
    /// 12-02 A안 수정본: 이름표는 평평한 흰 알약(남색 테두리), 누를 수 있는 [다시 듣기]·[보기]만 입체.
    /// - Names   : (머리 위, 12-02 제안 채택 — 아래 자막 상자에 가리지 않게) 「수사관 1」, 말하는 사람은 노랗고 크게
    /// - Choose  : (발밑) 이름 + 그 사람 대사(계속 표시) + [▶ 다시 듣기], 누르면 이름 앞에 ✓. 캐릭터 몸을 눌러도 고른다.
    ///             다시 듣는 사람은 이름 위에 「☎ 다시 듣는 중」 + 대사 상자가 노랗게(아래 자막 상자 대신, 12-02 제안 채택)
    /// - Verdict : (머리 위) 고른 사람 이름 앞 ✓ + 「사기꾼」/「진짜 수사관」(글자만) + [보기]
    ///             [보기]를 누르면 LineToggled(자리)를 보내고 버튼이 [닫기]로 바뀐다. 대사는 아래 채점 판이 보여 준다(12-01)
    /// </summary>
    public class PeopleTagsView
    {
        public enum Mode { Hidden, Names, Choose, Verdict }

        public readonly VisualElement Root;
        public event Action<int> Picked;
        public event Action<int> ReplayPressed;
        /// <summary>채점 화면 [보기]/[닫기]. 열린 사람 자리, 닫으면 null. 한 번에 한 명만.</summary>
        public event Action<int?> LineToggled;

        const float ColumnWidth = 330f;     // 고르기 화면 사람 간격(약 350px)보다 조금 좁게 → 옆 상자와 20px 띄움
        const float LineBorder = 4f;
        const float LinePadV = 10f, LinePadH = 12f;
        const float BottomMargin = 12f;      // 고르기 화면에서 [다시 듣기]가 화면 밑으로 잘리지 않게 남기는 여백
        const float VerdictHeight = 150f;    // 채점 화면: 줄 높이를 아직 모를 때 머리 위로 올리는 기본 높이
        const float VerdictGap = 8f;         // 채점 화면: 줄 맨 아래와 머리 사이 여백
        const float TopBarClear = 136f;      // 채점 화면: 이름표가 윗줄(높이 130, HudView)에 가려지지 않게 이보다 위로는 안 올린다
        const float CheckSize = 48f;         // 이름표 앞 ✓ 동그라미 크기
        const float CheckLeft = -36f;        // 이름표 왼쪽 끝에서 12px 겹치게
        const float CharacterHeight = 2.1f;
        const float NamesHeight = 70f;       // 발언 화면: 이름표 높이를 아직 모를 때 머리 위로 올리는 기본 높이
        static readonly Color LineBg = new Color(1f, 1f, 1f, 0.95f);
        static readonly Color PickedBg = new Color32(0xEF, 0xF6, 0xFF, 0xFF);   // 고른 사람 대사 상자
        static readonly Color ReplayBg = new Color32(0xFE, 0xFC, 0xE8, 0xFF);   // 다시 듣는 사람 대사 상자

        readonly VisualElement[] columns = new VisualElement[5];
        readonly VisualElement[] hits = new VisualElement[5];
        readonly Label[] names = new Label[5];
        readonly Label[] phones = new Label[5];
        readonly Label[] checks = new Label[5];
        readonly Label[] status = new Label[5];
        readonly Label[] lineText = new Label[5];
        readonly Button[] replay = new Button[5];
        readonly Label[] verdictChip = new Label[5];
        readonly Button[] viewLine = new Button[5];
        Mode mode;
        int? picked;
        int? openLine; // 채점 화면에서 대사를 열어 본 사람(한 명만)
        int? speaker;  // 말하는(다시 듣는) 사람
        bool speakerStatus; // 상태 글자(「다시 듣는 중」 등)가 있는지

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
                hit.RegisterCallback<ClickEvent>(e => PickFrom(e, slot));
                hits[i] = hit;
                Root.Add(hit);

                var col = Ui.Box($"Tag{i + 1}");
                col.style.position = Position.Absolute;
                col.style.width = ColumnWidth;
                col.style.alignItems = Align.Center;
                col.pickingMode = PickingMode.Ignore;
                col.RegisterCallback<ClickEvent>(e => PickFrom(e, slot));

                var nameRow = Ui.Row();
                phones[i] = Ui.Text("☎", 44, Ui.Yellow, true);
                phones[i].style.marginRight = 10;
                nameRow.Add(phones[i]);
                // 고른 사람 이름표 앞 ✓ 동그라미. 자리를 차지하지 않게(절대 위치) 이름표 왼쪽 끝에 겹쳐 붙인다 → 골라도 줄이 밀리지 않음 (12-01)
                var checkSlot = Ui.Box();
                checkSlot.style.position = Position.Absolute;
                checkSlot.style.top = 0; checkSlot.style.bottom = 0;
                checkSlot.style.left = CheckLeft;
                checkSlot.style.width = CheckSize;
                checkSlot.style.justifyContent = Justify.Center;
                checkSlot.pickingMode = PickingMode.Ignore;
                checks[i] = Ui.Head(Txt.PickCheck, 30, Ui.Paper);
                checks[i].style.width = CheckSize; checks[i].style.height = CheckSize;
                checks[i].style.backgroundColor = Ui.Blue;
                Ui.Radius(checks[i], CheckSize / 2f);
                Ui.Border(checks[i], 3, Ui.Paper);
                checks[i].pickingMode = PickingMode.Ignore;
                checkSlot.Add(checks[i]);
                names[i] = Ui.Head("", 33, Ui.Navy); // 평평한 흰 알약 + 남색 테두리 (12-02)
                names[i].style.backgroundColor = Ui.Paper;
                names[i].style.whiteSpace = WhiteSpace.NoWrap;
                Ui.Radius(names[i], 33); Ui.Pad(names[i], 8, 24);
                Ui.Border(names[i], 4, Ui.Navy);
                nameRow.Add(names[i]);
                nameRow.Add(checkSlot); // 이름표보다 나중에 넣어야 이름표 위에 그려진다
                col.Add(nameRow);

                // 「☎ 다시 듣는 중」: 이름표 위에 띄워서(자리 차지 안 함) 줄이 밀리지 않게
                var statusRow = Ui.Row();
                statusRow.style.position = Position.Absolute;
                statusRow.style.left = 0; statusRow.style.right = 0; statusRow.style.top = -58;
                statusRow.pickingMode = PickingMode.Ignore;
                status[i] = Ui.Pill("", 27, Ui.Navy, Ui.Yellow, 4f, Ui.Navy);
                status[i].pickingMode = PickingMode.Ignore;
                statusRow.Add(status[i]);
                col.Add(statusRow);

                verdictChip[i] = Chip(Ui.Green, Ui.Paper);
                verdictChip[i].style.marginTop = 6;
                col.Add(verdictChip[i]);

                lineText[i] = Ui.Text("", 26, Ui.Ink);
                lineText[i].style.backgroundColor = LineBg;
                Ui.Radius(lineText[i], 21); Ui.Pad(lineText[i], LinePadV, LinePadH);
                Ui.Border(lineText[i], LineBorder, Ui.Navy); // 진한 테두리: 옆 사람 대사와 헷갈리지 않게
                lineText[i].RegisterCallback<GeometryChangedEvent>(_ => EqualizeLineHeights());
                lineText[i].style.marginTop = 8;
                lineText[i].style.unityTextAlign = TextAnchor.UpperLeft;
                lineText[i].style.alignSelf = Align.Stretch;
                lineText[i].style.marginLeft = 6; lineText[i].style.marginRight = 6;
                col.Add(lineText[i]);

                replay[i] = Ui.Btn(Txt.ReplayOne, () => ReplayPressed?.Invoke(slot), Ui.Kind.Secondary, Ui.Tiny, 240, 84);
                replay[i].style.marginTop = 12;
                col.Add(replay[i]);

                // 채점 화면 [보기] ↔ [닫기]. 머리 위 자리(윗줄과 머리 사이 약 240px)에 이름표·판정과 함께 들어가도록 낮게(72px)
                viewLine[i] = Ui.Btn(Txt.ViewLine, () => ToggleLine(slot), Ui.Kind.Secondary, 33, 162, 75);
                viewLine[i].style.marginTop = 6;
                col.Add(viewLine[i]);

                columns[i] = col;
                Root.Add(col);
            }
            SetMode(Mode.Hidden);
        }

        /// <summary>고르기 화면에서 사람(몸·이름표·대사 상자)을 누르면 고른다. 그 안의 [다시 듣기] 버튼을 누른 것은
        /// 고르기로 치지 않는다(C-4 「선택은 그대로」, 장전 소리가 같이 나지 않게) (12-02)</summary>
        void PickFrom(ClickEvent e, int slot)
        {
            if (mode != Mode.Choose) return;
            for (var v = e.target as VisualElement; v != null && v != Root; v = v.parent)
                if (v is Button) return;
            Picked?.Invoke(slot);
        }

        static Label Chip(Color bg, Color fg)
        {
            var l = Ui.Text("", Ui.Tiny + 2, fg, true);
            l.style.backgroundColor = bg;
            l.style.whiteSpace = WhiteSpace.NoWrap;
            Ui.Radius(l, 15); Ui.Pad(l, 6, 21);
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
            speaker = null; speakerStatus = false; // 화면이 바뀌면 말하는 사람 표시는 지운다
            Ui.Show(Root, m != Mode.Hidden);
            for (int i = 0; i < 5; i++)
            {
                bool choose = m == Mode.Choose;
                columns[i].pickingMode = choose ? PickingMode.Position : PickingMode.Ignore;
                hits[i].pickingMode = choose ? PickingMode.Position : PickingMode.Ignore;
                // 고르기 화면에서만 사람(몸·이름표·대사) 위 커서가 조준경 (12-02)
                columns[i].EnableInClassList(Ui.AimClass, choose);
                hits[i].EnableInClassList(Ui.AimClass, choose);
                Ui.Show(lineText[i], choose);
                Ui.Show(replay[i], choose);
                Ui.Show(verdictChip[i], m == Mode.Verdict);
                Ui.Show(viewLine[i], m == Mode.Verdict);
                Ui.Show(phones[i], false);
                Ui.Show(status[i], false);
                names[i].style.opacity = 1f;
            }
            openLine = null; // 화면이 바뀌면 [보기]는 닫힌 채로 시작
            RefreshPick();
            RefreshViewButtons();
            EqualizeLineHeights();
        }

        /// <summary>채점 화면 [보기]: 누른 사람을 열고, 이미 열려 있으면 닫는다. 한 번에 한 명만. 대사는 GameFlow 가 채점 판에 보여 준다.</summary>
        void ToggleLine(int slot)
        {
            if (mode != Mode.Verdict) return;
            openLine = openLine == slot ? (int?)null : slot;
            RefreshViewButtons();
            LineToggled?.Invoke(openLine);
        }

        /// <summary>[보기]를 모두 닫힌 상태로(채점 판 단계가 바뀔 때 GameFlow 가 부른다). 이벤트는 보내지 않는다.</summary>
        public void CloseLine()
        {
            openLine = null;
            RefreshViewButtons();
        }

        /// <summary>열린 사람 버튼은 파랗게 채운 [닫기], 나머지는 [보기]</summary>
        void RefreshViewButtons()
        {
            for (int i = 0; i < 5; i++)
            {
                bool open = mode == Mode.Verdict && openLine == i;
                viewLine[i].text = open ? Txt.CloseLine : Txt.ViewLine;
                Ui.Paint(viewLine[i], open ? Ui.Kind.Primary : Ui.Kind.Secondary);
            }
        }

        /// <summary>말하는 사람 표시. slot 이 null 이면 모두 보통.</summary>
        public void SetSpeaker(int? slot, string statusText)
        {
            speaker = slot;
            speakerStatus = !string.IsNullOrEmpty(statusText);
            for (int i = 0; i < 5; i++)
            {
                bool me = slot == i;
                Ui.Show(phones[i], false); // 전화 표시는 아래 자막 상자의 노란 탭에 있음
                // 발언 중(Names)에는 상태 글자를 아래 자막 상자의 노란 탭에 쓰므로 여기서는 고르기 화면에서만 보인다.
                Ui.Show(status[i], me && mode == Mode.Choose && speakerStatus);
                status[i].text = speakerStatus ? "☎ " + statusText : "";
            }
            RefreshLook();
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
                verdictChip[i].text = scam ? Txt.Scammer : Txt.Real(job); // ○·× 없이 글자와 색만 (12-01)
                // 평평한 표시(누를 수 없음): 사기꾼 = 빨간 바탕 흰 글자, 진짜 = 흰 바탕 초록 테두리·글자 (12-02)
                verdictChip[i].style.backgroundColor = scam ? Ui.Red : Ui.Paper;
                verdictChip[i].style.color = scam ? Ui.Paper : Ui.Green;
                Ui.Border(verdictChip[i], 3, scam ? Ui.Red : Ui.Green);
            }
        }

        void RefreshPick()
        {
            for (int i = 0; i < 5; i++)
            {
                // ✓는 자리를 차지하지 않으므로 보이고 숨겨도 줄이 밀리지 않는다
                Ui.Show(checks[i], picked == i && (mode == Mode.Choose || mode == Mode.Verdict));
            }
            RefreshLook();
        }

        /// <summary>이름표·대사 상자 색(12-02): 말하는 사람 이름표 = 노랗고 크게, 고른 사람 = 노란 이름표 + 파란 대사 테두리,
        /// 고르는 중 다시 듣는 사람 = 노란 대사 테두리.</summary>
        void RefreshLook()
        {
            for (int i = 0; i < 5; i++)
            {
                bool talking = speaker == i && mode == Mode.Names;
                bool pickedMe = picked == i && mode == Mode.Choose;
                bool replaying = speaker == i && mode == Mode.Choose && speakerStatus;
                names[i].style.backgroundColor = talking || pickedMe ? Ui.Yellow : Ui.Paper;
                names[i].style.fontSize = talking ? 44 : 33;
                Ui.Border(names[i], talking ? 5 : 4, Ui.Navy);
                names[i].style.opacity = 1f;
                Color border = replaying ? Ui.Yellow : (picked == i ? Ui.Blue : Ui.Navy);
                Ui.Border(lineText[i], LineBorder, border); // 대사 상자 테두리 굵기는 그대로(높이 맞추기 계산과 같게)
                lineText[i].style.backgroundColor = replaying ? ReplayBg : (picked == i ? PickedBg : LineBg);
            }
        }

        /// <summary>매 프레임: 캐릭터 발밑(월드) → 패널 좌표로 이름표를 옮긴다.</summary>
        public void UpdatePositions(Camera cam, Func<int, Vector3> anchor)
        {
            if (mode == Mode.Hidden || cam == null || Root.panel == null) return;
            float panelW = Root.layout.width, panelH = Root.layout.height;
            // 고르기 화면: 가장 긴 줄(「다시 듣는 중」 표시 포함) 기준으로 다섯 줄을 똑같이 올려 높이를 맞춘다.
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
                // 줄(이름표·판정·[보기]) 맨 아래를 머리 바로 위에 붙인다. 화면이 낮아 자리가 모자라면 윗줄에 가리지 않게
                // 윗줄 밑에서 멈추고 머리 쪽으로 조금 내려온다(12-01).
                float top = p.y + 6f;
                if (mode == Mode.Verdict || mode == Mode.Names)
                {
                    // 채점·발언 화면: 아래쪽은 채점 판·자막 상자가 쓰므로 이름표를 머리 위로 (발언 화면은 12-02 제안 채택)
                    float h = columns[i].layout.height;
                    float guess = mode == Mode.Verdict ? VerdictHeight : NamesHeight;
                    top = float.IsNaN(h) || h <= 0f ? head.y - guess : head.y - h - VerdictGap;
                    top = Mathf.Max(TopBarClear, top);
                }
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
