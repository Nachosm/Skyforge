using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Fejezetválasztó: minden fejezet egy kattintható bolygó vagy örvény az űrben.</summary>
    public class ChapterPage : MapPage
    {
        [Serializable]
        private struct Slot
        {
            public Renderer icon;
            public TextMesh nameLabel;
            public TextMesh detailLabel;
        }

        // Hangolandó értékek.
        private const float SelectedSize = 1.12f;
        private const float OtherSize = 0.86f;
        private const float GrowthPerSecond = 1.6f;
        private const int DetailLength = 25;

        [Tooltip("Fejezetenként egy.")]
        [SerializeField] private Slot[] slots;
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private Color selectedColor = Color.green;
        [SerializeField] private Color normalColor = Color.white;

        private LevelList levels;
        private Action<int> enter;
        private float[] sizes;
        private Vector3[] baseScales;

        public Vector3 PositionOf(int index) => slots[index].icon.transform.position;

        protected override int ItemCount => levels.Chapters.Count;
        protected override bool SelectsOnHover => true;

        private void Awake()
        {
            baseScales = slots.Select(slot => slot.icon.transform.localScale).ToArray();
            sizes = Enumerable.Repeat(OtherSize, slots.Length).ToArray();
        }

        public void Open(LevelList levelList, int selectedChapter, Action<int> onEnter, Action onBack)
        {
            Open(selectedChapter, onBack);
            levels = levelList;
            enter = onEnter;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].icon.sharedMaterial = levels.Chapters[i].MapIcon;
            }

            Refresh();
        }

        protected override bool IsAvailable(int index) => GameSession.IsUnlocked(levels.FirstLevelOf(index));
        protected override void Enter(int index) => enter(index);
        protected override int FindItem(Vector2 position) =>
            Array.FindIndex(slots, slot => Contains(slot.icon.bounds, position));

        protected override void Refresh()
        {
            titleLabel.text = Localization.Text("Choose a chapter", "Válassz fejezetet");
            for (int i = 0; i < slots.Length; i++)
            {
                bool isSelected = i == SelectedIndex;
                sizes[i] = Mathf.MoveTowards(sizes[i], isSelected ? SelectedSize : OtherSize, GrowthPerSecond * Time.deltaTime);
                slots[i].icon.transform.localScale = baseScales[i] * sizes[i];
                ShowIcon(slots[i].icon, IsAvailable(i));
                slots[i].nameLabel.text = $"{i + 1}. {levels.Chapters[i].DisplayName}";
                slots[i].nameLabel.color = isSelected ? selectedColor : normalColor;
                slots[i].detailLabel.text = $"{TextWrap.Wrap(DescribeProgress(i), DetailLength)}\n" +
                    TextWrap.Wrap(levels.Chapters[i].Description.Replace('\n', ' '), DetailLength);
            }
        }

        private string DescribeProgress(int chapter)
        {
            if (!IsAvailable(chapter))
            {
                return Localization.Text("Locked: finish the previous chapter first.", "Zárolva: előbb teljesítsd az előző fejezetet.");
            }

            IEnumerable<int> indices = Enumerable.Range(levels.FirstLevelOf(chapter), levels.Chapters[chapter].Levels.Count);
            string progress = $"{indices.Count(GameSession.IsCompleted)} / {indices.Count()}";
            return Localization.Text($"Finished levels: {progress}", $"Teljesített pályák: {progress}");
        }
    }
}
