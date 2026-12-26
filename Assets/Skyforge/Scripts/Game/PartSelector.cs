using System.Collections.Generic;

namespace Skyforge.Game
{
    /// <summary>A kiválasztott alkatrész; a sor végén a másik végére ugrik.</summary>
    public class PartSelector
    {
        private readonly IReadOnlyList<PartDefinition> parts;

        public PartSelector(IReadOnlyList<PartDefinition> parts) => this.parts = parts;

        /// <summary>A kiválasztott alkatrész helye a sorban, egyben az alatta lévő építőoszlop száma.</summary>
        public int Index { get; private set; }
        public PartDefinition Current => parts[Index];

        public void SelectNext() => Index = (Index + 1) % parts.Count;
        public void SelectPrevious() => Index = (Index + parts.Count - 1) % parts.Count;
    }
}
