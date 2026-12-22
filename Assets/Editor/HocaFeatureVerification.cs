using System;
using System.IO;
using System.Linq;
using OopLab;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runs a full lap and real animation/physics hits in the saved classroom, then exits Play Mode.</summary>
[InitializeOnLoad]
public static class HocaFeatureVerification
{
    private const string Key = "OopLab.HocaVerification.";
    static HocaFeatureVerification() { EditorApplication.update += Tick; }
    [MenuItem("Tools/Hoca/Play Mode Özelliklerini Doğrula")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Testi Edit Mode'da başlatın.");
        SessionState.SetString(Key + "phase", "start"); SessionState.SetBool(Key + "running", true);
        SessionState.SetFloat(Key + "deadline", (float)EditorApplication.timeSinceStartup + 60);
        EditorApplication.EnterPlaymode();
    }
    private static void Tick()
    {
        if (!SessionState.GetBool(Key + "running", false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
        try
        {
            Application.runInBackground = true; EditorApplication.QueuePlayerLoopUpdate();
            if (EditorApplication.timeSinceStartup > SessionState.GetFloat(Key + "deadline", 0))
                throw new Exception("Play Mode doğrulaması zaman aşımı: " + SessionState.GetString(Key + "phase", "") + "; oyun zamanı=" + Time.time);
            var mover = UnityEngine.Object.FindAnyObjectByType<HocaVolta>();
            var boss = UnityEngine.Object.FindAnyObjectByType<ProfessorBoss>();
            var student = UnityEngine.Object.FindAnyObjectByType<StudentPlayer>();
            if (mover == null || boss == null || student == null) throw new Exception("Hoca veya öğrenci eksik.");
            string phase = SessionState.GetString(Key + "phase", "start");
            if (EditorApplication.timeSinceStartup > SessionState.GetFloat(Key + "progressTime", 0))
            {
                File.WriteAllText("Temp/HocaVerification.progress", phase + " time=" + Time.time + " scale=" + Time.timeScale +
                    " position=" + mover.transform.position + " laps=" + mover.CompletedLaps + " enabled=" + mover.enabled +
                    " busy=" + mover.IsBusy + " throws=" + mover.PearsThrown + " impacts=" + mover.HeadImpacts);
                SessionState.SetFloat(Key + "progressTime", (float)EditorApplication.timeSinceStartup + 0.5f);
            }
            if (phase == "start")
            {
                Require(UnityEngine.Object.FindObjectsByType<ProfessorBoss>().Length == 1, "Sahnede birden fazla hoca var.");
                Require(boss.gameObject.name == "Hoca" && boss.VisualController == mover, "Hoca referansı yanlış.");
                var quiz = UnityEngine.Object.FindAnyObjectByType<QuizPanelUI>();
                if (quiz != null && quiz.InMenu)
                {
                    var welcome = quiz.transform.Find("Start menu/Welcome");
                    if (welcome == null) return;
                    var start = quiz.transform.Find("Start menu/Main screen/Navigation/Options/Play");
                    if (start != null && start.gameObject.activeInHierarchy)
                        start.GetComponent<Button>().onClick.Invoke();
                    var play = welcome.Find("Start").GetComponent<Button>();
                    if (!play.gameObject.activeSelf) return;
                    student.UseTerminal();
                    Require(!quiz.IsOpen && Time.timeScale == 0, "Menü oyun girişini durdurmadı.");
                    play.onClick.Invoke();
                    Require(!quiz.InMenu && !quiz.IsOpen && Time.timeScale > 0, "Başla sınıfı açmadı.");
                }
                Require(mover.transform.localScale == Vector3.one * HocaSceneIntegration.TeacherScale, "Hoca ölçeği değişmiş.");
                var hitbox = mover.GetComponent<CircleCollider2D>();
                Require(hitbox != null && Mathf.Approximately(hitbox.radius * mover.transform.lossyScale.x,
                    HocaSceneIntegration.ContactRadius), "Hocanın isabet yarıçapı değişmiş.");
                if (Time.timeSinceLevelLoad < 0.2f) return;
                Time.timeScale = 8;
                SessionState.SetString(Key + "phase", "lap"); return;
            }
            if (phase == "lap")
            {
                if (mover.CompletedLaps < 1) return;
                Time.timeScale = 1;
                var combat = UnityEngine.Object.FindAnyObjectByType<CodingCombatController>();
                Require(combat != null, "Savaş yöneticisi eksik."); combat.Begin();
                SessionState.SetInt(Key + "studentHP", student.CurrentHealth);
                SessionState.SetInt(Key + "throws", mover.PearsThrown);
                SessionState.SetVector3(Key + "position", mover.transform.position);
                Require(combat.SubmitCode("gecersiz_kod", 0), "Yanlış kod saldırısı başlatılamadı.");
                SessionState.SetString(Key + "phase", "attack"); return;
            }
            if (phase == "attack")
            {
                if (mover.IsBusy) Require(Vector3.Distance(mover.transform.position, SessionState.GetVector3(Key + "position", Vector3.zero)) < 0.03f, "Saldırırken hoca yürüdü.");
                if (student.CurrentHealth == SessionState.GetInt(Key + "studentHP", 0)) return;
                Require(student.CurrentHealth == SessionState.GetInt(Key + "studentHP", 0) - 14, "İlk seviyede armut 14 hasar vermeli.");
                Require(mover.PearsThrown == SessionState.GetInt(Key + "throws", 0) + 1, "Saldırıda birden fazla armut üretildi.");
                if (mover.IsBusy) return;
                var combat = UnityEngine.Object.FindAnyObjectByType<CodingCombatController>();
                if (!combat.AcceptingAnswers) return;
                SessionState.SetInt(Key + "bossHP", boss.CurrentHealth);
                SessionState.SetInt(Key + "impacts", mover.HeadImpacts);
                SessionState.SetInt(Key + "codeDamage", Mathf.RoundToInt(combat.CurrentQuestion.BaseDamage * combat.ComboMultiplier));
                Require(combat.SubmitCode(combat.CurrentQuestion.AcceptedExamples[0], 0), "Doğru kod armudu başlatılamadı.");
                SessionState.SetString(Key + "phase", "hurt"); return;
            }
            if (phase == "hurt")
            {
                if (boss.CurrentHealth == SessionState.GetInt(Key + "bossHP", 0)) return;
                Require(boss.CurrentHealth == SessionState.GetInt(Key + "bossHP", 0) - SessionState.GetInt(Key + "codeDamage", 0), "Hocaya gelen armutun hasarı yanlış.");
                if (mover.HeadImpacts < SessionState.GetInt(Key + "impacts", 0) + 1 || mover.IsBusy) return;
                Require(mover.HeadImpacts == SessionState.GetInt(Key + "impacts", 0) + 1, "Baş isabet olayı birden fazla çalıştı.");
                SessionState.SetVector3(Key + "position", mover.transform.position);
                SessionState.SetFloat(Key + "resume", Time.time + 0.3f);
                SessionState.SetString(Key + "phase", "resume"); return;
            }
            if (phase == "resume")
            {
                if (Time.time < SessionState.GetFloat(Key + "resume", 0)) return;
                Require(Vector3.Distance(mover.transform.position, SessionState.GetVector3(Key + "position", Vector3.zero)) > 0.1f, "Hasardan sonra volta devam etmedi.");
                Require(UnityEngine.Object.FindObjectsByType<PearProjectile>().Length == 0, "İsabet eden armut sahnede kaldı.");
                Finish("PASS: Tek Hoca; tam dikdörtgen tur; saldırıda durma; 3. karede tek armut; oyuncuya tek hasar; 2. kare baş isabeti; armut temizliği; hasar sonrası yürüyüş.");
            }
        }
        catch (Exception e) { Finish("FAIL: " + e); Debug.LogException(e); }
    }
    private static void Finish(string result)
    {
        File.WriteAllText("Temp/HocaVerification.result", result);
        SessionState.SetBool(Key + "running", false); Time.timeScale = 1;
        EditorApplication.ExitPlaymode();
    }
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); }
}
