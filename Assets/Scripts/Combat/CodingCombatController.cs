using System;
using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    /// <summary>Untimed free-text combat, progressive tiers and an explicit two-boss lifecycle.</summary>
    public sealed class CodingCombatController : MonoBehaviour
    {
        [SerializeField] private StudentPlayer student;
        [SerializeField] private ProfessorBoss professor;
        [SerializeField] private CodingQuestionSO[] questions;
        [SerializeField, Min(1)] private int mistakeDamage = 18;
        [SerializeField, Min(0)] private float answerDelay = 2.5f;
        [SerializeField, Min(1)] private float transitionDelay = 3.5f;
        private readonly List<CodingQuestionSO> ownedQuestions = new List<CodingQuestionSO>();
        private readonly List<CodingQuestionSO> candidates = new List<CodingQuestionSO>();
        private CodingQuestionSO lastQuestion;
        private float nextQuestionDelay;
        private int streak;
        private bool started;
        private bool accepting;
        public StudentPlayer Student => student;
        public ProfessorBoss Professor => professor;
        public CodingQuestionSO CurrentQuestion { get; private set; }
        public CourseLevel Stage { get; private set; }
        public int DifficultyLevel { get; private set; } = 1;
        public string BossName => Stage == CourseLevel.OOP1 ? "Alper Gülbe (OOP 1)" : "OOP 2 Boss (Yakında / Stage 2)";
        public string SpeakerName => Stage == CourseLevel.OOP1 ? "Alper Hoca" : "OOP 2 Hocası";
        public string ProfessorPrompt => SpeakerName + ": " + (CurrentQuestion != null ? CurrentQuestion.QuestionPrompt : "Ders hazırlanıyor...");
        public float ComboMultiplier => 1f + Mathf.Min(streak, 8) * 0.25f;
        public bool LastHitCritical { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsTransitioning { get; private set; }
        public bool AcceptingAnswers => accepting && !IsFinished && !IsTransitioning;
        public event Action<CodingQuestionSO> QuestionChanged;
        public event Action<float> ComboChanged;
        public event Action<CourseLevel> StageChanged;
        public event Action<int> DifficultyChanged;
        public event Action<string> TransitionStarted;
        public event Action<bool, int, string> AnswerResolved;
        public event Action<bool> GameEnded;

        private void Awake()
        {
            if (student == null || professor == null)
            { Debug.LogError("Kod savaşı için öğrenci ve hoca referansları gereklidir.", this); enabled = false; return; }
            EnsureValidQuestionBank();
        }
        private void EnsureValidQuestionBank()
        {
            var valid = new List<CodingQuestionSO>(); var present = new HashSet<int>();
            if (questions != null) foreach (var q in questions)
                if (q != null && q.IsValid && q.DifficultyLevel <= SampleQuestionFactory.MaxDifficulty(q.CourseLevel))
                { valid.Add(q); present.Add((int)q.CourseLevel * 100 + q.DifficultyLevel); }
            var missing = new HashSet<int>();
            for (int stage = 0; stage < 2; stage++)
                for (int level = 1; level <= SampleQuestionFactory.MaxDifficulty((CourseLevel)stage); level++)
                    if (!present.Contains(stage * 100 + level)) missing.Add(stage * 100 + level);
            if (missing.Count > 0) foreach (var sample in SampleQuestionFactory.Create())
            {
                if (missing.Contains((int)sample.CourseLevel * 100 + sample.DifficultyLevel))
                { valid.Add(sample); ownedQuestions.Add(sample); }
                else Release(sample);
            }
            questions = valid.ToArray();
        }
        private static void Release(CodingQuestionSO q)
        { if (q == null) return; if (Application.isPlaying) Destroy(q); else DestroyImmediate(q); }
        private void OnEnable()
        {
            if (student != null) student.Died += Lose;
            if (professor != null) professor.Died += BossDefeated;
        }
        private void OnDisable()
        {
            if (student != null) student.Died -= Lose;
            if (professor != null) professor.Died -= BossDefeated;
        }
        private void OnDestroy() { foreach (var q in ownedQuestions) Release(q); }
        public void Begin()
        {
            if (started || IsFinished || !enabled || student == null || professor == null) return;
            started = true; StartStage(CourseLevel.OOP1);
        }
        private void StartStage(CourseLevel stage)
        {
            Stage = stage; DifficultyLevel = 1; streak = 0; IsTransitioning = false;
            CurrentQuestion = null; lastQuestion = null;
            professor.StartCourse(SampleQuestionFactory.BossHealth(stage));
            StageChanged?.Invoke(Stage); DifficultyChanged?.Invoke(DifficultyLevel); ComboChanged?.Invoke(ComboMultiplier);
            NextQuestion();
        }
        private void Update() { Tick(Time.deltaTime); }
        private void Tick(float dt)
        {
            if (!started || IsFinished) return;
            if (IsTransitioning)
            { nextQuestionDelay -= dt; if (nextQuestionDelay <= 0) StartStage(CourseLevel.OOP2); return; }
            if (!accepting)
            { nextQuestionDelay -= dt; if (nextQuestionDelay <= 0) NextQuestion(); return; }
            if (CurrentQuestion == null || !CurrentQuestion.IsValid) { NextQuestion(); return; }
        }
        public bool SubmitCode(string code)
        {
            if (!AcceptingAnswers || CurrentQuestion == null || !CurrentQuestion.IsValid) return false;
            Resolve(CodeValidator.Validate(CurrentQuestion, code), "Derleme Hatası! Beklenen yapıya dikkat et. ");
            return true;
        }
        private void Resolve(bool correct, string failure)
        {
            accepting = false; nextQuestionDelay = answerDelay;
            LastHitCritical = correct && ComboMultiplier >= 2f;
            int damage = correct ? Mathf.RoundToInt(CurrentQuestion.BaseDamage * ComboMultiplier) : mistakeDamage;
            if (correct)
            {
                streak++; DifficultyLevel = Mathf.Min(DifficultyLevel + 1, SampleQuestionFactory.MaxDifficulty(Stage));
                DifficultyChanged?.Invoke(DifficultyLevel);
            }
            else streak = 0;
            ComboChanged?.Invoke(ComboMultiplier);
            AnswerResolved?.Invoke(correct, damage, correct ?
                (LastHitCritical ? "KRİTİK DERLEME! " : "DOĞRU KOD! ") + CurrentQuestion.Explanation : failure + CurrentQuestion.CompilerHint);
            if (correct) professor.ReceiveCodeDamage(student.Terminal != null ? student.Terminal.Muzzle.position : student.transform.position, damage);
            else professor.AttackStudent(damage);
        }
        private void NextQuestion()
        {
            accepting = false; EnsureValidQuestionBank(); candidates.Clear();
            foreach (var q in questions)
                if (q != null && q.IsValid && q.CourseLevel == Stage && q.DifficultyLevel == DifficultyLevel) candidates.Add(q);
            if (candidates.Count == 0)
            { Debug.LogError("Bu aşama ve zorluk için geçerli soru bulunamadı.", this); enabled = false; return; }
            if (candidates.Count > 1) candidates.Remove(lastQuestion);
            CurrentQuestion = candidates[UnityEngine.Random.Range(0, candidates.Count)]; lastQuestion = CurrentQuestion;
            accepting = true;
            QuestionChanged?.Invoke(CurrentQuestion);
        }
        private void BossDefeated()
        {
            if (IsFinished || IsTransitioning) return;
            if (Stage == CourseLevel.OOP2) { Finish(true); return; }
            accepting = false; IsTransitioning = true; nextQuestionDelay = transitionDelay;
            TransitionStarted?.Invoke("Alper Gülbe Dersi Geçildi! OOP 2 Boss'una Geçiliyor...");
        }
        private void Lose() { Finish(false); }
        private void Finish(bool won)
        {
            if (IsFinished) return;
            IsFinished = true; accepting = false; IsTransitioning = false;
            professor.StopPatrol(); GameEnded?.Invoke(won);
        }
    }
}
