using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Project.Meta;
using Metric = Project.Meta.EventProgress.Metric;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Project.UI
{
    // The save owns progression; a Home session only remembers visual state.
    public sealed class EventPreviewScreen : MonoBehaviour
    {
        public enum Page { Quest, Spin, Lucky }

        public sealed class Session
        {
            internal int MultiplierIndex;
            internal int WheelAngle;
            internal int LastSeenClover;
            internal string EventDay;
        }

        EventProgress Progress => SaveSystem.Current.Events;
        static readonly int[] Multipliers = { 1, 2, 5, 10, 20 };
        static readonly int[] WheelPoints = { 50, 100, 1000, 200, 500, 300 };
        static readonly int[] QuestMilestones = { 20, 40, 60, 80, 100 };
        enum Currency { Gold, Gems, MythicStones }

        readonly struct Reward
        {
            internal readonly Currency Type;
            internal readonly int Amount;
            internal Reward(Currency type, int amount) { Type = type; Amount = amount; }
            internal string Icon => Type == Currency.Gold ? "gold" : Type == Currency.Gems ? "gem" : "stone";
            internal string Label => Amount == 1 && Type == Currency.MythicStones
                ? "1 Mythic Stone" : $"{Amount:N0} {CurrencyLabel(Type)}";
        }

        static readonly int[] SpinMilestones = BuildSpinMilestones();
        static readonly int[] LuckyMilestones = BuildLuckyMilestones();

        static int[] BuildSpinMilestones()
        {
            var points = new int[30];
            for (int i = 0; i < points.Length; i++)
                points[i] = i < 10 ? (i + 1) * 100 : 1000 + (i - 9) * 200;
            return points;
        }

        static int[] BuildLuckyMilestones()
        {
            var points = new List<int>();
            for (int band = 1; band <= 5; band++)
            {
                int end = band * 1000;
                for (int pointsInBand = end - 1000 + band * 100; pointsInBand < end; pointsInBand += band * 100)
                    points.Add(pointsInBand);
                points.Add(end);
            }
            return points.ToArray();
        }

        static string CurrencyLabel(Currency currency) => currency == Currency.MythicStones ? "Mythic Stones" : currency.ToString();

        static Reward EventReward(int index, int points, bool spin)
        {
            if (points == 5000) return new Reward(Currency.MythicStones, spin ? 15 : 10);
            int tier = (points - 1) / 1000;
            if (index % 5 == 4) return new Reward(Currency.MythicStones, 1 + tier);
            if (index % 2 == 1) return new Reward(Currency.Gems, 10 + tier * 10);
            return new Reward(Currency.Gold, 500 + tier * 500);
        }

        static Reward QuestChestReward(int tab, int index)
        {
            int scale = tab == 0 ? 1 : tab == 1 ? 3 : 5;
            if (index == Quests[tab].Length - 1)
                return new Reward(Currency.MythicStones, scale * 3);
            if ((index + 1) % 3 == 2)
                return new Reward(Currency.MythicStones, scale);
            if ((index + 1) % 3 == 1)
                return new Reward(Currency.Gems, scale * 20);
            return new Reward(Currency.Gold, scale * 1000);
        }

        static readonly (string Name, Metric Metric, int Target)[][] Quests =
        {
            new[] { ("Craft a Relic", Metric.Relics, 1), ("Win waves", Metric.Waves, 5), ("Roll in battle", Metric.Rolls, 10),
                ("Defeat enemies", Metric.Enemies, 100), ("Collect Clover", Metric.Clover, 100) },
            new[] { ("Win waves", Metric.Waves, 15), ("Craft Relics", Metric.Relics, 5), ("Roll in battle", Metric.Rolls, 40),
                ("Defeat enemies", Metric.Enemies, 500), ("Collect Clover", Metric.Clover, 300) },
            new[] { ("First victory", Metric.Victories, 1), ("Win 100 waves", Metric.Waves, 100), ("Collect Clover", Metric.Clover, 1000) }
        };
        static readonly Color Ink = new(.075f, .065f, .13f);
        static readonly Color Panel = new(.19f, .16f, .28f);
        static readonly Color Gold = new(1f, .82f, .38f);
        static readonly Color Green = new(.43f, .87f, .47f);
        static readonly Color Pink = new(1f, .53f, .8f);
        static readonly Color PondPanel = new(.035f, .22f, .26f, .9f);

        RectTransform safe, layout, wheel, modal, modalPanel, questBody;
        Page page;
        string ThemePath => "Theme/" + page.ToString().ToLowerInvariant() + "/";
        Session state;
        Text wallet, feedback, multiplier, spinPrice, spinStage, balanceLabel, luckyStage, spinAvailability;
        RectTransform trail;
        Image trailMarker, pointer;
        Image spinFill;
        Button spin, less, more, back, claimAll, spinClaim;
        readonly Text[] wheelLabels = new Text[WheelPoints.Length];
        readonly Text[] lilyLabels = new Text[LuckyMilestones.Length];
        readonly Image[] lilies = new Image[LuckyMilestones.Length];
        readonly Button[] questTabs = new Button[Quests.Length];
        int questTab;
        bool spinning;
        int spinPointsInFlight;
        float nextResetCheck;
        string displayedEventDay, displayedQuestPeriod;

        public static void Show(Transform home, Page page, Session session)
        {
            var existing = home.Find(nameof(EventPreviewScreen));
            if (existing) return;
            var root = Box(home, nameof(EventPreviewScreen), Vector2.zero, Vector2.zero, Ink).rectTransform;
            Stretch(root);
            var screen = root.gameObject.AddComponent<EventPreviewScreen>();
            screen.state = session;
            screen.Build(page);
        }

        void Build(Page page)
        {
            this.page = page;
            if (page != Page.Quest) SyncEventDay(DateTime.UtcNow);
            var background = Picture(transform, page.ToString().ToLowerInvariant() + "-bg", 0, 0, 0);
            if (background.sprite)
            {
                Stretch(background.rectTransform);
                var cover = background.gameObject.AddComponent<AspectRatioFitter>();
                cover.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
                cover.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            }

            safe = Rect(transform, "Safe area", Vector2.zero, Vector2.zero);SafeAreaRoot.Attach(safe);
            layout = Rect(safe, page + " layout", Vector2.zero, new Vector2(1125, 2436));
            back = ScreenChrome.Back(layout, new Vector2(-478, 1120), Close);
            Surface(layout, "Balance backing", new Vector2(0, 1092), new Vector2(790, 72), page == Page.Lucky ? PondPanel : Panel);
            balanceLabel = Label(layout, "", 0, 1092, 742, 56, 32, Gold);
            UpdateBalanceLabel();
            string title = page == Page.Lucky ? "LUCKY REWARD" : page == Page.Spin ? "SPIN!" : "QUEST";
            ScreenChrome.Title(layout, title, new Vector2(0, 940), 890,
                page == Page.Spin ? ScreenChrome.Banner.Buff : ScreenChrome.Banner.Screen);
            switch (page)
            {
                case Page.Quest: BuildQuest(); break;
                case Page.Spin: BuildSpin(); break;
                case Page.Lucky: BuildLucky(); break;
            }
            LateUpdate();
        }

        void SyncEventDay(DateTime utc)
        {
            if (string.CompareOrdinal(EventProgress.PeriodKey(0, utc), Progress.EventDay) > 0)
                SaveSystem.Transact(save => save.Events.EnsureEventDay(utc));
            displayedEventDay = Progress.EventDay;
            if (state.EventDay != null && state.EventDay != displayedEventDay) state.LastSeenClover = 0;
            state.EventDay = displayedEventDay;
        }

        void Update()
        {
            if (Time.unscaledTime < nextResetCheck || spinning || modal) return;
            nextResetCheck = Time.unscaledTime + 1;
            var utc = DateTime.UtcNow;
            if (page == Page.Quest)
            {
                if (displayedQuestPeriod != EventProgress.PeriodKey(questTab, utc)) DrawQuest();
                return;
            }

            string previous = displayedEventDay;
            SyncEventDay(utc);
            if (previous == displayedEventDay) return;
            if (page == Page.Spin) UpdateSpin();
            else
            {
                UpdateLucky();
                PlaceTrailMarker(Progress.Clover);
            }
        }

        void LateUpdate()
        {
            if (Screen.width < 1 || Screen.height < 1) return;

            layout.localScale = Vector3.one * Mathf.Min(safe.rect.width / 1125, safe.rect.height / 2436);
            if (modalPanel) modalPanel.localScale = layout.localScale;
        }

        void Close()
        {
            if (spinning) return;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        void BuildSpin()
        {
            Label(layout, $"+{EventProgress.BoneCoinsPerWave} Bone Coin per wave won", 0, 797, 720, 58, 38, Gold, body: true);
            ScreenChrome.Round(layout, "info", "navy", new Vector2(478, 1120), 104, () =>
                Guide("Spin! Guide", $"Win a wave to earn {EventProgress.BoneCoinsPerWave} Bone Coin.\n\nSpend Bone Coin to spin once and earn points toward milestones.\n\n×2 costs 100 Bone Coin and doubles every slice's points.\n\nMilestones reset daily at 00:00 UTC+7. Unspent Bone Coin carries over."));
            Surface(layout, "Progress", new Vector2(0, 565), new Vector2(1000, 290), Panel);
            spinStage = Label(layout, "", 0, 646, 920, 75, 48, Pink);
            spinFill = Meter(layout, 0, 565, 870, Pink);
            Action(layout, "Reward Preview", -234, 479, 438, 90, ShowPrizes);
            spinClaim = Action(layout, "Claim rewards", 234, 479, 438, 90, ClaimSpin, true); ClaimIcon(spinClaim, 70);

            wheel = Rect(layout, "Wheel", new Vector2(0, 20), Vector2.one * 780);
            Picture(wheel, "wheel", 0, 0, 780);
            for (int i = 0; i < WheelPoints.Length; i++)
            {
                float radians = i * 60 * Mathf.Deg2Rad;
                wheelLabels[i] = Label(wheel, "", Mathf.Sin(radians) * 250, Mathf.Cos(radians) * 250,
                    220, 100, 60, Ink);
            }
            SetWheelAngle(state.WheelAngle);
            Picture(layout, "bone", 0, 20, 170);
            pointer = Picture(layout, ThemePath + "pointer", 0, 417, 135);
            if (!pointer.sprite) pointer.sprite = Resources.Load<Sprite>("EventPreview/pointer");
            pointer.enabled = pointer.sprite;

            Picture(layout, "bone", -220, -450, 90);
            wallet = Label(layout, "", 55, -450, 470, 90, 51, Gold);
            less = Action(layout, "−", -260, -590, 115, 112, () => ChangeMultiplier(-1)); BattleUiSkin.Icon(less, "Glyphs/minus", true);
            more = Action(layout, "+", 260, -590, 115, 112, () => ChangeMultiplier(1));
            multiplier = Label(layout, "", 0, -590, 385, 90, 52);
            spin = Action(layout, "", 0, -790, 770, 142, () => StartCoroutine(Spin()), true);
            spinPrice = spin.GetComponentInChildren<Text>();
            feedback = Label(layout, "", 0, -927, 950, 100, 49, Gold);
            spinAvailability = Label(layout, "", 0, -688, 760, 48, 34, Gold, body: true);
            UpdateSpin();
        }

        void SetWheelAngle(float angle)
        {
            wheel.localRotation = Quaternion.Euler(0, 0, angle);
            var upright = Quaternion.Euler(0, 0, -angle);
            foreach (var label in wheelLabels)
                label.rectTransform.localRotation = upright;
        }

        void ChangeMultiplier(int delta)
        {
            state.MultiplierIndex = Mathf.Clamp(state.MultiplierIndex + delta, 0, Multipliers.Length - 1);
            UpdateSpin();
        }

        void UpdateSpin()
        {
            int factor = Multipliers[state.MultiplierIndex];
            int cost = 50 * factor;
            multiplier.text = $"×{factor} Rewards";
            wallet.text = $"{Progress.Bones:N0} Bone Coin";
            spinPrice.text = $"Spin! · {cost:N0} Bone Coin";
            int missing = cost - Progress.Bones;
            spinAvailability.text = !spinning && missing > 0 ? $"Need {missing:N0} more Bone Coin" : "";
            back.interactable = !spinning;
            spin.interactable = !spinning && Progress.Bones >= cost;
            less.interactable = !spinning && state.MultiplierIndex > 0;
            more.interactable = !spinning && state.MultiplierIndex < Multipliers.Length - 1;
            for (int i = 0; i < WheelPoints.Length; i++)
                wheelLabels[i].text = (WheelPoints[i] * factor).ToString("N0");

            int displayedPoints = Progress.SpinPoints - spinPointsInFlight;
            int next = NextMilestone(SpinMilestones, displayedPoints, out int reached);
            spinStage.text = reached == SpinMilestones.Length
                ? $"Stage {reached}/{SpinMilestones.Length}  ·  {displayedPoints:N0} pts"
                : $"Stage {reached}/{SpinMilestones.Length}  ·  {displayedPoints:N0} / {next:N0} pts";
            SetMeter(spinFill, (float)displayedPoints / next);
            spinClaim.interactable = !spinning && HasRewards(SpinMilestones, Progress.SpinPoints, Progress.SpinClaimed);
        }

        static int NextMilestone(int[] milestones, int points, out int reached)
        {
            reached = 0;
            while (reached < milestones.Length && points >= milestones[reached]) reached++;
            return milestones[Mathf.Min(reached, milestones.Length - 1)];
        }

        static bool HasRewards(int[] milestones, int points, List<int> claimed)
        {
            for (int i = 0; i < milestones.Length && milestones[i] <= points; i++)
                if (!claimed.Contains(i)) return true;
            return false;
        }

        IEnumerator Spin()
        {
            int factor = Multipliers[state.MultiplierIndex];
            int cost = 50 * factor;
            if (spinning || Progress.Bones < cost) yield break;
            int slice = UnityEngine.Random.Range(0, WheelPoints.Length);
            int earned = WheelPoints[slice] * factor;
            if (!SaveSystem.Transact(save => save.Events.TrySpin(cost, earned, DateTime.UtcNow)))
            {
                feedback.text = "Could not save. Try again.";
                UpdateSpin();
                yield break;
            }
            spinning = true;
            spinPointsInFlight = earned;
            int start = state.WheelAngle;
            int landing = slice * 60;
            int end = start + 1440 + (landing - start + 360) % 360;
            state.WheelAngle = landing;
            feedback.text = "Spinning…";
            UpdateSpin();

            const float duration = 2.35f;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1 - Mathf.Pow(1 - t, 4);
                float rotation = Mathf.Lerp(start, end, eased);
                SetWheelAngle(rotation);
                pointer.rectTransform.localRotation = Quaternion.Euler(0, 0,
                    -14 * Mathf.Pow(1 - t, .55f) * Mathf.Sin(rotation * Mathf.Deg2Rad * 6));
                yield return null;
            }
            SetWheelAngle(landing);
            pointer.rectTransform.localRotation = Quaternion.identity;
            spinPointsInFlight = 0;
            spinning = false;
            UpdateSpin();
            feedback.text = $"+{earned:N0} points";
            StartCoroutine(Pulse(feedback.rectTransform));
            StartCoroutine(Pulse(wheelLabels[slice].rectTransform));
            StartCoroutine(Pulse(spinStage.rectTransform));
            if (SharedSettings.EffectsEnabled)
            {
                var arc = Picture(layout, ThemePath + "arc", 0, 381, 300);
                StartCoroutine(FadeEffect(arc, .46f, .72f, Vector2.up * 36));
            }
        }

        void ShowPrizes()
        {
            if (spinning) return;
            var panel = OpenModal("Reward Preview");
            float height = SpinMilestones.Length * 146 + 20;
            var list = Scroll(panel, "Spin prizes", 0, -65, 850, 1270, 850, height, false);
            for (int i = 0; i < SpinMilestones.Length; i++)
            {
                int points = SpinMilestones[i];
                float y = height * .5f - 82 - i * 146;
                var reward = EventReward(i, points, true);
                string status = Progress.SpinClaimed.Contains(i) ? "Claimed" : points <= Progress.SpinPoints ? "Ready" : $"Stage {i + 1}";
                Surface(list, "Prize", new Vector2(0, y), new Vector2(830, 130), Ink);
                Label(list, $"{points:N0} pts", -250, y, 260, 90, 46, Pink);
                Picture(list, reward.Icon, -50, y, 87);
                Label(list, reward.Label, 185, y + 24, 415, 65, 43);
                Label(list, status, 185, y - 34, 415, 49, 32, points <= Progress.SpinPoints ? Green : Color.white);
            }
        }

        // Icon nhan thuong dung chung (Glyphs/claim-reward), dat sat mep trai nut.
        // 3 trang thai nhiem vu, mau tuoi va KHAC NHAU (truoc day In progress va Claimed cung xam):
        // Ready = xanh la + icon ruong; In progress = xanh duong sang; Claimed = nen toi + dau tick, ca the mo di.
        // Khong tat interactable (tat thi DimWhenDisabled lai to xam ca hai); nut chua san sang chi khong lam gi.
        static void QuestState(Image card, Button button, bool ready, bool claimed)
        {
            var face = button.targetGraphic as Image;
            if (face) BattleUiSkin.Skin(face, ready ? BattleUiSkin.Green : claimed ? BattleUiSkin.Navy : BattleUiSkin.Blue);
            var label = button.GetComponentInChildren<Text>();
            if (label) label.color = claimed ? new Color(1f, .86f, .35f) : Color.white;
            if (ready) { ClaimIcon(button, 74); button.gameObject.AddComponent<QuestReadyPulse>(); }
            if (claimed)
            {
                var tick = new GameObject("ClaimedTick", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                tick.transform.SetParent(button.transform, false);
                tick.sprite = Resources.Load<Sprite>("Badges/check"); tick.preserveAspect = true; tick.raycastTarget = false;
                var r = tick.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, .5f);
                r.anchoredPosition = new Vector2(14, 0); r.sizeDelta = Vector2.one * 60;
                var group = card.GetComponent<CanvasGroup>() ?? card.gameObject.AddComponent<CanvasGroup>();
                group.alpha = .62f;
            }
        }

        sealed class QuestReadyPulse : MonoBehaviour
        {
            void Update() { float s = 1f + .04f * Mathf.Sin(Time.unscaledTime * 6f); transform.localScale = new Vector3(s, s, 1); }
        }

        static void ClaimIcon(Button button, float size)
        {
            var icon = new GameObject("ClaimIcon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(button.transform, false);
            icon.sprite = Resources.Load<Sprite>("Glyphs/claim-reward");
            icon.preserveAspect = true; icon.raycastTarget = false;
            var r = icon.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, .5f);
            r.anchoredPosition = new Vector2(size * .25f, 0); r.sizeDelta = Vector2.one * size;
        }

        void ClaimSpin()
        {
            ClaimMilestones(SpinMilestones, true);
            UpdateSpin();
        }

        void BuildLucky()
        {
            Surface(layout, "Clover hint", new Vector2(0, 797), new Vector2(720, 65), PondPanel);
            Label(layout, "Roll in battle to earn Clover", 0, 797, 680, 58, 38, Gold, body: true);
            ScreenChrome.Round(layout, "info", "navy", new Vector2(478, 1120), 104, () =>
                Guide("Lucky Reward Guide", "Roll during battle to earn Clover.\n\nCommon +3   •   Rare +9\nEpic +36   •   Legendary +180\n\nReach the milestones and tap Claim All.\n\nClover and milestones reset daily at 00:00 UTC+7."));
            Surface(layout, "Trail header", new Vector2(0, 245), new Vector2(940, 80), PondPanel);
            luckyStage = Label(layout, "", 0, 245, 900, 80, 45);
            float trailWidth = LuckyMilestones.Length * 330f;
            trail = Scroll(layout, "Lucky trail", 0, -22, 1020, 420, trailWidth, 420, true);
            for (int i = 0; i < LuckyMilestones.Length; i++)
            {
                var prize = EventReward(i, LuckyMilestones[i], false);
                float x = -trailWidth * .5f + (i + .5f) * 330;
                Surface(trail, "Prize backing", new Vector2(x, 63), new Vector2(290, 188), PondPanel);
                Picture(trail, prize.Icon, x, 105, 115);
                Label(trail, prize.Label, x, 24, 264, 64, 39);
                lilies[i] = Picture(trail, "lily", x, -78, 174);
                lilyLabels[i] = Label(trail, "", x, -157, 300, 65, 36);
                lilyLabels[i].gameObject.AddComponent<Outline>().effectDistance = new Vector2(3, -3);
            }

            trailMarker = Picture(trail, "lucky", 0, -52, 86);
            PlaceTrailMarker(state.LastSeenClover);
            Surface(layout, "Clover backing", new Vector2(0, -350), new Vector2(540, 118), PondPanel);
            Picture(layout, "lucky", -175, -350, 100);
            wallet = Label(layout, "", 64, -350, 365, 110, 65, Green);
            claimAll = Action(layout, "Claim All", 0, -510, 660, 135, ClaimLucky, true); ClaimIcon(claimAll, 104);
            feedback = Label(layout, "", 0, -650, 1000, 100, 43, Gold);
            UpdateLucky();
            NextMilestone(LuckyMilestones, state.LastSeenClover, out int previous);
            NextMilestone(LuckyMilestones, Progress.Clover, out int reached);
            if (reached > previous) StartCoroutine(HopTo(reached - 1));
            else if (reached > 0)
                trail.parent.GetComponent<ScrollRect>().horizontalNormalizedPosition = TrailScroll(MarkerPosition(reached - 1).x);
            state.LastSeenClover = Progress.Clover;
        }

        void ClaimLucky()
        {
            ClaimMilestones(LuckyMilestones, false);
            UpdateLucky();
        }

        void ClaimMilestones(int[] milestones, bool spinReward)
        {
            var rewards = new List<Reward>();
            bool saved = SaveSystem.Transact(save =>
            {
                var progress = save.Events;
                if (progress.EnsureEventDay(DateTime.UtcNow)) return true;
                var claimed = spinReward ? progress.SpinClaimed : progress.LuckyClaimed;
                int points = spinReward ? progress.SpinPoints : progress.Clover;
                for (int i = 0; i < milestones.Length && milestones[i] <= points; i++)
                {
                    if (claimed.Contains(i)) continue;
                    var reward = EventReward(i, milestones[i], spinReward);
                    claimed.Add(i);
                    Deposit(save, reward);
                    rewards.Add(reward);
                }
                return rewards.Count > 0;
            });
            if (saved && rewards.Count > 0) ShowRewards($"{rewards.Count} Milestone Rewards", rewards);
            else if (!saved && rewards.Count > 0) feedback.text = "Could not save. Try again.";
        }

        void UpdateLucky()
        {
            wallet.text = $"{Progress.Clover:N0} Clover";
            int next = NextMilestone(LuckyMilestones, Progress.Clover, out int reached);
            string destination = reached == LuckyMilestones.Length ? "COMPLETE" : $"{next - Progress.Clover:N0} CLOVER TO NEXT";
            luckyStage.text = $"CLOVER TRAIL  ·  {reached}/{LuckyMilestones.Length}  ·  {destination}";
            for (int i = 0; i < LuckyMilestones.Length; i++)
            {
                bool claimed = Progress.LuckyClaimed.Contains(i);
                bool ready = Progress.Clover >= LuckyMilestones[i];
                bool nextUp = i == reached;
                lilyLabels[i].text = $"{LuckyMilestones[i]:N0}  ·  " + (claimed ? "Claimed" : ready ? "Ready" : nextUp ? "Next" : "Clover");
                lilyLabels[i].color = ready && !claimed ? Green : nextUp ? Gold : Color.white;
                lilies[i].color = claimed ? Color.gray : ready || nextUp ? Color.white : new Color(.65f, .65f, .65f);
            }
            claimAll.interactable = HasRewards(LuckyMilestones, Progress.Clover, Progress.LuckyClaimed);
        }

        void PlaceTrailMarker(int points)
        {
            NextMilestone(LuckyMilestones, points, out int reached);
            trailMarker.enabled = reached > 0 && trailMarker.sprite;
            if (reached > 0) trailMarker.rectTransform.anchoredPosition = MarkerPosition(reached - 1);
        }

        Vector2 MarkerPosition(int index) => lilies[index].rectTransform.anchoredPosition + Vector2.up * 38;

        float TrailScroll(float x) => Mathf.Clamp01((x + trail.sizeDelta.x * .5f - 510) / (trail.sizeDelta.x - 1020));

        IEnumerator HopTo(int index)
        {
            var rect = trailMarker.rectTransform;
            var end = MarkerPosition(index);
            var start = trailMarker.enabled ? rect.anchoredPosition : end + Vector2.left * 145;
            trailMarker.enabled = trailMarker.sprite;
            var scroll = trail.parent.GetComponent<ScrollRect>();
            scroll.StopMovement();
            float scrollStart = scroll.horizontalNormalizedPosition;
            float scrollEnd = TrailScroll(end.x);
            const float duration = .42f;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                rect.anchoredPosition = Vector2.Lerp(start, end, t) + Vector2.up * (95 * Mathf.Sin(Mathf.PI * t));
                scroll.horizontalNormalizedPosition = Mathf.Lerp(scrollStart, scrollEnd, t);
                yield return null;
            }
            rect.anchoredPosition = end;
            scroll.horizontalNormalizedPosition = scrollEnd;
            StartCoroutine(Pulse(lilies[index].rectTransform));
            if (SharedSettings.EffectsEnabled)
                StartCoroutine(ShowRipple(lilies[index].rectTransform.anchoredPosition));
        }

        IEnumerator ShowRipple(Vector2 position)
        {
            var ripple = Picture(trail, ThemePath + "ripple", position.x, position.y, 270);
            ripple.rectTransform.SetSiblingIndex(0);
            yield return Animate(.58f, ripple.rectTransform, t =>
            {
                ripple.rectTransform.localScale = Vector3.one * Mathf.Lerp(.45f, 1.4f, t);
                ripple.color = new Color(.67f, 1f, .93f, .9f * (1 - t));
            });
            if (ripple) Destroy(ripple.gameObject);
        }

        void BuildQuest()
        {
            var names = new[] { "Daily", "Weekly", "Achievement" };
            for (int i = 0; i < names.Length; i++)
            {
                int tab = i;
                questTabs[i] = Action(layout, names[i], (i - 1) * 345, 730, 322, 115, () =>
                {
                    if (questTab == tab) return;
                    questTab = tab;
                    DrawQuest();
                });
                if (i < 2) BattleUiSkin.Icon(questTabs[i], i == 0 ? "Glyphs/daily" : "Glyphs/weekly");
                if (i == 2)
                {
                    var label = questTabs[i].GetComponentInChildren<Text>();
                    label.resizeTextMaxSize = 42;
                    label.fontSize = 42;
                }
            }
            questBody = Rect(layout, "Quest body", Vector2.zero, Vector2.zero);
            DrawQuest();
        }

        void DrawQuest(int justClaimed = -1)
        {
            foreach (Transform child in questBody)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            for (int i = 0; i < questTabs.Length; i++)
                ApplyTheme(questTabs[i], i == questTab);

            int tab = questTab;
            var utc = DateTime.UtcNow;
            string periodKey = displayedQuestPeriod = EventProgress.PeriodKey(tab, utc);
            var period = Progress.Quest(tab, utc);
            string caption = tab == 0 ? "Resets daily at 00:00 UTC+7" :
                tab == 1 ? "Resets Monday at 00:00 UTC+7" : "Lifetime progress";
            Label(questBody, caption, 0, 601, 980, 70, 42, Gold, body: true);

            int stars = period.Claimed.Count * 20;
            int chestCount = Quests[tab].Length;
            int maxPoints = QuestMilestones[chestCount - 1];
            Surface(questBody, "Milestone bar", new Vector2(0, 374), new Vector2(1035, 344), Panel);
            var starLabel = Label(questBody, $"{stars} / {maxPoints} Quest Points", 0, 511, 970, 63, 44, Gold);
            if (justClaimed >= 0) StartCoroutine(Pulse(starLabel.rectTransform));
            SetMeter(Meter(questBody, 0, 444, 900, Gold), (float)stars / maxPoints);
            for (int i = 0; i < chestCount; i++)
            {
                int threshold = QuestMilestones[i];
                float x = (i - (chestCount - 1) * .5f) * 194;
                bool claimed = period.Chests.Contains(threshold);
                var reward = QuestChestReward(tab, i);
                var button = Action(questBody, claimed ? "Taken" : threshold.ToString(),
                    x, 344, 166, 134, () =>
                    {
                        if (!ClaimQuestReward(tab, periodKey, threshold, true, reward)) { DrawQuest(); return; }
                        DrawQuest();
                        ShowRewards("Milestone Chest", new[] { reward });
                    });
                var thresholdLabel = button.GetComponentInChildren<Text>();
                BattleUiSkin.Place(thresholdLabel.rectTransform, Vector2.one * .5f,
                    new Vector2(0, -34), new Vector2(144, 36));
                thresholdLabel.fontSize = thresholdLabel.resizeTextMaxSize = 33;
                var icon = Picture(button.transform, ThemePath + (claimed ? "chest-open" : "chest-closed"), 0, 26, 88);
                if (claimed) icon.color = new Color(.8f, .8f, .8f);
                Label(questBody, reward.Label, x, 247, 180, 55, 30, Gold);
                button.interactable = !claimed && stars >= threshold;
            }
            float top = 195;
            float height = top + 1125;
            var tasks = Scroll(questBody, "Tasks", 0, top - height * .5f, 1040, height, 1040,
                Mathf.Max(height, Quests[questTab].Length * 260 + 20), false);
            float first = tasks.sizeDelta.y * .5f - 136;
            int row = 0;
            var quests = Quests[tab];
            int ProgressOf(int index)
            {
                var task = quests[index];
                int progress = period.Read(task.Metric);
                return task.Metric == Metric.Victories && SaveSystem.Current.HighestLevelUnlocked > 1
                    ? Mathf.Max(progress, 1) : progress;
            }

            var order = Enumerable.Range(0, quests.Length).OrderBy(index =>
                period.Claimed.Contains(index) ? 2 : ProgressOf(index) >= quests[index].Target ? 0 : 1);
            foreach (int index in order)
            {
                var task = quests[index];
                float y = first - row++ * 260;
                int progress = Mathf.Min(ProgressOf(index), task.Target);
                bool claimed = period.Claimed.Contains(index);
                bool ready = !claimed && progress >= task.Target;
                var card = Surface(tasks, "Quest", new Vector2(0, y), new Vector2(1010, 236),
                    ready ? new Color(.18f, .26f, .28f) : Panel);
                Label(card.transform, task.Name, -172, 53, 620, 76, 49);
                string claimText = claimed ? "Claimed" : !ready ? "In progress" : "Add +20";
                var button = Action(card.transform, claimText,
                    340, 45, 272, 101, () =>
                    {
                        if (!ready) return;
                        if (!ClaimQuestReward(tab, periodKey, index, false, default)) { DrawQuest(); return; }
                        DrawQuest(index);
                    }, true);
                QuestState(card, button, ready, claimed);
                Label(card.transform, "+20 Quest Points", -275, -19, 405, 55, 34, Gold);
                SetMeter(Meter(card.transform, 0, -63, 880, Green), (float)progress / task.Target);
                Label(card.transform, $"{progress} / {task.Target}", 0, -98, 880, 38, 30);
                if (index == justClaimed) StartCoroutine(Pulse(card.rectTransform));
            }
        }

        static bool ClaimQuestReward(int tab, string key, int index, bool chest, Reward reward)
        {
            return SaveSystem.Transact(save =>
            {
                var utc = DateTime.UtcNow;
                if (EventProgress.PeriodKey(tab, utc) != key) return false;
                var period = save.Events.Quest(tab, utc, true);
                var claimed = chest ? period.Chests : period.Claimed;
                if (claimed.Contains(index)) return false;
                if (chest)
                {
                    if (period.Claimed.Count * 20 < index) return false;
                }
                else
                {
                    var task = Quests[tab][index];
                    int progress = period.Read(task.Metric);
                    if (task.Metric == Metric.Victories && save.HighestLevelUnlocked > 1) progress = Mathf.Max(1, progress);
                    if (progress < task.Target) return false;
                }
                claimed.Add(index);
                if (chest) Deposit(save, reward);
                return true;
            });
        }

        static void Deposit(SaveData save, Reward reward)
        {
            checked
            {
                switch (reward.Type)
                {
                    case Currency.Gold: save.Gold += reward.Amount; break;
                    case Currency.Gems: save.Gems += reward.Amount; break;
                    case Currency.MythicStones: save.MythicStones += reward.Amount; break;
                }
            }
        }

        void UpdateBalanceLabel()
        {
            var save = SaveSystem.Current;
            balanceLabel.text = $"Gold {save.Gold:N0}  ·  Gems {save.Gems:N0}  ·  Stones {save.MythicStones:N0}";
        }

        void ShowRewards(string title, IEnumerable<Reward> rewards)
        {
            var totals = new int[3];
            foreach (var reward in rewards)
            {
                totals[(int)reward.Type] += reward.Amount;
            }
            UpdateBalanceLabel();
            Color accent = page == Page.Lucky ? Green : page == Page.Spin ? Pink : Gold;
            var panel = OpenModal(title, 1010, page == Page.Lucky ? PondPanel : page == Page.Spin
                ? new Color(.23f, .1f, .27f) : Panel);
            var chest = Picture(panel, ThemePath + "chest-closed", 0, 130, 370);
            var opened = Resources.Load<Sprite>("EventPreview/" + ThemePath + "chest-open");
            var contents = Rect(panel, "Reward contents", Vector2.zero, Vector2.zero);
            int count = Array.FindAll(totals, amount => amount > 0).Length;
            int shown = 0;
            for (int i = 0; i < totals.Length; i++)
            {
                if (totals[i] == 0) continue;
                var reward = new Reward((Currency)i, totals[i]);
                float x = (shown++ - (count - 1) * .5f) * 268;
                var tile = Rect(contents, reward.Icon + " reward", new Vector2(x, -177), new Vector2(258, 220));
                Picture(tile, reward.Icon, 0, 55, 110);
                Label(tile, $"+{reward.Amount:N0}", 0, -33, 240, 64, 56, accent);
                Label(tile, CurrencyLabel(reward.Type), 0, -86, 245, 48, 32);
            }
            Action(panel, "Continue", 0, -387, 590, 112, CloseModal, true);
            StartCoroutine(RevealEventChest(panel, chest, opened, contents));
        }

        IEnumerator RevealEventChest(RectTransform panel, Image chest, Sprite opened, RectTransform contents)
        {
            if (!SharedSettings.EffectsEnabled)
            {
                if (opened) chest.sprite = opened;
                yield break;
            }

            contents.gameObject.SetActive(false);
            var rect = chest.rectTransform;
            Vector2 origin = rect.anchoredPosition;
            bool lucky = page == Page.Lucky;
            bool spin = page == Page.Spin;
            yield return Animate(lucky ? .46f : .37f, rect, t =>
            {
                float wave = Mathf.Sin(Mathf.PI * t);
                rect.anchoredPosition = origin + Vector2.up * (lucky ? 62 * wave : spin ? 26 * wave : 0);
                rect.localRotation = Quaternion.Euler(0, 0, (lucky ? 5 : 12) * (1 - t) * Mathf.Sin(t * (spin ? 27 : 21)));
                rect.localScale = Vector3.one * (1 + (spin ? .12f : .08f) * wave);
            });
            if (!panel || !panel.gameObject.activeInHierarchy) yield break;

            rect.anchoredPosition = origin;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            if (opened) chest.sprite = opened;
            if (!spin)
            {
                var under = Picture(panel, ThemePath + (lucky ? "ripple" : "halo"), 0,
                    lucky ? origin.y - 152 : origin.y + 18, lucky ? 600 : 435);
                under.rectTransform.SetSiblingIndex(rect.GetSiblingIndex());
                StartCoroutine(FadeEffect(under, .65f, .55f, Vector2.zero));
            }
            for (int i = -1; i <= 1; i++)
            {
                var spark = Picture(panel, ThemePath + "spark", i * 105, origin.y + 90 - Mathf.Abs(i) * 20,
                    i == 0 ? 98 : 68);
                StartCoroutine(FadeEffect(spark, .58f, 1, new Vector2(i * 65, 104)));
            }
            if (lucky)
            {
                var drop = Picture(panel, ThemePath + "drop", 85, origin.y + 150, 53);
                StartCoroutine(FadeEffect(drop, .50f, .9f, new Vector2(64, 48)));
            }

            contents.gameObject.SetActive(true);
            var group = contents.gameObject.AddComponent<CanvasGroup>();
            yield return Animate(.29f, contents, t =>
            {
                float remaining = (1 - t) * (1 - t);
                contents.anchoredPosition = Vector2.down * (42 * remaining);
                contents.localScale = Vector3.one * (1 - .12f * remaining);
                group.alpha = t;
            });
        }

        static IEnumerator FadeEffect(Image image, float duration, float opacity, Vector2 travel)
        {
            var rect = image.rectTransform;
            Vector2 origin = rect.anchoredPosition;
            yield return Animate(duration, rect, t =>
            {
                rect.anchoredPosition = origin + travel * t;
                rect.localScale = Vector3.one * Mathf.Lerp(.65f, 1.35f, t);
                image.color = new Color(1, 1, 1, opacity * Mathf.Min(1, t * 8) * (1 - t));
            });
            if (image) Destroy(image.gameObject);
        }

        RectTransform OpenModal(string title, float height = 1600, Color? color = null)
        {
            if (modal) return modalPanel;
            modal = Box(transform, "Modal", Vector2.zero, Vector2.zero, new Color(0, 0, 0, .8f)).rectTransform;
            Stretch(modal);
            var modalSafe = Rect(modal, "Safe area", Vector2.zero, Vector2.zero);
            SafeAreaRoot.Attach(modalSafe);
            var panel = Surface(modalSafe, "Panel", Vector2.zero, new Vector2(995, height), color ?? Panel).rectTransform;
            modalPanel = panel;
            panel.localScale = layout.localScale;
            float titleY = height * .5f - 113;
            ScreenChrome.Title(panel, title, new Vector2(-35, titleY), 725, ScreenChrome.Banner.Section, 120);
            ScreenChrome.Round(panel, "close", "red", new Vector2(423, titleY - 4), 100, CloseModal);
            return panel;
        }

        void CloseModal()
        {
            if (!modal) return;
            var old = modal;
            modal = null;
            modalPanel = null;
            old.gameObject.SetActive(false);
            Destroy(old.gameObject);
        }

        void Guide(string title, string message)
        {
            var panel = OpenModal(title);
            Label(panel, message, 0, 80, 790, 960, 59, body: true);
        }

        static IEnumerator Pulse(RectTransform target)
        {
            float time = 0;
            while (target && time < .35f)
            {
                time += Time.unscaledDeltaTime;
                float scale = 1 + .12f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(time / .35f));
                target.localScale = Vector3.one * scale;
                yield return null;
            }
            if (target) target.localScale = Vector3.one;
        }

        static IEnumerator Animate(float duration, RectTransform target, Action<float> draw)
        {
            float elapsed = 0;
            while (target && target.gameObject.activeInHierarchy)
            {
                float t = Mathf.Clamp01(elapsed / duration);
                draw(t);
                if (t == 1) yield break;
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        static RectTransform Scroll(Transform parent, string name, float x, float y, float width,
            float height, float contentWidth, float contentHeight, bool horizontal)
        {
            var viewport = Box(parent, name, new Vector2(x, y), new Vector2(width, height),
                new Color(0, 0, 0, .01f)).rectTransform;
            viewport.gameObject.AddComponent<RectMask2D>();
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.horizontal = horizontal;
            scroll.vertical = !horizontal;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 75;
            var content = Rect(viewport, "Content", Vector2.zero, new Vector2(contentWidth, contentHeight));
            var anchor = horizontal ? new Vector2(0, .5f) : new Vector2(.5f, 1);
            content.anchorMin = content.anchorMax = content.pivot = anchor;
            content.anchoredPosition = Vector2.zero;
            scroll.content = content;
            return content;
        }

        static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var result = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            result.SetParent(parent, false);
            BattleUiSkin.Place(result, Vector2.one * .5f, position, size);
            return result;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static Image Box(Transform parent, string name, Vector2 position, Vector2 size, Color colour)
        {
            var image = Rect(parent, name, position, size).gameObject.AddComponent<Image>();
            image.color = colour;
            return image;
        }

        static Image Surface(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            var image = Box(parent, name, position, size, color);
            BattleUiSkin.Skin(image, BattleUiSkin.Neutral);
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static Image Meter(Transform parent, float x, float y, float width, Color color)
        {
            var track = Surface(parent, "Meter", new Vector2(x, y), new Vector2(width, 30), Ink);
            track.pixelsPerUnitMultiplier = 3;
            var fill = Surface(track.transform, "Fill", Vector2.zero, Vector2.zero, color);
            fill.pixelsPerUnitMultiplier = 3;
            Stretch(fill.rectTransform);
            fill.rectTransform.offsetMin = new Vector2(4, 3);
            fill.rectTransform.offsetMax = new Vector2(-4, -3);
            return fill;
        }

        static void SetMeter(Image fill, float ratio)
        {
            float amount = Mathf.Clamp01(ratio);
            fill.enabled = amount > 0;
            fill.rectTransform.anchorMax = new Vector2(amount, 1);
            fill.rectTransform.offsetMax = new Vector2(Mathf.Lerp(4, -4, amount), -3);
        }

        Button Action(Transform parent, string text, float x, float y, float width, float height,
            UnityAction click, bool primary = false)
        {
            var image = Box(parent, text, new Vector2(x, y), new Vector2(width, height), Panel);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var label = Label(button.transform, text, 0, 0, width - 30, height, Mathf.RoundToInt(height * .4f));
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(2, -2);
            ScreenChrome.Action(button, primary ? ScreenChrome.Role.Primary : ScreenChrome.Role.Secondary,
                keepLabelContrast: true);
            ApplyTheme(button);
            button.onClick.AddListener(click);
            return button;
        }

        void ApplyTheme(Button button, bool selected = false)
        {
            string path = "EventPreview/" + ThemePath;
            var normal = Resources.Load<Sprite>(path + "button");
            var active = Resources.Load<Sprite>(path + "button-active");
            var disabled = Resources.Load<Sprite>(path + "button-disabled");
            if (!normal || !active || !disabled) return;
            var image = (Image)button.targetGraphic;
            button.transition = Selectable.Transition.None;
            image.overrideSprite = null;
            image.sprite = selected ? active : normal;
            image.color = Color.white;
            image.type = Image.Type.Sliced;
            image.preserveAspect = false;
            var size = image.rectTransform.sizeDelta;
            image.pixelsPerUnitMultiplier = Mathf.Max(normal.rect.height / size.y,
                (normal.border.x + normal.border.z) / (size.x * .7f));
            button.spriteState = new SpriteState { pressedSprite = active, disabledSprite = disabled };
            button.transition = Selectable.Transition.SpriteSwap;
        }

        static Text Label(Transform parent, string text, float x, float y, float width, float height, int size,
            Color? color = null, bool body = false)
        {
            var label = Rect(parent, "Label", new Vector2(x, y), new Vector2(width, height)).gameObject.AddComponent<Text>();
            UiFonts.SetRole(label, body);
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = size;
            label.resizeTextMinSize = Mathf.Min(size, 24);
            label.alignment = TextAnchor.MiddleCenter;
            label.text = text;
            label.color = color ?? Color.white;
            label.raycastTarget = false;
            return label;
        }

        static Image Picture(Transform parent, string icon, float x, float y, float size)
        {
            string resource = icon switch
            {
                "gold" => "HomeChrome/coin",
                "gem" => "Summon/gem",
                _ => "EventPreview/" + icon
            };
            var picture = Box(parent, icon, new Vector2(x, y), Vector2.one * size, Color.white);
            picture.sprite = Resources.Load<Sprite>(resource);
            picture.enabled = picture.sprite;
            picture.preserveAspect = true;
            picture.raycastTarget = false;
            return picture;
        }
    }
}
