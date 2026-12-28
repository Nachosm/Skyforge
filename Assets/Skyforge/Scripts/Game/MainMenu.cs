using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A főmenü: pályaválasztás, beállítások, kilépés.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private MenuView menu;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private LevelList levels;

        private void Start() => ShowMain();

        private void ShowMain() => menu.Open("Főmenü", new List<MenuItem>
        {
            new MenuItem { Label = () => "Játék", Select = ShowLevels },
            new MenuItem { Label = () => SettingsPage.Title, Select = () => SettingsPage.Open(menu, sounds, ShowMain) },
            new MenuItem { Label = () => "Kilépés", Select = Application.Quit }
        });

        private void ShowLevels()
        {
            var items = new List<MenuItem>();
            for (int i = 0; i < levels.Levels.Count; i++)
            {
                int index = i;
                LevelDefinition level = levels.Levels[i];
                string mark = GameSession.IsCompleted(i) ? "  (kész)" : string.Empty;
                items.Add(new MenuItem
                {
                    Label = () => $"{index + 1}. {level.DisplayName}{mark}",
                    Detail = () => $"Nehézség: {Describe(level.Difficulty)}. {level.Plan.Waves.Count} hullám.\n{level.Description}",
                    Select = () => GameSession.StartLevel(index)
                });
            }

            items.Add(new MenuItem { Label = () => "Vissza", Select = ShowMain });
            menu.Open("Pályák", items, ShowMain);
        }

        private static string Describe(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => "könnyű",
            Difficulty.Medium => "közepes",
            Difficulty.Hard => "nehéz",
            _ => "nagyon nehéz"
        };
    }
}
