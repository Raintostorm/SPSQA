using Project.Battle;
using Project.Data;
using Project.Gacha;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>
    /// Lớp chữ và nút nằm trên trận đấu.
    ///
    /// CHỈ ĐỌC trạng thái rồi vẽ lại. Nó không quyết định gì — bấm nút thì
    /// nó gọi <see cref="BattleFlow.StartWave"/> và để BattleFlow tự lo.
    /// Nếu thấy mình muốn viết luật trận đánh vào đây thì là đang viết nhầm
    /// file: hướng phụ thuộc là UI → LOGIC, không bao giờ ngược lại.
    ///
    /// Mọi object con do BattleHudBuilder dựng lúc chạy lệnh menu, không
    /// phải kéo tay trong Inspector.
    /// </summary>
    public sealed class BattleHud : MonoBehaviour
    {
        [SerializeField] BattleFlow flow;

        [Header("Do BattleHudBuilder gán — không sửa tay")]
        [SerializeField] Text statusLabel;
        [SerializeField] Text allyLabel;
        [SerializeField] Text enemyLabel;
        [SerializeField] Button startButton;
        [SerializeField] Button speedButton;
        [SerializeField] Text speedLabel;
        [SerializeField] RollService roll;
        [SerializeField] Button rollButton;
        [SerializeField] Text coinLabel;
        [Tooltip("Bốn ô số buff, cùng thứ tự với icon trên thanh: " +
                 "máu, sát thương, tốc đánh, chí mạng.")]
        [SerializeField] Text[] buffValues = new Text[4];

        [Tooltip("Nút đổi giữa xem quân ta và xem đội hình địch.")]
        [SerializeField] Button viewEnemyButton;

        [Tooltip("Để trống thì tự tìm trong scene.")]
        [SerializeField] BoardView boards;

        /// <summary>Các mức tốc độ bấm vòng qua lại.</summary>
        static readonly float[] Speeds = { 1f, 2f, 3f };
        public RectTransform RewardTarget(int stat) => stat < 0 ? coinLabel?.rectTransform :
            buffValues != null && stat < buffValues.Length ? buffValues[stat]?.rectTransform : null;
        int speedIndex;

        // Dem lai so cua khung truoc. Gan chuoi vao Text la Unity dung lai
        // ca luoi chu, lam moi frame thi phi — ma so chi doi khi co con chet.
        int shownAlly = -1, shownEnemy = -1;
        RollPanel reel;
        float buffStripWidth;
        Vector4 displayedBuffs = new Vector4(float.NaN,0,0,0);
        GameObject actionDock, dockHint;
        Text rollPrice;

        internal RectTransform LayoutRoot { get; private set; }

        void Start()
        {
            LayoutRoot = new GameObject("Battle safe area", typeof(RectTransform)).GetComponent<RectTransform>();
            LayoutRoot.SetParent(transform, false);
            while (transform.childCount > 1) transform.GetChild(0).SetParent(LayoutRoot, false);
            var safeRoot = SafeAreaRoot.Attach(LayoutRoot);
            MythicFusionPanel.Install(this);
            reel = FindFirstObjectByType<RollPanel>();
            var header=new GameObject("WaveHeader",typeof(RectTransform),typeof(Image));header.transform.SetParent(LayoutRoot,false);header.transform.SetAsFirstSibling();
            BattleUiSkin.Place(header.GetComponent<RectTransform>(),new Vector2(.5f,1-LayoutClass.Top*.25f),Vector2.zero,new Vector2(1060,120));
            BattleUiSkin.Skin(header.GetComponent<Image>(),BattleUiSkin.Navy);header.GetComponent<Image>().raycastTarget=false;
            header.GetComponent<Image>().color=new Color(1,1,1,.7f);
            foreach (var name in new[] { "AllyCount", "EnemyToggle", "Buffs", "Coins", "SpeedButton" })
            {
                var child=LayoutRoot.Find(name);
                if(child){BattleUiSkin.Skin(child.GetComponent<Image>(), BattleUiSkin.Navy);var image=child.GetComponent<Image>();if(image)image.color=new Color(1,1,1,.7f);}
            }
            // H1: dat Allies/Wave VAO khung header, can giua doc -> khong tut khoi khung tren moi nhom may.
            var headerRect=header.GetComponent<RectTransform>();
            allyLabel.transform.parent.SetParent(headerRect,false);statusLabel.transform.SetParent(headerRect,false);
            BattleUiSkin.Place(allyLabel.transform.parent.GetComponent<RectTransform>(),new Vector2(0,.5f),new Vector2(32,0),new Vector2(240,100));
            BattleUiSkin.Place(viewEnemyButton.GetComponent<RectTransform>(),new Vector2(1,1),new Vector2(-184,-32),new Vector2(138,132));
            BattleUiSkin.Place(statusLabel.rectTransform,Vector2.one*.5f,Vector2.zero,new Vector2(448,100));
            statusLabel.fontSize=44;
            var buffs=LayoutRoot ? LayoutRoot.Find("Buffs") : null;
            if(buffs)
            {
                BattleUiSkin.Place(buffs.GetComponent<RectTransform>(),new Vector2(.5f,1),new Vector2(0,-230),new Vector2(1060,140));
                BattleUiSkin.Skin(buffs.GetComponent<Image>(),BattleUiSkin.Dark);
                for(int i=0;i<buffValues.Length;i++)
                {
                    var value=buffValues[i];if(!value)continue;
                    value.fontSize=44;value.resizeTextForBestFit=true;value.resizeTextMinSize=30;value.resizeTextMaxSize=44;value.color=new Color(.75f,1,.72f,1);
                    value.horizontalOverflow=HorizontalWrapMode.Wrap;value.verticalOverflow=VerticalWrapMode.Truncate;
                    value.rectTransform.offsetMin=new Vector2(100,0);value.rectTransform.offsetMax=new Vector2(-8,0);
                    var icon=value.transform.parent.Find("Icon");
                    if(icon){BattleUiSkin.Place(icon.GetComponent<RectTransform>(),new Vector2(0,.5f),new Vector2(12,0),new Vector2(80,80));var image=icon.GetComponent<Image>();if(image)image.color=Color.white;}
                }
            }
            var dock=new GameObject("ActionDock",typeof(RectTransform),typeof(Image));dock.transform.SetParent(transform,false);dock.transform.SetSiblingIndex(LayoutRoot.GetSiblingIndex());
            actionDock=dock;
            safeRoot.ExtendBottom(dock.GetComponent<RectTransform>());
            dock.GetComponent<Image>().raycastTarget = false;
            BattleUiSkin.Skin(dock.GetComponent<Image>(),BattleUiSkin.Navy);
            LayoutClass.Primary(rollButton.GetComponent<RectTransform>(),.0f,.53f);
            LayoutClass.Primary(startButton.GetComponent<RectTransform>(),.0f,.53f);
            foreach (var action in new[]{rollButton,startButton})
                action.GetComponent<RectTransform>().anchoredPosition=Vector2.up*(LayoutClass.PrimaryHeight*.5f+12f);
            BattleUiSkin.Button(rollButton,BattleUiSkin.Blue,$"{roll.RollCost}");
            BattleUiSkin.Button(startButton,BattleUiSkin.Orange,"Battle");
            BattleUiSkin.Button(speedButton,BattleUiSkin.Navy,"x1");
            ScreenChrome.Action(viewEnemyButton,ScreenChrome.Role.Secondary);
            var allyPlate = allyLabel.transform.parent.GetComponent<Image>();
            if (allyPlate)
            {
                allyPlate.sprite = null;
                allyPlate.color = Color.clear;
                allyPlate.raycastTarget = false;
            }
            StyleActions();
            BattleUiSkin.Icon(viewEnemyButton,"enemy",true);
            // Truoc day chi Gold lo lung giua san va thanh day, doc nhu mot mau thong tin
            // khong thuoc ve dau. Ha xuong cham mep tren thanh day de no thuoc ve cum Roll.
            BattleUiSkin.Place(coinLabel.transform.parent.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(0,248),new Vector2(360,76));
            coinLabel.fontSize=40;
            BattleUiSkin.Place(speedButton.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(32,-350),new Vector2(235,132));
            ScreenChrome.Action(speedButton,ScreenChrome.Role.Secondary);
            var fast = new GameObject("Fast forward",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            fast.transform.SetParent(speedButton.transform,false);
            fast.sprite=Resources.Load<Sprite>("Glyphs/battle-speed");
            fast.preserveAspect=true;
            fast.raycastTarget=false;
            BattleUiSkin.Place(fast.rectTransform,Vector2.one*.5f,new Vector2(-52,0),new Vector2(96,80));
            if(speedLabel)
            {
                speedLabel.fontSize=48;
                BattleUiSkin.Place(speedLabel.rectTransform,Vector2.one*.5f,new Vector2(34,0),new Vector2(122,100));
            }
            var hint=new GameObject("DockHint",typeof(RectTransform),typeof(Text));hint.transform.SetParent(LayoutRoot,false);
            dockHint=hint;
            var text=hint.GetComponent<Text>();text.font=statusLabel.font;text.fontSize=34;text.color=new Color(.65f,.82f,.93f);text.alignment=TextAnchor.MiddleCenter;text.text="Roll to recruit · Drag to arrange";text.raycastTarget=false;
            BattleUiSkin.Place(text.rectTransform,new Vector2(.5f,0),new Vector2(0,345),new Vector2(950,44));
            OnCoinsChanged(roll.Run.Coins);
        }

        void StyleActions()
        {
            // UI-006: dock tran dau theo dung quy uoc mau nhu cac man khac.
            // Roll = viec phu (xanh), Start = viec chinh cua man (vang).
            ScreenChrome.Action(rollButton,ScreenChrome.Role.Secondary);
            ScreenChrome.Action(startButton,ScreenChrome.Role.Primary);
            var swords=new GameObject("Start swords",typeof(RectTransform),typeof(Image)).GetComponent<Image>();swords.transform.SetParent(startButton.transform,false);swords.sprite=ApprovedUiArt.Get("battle");swords.preserveAspect=true;swords.raycastTarget=false;BattleUiSkin.Place(swords.rectTransform,Vector2.one*.5f,Vector2.zero,new Vector2(150,140));
            ActionLabel(rollButton,"",Vector2.zero,new Vector2(160,130),48);
            ActionLabel(startButton,"",Vector2.zero,new Vector2(270,130),50);
            BattleChrome.Draw(rollButton.transform,1,new Vector2(-95,0),new Vector2(170,150));
            var coin=BattleChrome.Draw(rollButton.transform,1,new Vector2(62,0),new Vector2(96,96));coin.sprite=BattleCoin;coin.preserveAspect=true;
            var price=new GameObject("RollPrice",typeof(RectTransform),typeof(Text));price.transform.SetParent(rollButton.transform,false);
            rollPrice=price.GetComponent<Text>();rollPrice.font=statusLabel.font;rollPrice.fontSize=66;rollPrice.fontStyle=FontStyle.Bold;
            rollPrice.color=Color.white;rollPrice.alignment=TextAnchor.MiddleCenter;rollPrice.raycastTarget=false;
            BattleUiSkin.Place(rollPrice.rectTransform,Vector2.one*.5f,new Vector2(175,0),new Vector2(140,110));
            var coinParent=coinLabel.transform.parent;
            ActionIcon(coinParent,2,new Vector2(-170,0),new Vector2(64,64));
            var coinIcon=coinParent.Find("BattleIcon")?.GetComponent<Image>();
            if(coinIcon&&Resources.Load<Sprite>("Glyphs/battle-coin")){coinIcon.sprite=BattleCoin;coinIcon.preserveAspect=true;}
            BattleUiSkin.Place(coinLabel.rectTransform,Vector2.one*.5f,new Vector2(25,0),new Vector2(330,70));
        }
        void ActionLabel(Button button,string value,Vector2 pos,Vector2 size,int fontSize)
        {
            foreach(var name in new[]{"Pictogram","ActionIcon"}){var old=button.transform.Find(name);if(old)old.gameObject.SetActive(false);}
            var label=button.GetComponentInChildren<Text>();if(!label)return;
            label.text=value;label.fontSize=fontSize;label.fontStyle=FontStyle.Bold;label.alignment=TextAnchor.MiddleCenter;label.raycastTarget=false;
            BattleUiSkin.Place(label.rectTransform,Vector2.one*.5f,pos,size);
        }
        // Tien TRONG TRAN (Gold de roll) phai khac icon vang ngoai sanh (HomeChrome/coin).
        // Co art Glyphs/battle-coin thi dung, chua co thi tam dung coin cu.
        static Sprite BattleCoin => Resources.Load<Sprite>("Glyphs/battle-coin") ?? ApprovedUiArt.Get("coin");

        void ActionIcon(Transform parent,int index,Vector2 pos,Vector2 size)
        {
            var go=new GameObject("BattleIcon",typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
            var image=go.GetComponent<Image>();BattleControlArt.Skin(image,index);image.raycastTarget=false;
            BattleUiSkin.Place(image.rectTransform,Vector2.one*.5f,pos,size);
        }

        void Awake()
        {
            var canvas=GetComponent<Canvas>();if(canvas)canvas.enabled=true;
            SharedSettings.InstallInitialScene();
            if (flow == null) flow = FindFirstObjectByType<BattleFlow>();
            if (flow == null)
            {
                Debug.LogError("[BattleHud] Không thấy BattleFlow trong scene. " +
                               "Chạy lại SpinSquad → Dựng scene.", this);
                enabled = false;
                return;
            }

            if (startButton != null)
                startButton.onClick.AddListener(flow.StartWave);
            if (speedButton != null)
                speedButton.onClick.AddListener(CycleSpeed);

            if (boards == null) boards = FindFirstObjectByType<BoardView>();
            if (viewEnemyButton != null)
                viewEnemyButton.onClick.AddListener(ToggleBoards);

            if (roll == null) roll = FindFirstObjectByType<RollService>();
            if (rollButton != null && roll != null)
                rollButton.onClick.AddListener(() => roll.TryRoll());
        }

        /// <summary>
        /// Đổi tốc độ bằng Time.timeScale, KHÔNG phải nhân riêng từng chỗ.
        ///
        /// timeScale co giãn Time.deltaTime, nên mọi thứ đọc deltaTime đều
        /// nhanh theo cùng một nhịp: bước chân, hồi chiêu, clip animation,
        /// đạn bay. Nhân tay từng chỗ thì chắc chắn sẽ sót một chỗ, và sót
        /// chỗ nào thì chỗ đó lệch pha với phần còn lại.
        /// </summary>
        static readonly ScreenChrome.Role[] SpeedRoles = { ScreenChrome.Role.Secondary, ScreenChrome.Role.Primary, ScreenChrome.Role.Danger };

        void CycleSpeed()
        {
            speedIndex = (speedIndex + 1) % Speeds.Length;
            ApplySpeed();
        }

        void ApplySpeed()
        {
            Time.timeScale = Speeds[speedIndex];
            if (speedLabel != null) speedLabel.text = $"x{Speeds[speedIndex]:0}";
            // H2: mau nen theo toc do: x1 xanh duong, x2 cam, x3 do.
            // Doi ANH nen theo vai tro, khong doi color: ButtonPress luu/tra color khi nha tay nen se de mat mau.
            if (speedButton) ScreenChrome.Action(speedButton, SpeedRoles[Mathf.Min(speedIndex, SpeedRoles.Length - 1)]);
        }

        // Dang ky o OnEnable chu khong phai Awake, va BO DANG KY o OnDisable.
        // Thieu ve ban kia thi BattleFlow con giu tham chieu toi HUD da tat,
        // va lan sau bat len se nghe event hai lan.
        void OnEnable()
        {
            if (flow == null) return;
            flow.PhaseChanged += OnPhaseChanged;
            OnPhaseChanged(flow.Current);   // bat kip trang thai dang co
            ApplySpeed();

            // Run chỉ có sau Awake của RollService, nên đăng ký ở OnEnable
            // chứ không phải Awake — thứ tự Awake giữa hai object là KHÔNG
            // xác định, xem lỗi B6.
            if (roll?.Run != null)
            {
                roll.Run.CoinsChanged += OnCoinsChanged;
                OnCoinsChanged(roll.Run.Coins);
            }
        }

        void OnDisable()
        {
            if (flow != null) flow.PhaseChanged -= OnPhaseChanged;
            if (roll?.Run != null) roll.Run.CoinsChanged -= OnCoinsChanged;

            // BẮT BUỘC trả về 1. Time.timeScale là biến TOÀN CỤC và nó sống
            // dai hơn scene — thoát Play lúc đang để x3 thì lần Play sau
            // game chạy x3 ngay từ đầu, mà chẳng có gì trên màn hình nói thế.
            Time.timeScale = 1f;
        }

        Text hurryLabel;int hurryShown=int.MinValue;
        // Dong ho buff Hurry or Stronger: nam ben phai chu Wave trong khung header, chi hien khi dang dem.
        void UpdateHurry()
        {
            float left=EffectBuffSystem.Current?EffectBuffSystem.Current.HurrySecondsLeft:-1;
            bool show=left>=0&&flow&&flow.Current==BattleFlow.Phase.Fighting;
            int secs=show?Mathf.CeilToInt(left):-1;if(secs==hurryShown)return;hurryShown=secs;
            if(!hurryLabel&&statusLabel)
            {
                hurryLabel=Instantiate(statusLabel,statusLabel.transform.parent);hurryLabel.name="HurryTimer";
                BattleUiSkin.Place(hurryLabel.rectTransform,Vector2.one*.5f,new Vector2(250,0),new Vector2(150,90));
                hurryLabel.fontSize=40;hurryLabel.alignment=TextAnchor.MiddleCenter;
            }
            if(!hurryLabel)return;
            hurryLabel.gameObject.SetActive(show);
            if(show){hurryLabel.text=$"{secs}s";hurryLabel.color=secs<=5?new Color(1f,.45f,.3f):new Color(1f,.85f,.3f);}
        }

        void Update()
        {
            UpdateHurry();
            if (roll?.Run != null) UpdateButtons(roll.Run.Coins);
            var run=roll?.Run;
            var buffs=run!=null?new Vector4(run.HpPct,run.DmgPct,run.AtkSpeedPct,run.CritChance):Vector4.zero;
            if(!buffs.Equals(displayedBuffs)){displayedBuffs=buffs;RefreshBuffs();}
            bool prep=flow && flow.Current==BattleFlow.Phase.Prep;
            if(actionDock)actionDock.SetActive(prep);
            if(dockHint)dockHint.SetActive(prep);
            if(coinLabel)coinLabel.transform.parent.gameObject.SetActive(prep);
            // Truoc day nut toc do nhay tu goc duoi phai (prep) len goc tren trai (fight),
            // nguoi choi phai tim lai moi van. Giu mot cho duy nhat o goc tren trai.
            var ally  = UnitRegistry.CountAlive(UnitTeam.Ally);
            var enemy = UnitRegistry.CountAlive(UnitTeam.Enemy);

            if (ally != shownAlly && allyLabel != null)
            {
                allyLabel.text = $"Allies {ally}";
                shownAlly = ally;
            }
            if (enemy != shownEnemy && enemyLabel != null)
            {
                enemyLabel.text = $"Enemy {enemy}";
                shownEnemy = enemy;
            }
        }

        void OnCoinsChanged(int coins)
        {
            AnimatedCounter.Set(coinLabel, coins, "Gold  ",false,
                roll != null && roll.IsPresenting ? .7f : 0f);
            if (roll == null) return;

            var canRoll = coins >= roll.RollCost;
            var prep = flow != null && flow.Current == BattleFlow.Phase.Prep;

            // Hai nút ĐÈ LÊN NHAU nên phải ẩn hẳn, không chỉ xám: xám thì
            // nút dưới bị nút trên che, bấm không tới.
            //
            // Luật: còn tiền thì roll, hết tiền mới được xuất quân. Phím
            // Space vẫn xuất quân được bất kể — lối thoát phòng khi kinh tế
            // lạm phát tới mức coin không bao giờ xuống dưới giá roll.
            // Dang xem doi hinh dich thi KHONG cho roll cung khong cho xuat
            // quan: hai nut do thuoc ve viec xep quan, ma luc nay bàn ta
            // dang bi dời đi — bam vao chi gay roi.
            var looking = boards != null && boards.ShowingEnemy;

            if (rollButton != null)
            {
                rollButton.gameObject.SetActive(prep && !looking && canRoll);
                rollButton.interactable = canRoll && !(reel && reel.IsSpinning);
            }
            if (startButton != null)
            { startButton.gameObject.SetActive(prep && !looking && !canRoll);startButton.interactable = !canRoll && !(reel && reel.IsSpinning); }

            RefreshBuffs();
            RefreshStatus();
        }

        void UpdateButtons(int coins)
        {
            if(rollPrice)rollPrice.text=roll.RollCost.ToString("N0");
            bool busy=SharedSettings.IsPaused || (reel && reel.IsSpinning);
            bool visible=flow && flow.Current==BattleFlow.Phase.Prep && !(boards && boards.ShowingEnemy);
            if(rollButton)rollButton.gameObject.SetActive(visible && coins>=roll.RollCost);
            if(startButton)startButton.gameObject.SetActive(visible && coins<roll.RollCost);
            if(rollButton)rollButton.interactable=!busy && coins>=roll.RollCost;
            if(startButton)startButton.interactable=!busy && coins<roll.RollCost;
        }

        void OnPhaseChanged(BattleFlow.Phase phase)
        {
            RefreshViewButton();
            // Tiền không đổi khi sang giai đoạn mới nên OnCoinsChanged không
            // tự chạy — mà chính nó quyết định nút nào hiện. Gọi tay.
            if (roll?.Run != null) OnCoinsChanged(roll.Run.Coins);
            else
            {
                var prep = phase == BattleFlow.Phase.Prep;
                if (rollButton != null) rollButton.gameObject.SetActive(false);
                if (startButton != null) startButton.gameObject.SetActive(prep);
            }

            RefreshBuffs();
            RefreshStatus();
        }

        /// <summary>
        /// Bốn buff đang có. Đọc RunBuffs chứ không đọc RunState: RunBuffs
        /// là thứ lính THẬT SỰ dùng, nên hiện nó thì không bao giờ lệch với
        /// chỉ số trong trận.
        /// </summary>
        /// <summary>Đổi bàn, rồi vẽ lại mọi thứ phụ thuộc vào nó.</summary>
        void ToggleBoards()
        {
            if (boards == null) return;
            boards.Toggle();
            RefreshViewButton();
            if (roll?.Run != null) OnCoinsChanged(roll.Run.Coins);
            RefreshStatus();
        }

        void RefreshViewButton()
        {
            if (viewEnemyButton == null) return;
            var txt = viewEnemyButton.GetComponentInChildren<Text>();
            if (txt == null) return;
            var looking = boards != null && boards.ShowingEnemy;
            txt.text = looking ? "Allies" : "Enemy";
            // Chi xem duoc o giai doan chuan bi — ra tran thi khong con ban nao.
            viewEnemyButton.gameObject.SetActive(
                flow == null || flow.Current == BattleFlow.Phase.Prep);
        }

        void RefreshBuffs()
        {
            // Icon da noi ro buff nao, nen o day chi con con so. Thu tu
            // PHAI khop thu tu icon ma BattleHudBuilder dung — doi mot ben
            // ma quen ben kia la so hien duoi sai icon, va khong co gi keu.
            if (buffValues == null || buffValues.Length < 4) return;
            // This strip represents earned Roll buffs, not permanent Relic bonuses.
            var run=roll?.Run;
            Set(0, run?.HpPct ?? 0f);
            Set(1, run?.DmgPct ?? 0f);
            Set(2, run?.AtkSpeedPct ?? 0f);
            Set(3, run?.CritChance ?? 0f);
            LayoutBuffChips(new[] { run?.HpPct ?? 0f, run?.DmgPct ?? 0f, run?.AtkSpeedPct ?? 0f, run?.CritChance ?? 0f });

            void Set(int i, float value)
            {
                AnimatedCounter.Set(buffValues[i], value, "+", true,
                    roll != null && roll.IsPresenting ? .85f : 0f);
            }
        }

        /// <summary>
        /// Chỉ số bằng 0 thì giấu hẳn ô, rồi dồn các ô còn lại vào giữa. Trước đây cả bốn
        /// ô "+0 %" luôn chiếm một dải ngang mà không nói gì — đầu ván lúc nào cũng thế.
        /// Cả hàng rỗng thì giấu luôn dải, trả lại khoảng trời cho sân đánh.
        /// </summary>
        void LayoutBuffChips(float[] values)
        {
            var strip = LayoutRoot ? LayoutRoot.Find("Buffs") as RectTransform : null;
            if (!strip || buffValues == null) return;
            var shown = new List<RectTransform>();
            for (int i = 0; i < values.Length && i < buffValues.Length; i++)
            {
                var chip = Chip(buffValues[i], strip);
                if (!chip) continue;
                // Chu hien la phan tram lam tron, nen moc phai la "co hien thanh 0 khong",
                // khong phai "co bang 0 khong": 0.004 van lon hon 0 ma ve ra "+0 %".
                bool on = Mathf.RoundToInt(values[i] * 100f) != 0;
                chip.gameObject.SetActive(on);
                if (on) shown.Add(chip);
            }
            strip.gameObject.SetActive(shown.Count > 0);
            if (shown.Count == 0) return;
            // Moi o duoc BattleHudBuilder neo CO GIAN theo phan tu cua dai (anchor
            // i/4 -> (i+1)/4), khong phai neo mot diem. Nen doi anchoredPosition
            // khong nhuc nhich, con thu hep dai lai bop moi o con mot phan tu be ti
            // va con so bi cat mat — dung la cai vua xay ra.
            // Cach dung: chia lai PHAN TU theo so o dang hien, roi thu dai dung
            // bang bay nhieu o; moi o giu nguyen be rong pixel nhu cu.
            if (buffStripWidth <= 0) buffStripWidth = strip.rect.width;
            int lanes = Mathf.Max(1, values.Length);
            strip.sizeDelta = new Vector2(buffStripWidth * shown.Count / lanes, strip.sizeDelta.y);
            for (int i = 0; i < shown.Count; i++)
            {
                var slot = shown[i];
                slot.anchorMin = new Vector2(i / (float)shown.Count, 0);
                slot.anchorMax = new Vector2((i + 1) / (float)shown.Count, 1);
                slot.offsetMin = slot.offsetMax = Vector2.zero;
            }
        }

        /// <summary>Ô chứa một chỉ số: tổ tiên gần nhất nằm ngay dưới dải buff.</summary>
        static RectTransform Chip(Text value, Transform strip)
        {
            var node = value ? value.transform : null;
            while (node && node.parent != strip) node = node.parent;
            return node as RectTransform;
        }

        /// <summary>
        /// Một chỗ duy nhất quyết định dòng chữ trên bảng. Hai nơi cùng ghi
        /// vào nó — đổi giai đoạn và đổi tiền — nên tách ra, không thì một
        /// bên ghi đè bên kia và chữ sai mà không ai biết tại sao.
        /// </summary>
        void RefreshStatus()
        {
            if (statusLabel == null || flow == null) return;
            var phase = flow.Current;

            // Kèm số wave: không có nó thì người chơi không biết mình đang ở
            // vòng thứ mấy, mà cả game là chuỗi wave nối nhau.
            var w = $"Wave {flow.Wave}";
            statusLabel.text = phase switch
            {
                BattleFlow.Phase.Prep     => w,
                BattleFlow.Phase.Marching => w + " · Deploying",
                BattleFlow.Phase.Fighting => w + " · Battle",
                BattleFlow.Phase.Finished => flow.Winner switch
                {
                    UnitTeam.Ally  => "Victory",
                    UnitTeam.Enemy => "Defeat",
                    _              => "Draw",
                },
                _ => string.Empty,
            };
            statusLabel.color = phase == BattleFlow.Phase.Finished
                ? (flow.Winner == UnitTeam.Ally ? new Color(0.55f, 0.95f, 0.5f)
                                                : new Color(1f, 0.45f, 0.45f))
                : Color.white;
        }
    }
}
