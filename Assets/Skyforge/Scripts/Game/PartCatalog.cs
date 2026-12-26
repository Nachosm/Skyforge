using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A játékban választható alkatrészek, a megjelenítés sorrendjében.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Part Catalog", fileName = "PartCatalog")]
    public class PartCatalog : ScriptableObject
    {
        [SerializeField] private PartDefinition[] parts;

        public IReadOnlyList<PartDefinition> Parts => parts;
    }
}
