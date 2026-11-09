using UnityEngine;
using Project.Visual;
namespace Project.Battle
{
    // Per-instance combat state, never stored on shared definition assets.
    [DefaultExecutionOrder(50)]
    public sealed class EffectBuffUnit:MonoBehaviour
    {
        Unit unit;int hits,shieldWave=-1;float shield,slowUntil,slowAmount;
        Unit burnSource;float burnDamage;readonly BurnClock burn=new();
        public bool Burning=>unit&&unit.IsAlive&&unit.Mythic&&unit.Mythic.Deployed&&EffectBuffSystem.Current&&EffectBuffSystem.Current.CombatActive&&burn.Active(Time.time);
        public void Burn(Unit source,float damage){burnSource=source;burnDamage=damage;burn.Apply(Time.time);}
        void Update()
        {
            if(!unit.IsAlive||!EffectBuffSystem.Current||!EffectBuffSystem.Current.CombatActive){burn.Clear();return;}
            while(unit.IsAlive&&burn.TakeTick(Time.time))unit.TakeDamage(burnDamage,burnSource,false);
        }
        public float Shield=>shield;
        public bool Slowed=>enabled&&unit&&unit.IsAlive&&unit.Mythic&&unit.Mythic.Deployed&&Time.time<slowUntil;
        public float SpeedMultiplier=>Time.time<slowUntil?Mathf.Max(.2f,1-slowAmount):1f;
        void Awake(){unit=GetComponent<Unit>();if(!GetComponent<Project.Visual.SlowFrostVisual>())gameObject.AddComponent<Project.Visual.SlowFrostVisual>();if(!GetComponent<Project.Visual.BuffProcVisual>())gameObject.AddComponent<Project.Visual.BuffProcVisual>();}
        void OnEnable(){if(unit)unit.Died+=Died;}
        void OnDisable(){if(unit)unit.Died-=Died;burn.Clear();GetComponent<Project.Visual.BuffProcVisual>()?.Clear();}
        void Died(Unit dead){burn.Clear();slowUntil=0;shield=0;GetComponent<Project.Visual.BuffProcVisual>()?.Clear();}
        public void ResetRun(){burn.Clear();burnSource=null;hits=0;shieldWave=-1;shield=0;slowUntil=0;GetComponent<Project.Visual.BuffProcVisual>()?.Clear();}
        public void Slow(float amount){slowAmount=amount;slowUntil=Time.time+2;}
        public void WaveShield(int wave)
        {
            if (shieldWave == wave || !unit.IsAlive) return;
            shieldWave = wave;
            var effects = EffectBuffSystem.Current;
            int level = effects ? effects.Level(EffectBuffKind.Bodyguard) : 0;
            shield = unit.MaxHp * EffectBuffMath.ShieldFraction(level);
            if (shield > 0f) ShieldVisual.PlayGrant(unit);
        }

        public float Absorb(float damage)
        {
            float used = Mathf.Min(shield, damage);
            shield -= used;
            return damage - used;
        }
        public void BasicHit(Unit victim)
        {
            var effects=EffectBuffSystem.Current;if(!effects||!unit||unit.Team!=Data.UnitTeam.Ally)return;
            hits++;
            if(!EffectBuffMath.FourthHit(hits))return;
            if(effects.Has(EffectBuffKind.EmberTouch)&&victim&&victim.IsAlive)victim.Effects?.Burn(unit,unit.AttackPower*.2f*effects.Level(EffectBuffKind.EmberTouch));
            if(effects.Has(EffectBuffKind.FrostTouch)&&victim&&victim.IsAlive)victim.Effects?.Slow(.2f*effects.Level(EffectBuffKind.FrostTouch));
            if(effects.Has(EffectBuffKind.DoubleStrike)&&victim&&victim.IsAlive)
            {victim.TakeDamage(unit.AttackPower*EffectBuffMath.ExtraAttack(effects.Level(EffectBuffKind.DoubleStrike)),unit,false);effects.StrikeVisual(unit,victim);}
        }
    }
}
