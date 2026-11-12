using System;

namespace Project.Data
{
    public readonly struct UnitMilestones
    {
        public const int Step = 5;
        public const int Count = 6;
        public readonly float Hp, Attack, Speed, Crit;

        UnitMilestones(float hp = 0, float attack = 0, float speed = 0, float crit = 0)
        {
            Hp = hp;
            Attack = attack;
            Speed = speed;
            Crit = crit;
        }

        static readonly UnitMilestones[] melee = Cumulative(false);
        static readonly UnitMilestones[] ranged = Cumulative(true);

        public static UnitMilestones At(int level, bool isRanged) => level switch
        {
            5 => new UnitMilestones(hp: .12f),
            10 => new UnitMilestones(attack: .10f),
            15 => new UnitMilestones(speed: .08f),
            20 => new UnitMilestones(crit: .04f),
            25 => isRanged ? new UnitMilestones(crit: .04f) : new UnitMilestones(hp: .15f),
            30 => new UnitMilestones(.10f, .10f, .05f, .03f),
            _ => default,
        };

        public static UnitMilestones Earned(int level, bool isRanged) =>
            (isRanged ? ranged : melee)[Math.Clamp(level / Step, 0, Count)];

        static UnitMilestones[] Cumulative(bool isRanged)
        {
            var result = new UnitMilestones[Count + 1];
            for (int i = 1; i <= Count; i++)
            {
                var previous = result[i - 1];
                var next = At(i * Step, isRanged);
                result[i] = new UnitMilestones(previous.Hp + next.Hp, previous.Attack + next.Attack,
                    previous.Speed + next.Speed, previous.Crit + next.Crit);
            }
            return result;
        }
    }
}
