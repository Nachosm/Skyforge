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
        [SerializeField] private LoadoutPage loadoutPage;

        private void Start()
        {
            loadoutPage.Close();
            if (GameSession.TakePendingLoadout() is int levelIndex)
            {
                ShowLoadout(levelIndex);
            }
            else
            {
                ShowMain();
            }
        }

        private void ShowLoadout(int levelIndex)
        {
            menu.Close();
            loadoutPage.Open(levelIndex, levels.Levels[levelIndex], () => ShowLevels(levelIndex));
        }

        private void ShowMain() => menu.Open(() => Localization.Text("Main menu", "Főmenü"), new List<MenuItem>
        {
            new MenuItem { Label = () => Localization.Text("Play", "Játék"), Select = () => ShowLevels(0) },
            new MenuItem { Label = () => SettingsPage.Title, Select = () => SettingsPage.Open(menu, sounds, ShowMain) },
            new MenuItem { Label = () => Localization.Text("Quit", "Kilépés"), Select = Application.Quit }
        });

        private void ShowLevels(int selectedIndex)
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
                    Select = () => ShowLoadout(index)
                });
            }

            items.Add(new MenuItem { Label = () => Localization.Text("Back", "Vissza"), Select = ShowMain });
            menu.Open(() => Localization.Text("Levels", "Pályák"), items, ShowMain, selectedIndex);
        }

        private static string Describe(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => Localization.Text("easy", "könnyű"),
            Difficulty.Medium => Localization.Text("medium", "közepes"),
            Difficulty.Hard => Localization.Text("hard", "nehéz"),
            Difficulty.VeryHard => Localization.Text("very hard", "nagyon nehéz"),
            _ => Localization.Text("extreme", "extrém")
        };
    }
}
