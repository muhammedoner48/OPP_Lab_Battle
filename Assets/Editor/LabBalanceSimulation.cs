using System.Text;
using OopLab;
using UnityEditor;
using UnityEngine;

public static class LabBalanceSimulation
{
    // Model the default bank and independent answers without changing a scene or the game's RNG.
    [MenuItem("Tools/OOP Lab/Oyun Dengesini Test Et")]
    public static void Run()
    {
        const int trials = 10000;
        var report = new StringBuilder("OOP Lab • Varsayılan sorularla simülasyon\nDoğru yanıt olasılığı / OOP 1 geçişi / İki dersi bitirme\n");
        foreach (int accuracy in new[] { 50, 60, 70, 75, 80, 85, 90, 100 })
        {
            int first = 0, wins = 0;
            for (int i = 0; i < trials; i++)
            {
                var random = new System.Random(46753 + i * 31);
                int motivation = 100;
                if (!Pass(CourseLevel.OOP1, accuracy, random, ref motivation)) continue;
                first++;
                motivation = Mathf.Min(100, motivation + CombatBalance.CourseRecovery);
                if (Pass(CourseLevel.OOP2, accuracy, random, ref motivation)) wins++;
            }
            report.AppendLine($"%{accuracy}    /    %{first * 100f / trials:F2}    /    %{wins * 100f / trials:F2}");
        }
        Debug.Log(report.ToString());
    }

    private static bool Pass(CourseLevel course, int accuracy, System.Random random, ref int motivation)
    {
        int health = CombatBalance.BossHealth(course);
        int level = 1, charge = 0;
        while (motivation > 0 && health > 0)
        {
            bool correct = random.Next(100) < accuracy;
            if (correct)
            {
                health -= Mathf.RoundToInt(SampleQuestionFactory.DamageAt(level) * CombatBalance.Multiplier(charge));
                level = Mathf.Min(level + 1, SampleQuestionFactory.MaxDifficulty(course));
            }
            else motivation -= CombatBalance.MistakeCost(course, level);
            charge = CombatBalance.NextCharge(charge, correct);
        }
        return health <= 0;
    }
}
