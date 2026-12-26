using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

        private void Awake() => restart = controls.FindAction("Build/Restart", throwIfNotFound: true);

        private void Update()
        {
            float health = battle.Simulation.Mothership.Health;
            healthLabel.text = $"Anyahajó: {Mathf.CeilToInt(health)} / {Mothership.MaxHealth:0}";
            endMessage.gameObject.SetActive(battle.IsOver);
            endMessage.color = battle.IsWon ? victoryColor : defeatColor;
            endMessage.text = battle.IsWon
                ? "Győzelem!\nMinden hullámot kibírtatok.\nR: új játék"
                : "Az anyahajó elpusztult!\nR: újrakezdés";

            if (battle.IsOver && restart.WasPressedThisFrame())
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
