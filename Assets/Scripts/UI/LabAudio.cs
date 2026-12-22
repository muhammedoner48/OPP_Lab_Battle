using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OopLab
{
    [DisallowMultipleComponent]
    public sealed class LabAudio : MonoBehaviour
    {
        private const string MuteKey = "OopLab.EffectsMuted";
        private const string MusicKey = "OopLab.MusicVolume", EffectsKey = "OopLab.EffectsVolume";
        private AudioSource source, music;
        private QuizPanelUI quiz;
        private AudioClip welcome, study, dusk, nextCourse, keys;
        private float keyboardDelay = 9f, musicGain;
        private readonly System.Random timing = new System.Random();
        public float MusicVolume { get; private set; }
        public float EffectsVolume { get; private set; }
        private CodingCombatController combat;
        private AudioClip start, terminal, correct, retry, pear, ouch, win, loss, chalk, click, messageTone;

        public bool Muted => source.mute;
        public event System.Action<bool> MuteChanged;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            quiz = GetComponent<QuizPanelUI>();
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.volume = 0;
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, .4f));
            EffectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, .8f));
            source.volume = EffectsVolume * .58f;
            music.mute = source.mute = PlayerPrefs.GetInt(MuteKey, 0) != 0;
            welcome = Load("Welcome"); study = Load("Study");
            dusk = Load("Dusk");
            nextCourse = Load("NextCourse"); keys = Load("Keys");
            start = Load("Start"); terminal = Load("Terminal");
            correct = Load("Correct"); retry = Load("Retry");
            pear = Load("Pear"); ouch = Load("Ouch");
            win = Load("Win"); loss = Load("Loss");
            chalk = Load("Chalk");
            click = Load("Click");
            messageTone = Load("Message");
        }

        private static AudioClip Load(string name) => Resources.Load<AudioClip>("Lab/Sounds/" + name);

        private void Start() => Track(quiz != null && quiz.InMenu ? welcome : study);

        private void Track(AudioClip clip)
        {
            music.Stop();
            music.clip = clip;
            music.loop = clip != nextCourse;
            musicGain = music.volume = 0;
            if (clip != null) music.Play();
        }

        public void SetMusic(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        }

        public void SetEffects(float value)
        {
            EffectsVolume = Mathf.Clamp01(value);
            source.volume = EffectsVolume * .58f;
            PlayerPrefs.SetFloat(EffectsKey, EffectsVolume);
        }

        internal void Connect(CodingCombatController controller)
        {
            combat = controller;
            combat.AnswerResolved += Answer;
            combat.TransitionStarted += Transition;
            combat.StageChanged += StageChanged;
            combat.GameEnded += End;
            combat.Student.Damaged += StudentHit;
            combat.Professor.Damaged += ProfessorHit;
        }

        internal void Disconnect()
        {
            if (combat == null) return;
            combat.AnswerResolved -= Answer;
            combat.TransitionStarted -= Transition;
            combat.StageChanged -= StageChanged;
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
            if (combat == null || quiz == null || combat.IsFinished) return;
            float target = music.clip == nextCourse ? .85f : quiz.InMenu ? .66f :
                combat.IsGivingFarewell ? .12f : quiz.IsSolving ? .16f : .32f;
            musicGain = Mathf.MoveTowards(musicGain, target, Time.unscaledDeltaTime * 1.8f);
            music.volume = musicGain * MusicVolume;
            if (quiz.InMenu || combat.IsTransitioning || combat.IsShowingAttack) return;
            keyboardDelay -= Time.deltaTime;
            if (keyboardDelay <= 0)
            {
                keyboardDelay = timing.Next(13, 29);
                Play(keys, quiz.IsSolving ? .045f : .17f);
            }
        }

        public void Toggle()
        {
            music.mute = source.mute = !source.mute;
            PlayerPrefs.SetInt(MuteKey, Muted ? 1 : 0);
            MuteChanged?.Invoke(Muted);
            if (Muted) source.Stop();
            else OpenTerminal();
        }

        private void Play(AudioClip clip, float gain = 1f)
        {
            if (clip != null && !Muted && source.isActiveAndEnabled) source.PlayOneShot(clip, gain);
        }

        internal void BeginGame() { Track(study); Play(start); }
        internal void OpenTerminal() => Play(terminal, .55f);
        internal void WindowClick() => Play(click, .45f);
        internal void Message() => Play(messageTone, .55f);
        internal void WriteChalk() => Play(chalk, .52f);
        private void Answer(bool ok, int damage, string message) => Play(ok ? correct : retry);
        private void StudentHit(int damage) => Play(ouch);
        private void ProfessorHit(int damage) => Play(pear);
        private void Transition(string message) => Track(nextCourse);
        private void StageChanged(CourseLevel stage)
        {
            if (stage == CourseLevel.OOP2) Track(dusk);
        }
        private void End(bool won) { music.Stop(); Play(won ? win : loss); }
    }
}
