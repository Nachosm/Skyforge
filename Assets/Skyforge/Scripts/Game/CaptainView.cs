using System.Linq;
using System.Text;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A kapitány rövid üzenetei: közelgő hullámok iránya és az anyahajó állapota.</summary>
    public class CaptainView : MonoBehaviour
    {
        // Hangolandó értékek.
        private const int LineLength = 24;
        private const float MessageSeconds = 7f;
        private const float AlarmSeconds = 3f;
        private const float CriticalHealth = 0.4f;
        private const float NodAngle = 2f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private WaveForecastView forecast;
        [SerializeField] private Transform portrait;
        [SerializeField] private TextMesh messageLabel;
        [SerializeField] private SoundPlayer sounds;

        private float messageTime;
        private float alarmTime;
        private float lastHealth = Mothership.MaxHealth;
        private int announcedWave;
        private bool hasReportedEnd;

        public string Message { get; private set; }

        private void Start() => Say("Itt a kapitány. Építs járműveket, mielőtt ideérnek!", MessageSeconds);

        private void Update()
        {
            messageTime -= Time.deltaTime;
            alarmTime -= Time.deltaTime;

            float health = battle.Simulation.Mothership.Health;
            if (battle.IsOver)
            {
                Say(string.Empty, 0f);
                if (!hasReportedEnd)
                {
                    hasReportedEnd = true;
                    sounds.Play(Sound.GameOver);
                }
            }
            else if (health < lastHealth)
            {
                alarmTime = AlarmSeconds;
                sounds.Play(Sound.Alarm);
                Say(health <= Mothership.MaxHealth * CriticalHealth
                    ? "Áttörtek! Az anyahajó kritikus állapotban!"
                    : "Áttörtek! Megsérült az anyahajó!", MessageSeconds);
            }
            else if (forecast.IsWarning && announcedWave != spawner.Schedule.NextWaveNumber && alarmTime <= 0f)
            {
                announcedWave = spawner.Schedule.NextWaveNumber;
                sounds.Play(Sound.Warning);
                Say(DescribeNextWave(), spawner.SecondsUntilNextWave);
            }
            else if (messageTime <= 0f)
            {
                Say(string.Empty, 0f);
            }

            lastHealth = health;

            // Beszéd közben finoman bólogat.
            float nod = Message.Length > 0 ? Mathf.Sin(Time.time * 7f) * NodAngle : 0f;
            portrait.localRotation = Quaternion.Euler(0f, 0f, nod);
        }

        /// <summary>Rövid üzenet a játék más részeiből.</summary>
        public void Announce(string message) => Say(message, MessageSeconds);

        private void Say(string message, float seconds)
        {
            Message = message;
            messageTime = seconds;
            messageLabel.text = Wrap(message);
        }

        private string DescribeNextWave()
        {
            var enemies = spawner.Schedule.NextEnemies;
            bool anyInAir = enemies.Any(IsFlying);
            bool anyOnGround = enemies.Any(design => !IsFlying(design));
            string where = anyInAir && anyOnGround ? "a talajon és a levegőben"
                : anyInAir ? "a levegőben"
                : "a talajon";
            var names = enemies
                .GroupBy(design => design.DisplayName)
                .Select(group => group.Count() > 1 ? $"{group.Key} ×{group.Count()}" : group.Key);
            return $"Figyelem! Jobbról, {where}: {string.Join(", ", names)}.";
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
