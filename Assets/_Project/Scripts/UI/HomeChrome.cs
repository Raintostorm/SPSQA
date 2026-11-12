using UnityEngine;
using UnityEngine.UI;
using Project.Meta;

namespace Project.UI
{
    public sealed class HomeChrome : MonoBehaviour
    {
        Font font;
        readonly Image[] dockSelections = new Image[5];

        void SelectDock(int selected)
        {
            for (int i = 0; i < dockSelections.Length; i++)
                if (dockSelections[i]) dockSelections[i].gameObject.SetActive(i == selected);
        }
        GameObject notice;
        Text gemLabel;
        int shownGems=-1;
        Image alliesDot,relicsDot;
        float dotTimer;
        readonly EventPreviewScreen.Session eventPreview = new();
        void Update()
        {
            if(gemLabel && shownGems!=GameProgress.Gems){shownGems=GameProgress.Gems;AnimatedCounter.Wallet(gemLabel,shownGems,"gems");}
            // Quet lai dinh ky chu khong chi luc dung: nguoi choi nang cap roi quay ve Home,
            // cham do phai tat ngay, khong doi mo lai man.
            dotTimer-=Time.unscaledDeltaTime;if(dotTimer>0)return;dotTimer=.5f;
            var current = transform.parent.Find("GemEconomyScreen");
            if (current && current.gameObject.activeInHierarchy)
                SelectDock(current.GetComponent<GemEconomyScreen>().IsShop ? 0 : 1);
            else SelectDock(SharedSettings.HomeMenuOpen ? 4 : -1);
            if(alliesDot)alliesDot.enabled=HomeSignals.AlliesReady();
            if(relicsDot)relicsDot.enabled=HomeSignals.RelicsReady();
        }

        /// <summary>Cham do goc tren phai mot nut dock.</summary>
        Image Dot(Transform parent)
        {
            var r=Rect("Signal",parent,Vector2.one*.5f,new Vector2(72,62),new Vector2(42,42));
            var image=r.gameObject.AddComponent<Image>();
            image.sprite=Resources.Load<Sprite>("Badges/dot");
            image.preserveAspect=true;image.raycastTarget=false;image.enabled=false;
            return image;
        }
        public static HomeChrome Build(Transform parent,Text gold,Text keys,Button mercenaries,Button relics)
        {
            var go=new GameObject("HomeChrome",typeof(RectTransform));go.transform.SetParent(parent,false);
            var self=go.AddComponent<HomeChrome>();self.font=UiFonts.Display;
            var r = go.GetComponent<RectTransform>();
            var safeRoot = SafeAreaRoot.Attach(r);
            var bottom = self.Rect("Dock background extension", parent, Vector2.zero, Vector2.zero, Vector2.zero);
            bottom.SetSiblingIndex(r.GetSiblingIndex());
            var fill = bottom.gameObject.AddComponent<Image>();
            fill.color = new Color(.18f,.14f,.28f);
            fill.raycastTarget = false;
            safeRoot.ExtendBottom(bottom);
            self.Wallet(gold,"coin",new Vector2(-710,-160),new Vector2(290,95));
            self.Wallet(keys,"key",new Vector2(-380,-160),new Vector2(250,95));
            self.gemLabel=new GameObject("GemBalance",typeof(RectTransform),typeof(Text)).GetComponent<Text>();self.gemLabel.transform.SetParent(go.transform,false);self.gemLabel.font=self.font;
            self.Wallet(self.gemLabel,"gem",new Vector2(-40,-160),new Vector2(270,95));
            var dock=self.Rect("Navigation",r,Vector2.one*.5f,Vector2.zero,new Vector2(LayoutClass.Width,168));
            LayoutClass.Anchor(dock,.5f,LayoutClass.Dock(LayoutClass.Current)*.5f);
            for(int i=0;i<5;i++)
            {
                float x=(i-2)*220;
                Button button=i==2?mercenaries:i==3?relics:null;
                if(!button){var b=self.Rect("Nav"+i,dock,Vector2.one*.5f,new Vector2(x,0),new Vector2(168,168));b.gameObject.AddComponent<Image>().color=Color.clear;button=b.gameObject.AddComponent<Button>();}
                else {button.transform.SetParent(dock,false);BattleUiSkin.Place(button.GetComponent<RectTransform>(),Vector2.one*.5f,new Vector2(x,0),new Vector2(168,168));}
                ButtonPress.Attach(button);
                var active = self.Rect("Selected tab", button.transform, Vector2.one * .5f, Vector2.zero, new Vector2(158,158)).gameObject.AddComponent<Image>();
                BattleUiSkin.Skin(active,BattleUiSkin.Blue);
                active.transform.SetAsFirstSibling();
                active.raycastTarget = false;
                active.gameObject.SetActive(false);
                int tab = i;
                self.dockSelections[i] = active;
                button.onClick.AddListener(() => self.SelectDock(tab));
                var bg=button.GetComponent<Image>();bg.sprite=null;bg.color=Color.clear;button.transition=Selectable.Transition.ColorTint;
                foreach(Transform child in button.transform)if(child != active.transform)child.gameObject.SetActive(false);
                if(i<4)self.Art(button.transform,new[]{"shop","orb","mercenaries","relics"}[i],Vector2.zero,new Vector2(118,118));
                if(i==2)self.alliesDot=self.Dot(button.transform);
                if(i==3)self.relicsDot=self.Dot(button.transform);
                if(i==4){var menu=Resources.Load<Sprite>("Glyphs/menu");if(menu){var g=new GameObject("Glyph",typeof(RectTransform),typeof(Image)).GetComponent<Image>();g.transform.SetParent(button.transform,false);g.sprite=menu;g.preserveAspect=true;g.raycastTarget=false;g.rectTransform.sizeDelta=new Vector2(110,110);}else self.Label(button.transform,"☰",Vector2.zero,new Vector2(130,130),85);}
                if(i==0)button.onClick.AddListener(()=>GemEconomyScreen.Show(parent,true));
                if(i==1)button.onClick.AddListener(()=>GemEconomyScreen.Show(parent,false));
                if(i==4)button.onClick.AddListener(SharedSettings.OpenHomeMenu);
                if(i<4){var line=self.Rect("Divider",dock,Vector2.one*.5f,new Vector2(x+110,0),new Vector2(3,115));var separator=line.gameObject.AddComponent<Image>();separator.color=new Color(.1f,.08f,.18f);separator.raycastTarget=false;}
            }
            self.EventButton(parent, r, "Quest", "quest", EventPreviewScreen.Page.Quest, new Vector2(.5f, 0), new Vector2(-445, 500));
            self.BuildEventList(parent);
            return self;
        }

