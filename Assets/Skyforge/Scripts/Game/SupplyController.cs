using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A hullámokkal érkező jutalmak: látvány, hang és a felszedés hatása.</summary>
    public class SupplyController : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public PickupType type;
            public GameObject prefab;
        }

        private const float SwingAngle = 8f;
        private const float SwingSpeed = 3f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private BuildController builder;
        [SerializeField] private CaptainView captain;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private TextMesh fastBuildLabel;
        [SerializeField] private Entry[] entries;

        private readonly Dictionary<Pickup, Transform> visuals = new Dictionary<Pickup, Transform>();

        public int VisibleCount => visuals.Count;

        private void Start() => battle.Simulation.PickupCollected += OnCollected;

        public Pickup Send(PickupType type, int row)
        {
            Pickup pickup = battle.Simulation.SendPickup(type, row);
            GameObject prefab = entries.First(entry => entry.type == type).prefab;
            visuals.Add(pickup, Instantiate(prefab, transform).transform);
            captain.AnnounceSupply();
            return pickup;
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

            fastBuildLabel.text = builder.FastBuildSeconds > 0f
                ? Localization.Text(
                    $"Fast build: {Mathf.CeilToInt(builder.FastBuildSeconds)} s",
                    $"Gyors gyártás: {Mathf.CeilToInt(builder.FastBuildSeconds)} mp")
                : string.Empty;
        }

        private void OnCollected(Pickup pickup)
        {
            if (pickup.Type == PickupType.FastBuild)
            {
                builder.StartFastBuild();
            }

            sounds.Play(Sound.Supply);
            captain.AnnounceCollected(pickup.Type);
        }
    }
}
