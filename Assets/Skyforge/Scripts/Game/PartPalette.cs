using System;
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
        /// <param name="older">Az előző változat; ha van, a javult értékek mellett a különbség is látszik.</param>
        public static string DescribeStats(PartStats stats, PartStats? older = null)
        {
            string Value(float now, Func<PartStats, float> before)
            {
                float gain = older is PartStats previous ? now - before(previous) : 0f;
                return Mathf.Abs(gain) >= 0.5f ? $"{now:0} ({gain:+0;-0})" : $"{now:0}";
            }

            string weight = $"{stats.Weight:0}";
            string speed = Value(stats.Speed, previous => previous.Speed);
            string attack = Value(stats.Attack, previous => previous.Attack);
            string durability = Value(stats.Durability, previous => previous.Durability);
            string capacity = Value(stats.LoadCapacity, previous => previous.LoadCapacity);
            return Localization.Text(
                $"Weight {weight}   Speed {speed}   Attack {attack}\nDurability {durability}   Capacity {capacity}",
                $"Súly {weight}   Sebesség {speed}   Támadás {attack}\nTartósság {durability}   Teherbírás {capacity}") +
                DescribeTrait(stats.Trait);
        }

        private static string DescribeTrait(PartTrait trait) => trait switch
        {
            PartTrait.Mirror => Localization.Text("\nStops lasers and lightning", "\nVéd lézertől és villámtól"),
            PartTrait.Stabilizer => Localization.Text("\nIgnores gravity and magnets", "\nNem hat rá gravitáció, mágnes"),
            PartTrait.Awake => Localization.Text("\nImmune to sleeping spells", "\nNem hat rá az altató bűbáj"),
            _ => string.Empty
        };
    }
}
