using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A vizuális azonosítókhoz tartozó, egy mezőnyi méretű prefabok.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Part Visual Library", fileName = "PartVisualLibrary")]
    public class PartVisualLibrary : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public string visualId;
            public GameObject prefab;
        }

        [SerializeField] private Entry[] entries;

        public GameObject Create(string visualId, Transform parent, Vector3 localPosition)
        {
            foreach (Entry entry in entries)
            {
                if (entry.visualId == visualId)
                {
                    GameObject visual = Instantiate(entry.prefab, parent);
                    visual.transform.localPosition = localPosition;
                    return visual;
                }
            }

            throw new KeyNotFoundException($"Nincs prefab ehhez a vizuális azonosítóhoz: '{visualId}'.");
        }
    }
}
