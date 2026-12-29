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
            healthLabel.text = Localization.Text("Hull", "Anyahajó") +
                $": {Mathf.CeilToInt(health)} / {Mothership.MaxHealth:0}";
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
                GameSession.OpenLoadout(GameSession.LevelIndex + 1);
            }
        }

        private string DescribeEnd()
        {
            if (!battle.IsWon)
            {
                return Localization.Text(
                    "The mothership is lost!\nR: retry     Esc: menu",
                    "Az anyahajó elpusztult!\nR: újra     Esc: menü");
            }

            if (battle.EndsChapter)
            {
                return Localization.Text(
                    "Chapter complete!\nNew parts are waiting for you.\nEnter: next chapter\nR: replay     Esc: menu",
                    "Fejezet teljesítve!\nÚj eszközök várnak rád.\nEnter: következő fejezet\nR: újra     Esc: menü");
            }

            return battle.HasNextLevel
                ? Localization.Text(
                    "Level complete!\nEnter: next level\nR: replay     Esc: menu",
                    "Pálya teljesítve!\nEnter: következő pálya\nR: újra     Esc: menü")
                : Localization.Text(
                    "Victory!\nYou survived every level.\nR: replay     Esc: menu",
                    "Győzelem!\nMinden pályát kibírtál.\nR: újra     Esc: menü");
        }
    }
}
