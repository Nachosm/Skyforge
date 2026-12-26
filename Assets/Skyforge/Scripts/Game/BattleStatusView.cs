using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>Az anyahajó életereje és a játék vége; onnan újra lehet kezdeni.</summary>
    public class BattleStatusView : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;
        [SerializeField] private InputActionAsset controls;
        [SerializeField] private TextMesh healthLabel;
        [SerializeField] private TextMesh endMessage;
        [SerializeField] private Color victoryColor = Color.green;
        [SerializeField] private Color defeatColor = Color.red;

        private InputAction restart;
        private InputAction next;
        private bool hasSavedVictory;

        private void Awake()
        {
            restart = controls.FindAction("Build/Restart", throwIfNotFound: true);
            next = controls.FindAction("Menu/Select", throwIfNotFound: true);
            next.Enable();
        }

        private void Update()
        {
            float health = battle.Simulation.Mothership.Health;
            healthLabel.text = $"Anyahajó: {Mathf.CeilToInt(health)} / {Mothership.MaxHealth:0}";
            endMessage.gameObject.SetActive(battle.IsOver);
            endMessage.color = battle.IsWon ? victoryColor : defeatColor;
            endMessage.text = DescribeEnd();
            if (!battle.IsOver)
            {
                return;
            }

            if (battle.IsWon && !hasSavedVictory)
            {
                hasSavedVictory = true;
                GameSession.SetCompleted(GameSession.LevelIndex, true);
            }

            if (restart.WasPressedThisFrame())
            {
                GameSession.StartLevel(GameSession.LevelIndex);
            }
            else if (battle.IsWon && battle.HasNextLevel && next.WasPressedThisFrame())
            {
                GameSession.StartLevel(GameSession.LevelIndex + 1);
            }
        }

        private string DescribeEnd()
        {
            if (!battle.IsWon)
            {
                return "Az anyahajó elpusztult!\nR: újra     Esc: menü";
            }

            return battle.HasNextLevel
                ? "Pálya teljesítve!\nEnter: következő pálya\nR: újra     Esc: menü"
                : "Győzelem!\nMinden pályát kibírtál.\nR: újra     Esc: menü";
        }
    }
}
