using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    // A hangfájlok neve az értékek nevével kezdődik; több változatnál sorszám követi.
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
        FastBuildCollected,
        SafeLandingCollected,
        GridLocked,
        CooldownJammed,
        BossIntro,
        BossArrives,
        WormholeIntro,
        LeviathanIntro,
        LeviathanArrives,
        GravityPulse,
        Updraft,
        GravityTidesIntro,
        RiftStormIntro,
        LostFleetIntro,
        UpdraftIntro,
        MaelstromIntro,
        NestIntro,
        ChapterComplete,
        StationIntro,
        TurretIntro,
        GapIntro,
        MagnetIntro,
        LaserIntro,
        SolarIntro,
        ReactorIntro,
        GatekeeperIntro,
        GatekeeperArrives,
        MagnetPulse,
        ShieldDown,
        CloudHarborIntro,
        TournamentIntro,
        ThunderIntro,
        ForestIntro,
        CastleIntro,
        DragonIntro,
        MoorIntro,
        WitchIntro,
        WitchArrives,
        SleepSpell,
        WitchVanishes,
        WitchMercy,
        SkyportIntro,
        RushHourIntro,
        DepthsIntro,
        CordonIntro,
        MarketIntro,
        CanyonIntro,
        HideoutIntro,
        BaronIntro,
        BaronArrives,
        EmpPulse,
        HologramDecoy,
        BaronCaught,
        PrologueWelcome,
        PrologueChoose,
        ProloguePickUp,
        ProloguePutBack,
        PrologueFirstPart,
        PrologueCart,
        PrologueDeploy,
        PrologueFight,
        PrologueFly,
        PrologueAltitude,
        PrologueSlots,
        PrologueCrate,
        PrologueExam,
        PrologueDone,
        RedDesertIntro,
        SteelPlanetIntro,
        IceMoonIntro,
        StormBeltIntro,
        ToxicSwampIntro,
        AsteroidIntro,
        PartnerFound,
        BlockadeBroken,
        WaveCleared
    }

    /// <summary>A kapitány kimondott és kiírt üzenetei a csata állásáról.</summary>
    public class CaptainView : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public CaptainLine line;
            public LocalizedText text;
            public AudioClip englishClip;
            public AudioClip hungarianClip;

            public AudioClip Clip => Localization.Current == Language.Hungarian ? hungarianClip : englishClip;
        }

        // Hangolandó értékek.
        private const int LineLength = 22;
        private const float ReadingSeconds = 2f;
        private const float AlarmSeconds = 3f;
        private const float CriticalHealth = 0.4f;
        private const float NodAngle = 2f;
        private const float SpeechDelay = 0.4f;
        private const float SecondsForPraise = 5f;
        private const int BreakLineCount = CaptainLine.Break3 - CaptainLine.Break1 + 1;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private WaveForecastView forecast;
        [SerializeField] private Transform portrait;
        [SerializeField] private TextMesh messageLabel;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private AudioSource voice;

        [Tooltip("Egy helyzethez több mondat is tartozhat; ezek váltakoznak.")]
        [SerializeField] private Entry[] entries;

        // Pályák között is megmarad, hogy ne mindig ugyanazokkal a mondatokkal kezdődjön elölről.
        private static readonly Dictionary<CaptainLine, List<int>> Unheard = new Dictionary<CaptainLine, List<int>>();
        private static readonly Dictionary<CaptainLine, int> LastVariants = new Dictionary<CaptainLine, int>();

        private float messageTime;
        private float alarmTime;
        private float lastHealth = Mothership.MaxHealth;
        private int announcedWave;
        private Cargo breakthroughCargo;
        private WavePhase lastPhase;
        private bool hasReportedEnd;
        private bool hadEnemies;

        public string Message { get; private set; }
        public bool IsSpeaking => voice.isPlaying;

        private void Start() => Say(battle.Level.IntroLine);

        private void Update()
        {
            voice.volume = AudioLevels.Get(AudioChannel.Voice);
            messageTime -= Time.deltaTime;
            alarmTime -= Time.deltaTime;
            float health = battle.Simulation.Mothership.Health;
            WavePhase phase = spawner.Schedule.Phase;
            bool hasEnemies = battle.Simulation.Units.Any(unit => unit.IsEscort);
            bool isCleared = hadEnemies && !hasEnemies && !spawner.Schedule.IsWaveArriving;
            hadEnemies = hasEnemies;

            if (battle.IsOver)
            {
                ReportEnd();
            }
            else if (health < lastHealth)
            {
                alarmTime = AlarmSeconds;
                sounds.Play(Sound.Alarm);
                float loss = lastHealth - health;
                Say(
                    ChooseBreakthroughLine(health),
                    Localization.Text($"Hull: -{loss:0}", $"Anyahajó: -{loss:0}"));
                breakthroughCargo = Cargo.None;
            }
            else if (phase == WavePhase.Break && lastPhase != WavePhase.Break)
            {
                int index = (spawner.Schedule.BreakNumber - 1) % BreakLineCount;
                Say(CaptainLine.Break1 + index);
            }
            else if (isCleared && phase == WavePhase.Countdown && !battle.IsPrologue && alarmTime <= 0f &&
                messageTime <= ReadingSeconds && spawner.SecondsUntilNextWave > SecondsForPraise)
            {
                Say(CaptainLine.WaveCleared);
            }
            else if (forecast.IsWarning && announcedWave != spawner.Schedule.NextWaveNumber &&
                alarmTime <= 0f && messageTime <= ReadingSeconds)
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
            Say(CaptainLine.PerfectBuild, $"{blueprintName}!");

        /// <summary>A prológus egyik lépésének magyarázata.</summary>
        public void Explain(CaptainLine line) => Say(line);

        public void WarnOfGravity() =>
            Say(battle.Level.GravityPull < 0 ? CaptainLine.Updraft
                : battle.Level.HasGround ? CaptainLine.MagnetPulse
                : CaptainLine.GravityPulse);

        private bool IsInCity => battle.Level.Scenery == Scenery.City;

        public void WarnOfSleep() => Say(IsInCity ? CaptainLine.EmpPulse : CaptainLine.SleepSpell);
        public void AnnounceVanishing() => Say(IsInCity ? CaptainLine.HologramDecoy : CaptainLine.WitchVanishes);
        public void AnnounceShieldDown() => Say(CaptainLine.ShieldDown);

        public void AnnounceSupply() => Say(CaptainLine.SupplyIncoming);

        public void AnnounceCollected(PickupType type) =>
            Say(type switch
            {
                PickupType.Repair => CaptainLine.RepairCollected,
                PickupType.FastBuild => CaptainLine.FastBuildCollected,
                _ => CaptainLine.SafeLandingCollected
            });

        /// <summary>A most átjutó ellenfél csomagja; az áttörés üzenete ezt magyarázza el.</summary>
        public void ExplainBreakthrough(Cargo cargo) => breakthroughCargo = cargo;

        private CaptainLine ChooseBreakthroughLine(float health) => breakthroughCargo switch
        {
            Cargo.GridLock => CaptainLine.GridLocked,
            Cargo.CooldownJam => CaptainLine.CooldownJammed,
            _ => health <= Mothership.MaxHealth * CriticalHealth ? CaptainLine.Critical : CaptainLine.Breakthrough
        };

        private void ReportEnd()
        {
            // A végeredmény felirata középen van, itt csak a hang szól.
            if (!hasReportedEnd)
            {
                hasReportedEnd = true;
                sounds.Play(battle.IsWon ? Sound.PerfectBuild : Sound.GameOver);
                Say(!battle.IsWon ? CaptainLine.Defeat
                    : battle.Level.VictoryLine != CaptainLine.Victory ? battle.Level.VictoryLine
                    : battle.EndsChapter ? CaptainLine.ChapterComplete
                    : CaptainLine.Victory);
            }

            ShowText(string.Empty);
        }

        private void AnnounceNextWave()
        {
            var enemies = spawner.Schedule.NextEnemies;
            bool anyInAir = enemies.Any(order => IsFlying(order.Design));
            bool anyOnGround = enemies.Any(order => !IsFlying(order.Design));
            bool isLast = spawner.Schedule.NextWaveNumber == spawner.Schedule.WaveCount;

            CaptainLine line = enemies.Any(order => order.Design.IsBoss) ? battle.Level.BossLine
                : isLast ? CaptainLine.LastWave
                : anyInAir && anyOnGround ? CaptainLine.WarningBoth
                : anyInAir ? CaptainLine.WarningAir
                : CaptainLine.WarningGround;

            var names = enemies
                .GroupBy(order => order.DisplayName)
                .Select(group => group.Count() > 1 ? $"{group.Key} ×{group.Count()}" : group.Key);
            Say(line, string.Join(", ", names));
            messageTime = spawner.SecondsUntilNextWave;
        }

        /// <param name="details">Külön sorban kiírt részlet, amelyet a kapitány nem mond ki.</param>
        private void Say(CaptainLine line, string details = null)
        {
            Entry entry = ChooseVariant(line);
            ShowText(details == null ? entry.text.Text : $"{entry.text.Text}\n{details}");
            messageTime = SpeechDelay + entry.Clip.length + ReadingSeconds;

            voice.Stop();
            voice.clip = entry.Clip;
            voice.PlayDelayed(SpeechDelay);
        }

        /// <summary>
        /// Véletlen mondat a helyzethez. Egyik sem ismétlődik, amíg a többi el nem hangzott, és
        /// kétszer egymás után sem jön ugyanaz.
        /// </summary>
        private Entry ChooseVariant(CaptainLine line)
        {
            Entry[] variants = entries.Where(candidate => candidate.line == line).ToArray();
            if (!Unheard.TryGetValue(line, out List<int> left) || left.Count == 0)
            {
                left = Enumerable.Range(0, variants.Length).ToList();
                if (variants.Length > 1 && LastVariants.TryGetValue(line, out int last))
                {
                    left.Remove(last);
                }

                Unheard[line] = left;
            }

            int index = left[UnityEngine.Random.Range(0, left.Count)];
            left.Remove(index);
            LastVariants[line] = index;
            return variants[index];
        }

        private void ShowText(string text)
        {
            if (Message != text)
            {
                Message = text;
                messageLabel.text = TextWrap.Wrap(text, LineLength);
            }
        }

        private bool IsFlying(EnemyDesign design) => !battle.Level.HasGround || design.FlightHeight > 0f;
    }
}
