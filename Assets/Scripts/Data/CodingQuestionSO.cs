using UnityEngine;

namespace OopLab
{
    // OOP3 retains its serialized value for old assets; gameplay now uses two bosses.
    public enum CourseLevel { OOP1, OOP2, OOP3 }

    public enum QuestionKind { Write, Output, Complete, Debug }
    public enum CodeEffect { Normal, TripleThrow, IcePear, FirePear }

    [CreateAssetMenu(menuName = "OOP Lab/Kodlama Sorusu", fileName = "KodSorusu")]
    public sealed class CodingQuestionSO : ScriptableObject
    {
        public CourseLevel CourseLevel;
        public QuestionKind Kind;
        public CodeEffect Effect;
        public string Title;
        public string Topic;
        [Tooltip("Hata sorularında ilk neden doğrudur. Terminal seçenekleri karıştırır.")]
        public string[] Causes;
        [Range(1, 14)] public int DifficultyLevel = 1;
        [TextArea(2, 5)] public string QuestionPrompt;
        [TextArea(2, 6)] public string CodeSnippet;
        [TextArea] public string CompilerHint;
        [Tooltip("Kısa, farklı bir örnek. Boşsa tahtada mevcut ipucu gösterilir.")]
        public string BoardExample;
        public string[] ValidationPatterns;
        public string[] AcceptedExamples;
        [Min(1)] public int BaseDamage = 23;
        [TextArea] public string Explanation;
        public bool IsValid => !string.IsNullOrWhiteSpace(QuestionPrompt) && DifficultyLevel >= 1 &&
            (CourseLevel == CourseLevel.OOP1 || CourseLevel == CourseLevel.OOP2) &&
            DifficultyLevel <= SampleQuestionFactory.MaxDifficulty(CourseLevel) &&
            BaseDamage >= (Effect == CodeEffect.TripleThrow ? 3 : 1) &&
            (Kind != QuestionKind.Debug || (Causes != null && Causes.Length == 3)) &&
            (Kind == QuestionKind.Output
                ? AcceptedExamples != null && AcceptedExamples.Length > 0 && !string.IsNullOrWhiteSpace(AcceptedExamples[0])
                : CodeValidator.ArePatternsValid(ValidationPatterns));
    }
}
