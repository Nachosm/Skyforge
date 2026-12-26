using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Az összes választható alkatrész sávja, a kiválasztott kiemelésével.</summary>
    public class PartPalette : MonoBehaviour
    {
        [SerializeField] private PartSlotView slotPrefab;
        [SerializeField] private float spacing = 3.5f;

        private readonly List<PartSlotView> slots = new List<PartSlotView>();

        public IReadOnlyList<PartSlotView> Slots => slots;

        public void Initialize(PartCatalog catalog, PartVisualLibrary visuals)
        {
            foreach (PartDefinition part in catalog.Parts)
            {
                PartSlotView slot = Instantiate(slotPrefab, transform);
                slot.transform.localPosition = new Vector3(slots.Count * spacing, 0f, 0f);
                slot.Initialize(part, visuals);
                slots.Add(slot);
            }
        }

        public void ShowSelection(PartDefinition selected)
        {
            foreach (PartSlotView slot in slots)
            {
                slot.SetSelected(slot.Part == selected);
            }
        }
    }
}
