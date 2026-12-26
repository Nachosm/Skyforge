using System.Collections.Generic;
using Skyforge.Core;

namespace Skyforge.Game
{
    /// <summary>A kiválasztott alkatrész. Típusonként megjegyzi az utoljára használt változatot.</summary>
    public class PartSelector
    {
        private readonly IReadOnlyList<PartDefinition> parts;
        private readonly Dictionary<PartType, int> lastIndexByType = new Dictionary<PartType, int>();
        private int currentIndex;

        public PartSelector(IReadOnlyList<PartDefinition> parts)
        {
            this.parts = parts;
            for (int i = 0; i < parts.Count; i++)
            {
                lastIndexByType.TryAdd(parts[i].Type, i);
            }
        }

        public PartDefinition Current => parts[currentIndex];

        public void SelectType(PartType type)
        {
            if (lastIndexByType.TryGetValue(type, out int index))
            {
                currentIndex = index;
            }
        }

        public void CycleVariant()
        {
            PartType type = Current.Type;
            do
            {
                currentIndex = (currentIndex + 1) % parts.Count;
            }
            while (parts[currentIndex].Type != type);

            lastIndexByType[type] = currentIndex;
        }
    }
}
