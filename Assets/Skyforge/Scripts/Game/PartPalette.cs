using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az építőrács fölötti választósáv: oszloponként egy alkatrész, a kiválasztott alatt nyíllal.
    /// </summary>
    public class PartPalette : MonoBehaviour
    {
        private const float SlotDepth = -1f;

        [SerializeField] private PartSlotView slotPrefab;
        [SerializeField] private Transform selectionArrow;
        [SerializeField] private TextMesh selectedPartLabel;

        private readonly List<PartSlotView> slots = new List<PartSlotView>();

        public IReadOnlyList<PartSlotView> Slots => slots;

        public void Initialize(PartCatalog catalog, PartVisualLibrary visuals)
        {
            foreach (PartDefinition part in catalog.Parts)
            {
                PartSlotView slot = Instantiate(slotPrefab, transform);
                slot.transform.localPosition = new Vector3(slots.Count, 0f, SlotDepth);
                slot.Initialize(part, visuals);
                slots.Add(slot);
            }
        }

        public void Show(PartDefinition selected, IReadOnlyDictionary<PartDefinition, Cooldown> cooldowns, bool showArrow)
        {
            selectionArrow.gameObject.SetActive(showArrow);
            selectedPartLabel.text = selected.DisplayName;
            foreach (PartSlotView slot in slots)
            {
                slot.ShowCooldown(cooldowns[slot.Part]);
                if (slot.Part == selected)
                {
                    Vector3 position = selectionArrow.localPosition;
                    position.x = slot.transform.localPosition.x;
                    selectionArrow.localPosition = position;
                }
            }
        }
    }
}
