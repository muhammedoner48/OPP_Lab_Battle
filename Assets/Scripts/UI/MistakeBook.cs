using System;
using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    // Keep snapshots so an older attempt still matches its original question after bank updates.
    [Serializable]
    internal sealed class MistakeBook
    {
        internal const int Limit = 40;
        private const string Key = "OopLab.Mistakes.v1";

        [Serializable]
        internal sealed class Entry
        {
            public string title, lesson, prompt, snippet, answer, reason, solution, explanation;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();
        public int Count => entries.Count;
        public Entry this[int index] => entries[index];

        public static MistakeBook Load()
        {
            if (!Application.isPlaying || !PlayerPrefs.HasKey(Key)) return new MistakeBook();
            try
            {
                var book = JsonUtility.FromJson<MistakeBook>(PlayerPrefs.GetString(Key));
                if (book?.entries != null)
                {
                    book.entries.RemoveAll(e => e == null || string.IsNullOrEmpty(e.title));
                    return book;
                }
            }
            catch (ArgumentException) { Debug.LogWarning("Yanlışlarım kaydı okunamadı."); }
            return new MistakeBook();
        }

        public void Record(CodingQuestionSO q, string submitted, int cause)
        {
            bool debug = q.Kind == QuestionKind.Debug;
            string reason = q.Kind == QuestionKind.Output ? "Yazdığın çıktı beklenen sonuçla eşleşmedi." :
                q.Kind == QuestionKind.Complete ? "Boşluğa yazdığın ifade kabul edilmedi." :
                "Yazdığın kod kabul edilen çözümlerle eşleşmedi.";
            string example = q.AcceptedExamples != null && q.AcceptedExamples.Length > 0
                ? q.AcceptedExamples[0] : q.CompilerHint;
            if (!debug && !string.IsNullOrWhiteSpace(q.CompilerHint) && q.CompilerHint != example)
                reason += " " + q.CompilerHint;
            if (debug)
            {
                reason = cause == 0 ? "Nedeni doğru seçtin. Kod düzeltmen kabul edilmedi." :
                    CodeValidator.Validate(q, submitted) ? "Kod düzeltmen doğru. Seçtiğin neden yanlış." :
                    "Hem seçtiğin nedeni hem de kod düzeltmeni gözden geçir.";
                if (cause >= 0 && cause < q.Causes.Length)
                    submitted = "Seçtiğin neden    /    " + q.Causes[cause] + "\n" + submitted;
                example = "Doğru neden    /    " + q.Causes[0] + "\n" + example;
            }
            entries.Insert(0, new Entry
            {
                title = q.Title, lesson = $"OOP {(int)q.CourseLevel + 1}    /    SEVİYE {q.DifficultyLevel:00}    /    {q.Topic}",
                prompt = q.QuestionPrompt, snippet = q.CodeSnippet, answer = submitted,
                reason = reason, solution = example, explanation = q.Explanation
            });
            if (Count > Limit) entries.RemoveRange(Limit, Count - Limit);
            if (!Application.isPlaying) return;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
    }
}
