using System.Collections.Generic;
using Project.Battle;
using UnityEngine;
namespace Project.Visual
{
    /// <summary>Colored contact/heal animation. Bounded pool, no gameplay callbacks.</summary>
    [DefaultExecutionOrder(10010)]
    public sealed class CombatAccent066:MonoBehaviour
    {
        static readonly Dictionary<string,Sprite[]> clips=new();static readonly List<CombatAccent066> pool=new();
        static BattleFlow currentFlow;
        const int Limit=48;SpriteRenderer art;Sprite[] frames;BattleFlow flow;float age,duration;bool playing;Unit healTarget;bool followsFeet;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset(){clips.Clear();pool.Clear();currentFlow=null;}
        static Sprite[] Load(string kind)
        {
            if(clips.TryGetValue(kind,out var clip))return clip;
            int n=kind=="melee"?5:kind=="crit"||kind=="heal"?6:4;clip=new Sprite[n];
            for(int i=0;i<n;i++){clip[i]=Resources.Load<Sprite>("CombatVfx066/"+kind+"-"+i);if(!clip[i])return null;}
            clips[kind]=clip;return clip;
        }
        public static bool PlayHealing(Unit target) => target && Play("heal",target.transform.position,.7f,healTarget:target);

        public static bool Play(string kind,Vector3 point,float width,int layer=0,int order=500,BattleFlow battle=null,bool mirror=false,Unit healTarget=null)
        {
            if(!Project.UI.SharedSettings.EffectsEnabled)return false;
            if(!battle){if(!currentFlow)currentFlow=Object.FindFirstObjectByType<BattleFlow>();battle=currentFlow;}
            if(battle&&battle.Current!=BattleFlow.Phase.Marching&&battle.Current!=BattleFlow.Phase.Fighting)return false;
            var clip=Load(kind);if(clip==null)return false;CombatAccent066 fx=null;
            for(int i=pool.Count-1;i>=0;i--){if(!pool[i]){pool.RemoveAt(i);continue;}if(!pool[i].playing)fx=pool[i];}
            if(!fx&&pool.Count<Limit){fx=new GameObject("Combat accent 066").AddComponent<CombatAccent066>();fx.art=fx.gameObject.AddComponent<SpriteRenderer>();pool.Add(fx);}
            if(!fx){fx=pool[0];foreach(var p in pool)if(p.age>fx.age)fx=p;}
            fx.frames=clip;fx.age=0;fx.duration=clip.Length/12f;fx.flow=battle;fx.playing=true;fx.healTarget=healTarget;fx.followsFeet=healTarget!=null;
            fx.transform.position=point;float s=Mathf.Clamp(width,.35f,1.8f)/clip[0].bounds.size.x;fx.transform.localScale=new Vector3(mirror?-s:s,s,s);
            fx.art.sortingLayerID=layer;fx.art.sortingOrder=order;fx.art.color=Color.white;fx.art.sprite=clip[0];fx.gameObject.SetActive(true);if(fx.followsFeet)fx.PlaceHealing();return true;
        }
        void Update()
        {
            if(!playing)return;
            if(!Project.UI.SharedSettings.EffectsEnabled||flow&&flow.Current!=BattleFlow.Phase.Marching&&flow.Current!=BattleFlow.Phase.Fighting){Hide();return;}
            if(Project.UI.SharedSettings.IsPaused)return;
            age+=Time.deltaTime;if(age>=duration){Hide();return;}art.sprite=frames[Mathf.Min(frames.Length-1,(int)(age*12))];
        }
        void LateUpdate()
        {
            if (!playing || !followsFeet) return;
            if (!healTarget || !healTarget.IsAlive) { Hide(); return; }
            PlaceHealing();
        }

        void PlaceHealing()
        {
            var fit = UnitEffectFit.For(healTarget);
            // Ground ellipse in the 256 px source: 164 px wide, centred at (128, 209) from the top.
            UnitEffectFit.PlaceAt(transform, art.sprite, fit.Feet, new Vector2(.5f, 47f / 256f),
                new Vector2(fit.FootWidth * 1.14f * 256f / 164f, fit.Height * 1.10f));
        }

        void Hide(){playing=false;healTarget=null;followsFeet=false;gameObject.SetActive(false);}void OnDestroy(){pool.Remove(this);}
    }
}
