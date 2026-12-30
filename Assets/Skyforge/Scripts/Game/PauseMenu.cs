using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>Escape: a csata megáll, és megnyílik a menü. A játék végén a főmenübe lép.</summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private BattleRunner battle;
        [SerializeField] private MenuView menu;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private InputActionAsset controls;

        private InputAction pause;
        private int closedFrame = -1;

        public bool IsPaused => menu.IsOpen;

        private void Awake()
        {
            pause = controls.FindAction("Menu/Back", throwIfNotFound: true);
            pause.Enable();
            menu.Close();
        }

        private void Update()
        {
            // Ami bezárta a menüt, ugyanabban a képkockában ne nyissa ki újra.
            if (IsPaused || Time.frameCount == closedFrame || !pause.WasPressedThisFrame())
            {
                return;
            }

            if (battle.IsOver)
            {
                GameSession.OpenMenu();
                return;
            }

            Time.timeScale = 0f;
            ShowMain();
        }

        /// <summary>Az első prológusból még nem lehet a főmenübe lépni, csak a játékból kilépni.</summary>
        private bool IsMenuReachable => !battle.IsPrologue || GameSession.IsPrologueFinished;

        private void ShowMain() => menu.Open(() => Localization.Text("Paused", "Szünet"), new List<MenuItem>
        {
            new MenuItem { Label = () => Localization.Text("Resume", "Folytatás"), Select = Resume },
            new MenuItem { Label = () => SettingsPage.Title, Select = () => SettingsPage.Open(menu, sounds, ShowMain) },
            new MenuItem
            {
                Label = () => Localization.Text("Restart level", "Pálya újrakezdése"),
                Select = () => GameSession.StartLevel(GameSession.LevelIndex)
            },
            new MenuItem
            {
                Label = () => IsMenuReachable
                    ? Localization.Text("Quit to main menu", "Kilépés a főmenübe")
                    : Localization.Text("Quit game", "Kilépés a játékból"),
                Select = () =>
                {
                    if (IsMenuReachable)
                    {
                        GameSession.OpenMenu();
                    }
                    else
                    {
                        Application.Quit();
                    }
                }
            }
        }, Resume);

        private void Resume()
        {
            Time.timeScale = 1f;
            closedFrame = Time.frameCount;
            menu.Close();
        }
    }
}
