using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>
    /// Eszközválasztó a pálya előtt. A nyilak mozognak, a Space vagy a kattintás betesz és
    /// kivesz, az Enter indít, az R visszaállítja a pályára ajánlott készletet.
    /// </summary>
    public class LoadoutPage : MonoBehaviour
    {
        private class Slot
        {
            public PartDefinition Part;
            public GameObject Visual;
            public Renderer Frame;
            public GameObject RecommendedMark;
            public GameObject IngredientMark;
            public TextMesh NewsMark;
        }

        private const int DefaultColumns = 8;

        // Teljes méretű mezőkkel ennyi sor fér ki.
        private const float FullSizeRows = 3.3f;
        private const int NewsLineLength = 112;

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private PartCollection collection;
        [SerializeField] private PartVisualLibrary visuals;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("A pálya tervrajzai; amelyikhez hiányzik egy típus, az halvány.")]
        [SerializeField] private BlueprintListView blueprintList;

        [Tooltip("Ezek a menü elemei, amelyek ilyenkor nem látszanak.")]
        [SerializeField] private GameObject[] hiddenWhileOpen;

        [Header("Rács")]
        [Tooltip("Az első alkatrész helye; a többi jobbra és lefelé következik.")]
        [SerializeField] private Transform origin;
        [SerializeField] private float spacing = 1.9f;
        [SerializeField] private float partSize = 1.4f;
        [SerializeField] private Transform cursor;

        [Header("Kikapcsolt minták")]
        [SerializeField] private Renderer frameTemplate;
        [SerializeField] private GameObject recommendedTemplate;
        [SerializeField] private GameObject ingredientTemplate;
        [SerializeField] private TextMesh newsTemplate;
        [SerializeField] private Material chosenMaterial;
        [SerializeField] private Material availableMaterial;

        [Header("Feliratok")]
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private TextMesh adviceLabel;

        [Tooltip("A pálya új és továbbfejlesztett eszközei.")]
        [SerializeField] private TextMesh newsLabel;
        [SerializeField] private TextMesh partLabel;
        [SerializeField] private TextMesh statsLabel;
        [SerializeField] private TextMesh countLabel;
        [SerializeField] private TextMesh startLabel;
        [SerializeField] private Color readyColor = Color.green;
        [SerializeField] private Color problemColor = Color.red;

        private readonly List<Slot> slots = new List<Slot>();
        private readonly HashSet<PartDefinition> ingredients = new HashSet<PartDefinition>();
        private LevelDefinition level;
        private Loadout loadout;
        private Action back;
        private int levelIndex;
        private int columns;
        private Vector3 cursorScale;
        private int openedFrame;
        private Vector2 lastPointer;

        public bool IsOpen => gameObject.activeSelf;
        public Loadout Loadout => loadout;
        public BlueprintListView Blueprints => blueprintList;
        public string News => newsLabel.text;
        public PartDefinition HighlightedPart => slots[SelectedIndex].Part;
        public int SelectedIndex { get; private set; }

        private void Awake() => cursorScale = cursor.localScale;

        public void Open(int index, LevelDefinition shownLevel, Action onBack)
        {
            SetVisible(true);
            controls.FindActionMap("Menu", throwIfNotFound: true).Enable();
            controls.FindActionMap("Build", throwIfNotFound: true).Enable();
            levelIndex = index;
            level = shownLevel;
            back = onBack;
            loadout = new Loadout(collection.GetLoadout(index, level));
            openedFrame = Time.frameCount;
            CreateSlots();

            // A tervrajzokhoz ténylegesen szükséges alkatrészek.
            ingredients.Clear();
            ingredients.UnionWith(level.Blueprints.SelectMany(blueprint => blueprint.GetParts().Values));
            blueprintList.Initialize(level.Blueprints, loadout.Parts, visuals);

            SelectedIndex = 0;
            Refresh();
        }

        public void Close() => SetVisible(false);

        private void SetVisible(bool isVisible)
        {
            gameObject.SetActive(isVisible);
            foreach (GameObject hidden in hiddenWhileOpen)
            {
                hidden.SetActive(!isVisible);
            }
        }

        /// <summary>Csak azok az alkatrészek jelennek meg, amelyek a pályára vihetők.</summary>
        private void CreateSlots()
        {
            foreach (Slot slot in slots)
            {
                Destroy(slot.Visual);
                Destroy(slot.Frame.gameObject);
                Destroy(slot.RecommendedMark);
                Destroy(slot.IngredientMark);
                Destroy(slot.NewsMark.gameObject);
            }

            slots.Clear();
            PartDefinition[] parts = collection.GetAvailable(levelIndex, level).ToArray();
            IReadOnlyList<PartDefinition> news = collection.GetNew(levelIndex, level);

            // Több eszköznél több oszlop van, arányosan kisebb mezőkkel, így a rács mérete nem nő.
            columns = DefaultColumns;
            while (Mathf.CeilToInt((float)parts.Length / columns) * Scale > FullSizeRows)
            {
                columns++;
            }

            origin.localScale = Vector3.one * Scale;
            for (int i = 0; i < parts.Length; i++)
            {
                PartDefinition part = parts[i];
                var position = new Vector3(i % columns * spacing, -(i / columns) * spacing, 0f);
                GameObject visual = visuals.Create(part.VisualId, origin, position);
                visual.transform.localScale *= partSize;

                Renderer frame = Instantiate(frameTemplate, origin);
                frame.transform.localPosition = position + frameTemplate.transform.localPosition;
                frame.gameObject.SetActive(true);
                GameObject mark = Instantiate(recommendedTemplate, origin);
                mark.transform.localPosition = position + recommendedTemplate.transform.localPosition;
                GameObject ingredientMark = Instantiate(ingredientTemplate, origin);
                ingredientMark.transform.localPosition = position + ingredientTemplate.transform.localPosition;
                TextMesh newsMark = Instantiate(newsTemplate, origin);
                newsMark.transform.localPosition = position + newsTemplate.transform.localPosition;
                newsMark.text = collection.PredecessorOf(part) == null
                    ? Localization.Text("NEW", "ÚJ")
                    : Localization.Text("UPGRADE", "FEJLESZTETT");
                newsMark.gameObject.SetActive(news.Contains(part));
                slots.Add(new Slot
                {
                    Part = part,
                    Visual = visual,
                    Frame = frame,
                    RecommendedMark = mark,
                    IngredientMark = ingredientMark,
                    NewsMark = newsMark
                });
            }
        }

        private float Scale => (float)DefaultColumns / columns;

        /// <summary>Hányadik változat, és mikor jön a következő.</summary>
        private string DescribeVersion(PartDefinition part)
        {
            string version = Localization.Text($"Version {collection.VersionOf(part)}", $"{collection.VersionOf(part)}. változat");
            return part.Upgrade == null
                ? version + Localization.Text(", the best of its kind", ", a legfejlettebb")
                : version + Localization.Text($", next at level {part.Upgrade.UnlockLevel}", $", a következő a {part.Upgrade.UnlockLevel}. pályán");
        }

        private void Update()
        {
            // Az a billentyű, amely megnyitotta, itt már ne számítson.
            if (Time.frameCount <= openedFrame)
            {
                return;
            }

            if (Pressed("Menu/Left")) MoveCursor(-1);
            if (Pressed("Menu/Right")) MoveCursor(1);
            if (Pressed("Menu/Up")) MoveCursorVertically(-1);
            if (Pressed("Menu/Down")) MoveCursorVertically(1);
            HandlePointer();

            if (Pressed("Menu/Back"))
            {
                Close();
                back();
                return;
            }

            if (Pressed("Build/Deploy"))
            {
                StartLevel();
                return;
            }

            if (Pressed("Build/Place")) Toggle();
            if (Pressed("Build/Restart"))
            {
                loadout.Reset(level.Parts);
                blueprintList.SetAvailableParts(loadout.Parts);
                sounds.Play(Sound.PickUp);
            }

            Refresh();
        }

        private bool Pressed(string action) => controls.FindAction(action, throwIfNotFound: true).WasPressedThisFrame();

        private void MoveCursor(int step)
        {
            SelectedIndex = (SelectedIndex + step + slots.Count) % slots.Count;
            sounds.Play(Sound.Select);
        }

        /// <summary>Az oszlopban marad; a nem teljes utolsó sor hiányzó helyeit átugorja.</summary>
        private void MoveCursorVertically(int direction)
        {
            int cells = (slots.Count + columns - 1) / columns * columns;
            do
            {
                SelectedIndex = (SelectedIndex + direction * columns + cells) % cells;
            }
            while (SelectedIndex >= slots.Count);

            sounds.Play(Sound.Select);
        }

        private void Toggle()
        {
            sounds.Play(loadout.Toggle(HighlightedPart) ? Sound.Place : Sound.Warning);
            blueprintList.SetAvailableParts(loadout.Parts);
        }

        private void StartLevel()
        {
            if (loadout.Problem != LoadoutProblem.None)
            {
                sounds.Play(Sound.Warning);
                return;
            }

            GameSession.SetLoadout(levelIndex, loadout.Parts.Select(part => part.VisualId));
            GameSession.StartLevel(levelIndex);
        }

        private void HandlePointer()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            Vector2 pointer = mouse.position.ReadValue();
            bool hasMoved = pointer != lastPointer;
            lastPointer = pointer;
            bool isClicked = mouse.leftButton.wasPressedThisFrame;
            if (!hasMoved && !isClicked)
            {
                return;
            }

            Vector2 position = Camera.main.ScreenToWorldPoint(pointer);
            Bounds start = startLabel.GetComponent<Renderer>().bounds;
            if (isClicked && position.x >= start.min.x && position.x <= start.max.x &&
                position.y >= start.min.y && position.y <= start.max.y)
            {
                StartLevel();
                return;
            }

            for (int i = 0; i < slots.Count; i++)
            {
                Vector2 distance = position - (Vector2)slots[i].Frame.transform.position;
                if (Mathf.Abs(distance.x) <= spacing * Scale / 2f && Mathf.Abs(distance.y) <= spacing * Scale / 2f)
                {
                    SelectedIndex = i;
                    if (isClicked)
                    {
                        Toggle();
                    }
                }
            }
        }

        private void Refresh()
        {
            foreach (Slot slot in slots)
            {
                slot.Frame.sharedMaterial = loadout.Parts.Contains(slot.Part) ? chosenMaterial : availableMaterial;
                slot.RecommendedMark.SetActive(level.Parts.Contains(slot.Part));
                slot.IngredientMark.SetActive(ingredients.Contains(slot.Part));
            }

            Vector3 position = slots[SelectedIndex].Frame.transform.position;
            cursor.position = new Vector3(position.x, position.y, cursor.position.z);
            cursor.localScale = cursorScale * Scale;

            titleLabel.text = $"{levelIndex + 1}. {level.DisplayName}";
            adviceLabel.text = level.Advice;
            partLabel.text = HighlightedPart.DisplayName;
            PartDefinition older = collection.PredecessorOf(HighlightedPart);
            statsLabel.text = PartPalette.DescribeStats(HighlightedPart.Stats, older != null ? older.Stats : (PartStats?)null) +
                $"\n{DescribeVersion(HighlightedPart)}";
            newsLabel.text = TextWrap.Wrap(collection.DescribeNew(levelIndex, level), NewsLineLength);
            countLabel.text = Localization.Text(
                $"Chosen: {loadout.Parts.Count} / {Loadout.Size}", $"Kiválasztva: {loadout.Parts.Count} / {Loadout.Size}");
            bool isReady = loadout.Problem == LoadoutProblem.None;
            countLabel.color = startLabel.color = isReady ? readyColor : problemColor;
            startLabel.text = loadout.Problem switch
            {
                LoadoutProblem.TooFew => Localization.Text(
                    $"Choose {Loadout.Size - loadout.Parts.Count} more", $"Válassz még {Loadout.Size - loadout.Parts.Count} eszközt"),
                LoadoutProblem.NothingMoves => Localization.Text(
                    "Take something that moves!", "Vigyél valamit, ami mozog!"),
                _ => Localization.Text("Enter: start", "Enter: indulás")
            };
        }
    }
}