        void BuildEventList(Transform home)
        {
            const float width = 204, rowHeight = 180, footerHeight = 88, inset = 10;
            var list = Rect("Events", transform, Vector2.one, new Vector2(-30, -790), new Vector2(width, 0));
            var background = list.gameObject.AddComponent<Image>();
            BattleUiSkin.Skin(background, BattleUiSkin.Neutral);
            background.color = new Color(.08f, .12f, .22f, .94f);
            background.raycastTarget = false;

            var top = new Vector2(.5f, 1);
            var entries = Rect("Event entries", list, top, new Vector2(0, -inset), new Vector2(width, rowHeight * 2 + 8));
            EventButton(home, entries, "Lucky Reward", "lucky", EventPreviewScreen.Page.Lucky, top, Vector2.zero);
            EventButton(home, entries, "Spin!", "spin", EventPreviewScreen.Page.Spin, top, new Vector2(0, -rowHeight));

            var footer = Rect("Toggle events", list, top, Vector2.zero, new Vector2(width - inset * 2, footerHeight));
            var touch = footer.gameObject.AddComponent<Image>();
            var toggle = footer.gameObject.AddComponent<Button>();
            toggle.targetGraphic = touch;
            ButtonPress.ExpandTouch(toggle, 132, -22);
            var caption = EventLabel(footer, "Events", new Vector2(0, 16), new Vector2(160, 38), 29);
            var arrow = Rect("Chevron", footer, Vector2.one * .5f, Vector2.zero, Vector2.one * 40).gameObject.AddComponent<Image>();
            arrow.sprite = Resources.Load<Sprite>("Glyphs/back");
            arrow.preserveAspect = true;
            arrow.raycastTarget = false;
            ScreenChrome.ButtonArt(touch, "slate");

            void SetExpanded(bool expanded)
            {
                float rows = expanded ? rowHeight * 2 + 8 : 0;
                entries.gameObject.SetActive(expanded);
                list.sizeDelta = new Vector2(width, rows + footerHeight + inset * 2);
                footer.anchoredPosition = new Vector2(0, -rows - inset);
                caption.gameObject.SetActive(!expanded);
                arrow.rectTransform.anchoredPosition = new Vector2(0, expanded ? 0 : -17);
                arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, expanded ? -90 : 90);
            }

