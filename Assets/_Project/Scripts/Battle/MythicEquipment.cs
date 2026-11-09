using System.Collections.Generic;
using System.Collections;
using UnityEngine;
namespace Project.Battle
{
    /// <summary>Derived bonuses preserve component values when basic items are combined.</summary>
    public sealed class MythicEquipment:MonoBehaviour
    {
        readonly List<int> types=new();public IReadOnlyList<int> Types=>types;
        readonly List<SpriteRenderer> badges=new();Unit unit;
        public float SpeedBonus{get;private set;}public float StartingMana{get;private set;}
        public float ManaGainMultiplier{get;private set;}=1;
        static Sprite runicSword;
        bool slashRunning;readonly Queue<Vector3> kills=new();
        public void Add(int type)
        {
            types.Add(type);
            RefreshBonuses();
        }

        internal bool Replace(int component, int result)
        {
            int index = types.IndexOf(component);
            if (index < 0) return false;
            types[index] = result;
            if (index < badges.Count)
            {
                badges[index].sprite = Project.Data.BattleItemRecipes.Icon(result);
                badges[index].name = "Equipped " + Project.Data.BattleItemRecipes.Items[result].Name;
            }
            RefreshBonuses();
            return true;
        }

        void RefreshBonuses()
        {
            SpeedBonus = 0;
            StartingMana = 0;
            ManaGainMultiplier = 1;
            foreach (int type in types)
            {
                switch (type)
                {
                    case 0: SpeedBonus += .1f; break;
                    case 1: StartingMana += 20; break;
                    case 2: SpeedBonus += .5f; break;
                    case 3: SpeedBonus += .1f; StartingMana += 20; break;
                    case 4: StartingMana += 40; ManaGainMultiplier += .5f; break;
                }
            }
            GetComponent<MythicCombat>()?.RefreshStartingMana();
        }
        public void OnBasicAttackKill(Unit victim)
        {
            if(!types.Contains(3)||!victim)return;
            if(!unit)unit=GetComponent<Unit>();
            if(!unit.IsAlive||victim.Team==unit.Team)return;
            kills.Enqueue(victim.HitPoint);if(!slashRunning)StartCoroutine(SlashKills());
        }
        IEnumerator SlashKills()
        {
            slashRunning=true;
            while(kills.Count>0)
            {
                var point=kills.Dequeue();yield return null;
                if(!unit||!unit.IsAlive)break;
                var flow=FindFirstObjectByType<BattleFlow>();if(flow&&flow.Current!=BattleFlow.Phase.Fighting&&flow.Current!=BattleFlow.Phase.Marching)break;
                Unit target=null;float distance=float.MaxValue;
                foreach(var enemy in UnitRegistry.All)
                {if(!enemy||!enemy.IsAlive||enemy.Team==unit.Team||!enemy.Mythic.Deployed)continue;float d=(enemy.transform.position-point).sqrMagnitude;if(d<distance){distance=d;target=enemy;}}
                if(target)LaunchRunicSword(point,target);
            }
            kills.Clear();slashRunning=false;
        }
        void LaunchRunicSword(Vector3 origin,Unit target)
        {
            var shot=new GameObject("Runic Kunai projectile");
            shot.transform.position=origin;
            var contact=RangedShotStyle.Contact(target,origin);
            var delta=contact-origin;
            shot.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
            if(Project.UI.SharedSettings.EffectsEnabled)
            {
                if(!runicSword)runicSword=Resources.Load<Sprite>("BattleItems/Vfx/runic-sword");
                if(runicSword)
                {
                    var art=shot.AddComponent<SpriteRenderer>();
                    var body=unit.GetComponent<Project.Visual.FrameUnitVisual>()?.BodyRenderer;
                    var group=unit.GetComponent<UnityEngine.Rendering.SortingGroup>();
                    art.sprite=runicSword;
                    art.sortingLayerID=group?group.sortingLayerID:body?body.sortingLayerID:0;
                    art.sortingOrder=(group?group.sortingOrder:body?body.sortingOrder:150)+12;
                    shot.transform.localScale=Vector3.one*(.95f/runicSword.bounds.size.x);
                }
            }
            // Even point-blank kills give the sword time to travel visibly.
            shot.AddComponent<Projectile>().Launch(target,unit.AttackPower*.2f,12f,.06f,unit,
                basicAttack:false,impact:Project.Visual.RangedImpactKind.DarkSlash,minFlightTime:.18f);
        }

        void OnDisable(){StopAllCoroutines();kills.Clear();slashRunning=false;}
        void LateUpdate()
        {
            if(!unit)unit=GetComponent<Unit>();
            while(badges.Count<types.Count)
            {
                var badge=new GameObject("Equipped "+Project.Data.BattleItemRecipes.Items[types[badges.Count]].Name).AddComponent<SpriteRenderer>();
                badge.transform.SetParent(transform,false);badge.sprite=Project.Data.BattleItemRecipes.Icon(types[badges.Count]);badges.Add(badge);
            }
            var body=GetComponent<Project.Visual.FrameUnitVisual>()?.BodyRenderer;
            for(int i=0;i<badges.Count;i++)
            {
                var badge=badges[i];badge.enabled=unit.IsAlive&&(!body||body.enabled);if(!badge.enabled||!badge.sprite)continue;
                badge.sortingLayerID=body?body.sortingLayerID:0;badge.sortingOrder=(body?body.sortingOrder:0)+30;
                badge.transform.position=transform.position+new Vector3((i%3-(Mathf.Min(types.Count,3)-1)*.5f)*.27f,-.20f-(i/3)*.23f,0);
                float size=.25f/Mathf.Max(badge.sprite.bounds.size.x,badge.sprite.bounds.size.y);var parent=transform.lossyScale;
                badge.transform.localScale=new Vector3(size/Mathf.Max(.001f,Mathf.Abs(parent.x)),size/Mathf.Max(.001f,Mathf.Abs(parent.y)),1);
            }
        }
    }
}
