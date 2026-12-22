using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OopLab
{
    public sealed class LabHud : MonoBehaviour
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private Image studentFill;
        [SerializeField] private Image bossFill;
        [SerializeField] private Text studentLabel;
        [SerializeField] private Text bossLabel;
        [SerializeField] private Text comboLabel;
        [SerializeField] private Text stageLabel;
        [SerializeField] private GameObject endPanel;
        [SerializeField] private Text endTitle;
        [SerializeField] private Text endMessage;
        [SerializeField] private GameObject transitionPanel;
        [SerializeField] private Text transitionLabel;
        private BattleBar bar;
        private bool showingAttack;
        private int shotNumber;
        private void Awake()
        {
            if (combat == null) return;
            transform.Find("Student HUD")?.gameObject.SetActive(false);
            transform.Find("Professor HUD")?.gameObject.SetActive(false);
            if (transitionPanel != null) transitionPanel.SetActive(false);
            bar = gameObject.AddComponent<BattleBar>();
            bar.Build((RectTransform)transform, combat, transform.Find("Open Terminal"),
                out studentFill, out bossFill, out studentLabel, out bossLabel, out comboLabel, out stageLabel);
            bar.StyleResult(endPanel, endTitle, endMessage);
            transitionPanel = bar.Transition; transitionLabel = bar.TransitionText;
        }
        private void LateUpdate()
        {
            if (bar == null || combat == null) return;
            bar.Step(Time.deltaTime);
            if (showingAttack == combat.IsShowingAttack && shotNumber == combat.ShotNumber) return;
            showingAttack = combat.IsShowingAttack;
            shotNumber = combat.ShotNumber;
            bar.Action(showingAttack, combat.LastAnswerCorrect, combat.LastHitCritical, Multiplier(combat.AttackMultiplier),
                combat.ActiveEffect, shotNumber);
            Combo(combat.ComboMultiplier);
            Difficulty(combat.DifficultyLevel);
        }
        private void OnEnable()
        {
            if (combat == null) return;
            combat.Student.HealthChanged += StudentHealth; combat.Professor.HealthChanged += BossHealth;
            combat.ComboChanged += Combo; combat.StageChanged += Stage; combat.GameEnded += Ended;
            combat.DifficultyChanged += Difficulty; combat.TransitionStarted += Transition;
        }
        private void Start()
        {
            if (combat == null) return;
            StudentHealth(combat.Student.CurrentHealth, combat.Student.MaxHealth);
            BossHealth(combat.Professor.CurrentHealth, combat.Professor.MaxHealth);
            Combo(combat.ComboMultiplier); Stage(combat.Stage);
            if (endPanel != null) endPanel.SetActive(false);
            if (transitionPanel != null) transitionPanel.SetActive(false);
        }
        private void OnDisable()
        {
            if (combat == null) return;
            combat.Student.HealthChanged -= StudentHealth; combat.Professor.HealthChanged -= BossHealth;
            combat.ComboChanged -= Combo; combat.StageChanged -= Stage; combat.GameEnded -= Ended;
            combat.DifficultyChanged -= Difficulty; combat.TransitionStarted -= Transition;
        }
        private void StudentHealth(int hp, int max)
        {
            if (studentFill != null) studentFill.fillAmount = max > 0 ? (float)hp / max : 0;
            if (studentLabel != null) studentLabel.text = "MOTİVASYON     " + hp + " / " + max;
        }
        private void BossHealth(int hp, int max)
        {
            if (bossFill != null) bossFill.fillAmount = max > 0 ? (float)hp / max : 0;
            if (bossLabel != null) bossLabel.text = (combat.Stage == CourseLevel.OOP1 ? "Alper Gülbe" : "Alper Gülbe II") +
                "     " + hp + " / " + max;
        }
        private static string Multiplier(float value) => "x" + value.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR"));
        private void Combo(float value)
        {
            if (combat.IsShowingAttack && combat.LastAnswerCorrect) value = combat.AttackMultiplier;
            if (comboLabel != null) comboLabel.text = "KOMBO  " + Multiplier(value);
            bar?.Combo(value);
        }
        private void Stage(CourseLevel stage)
        {
            if (transitionPanel != null) transitionPanel.SetActive(false);
            if (bossFill != null) bossFill.color = stage == CourseLevel.OOP2 ? DuskAura.Violet : TerminalEditorLayout.Error;
            BossHealth(combat.Professor.CurrentHealth, combat.Professor.MaxHealth); Difficulty(combat.DifficultyLevel);
        }
        private void Difficulty(int level)
        {
            if (combat.IsShowingAttack && combat.CurrentQuestion != null) level = combat.CurrentQuestion.DifficultyLevel;
            if (stageLabel != null) stageLabel.text = "OOP " + ((int)combat.Stage + 1) + "    •    " +
                level.ToString("00") + " / " + SampleQuestionFactory.MaxDifficulty(combat.Stage).ToString("00");
        }
        private void Transition(string message)
        { if (transitionLabel != null) transitionLabel.text = message; if (transitionPanel != null) transitionPanel.SetActive(true); }
        private void Ended(bool won)
        {
            if (transitionPanel != null) transitionPanel.SetActive(false);
            if (endPanel != null) endPanel.SetActive(true);
            if (endTitle != null)
            {
                endTitle.color = won ? TerminalEditorLayout.Mint : TerminalEditorLayout.Error;
                endTitle.text = won ? "OOP 2 GEÇİLDİ!" : "BÜTÜNLEME ZAMANI!";
            }
            if (endMessage != null) endMessage.text = won ? "Alper Hoca’nın ikinci sınavını geçtin. Final dersi OOP 3 henüz açılmadı." :
                "Motivasyonun tükendi. Biraz çalışıp yeniden dene.";
        }
        public void Restart()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
            else Debug.LogWarning("Yeniden başlatmak için sahneyi kaydedip derleme listesine ekleyin.");
        }
    }
}
