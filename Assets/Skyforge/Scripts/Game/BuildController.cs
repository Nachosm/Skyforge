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

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private PartPalette palette;
        [SerializeField] private CursorView cursorView;
        [SerializeField] private BattleRunner battle;
        [SerializeField] private LandingPreviewView preview;
        [SerializeField] private BuildSlotsView slotsView;
        [SerializeField] private BlueprintListView blueprintList;
        [SerializeField] private CaptainView captain;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("Csak akkor látszik, amikor van leeresztett alkatrész.")]
        [SerializeField] private GameObject putBackHint;

        [Tooltip("A rács, amelynek helyi (x, y) koordinátája az (x, y) mező középpontja.")]
        [SerializeField] private Transform gridOrigin;

        private readonly Dictionary<PartDefinition, Cooldown> cooldowns = new Dictionary<PartDefinition, Cooldown>();
        private BuildSlot[] slots;
        private Transform carriedVisual;
        private bool isPreviewOutdated;
        private InputActionMap actions;
        private PartSelector selector;

        /// <summary>Az éppen szerkesztett építési hely.</summary>
        public BuildSlot ActiveSlot => slots[ActiveSlotIndex];
        public int ActiveSlotIndex { get; private set; }
        public BuildGrid Grid => ActiveSlot.Grid;
        public PartDefinition SelectedPart => selector.Current;

        /// <summary>Az építést segítő és hátráltató hatások.</summary>
        public Workshop Workshop { get; } = new Workshop();

        /// <summary>Igaz, ha a kiválasztott alkatrész le van eresztve, és oszlopot választunk neki.</summary>
        public bool IsCarrying => carriedVisual != null;

        /// <summary>Most nyomták meg a bevetés gombját.</summary>
        public bool IsDeployPressed => Pressed("Deploy");

        /// <summary>A leeresztett alkatrész oszlopa.</summary>
        public int CarriedColumn { get; private set; }

        private void Awake()
        {
            actions = controls.FindActionMap(ActionMapName, throwIfNotFound: true);
            IReadOnlyList<PartDefinition> parts = battle.Parts;
            selector = new PartSelector(parts);
            palette.Initialize(parts, visuals);
            blueprintList.Initialize(battle.Level.Blueprints, parts, visuals);
            foreach (PartDefinition part in parts)
            {
                cooldowns.Add(part, new Cooldown());
            }

            slots = new BuildSlot[slotsView.SlotCount];
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = new BuildSlot(i + 1);
            }

            battle.Simulation.BrokeThrough += OnBrokeThrough;
            SelectSlot(0);
            Refresh();
        }

        private void OnEnable() => actions.Enable();
        private void OnDisable() => actions.Disable();

        private void Update()
        {
            if (battle.IsOver)
            {
                preview.Hide();
                slotsView.Hide();
                return;
            }

            // A szünet menüjében a billentyűk nem az építést vezérlik.
            if (Time.timeScale <= 0f)
            {
                return;
            }

            UpdateWorkshop();
            foreach (Cooldown cooldown in cooldowns.Values)
            {
                cooldown.Tick(Time.deltaTime * Workshop.CooldownSpeed);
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
                if (Pressed("Left"))
                {
                    selector.SelectPrevious();
                    sounds.Play(Sound.Select);
                }

                if (Pressed("Right"))
                {
                    selector.SelectNext();
                    sounds.Play(Sound.Select);
                }

                if (Pressed("Place")) PickUpSelectedPart();
            }

            if (Pressed("Deploy")) DeployStructure();
            if (Pressed("NextSlot")) SelectSlot((ActiveSlotIndex + 1) % slots.Length);

            foreach (BuildSlot slot in slots)
            {
                slot.MoveFallingParts(Time.deltaTime);
            }

            UpdatePreview();
            Refresh();
        }

        private bool IsLandingSafe => Workshop.SafeLandingSeconds > 0f;

        private void UpdateWorkshop()
        {
            bool wasLandingSafe = IsLandingSafe;
            Workshop.Tick(Time.deltaTime);
            isPreviewOutdated |= wasLandingSafe != IsLandingSafe;
            foreach (BuildSlot slot in slots)
            {
                isPreviewOutdated |= slot.SetLockedRows(Workshop.LockedRows);
            }
        }

        /// <summary>A csomag hatása az építésre; a jutalom és az ártó csomag is ide érkezik.</summary>
        public void Apply(Cargo cargo)
        {
            Workshop.Apply(cargo);
            isPreviewOutdated = true;
        }

        private void OnBrokeThrough(BattleUnit enemy)
        {
            foreach (Cargo cargo in enemy.Cargos)
            {
                if (!cargo.IsReward())
                {
                    Apply(cargo);
                    captain.ExplainBreakthrough(cargo);
                }
            }
        }

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        /// <summary>Másik építményre vált; a leeresztett alkatrész a kézben marad.</summary>
        private void SelectSlot(int index)
        {
            ActiveSlotIndex = index;
            slotsView.Show(slots, index, gridOrigin);
            isPreviewOutdated = true;
        }

        private void PickUpSelectedPart()
        {
            if (cooldowns[SelectedPart].IsReady)
            {
                carriedVisual = visuals.Create(SelectedPart.VisualId, gridOrigin, Vector3.zero).transform;
                CarryTo(selector.Index);
                sounds.Play(Sound.PickUp);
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
            if (ActiveSlot.TryDrop(CarriedColumn, SelectedPart, carriedVisual))
            {
                cooldowns[SelectedPart].Start(SelectedPart.Stats.Cooldown);
                carriedVisual = null;
                isPreviewOutdated = true;
                sounds.Play(Sound.Place);
            }
        }

        /// <summary>A szerkesztett, kész vagy félkész szerkezet a harctérre kerül, a többi marad.</summary>
        private void DeployStructure()
        {
            if (Grid.PartCount == 0)
            {
                return;
            }

            Structure structure = Grid.CreateStructure();
            BlueprintDefinition blueprint = blueprintList.FindMatch(structure);
            sounds.Play(blueprint != null ? Sound.PerfectBuild : Sound.Deploy);
            if (blueprint != null)
            {
                structure = blueprint.Blueprint.Upgrade(structure);
                captain.AnnouncePerfectBuild(blueprint.DisplayName);
            }

            ActiveSlot.Deploy(battle, structure, IsLandingSafe);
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
            slotsView.ShowMiniature(ActiveSlotIndex, ActiveSlot.Parts);
            var parts = new Dictionary<GridCell, PartDefinition>(ActiveSlot.Parts);
            Structure structure = Grid.CreateStructure();
            if (IsCarrying && Grid.CanDrop(CarriedColumn))
            {
                structure = Grid.CreateStructureWith(CarriedColumn, SelectedPart.Stats);
                parts.Add(Grid.LandingCell(CarriedColumn), SelectedPart);
            }

            // A tervrajz már a leeresztett alkatrésszel is jelez, és az előnézet a bónusszal számol.
            BlueprintDefinition blueprint = structure.Parts.Count > 0 ? blueprintList.FindMatch(structure) : null;
            blueprintList.Show(blueprint);
            preview.Show(blueprint != null ? blueprint.Blueprint.Upgrade(structure) : structure, parts, IsLandingSafe);
        }

        private void Refresh()
        {
            palette.Show(SelectedPart, cooldowns, showArrow: !IsCarrying);
            putBackHint.SetActive(IsCarrying);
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
