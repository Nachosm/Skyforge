using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Pályaválasztó: vízszintesen egymás után a pályák képei, alattuk a leírás és az útvonal,
    /// amelyen minden pálya egy bolygó vagy örvény.
    /// </summary>
    public class LevelPage : MapPage
    {
        private class Stop
        {
            public Renderer Picture;
            public Transform Card;
            public Renderer Node;
            public GameObject DoneMark;
        }

        private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        // Hangolandó értékek.
        private const float ScrollSpeed = 9f;
        private const float SideScale = 0.6f;
        private const float SideBrightness = 0.45f;
        private const float LockedBrightness = 0.18f;
        private const float SelectedNodeSize = 1.35f;
        private const int DescriptionLength = 54;
        private const int EnemiesLength = 62;

        [SerializeField] private PartCollection partCollection;

        [Header("Képek")]
        [Tooltip("Kikapcsolt minta a középső kép helyén; a gyereke a kép.")]
        [SerializeField] private Transform cardTemplate;
        [SerializeField] private float cardSpacing = 13.4f;

        [Header("Útvonal")]
        [Tooltip("Kikapcsolt minta az első állomás helyén.")]
        [SerializeField] private Renderer nodeTemplate;
        [SerializeField] private GameObject doneTemplate;
        [SerializeField] private float nodeSpacing = 3.6f;

        [Tooltip("A teljes út és a megtett szakasz; a helyi x tengely mentén nyúlnak.")]
        [SerializeField] private Transform route;
        [SerializeField] private Transform travelledRoute;

        [Tooltip("Az útvonalon a kiválasztott pálya fölött áll.")]
        [SerializeField] private Transform marker;

        [Header("Feliratok")]
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private TextMesh nameLabel;
        [SerializeField] private TextMesh stateLabel;
        [SerializeField] private TextMesh descriptionLabel;
        [SerializeField] private TextMesh enemiesLabel;
        [SerializeField] private TextMesh startLabel;

        [Tooltip("A pályán megnyíló eszközök.")]
        [SerializeField] private TextMesh newsLabel;
        [SerializeField] private Color readyColor = Color.green;
        [SerializeField] private Color lockedColor = Color.red;

        private readonly List<Stop> stops = new List<Stop>();
        private MaterialPropertyBlock pictureBlock;
        private LevelList levels;
        private Action<int> enter;
        private int chapterIndex;
        private int firstLevel;
        private float scroll;

        public string LevelName => nameLabel.text;
        public string State => stateLabel.text;

        /// <summary>A pálya állomásának helye az útvonalon.</summary>
        public Vector3 PositionOf(int index) => stops[index].Node.transform.position;

        /// <summary>A kiválasztott pálya sorszáma a teljes játékban.</summary>
        public int SelectedLevel => firstLevel + SelectedIndex;

        protected override int ItemCount => stops.Count;
        protected override bool SelectsOnHover => false;

        public void Open(LevelList levelList, int selectedLevel, Action<int> onEnter, Action onBack)
        {
            levels = levelList;
            chapterIndex = levels.ChapterOf(selectedLevel);
            firstLevel = levels.FirstLevelOf(chapterIndex);
            enter = onEnter;
            Open(selectedLevel - firstLevel, onBack);
            CreateStops();
            scroll = SelectedIndex;
            Refresh();
        }

        protected override bool IsAvailable(int index) => GameSession.IsUnlocked(firstLevel + index);
        protected override void Enter(int index) => enter(firstLevel + index);

        protected override int FindItem(Vector2 position)
        {
            int node = stops.FindIndex(stop => Contains(stop.Node.bounds, position));
            if (node >= 0)
            {
                return node;
            }

            // A középső kép takarja a mellette lévőket.
            return Contains(stops[SelectedIndex].Picture.bounds, position)
                ? SelectedIndex
                : stops.FindIndex(stop => Contains(stop.Picture.bounds, position));
        }

        private void CreateStops()
        {
            foreach (Stop stop in stops)
            {
                Destroy(stop.Card.gameObject);
                Destroy(stop.Node.gameObject);
                Destroy(stop.DoneMark);
            }

            stops.Clear();
            IReadOnlyList<LevelDefinition> chapterLevels = levels.Chapters[chapterIndex].Levels;
            for (int i = 0; i < chapterLevels.Count; i++)
            {
                Transform card = Instantiate(cardTemplate, cardTemplate.parent);
                card.gameObject.SetActive(true);
                Renderer node = Instantiate(nodeTemplate, nodeTemplate.transform.parent);
                node.transform.localPosition += Vector3.right * (i * nodeSpacing);
                node.sharedMaterial = chapterLevels[i].MapIcon;
                node.gameObject.SetActive(true);
                GameObject mark = Instantiate(doneTemplate, doneTemplate.transform.parent);
                mark.transform.localPosition += Vector3.right * (i * nodeSpacing);
                stops.Add(new Stop
                {
                    Card = card,
                    Picture = card.Find("Picture").GetComponent<Renderer>(),
                    Node = node,
                    DoneMark = mark
                });
            }

            SetLength(route, chapterLevels.Count - 1);
            int reached = Enumerable.Range(0, chapterLevels.Count).Last(i => i == 0 || IsAvailable(i));
            SetLength(travelledRoute, reached);
        }

        private void SetLength(Transform line, int steps)
        {
            Vector3 scale = line.localScale;
            scale.x = Mathf.Max(0.001f, steps * nodeSpacing);
            line.localScale = scale;
            Vector3 position = line.localPosition;
            position.x = nodeTemplate.transform.localPosition.x + scale.x / 2f;
            line.localPosition = position;
        }

        protected override void Refresh()
        {
            scroll = Mathf.Lerp(scroll, SelectedIndex, 1f - Mathf.Exp(-ScrollSpeed * Time.deltaTime));
            for (int i = 0; i < stops.Count; i++)
            {
                PlaceCard(i);
                Stop stop = stops[i];
                stop.Node.transform.localScale = nodeTemplate.transform.localScale * (i == SelectedIndex ? SelectedNodeSize : 1f);
                stop.DoneMark.SetActive(GameSession.IsCompleted(firstLevel + i));
                ShowIcon(stop.Node, IsAvailable(i));
            }

            Vector3 markerPosition = marker.localPosition;
            markerPosition.x = nodeTemplate.transform.localPosition.x + scroll * nodeSpacing;
            marker.localPosition = markerPosition;
            ShowTexts();
        }

        private void PlaceCard(int index)
        {
            Stop stop = stops[index];
            float offset = index - scroll;
            float distance = Mathf.Clamp01(Mathf.Abs(offset));
            stop.Card.localPosition = cardTemplate.localPosition + new Vector3(offset * cardSpacing, 0f, distance * 2f);
            stop.Card.localScale = Vector3.one * Mathf.Lerp(1f, SideScale, distance);
            stop.Card.gameObject.SetActive(Mathf.Abs(offset) < 2f);

            float brightness = Mathf.Lerp(1f, SideBrightness, distance);
            pictureBlock ??= new MaterialPropertyBlock();
            pictureBlock.SetTexture(BaseMap, levels.Levels[firstLevel + index].Picture);
            pictureBlock.SetColor(BaseColor, Color.white * (IsAvailable(index) ? brightness : LockedBrightness));
            stop.Picture.SetPropertyBlock(pictureBlock);
        }

        private void ShowTexts()
        {
            LevelDefinition level = levels.Chapters[chapterIndex].Levels[SelectedIndex];
            bool isAvailable = IsAvailable(SelectedIndex);
            titleLabel.text = $"{chapterIndex + 1}. {levels.Chapters[chapterIndex].DisplayName}";
            nameLabel.text = $"{SelectedLevel + 1}. {level.DisplayName}";
            stateLabel.text = DescribeState(isAvailable);
            stateLabel.color = isAvailable ? readyColor : lockedColor;
            descriptionLabel.text = TextWrap.Wrap(level.Description.Replace('\n', ' ') + DescribeHazards(level), DescriptionLength);
            enemiesLabel.text = TextWrap.Wrap(DescribeEnemies(level), EnemiesLength);
            newsLabel.text = partCollection.DescribeNew(SelectedLevel, level);
            startLabel.text = isAvailable
                ? Localization.Text("Enter: choose parts", "Enter: eszközválasztás")
                : string.Empty;
        }

        private string DescribeState(bool isAvailable)
        {
            if (!isAvailable)
            {
                return Localization.Text($"Locked: finish level {SelectedLevel} first", $"Zárolva: előbb teljesítsd a(z) {SelectedLevel}. pályát");
            }

            LevelDefinition level = levels.Chapters[chapterIndex].Levels[SelectedIndex];
            string state = Localization.Text(
                $"Difficulty: {Describe(level.Difficulty)}   Waves: {level.Plan.Waves.Count}",
                $"Nehézség: {Describe(level.Difficulty)}   Hullámok: {level.Plan.Waves.Count}");
            return GameSession.IsCompleted(SelectedLevel) ? state + Localization.Text("   Done", "   Kész") : state;
        }

        private static string DescribeEnemies(LevelDefinition level) =>
            Localization.Text("Enemies: ", "Ellenfelek: ") + string.Join(", ", level.Plan.Waves
                .SelectMany(wave => wave.Enemies).Select(order => order.Design.DisplayName).Distinct());

        /// <summary>A pálya különleges veszélyei külön sorban; üres, ha nincs ilyen.</summary>
        private static string DescribeHazards(LevelDefinition level)
        {
            var hazards = new List<string>();
            bool isMagic = level.Toolkit == Toolkit.Magic;
            bool isCity = level.Scenery == Scenery.City;
            if (!level.HasGround) hazards.Add(Localization.Text("no ground", "nincs talaj"));
            if (level.HasShots) hazards.Add(level.RiftColumns.Count > 0
                ? Localization.Text("shots from rifts", "lövések hasadékokból")
                : isMagic || isCity
                    ? Localization.Text("enemy missiles", "ellenséges lövedékek")
                    : Localization.Text("ion cannon", "ionágyú"));
            if (level.HasLaserGates) hazards.Add(isMagic
                ? Localization.Text("lightning", "villámok")
                : Localization.Text("laser gates", "lézerkapuk"));
            if (level.HasSleepSpells) hazards.Add(isCity
                ? Localization.Text("electromagnetic pulses", "elektromágneses impulzusok")
                : Localization.Text("sleeping spells", "altató bűbájok"));
            if (level.GravityPull > 0) hazards.Add(level.HasGround
                ? Localization.Text("magnetic floor", "mágneses padló")
                : Localization.Text("gravity waves", "gravitációs hullámok"));
            if (level.GravityPull < 0) hazards.Add(Localization.Text("updraft", "feláramlás"));

            return hazards.Count == 0
                ? string.Empty
                : "\n" + Localization.Text("Hazards: ", "Veszélyek: ") + string.Join(", ", hazards);
        }

        private static string Describe(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => Localization.Text("easy", "könnyű"),
            Difficulty.Medium => Localization.Text("medium", "közepes"),
            Difficulty.Hard => Localization.Text("hard", "nehéz"),
            Difficulty.VeryHard => Localization.Text("very hard", "nagyon nehéz"),
            _ => Localization.Text("extreme", "extrém")
        };
    }
}
