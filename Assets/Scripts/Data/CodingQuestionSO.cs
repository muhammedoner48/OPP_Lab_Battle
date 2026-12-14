using UnityEngine;

namespace OopLab
{
    // OOP3 retains its serialized value for old assets; gameplay now uses two bosses.
    public enum CourseLevel { OOP1, OOP2, OOP3 }

    [CreateAssetMenu(menuName = "OOP Lab/Kodlama Sorusu", fileName = "KodSorusu")]
    public sealed class CodingQuestionSO : ScriptableObject
    {
        public CourseLevel CourseLevel;
        [Range(1, 12)] public int DifficultyLevel = 1;
        [TextArea(2, 5)] public string QuestionPrompt;
        [TextArea(2, 6)] public string CodeSnippet;
        [TextArea] public string CompilerHint;
        public string[] ValidationPatterns;
        public string[] AcceptedExamples;
        [Min(1)] public int BaseDamage = 23;
        [TextArea] public string Explanation;
        public bool IsValid => !string.IsNullOrWhiteSpace(QuestionPrompt) && DifficultyLevel >= 1 &&
            DifficultyLevel <= 12 && (CourseLevel == CourseLevel.OOP1 || CourseLevel == CourseLevel.OOP2) &&
            BaseDamage > 0 &&
            CodeValidator.ArePatternsValid(ValidationPatterns);
    }
}
