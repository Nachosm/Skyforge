using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A harctér rácsának oszlopvonalait a talajjal együtt mozgatja.</summary>
    [RequireComponent(typeof(GridView))]
    public class ScrollingGrid : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;

        private GridView grid;

        private void Awake() => grid = GetComponent<GridView>();
        private void Update() => grid.ScrollColumns(battle.TravelledDistance);
    }
}
