using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// H-0 안내, H-1 ~ H-7·H-10 순서 맞추기 판, H-8·H-9 결과.
    /// 카드는 끌어서 놓거나(H-2·H-3·H-4·H-10), 눌러서 놓는다(남은 카드 → 첫 빈 칸, 놓인 카드 → 제자리).
    /// 판 크기는 1680×620 고정(패널이 화면 크기에 맞춰 늘어남).
    /// </summary>
    public class AftercareView
    {
        public readonly VisualElement Root;
        public event Action StartPressed, ConfirmPressed, NextPressed;
        /// <summary>사람이 판을 건드릴 때마다(20초 재안내 타이머 초기화용)</summary>
        public event Action Touched;

        const float BoardW = 1680f, BoardH = 620f;
        const float CardW = 520f, CardH = 260f;
        const float SlotY = 20f, HomeY = 330f;
        const float DragThreshold = 14f;

        readonly VisualElement intro, board, result;
        readonly Label introSituation;
        readonly Label boardTitle;
        readonly VisualElement boardArea;
        readonly VisualElement[] slotBoxes = new VisualElement[3];
        readonly Label[] slotHints = new Label[3];
        readonly VisualElement[] homeBoxes = new VisualElement[3];
        readonly VisualElement[] cards = new VisualElement[3];
        readonly Label[] cardLabels = new Label[3];
        readonly Button resetButton, confirmButton;
        readonly Label resultTitle, resultNote;
        readonly VisualElement resultLists;

        // 상태
        readonly int[] slotCard = { -1, -1, -1 }; // 칸 → 카드(0~2, 0이 정답 1번) / -1
        readonly int[] cardSlot = { -1, -1, -1 }; // 카드 → 칸 / -1 = 제자리
        readonly int[] cardHome = new int[3];     // 카드 → 제자리 번호(섞인 순서)
        List<string> cardTexts = new List<string>();
        int dragCard = -1, dragPointer = -1;
        bool dragging;
        Vector2 dragStart, grabOffset;
        int hoverSlot = -1;
        readonly Vector2[] tweenTarget = new Vector2[3];

        public int[] Placed => (int[])slotCard.Clone();

        public AftercareView()
        {
            Root = Ui.Box("H");
            Ui.Fill(Root);
            Root.style.backgroundColor = Ui.Cream;
            Root.style.paddingTop = 150;

            // H-0
            intro = Ui.Box("H-0");
            intro.style.flexGrow = 1;
            Ui.Center(intro);
            intro.Add(Ui.Text(Txt.RoundsDone, 88, Ui.Ink, true));
            intro.Add(Ui.Gap(20));
            intro.Add(Ui.Text(Txt.LetsPretend, Ui.Subtitle - 8, Ui.Ink));
            intro.Add(Ui.Gap(40));
            introSituation = Ui.Words(Ui.Text("", Ui.Subtitle, Ui.Red, true));
            introSituation.style.maxWidth = 1600;
            intro.Add(introSituation);
            intro.Add(Ui.Gap(30));
            intro.Add(Ui.Words(Ui.Text(Txt.HowToOrder, Ui.Small, Ui.Gray)));
            intro.Add(Ui.Gap(50));
            intro.Add(Ui.Btn(Txt.StartTheme, () => StartPressed?.Invoke(), Ui.Kind.Primary, 64, 520, 160));
            Root.Add(intro);

            // H-1 판
            board = Ui.Box("H-1");
            board.style.flexGrow = 1;
            board.style.alignItems = Align.Center;
            boardTitle = Ui.Words(Ui.Text("", Ui.Body, Ui.Ink, true));
            boardTitle.style.maxWidth = 1700;
            board.Add(boardTitle);
            board.Add(Ui.Gap(20));
            boardArea = Ui.Box("Board");
            boardArea.style.width = BoardW; boardArea.style.height = BoardH;
            boardArea.style.flexShrink = 0;
            for (int i = 0; i < 3; i++)
            {
                var s = Ui.Box($"Slot{i + 1}");
                s.style.position = Position.Absolute;
                s.style.left = SlotX(i); s.style.top = SlotY; s.style.width = CardW; s.style.height = CardH;
                Ui.Radius(s, 28);
                var num = Ui.Text((i + 1).ToString(), 60, Ui.Gray, true);
                num.style.position = Position.Absolute; num.style.left = 20; num.style.top = 8;
                s.Add(num);
                slotHints[i] = Ui.Text(Txt.Swap, Ui.Small, Ui.Paper, true);
                slotHints[i].style.position = Position.Absolute; slotHints[i].style.right = 20; slotHints[i].style.top = 10;
                s.Add(slotHints[i]);
                slotBoxes[i] = s;
                boardArea.Add(s);

                var h = Ui.Box($"Home{i + 1}");
                h.style.position = Position.Absolute;
                h.style.left = SlotX(i); h.style.top = HomeY; h.style.width = CardW; h.style.height = CardH;
                Ui.Radius(h, 28);
                Ui.Border(h, 4, new Color(0f, 0f, 0f, 0.18f));
                homeBoxes[i] = h;
                boardArea.Add(h);
            }
            for (int c = 0; c < 3; c++)
            {
                int card = c;
                var e = Ui.Box($"Card{c + 1}");
                e.style.position = Position.Absolute;
                e.style.width = CardW; e.style.height = CardH;
                e.style.backgroundColor = Ui.Paper;
                Ui.Radius(e, 28);
                Ui.Border(e, 5, Ui.Blue);
                Ui.Center(e, FlexDirection.Row);
                Ui.Pad(e, 16, 24);
                var grip = Ui.Text("⠿", 36, Ui.Gray);
                grip.style.marginRight = 8;
                grip.pickingMode = PickingMode.Ignore;
                e.Add(grip);
                cardLabels[c] = Ui.Words(Ui.Text("", Ui.Small, Ui.Ink, true));
                cardLabels[c].style.flexShrink = 1;
                cardLabels[c].pickingMode = PickingMode.Ignore;
                e.Add(cardLabels[c]);
                e.RegisterCallback<PointerDownEvent>(ev => OnDown(card, ev));
                e.RegisterCallback<PointerMoveEvent>(ev => OnMove(card, ev));
                e.RegisterCallback<PointerUpEvent>(ev => OnUp(card, ev));
                e.RegisterCallback<PointerCaptureOutEvent>(_ => OnCaptureLost(card));
                cards[c] = e;
                boardArea.Add(e);
            }
            board.Add(boardArea);
            board.Add(Ui.Gap(10));
            var row = Ui.Row();
            resetButton = Ui.Btn(Txt.Reset, ResetAll, Ui.Kind.Secondary, Ui.Body, 380);
            confirmButton = Ui.Btn(Txt.Confirm, () => ConfirmPressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 380);
            row.Add(resetButton); row.Add(confirmButton);
            board.Add(row);
            Root.Add(board);

            // H-8 / H-9
            result = Ui.Box("H-8");
            result.style.flexGrow = 1;
            Ui.Center(result);
            resultTitle = Ui.Text("", 88, Ui.Green, true);
            result.Add(resultTitle);
            result.Add(Ui.Gap(30));
            resultLists = Ui.Row();
            resultLists.style.alignItems = Align.FlexStart;
            result.Add(resultLists);
            result.Add(Ui.Gap(30));
            resultNote = Ui.Text(Txt.OrderRemember, Ui.Body, Ui.Ink, true);
            result.Add(resultNote);
            result.Add(Ui.Gap(40));
            result.Add(Ui.Btn(Txt.Next, () => NextPressed?.Invoke(), Ui.Kind.Primary, 64, 420, 160));
            Root.Add(result);

            ShowPart(0);
        }

        static float SlotX(int i) => 20f + i * (CardW + 40f);

        void ShowPart(int part)
        {
            Ui.Show(intro, part == 0);
            Ui.Show(board, part == 1);
            Ui.Show(result, part == 2);
        }

        // ───────── H-0 ─────────
        public void ShowIntro(string situation)
        {
            Ui.SetText(introSituation, situation);
            ShowPart(0);
        }

        // ───────── H-1 ─────────
        public void StartBoard(string situation, List<string> correctOrderCards, int[] hand)
        {
            cardTexts = correctOrderCards;
            Ui.SetText(boardTitle, situation + Txt.OrderSuffix);
            for (int k = 0; k < 3; k++)
            {
                int card = hand[k];
                cardHome[card] = k;
                // 긴 카드(「금감원 개인정보노출자 사고예방시스템에 등록」 23자)는 4줄이 되어 칸을 넘으므로 글자를 한 단계 줄인다.
                cardLabels[card].style.fontSize = Ui.F(correctOrderCards[card].Length > 18 ? Ui.Tiny + 4 : Ui.Small);
                Ui.SetText(cardLabels[card], correctOrderCards[card]);
            }
            ResetAllSilently();
            ShowPart(1);
        }

        void ResetAll()
        {
            ResetAllSilently();
            Touched?.Invoke();
        }

        void ResetAllSilently()
        {
            for (int i = 0; i < 3; i++) { slotCard[i] = -1; cardSlot[i] = -1; }
            dragCard = -1; dragging = false; hoverSlot = -1;
            for (int c = 0; c < 3; c++) SnapTo(c, Home(c), true);
            RefreshBoard();
        }

        Vector2 Home(int card) => new Vector2(SlotX(cardHome[card]), HomeY);
        Vector2 SlotPos(int slot) => new Vector2(SlotX(slot), SlotY);
        Vector2 Rest(int card) => cardSlot[card] >= 0 ? SlotPos(cardSlot[card]) : Home(card);

        void SnapTo(int card, Vector2 pos, bool instant)
        {
            tweenTarget[card] = pos;
            if (instant)
            {
                cards[card].style.left = pos.x;
                cards[card].style.top = pos.y;
            }
        }

        /// <summary>매 프레임 호출. 카드가 제자리로 미끄러져 돌아가는 움직임(H-4).</summary>
        public void Tick(float dt)
        {
            for (int c = 0; c < 3; c++)
            {
                if (dragging && c == dragCard) continue;
                var e = cards[c];
                float x = e.resolvedStyle.left, y = e.resolvedStyle.top;
                if (float.IsNaN(x) || float.IsNaN(y)) continue;
                var cur = new Vector2(x, y);
                var next = Vector2.Lerp(cur, tweenTarget[c], 1f - Mathf.Exp(-18f * dt));
                if ((next - tweenTarget[c]).sqrMagnitude < 0.5f) next = tweenTarget[c];
                e.style.left = next.x; e.style.top = next.y;
            }
        }

        void OnDown(int card, PointerDownEvent ev)
        {
            if (dragCard >= 0) return;
            Touched?.Invoke();
            dragCard = card;
            dragPointer = ev.pointerId;
            dragging = false;
            dragStart = ToBoard(ev.position);
            var e = cards[card];
            grabOffset = dragStart - new Vector2(e.resolvedStyle.left, e.resolvedStyle.top);
            e.CapturePointer(ev.pointerId);
            ev.StopPropagation();
        }

        void OnMove(int card, PointerMoveEvent ev)
        {
            if (card != dragCard || ev.pointerId != dragPointer) return;
            var p = ToBoard(ev.position);
            if (!dragging && (p - dragStart).magnitude > DragThreshold)
            {
                dragging = true; // H-2
                cards[card].BringToFront();
                cards[card].style.scale = new StyleScale(new Scale(new Vector3(1.06f, 1.06f, 1f)));
            }
            if (!dragging) return;
            var pos = p - grabOffset;
            cards[card].style.left = pos.x;
            cards[card].style.top = pos.y;
            hoverSlot = SlotUnder(pos + new Vector2(CardW / 2f, CardH / 2f));
            RefreshBoard();
        }

        void OnUp(int card, PointerUpEvent ev)
        {
            if (card != dragCard || ev.pointerId != dragPointer) return;
            var e = cards[card];
            int pointer = ev.pointerId;
            if (dragging)
            {
                if (hoverSlot >= 0) PlaceInto(card, hoverSlot);   // H-3 / H-10
                else SnapTo(card, Rest(card), false);              // H-4 제자리로
            }
            else
            {
                // 누르기: 남은 카드 → 첫 빈 칸 / 놓인 카드 → 제자리(한 장만 빼기)
                if (cardSlot[card] >= 0) Unplace(card);
                else
                {
                    int empty = Array.IndexOf(slotCard, -1);
                    if (empty >= 0) PlaceInto(card, empty);
                }
            }
            EndDrag(); // dragCard = -1 이 된 뒤에 놓아야 PointerCaptureOut 이 다시 처리하지 않는다
            if (e.HasPointerCapture(pointer)) e.ReleasePointer(pointer);
        }

        void OnCaptureLost(int card)
        {
            if (card != dragCard) return;
            if (dragging) SnapTo(card, Rest(card), false);
            EndDrag();
        }

        void EndDrag()
        {
            if (dragCard >= 0) cards[dragCard].style.scale = new StyleScale(new Scale(Vector3.one));
            dragCard = -1; dragPointer = -1; dragging = false; hoverSlot = -1;
            RefreshBoard();
            Touched?.Invoke();
        }

        void PlaceInto(int card, int slot)
        {
            int from = cardSlot[card];
            int other = slotCard[slot];
            if (other == card) { SnapTo(card, SlotPos(slot), false); return; }
            if (from >= 0) slotCard[from] = -1;
            if (other >= 0)
            {
                // H-10 바꾸기: 원래 있던 카드는 새 카드가 있던 자리로
                cardSlot[other] = from;
                if (from >= 0) slotCard[from] = other;
                SnapTo(other, Rest(other), false);
            }
            slotCard[slot] = card;
            cardSlot[card] = slot;
            SnapTo(card, SlotPos(slot), false);
        }

        void Unplace(int card)
        {
            int s = cardSlot[card];
            if (s >= 0) slotCard[s] = -1;
            cardSlot[card] = -1;
            SnapTo(card, Home(card), false);
        }

        int SlotUnder(Vector2 center)
        {
            for (int i = 0; i < 3; i++)
            {
                var r = new Rect(SlotX(i), SlotY, CardW, CardH);
                if (r.Contains(center)) return i;
            }
            return -1;
        }

        Vector2 ToBoard(Vector3 panelPos) => boardArea.WorldToLocal(new Vector2(panelPos.x, panelPos.y));

        void RefreshBoard()
        {
            int placed = 0;
            for (int i = 0; i < 3; i++) if (slotCard[i] >= 0) placed++;
            for (int i = 0; i < 3; i++)
            {
                bool hover = dragging && hoverSlot == i;
                bool filled = slotCard[i] >= 0 && slotCard[i] != dragCard;
                var s = slotBoxes[i];
                Color bg = hover ? (filled ? new Color(1f, 0.85f, 0.7f) : Ui.BlueSoft) : new Color(1f, 1f, 1f, 0.6f);
                s.style.backgroundColor = bg;
                Ui.Border(s, hover ? 8 : 4, hover ? (filled ? Ui.Orange : Ui.Blue) : new Color(0f, 0f, 0f, 0.25f));
                Ui.Show(slotHints[i], hover && filled);
                slotHints[i].style.backgroundColor = Ui.Orange;
                Ui.Radius(slotHints[i], 14); Ui.Pad(slotHints[i], 4, 14);
            }
            for (int c = 0; c < 3; c++)
            {
                // 카드가 떠나 있는 제자리는 점선 대신 흐린 테두리로 표시
                homeBoxes[cardHome[c]].style.opacity = cardSlot[c] >= 0 || (dragging && dragCard == c) ? 1f : 0f;
            }
            Ui.Enable(resetButton, placed > 0);
            Ui.Enable(confirmButton, placed == 3);
        }

        // ───────── H-8 / H-9 ─────────
        public void ShowResult(bool correct, int[] placed)
        {
            resultTitle.text = correct ? "○ " + Txt.OrderRight : "× " + Txt.OrderDiff;
            resultTitle.style.color = correct ? Ui.Green : Ui.Orange;
            resultLists.Clear();
            if (!correct) resultLists.Add(OrderList(Txt.MyOrder, placed, Ui.Orange));
            resultLists.Add(OrderList(Txt.RightOrder, new[] { 0, 1, 2 }, Ui.Green));
            Ui.Show(resultNote, true);
            ShowPart(2);
        }

        VisualElement OrderList(string title, int[] order, Color accent)
        {
            var box = Ui.Card(Ui.Paper, 28, 26, 40);
            box.style.marginLeft = 20; box.style.marginRight = 20;
            box.style.width = 760;
            Ui.Border(box, 5, accent);
            var t = Ui.Text(title, Ui.Small, accent, true);
            t.style.unityTextAlign = TextAnchor.MiddleLeft;
            box.Add(t);
            for (int i = 0; i < order.Length; i++)
            {
                string text = order[i] >= 0 && order[i] < cardTexts.Count ? cardTexts[order[i]] : "-";
                var l = Ui.Words(Ui.Text("", Ui.Small + 4, Ui.Ink));
                l.style.unityTextAlign = TextAnchor.MiddleLeft;
                l.style.marginTop = 14;
                box.Add(l);
                Ui.SetText(l, $"{i + 1}. {text}");
            }
            return box;
        }
    }
}
