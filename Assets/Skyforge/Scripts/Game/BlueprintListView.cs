using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A tervrajzok sora: kis ábra, név és bónusz. A teljesített rajz kiemelve.</summary>
    public class BlueprintListView : MonoBehaviour
    {
        private class Item
        {
            public BlueprintDefinition Definition;
            public TextMesh Label;
            public GameObject Highlight;
        }

        private const float DiagramScale = 0.5f;
        private const float HighlightMargin = 0.4f;

        [SerializeField] private float spacing = 3.3f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color matchedColor = Color.green;

        [Header("Kikapcsolt minták")]
        [SerializeField] private TextMesh labelTemplate;
        [SerializeField] private GameObject highlightTemplate;

        private readonly List<Item> items = new List<Item>();

        public BlueprintDefinition Matched { get; private set; }

        /// <summary>A szerkezetre illő tervrajz, vagy null, ha egyik sem illik.</summary>
        public BlueprintDefinition FindMatch(Structure structure) =>
            items.Select(item => item.Definition).FirstOrDefault(definition => definition.Blueprint.Matches(structure));

        public void Initialize(
            IReadOnlyList<BlueprintDefinition> blueprints, IReadOnlyList<PartDefinition> parts, PartVisualLibrary visuals)
        {
            foreach (BlueprintDefinition definition in blueprints)
            {
                Dictionary<GridCell, PartType> pattern = definition.GetPattern();
                var diagram = new GameObject(definition.DisplayName).transform;
                diagram.SetParent(transform, false);
                diagram.localPosition = new Vector3(items.Count * spacing, 0f, 0f);
                diagram.localScale = Vector3.one * DiagramScale;
                foreach (KeyValuePair<GridCell, PartType> placed in pattern)
                {
                    // A rajz csak a típust köti meg; a pálya első ilyen alkatrésze jelzi.
                    PartDefinition part = parts.First(candidate => candidate.Type == placed.Value);
                    visuals.Create(part.VisualId, diagram, new Vector3(placed.Key.X, placed.Key.Y, 0f));
                }

                int columns = pattern.Keys.Max(cell => cell.X) + 1;
                int rows = pattern.Keys.Max(cell => cell.Y) + 1;
                GameObject highlight = Instantiate(highlightTemplate, diagram);
                highlight.transform.localPosition = new Vector3((columns - 1) / 2f, (rows - 1) / 2f, 1f);
                highlight.transform.localScale = new Vector3(columns + HighlightMargin, rows + HighlightMargin, 1f);

                TextMesh label = Instantiate(labelTemplate, transform);
                label.transform.localPosition += new Vector3(items.Count * spacing, 0f, 0f);
                label.text = $"{definition.DisplayName}\n{definition.DescribeBonus()}";
                label.gameObject.SetActive(true);
                items.Add(new Item { Definition = definition, Label = label, Highlight = highlight });
            }

            Show(null);
        }

        public void Show(BlueprintDefinition matched)
        {
            Matched = matched;
            foreach (Item item in items)
            {
                bool isMatched = item.Definition == matched;
                item.Label.color = isMatched ? matchedColor : normalColor;
                item.Highlight.SetActive(isMatched);
            }
        }
    }
}
