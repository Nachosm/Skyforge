using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A hullámokkal érkező és az ellenfelekből kiszabaduló jutalmak: látvány, hang és a felszedés hatása.</summary>
    public class SupplyController : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public Cargo cargo;
            public GameObject prefab;
        }

        private const float SwingAngle = 8f;
        private const float SwingSpeed = 3f;
        private const float AttachedCrateSize = 0.6f;
        private const float AttachedCrateDepth = -0.8f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private BuildController builder;
        [SerializeField] private CaptainView captain;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private Entry[] entries;

        private readonly Dictionary<Pickup, Transform> visuals = new Dictionary<Pickup, Transform>();

        public int VisibleCount => visuals.Count;

        private void Awake()
        {
            battle.Simulation.PickupSent += ShowPickup;
            battle.Simulation.PickupCollected += OnCollected;
        }

        public Pickup Send(PickupType type, int row) => battle.Simulation.SendPickup(type, row);

        /// <summary>A csomag ládája az őt szállító alkatrészen.</summary>
        public void AttachCrate(Cargo cargo, Transform part)
        {
            Transform crate = CreateCrate(cargo, part);
            crate.localPosition = new Vector3(0f, 0f, AttachedCrateDepth);
            crate.localScale = Vector3.one * AttachedCrateSize;
        }

        private Transform CreateCrate(Cargo cargo, Transform parent) =>
            Instantiate(entries.First(entry => entry.cargo == cargo).prefab, parent).transform;

        private void ShowPickup(Pickup pickup)
        {
            Transform visual = CreateCrate((Cargo)pickup.Type, transform);
            visual.position = new Vector3(pickup.X, pickup.Height, 0f);
            visuals.Add(pickup, visual);
            captain.AnnounceSupply();
        }

        private void Update()
        {
            foreach (Pickup pickup in visuals.Keys.Except(battle.Simulation.Pickups).ToList())
            {
                Destroy(visuals[pickup].gameObject);
                visuals.Remove(pickup);
            }

            foreach (KeyValuePair<Pickup, Transform> visual in visuals)
            {
                // Az időlépések között előreszámolva, hogy lassú tempónál se akadozzon.
                float x = visual.Key.X - Pickup.Speed * battle.UnsimulatedBattleTime;
                visual.Value.SetPositionAndRotation(
                    new Vector3(x, visual.Key.Height, 0f),
                    Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * SwingSpeed) * SwingAngle));
            }
        }

        private void OnCollected(Pickup pickup)
        {
            builder.Apply((Cargo)pickup.Type);
            sounds.Play(Sound.Supply);
            captain.AnnounceCollected(pickup.Type);
        }
    }
}
