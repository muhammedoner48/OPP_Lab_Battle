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
            if (studentLabel != null) studentLabel.text = "ÖĞRENCİ MOTİVASYONU / GNO   " + hp + "/" + max;
        }
        private void BossHealth(int hp, int max)
        {
            if (bossFill != null) bossFill.fillAmount = max > 0 ? (float)hp / max : 0;
            if (bossLabel != null) bossLabel.text = combat.BossName + "   " + hp + "/" + max;
        }
        private void Combo(float value)
        { if (comboLabel != null) comboLabel.text = "KOMBO x" + value.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR")); }
        private void Stage(CourseLevel stage)
        {
            if (transitionPanel != null) transitionPanel.SetActive(false);
            BossHealth(combat.Professor.CurrentHealth, combat.Professor.MaxHealth); Difficulty(combat.DifficultyLevel);
        }
        private void Difficulty(int level)
        {
            if (stageLabel != null) stageLabel.text = "AŞAMA " + ((int)combat.Stage + 1) + " / ZORLUK " + level +
                "/" + SampleQuestionFactory.MaxDifficulty(combat.Stage);
        }
        private void Transition(string message)
        { if (transitionLabel != null) transitionLabel.text = message; if (transitionPanel != null) transitionPanel.SetActive(true); }
        private void Ended(bool won)
        {
            if (transitionPanel != null) transitionPanel.SetActive(false);
            if (endPanel != null) endPanel.SetActive(true);
            if (endTitle != null) endTitle.text = won ? "DERSLER GEÇİLDİ!" : "BÜTÜNLEME ZAMANI!";
            if (endMessage != null) endMessage.text = won ? "OOP 2 ön izlemesi tamamlandı. Yeni dersler yakında!" :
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
