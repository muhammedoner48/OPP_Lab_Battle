using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OopLab
{
    // One local source keeps the game's mute setting independent of system audio.
    [DisallowMultipleComponent]
    public sealed class LabAudio : MonoBehaviour
    {
        private const string MuteKey = "OopLab.EffectsMuted";
        private AudioSource source;
        private CodingCombatController combat;
        private AudioClip start, terminal, correct, retry, pear, ouch, stage, win, loss, chalk, click, messageTone;

        public bool Muted => source.mute;
        public event System.Action<bool> MuteChanged;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.volume = .46f;
            source.mute = PlayerPrefs.GetInt(MuteKey, 0) != 0;
            start = Load("Start"); terminal = Load("Terminal");
            correct = Load("Correct"); retry = Load("Retry");
            pear = Load("Pear"); ouch = Load("Ouch");
            stage = Load("Stage"); win = Load("Win"); loss = Load("Loss");
            chalk = Load("Chalk");
            click = Load("Click");
            messageTone = Load("Message");
        }

        private static AudioClip Load(string name) => Resources.Load<AudioClip>("Lab/Sounds/" + name);

        internal void Connect(CodingCombatController controller)
        {
            combat = controller;
            combat.AnswerResolved += Answer;
            combat.TransitionStarted += Transition;
            combat.GameEnded += End;
            combat.Student.Damaged += StudentHit;
            combat.Professor.Damaged += ProfessorHit;
        }

        internal void Disconnect()
        {
            if (combat == null) return;
            combat.AnswerResolved -= Answer;
            combat.TransitionStarted -= Transition;
            combat.GameEnded -= End;
            if (combat.Student != null) combat.Student.Damaged -= StudentHit;
            if (combat.Professor != null) combat.Professor.Damaged -= ProfessorHit;
            combat = null;
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame) Toggle();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.F8)) Toggle();
#endif
        }

        public void Toggle()
        {
            source.mute = !source.mute;
            PlayerPrefs.SetInt(MuteKey, Muted ? 1 : 0);
            MuteChanged?.Invoke(Muted);
            if (Muted) source.Stop();
            else OpenTerminal();
        }

        private void Play(AudioClip clip, float gain = 1f)
        {
            if (clip != null && !Muted && source.isActiveAndEnabled) source.PlayOneShot(clip, gain);
        }

        internal void BeginGame() => Play(start);
        internal void OpenTerminal() => Play(terminal, .55f);
        internal void WindowClick() => Play(click, .45f);
        internal void Message() => Play(messageTone, .55f);
        internal void WriteChalk() => Play(chalk, .52f);
        private void Answer(bool ok, int damage, string message) => Play(ok ? correct : retry);
        private void StudentHit(int damage) => Play(ouch);
        private void ProfessorHit(int damage) => Play(pear);
        private void Transition(string message) => Play(stage);
        private void End(bool won) => Play(won ? win : loss);
    }
}
