using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A játékban elérhető tervrajzok, a megjelenítés sorrendjében.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Blueprint Book", fileName = "BlueprintBook")]
    public class BlueprintBook : ScriptableObject
    {
        [SerializeField] private BlueprintDefinition[] blueprints;

        public IReadOnlyList<BlueprintDefinition> Blueprints => blueprints;

        /// <summary>A szerkezetre illő tervrajz, vagy null, ha egyik sem illik.</summary>
        public BlueprintDefinition FindMatch(Structure structure)
        {
            foreach (BlueprintDefinition definition in blueprints)
            {
                if (definition.Blueprint.Matches(structure))
                {
                    return definition;
                }
            }

            return null;
        }
    }
}
