using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A nagyváros gyorsforgalmi sávja: mutatja, hol halad, és szól a harctérnek.</summary>
    public class TrafficController : MonoBehaviour
    {
        // Hangolandó: ennyi sort tesz meg másodpercenként, amikor magasságot vált.
        private const float SlideSpeed = 4f;

        [SerializeField] private BattleRunner battle;

        [Tooltip("A harctér szélességű, két sor magas forgalom.")]
        [SerializeField] private Transform laneView;

        private TrafficLane lane;

        private void Start()
        {
            enabled = battle.Level.HasFastLane;
            laneView.gameObject.SetActive(enabled);
            if (enabled)
            {
                lane = battle.Level.CreateFastLane();
                laneView.position = PositionOf(lane.LowestRow);
            }
        }

        private void Update()
        {
            if (battle.IsOver)
            {
                return;
            }

            lane.Tick(Time.deltaTime * battle.Pace);
            battle.Simulation.FastLaneRow = lane.LowestRow;
            laneView.position = Vector3.MoveTowards(
                laneView.position, PositionOf(lane.LowestRow), SlideSpeed * Time.deltaTime);
        }

        private Vector3 PositionOf(int lowestRow) => new Vector3(
            laneView.position.x, lowestRow + (TrafficLane.Height - 1) / 2f, laneView.position.z);
    }
}
