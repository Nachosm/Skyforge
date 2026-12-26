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
        private static readonly GridCell StartCell = new GridCell(2, 0);

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PartCatalog catalog;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private PartPalette palette;
        [SerializeField] private CursorView cursorView;

        [Tooltip("A rács, amelynek helyi (x, y) koordinátája az (x, y) mező középpontja.")]
        [SerializeField] private Transform gridOrigin;

        private InputActionMap actions;
        private PartSelector selector;

        public BuildGrid Grid { get; } = new BuildGrid();
        public GridCell Cursor { get; private set; } = StartCell;
        public PartDefinition SelectedPart => selector.Current;

        private void Awake()
        {
            actions = controls.FindActionMap(ActionMapName, throwIfNotFound: true);
            selector = new PartSelector(catalog.Parts);
            palette.Initialize(catalog, visuals);
            Refresh();
        }

        private void OnEnable() => actions.Enable();
        private void OnDisable() => actions.Disable();

        private void Update()
        {
            if (Pressed("Wheel")) selector.SelectType(PartType.Wheel);
            if (Pressed("Rocket")) selector.SelectType(PartType.Rocket);
            if (Pressed("Drill")) selector.SelectType(PartType.Drill);
            if (Pressed("Saucer")) selector.SelectType(PartType.Saucer);
            if (Pressed("CycleVariant")) selector.CycleVariant();

            if (Pressed("Up")) MoveCursor(GridCell.Up);
            if (Pressed("Down")) MoveCursor(GridCell.Down);
            if (Pressed("Left")) MoveCursor(GridCell.Left);
            if (Pressed("Right")) MoveCursor(GridCell.Right);

            if (Pressed("Place")) PlaceSelectedPart();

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
            if (Grid.TryPlace(Cursor, SelectedPart.Stats))
            {
                visuals.Create(SelectedPart.VisualId, gridOrigin, new Vector3(Cursor.X, Cursor.Y, PartDepth));
            }
        }

        private void Refresh()
        {
            cursorView.Show(new Vector2(Cursor.X, Cursor.Y), Grid.CanPlace(Cursor));
            palette.ShowSelection(SelectedPart);
        }
    }
}
