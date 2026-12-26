using System;
using System.Linq;
using System.Text;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    // A hangfájlok neve megegyezik az értékek nevével.
    public enum CaptainLine
    {
        Intro,
        WarningGround,
        WarningAir,
        WarningBoth,
        Breakthrough,
        Critical,
        PerfectBuild,
        Break1,
        Break2,
        Break3,
        LastWave,
        Victory,
        Defeat,
        SupplyIncoming,
        RepairCollected,
        FastBuildCollected
    }

    /// <summary>A kapitány kimondott és kiírt üzenetei a csata állásáról.</summary>
    public class CaptainView : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public CaptainLine line;
            [TextArea] public string text;
            public AudioClip clip;
        }

        // Hangolandó értékek.
        private const int LineLength = 22;
        private const float ReadingSeconds = 2f;
        private const float AlarmSeconds = 3f;
        private const float CriticalHealth = 0.4f;
        private const float NodAngle = 2f;
        private const float SpeechDelay = 0.4f;
        private const int BreakLineCount = CaptainLine.Break3 - CaptainLine.Break1 + 1;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private WaveForecastView forecast;
        [SerializeField] private Transform portrait;
        [SerializeField] private TextMesh messageLabel;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private AudioSource voice;
        [SerializeField] private Entry[] entries;

        private float messageTime;
        private float alarmTime;
        private float lastHealth = Mothership.MaxHealth;
        private int announcedWave;
        private WavePhase lastPhase;
        private bool hasReportedEnd;

        public string Message { get; private set; }
        public bool IsSpeaking => voice.isPlaying;

        private void Start() => Say(
            CaptainLine.Intro, $"{GameSession.LevelIndex + 1}. pálya: {battle.Level.DisplayName}. Védd meg az anyahajót!");

        private void Update()
        {
            voice.volume = AudioLevels.Get(AudioChannel.Voice);
            messageTime -= Time.deltaTime;
            alarmTime -= Time.deltaTime;
            float health = battle.Simulation.Mothership.Health;
            WavePhase phase = spawner.Schedule.Phase;

            if (battle.IsOver)
            {
                ReportEnd();
            }
            else if (health < lastHealth)
            {
                alarmTime = AlarmSeconds;
                sounds.Play(Sound.Alarm);
                Say(health <= Mothership.MaxHealth * CriticalHealth ? CaptainLine.Critical : CaptainLine.Breakthrough);
            }
            else if (phase == WavePhase.Break && lastPhase != WavePhase.Break)
            {
                int index = (spawner.Schedule.BreakNumber - 1) % BreakLineCount;
                Say(CaptainLine.Break1 + index);
            }
            else if (forecast.IsWarning && announcedWave != spawner.Schedule.NextWaveNumber && alarmTime <= 0f)
            {
                announcedWave = spawner.Schedule.NextWaveNumber;
                sounds.Play(Sound.Warning);
                AnnounceNextWave();
            }
            else if (messageTime <= 0f)
            {
                ShowText(string.Empty);
            }

            lastHealth = health;
            lastPhase = phase;

            // Beszéd közben finoman bólogat.
            float nod = IsSpeaking ? Mathf.Sin(Time.time * 7f) * NodAngle : 0f;
            portrait.localRotation = Quaternion.Euler(0f, 0f, nod);
        }

        public void AnnouncePerfectBuild(string blueprintName) =>
            Say(CaptainLine.PerfectBuild, $"Tökéletes építés! {blueprintName}.");

        public void AnnounceSupply() => Say(CaptainLine.SupplyIncoming);

        public void AnnounceCollected(PickupType type) =>
            Say(type == PickupType.Repair ? CaptainLine.RepairCollected : CaptainLine.FastBuildCollected);

        private void ReportEnd()
        {
            // A végeredmény felirata középen van, itt csak a hang szól.
            if (!hasReportedEnd)
            {
                hasReportedEnd = true;
                sounds.Play(battle.IsWon ? Sound.PerfectBuild : Sound.GameOver);
                Say(battle.IsWon ? CaptainLine.Victory : CaptainLine.Defeat);
            }

            ShowText(string.Empty);
        }

        private void AnnounceNextWave()
        {
            var enemies = spawner.Schedule.NextEnemies;
            bool anyInAir = enemies.Any(IsFlying);
            bool anyOnGround = enemies.Any(design => !IsFlying(design));
            bool isLast = spawner.Schedule.NextWaveNumber == spawner.Schedule.WaveCount;

            string where = anyInAir && anyOnGround ? "a talajon és a levegőben"
                : anyInAir ? "a levegőben"
                : "a talajon";
            CaptainLine line = isLast ? CaptainLine.LastWave
                : anyInAir && anyOnGround ? CaptainLine.WarningBoth
                : anyInAir ? CaptainLine.WarningAir
                : CaptainLine.WarningGround;

            var names = enemies
                .GroupBy(design => design.DisplayName)
                .Select(group => group.Count() > 1 ? $"{group.Key} ×{group.Count()}" : group.Key);
            string opening = isLast ? "Utolsó hullám!" : "Figyelem!";
            Say(line, $"{opening} Jobbról, {where}: {string.Join(", ", names)}.");
            messageTime = spawner.SecondsUntilNextWave;
        }

        /// <param name="text">A kiírt szöveg, ha részletesebb a kimondottnál.</param>
        private void Say(CaptainLine line, string text = null)
        {
            Entry entry = entries.First(candidate => candidate.line == line);
            ShowText(text ?? entry.text);
            messageTime = SpeechDelay + entry.clip.length + ReadingSeconds;

            voice.Stop();
            voice.clip = entry.clip;
            voice.PlayDelayed(SpeechDelay);
        }

        private void ShowText(string text)
        {
            if (Message != text)
            {
                Message = text;
                messageLabel.text = Wrap(text);
            }
        }

        private static bool IsFlying(EnemyDesign design) => Lift.TargetHeight(design.CreateStructure()) > 0f;

        private static string Wrap(string message)
        {
            var result = new StringBuilder();
            int length = 0;
            foreach (string word in message.Split(' '))
            {
                if (length > 0 && length + 1 + word.Length > LineLength)
                {
                    result.Append('\n');
                    length = 0;
                }
                else if (length > 0)
                {
                    result.Append(' ');
                    length++;
                }

                result.Append(word);
                length += word.Length;
            }

            return result.ToString();
        }
    }
}