            toggle.onClick.AddListener(() => SetExpanded(!entries.gameObject.activeSelf));
            SetExpanded(true);
        }

        void EventButton(Transform home, Transform parent, string title, string icon,
            EventPreviewScreen.Page page, Vector2 anchor, Vector2 position)
        {
            var rect = Rect(title, parent, anchor, position, new Vector2(184, 150));
            var background = rect.gameObject.AddComponent<Image>();
            var art = Rect("Art", rect, Vector2.one * .5f, new Vector2(0, 18), new Vector2(82, 82)).gameObject.AddComponent<Image>();
            art.sprite = Resources.Load<Sprite>("EventPreview/" + icon);
            art.enabled = art.sprite;
            art.preserveAspect = true;
            art.raycastTarget = false;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => EventPreviewScreen.Show(home, page, eventPreview));
            EventLabel(rect, title, new Vector2(0, -43), new Vector2(158, 36), 29);
            ScreenChrome.Action(button, ScreenChrome.Role.Cancel);
        }

        Text EventLabel(Transform parent, string title, Vector2 position, Vector2 size, int fontSize)
        {
            var label = Label(parent, title, position, size, fontSize);
            UiFonts.SetRole(label);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 21;
            label.resizeTextMaxSize = fontSize;
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(.06f, .08f, .12f);
            outline.effectDistance = new Vector2(2, -2);
            return label;
        }

        void Wallet(Text value,string icon,Vector2 position,Vector2 size)
        {
            if(!value)return;
            var old=value.transform.parent;
            var wallet=Rect("Wallet",transform,new Vector2(1f,1f-LayoutClass.Top),new Vector2(position.x,0),size);
            var bg=wallet.gameObject.AddComponent<Image>();BattleUiSkin.Skin(bg,BattleUiSkin.Navy);
            value.transform.SetParent(wallet,false);BattleUiSkin.Place(value.rectTransform,Vector2.one*.5f,new Vector2(30,0),new Vector2(size.x-80,80));
            value.fontSize=48;value.resizeTextForBestFit=true;value.resizeTextMinSize=26;value.resizeTextMaxSize=48;value.fontStyle=FontStyle.Bold;value.alignment=TextAnchor.MiddleCenter;value.color=Color.white;
            if(old && old!=transform)old.gameObject.SetActive(false);
            Art(wallet,icon,new Vector2(-size.x*.5f+15,0),new Vector2(135,135));
        }
        RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
        {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);BattleUiSkin.Place(r,anchor,pos,size);return r;}
        void Art(Transform parent,string icon,Vector2 pos,Vector2 size)
        {var im=Rect(icon,parent,Vector2.one*.5f,pos,size).gameObject.AddComponent<Image>();im.sprite=Resources.Load<Sprite>((icon=="orb"||icon=="gem"?"Summon/":"HomeChrome/")+icon);im.preserveAspect=true;im.raycastTarget=false;}
        Text Label(Transform parent,string text,Vector2 pos,Vector2 size,int fontSize)
        {var label=Rect("Label",parent,Vector2.one*.5f,pos,size).gameObject.AddComponent<Text>();label.font=font;label.text=text;label.fontSize=fontSize;label.fontStyle=FontStyle.Bold;label.alignment=TextAnchor.MiddleCenter;label.color=Color.white;label.raycastTarget=false;return label;}
        void ShowNotice(string heading,string message)
        {
            if(notice)return;
            var shade=Rect("Notice",transform,Vector2.one*.5f,Vector2.zero,Vector2.zero);shade.anchorMin=Vector2.zero;shade.anchorMax=Vector2.one;shade.offsetMin=shade.offsetMax=Vector2.zero;notice=shade.gameObject;
            shade.gameObject.AddComponent<Image>().color=new Color(0,0,0,.7f);shade.gameObject.AddComponent<Button>().onClick.AddListener(()=>Destroy(notice));
            var panel=Rect("Panel",shade,Vector2.one*.5f,Vector2.zero,new Vector2(850,360));panel.gameObject.AddComponent<Image>().color=new Color(.12f,.15f,.23f);
            Label(panel,heading,new Vector2(0,100),new Vector2(800,90),56);Label(panel,message,Vector2.zero,new Vector2(800,90),36);Label(panel,"Tap to close",new Vector2(0,-110),new Vector2(800,70),30);
        }
    }
}
