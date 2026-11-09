using Project.Battle;
using Project.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    /// <summary>Short UI-only acknowledgement, following the equipped unit.</summary>
    public sealed class BattleItemFeedback : MonoBehaviour
    {
        Unit target; RectTransform label; float end; Project.Visual.PrepUnitRing ring;
        int craftedType;
        public static void Equipped(Unit target, int craftedType)
        {
            if(!target)return;
            var go=new GameObject("Item equipped feedback");var feedback=go.AddComponent<BattleItemFeedback>();feedback.target=target;feedback.craftedType=craftedType;feedback.Build();
        }
        void Build()
        {
            bool crafted = craftedType >= 0;
            end=Time.unscaledTime+(crafted?1.65f:1.35f);ring=target.GetComponent<Project.Visual.PrepUnitRing>();if(ring)ring.EquipmentTarget=true;
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=480;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1125,2436);
            label=new GameObject("Equipped",typeof(RectTransform),typeof(Image)).GetComponent<RectTransform>();label.SetParent(transform,false);label.sizeDelta=new Vector2(320,80);BattleUiSkin.Skin(label.GetComponent<Image>(),BattleUiSkin.Dark);label.GetComponent<Image>().raycastTarget=false;
            var text=new GameObject("Text",typeof(RectTransform),typeof(Text)).GetComponent<Text>();text.transform.SetParent(label,false);BattleUiSkin.Place(text.rectTransform,Vector2.one*.5f,Vector2.zero,new Vector2(310,75));text.font=UiFonts.Display;text.fontSize=36;text.fontStyle=FontStyle.Bold;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.5f,1,.7f);text.text="✓  Equipped";text.raycastTarget=false;
            if (!crafted) return;

            label.sizeDelta = new Vector2(440, 104);
            text.rectTransform.anchoredPosition = new Vector2(40, 0);
            text.rectTransform.sizeDelta = new Vector2(350, 104);
            text.fontSize = 30;
            text.text = $"Forged\n{BattleItemRecipes.Items[craftedType].Name}";
            text.color = new Color(1f, .83f, .37f);
            var icon = new GameObject("Forged item", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(label, false);
            BattleUiSkin.Place(icon.rectTransform, Vector2.one * .5f, new Vector2(-165, 0), new Vector2(76, 76));
            icon.sprite = BattleItemRecipes.Icon(craftedType);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
        }
        void LateUpdate()
        {
            if(!target||!target.IsAlive||Time.unscaledTime>=end){Destroy(gameObject);return;}
            var camera=Camera.main;if(!camera)return;
            var point=camera.WorldToScreenPoint(target.HitPoint);
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,point,null,out var local);
            var rect=(RectTransform)transform;
            float inset = label.sizeDelta.x * .5f + 10;
            local.x=Mathf.Clamp(local.x,rect.rect.xMin+inset,rect.rect.xMax-inset);local.y=Mathf.Clamp(local.y+130,rect.rect.yMin+60,rect.rect.yMax-60);label.anchoredPosition=local;
            if (craftedType >= 0 && SharedSettings.EffectsEnabled)
            {
                float progress = Mathf.Clamp01((Time.unscaledTime - (end - 1.65f)) / .3f);
                label.localScale = Vector3.one * (.86f + .14f * progress + .16f * Mathf.Sin(Mathf.PI * progress));
            }
        }
        void OnDestroy(){if(ring&&!BattleItemDrag.IsDragging)ring.EquipmentTarget=false;}
    }
}
