using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>A billentyűzetről vezérelt építés az építőrácson.</summary>
    public class BuildController : MonoBehaviour
    {
        private const string ActionMapName = "Build";
        private const float PartDepth = -1f;

        // Hangolandó kezdőmező.
        private static readonly GridCell StartCell = new GridCell(3, 0);

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PartCatalog catalog;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private PartPalette palette;
        [SerializeField] private CursorView cursorView;
        [SerializeField] private BattleRunner battle;

        [Tooltip("A rács, amelynek helyi (x, y) koordinátája az (x, y) mező középpontja.")]
        [SerializeField] private Transform gridOrigin;

        private readonly Dictionary<PartDefinition, Cooldown> cooldowns = new Dictionary<PartDefinition, Cooldown>();
        private Dictionary<GridCell, Transform> placedVisuals = new Dictionary<GridCell, Transform>();
        private InputActionMap actions;
        private PartSelector selector;

        public BuildGrid Grid { get; private set; } = new BuildGrid();
        public GridCell Cursor { get; private set; } = StartCell;
        public PartDefinition SelectedPart => selector.Current;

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
            foreach (Cooldown cooldown in cooldowns.Values)
            {
                cooldown.Tick(Time.deltaTime);
            }

            if (Pressed("PreviousPart")) selector.SelectPrevious();
            if (Pressed("NextPart")) selector.SelectNext();

            if (Pressed("Up")) MoveCursor(GridCell.Up);
            if (Pressed("Down")) MoveCursor(GridCell.Down);
            if (Pressed("Left")) MoveCursor(GridCell.Left);
            if (Pressed("Right")) MoveCursor(GridCell.Right);

            if (Pressed("Place")) PlaceSelectedPart();
            if (Pressed("Deploy")) DeployStructure();

            Refresh();
        }

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        private void MoveCursor(GridCell direction)
        {
            GridCell target = Cursor + direction;
            if (Grid.Contains(target))
            {
                Cursor = target;
            }
        }

        private void PlaceSelectedPart()
        {
            PartStats stats = SelectedPart.Stats;
            Cooldown cooldown = cooldowns[SelectedPart];
            if (cooldown.IsReady && Grid.TryPlace(Cursor, stats))
            {
                cooldown.Start(stats.Cooldown);
                GameObject visual = visuals.Create(
                    SelectedPart.VisualId, gridOrigin, new Vector3(Cursor.X, Cursor.Y, PartDepth));
                placedVisuals.Add(Cursor, visual.transform);
            }
        }

        /// <summary>A kész vagy félkész szerkezet a harctérre kerül, a rács kiürül.</summary>
        private void DeployStructure()
        {
            if (Grid.PartCount == 0)
            {
                return;
            }

            battle.Deploy(Grid.CreateStructure(), placedVisuals);
            Grid = new BuildGrid();
            placedVisuals = new Dictionary<GridCell, Transform>();
        }

        private void Refresh()
        {
            cursorView.Show(new Vector2(Cursor.X, Cursor.Y), GetCursorState());
            palette.Show(SelectedPart, cooldowns);
        }

        private CursorState GetCursorState()
        {
            if (!Grid.CanPlace(Cursor))
            {
                return CursorState.Blocked;
            }

            return cooldowns[SelectedPart].IsReady ? CursorState.Allowed : CursorState.Waiting;
        }
    }
}
