using UnityEngine;

namespace OopLab
{
    public static class CombatBalance
    {
        public const int MaxCharge = 8;
        public const int CourseRecovery = 100;

        public static float Multiplier(int charge) => 1f + Mathf.Clamp(charge, 0, MaxCharge) * .25f;
        public static int NextCharge(int charge, bool correct) =>
            Mathf.Clamp(charge + (correct ? 1 : -2), 0, MaxCharge);

        public static int MistakeCost(CourseLevel course, int level, int baseCost = 18)
        {
            int offset = course == CourseLevel.OOP2 ? (level <= 5 ? -2 : level <= 10 ? 0 : 2)
                : level <= 4 ? -4 : level <= 8 ? -2 : 0;
            return Mathf.Max(1, baseCost + offset);
        }

        public static int BossHealth(CourseLevel course)
        {
            int levels = SampleQuestionFactory.MaxDifficulty(course);
            int health = 0;
            for (int i = 1; i <= levels; i++)
            {
                float multiplier = Multiplier(i - 1);
                health += Mathf.RoundToInt(SampleQuestionFactory.DamageAt(i) * multiplier);
            }
            // Forgive one base hit worth of lost combo without allowing a level skip.
            return health - SampleQuestionFactory.DamageAt(levels);
        }
    }
}
