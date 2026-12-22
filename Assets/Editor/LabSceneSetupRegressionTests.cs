using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using OopLab;
using OopLab.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Integration checks restricted to the disposable verification project.</summary>
public static class LabSceneSetupRegressionTests
{
    public static void RunBatch()
    {
        if (!Application.isBatchMode || !Application.dataPath.Replace('\\', '/').EndsWith("/Temp/OopLabSetupVerification/Assets"))
            throw new InvalidOperationException("Run only in the isolated verification project.");
        try
        {
            CheckPixels(); CheckPresentationAssets(); CheckValidation();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sentinel = new GameObject("Keep User Content");
            var camera = new GameObject("Main Camera", typeof(Camera)); camera.tag = "MainCamera";
            new GameObject("EventSystem", typeof(EventSystem));
            var partial = new GameObject("OOP Lab (Generated)");
            new GameObject("Incomplete Room", typeof(LabRoomLayout)).transform.SetParent(partial.transform);
            var legacyInput = new GameObject("Lab Input", typeof(LabInput));
            LabSceneBuilder.BuildScene();
            Require(partial == null && legacyInput == null, "Remove partial and standalone setups.");
            CheckScene(sentinel, camera);
            LabSceneBuilder.BuildScene(); CheckScene(sentinel, camera);
            Undo.PerformUndo(); CheckScene(sentinel, camera);
            Undo.PerformRedo(); CheckScene(sentinel, camera);
            CheckCombat();
            LabSceneBuilder.BuildScene(); CheckBalance();
            LabSceneBuilder.BuildScene(); CheckDesktop();
            LabSceneBuilder.BuildScene(); CheckFinalTierRotation();
            LabSceneBuilder.BuildScene(); CheckUnlimitedTimeAndLoss();
            CheckMalformedBankAndUI();
            CheckQuestionRepair();
            CheckLegacyTerminalMigration();
            Debug.Log("OOP_LAB_REGRESSION_PASS: unlimited answer time, legacy timer removal, Turkish exercises, free-text UI, cleanup, tier progression, retry, loss, two-boss transition and victory.");
            var probe = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TerminalPlayModeProbe")).FirstOrDefault(t => t != null);
            if (probe != null)
            {
                LabSceneBuilder.BuildScene();
                MakeLegacyTerminal();
                new GameObject("Terminal Play Mode Verification").AddComponent(probe);
                EditorSettings.enterPlayModeOptionsEnabled = true;
                EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;
                EditorApplication.EnterPlaymode();
                return;
            }
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }
    private static void CheckPixels()
    {
        var ragged = new[] { "W", null, "", "SSSSSSSSSSSSSSSSSSSS" };
        Require(LabSceneSetup.ReadPixel(ragged, 0, 15) == 'W', "Pixel alignment.");
        Require(LabSceneSetup.ReadPixel(ragged, 15, 15) == '.', "Short pixel row.");
        for (int y = -1; y <= 16; y++) for (int x = -1; x <= 16; x++) LabSceneSetup.ReadPixel(ragged, x, y);
    }
    private static void CheckPresentationAssets()
    {
        foreach (CourseLevel level in Enum.GetValues(typeof(CourseLevel)))
        {
            var background = LabArt.Campus(level);
            Require(background != null && (Vector2)background.bounds.size == new Vector2(80, 36),
                "Campus must stay aligned with the room at " + level);
            UnityEngine.Object.DestroyImmediate(background);
        }
        Require(Resources.Load<Texture2D>("Lab/Desktop") != null && Resources.Load<Texture2D>("Lab/DesktopIcons") != null,
            "Missing desktop wallpaper or app icons.");
        foreach (string name in new[] { "Start", "Terminal", "Correct", "Retry", "Pear", "Ouch", "Stage", "Win", "Loss", "Chalk", "Click", "Message" })
        {
            var clip = Resources.Load<AudioClip>("Lab/Sounds/" + name);
            Require(clip != null && clip.length > 0 && clip.length < 2, "Missing or invalid sound " + name);
        }
    }
    private static void CheckValidation()
    {
        var bank = SampleQuestionFactory.Create();
        try
        {
            Require(bank.Count == 107 && bank.All(q => q.IsValid), "All sample exercises must be valid.");
            for (int week = 1; week <= 14; week++)
                Require(bank.Where(q => q.CourseLevel == CourseLevel.OOP2 && q.DifficultyLevel == week)
                    .Select(q => q.Kind).Distinct().Count() == 4, "Missing OOP 2 exercise at week " + week);
            foreach (var question in bank)
                Require(!string.IsNullOrWhiteSpace(question.BoardExample) &&
                    !CodeValidator.Validate(question, question.BoardExample), "Check board example for " + question.Title);
            void Test(string title, string answer, bool expected = true)
            {
                var question = bank.Single(q => q.Title == title);
                Require(CodeValidator.Validate(question, answer) == expected, title + " / " + answer);
            }
            Test("Fazladan tur","for (int i = 0; i < notlar.Length; i++)\nConsole.WriteLine(notlar[i]);");
            Test("Üçlü atış", "for(int i=0;i<3;i++){ArmutFirlat();}");
            Test("Üçlü atış", "for(int i=0;i<4;i++)ArmutFirlat();", false);
            Test("Buz armudu", "new Armut(tur: \"Buz\")");
            Test("Buz armudu", "new Armut(\"Alev\")", false);
            Test("Alevli armut", "class AlevliArmut : Armut {}");
            Test("Alevli armut", "class AlevliArmut {}", false);
            Test("İsim kartı", "string ad = Console.ReadLine(); // satır oku");
            Test("İsim kartı", "string ad = Console.Read();", false);
            Test("İsim kartı", "string ad = Console.ReadLine(); ad = null;", false);
            Test("Kalan süre", "var dakika = sure / 60; var saniye = sure % 60;");
            Test("Güvenli kuyruk", "public int Al(){if(q.Count == 0) return -1; return q.Dequeue();}");
            Test("Güvenli kuyruk", "public int Al(){if(q.Count == 0) return -1; return q.Peek();}", false);
            Test("Tek bildirim", "set {if(puan!=value){puan=value; Bildir(nameof(Puan));}}");
            Test("Türden bağımsız son", "public static T Son<T>(List<T> liste) => liste[^1];");
            Test("Türden bağımsız son", "public static T Son<T>(List<T> liste) => liste[^2];", false);
            Test("Güvenli kuyruk", "public int Al() => q.Count == 0 ? -1 : q.Peek();", false);
            Test("Tek bildirim", "set { puan = value; Bildir(nameof(Puan)); }", false);
            Test("İki yüz", "38");
            Test("İki yüz", "33", false);
            Test("Son savunma", "public sealed class Oop : Ders { public override int Puan(int n)=>n*2; public override string Ad => \"OOP\"; }");
            Test("Son savunma", "sealed class Oop : Ders { public override int Puan(int n)=>n*2; }", false);
            Test("Bonus hakkı","if (seri > 2) { puan = puan + 5; }");
            Test("Geçenleri say","int gecen = 0; foreach (int not in notlar) { if (not > 49) { gecen++; } }");
            Test("Tek mi çift mi?","if (masa % 2 != 0) { Console.WriteLine(\"Sağ\"); } else { Console.WriteLine(\"Sol\"); }");
            Test("Asistan kartı",": Personel /* temel sinif */");
            Test("Kilitli puan","k.Ekle(n: 10);");
            Test("Görünmeyen metot","public void Yaz() => Console.Write(\"OK\");");
            Test("Son teslim","enum TeslimDurumu { Bekliyor = 0, Tamam = 1 }\nrecord Odev(string Ad, TeslimDurumu Durum);");
            Test("Fazladan tur","for(int i=0;i<=notlar.Length;i++)Console.WriteLine(notlar[i]);",false);
            Test("Bonus hakkı","if(seri > 3){puan=puan+5;}",false);
            Test("Geçenleri say","int gecen=0;foreach(int not in notlar){if(not>50){gecen++;}}",false);
            Test("Tek mi çift mi?","if(masa%2!=0){Console.WriteLine(\"Sol\");}else{Console.WriteLine(\"Sağ\");}",false);
            Test("Asistan kartı",": Personel /*",false);
            Test("Kilitli puan","k.Ekle(x:10);",false);
            Test("Görünmeyen metot","void Yaz() => Console.Write(\"OK\");",false);
            Test("Son teslim","enum TeslimDurumu { Bekliyor=1,Tamam=0 } record Odev(string Ad,TeslimDurumu Durum);",false);
            Require(bank.Count(q => q.CourseLevel == CourseLevel.OOP1) == 51, "51 progressive OOP 1 exercises.");
            foreach (var q in bank) foreach (string example in q.AcceptedExamples)
            {
                Require(CodeValidator.Validate(q, example), q.name + " rejects its example: " + example);
                Require(CodeValidator.Validate(q, " \n  " + example + " \t"), "Outer whitespace.");
                Require(CodeValidator.Validate(q, example.Replace("\n", "\r\n\t  ")), "CRLF and indentation.");
                if (q.Kind != QuestionKind.Output)
                    Require(CodeValidator.TryNormalize(example, out string canonical) && CodeValidator.Validate(q, canonical), "Compact and multiline forms agree.");
                Require(!CodeValidator.Validate(q, example + " garbage"), "Reject trailing tokens.");
            }
            var integer = bank.Single(q => q.name == "Lab_OOP1_02_Write");
            Require(CodeValidator.Validate(integer, "int dakika=sure/60; int saniye=sure%60;"), "Integer whitespace.");
            Require(!CodeValidator.Validate(integer, "intdakika=sure/60; int saniye=sure%60;"), "Identifier boundaries.");
            Require(!CodeValidator.Validate(integer, "int Dakika=sure/60; int saniye=sure%60;"), "Case sensitivity.");
            var output = bank.Single(q => q.name == "Lab_OOP1_01_Output");
            Require(!CodeValidator.Validate(output, "Lab2açık"), "Preserve spaces in output.");
            var write = bank.Single(q => q.name == "Lab_OOP1_01_Write");
            Require(CodeValidator.Validate(write, "System.Console.WriteLine(\"OOP 1\"); Console.WriteLine(\"Hazır\");"), "Qualified Console.");
            Require(!CodeValidator.Validate(write, "Console.WriteLine(\"OOP1\"); Console.WriteLine(\"Hazır\");"), "Preserve string contents.");
            var block = bank.Single(q => q.name == "Lab_OOP1_03_Write");
            Require(!CodeValidator.Validate(block, "if(seri>=3)"), "Require the full block.");
            Require(!CodeValidator.Validate(block, "if(seri>3){puan+=5;}"), "Reject changed condition.");
            Require(!CodeValidator.Validate(block, block.AcceptedExamples[0].Replace("+=", "+ =")), "Reject split operator.");
            Require(!CodeValidator.Validate(integer, new string('a', CodeValidator.MaxCodeLength + 1)), "Bound input length.");
            Require(!CodeValidator.Validate(write, "Console.WriteLine(\"OOP\n1\"); Console.WriteLine(\"Hazır\");"), "Reject raw newline.");
            Require(!CodeValidator.ArePatternsValid(new[] { "[" }), "Reject malformed authored regex.");
        }
        finally { foreach (var q in bank) UnityEngine.Object.DestroyImmediate(q); }
    }
    private static void CheckScene(GameObject sentinel, GameObject camera)
    {
        Require(sentinel != null && camera != null, "Preserve user content.");
        Require(UnityEngine.Object.FindObjectsByType<LabRoomLayout>().Length == 1, "Exactly one room.");
        Require(UnityEngine.Object.FindObjectsByType<Camera>().Length == 1, "Reuse camera.");
        Require(UnityEngine.Object.FindObjectsByType<EventSystem>().Length == 1, "Reuse EventSystem.");
        var room = Find<LabRoomLayout>();
        Require(room.GetComponentsInChildren<Transform>().Count(t => t.name.StartsWith("Student Desk ")) == 32, "32 desks.");
        Require(Find<ProfessorBoss>().WaypointCount == 6, "Six waypoints.");
        var bank = (CodingQuestionSO[])Get(Find<CodingCombatController>(), "questions");
        Require(bank.Length == 107 && bank.All(q => q.IsValid), "107 valid wired questions.");
        for (int level = 1; level <= 12; level++)
            Require(bank.Count(q => q.CourseLevel == CourseLevel.OOP1 && q.Effect == CodeEffect.Normal && q.DifficultyLevel == level) == 4, "Four exercises at each tier.");
        var quiz = Find<QuizPanelUI>();
        var input = (InputField)Get(quiz, "codeInput");
        Require(input != null && input.textComponent != null && !input.textComponent.supportRichText, "Plain-text editor wiring.");
        Require(((Button)Get(quiz, "runButton")).onClick.GetPersistentEventCount() == 1, "Run button binding.");
        Require(input.caretWidth == 3 && input.customCaretColor && input.GetComponent<Outline>() != null, "Visible caret and bright border.");
        Require(input.lineType == InputField.LineType.MultiLineNewline && input.textComponent.alignment == TextAnchor.UpperLeft &&
            input.textComponent.rectTransform.sizeDelta.y >= 216, "Tall top-left multiline editor.");
        Require(((Text)input.placeholder).text == TerminalEditorLayout.PlaceholderLabel, "Exact input placeholder.");
        var terminal = (GameObject)Get(quiz, "panel");
        Require(!terminal.GetComponentsInChildren<Button>(true).Any(b => b.name.StartsWith("Answer ")), "No option grid remains.");
        Require(terminal.transform.Find("Deadline") == null && terminal.transform.Find("Countdown") == null, "No timer UI.");
        Require(TurkishFontSupport.SupportsTurkish(input.textComponent.font), "Turkish glyph coverage.");
        Require(Find<ProfessorSpeechUI>() != null, "Professor speech bubble.");
        foreach (var text in Find<Canvas>().GetComponentsInChildren<Text>(true))
            Require(TurkishFontSupport.SupportsTurkish(text.font), "Every UI font must cover Turkish.");
    }
    private static void MakeLegacyTerminal()
    {
        var quiz = Find<QuizPanelUI>();
        UnityEngine.Object.DestroyImmediate(((InputField)Get(quiz, "codeInput")).gameObject);
        UnityEngine.Object.DestroyImmediate(((Button)Get(quiz, "runButton")).gameObject);
        Set(quiz, "codeInput", null); Set(quiz, "runButton", null);
        var panel = (GameObject)Get(quiz, "panel");
        new GameObject("Deadline", typeof(RectTransform), typeof(Text)).transform.SetParent(panel.transform, false);
        new GameObject("Countdown", typeof(RectTransform), typeof(Image)).transform.SetParent(panel.transform, false);
        var grid = new GameObject("Legacy Answer Grid", typeof(RectTransform)).transform;
        grid.SetParent(panel.transform, false);
        for (int i = 1; i <= 4; i++)
            new GameObject("Answer " + i, typeof(RectTransform), typeof(Image), typeof(Button)).transform.SetParent(grid, false);
    }
    private static void CheckLegacyTerminalMigration()
    {
        LabSceneBuilder.BuildScene(); MakeLegacyTerminal();
        var quiz = Find<QuizPanelUI>(); Invoke(quiz, "Awake");
        var panel = (GameObject)Get(quiz, "panel");
        Require(!panel.GetComponentsInChildren<Button>(true).Any(b => b.name.StartsWith("Answer ")), "Remove legacy scene options.");
        Require(Get(quiz, "codeInput") != null && Get(quiz, "runButton") != null, "Repair missing saved input references.");
        Require(panel.transform.Find("Deadline") == null && panel.transform.Find("Countdown") == null, "Remove legacy timers.");
        Require(quiz.transform.Find("Open Terminal/Label").GetComponent<Text>().text == TerminalEditorLayout.OpenLabel, "Migrate terminal header.");
    }
    private static CodingCombatController PrepareCombat()
    {
        var combat = Find<CodingCombatController>();
        // These checks isolate the synchronous legacy health model; HocaFeatureVerification covers real animated projectiles.
        if (combat.Professor.VisualController != null) UnityEngine.Object.DestroyImmediate(combat.Professor.VisualController);
        combat.Student.ResetHealth(100);
        Invoke(combat, "Awake"); Invoke(combat, "OnDisable"); Invoke(combat, "OnEnable");
        var quiz = Find<QuizPanelUI>(); Invoke(quiz, "OnDisable"); Invoke(quiz, "OnEnable");
        var hud = Find<LabHud>(); Invoke(hud, "OnDisable"); Invoke(hud, "OnEnable"); Invoke(hud, "Start");
        combat.Begin(); return combat;
    }
    private static void CheckDesktop()
    {
        var combat = PrepareCombat();
        var quiz = Find<QuizPanelUI>();
        quiz.Show();
        Invoke(quiz, "EnsureDesktop");
        var panel = ((GameObject)Get(quiz, "panel")).transform;
        var input = (InputField)Get(quiz, "codeInput");
        void Click(string path)
        {
            var item = panel.Find(path);
            Require(item != null && item.gameObject.activeInHierarchy, "Missing desktop control " + path);
            item.GetComponent<Button>().onClick.Invoke();
        }
        var question = combat.CurrentQuestion;
        Require(!quiz.IsSolving && quiz.IsOpen, "Start at desktop.");
        Click("Desktop/Mistakes");
        var book = panel.Find("Mistakes");
        Require(book.Find("Page background/Empty").gameObject.activeInHierarchy, "Empty mistake book.");
        Click("Taskbar/Home");
        Click("Desktop/Chat");
        var desktop = Get(quiz, "desktop");
        for (int i = 0; i < 6; i++) Invoke(desktop, "TickChat", 2.5f);
        Require(panel.Find("Chat/Message 3/Bubble/Body").GetComponent<Text>().text == "Bu mesaj silindi.",
            "Redact the original message after the teacher joins.");
        Click("Chat/Ask");
        Invoke(desktop, "TickChat", 2f);
        Click("Chat/Older");
        Click("Chat/Newer");
        Click("Taskbar/Home");
        Click("Desktop/Terminal");
        input.text = "taslak";
        Click("Taskbar/Mistakes");
        quiz.SubmitCode();
        Require(combat.AcceptingAnswers && !quiz.IsSolving, "Never submit while reading mistakes.");
        Click("Taskbar/Terminal");
        Require(input.text == "taslak", "Keep the draft when leaving the notebook.");
        Require(panel.Find("Taskbar/Editor") == null && panel.Find("Desktop/Editor") == null, "Only one coding app.");
        var frame = panel.Find("Monitor frame").GetComponent<RawImage>();
        Require(frame.texture != null && !frame.raycastTarget && frame.rectTransform.rect.width > 1360,
            "A decorative monitor must surround the desktop without intercepting clicks.");
        Click("Taskbar/Notes");
        quiz.SubmitCode();
        Require(combat.AcceptingAnswers && !quiz.IsSolving, "Do not submit from lesson notes.");
        Click("Taskbar/Trash");
        Click("Trash/Restore");
        Require(panel.Find("Notes/Recovered file").gameObject.activeInHierarchy, "Recover file into notes.");
        Click("Taskbar/Terminal");
        Require(quiz.IsSolving && input.text == "taslak" && combat.CurrentQuestion == question,
            "Preserve the draft in the terminal.");
        Click("Taskbar/Minimize");
        Require(!quiz.IsOpen, "Minimize computer.");
        quiz.Show();
        Require(quiz.IsSolving && input.text == "taslak", "Restore the active workspace.");
        if (question.Kind == QuestionKind.Debug)
            Invoke(quiz, "SelectCause", Array.IndexOf((int[])Get(quiz, "causeOrder"), 0));
        input.text = "yanlış <b>kod</b>";
        quiz.SubmitCode();
        Click("Taskbar/Mistakes");
        var detail = book.Find("Page background/Viewport/Detail");
        var answer = detail.Find("Submitted").GetComponent<Text>();
        Require(!answer.supportRichText && answer.text.Contains("yanlış <b>kod</b>") &&
            detail.Find("Solution").GetComponent<Text>().text.Contains(question.AcceptedExamples[0]) &&
            detail.Find("Explanation").GetComponent<Text>().text == question.Explanation,
            "Store the original answer before the editor shows a solution.");
        var debug = ((CodingQuestionSO[])Get(combat, "questions")).First(q => q.Kind == QuestionKind.Debug);
        for (int i = 0; i < 40; i++) Invoke(desktop, "RecordMistake", debug, "deneme " + i, 0);
        Invoke(desktop, "RecordMistake", debug, debug.AcceptedExamples[0], 1);
        Click("Taskbar/Home"); Click("Desktop/Mistakes");
        Require(answer.text.Contains(debug.Causes[1]) && detail.Find("Reason").GetComponent<Text>().text.Contains("düzeltmen doğru"),
            "Show the selected reason separately from a correct fix.");
        Click("Mistakes/Older");
        Require(answer.text.EndsWith("deneme 35"), "Page through the most recent submissions first.");
        for (int i = 0; i < 6; i++) Click("Mistakes/Older");
        Click("Mistakes/Attempt 4");
        Require(answer.text.EndsWith("deneme 1") && !book.Find("Older").GetComponent<Button>().interactable,
            "Keep only the last forty attempts.");
    }
    private static void CheckFinalTierRotation()
    {
        var combat = PrepareCombat();
        typeof(CodingCombatController).GetProperty("DifficultyLevel").SetValue(combat, 12);
        CodingQuestionSO previous = null;
        var seen = new HashSet<CodingQuestionSO>();
        for (int round = 0; round < 100; round++)
        {
            seen.Clear();
            for (int i = 0; i < 4; i++)
            {
                Invoke(combat, "NextQuestion");
                var question = combat.CurrentQuestion;
                Require(question.DifficultyLevel == 12 && question != previous && seen.Add(question),
                    "Exhaust the final tier before repeating and avoid consecutive duplicates.");
                previous = question;
            }
        }
    }
    private static void CheckCombat()
    {
        var combat = PrepareCombat(); var quiz = Find<QuizPanelUI>();
        Require(combat.BossName == "Alper Gülbe (OOP 1)", "Initial boss name.");
        quiz.Show();
        var editor = (TerminalEditorLayout)Get(quiz, "editor");
        var preview = editor.Hint.transform.parent.Find("Board preview");
        editor.Hint.onClick.Invoke();
        var question = combat.CurrentQuestion;
        string expected = string.IsNullOrWhiteSpace(question.BoardExample) ? question.CompilerHint : question.BoardExample;
        Require(preview.gameObject.activeSelf && preview.Find("Example").GetComponent<Text>().text == expected,
            "The terminal must show the board example for the current exercise.");
        int hp = combat.Student.CurrentHealth;
        Require(combat.SubmitCode("wrong", 0), "Consume invalid submission.");
        Require(!preview.gameObject.activeSelf, "Remove the example during feedback.");
        Require(combat.Student.CurrentHealth == hp - 14 && combat.DifficultyLevel == 1, "Mistake damage and same-tier retry.");
        Require(!combat.SubmitCode("wrong", 0) && combat.Student.CurrentHealth == hp - 14, "Prevent duplicate submission.");
        Invoke(combat, "Tick", 3f);
        string banner = null; combat.TransitionStarted += message => banner = message;
        var formats = new HashSet<QuestionKind>();
        for (int level = 1; level <= 12; level++)
        {
            Require(combat.CurrentQuestion.DifficultyLevel == level, "Progressive tier order.");
            // Level one was retried. Count its original question when checking the route.
            Require(formats.Add(level == 1 ? question.Kind : combat.CurrentQuestion.Kind),
                "Each four-level group must cover all four formats.");
            if (level % 4 == 0) formats.Clear();
            var effect = level == 5 ? CodeEffect.TripleThrow : level == 8 ? CodeEffect.IcePear :
                level == 9 ? CodeEffect.FirePear : CodeEffect.Normal;
            Require(combat.CurrentQuestion.Effect == effect, "Playable code example at tier " + level);
            var input = (InputField)Get(quiz, "codeInput");
            quiz.Show();
            if (combat.CurrentQuestion.Kind == QuestionKind.Debug)
                Invoke(quiz, "SelectCause", Array.IndexOf((int[])Get(quiz, "causeOrder"), 0));
            int before = combat.Professor.CurrentHealth;
            float multiplier = Mathf.Min(3f, 1f + (level - 1) * .25f);
            int damage = Mathf.RoundToInt(combat.CurrentQuestion.BaseDamage * multiplier);
            input.text = combat.CurrentQuestion.AcceptedExamples[0]; quiz.SubmitCode();
            Require(combat.AttackMultiplier == multiplier && combat.LastHitCritical == (multiplier >= 2f),
                "Keep this attack's multiplier until impact, even when the combo increases.");
            Require(combat.Professor.CurrentHealth == Mathf.Max(0, before - damage), "Scale damage once per correct answer.");
            Require(input.readOnly && !combat.AcceptingAnswers, "Lock the answer during review.");
            if (level < 12)
            {
                Invoke(combat, "Tick", 3f);
                Require(combat.CanContinue, "Keep feedback until the player continues.");
                quiz.SubmitCode();
                Require(input.text.Length == 0, "Clear code on next question.");
            }
        }
        Require(combat.IsTransitioning && !combat.IsFinished && banner != null && banner.Contains("Alper Gülbe"), "Stage 1 transition banner.");
        Require(combat.Student.CurrentHealth == hp && banner.Contains("+14"), "Recover only missing motivation.");
        Require(!combat.AcceptingAnswers, "Lock answers during transition.");
        Require(((GameObject)Get(Find<LabHud>(), "transitionPanel")).activeSelf, "Transition banner is visible.");
        Invoke(combat, "Tick", 4f);
        Require(combat.Stage == CourseLevel.OOP2 && combat.Professor.IsAlive && combat.DifficultyLevel == 1, "Reset Stage 2 boss health and difficulty.");
        Require(combat.ComboMultiplier == 1f && quiz.IsOpen, "Reset combo and reopen editor.");
        var counts = new int[4];
        for (int level = 1; level <= 14; level++)
        {
            Require(combat.CurrentQuestion.DifficultyLevel == level && combat.Stage == CourseLevel.OOP2, "Second course order.");
            counts[(int)combat.CurrentQuestion.Kind]++;
            if (level == 14) Require(combat.CurrentQuestion.Title == "Son savunma", "Final implementation challenge.");
            combat.SubmitCode(combat.CurrentQuestion.AcceptedExamples[0], 0);
            if (level < 14) Invoke(combat, "Tick", 3f);
        }
        Require(counts.SequenceEqual(new[] { 7, 3, 1, 3 }), "OOP 2 format mix.");
        Require(combat.IsFinished && !combat.Professor.IsAlive, "Stage 2 victory.");
        Require(((Text)Get(Find<LabHud>(), "endTitle")).text == "OOP 2 GEÇİLDİ!", "Course win, not the final exam.");
    }
    private static void CheckBalance()
    {
        var combat = PrepareCombat();
        void Answer(bool correct)
        {
            string text = correct ? combat.CurrentQuestion.AcceptedExamples[0] : "gecersiz";
            Require(combat.SubmitCode(text, 0) && combat.LastAnswerCorrect == correct, "Resolve balance scenario.");
            if (!combat.IsTransitioning && !combat.IsFinished) Invoke(combat, "Tick", 3f);
        }
        Require(combat.Professor.CurrentHealth == 1096, "First course health.");
        for (int i = 1; i <= 4; i++) Answer(true);
        Require(combat.ComboMultiplier == 2, "Four successes reach critical charge.");
        Answer(false);
        Require(combat.Student.CurrentHealth == 84 && combat.ComboMultiplier == 1.5f &&
            combat.DifficultyLevel == 5, "Mid-course miss takes two charge steps.");
        for (int i = 5; i <= 8; i++) Answer(true);
        Answer(false);
        Require(combat.Student.CurrentHealth == 66 && combat.DifficultyLevel == 9, "Late mistake costs 18.");
        int successes = 8;
        while (!combat.IsTransitioning && successes < 20) { Answer(true); successes++; }
        Require(combat.IsTransitioning && successes >= 12 && successes <= 15 &&
            combat.Student.CurrentHealth == 100, "Start the full second course with full motivation.");
        Invoke(combat, "Tick", 4f);
        Require(combat.Professor.CurrentHealth == 1453, "Second boss health.");
        int hp = 100;
        for (int i = 1; i <= 14; i++)
        {
            Require(combat.DifficultyLevel == i && !combat.IsFinished, "Visit every week.");
            if (i == 2 || i == 8 || i == 12)
            {
                var before = combat.CurrentQuestion;
                Answer(false);
                hp -= i == 2 ? 16 : i == 8 ? 18 : 20;
                Require(combat.Student.CurrentHealth == hp && combat.CurrentQuestion != before &&
                    combat.DifficultyLevel == i, "Retry at the same week with a different exercise.");
            }
            Answer(true);
        }
        for (int i = 0; !combat.IsFinished && i < 6; i++) Answer(true);
        Require(combat.IsFinished && combat.Student.IsAlive && !combat.Professor.IsAlive,
            "Win the second course after recovering from mistakes.");
    }

    private static void CheckUnlimitedTimeAndLoss()
    {
        var combat = PrepareCombat();
        var question = combat.CurrentQuestion;
        combat.Professor.transform.position = combat.Student.transform.position;
        Invoke(combat, "Tick", 10000f);
        Find<QuizPanelUI>().Hide(); Invoke(combat, "Tick", 86400f);
        Require(combat.Student.CurrentHealth == 100 && combat.CurrentQuestion == question && combat.AcceptingAnswers &&
            combat.DifficultyLevel == 1 && !combat.IsFinished, "Waiting and professor proximity must never expire a question or deal damage.");
        combat.SubmitCode(combat.CurrentQuestion.AcceptedExamples[0], 0);
        Invoke(combat, "Tick", 3f);
        Require(combat.ComboMultiplier == 1.25f, "A correct answer charges the next throw.");
        for (int i = 0; i < 8; i++)
        {
            combat.SubmitCode("wrong", 0);
            Require(combat.Student.CurrentHealth == Mathf.Max(0, 100 - 14 * (i + 1)), "Early mistake cost.");
            Require(combat.ComboMultiplier == 1f && combat.AttackMultiplier == 1f, "A miss resets the pear and damage.");
            Invoke(combat, "Tick", 3f);
        }
        Require(combat.IsFinished && !combat.Student.IsAlive, "Defeat at zero motivation.");
        Require(((Text)Get(Find<LabHud>(), "endTitle")).text == "BÜTÜNLEME ZAMANI!", "Turkish defeat screen.");
    }
    private static void CheckMalformedBankAndUI()
    {
        var combat = Find<CodingCombatController>(); var quiz = Find<QuizPanelUI>();
        var invalid = ScriptableObject.CreateInstance<CodingQuestionSO>();
        try
        {
            invalid.ValidationPatterns = new[] { "[" };
            Set(combat, "questions", new CodingQuestionSO[] { null, invalid });
            Invoke(combat, "EnsureValidQuestionBank");
            var defaults = (CodingQuestionSO[])Get(combat, "questions");
            Require(defaults.Length == 107 && defaults.All(q => q.IsValid), "Recover missing question bank.");
            Set(quiz, "codeInput", null); Set(quiz, "runButton", null);
            Invoke(quiz, "Display", invalid); quiz.SubmitCode(); quiz.Hide();
            var boss = Find<ProfessorBoss>();
            Set(boss, "patrolWaypoints", Array.Empty<Transform>()); boss.WaypointIndex = int.MinValue; boss.MoveToWaypoint(0);
            Set(boss, "patrolWaypoints", new Transform[] { null }); boss.WaypointIndex = -1; boss.MoveToWaypoint(0);
        }
        finally
        {
            foreach (var q in (List<CodingQuestionSO>)Get(combat, "ownedQuestions")) UnityEngine.Object.DestroyImmediate(q);
            ((List<CodingQuestionSO>)Get(combat, "ownedQuestions")).Clear();
            UnityEngine.Object.DestroyImmediate(invalid);
        }
    }
    private static void CheckQuestionRepair()
    {
        var bank = LabSceneSetup.GenerateQuestions(); bank[0].AcceptedExamples = Array.Empty<string>();
        bank[1].QuestionPrompt = "Geçerli düzenlemeyi koru";
        bank[1].BoardExample = "";
        bank[2].BoardExample = "";
        bank[3].BoardExample = "Özel örnek";
        var repaired = LabSceneSetup.GenerateQuestions();
        Require(string.IsNullOrEmpty(repaired[1].BoardExample) && !string.IsNullOrEmpty(repaired[2].BoardExample) &&
            repaired[3].BoardExample == "Özel örnek", "Backfill only missing examples on unchanged questions.");
        Require(repaired.All(q => q.IsValid) && repaired[1].QuestionPrompt == "Geçerli düzenlemeyi koru", "Repair invalid data, preserve valid edits.");
    }
    private static T Find<T>() where T : UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>();
    private static object Get(object target, string field) => target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
    private static void Set(object target, string field, object value) => target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    private static void Invoke(object target, string method, params object[] args) => target.GetType().GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
        .Single(m => m.Name == method && m.GetParameters().Length == args.Length).Invoke(target, args);
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
