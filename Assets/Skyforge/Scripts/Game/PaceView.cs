using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A csata tempójának fokozata. A szünet után, amikor a tempó nő, nagy felirat is jelzi.
    /// </summary>
    public class PaceView : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float BannerSeconds = 3f;
        private const float PulsesPerSecond = 1.5f;
        private const float PulseSize = 0.06f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private TextMesh label;
        [SerializeField] private TextMesh banner;

        private int shownStage;
        private float bannerTime;

        public bool IsBannerVisible => banner.gameObject.activeSelf;

        private void Update()
        {
            string steps = $"{battle.Stage + 1} / {battle.StageCount}";
            label.text = spawner.Schedule.Phase == WavePhase.Break
                ? Localization.Text("Faster after the break", "A szünet után gyorsabb") +
                    $": {battle.Stage + 2} / {battle.StageCount}"
                : Localization.Text($"Speed: {steps}", $"Tempó: {steps}");

            if (battle.Stage > shownStage)
            {
                shownStage = battle.Stage;
                bannerTime = BannerSeconds;
                banner.text = Localization.Text(
                    $"Faster now!\nSpeed: {steps}", $"Gyorsul a csata!\nTempó: {steps}");
                sounds.Play(Sound.PerfectBuild);
            }

            bannerTime -= Time.deltaTime;
            banner.gameObject.SetActive(bannerTime > 0f && !battle.IsOver);
            float pulse = Mathf.Sin(Time.time * PulsesPerSecond * 2f * Mathf.PI) * PulseSize;
            banner.transform.localScale = Vector3.one * (1f + pulse);
        }
    }
}
