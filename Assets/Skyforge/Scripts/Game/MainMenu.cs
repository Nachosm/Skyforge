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

        private void ShowMain() => menu.Open(() => Localization.Text("Main menu", "Főmenü"), new List<MenuItem>
        {
            new MenuItem { Label = () => Localization.Text("Play", "Játék"), Select = ShowLevels },
            new MenuItem { Label = () => SettingsPage.Title, Select = () => SettingsPage.Open(menu, sounds, ShowMain) },
            new MenuItem { Label = () => Localization.Text("Quit", "Kilépés"), Select = Application.Quit }
        });

        private void ShowLevels()
        {
            var items = new List<MenuItem>();
            for (int i = 0; i < levels.Levels.Count; i++)
            {
                int index = i;
                LevelDefinition level = levels.Levels[i];
                bool isCompleted = GameSession.IsCompleted(i);
                items.Add(new MenuItem
                {
                    Label = () => $"{index + 1}. {level.DisplayName}" +
                        (isCompleted ? Localization.Text("  (done)", "  (kész)") : string.Empty),
                    Detail = () => Localization.Text(
                        $"Difficulty: {Describe(level.Difficulty)}. {level.Plan.Waves.Count} waves.\n",
                        $"Nehézség: {Describe(level.Difficulty)}. {level.Plan.Waves.Count} hullám.\n") + level.Description,
                    Select = () => GameSession.StartLevel(index)
                });
            }

            items.Add(new MenuItem { Label = () => Localization.Text("Back", "Vissza"), Select = ShowMain });
            menu.Open(() => Localization.Text("Levels", "Pályák"), items, ShowMain);
        }

        private static string Describe(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => Localization.Text("easy", "könnyű"),
            Difficulty.Medium => Localization.Text("medium", "közepes"),
            Difficulty.Hard => Localization.Text("hard", "nehéz"),
            _ => Localization.Text("very hard", "nagyon nehéz")
        };
    }
}
