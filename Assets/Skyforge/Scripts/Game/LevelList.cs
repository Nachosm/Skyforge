using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A játék pályái, sorrendben.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Level List", fileName = "LevelList")]
    public class LevelList : ScriptableObject
    {
        [SerializeField] private LevelDefinition[] levels;

        public IReadOnlyList<LevelDefinition> Levels => levels;
    }
}
