using System.Linq;
using Skyforge.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>Az anyahajó életereje és a játék vége; onnan újra lehet kezdeni.</summary>
    public class BattleStatusView : MonoBehaviour
    {
        private const int NewPartsLineLength = 28;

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

            if (!battle.HasNextLevel)
            {
                return Localization.Text(
                    "Victory!\nYou survived every level.\nR: replay     Esc: menu",
                    "Győzelem!\nMinden pályát kibírtál.\nR: újra     Esc: menü");
            }

            string title = battle.EndsChapter
                ? Localization.Text("Chapter complete!", "Fejezet teljesítve!")
                : Localization.Text("Level complete!", "Pálya teljesítve!");
            string next = battle.DescribeNextParts();
            string parts = next.Length > 0
                ? TextWrap.Wrap(Localization.Text("New parts: ", "Új eszközök: ") + next, NewPartsLineLength)
                : string.Empty;
            string keys = Localization.Text(
                "Enter: next level\nR: replay     Esc: menu", "Enter: következő pálya\nR: újra     Esc: menü");
            return string.Join("\n", new[] { title, parts, keys }.Where(line => line.Length > 0));
        }
    }
}
