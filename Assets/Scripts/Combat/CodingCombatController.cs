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
        private readonly HashSet<CodingQuestionSO> seenAtLevel = new HashSet<CodingQuestionSO>();
        private CodingQuestionSO lastQuestion;
        private float nextQuestionDelay;
        private bool reviewing;
        public bool CanContinue => reviewing && !IsShowingAttack && nextQuestionDelay <= 0 && !IsFinished && !IsTransitioning;
        public bool IsShowingAttack { get; private set; }
        public float AttackMultiplier { get; private set; } = 1;
        public bool LastAnswerCorrect { get; private set; }
        private float impactTimer;
        private bool struck;
        private readonly QuestionKind[] route = new QuestionKind[12];
        private static int Slot(CodingQuestionSO q) =>
            ((int)q.CourseLevel * 100 + q.DifficultyLevel) * 4 + (int)q.Kind;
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
        private void Start()
        {
            // Older saved scenes may have a placeholder HP value before the terminal opens.
            if (!started) professor.ResetHealth(SampleQuestionFactory.BossHealth(Stage));
        }
        private void EnsureValidQuestionBank()
        {
            var valid = new List<CodingQuestionSO>(); var present = new HashSet<int>();
            if (questions != null) foreach (var q in questions)
                if (q != null && q.IsValid && q.DifficultyLevel <= SampleQuestionFactory.MaxDifficulty(q.CourseLevel))
                { valid.Add(q); present.Add(Slot(q)); }
            var missing = new HashSet<int>();
            for (int stage = 0; stage < 2; stage++)
                for (int level = 1; level <= SampleQuestionFactory.MaxDifficulty((CourseLevel)stage); level++)
                    for (int kind = 0; kind < (stage == 0 ? 4 : 1); kind++)
                    {
                        int slot = (stage * 100 + level) * 4 + kind;
                        if (!present.Contains(slot)) missing.Add(slot);
                    }
            if (missing.Count > 0) foreach (var sample in SampleQuestionFactory.Create())
            {
                if (missing.Contains(Slot(sample)))
                { valid.Add(sample); ownedQuestions.Add(sample); }
                else Release(sample);
            }
            questions = valid.ToArray();
        }
        private static void Release(CodingQuestionSO q)
        { if (q == null) return; if (Application.isPlaying) Destroy(q); else DestroyImmediate(q); }
        private void OnEnable()
        {
            if (student != null) { student.Died += Lose; student.Damaged += Impact; }
            if (professor != null) { professor.Died += BossDefeated; professor.Damaged += Impact; }
        }
        private void OnDisable()
        {
            if (student != null) { student.Died -= Lose; student.Damaged -= Impact; }
            if (professor != null) { professor.Died -= BossDefeated; professor.Damaged -= Impact; }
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
            CurrentQuestion = null; lastQuestion = null; reviewing = false;
            if (stage == CourseLevel.OOP1) ShuffleRoute();
            professor.StartCourse(SampleQuestionFactory.BossHealth(stage));
            StageChanged?.Invoke(Stage); DifficultyChanged?.Invoke(DifficultyLevel); ComboChanged?.Invoke(ComboMultiplier);
            NextQuestion();
        }
        private void ShuffleRoute()
        {
            // Shuffle each group separately so every four levels cover all formats.
            for (int start = 0; start < route.Length; start += 4)
            {
                for (int i = 0; i < 4; i++) route[start + i] = (QuestionKind)i;
                for (int i = start + 3; i > start; i--)
                {
                    int pick = UnityEngine.Random.Range(start, i + 1);
                    (route[i], route[pick]) = (route[pick], route[i]);
                }
                if (start > 0 && route[start] == route[start - 1])
                    (route[start], route[start + 1]) = (route[start + 1], route[start]);
            }
        }
        public void ContinueAfterAnswer()
        {
            if (CanContinue) NextQuestion();
        }
        private void Update() { Tick(Time.deltaTime); }
        private void Impact(int damage)
        {
            if (!IsShowingAttack) return;
            struck = true;
            impactTimer = 1.05f;
        }
        private void Tick(float dt)
        {
            if (!started || IsFinished) return;
            if (IsTransitioning)
            { nextQuestionDelay -= dt; if (nextQuestionDelay <= 0) StartStage(CourseLevel.OOP2); return; }
            if (IsShowingAttack)
            {
                nextQuestionDelay -= dt;
                impactTimer -= dt;
                if (impactTimer > 0) return;
                // The last hit deserves the same screen time as a normal hit.
                IsShowingAttack = false;
                if (!student.IsAlive) { Lose(); return; }
                if (!professor.IsAlive) { BossDefeated(); return; }
                if (struck) nextQuestionDelay = 0;
                return;
            }
            if (!accepting)
            { nextQuestionDelay -= dt; if (!reviewing && nextQuestionDelay <= 0) NextQuestion(); return; }
            if (CurrentQuestion == null || !CurrentQuestion.IsValid) { NextQuestion(); return; }
        }
        public bool SubmitCode(string code, int causeIndex = -1, bool review = false)
        {
            if (!AcceptingAnswers || CurrentQuestion == null || !CurrentQuestion.IsValid ||
                string.IsNullOrWhiteSpace(code)) return false;
            bool debug = CurrentQuestion.Kind == QuestionKind.Debug;
            if (debug && (causeIndex < 0 || causeIndex >= CurrentQuestion.Causes.Length)) return false;
            bool causeOk = !debug || causeIndex == 0;
            bool answerOk = CodeValidator.Validate(CurrentQuestion, code);
            reviewing = review;
            string failure = debug && causeOk ? "Neden doğru, düzeltmeyi kontrol et. " :
                !causeOk && answerOk ? "Düzeltme doğru, neden farklı. " : "Tekrar düşün. ";
            Resolve(answerOk && causeOk, failure);
            return true;
        }
        private void Resolve(bool correct, string failure)
        {
            accepting = false; nextQuestionDelay = answerDelay;
            // Snapshot the multiplier before advancing the streak. The HUD, pear and damage use this hit's value.
            LastAnswerCorrect = correct;
            AttackMultiplier = correct ? ComboMultiplier : 1f;
            LastHitCritical = correct && AttackMultiplier >= 2f;
            int damage = correct ? Mathf.RoundToInt(CurrentQuestion.BaseDamage * AttackMultiplier) : mistakeDamage;
            IsShowingAttack = Application.isPlaying && professor.VisualController != null;
            struck = false;
            impactTimer = 7f; // Safety if a projectile expires without reaching a target.
            if (correct)
            {
                streak++; DifficultyLevel = Mathf.Min(DifficultyLevel + 1, SampleQuestionFactory.MaxDifficulty(Stage));
                DifficultyChanged?.Invoke(DifficultyLevel);
            }
            else streak = 0;
            ComboChanged?.Invoke(ComboMultiplier);
            AnswerResolved?.Invoke(correct, damage, correct ?
                (LastHitCritical ? "KRİTİK! " : "DOĞRU! ") + CurrentQuestion.Explanation : failure + CurrentQuestion.Explanation);
            if (correct) professor.ReceiveCodeDamage(student.Terminal != null ? student.Terminal.Muzzle.position : student.transform.position, damage, AttackMultiplier);
            else professor.AttackStudent(damage);
        }
        private void NextQuestion()
        {
            accepting = false; reviewing = false; EnsureValidQuestionBank(); candidates.Clear();
            foreach (var q in questions)
                if (q != null && q.IsValid && q.CourseLevel == Stage && q.DifficultyLevel == DifficultyLevel) candidates.Add(q);
            if (candidates.Count == 0)
            { Debug.LogError("Bu aşama ve zorluk için geçerli soru bulunamadı.", this); enabled = false; return; }
            bool enteringLevel = lastQuestion == null || lastQuestion.DifficultyLevel != DifficultyLevel;
            if (enteringLevel) seenAtLevel.Clear();
            if (Stage == CourseLevel.OOP1 && enteringLevel)
            {
                QuestionKind target = route[DifficultyLevel - 1];
                if (candidates.Exists(q => q.Kind == target)) candidates.RemoveAll(q => q.Kind != target);
            }
            // Keep the scheduled first format, then exhaust the level before recycling.
            if (candidates.TrueForAll(seenAtLevel.Contains)) seenAtLevel.Clear();
            candidates.RemoveAll(seenAtLevel.Contains);
            if (candidates.Count > 1) candidates.Remove(lastQuestion);
            CurrentQuestion = candidates[UnityEngine.Random.Range(0, candidates.Count)]; lastQuestion = CurrentQuestion;
            seenAtLevel.Add(CurrentQuestion);
            accepting = true;
            QuestionChanged?.Invoke(CurrentQuestion);
        }
        private void BossDefeated()
        {
            if (IsFinished || IsTransitioning || IsShowingAttack) return;
            if (Stage == CourseLevel.OOP2) { Finish(true); return; }
            accepting = false; IsTransitioning = true; nextQuestionDelay = transitionDelay;
            TransitionStarted?.Invoke("Alper Gülbe Dersi Geçildi! OOP 2 Boss'una Geçiliyor...");
        }
        private void Lose() { if (!IsShowingAttack) Finish(false); }
        private void Finish(bool won)
        {
            if (IsFinished) return;
            IsFinished = true; accepting = false; IsTransitioning = false;
            professor.StopPatrol(); GameEnded?.Invoke(won);
        }
    }
}
