using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A főmenü: profilok, pályaválasztás, beállítások, kilépés.</summary>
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
            new MenuItem { Label = () => Localization.Text("Play", "Játék"), Select = Play },
            new MenuItem
            {
                Label = () => Localization.Text("Profile", "Profil"),
                Detail = () => Profiles.HasCurrent
                    ? $"{NameOf(Profiles.Current)}: {DescribeProgress(Profiles.Current)}"
                    : Localization.Text("No profile yet", "Még nincs profil"),
                Select = () => ShowProfiles(ShowMain)
            },
            new MenuItem { Label = () => SettingsPage.Title, Select = () => SettingsPage.Open(menu, sounds, ShowMain) },
            new MenuItem { Label = () => Localization.Text("Quit", "Kilépés"), Select = Application.Quit }
        });

        /// <summary>Profil nélkül előbb profilt kell választani.</summary>
        private void Play()
        {
            if (Profiles.HasCurrent)
            {
                ShowLevels(FirstUnfinishedLevel());
            }
            else
            {
                ShowProfiles(ShowMain);
            }
        }

        private int FirstUnfinishedLevel()
        {
            int index = Enumerable.Range(0, levels.Levels.Count).FirstOrDefault(i => !GameSession.IsCompleted(i));
            return GameSession.IsUnlocked(index) ? index : 0;
        }

        private void ShowProfiles(Action onBack)
        {
            var items = new List<MenuItem>();
            for (int i = 0; i < Profiles.MaxCount; i++)
            {
                int profile = i;
                items.Add(new MenuItem
                {
                    Label = () => Profiles.Exists(profile)
                        ? $"{NameOf(profile)}  ({Profiles.CountCompleted(profile)} / {levels.Levels.Count})"
                        : Localization.Text("New profile", "Új profil"),
                    Detail = () => Profiles.Exists(profile)
                        ? DescribeProgress(profile)
                        : Localization.Text("Empty slot: start from the first level", "Üres hely: indulás az első pályától"),
                    Select = () =>
                    {
                        Profiles.Select(profile);
                        ShowLevels(FirstUnfinishedLevel());
                    }
                });
            }

            items.Add(new MenuItem
            {
                Label = () => Localization.Text("Delete current profile", "Jelenlegi profil törlése"),
                Detail = () => Profiles.HasCurrent ? NameOf(Profiles.Current) : string.Empty,
                IsAvailable = () => Profiles.HasCurrent,
                Select = () => ConfirmDelete(onBack)
            });
            items.Add(new MenuItem { Label = () => Localization.Text("Back", "Vissza"), Select = onBack });
            menu.Open(
                () => Localization.Text("Profiles", "Profilok"), items, onBack, Profiles.HasCurrent ? Profiles.Current : 0);
        }

        private void ConfirmDelete(Action onBack)
        {
            int profile = Profiles.Current;
            string Warn() => Localization.Text(
                $"{NameOf(profile)}, {Profiles.CountCompleted(profile)} finished levels. This cannot be undone.",
                $"{NameOf(profile)}, {Profiles.CountCompleted(profile)} teljesített pálya. Nem vonható vissza.");
            menu.Open(() => Localization.Text("Delete this profile?", "Törlöd ezt a profilt?"), new List<MenuItem>
            {
                new MenuItem
                {
                    Label = () => Localization.Text("Keep it", "Megtartom"),
                    Detail = Warn,
                    Select = () => ShowProfiles(onBack)
                },
                new MenuItem
                {
                    Label = () => Localization.Text("Delete for good", "Végleges törlés"),
                    Detail = Warn,
                    Select = () =>
                    {
                        Profiles.Delete(profile);
                        ShowProfiles(onBack);
                    }
                }
            }, () => ShowProfiles(onBack));
        }

        private static string NameOf(int profile) => Localization.Text($"Profile {profile + 1}", $"{profile + 1}. profil");

        /// <summary>A profil teljesített pályái név szerint, két sorba tördelve.</summary>
        private string DescribeProgress(int profile)
        {
            const int NamesPerLine = 4;
            string[] finished = Enumerable.Range(0, levels.Levels.Count)
                .Where(i => GameSession.IsCompleted(i, profile))
                .Select(i => $"{i + 1}. {levels.Levels[i].DisplayName}")
                .ToArray();
            if (finished.Length == 0)
            {
                return Localization.Text("No finished level yet", "Még nincs teljesített pálya");
            }

            string Line(IEnumerable<string> names) => string.Join(", ", names);
            string first = Line(finished.Take(NamesPerLine));
            string names = finished.Length > NamesPerLine
                ? $"{first},\n{Line(finished.Skip(NamesPerLine))}"
                : first;
            return Localization.Text($"Finished: {names}", $"Teljesítve: {names}");
        }

        private void ShowLevels(int selectedIndex)
        {
            var items = new List<MenuItem>();
            for (int i = 0; i < levels.Levels.Count; i++)
            {
                int index = i;
                LevelDefinition level = levels.Levels[i];
                items.Add(new MenuItem
                {
                    Label = () => $"{index + 1}. {level.DisplayName}{DescribeState(index)}",
                    Detail = () => GameSession.IsUnlocked(index) ? DescribeLevel(level) : Localization.Text(
                        $"Finish level {index} first: {levels.Levels[index - 1].DisplayName}",
                        $"Előbb teljesítsd a(z) {index}. pályát: {levels.Levels[index - 1].DisplayName}"),
                    IsAvailable = () => GameSession.IsUnlocked(index),
                    Select = () => ShowLoadout(index)
                });
            }

            items.Add(new MenuItem { Label = () => Localization.Text("Back", "Vissza"), Select = ShowMain });
            menu.Open(
                () => Localization.Text("Levels", "Pályák") + $" – {NameOf(Profiles.Current)}", items, ShowMain, selectedIndex);
        }

        private static string DescribeState(int levelIndex) =>
            GameSession.IsCompleted(levelIndex) ? Localization.Text("  (done)", "  (kész)")
            : GameSession.IsUnlocked(levelIndex) ? string.Empty
            : Localization.Text("  (locked)", "  (zárolva)");

        private static string DescribeLevel(LevelDefinition level) => Localization.Text(
            $"Difficulty: {Describe(level.Difficulty)}. {level.Plan.Waves.Count} waves.\n",
            $"Nehézség: {Describe(level.Difficulty)}. {level.Plan.Waves.Count} hullám.\n") + level.Description;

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
