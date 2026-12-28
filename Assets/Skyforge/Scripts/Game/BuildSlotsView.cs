using System;
using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az építési helyek kicsinyített képe. A szerkesztett hely tartalma a nagy rácson van,
    /// a kerete itt kiemelve, és a tartalmának kicsinyített mása is itt látszik.
    /// </summary>
    public class BuildSlotsView : MonoBehaviour
    {
        [Serializable]
        private struct Panel
        {
            [Tooltip("Kicsinyített rács; helyi (x, y) koordinátája az (x, y) mező középpontja.")]
            public Transform grid;
            public GameObject highlight;
        }

        private const float PartDepth = -1f;

        [SerializeField] private Panel[] panels;
        [SerializeField] private PartVisualLibrary visuals;

        private readonly List<GameObject> miniature = new List<GameObject>();

        public int SlotCount => panels.Length;

        /// <summary>A szerkesztett hely kis képén látszó alkatrészek száma.</summary>
        public int MiniaturePartCount => miniature.Count;

        public void Show(IReadOnlyList<BuildSlot> slots, int activeIndex, Transform mainGrid)
        {
            for (int i = 0; i < panels.Length; i++)
            {
                bool isActive = i == activeIndex;
                panels[i].highlight.SetActive(isActive);
                slots[i].ShowOn(isActive ? mainGrid : panels[i].grid);
            }
        }

        /// <summary>Újrarajzolja a szerkesztett hely kicsinyített képét.</summary>
        public void ShowMiniature(int activeIndex, IReadOnlyDictionary<GridCell, PartDefinition> parts)
        {
            foreach (GameObject part in miniature)
            {
                Destroy(part);
            }

            miniature.Clear();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in parts)
            {
                var position = new Vector3(placed.Key.X, placed.Key.Y, PartDepth);
                miniature.Add(visuals.Create(placed.Value.VisualId, panels[activeIndex].grid, position));
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
