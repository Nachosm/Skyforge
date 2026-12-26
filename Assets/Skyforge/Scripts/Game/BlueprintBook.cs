using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A játék összes tervrajza, a megjelenítés sorrendjében.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Blueprint Book", fileName = "BlueprintBook")]
    public class BlueprintBook : ScriptableObject
    {
        private const int MaxShown = 4;

        [SerializeField] private BlueprintDefinition[] blueprints;

        public IReadOnlyList<BlueprintDefinition> Blueprints => blueprints;

        /// <summary>
        /// Az adott alkatrészekből megépíthető tervrajzok, legfeljebb annyi, amennyi kifér.
        /// </summary>
        public IReadOnlyList<BlueprintDefinition> BuildableFrom(IReadOnlyList<PartDefinition> parts) => blueprints
            .Where(definition => definition.GetPattern().Values.All(type => parts.Any(part => part.Type == type)))
            .Take(MaxShown)
            .ToList();
    }
}
