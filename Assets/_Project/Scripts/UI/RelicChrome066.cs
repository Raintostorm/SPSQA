using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Project.Data;
namespace Project.UI
{
    /// <summary>Layered rarity art; no stats, costs or save logic.</summary>
    public static class RelicChrome066
    {
        static readonly Dictionary<string,Sprite> cache=new();
        public static string Key(Rank tier)=>tier switch{Rank.Rare=>"rare",Rank.Epic=>"epic",Rank.Legendary=>"legendary",_=>"common"};
        public static Color Tint(Rank tier)=>tier switch{Rank.Rare=>new Color(.227f,.557f,.941f),Rank.Epic=>new Color(.604f,.302f,1),Rank.Legendary=>new Color(1,.761f,.2f),_=>new Color(.51f,.565f,.643f)};
        public static Sprite Get(string path){if(!cache.TryGetValue(path,out var s)){s=Resources.Load<Sprite>("RelicChrome066/"+path);cache[path]=s;}return s;}
        public static void Apply(Image image,string path,Color? tint=null,bool sliced=true)
        {var sprite=Get(path);if(!sprite)return;image.sprite=sprite;image.type=sliced?Image.Type.Sliced:Image.Type.Simple;image.color=tint??Color.white;image.raycastTarget=false;}
    }
    public sealed class RelicShardPulse066:MonoBehaviour
    {
        Image art;Color original;float age;
        public static void Install(Image fill){var p=fill.gameObject.AddComponent<RelicShardPulse066>();p.art=fill;p.original=fill.color;}
        void Update(){if(!art||SharedSettings.IsPaused)return;if(!SharedSettings.EffectsEnabled){art.color=original;return;}age+=Time.unscaledDeltaTime;art.color=Color.Lerp(original,Color.white,.12f+.12f*Mathf.Sin(age*4));}
    }
}
