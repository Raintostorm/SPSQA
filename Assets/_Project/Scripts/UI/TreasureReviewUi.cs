using System;
using System.Collections;
using System.Linq;
using Project.Data;
using Project.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    public sealed partial class TreasureScreen
    {
        RectTransform reviewRoot, collection;
        GameObject reviewModal, resultsOverlay;
        Text walletGold, walletKeys, openLabel;
        Button openAll;
        int selectedRelic;
        readonly Color purple = new Color(.17f,.13f,.24f);
        readonly Color green = new Color(.08f,.72f,.38f);
        Font reviewFont;
        void Start()
        {
            rng=new System.Random(Environment.TickCount);
            BuildRelicReviewUi(); RefreshReviewUi();
        }
        void LateUpdate()
        {
            if (reviewRoot) FitCollection();
        }

        void FitCollection()
        {
            var area = ((RectTransform)reviewRoot.parent).rect;
            reviewRoot.localScale = Vector3.one * Mathf.Min(area.width / 1125f, area.height / 2436f);
        }

        RectTransform R(Transform parent,string name,float x,float y,float w,float h)
        {
            var rt=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent,false);rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,1);
            rt.anchoredPosition=new Vector2(x,-y);rt.sizeDelta=new Vector2(w,h);return rt;
        }
        Image B(Transform p,string name,float x,float y,float w,float h,Color color)
        {
            var im=R(p,name,x,y,w,h).gameObject.AddComponent<Image>();im.color=color;
            if(name=="Panel" || name=="Stat" || name=="Reward")RelicUiSkin.Apply(im,3,color);
            if(name=="Gold wallet"||name=="Key wallet")BattleUiSkin.Skin(im,BattleUiSkin.Navy);
            if(name=="ShardTrack" || name=="ShardFill")RelicUiSkin.Apply(im,7,color);
            return im;
        }
        Text T(Transform p,string value,float x,float y,float w,float h,int size)
        {
            var t=R(p,"Text",x,y,w,h).gameObject.AddComponent<Text>();t.font=reviewFont;t.fontSize=size;t.fontStyle=FontStyle.Bold;
            t.text=value;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;t.supportRichText=true;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
            var outline=t.gameObject.AddComponent<Outline>();outline.effectColor=new Color(0,0,0,.8f);outline.effectDistance=new Vector2(1.5f,-1.5f);
            return t;
        }
        Button Btn(Transform p,string name,float x,float y,float w,float h,Color color,Action action)
        {
            var im=B(p,name,x,y,w,h,color);var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;
            bool navigation=name=="Previous"||name=="Next";
            RelicUiSkin.Apply(im,navigation?(name=="Previous"?4:5):name=="Close"?2:name=="Back"?1:name=="OpenAll"||name=="UpgradeRelic"?0:3,navigation||name=="Close"||name=="Back"||name=="OpenAll"||name=="UpgradeRelic"?Color.white:color);
            // Role-based art (UI-006); OpenAll/UpgradeRelic keep their gold-state sprites below.
            if(name=="OpenAll"||name=="UpgradeRelic")ScreenChrome.Action(b,ScreenChrome.Role.Primary);
            else if(name=="Continue")ScreenChrome.Action(b,ScreenChrome.Role.Secondary,"continue");
            else if(name=="Back")ButtonFamilySkin.Apply(im,6);
            else if(name=="Close")ScreenChrome.Action(b,ScreenChrome.Role.Danger);
            // GoldStates would put the old approved sprite back over the role art, so roles own the states now.
            b.onClick.AddListener(()=>action());if(name!="OpenAll"&&name!="UpgradeRelic"&&name!="Continue"&&name!="Close")ButtonFamilySkin.States(b);return b;
        }
        Image Icon(Transform p,Sprite sprite,float x,float y,float size)
        {var im=B(p,"Icon",x,y,size,size,Color.white);im.sprite=sprite;im.preserveAspect=true;im.raycastTarget=false;return im;}
        void BuildRelicReviewUi()
        {
            reviewFont=UiFonts.Display;
            var bg=GetComponentsInChildren<Image>(true).FirstOrDefault(i=>i.name=="Background" || i.name=="Backdrop");
            Sprite background=bg?bg.sprite:null;
            foreach(Transform child in transform)child.gameObject.SetActive(false);
            var backgroundFill = B(transform,"Page",0,0,0,0,new Color(.12f,.15f,.20f));
            backgroundFill.rectTransform.anchorMin = Vector2.zero;
            backgroundFill.rectTransform.anchorMax = Vector2.one;
            backgroundFill.rectTransform.offsetMin = backgroundFill.rectTransform.offsetMax = Vector2.zero;
            backgroundFill.raycastTarget = false;
            var safe = R(transform,"Relics safe area",0,0,0,0);
            SafeAreaRoot.Attach(safe);
            reviewRoot=R(safe,"RelicsReviewUI",0,0,1125,2436);
            reviewRoot.anchorMin=reviewRoot.anchorMax=reviewRoot.pivot=Vector2.one*.5f;
            reviewRoot.anchoredPosition=Vector2.zero;
            FitCollection();
            if(background && !Resources.Load<Sprite>("RelicVault/gallery")){var art=B(reviewRoot,"Vault",0,0,1125,2436,Color.white);art.sprite=background;art.raycastTarget=false;}
            // Shared chrome (UI-005): ribbon title + round back, pinned in this screen's top-edge layout.
            // Gallery replaces the old floating chest; title and wallets remain live UI.
            ScreenChrome.PinTop(ScreenChrome.Title(reviewRoot,"RELICS",Vector2.zero,600,ScreenChrome.Banner.Screen,120),0,118);
            ScreenChrome.PinTop(ScreenChrome.Back(reviewRoot,Vector2.zero,SceneRoutes.GoHome),-480,42);
            // Gold wallet shifted right so the round back button no longer covers its coin.
            B(reviewRoot,"Gold wallet",-170,23,330,85,new Color(.05f,.08f,.13f,.95f));
            B(reviewRoot,"Key wallet",355,23,260,85,new Color(.05f,.08f,.13f,.95f));
            walletGold=T(reviewRoot,"",-155,25,260,85,48);Icon(reviewRoot,ApprovedUiArt.Get("coin"),-300,35,65);
            Icon(reviewRoot,Resources.Load<Sprite>("HomeChrome/key"),250,35,55);
            walletKeys=T(reviewRoot,"",380,25,200,85,48);
            // Vom tuong (RelicVault/gallery) nam TRONG noi dung cuon, nen cuon cung relic thay vi dung yen
            // va cat ngang hang the o mep 520. Khung cuon vi the bat dau ngay duoi thanh vi.
            var viewport=R(reviewRoot,"RelicScroll",0,250,1125,1970);viewport.gameObject.AddComponent<RectMask2D>();
            var hit=viewport.gameObject.AddComponent<Image>();hit.color=new Color(0,0,0,.001f);
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;
            collection=R(viewport,"Content",0,0,1125,2000);scroll.content=collection;CollectionScrollHint.Install(scroll);scroll.scrollSensitivity=60;
            B(reviewRoot,"Footer",0,2220,1125,216,new Color(.10f,.13f,.18f));
            openAll=Btn(reviewRoot,"OpenAll",0,2240,1010,166,new Color(1,.76f,.08f),()=>StartCoroutine(OpenEveryKey()));
            openLabel=T(openAll.transform,"",0,0,980,145,54);
            // Mot hinh chia khoa duy nhat cho ca game: ban o thanh vi (HomeChrome/key).
            Icon(openAll.transform,Resources.Load<Sprite>("HomeChrome/key"),-120,90,40);
        }
        void RefreshReviewUi()
        {
            walletGold.text=GameProgress.Gold.ToString("N0");walletKeys.text=GameProgress.Keys.ToString("N0");
            openLabel.text="OPEN ALL\n<size=44>"+GameProgress.Keys.ToString("N0")+"</size>";
            openAll.interactable=!revealing && GameProgress.Keys>0;
            foreach(Transform child in collection){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            if(database==null)return;
            float y=0;
            var gallery=Resources.Load<Sprite>("RelicVault/gallery");
            if(gallery){var art=B(collection,"Gallery",0,0,1125,358,Color.white);art.sprite=gallery;art.raycastTarget=false;y=358;}
            foreach(Rank tier in new[]{Rank.Common,Rank.Rare,Rank.Epic,Rank.Legendary})
            {
                float sectionTop=y;
                var wall=Resources.Load<Sprite>("RelicVault/"+tier.ToString().ToLowerInvariant());
                var section=B(collection,"VaultWall_"+tier,0,sectionTop,1125,100,Color.white);
                section.sprite=wall;section.type=Image.Type.Sliced;section.raycastTarget=false;
                var title=ScreenChrome.Title(collection,TierName(tier).ToUpperInvariant(),Vector2.zero,570,ScreenChrome.Banner.Section,100);
                ScreenChrome.PinTop(title,0,y);RelicChrome066.Apply(title.transform.parent.GetComponent<Image>(),"ribbon",RelicChrome066.Tint(tier));y+=120;
                var entries=database.Items.Select((item,index)=>new{item,index}).Where(e=>e.item.Tier==tier).ToArray();
                for(int j=0;j<entries.Length;j++)
                {
                    var item=entries[j].item;int index=entries[j].index;var owned=SaveSystem.Current.FindItem(item.Id);
                    // Same roster tiles as Mercenaries (chat 006): icon window top, name + shards in the band.
                    float x=(j%3-1)*345,row=y+j/3*375;
                    var card=Btn(collection,item.Id,x,row,300,334,owned==null?new Color(.25f,.22f,.31f):TierColor(tier),()=>ShowRelicDetail(index));
                    string skin=RelicChrome066.Key(tier);
                    var face=card.GetComponent<Image>();RelicChrome066.Apply(face,skin+"/inner-bg");face.raycastTarget=true;
                    var backing=B(card.transform,"Portrait backdrop",0,18,264,194,Color.white);RelicChrome066.Apply(backing,skin+"/inner-bg");
                    var plate=B(card.transform,"Name plate",0,214,268,58,Color.white);RelicChrome066.Apply(plate,skin+"/name-plate");
                    var frame=B(card.transform,"Rarity frame",0,0,300,334,Color.white);RelicChrome066.Apply(frame,skin+"/frame");
                    if(tier==Rank.Epic||tier==Rank.Legendary){var ornament=Icon(card.transform,RelicChrome066.Get(skin+"/ornament"),0,-12,96);ornament.rectTransform.sizeDelta=new Vector2(96,52);}
                    var window=R(card.transform,"IconWindow",0,20,268,187);
                    var ic=SpriteFit.Place(window,item.Icon,new Vector2(268,187),.8f,.85f,false);if(owned==null)ic.color=new Color(.45f,.45f,.48f);
                    var nameLabel=T(card.transform,item.DisplayName,0,216,270,40,28);nameLabel.resizeTextForBestFit=true;nameLabel.resizeTextMinSize=28;nameLabel.resizeTextMaxSize=28;
                    if(owned==null)T(card.transform,"Not owned",0,260,260,36,28);
                    else
                    {
                        var tag=B(card.transform,"Level tag",-88,16,86,38,Color.white);RelicChrome066.Apply(tag,skin+"/level-tag");
                        var lv=T(tag.transform,"Lv."+owned.Level,0,0,84,38,28);
                        bool max=owned.Level>=item.MaxLevel;int need=TreasureItem.ShardsToNext(owned.Level);
                        Progress(card.transform,0,282,264,36,max?1:(float)owned.Shards/need,max?"MAX":owned.Shards+" / "+need,28,tier);
                        // Enough shards for the next level (gold is checked on the detail page).
                        if(!max&&owned.Shards>=need)Icon(card.transform,Resources.Load<Sprite>("Badges/upgrade"),112,10,48);
                    }
                }
                y+=Mathf.CeilToInt(entries.Length/3f)*375+15;
                section.rectTransform.sizeDelta=new Vector2(1125,y-sectionTop);
            }
            collection.sizeDelta=new Vector2(1125,y);
        }
        static Color TierColor(Rank tier)=>tier switch{Rank.Rare=>new Color(.07f,.43f,.66f),Rank.Epic=>new Color(.48f,.15f,.69f),Rank.Legendary=>new Color(.75f,.52f,.04f),_=>new Color(.43f,.36f,.30f)};
        void Progress(Transform p,float x,float y,float w,float h,float fill,string text,int size,Rank tier=Rank.Common,bool pulse=false)
        {
            var track=B(p,"ShardTrack",x,y,w,h,Color.white);
            RelicChrome066.Apply(track,h>40?"shard-bar":RelicChrome066.Key(tier)+"/shard-bar-bg");
            float padding=h>40?8:4;
            var bar=B(track.transform,"ShardFill",0,padding,(w-padding*2)*Mathf.Clamp01(fill),h-padding*2,Color.white);
            RelicChrome066.Apply(bar,h>40?"shard-fill":RelicChrome066.Key(tier)+"/shard-bar-fill",h>40?RelicChrome066.Tint(tier):(Color?)null);
            bar.rectTransform.pivot=new Vector2(0,1);bar.rectTransform.anchoredPosition=new Vector2(-w/2+padding,-padding);
            if(pulse)RelicShardPulse066.Install(bar);
            T(track.transform,text,0,0,w-padding*2,h,size);
        }
        void ShowRelicDetail(int index)
        {
            if(reviewModal){reviewModal.SetActive(false);Destroy(reviewModal);}
            relicStats.Clear();
            selectedRelic=(index+database.Items.Length)%database.Items.Length;
            var item=database.Items[selectedRelic];var owned=SaveSystem.Current.FindItem(item.Id);
            int level=owned?.Level??1;bool max=owned!=null&&level>=item.MaxLevel;
            int required=owned==null?1:TreasureItem.ShardsToNext(level);
            int price=owned==null?0:TreasureRoll.UpgradeCost(item,level);
            var overlay=B(transform,"RelicDetails",0,0,1125,2436,new Color(0,0,0,.72f));reviewModal=overlay.gameObject;
            overlay.rectTransform.anchorMin=Vector2.zero;
            overlay.rectTransform.anchorMax=Vector2.one;
            overlay.rectTransform.offsetMin=overlay.rectTransform.offsetMax=Vector2.zero;
            var canvas=overlay.gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=400;overlay.gameObject.AddComponent<GraphicRaycaster>();
            var safe=R(overlay.transform,"SafeArea",0,0,0,0);SafeAreaRoot.Attach(safe);

            float statHeight=Mathf.Min(480,Mathf.Max(160,item.Stats.Length*160));
            float panelHeight=1050+statHeight;
            var panel=B(safe,"DetailFrame066",0,0,970,panelHeight,Color.white);RelicChrome066.Apply(panel,"panel-frame");if(!relicIcon)UiPop.Play(panel);
            panel.rectTransform.anchorMin=panel.rectTransform.anchorMax=panel.rectTransform.pivot=Vector2.one*.5f;panel.rectTransform.anchoredPosition=Vector2.zero;
            Canvas.ForceUpdateCanvases();panel.rectTransform.localScale=Vector3.one*Mathf.Max(.1f,Mathf.Min(1,(safe.rect.width-30)/970,(safe.rect.height-40)/panelHeight));
            var ribbon=B(panel.transform,"Rarity ribbon",0,-20,720,120,Color.white);RelicChrome066.Apply(ribbon,"ribbon",RelicChrome066.Tint(item.Tier));T(ribbon.transform,TierName(item.Tier).ToUpperInvariant(),0,12,570,74,46);
            var close=Btn(panel.transform,"Close",402,28,100,100,Color.white,()=>{Destroy(reviewModal);reviewModal=null;});
            close.GetComponent<Image>().sprite=Resources.Load<Sprite>("Glyphs/close");close.GetComponent<Image>().color=Color.white;close.transition=Selectable.Transition.ColorTint;
            var glow=Icon(panel.transform,RelicChrome066.Get("pedestal-glow"),0,245,600);glow.rectTransform.sizeDelta=new Vector2(600,200);glow.color=RelicChrome066.Tint(item.Tier);
            var pedestal=B(panel.transform,"Pedestal",0,335,420,60,Color.white);RelicChrome066.Apply(pedestal,"pedestal");
            var portraitWindow=R(panel.transform,"PortraitWindow",0,105,300,260);
            relicIcon=SpriteFit.Place(portraitWindow,item.Icon,new Vector2(300,260),.9f,.9f,false);
            T(panel.transform,item.DisplayName,0,400,820,85,52);
            relicLevel=T(panel.transform,owned==null?"Not owned":max?"Lv."+level+"  MAX":"Lv."+level,owned!=null&&!max?-125:0,490,400,65,46);
            if(owned!=null&&!max){Icon(panel.transform,Resources.Load<Sprite>("Glyphs/next"),0,500,40);T(panel.transform,"Lv."+(level+1),125,490,230,65,46).color=new Color(.38f,.94f,.5f);}
            Progress(panel.transform,0,580,840,80,max?1:owned==null?0:(float)owned.Shards/required,max?"MAX":"Shards   "+(owned?.Shards??0)+" / "+required,44,item.Tier,owned!=null&&!max&&owned.Shards>=required);
            Icon(panel.transform,Resources.Load<Sprite>("Anim/Chest/shard"),-360,596,48);
            var viewport=R(panel.transform,"StatViewport",0,690,860,statHeight);viewport.gameObject.AddComponent<Image>().color=new Color(0,0,0,.001f);viewport.gameObject.AddComponent<RectMask2D>();
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=65;
            var statContent=R(viewport,"StatContent",0,0,840,Mathf.Max(statHeight,item.Stats.Length*160));scroll.content=statContent;CollectionScrollHint.Install(scroll);
            int row=0;
            foreach(var entry in item.Stats)
            {
                var box=B(statContent,"Stat row",0,row++*160,840,150,Color.white);RelicChrome066.Apply(box,"stat-box");
                string iconName=entry.Stat switch{TreasureStat.Atk=>"atk",TreasureStat.Hp=>"hp",TreasureStat.AtkSpeed=>"speed",TreasureStat.CritDamage=>"crit_damage",TreasureStat.CritChance=>"crit_chance",TreasureStat.LifeSteal=>"lifesteal",_=>"defense"};
                Icon(box.transform,entry.Stat==TreasureStat.MythicCapacity?item.Icon:Resources.Load<Sprite>("StatIcons/"+iconName),-350,38,75);
                var caption=T(box.transform,(entry.Stat==TreasureStat.MythicCapacity?"Battle":"All allies")+"\n"+(entry.Stat==TreasureStat.MythicCapacity?"Mythic limit":StatName(entry.Stat)),-175,25,230,100,32);caption.font=UiFonts.Body;caption.alignment=TextAnchor.MiddleLeft;
                string suffix=entry.Stat==TreasureStat.MythicCapacity?" slots":entry.Stat is TreasureStat.Armor or TreasureStat.CritChance or TreasureStat.LifeSteal?" pts":"%";
                var current=T(box.transform,"+"+item.ValueAt(entry.Stat,level).ToString("0.#")+suffix,65,35,200,80,40);relicStats.Add((current,entry.Stat,suffix));
                if(owned!=null&&!max){Icon(box.transform,Resources.Load<Sprite>("Glyphs/next"),190,59,32);T(box.transform,"+"+item.ValueAt(entry.Stat,level+1).ToString("0.#")+suffix,300,35,190,80,40).color=new Color(.38f,.94f,.5f);}
                else T(box.transform,max?"MAX":"Lv.1",285,40,200,70,32);
            }
            float bottom=690+statHeight;
            var flavor=B(panel.transform,"Relic description",0,bottom+18,840,90,Color.white);RelicChrome066.Apply(flavor,"flavor-box");
            var description=T(flavor.transform,item.Stats.Any(e=>e.Stat==TreasureStat.MythicCapacity)?"Raises the Mythic limit by 1 every 2 levels.":"Passive bonuses apply to all allies.\nCollect shards and gold to strengthen this relic.",0,8,800,74,28);description.font=UiFonts.Body;
            var buy=Btn(panel.transform,"UpgradeRelic",0,bottom+140,720,150,Color.white,()=>{if(owned==null||max)return;int before=owned.Level;if(TreasureRoll.Upgrade(item)){RefreshReviewUi();ShowRelicDetail(selectedRelic);RelicUpgraded(item,before);}});
            bool affordable=owned!=null&&GameProgress.Gold>=price,ready=owned!=null&&owned.Shards>=required&&affordable&&!max;
            RelicChrome066.Apply(buy.GetComponent<Image>(),"btn-upgrade-"+(max?"max":ready?"ready":"poor"));buy.GetComponent<Image>().raycastTarget=true;
            var dim=buy.GetComponent<ScreenChrome.DimWhenDisabled>();if(dim)dim.enabled=false;buy.transition=Selectable.Transition.ColorTint;var colors=buy.colors;colors.normalColor=Color.white;colors.disabledColor=Color.white;colors.pressedColor=new Color(.8f,.8f,.8f);buy.colors=colors;buy.interactable=ready;
            if(max)T(buy.transform,"MAX",0,0,680,150,64);
            else if(owned==null)T(buy.transform,"NOT OWNED",0,0,680,150,48);
            else{Icon(buy.transform,Resources.Load<Sprite>("HomeChrome/coin"),-190,37,76);var cost=T(buy.transform,price.ToString("N0"),55,0,490,150,64);cost.color=affordable?Color.white:new Color(1,.36f,.32f);}
            var previous=Btn(panel.transform,"Previous",-390,220,100,110,Color.white,()=>ShowRelicDetail(selectedRelic-1));previous.GetComponent<Image>().sprite=Resources.Load<Sprite>("Glyphs/back");previous.GetComponent<Image>().color=Color.white;previous.transition=Selectable.Transition.ColorTint;
            var next=Btn(panel.transform,"Next",390,220,100,110,Color.white,()=>ShowRelicDetail(selectedRelic+1));next.GetComponent<Image>().sprite=Resources.Load<Sprite>("Glyphs/next");next.GetComponent<Image>().color=Color.white;next.transition=Selectable.Transition.ColorTint;
            Canvas.ForceUpdateCanvases();statContent.anchoredPosition=Vector2.zero;scroll.verticalNormalizedPosition=1;
        }
        GameObject ShowRelicResults(System.Collections.Generic.List<TreasureRoll.Result> got,int opened,Action continued)
        {
            if(resultsOverlay){resultsOverlay.SetActive(false);Destroy(resultsOverlay);}
            var overlay=B(transform,"OpenResults",0,0,1125,2436,new Color(.075f,.09f,.17f));
            resultsOverlay=overlay.gameObject;
            var full=overlay.rectTransform;full.anchorMin=Vector2.zero;full.anchorMax=Vector2.one;full.offsetMin=full.offsetMax=Vector2.zero;
            var canvas=overlay.gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=450;
            overlay.gameObject.AddComponent<GraphicRaycaster>();
            var safe=R(overlay.transform,"SafeArea",0,0,0,0);SafeAreaRoot.Attach(safe);

            var page=R(safe,"ResultsContent",0,0,1060,2250);page.anchorMin=page.anchorMax=page.pivot=Vector2.one*.5f;page.anchoredPosition=Vector2.zero;
            for(int i=0;i<15;i++)
            {
                var diamond=B(full,"Diamond",0,0,90,90,new Color(.6f,.5f,.9f,.045f));
                diamond.rectTransform.SetAsFirstSibling();
                diamond.rectTransform.anchorMin=diamond.rectTransform.anchorMax=new Vector2((i%3+.5f)/3,1-(i/3+.5f)/5);
                diamond.rectTransform.pivot=Vector2.one*.5f;
                diamond.rectTransform.localRotation=Quaternion.Euler(0,0,45);diamond.raycastTarget=false;
            }
            var ribbon=Icon(page,ResultScreenArt.Get(0),0,0,1040);ribbon.rectTransform.sizeDelta=new Vector2(1040,300);
            T(ribbon.transform,"RELICS RECEIVED",0,45,910,180,72);
            T(page,opened.ToString("N0")+" keys opened",0,300,1000,80,42);
            var groups=got.Where(r=>r.Item!=null).GroupBy(r=>r.Item.Id).OrderByDescending(g=>g.First().Item.Tier).ThenBy(g=>g.First().Item.DisplayName).ToArray();
            long total=got.Sum(r=>(long)r.ShardsGranted);
            var summary=B(page,"Summary",0,415,1020,240,Color.white);BattleUiSkin.Skin(summary,BattleUiSkin.Navy);
            T(summary.transform,total.ToString("N0"),-250,15,470,130,106);T(summary.transform,"TOTAL SHARDS",-250,150,470,70,34);
            T(summary.transform,groups.Length.ToString("N0"),250,15,470,130,106);T(summary.transform,"relic types",250,150,470,70,34);
            var viewport=R(page,"RewardsScroll",0,690,1040,1350);viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color=new Color(0,0,0,.001f);
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;
            scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=65;
            var content=R(viewport,"Content",0,0,1020,Mathf.Max(1350,Mathf.CeilToInt(groups.Length/3f)*440));scroll.content=content;
            CollectionScrollHint.Install(scroll);
            for(int i=0;i<groups.Length;i++)
            {
                var group=groups[i];var item=group.First().Item;float x=(i%3-1)*340,y=i/3*440;
                var card=B(content,"Reward",x,y,320,420,TierColor(item.Tier));BattleUiSkin.Skin(card,BattleUiSkin.Neutral);card.color=TierColor(item.Tier);card.raycastTarget=false;
                var iconCrop=R(card.transform,"IconCrop",0,15,280,230);iconCrop.gameObject.AddComponent<RectMask2D>();
                var icon=Icon(iconCrop,item.Icon,0,0,220);
                RelicResultIconFit.Apply(icon);
                T(card.transform,item.DisplayName,0,250,300,90,34);
                long granted=group.Sum(r=>(long)r.ShardsGranted);
                T(card.transform,granted>0?"×"+granted.ToString("N0"):"MAX",0,335,300,75,64);
                if(group.Any(r=>r.IsNew))
                {
                    var badge=B(card.transform,"NewBadge",-95,15,105,55,Color.white);BattleUiSkin.Skin(badge,BattleUiSkin.Green);
                    T(badge.transform,"NEW",0,0,100,55,28);
                }
            }
            if(groups.Length==0)T(content,"No relics received",0,150,1000,100,42);
            var done=Btn(page,"Continue",0,2090,1020,145,Color.white,()=>{if(continued!=null)continued();else Destroy(overlay.gameObject);});
            T(done.transform,"CONTINUE",0,0,1000,145,64);
            done.onClick.AddListener(()=>done.interactable=false);
            Canvas.ForceUpdateCanvases();content.anchoredPosition=Vector2.zero;scroll.verticalNormalizedPosition=1;
            float fit=Mathf.Min(1,Mathf.Min((safe.rect.width-35)/1060,(safe.rect.height-40)/2250));page.localScale=Vector3.one*Mathf.Max(.1f,fit);
            return overlay.gameObject;
        }

        Image relicIcon; Text relicLevel;
        readonly System.Collections.Generic.List<(Text label,TreasureStat stat,string suffix)> relicStats=new System.Collections.Generic.List<(Text,TreasureStat,string)>();
        // ANIM-004 relic: icon sang len, Lv. nhay xanh, tung chi so chay tu muc cu len muc moi.
        void RelicUpgraded(TreasureItem item,int before)
        {
            RelicShine.Play(relicIcon);
            UiPulse.Play(relicLevel);
            foreach(var s in relicStats)StatCountUp.Play(s.label,item.ValueAt(s.stat,before),item.ValueAt(s.stat,before+1),"+",s.suffix);
        }
        IEnumerator OpenEveryKey()
        {
            if(revealing || database==null || balance==null)yield break;
            int count=GameProgress.Keys;if(count<=0)yield break;
            revealing=true;openAll.interactable=false;
            // Debit, grants and pity commit together; failure leaves keys untouched.
            if(!GameProgress.TryOpenChest(count,database,balance,rng,out var got)){revealing=false;RefreshReviewUi();yield break;}
            // Rewards granted and saved before presentation; no per-result animation for huge batches.
            RefreshReviewUi();
            // ANIM-003: ruong rung, bat nap, shard bay — mot chuoi du mo bao nhieu chia.
            yield return ChestOpenReveal.Play(reviewRoot,count);
            bool dismissed=false;
            var overlay=ShowRelicResults(got,count,()=>dismissed=true);
            while(!dismissed)yield return null;
            Destroy(overlay);revealing=false;RefreshReviewUi();
        }
    }
}
