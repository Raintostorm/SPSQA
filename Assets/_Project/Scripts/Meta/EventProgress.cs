using System;
using System.Collections.Generic;
using System.Globalization;
using Project.Data;

namespace Project.Meta
{
    [Serializable]
    public sealed class EventProgress
    {
        public const int BoneCoinsPerWave = 20;
        public enum Metric { Relics, Waves, Rolls, Enemies, Clover, Victories }

        [Serializable]
        public sealed class QuestPeriod
        {
            public string Key;
            public int Relics, Waves, Rolls, Enemies, Clover, Victories;
            public List<int> Claimed = new(), Chests = new();

            public int Read(Metric metric) => metric switch
            {
                Metric.Relics => Relics, Metric.Waves => Waves, Metric.Rolls => Rolls,
                Metric.Enemies => Enemies, Metric.Clover => Clover, Metric.Victories => Victories, _ => 0
            };

            internal void Add(Metric metric, int count)
            {
                switch (metric)
                {
                    case Metric.Relics: Relics = Plus(Relics, count); break;
                    case Metric.Waves: Waves = Plus(Waves, count); break;
                    case Metric.Rolls: Rolls = Plus(Rolls, count); break;
                    case Metric.Enemies: Enemies = Plus(Enemies, count); break;
                    case Metric.Clover: Clover = Plus(Clover, count); break;
                    case Metric.Victories: Victories = Plus(Victories, count); break;
                }
            }
        }

        public int Bones, SpinPoints, Clover;
        public string EventDay;
        public List<int> SpinClaimed = new(), LuckyClaimed = new();
        public QuestPeriod Daily = new(), Weekly = new(), Lifetime = new();

        public static int CloverFor(Rank rank) => rank switch
        {
            Rank.Common => 3, Rank.Rare => 9, Rank.Epic => 36, Rank.Legendary => 180, _ => 0
        };

        static int Plus(int value, int count) => (int)Math.Min(int.MaxValue, (long)Math.Max(0, value) + Math.Max(0, count));

        internal void Normalize()
        {
            Daily ??= new QuestPeriod();
            Weekly ??= new QuestPeriod();
            Lifetime ??= new QuestPeriod();
            foreach (var period in new[] { Daily, Weekly, Lifetime })
            {
                period.Claimed ??= new List<int>();
                period.Chests ??= new List<int>();
            }
            SpinClaimed ??= new List<int>();
            LuckyClaimed ??= new List<int>();
        }

        public static string PeriodKey(int tab, DateTime utc)
        {
            if (tab == 2) return "lifetime";
            var day = utc.ToUniversalTime().AddHours(7).Date;
            if (tab == 1) day = day.AddDays(-((int)day.DayOfWeek + 6) % 7);
            return day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        internal bool EnsureEventDay(DateTime utc)
        {
            string day = PeriodKey(0, utc);
            if (string.CompareOrdinal(day, EventDay) <= 0) return false;
            if (!string.IsNullOrEmpty(EventDay))
            {
                SpinPoints = Clover = 0;
                SpinClaimed.Clear();
                LuckyClaimed.Clear();
            }
            EventDay = day;
            return true;
        }

        public QuestPeriod Quest(int tab, DateTime utc, bool initialize = false)
        {
            if (tab == 2) return Lifetime;
            var key = PeriodKey(tab, utc);
            var current = tab == 0 ? Daily : Weekly;
            if (current.Key == key) return current;
            var next = new QuestPeriod { Key = key };
            if (initialize)
            {
                if (tab == 0) Daily = next;
                else Weekly = next;
            }
            return next;
        }

        void Add(Metric metric, int count, DateTime utc)
        {
            if (count <= 0) return;
            for (int tab = 0; tab < 3; tab++) Quest(tab, utc, true).Add(metric, count);
        }

        internal void RecordBattleRoll(int clover, DateTime utc)
        {
            EnsureEventDay(utc);
            Clover = Plus(Clover, clover);
            Add(Metric.Rolls, 1, utc);
            Add(Metric.Clover, clover, utc);
        }

        internal void RecordWave(bool won, int defeated, DateTime utc)
        {
            Add(Metric.Enemies, defeated, utc);
            if (!won) return;
            Bones = Plus(Bones, BoneCoinsPerWave);
            Add(Metric.Waves, 1, utc);
        }

        internal void RecordRelics(int count, DateTime utc) => Add(Metric.Relics, count, utc);
        internal void RecordVictory(DateTime utc) => Add(Metric.Victories, 1, utc);

        internal bool TrySpin(int cost, int earned, DateTime utc)
        {
            if (cost <= 0 || earned <= 0 || Bones < cost) return false;
            EnsureEventDay(utc);
            Bones -= cost;
            SpinPoints = Plus(SpinPoints, earned);
            return true;
        }
    }
}
