using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A pálya tervrajzai: ábra, mellette név, szintek és bónusz. A teljesített rajz kiemelve.</summary>
    public class BlueprintListView : MonoBehaviour
    {
        private class Item
        {
            public BlueprintDefinition Definition;
            public TextMesh Label;
            public GameObject Highlight;
            public bool IsBuildable;
        }

        private const float DiagramScale = 0.9f;
        private const float HighlightMargin = 0.4f;

        [SerializeField] private float spacing = 6.3f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color matchedColor = Color.green;
        [SerializeField] private Color unavailableColor = Color.gray;

        [Header("Kikapcsolt minták")]
        [SerializeField] private TextMesh labelTemplate;
        [SerializeField] private GameObject highlightTemplate;

        private readonly List<Item> items = new List<Item>();
        private readonly List<GameObject> created = new List<GameObject>();

        /// <summary>Hány rajz építhető meg a jelenlegi készletből.</summary>
        public int BuildableCount => items.Count(item => item.IsBuildable);

        public BlueprintDefinition Matched { get; private set; }

        /// <summary>A szerkezetre illő tervrajz, vagy null, ha egyik sem illik.</summary>
        public BlueprintDefinition FindMatch(Structure structure) =>
            items.Select(item => item.Definition).FirstOrDefault(definition => definition.Blueprint.Matches(structure));

        /// <param name="availableParts">A pályára vitt alkatrészek; amelyik rajzhoz hiányzik típus, az halvány.</param>
        public void Initialize(
            IReadOnlyList<BlueprintDefinition> blueprints, IReadOnlyList<PartDefinition> availableParts,
            PartVisualLibrary visuals)
        {
            Clear();
            foreach (BlueprintDefinition definition in blueprints)
            {
                Dictionary<GridCell, PartDefinition> parts = definition.GetParts();
                var diagram = new GameObject(definition.name).transform;
                diagram.SetParent(transform, false);
                created.Add(diagram.gameObject);
                diagram.localPosition = new Vector3(items.Count * spacing, 0f, 0f);
                diagram.localScale = Vector3.one * DiagramScale;
                foreach (KeyValuePair<GridCell, PartDefinition> placed in parts)
                {
                    visuals.Create(placed.Value.VisualId, diagram, new Vector3(placed.Key.X, placed.Key.Y, 0f));
                }

                int columns = parts.Keys.Max(cell => cell.X) + 1;
                int rows = parts.Keys.Max(cell => cell.Y) + 1;
                GameObject highlight = Instantiate(highlightTemplate, diagram);
                highlight.transform.localPosition = new Vector3((columns - 1) / 2f, (rows - 1) / 2f, 1f);
                highlight.transform.localScale = new Vector3(columns + HighlightMargin, rows + HighlightMargin, 1f);

                TextMesh label = Instantiate(labelTemplate, transform);
                label.transform.localPosition += new Vector3(items.Count * spacing, 0f, 0f);
                label.gameObject.SetActive(true);
                created.Add(label.gameObject);
                items.Add(new Item { Definition = definition, Label = label, Highlight = highlight });
            }

            SetAvailableParts(availableParts);
        }

        /// <summary>Frissíti, melyik rajz építhető meg a készletből.</summary>
        public void SetAvailableParts(IReadOnlyList<PartDefinition> availableParts)
        {
            foreach (Item item in items)
            {
                item.IsBuildable = item.Definition.CanBeBuiltFrom(availableParts);
            }

            RefreshTexts();
            Show(null);
        }

        private void Clear()
        {
            foreach (GameObject element in created)
            {
                Destroy(element);
            }

            created.Clear();
            items.Clear();
        }

        private void OnEnable() => Localization.Changed += RefreshTexts;
        private void OnDisable() => Localization.Changed -= RefreshTexts;

        private void RefreshTexts()
        {
            foreach (Item item in items)
            {
                item.Label.text = $"{item.Definition.DisplayName}\n" +
                    $"{LandingPreviewView.DescribeLevels(item.Definition.CreateStructure())}\n" +
                    (item.IsBuildable
                        ? item.Definition.DescribeBonus()
                        : Localization.Text("Missing part type", "Hiányzó típus"));
            }
        }

        public void Show(BlueprintDefinition matched)
        {
            Matched = matched;
            foreach (Item item in items)
            {
                bool isMatched = item.Definition == matched;
                item.Label.color = isMatched ? matchedColor : item.IsBuildable ? normalColor : unavailableColor;
                item.Highlight.SetActive(isMatched);
            }
        }
    }
}
