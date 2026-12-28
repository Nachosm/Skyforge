using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Az építést érintő hatások hátralévő ideje, és a zárolt sorok takarása a rácson.</summary>
    public class WorkshopView : MonoBehaviour
    {
        private const int EffectsPerLine = 2;

        [SerializeField] private BuildController builder;
        [SerializeField] private TextMesh effectsLabel;

        [Tooltip("Egy mező magas takarás a rács aljától; a zárolt sorokra nyúlik.")]
        [SerializeField] private Transform lockShade;
        [SerializeField] private TextMesh lockLabel;

        public bool IsLockVisible => lockShade.gameObject.activeSelf;
        public string Effects => effectsLabel.text;

        private void Update()
        {
            Workshop workshop = builder.Workshop;
            var effects = new List<string>();
            AddEffect(effects, Cargo.FastBuild, workshop.FastBuildSeconds);
            AddEffect(effects, Cargo.SafeLanding, workshop.SafeLandingSeconds);
            AddEffect(effects, Cargo.CooldownJam, workshop.JamSeconds);
            effectsLabel.text = string.Concat(effects);

            int rows = workshop.LockedRows;
            lockShade.gameObject.SetActive(rows > 0);
            lockLabel.gameObject.SetActive(rows > 0);
            if (rows > 0)
            {
                Vector3 scale = lockShade.localScale;
                lockShade.localScale = new Vector3(scale.x, rows, scale.z);
                float middle = (rows - 1) / 2f;
                lockShade.localPosition = WithHeight(lockShade.localPosition, middle);
                lockLabel.transform.localPosition = WithHeight(lockLabel.transform.localPosition, middle);
                lockLabel.text = $"{CargoTexts.NameOf(Cargo.GridLock)}: {Seconds(workshop.LockSeconds)}";
            }
        }

        private static Vector3 WithHeight(Vector3 position, float height) =>
            new Vector3(position.x, height, position.z);

        private static void AddEffect(List<string> effects, Cargo cargo, float seconds)
        {
            if (seconds > 0f)
            {
                string separator = effects.Count == 0 ? string.Empty : effects.Count % EffectsPerLine == 0 ? "\n" : "   ";
                effects.Add($"{separator}{CargoTexts.ColoredNameOf(cargo)}: {Seconds(seconds)}");
            }
        }

        private static string Seconds(float seconds) =>
            Localization.Text($"{Mathf.CeilToInt(seconds)} s", $"{Mathf.CeilToInt(seconds)} mp");
    }
}
