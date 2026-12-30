using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A főellenségnél a mag tartóssága látszik. Minden ellenfél fölött olvasható a csomagja, és hogy mennyit vesz el az anyahajótól, ha átér. Áttöréskor a
    /// levont életerő a bal szélen nagyban is megjelenik.
    /// </summary>
    public class EnemyLabels : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float PopupSeconds = 2.5f;
        private const float PopupRiseSpeed = 0.6f;
        private const float GapAbove = 0.55f;

        [SerializeField] private BattleRunner battle;

        [Header("Kikapcsolt minták")]
        [SerializeField] private TextMesh labelTemplate;
        [SerializeField] private TextMesh popupTemplate;

        private readonly Dictionary<BattleUnit, TextMesh> labels = new Dictionary<BattleUnit, TextMesh>();

        public IEnumerable<string> Texts => labels.Values.Select(label => label.text);
        public string LastPopup { get; private set; } = string.Empty;

        private void Start() => battle.Simulation.BrokeThrough += ShowPopup;

        private void LateUpdate()
        {
            foreach (BattleUnit gone in labels.Keys.Except(battle.Simulation.Units).ToList())
            {
                Destroy(labels[gone].gameObject);
                labels.Remove(gone);
            }

            foreach (BattleUnit unit in battle.Simulation.Units)
            {
                if (unit.Heading == Heading.Left)
                {
                    Show(unit);
                }
            }
        }

        private void Show(BattleUnit unit)
        {
            if (!labels.TryGetValue(unit, out TextMesh label))
            {
                label = Instantiate(labelTemplate, transform);
                label.gameObject.SetActive(true);
                labels.Add(unit, label);
            }

            label.text = Describe(unit);

            // Az időlépések között előreszámolva, hogy lassú tempónál se akadozzon.
            float center = (unit.Structure.LeftmostColumn + unit.Structure.RightmostColumn) / 2f;
            float x = unit.X + center + unit.VelocityX * battle.UnsimulatedBattleTime;
            float top = unit.Height + unit.Structure.HighestRow - unit.Structure.LowestRow;

            // A még csak érkező ellenfél felirata is a képernyőn legyen.
            label.transform.position = new Vector3(
                Mathf.Min(x, ScreenLayout.Battle.XMax), top + GapAbove, labelTemplate.transform.position.z);
        }

        /// <summary>A csomagok neve soronként, alattuk a várható sebzés.</summary>
        private string Describe(BattleUnit unit)
        {
            if (unit.IsBoss)
            {
                if (unit.IsEthereal)
                {
                    return battle.Level.Scenery == Scenery.City
                        ? Localization.Text("Hologram!", "Hologram!")
                        : Localization.Text("Vanished!", "Eltűnt!");
                }

                string core = Localization.Text("Core", "Mag");
                if (unit.IsShielded)
                {
                    int generators = unit.Structure.Parts.Count(part => part.Stats.Trait == PartTrait.ShieldGenerator);
                    return Localization.Text(
                        $"{core} shielded: {generators} generators", $"{core} pajzs alatt: {generators} generátor");
                }

                return $"{core}: {Mathf.CeilToInt(unit.Core.Durability)} / {unit.Core.Stats.Durability:0}";
            }

            return string.Join(
                "\n", unit.Cargos.Select(CargoTexts.ColoredNameOf).Append($"-{unit.BreakthroughDamage:0}"));
        }

        private void ShowPopup(BattleUnit unit)
        {
            LastPopup = Localization.Text(
                $"-{unit.BreakthroughDamage:0} hull", $"-{unit.BreakthroughDamage:0} életerő");
            TextMesh popup = Instantiate(popupTemplate, transform);
            popup.text = LastPopup;
            popup.transform.position = new Vector3(
                ScreenLayout.Battle.XMin + 0.5f, unit.Height + 0.5f, popupTemplate.transform.position.z);
            popup.gameObject.SetActive(true);
            StartCoroutine(Rise(popup));
        }

        private static System.Collections.IEnumerator Rise(TextMesh popup)
        {
            for (float time = 0f; time < PopupSeconds; time += Time.deltaTime)
            {
                popup.transform.position += Vector3.up * (PopupRiseSpeed * Time.deltaTime);
                yield return null;
            }

            Destroy(popup.gameObject);
        }
    }
}
