using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az építési helyek kicsinyített képe. A szerkesztett hely tartalma a nagy rácson van,
    /// a kerete itt kiemelve; a többi szerkezet kicsiben látszik.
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

        [SerializeField] private Panel[] panels;

        public int SlotCount => panels.Length;

        public void Show(IReadOnlyList<BuildSlot> slots, int activeIndex, Transform mainGrid)
        {
            for (int i = 0; i < panels.Length; i++)
            {
                bool isActive = i == activeIndex;
                panels[i].highlight.SetActive(isActive);
                slots[i].ShowOn(isActive ? mainGrid : panels[i].grid);
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
