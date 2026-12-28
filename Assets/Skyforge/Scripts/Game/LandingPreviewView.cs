using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Ismétlődő, áttetsző előnézet a szerkezet várható landolásáról. Az alkatrész színe a
    /// várható állapota: halványkék ép, sárga sérült, piros elpusztul. Felirat is jelzi a
    /// várható magasságot, a súlyt és az érkezés eredményét.
    /// </summary>
    public class LandingPreviewView : MonoBehaviour
    {
        // A valódi alkatrészek mögött, de a rács előtt.
        private const float GhostDepth = 0.45f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private Material intactMaterial;
        [SerializeField] private Material damagedMaterial;
        [SerializeField] private Material destroyedMaterial;

        [Header("Felirat")]
        [SerializeField] private TextMesh summaryLabel;
        [SerializeField] private Color intactColor = Color.green;
        [SerializeField] private Color damagedColor = Color.yellow;
        [SerializeField] private Color destroyedColor = Color.red;

        [Tooltip("Szünet két lejátszás között, másodpercben. Hangolandó.")]
        [SerializeField, Min(0f)] private float pause = 0.6f;

        private readonly Dictionary<GridCell, GameObject> ghosts = new Dictionary<GridCell, GameObject>();
        private Structure structure;
        private LandingPreview current;
        private float playTime;
        private bool isReinforced;

        public int GhostCount => ghosts.Count;
        public string Summary => summaryLabel.text;

        public void Show(
            Structure shownStructure, IReadOnlyDictionary<GridCell, PartDefinition> parts, bool reinforced)
        {
            Hide();
            isReinforced = reinforced;
            if (shownStructure.Parts.Count == 0)
            {
                return;
            }

            structure = shownStructure;
            foreach (KeyValuePair<GridCell, PartDefinition> part in parts)
            {
                ghosts.Add(part.Key, visuals.Create(part.Value.VisualId, transform, Vector3.zero));
            }

            Restart();
        }

        public void Hide()
        {
            foreach (GameObject ghost in ghosts.Values)
            {
                Destroy(ghost);
            }

            ghosts.Clear();
            current = null;
            summaryLabel.text = string.Empty;
        }

        private void Update()
        {
            if (current == null)
            {
                return;
            }

            playTime += Time.deltaTime;
            if (playTime >= current.FrameCount * GameRules.FixedTimeStep + pause)
            {
                // Újraszámolva ismétel, így követi a csata közben megváltozott helyzetet.
                Restart();
            }

            MoveGhosts();
        }

        private void Restart()
        {
            playTime = 0f;
            current = LandingPreview.Create(battle.Simulation, structure, battle.Pace, isReinforced);
            foreach (LandingPreview.PartTrack part in current.Parts)
            {
                Material material = part.Outcome switch
                {
                    PartOutcome.Intact => intactMaterial,
                    PartOutcome.Damaged => damagedMaterial,
                    _ => destroyedMaterial
                };

                foreach (Renderer ghostRenderer in ghosts[part.Cell].GetComponentsInChildren<Renderer>(true))
                {
                    // A körvonal anyaga is lecserélődik, különben átlátszatlan lenne.
                    ghostRenderer.sharedMaterials = new[] { material };
                }
            }

            ShowSummary();
            MoveGhosts();
        }

        private void ShowSummary()
        {
            string weight = Localization.Text("Weight", "Súly") +
                $": {structure.Parts.Sum(part => part.Stats.Weight):0}";
            if (!battle.Level.HasGround && !Lift.CanHover(structure))
            {
                summaryLabel.color = destroyedColor;
                summaryLabel.text = Localization.Text(
                    $"No lift     {weight}\nToo heavy: falls into the abyss!",
                    $"Nem lebeg     {weight}\nTúl nehéz: a mélybe zuhan!");
                return;
            }

            int destroyed = current.Parts.Count(part => part.Outcome == PartOutcome.Destroyed);
            int damaged = current.Parts.Count(part => part.Outcome == PartOutcome.Damaged);
            summaryLabel.color = destroyed > 0 ? destroyedColor : damaged > 0 ? damagedColor : intactColor;

            string outcome = destroyed > 0 ? Localization.Text(
                    destroyed == 1 ? "1 part will break" : $"{destroyed} parts will break",
                    $"{destroyed} alkatrész elpusztul")
                : damaged > 0 ? Localization.Text(
                    damaged == 1 ? "1 part will be damaged" : $"{damaged} parts will be damaged",
                    $"{damaged} alkatrész megsérül")
                : Localization.Text("Arrives undamaged", "Épen érkezik");
            summaryLabel.text = $"{DescribeLevels(structure)}     {weight}\n{outcome}";
        }

        /// <summary>
        /// A szintek, ahol a szerkezet haladni fog. A harctér szélén számok jelölik őket, alulról 1-től.
        /// </summary>
        public static string DescribeLevels(Structure structure)
        {
            int lowest = Mathf.RoundToInt(Lift.TargetHeight(structure)) + 1;
            int highest = lowest + structure.HighestRow - structure.LowestRow;
            string levels = lowest == highest ? $"{lowest}" : $"{lowest}–{highest}";
            return Localization.Text($"Altitude {levels}", $"{levels}. szint");
        }

        private void MoveGhosts()
        {
            int frame = Mathf.Min((int)(playTime / GameRules.FixedTimeStep), current.FrameCount - 1);
            foreach (LandingPreview.PartTrack part in current.Parts)
            {
                (float x, float y) = part.Positions[frame];
                GameObject ghost = ghosts[part.Cell];
                ghost.transform.position = new Vector3(x, y, GhostDepth);

                // Csak a harctéren látszik, az építőrácsot nem takarja.
                ghost.SetActive(y <= GameRules.BattleRows - 1 && x <= GameRules.BattleColumns - 1);
            }
        }
    }
}
