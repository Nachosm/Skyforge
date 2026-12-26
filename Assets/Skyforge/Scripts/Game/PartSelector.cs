using System.Collections.Generic;

namespace Skyforge.Game
{
    /// <summary>A kiválasztott alkatrész; a sor végén a másik végére ugrik.</summary>
    public class PartSelector
    {
        private readonly IReadOnlyList<PartDefinition> parts;
        private int index;

        public PartSelector(IReadOnlyList<PartDefinition> parts) => this.parts = parts;

        public PartDefinition Current => parts[index];

        public void SelectNext() => index = (index + 1) % parts.Count;
        public void SelectPrevious() => index = (index + parts.Count - 1) % parts.Count;
    }
}
