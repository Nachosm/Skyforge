using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A játék összes alkatrésze, az eszközválasztó sorrendjében.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Part Collection", fileName = "PartCollection")]
    public class PartCollection : ScriptableObject
    {
        [SerializeField] private PartDefinition[] parts;

        public IReadOnlyList<PartDefinition> Parts => parts;

        /// <summary>A pályára mentett készlet, vagy az ajánlott, ha nincs érvényes mentés.</summary>
        public IReadOnlyList<PartDefinition> GetLoadout(int levelIndex, LevelDefinition level)
        {
            List<PartDefinition> chosen = GameSession.GetLoadout(levelIndex)
                .Select(id => parts.FirstOrDefault(part => part.VisualId == id))
                .Where(part => part != null && level.Allows(part))
                .Distinct()
                .ToList();
            return Loadout.IsUsable(chosen) ? chosen : level.Parts;
        }
    }
}
