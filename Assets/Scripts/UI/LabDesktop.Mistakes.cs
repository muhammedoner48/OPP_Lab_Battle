using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    internal sealed partial class LabDesktop
    {
        private const int AttemptsPerPage = 5;
        private readonly MistakeBook mistakes = MistakeBook.Load();
        private readonly Button[] attempts = new Button[AttemptsPerPage];
        private RectTransform notebook, paper;
        private ScrollRect reader;
        private Button previousPage, nextPage;
        private Text total, pageNumber, emptyBook, exercise, snippet, submitted, reason, solution, explanation;
        private Text questionLabel, answerLabel, solutionLabel;
        private int selectedAttempt;

        internal void RecordMistake(CodingQuestionSO q, string code, int cause)
        {
            mistakes.Record(q, code, cause);
            selectedAttempt = 0;
        }

        private void BuildNotebook(RectTransform panel)
        {
            notebook = Document(panel, LabApp.Mistakes);
            Label(notebook, "Storage", "Bu cihazdaki son 40 yanlış yanıt", 290, 0, 525, 76, 19, Soft);
            total = Label(notebook, "Count", "", 32, 93, 380, 36, 21, Error, true);
            for (int i = 0; i < AttemptsPerPage; i++)
            {
                int row = i;
                var button = attempts[i] = Control(notebook, "Attempt " + i, 28, 143 + 87 * i, 390, 78,
                    () => SelectAttempt(selectedAttempt / AttemptsPerPage * AttemptsPerPage + row));
                Box(button.transform, "Mark", 0, 0, 5, 78, Error);
                Label(button.transform, "Lesson", "", 18, 6, 356, 26, 16, Soft);
                Label(button.transform, "Title", "", 18, 32, 356, 38, 22, White, true);
            }
            previousPage = TextButton(notebook, "Newer", "Daha yeni", 28, 590, 140,
                () => SelectAttempt((selectedAttempt / AttemptsPerPage - 1) * AttemptsPerPage));
            nextPage = TextButton(notebook, "Older", "Daha eski", 278, 590, 140,
                () => SelectAttempt((selectedAttempt / AttemptsPerPage + 1) * AttemptsPerPage));
            pageNumber = Label(notebook, "Page", "", 168, 590, 110, 60, 19, Soft, true);
            pageNumber.alignment = TextAnchor.MiddleCenter;

            var page = Box(notebook, "Page background", 445, 100, 884, 550, new Color32(21, 37, 56, 255));
            page.raycastTarget = true;
            emptyBook = Label(page.transform, "Empty", "Defterin henüz boş.\n\nYanlış yanıtladığın sorular ve açıklamalı çözümleri\nburada görünecek.",
                32, 130, 820, 270, 26, Soft);
            emptyBook.alignment = TextAnchor.MiddleCenter;
            reader = page.gameObject.AddComponent<ScrollRect>();
            var viewport = Rect(page.transform, "Viewport", 0, 0, 856, 550);
            viewport.gameObject.AddComponent<RectMask2D>();
            paper = Rect(viewport, "Detail", 30, 0, 802, 550);
            reader.content = paper;
            reader.viewport = viewport;
            reader.horizontal = false;
            reader.movementType = ScrollRect.MovementType.Clamped;
            reader.scrollSensitivity = 40;
            var rail = Box(page.transform, "Scroll", 860, 14, 10, 522, Ink);
            rail.raycastTarget = true;
            var handle = Box(rail.transform, "Thumb", 0, 0, 0, 0, Soft);
            handle.rectTransform.pivot = Vector2.one * .5f;
            var scroll = rail.gameObject.AddComponent<Scrollbar>();
            scroll.direction = Scrollbar.Direction.BottomToTop;
            scroll.handleRect = handle.rectTransform;
            scroll.targetGraphic = handle;
            reader.verticalScrollbar = scroll;
            reader.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            Text Line(string name, int size, Color color, bool bold = false)
            {
                var label = Label(paper, name, "", 0, 0, 802, 45, size, color, bold);
                label.resizeTextForBestFit = false;
                label.alignment = TextAnchor.UpperLeft;
                label.lineSpacing = 1.1f;
                return label;
            }
            questionLabel = Line("Question title", 19, Soft, true);
            exercise = Line("Prompt", 23, White, true);
            snippet = Line("Code", 21, Soft);
            answerLabel = Line("Answer title", 18, Error, true);
            submitted = Line("Submitted", 22, White);
            reason = Line("Reason", 20, Error);
            solutionLabel = Line("Solution title", 18, Mint, true);
            solution = Line("Solution", 22, White, true);
            explanation = Line("Explanation", 21, Mint);
        }

        private void SelectAttempt(int index)
        {
            if (index < 0 || index >= mistakes.Count) return;
            selectedAttempt = index;
            RefreshNotebook();
        }

        private void RefreshNotebook()
        {
            int page = selectedAttempt / AttemptsPerPage;
            total.text = $"SON DENEMELER    /    {mistakes.Count}";
            bool hasEntries = mistakes.Count > 0;
            emptyBook.gameObject.SetActive(!hasEntries);
            paper.gameObject.SetActive(hasEntries);
            previousPage.interactable = page > 0;
            nextPage.interactable = (page + 1) * AttemptsPerPage < mistakes.Count;
            pageNumber.text = hasEntries ? $"{page + 1} / {(mistakes.Count + AttemptsPerPage - 1) / AttemptsPerPage}" : "0 / 0";
            for (int i = 0; i < AttemptsPerPage; i++)
            {
                int index = page * AttemptsPerPage + i;
                var button = attempts[i];
                button.gameObject.SetActive(index < mistakes.Count);
                if (index >= mistakes.Count) continue;
                bool current = index == selectedAttempt;
                button.image.color = current ? Slate : new Color32(21, 37, 56, 255);
                button.transform.Find("Mark").gameObject.SetActive(current);
                button.transform.Find("Lesson").GetComponent<Text>().text = mistakes[index].lesson;
                button.transform.Find("Title").GetComponent<Text>().text = mistakes[index].title;
            }
            if (!hasEntries) return;
            var entry = mistakes[selectedAttempt];
            float y = 22;
            void Place(Text label, string body, int space)
            {
                label.gameObject.SetActive(!string.IsNullOrEmpty(body));
                if (string.IsNullOrEmpty(body)) return;
                label.text = body;
                float height = Mathf.Ceil(label.preferredHeight) + 4;
                label.rectTransform.anchoredPosition = Vector2.down * y;
                label.rectTransform.sizeDelta = new Vector2(802, height);
                y += height + space;
            }
            Place(questionLabel, "SORU    /    " + entry.title, 6);
            Place(exercise, entry.prompt, 8);
            Place(snippet, entry.snippet, 18);
            Place(answerLabel, "YANITIN", 6);
            Place(submitted, entry.answer, 6);
            Place(reason, entry.reason, 20);
            Place(solutionLabel, "ÖRNEK ÇÖZÜM", 6);
            Place(solution, entry.solution, 8);
            Place(explanation, entry.explanation, 25);
            paper.sizeDelta = new Vector2(802, Mathf.Max(550, y));
            reader.StopMovement();
            paper.anchoredPosition = new Vector2(30, 0);
        }
    }
}
