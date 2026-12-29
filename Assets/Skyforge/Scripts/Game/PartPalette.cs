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
        [SerializeField] private TextMesh statsLabel;

        private readonly List<PartSlotView> slots = new List<PartSlotView>();

        public IReadOnlyList<PartSlotView> Slots => slots;

        public void Initialize(IReadOnlyList<PartDefinition> parts, PartVisualLibrary visuals)
        {
            foreach (PartDefinition part in parts)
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
            statsLabel.text = DescribeStats(selected.Stats);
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

        /// <summary>Az alkatrész értékei két sorban, a képessége egy harmadikban.</summary>
        public static string DescribeStats(PartStats stats) => Localization.Text(
            $"Weight {stats.Weight:0}   Speed {stats.Speed:0}   Attack {stats.Attack:0}\n" +
            $"Durability {stats.Durability:0}   Capacity {stats.LoadCapacity:0}",
            $"Súly {stats.Weight:0}   Sebesség {stats.Speed:0}   Támadás {stats.Attack:0}\n" +
            $"Tartósság {stats.Durability:0}   Teherbírás {stats.LoadCapacity:0}") + DescribeTrait(stats.Trait);

        private static string DescribeTrait(PartTrait trait) => trait switch
        {
            PartTrait.Mirror => Localization.Text("\nLaser-proof, neighbours too", "\nLézerálló, a szomszédai is"),
            PartTrait.Stabilizer => Localization.Text("\nIgnores gravity and magnets", "\nNem hat rá gravitáció, mágnes"),
            _ => string.Empty
        };
    }
}
