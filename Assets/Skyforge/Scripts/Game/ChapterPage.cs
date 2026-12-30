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

        // A választó első eleme a prológus, utána jönnek a fejezetek.
        private const int PrologueItem = 0;
        private const int FirstChapterItem = 1;

        [Tooltip("Elöl a prológus, utána fejezetenként egy.")]
        [SerializeField] private Slot[] slots;
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private Color selectedColor = Color.green;
        [SerializeField] private Color normalColor = Color.white;

        private LevelList levels;
        private Action<int> enter;
        private Action enterPrologue;
        private float[] sizes;
        private Vector3[] baseScales;

        public Vector3 PositionOf(int chapter) => slots[chapter + FirstChapterItem].icon.transform.position;
        public Vector3 ProloguePosition => slots[PrologueItem].icon.transform.position;
        public bool IsPrologueSelected => SelectedIndex == PrologueItem;

        /// <summary>A kiválasztott fejezet sorszáma; a prológusnál −1.</summary>
        public int SelectedChapter => SelectedIndex - FirstChapterItem;

        protected override int ItemCount => levels.Chapters.Count + FirstChapterItem;
        protected override bool SelectsOnHover => true;

        private void Awake()
        {
            baseScales = slots.Select(slot => slot.icon.transform.localScale).ToArray();
            sizes = Enumerable.Repeat(OtherSize, slots.Length).ToArray();
        }

        public void Open(LevelList levelList, int selectedChapter, Action<int> onEnter, Action onPrologue, Action onBack)
        {
            Open(selectedChapter + FirstChapterItem, onBack);
            levels = levelList;
            enter = onEnter;
            enterPrologue = onPrologue;
            for (int i = FirstChapterItem; i < slots.Length; i++)
            {
                slots[i].icon.sharedMaterial = levels.Chapters[i - FirstChapterItem].MapIcon;
            }

            Refresh();
        }

        protected override bool IsAvailable(int index) =>
            index == PrologueItem || GameSession.IsUnlocked(levels.FirstLevelOf(index - FirstChapterItem));

        protected override void Enter(int index)
        {
            if (index == PrologueItem)
            {
                enterPrologue();
            }
            else
            {
                enter(index - FirstChapterItem);
            }
        }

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
                slots[i].nameLabel.color = isSelected ? selectedColor : normalColor;
                Describe(slots[i], i);
            }
        }

        private void Describe(Slot slot, int item)
        {
            if (item == PrologueItem)
            {
                slot.nameLabel.text = Localization.Text("Prologue", "Prológus");
                slot.detailLabel.text = Localization.Text("Story and training", "Történet és gyakorlás");
                return;
            }

            int chapter = item - FirstChapterItem;
            slot.nameLabel.text = $"{chapter + 1}. {levels.Chapters[chapter].DisplayName}";
            slot.detailLabel.text = $"{TextWrap.Wrap(DescribeProgress(chapter), DetailLength)}\n" +
                TextWrap.Wrap(levels.Chapters[chapter].Description.Replace('\n', ' '), DetailLength);
        }

        private string DescribeProgress(int chapter)
        {
            if (!IsAvailable(chapter + FirstChapterItem))
            {
                return Localization.Text("Locked: finish the previous chapter first.", "Zárolva: előbb teljesítsd az előző fejezetet.");
            }

            IEnumerable<int> indices = Enumerable.Range(levels.FirstLevelOf(chapter), levels.Chapters[chapter].Levels.Count);
            string progress = $"{indices.Count(GameSession.IsCompleted)} / {indices.Count()}";
            return Localization.Text($"Finished levels: {progress}", $"Teljesített pályák: {progress}");
        }
    }
}
