using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>
    /// A billentyűzetről vezérelt építés. A nyilak alkatrészt választanak; a leeresztett
    /// alkatrészt oszlopról oszlopra viszik, amíg a játékos le nem ejti.
    /// </summary>
    public class BuildController : MonoBehaviour
    {
        private const string ActionMapName = "Build";
        private const float PartDepth = -1f;

        // Hangolandó: mező/s, ekkora sebességgel esik a helyére a beépített alkatrész.
        private const float PartFallSpeed = 25f;

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PartCatalog catalog;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private PartPalette palette;
        [SerializeField] private CursorView cursorView;
        [SerializeField] private BattleRunner battle;
        [SerializeField] private LandingPreviewView preview;

        [Tooltip("A rács, amelynek helyi (x, y) koordinátája az (x, y) mező középpontja.")]
        [SerializeField] private Transform gridOrigin;

        private readonly Dictionary<PartDefinition, Cooldown> cooldowns = new Dictionary<PartDefinition, Cooldown>();
        private Dictionary<GridCell, Transform> placedVisuals = new Dictionary<GridCell, Transform>();
        private Dictionary<GridCell, PartDefinition> placedParts = new Dictionary<GridCell, PartDefinition>();
        private Transform carriedVisual;
        private bool isPreviewOutdated;
        private InputActionMap actions;
        private PartSelector selector;

        public BuildGrid Grid { get; private set; } = new BuildGrid();
        public PartDefinition SelectedPart => selector.Current;

        /// <summary>Igaz, ha a kiválasztott alkatrész le van eresztve, és oszlopot választunk neki.</summary>
        public bool IsCarrying => carriedVisual != null;

        /// <summary>A leeresztett alkatrész oszlopa.</summary>
        public int CarriedColumn { get; private set; }

        private void Awake()
        {
            actions = controls.FindActionMap(ActionMapName, throwIfNotFound: true);
            selector = new PartSelector(catalog.Parts);
            palette.Initialize(catalog, visuals);
            foreach (PartDefinition part in catalog.Parts)
            {
                cooldowns.Add(part, new Cooldown());
            }

            Refresh();
        }

        private void OnEnable() => actions.Enable();
        private void OnDisable() => actions.Disable();

        private void Update()
        {
            if (battle.IsOver)
            {
                preview.Hide();
                return;
            }

            foreach (Cooldown cooldown in cooldowns.Values)
            {
                cooldown.Tick(Time.deltaTime);
            }

            if (IsCarrying)
            {
                if (Pressed("Left")) CarryTo(CarriedColumn - 1);
                if (Pressed("Right")) CarryTo(CarriedColumn + 1);
                if (Pressed("Cancel")) PutBack();
                else if (Pressed("Place")) DropCarriedPart();
            }
            else
            {
                if (Pressed("Left")) selector.SelectPrevious();
                if (Pressed("Right")) selector.SelectNext();
                if (Pressed("Place")) PickUpSelectedPart();
            }

            if (Pressed("Deploy")) DeployStructure();

            MoveFallingParts();
            UpdatePreview();
            Refresh();
        }

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        private void PickUpSelectedPart()
        {
            if (cooldowns[SelectedPart].IsReady)
            {
                carriedVisual = visuals.Create(SelectedPart.VisualId, gridOrigin, Vector3.zero).transform;
                CarryTo(selector.Index);
            }
        }

        private void CarryTo(int column)
        {
            CarriedColumn = Mathf.Clamp(column, 0, GameRules.BuildColumns - 1);
            float height = ScreenLayout.CarryHeight - gridOrigin.position.y;
            carriedVisual.localPosition = new Vector3(CarriedColumn, height, PartDepth);
            isPreviewOutdated = true;
        }

        private void PutBack()
        {
            Destroy(carriedVisual.gameObject);
            carriedVisual = null;
            isPreviewOutdated = true;
        }

        private void DropCarriedPart()
        {
            GridCell cell = Grid.LandingCell(CarriedColumn);
            PartStats stats = SelectedPart.Stats;
            if (Grid.TryDrop(CarriedColumn, stats))
            {
                cooldowns[SelectedPart].Start(stats.Cooldown);
                placedVisuals.Add(cell, carriedVisual);
                placedParts.Add(cell, SelectedPart);
                carriedVisual = null;
                isPreviewOutdated = true;
            }
        }

        private void MoveFallingParts()
        {
            foreach (KeyValuePair<GridCell, Transform> placed in placedVisuals)
            {
                var target = new Vector3(placed.Key.X, placed.Key.Y, PartDepth);
                placed.Value.localPosition = Vector3.MoveTowards(
                    placed.Value.localPosition, target, PartFallSpeed * Time.deltaTime);
            }
        }

        /// <summary>A kész vagy félkész szerkezet a harctérre kerül, a rács kiürül.</summary>
        private void DeployStructure()
        {
            if (Grid.PartCount == 0)
            {
                return;
            }

            battle.Add(BattleUnit.Drop(Grid.CreateStructure()), placedVisuals);
            Grid = new BuildGrid();
            placedVisuals = new Dictionary<GridCell, Transform>();
            placedParts = new Dictionary<GridCell, PartDefinition>();
            isPreviewOutdated = true;
        }

        /// <summary>
        /// Az előnézet azt mutatja, mi történne, ha most bevetnénk a szerkezetet, a
        /// leeresztett alkatrésszel együtt, ha az beépíthető.
        /// </summary>
        private void UpdatePreview()
        {
            if (!isPreviewOutdated)
            {
                return;
            }

            isPreviewOutdated = false;
            var parts = new Dictionary<GridCell, PartDefinition>(placedParts);
            Structure structure = Grid.CreateStructure();
            if (IsCarrying && Grid.CanDrop(CarriedColumn))
            {
                structure = Grid.CreateStructureWith(CarriedColumn, SelectedPart.Stats);
                parts.Add(Grid.LandingCell(CarriedColumn), SelectedPart);
            }

            preview.Show(structure, parts);
        }

        private void Refresh()
        {
            palette.Show(SelectedPart, cooldowns, showArrow: !IsCarrying);
            if (!IsCarrying)
            {
                cursorView.Hide();
                return;
            }

            // Tele oszlopnál a legfelső mező jelzi, hogy oda már nem fér alkatrész.
            GridCell cell = Grid.LandingCell(CarriedColumn);
            int visibleRow = Mathf.Min(cell.Y, GameRules.BuildRows - 1);
            cursorView.Show(new Vector2(cell.X, visibleRow), Grid.CanDrop(CarriedColumn));
        }
    }
}
