using System;
using System.Linq;
using Project.Data;
using Project.Gacha;

namespace UnityEngine
{
    public class ScriptableObject { }
    public class CreateAssetMenuAttribute : Attribute { public string fileName, menuName; }
    public class HeaderAttribute : Attribute { public HeaderAttribute(string text) { } }
    public class TooltipAttribute : Attribute { public TooltipAttribute(string text) { } }
}

namespace Project.Data
{
    public enum Race { Human, Elf, Dead, Monster, Machine }
}

static class StageBuffRollTests
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static void Main()
    {
        var balance = new GameBalance();
        Check(balance.WavesForLevel(3) == 20, "Chapter 1-3 has 20 waves");
        var bossWaves = Enumerable.Range(0, 22).Where(GameBalance.IsChapterThreeBossWave);
        Check(bossWaves.SequenceEqual(new[] { 5, 10, 15, 20 }), "boss/item waves");
        for (int wave = 1; wave <= balance.WavesForLevel(3); wave++)
        {
            Check(GameBalance.ChapterThreeRegularEnemies(wave) + (GameBalance.IsChapterThreeBossWave(wave) ? 1 : 0) == 8,
                "eight total enemies");
            Check(GameBalance.ChapterThreeHpBonus(wave) == (wave - 1) * 50, "enemy HP ramp");
            Check(GameBalance.ChapterThreeAttackBonus(wave) == (wave - 1) * 10, "enemy ATK ramp");
        }
        Check(GameBalance.ChapterThreeBossMultiplier == 20, "boss stat multiplier");

        var rng = new Random(22);
        for (int allyCells = 0; allyCells <= 6; allyCells++)
        {
            var weights = new int[7];
            weights[allyCells] = 1;
            var cells = SixSlotRollGenerator.Generate(rng, weights, false);
            var payout = RollResolver.Resolve(cells, balance, rng);
            Check(cells.Length == 6 && cells.Count(cell => cell == RollCellKind.Ally) == allyCells,
                "no-buff roll preserves the selected ally weight group");
            Check(!cells.Contains(RollCellKind.Buff) && payout.BuffAdds.Count == 0, "no buff result");
            Check(payout.CoinAwarded > 0 || payout.AllyGrants.Count > 0, "roll grants a reward");
        }
        Check(Enumerable.Range(0, 100).Any(_ => SixSlotRollGenerator.Generate(rng, balance.AllyCountWeights)
            .Contains(RollCellKind.Buff)), "default rolls still include buffs");
        Console.WriteLine("PASS: Chapter 1-3 wave plan, stat ramp, boss and item schedule, no-buff rolls.");
    }
}
