using System.Collections;
using System.Linq;
using NUnit.Framework;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    public class MenuTests : KeyboardTestBase
    {
        private MenuView menu;
        private ChapterPage chapterPage;
        private LevelPage levelPage;

        protected override string SceneName => GameSession.MenuScene;

        protected override void OnSceneLoaded()
        {
            menu = Object.FindFirstObjectByType<MenuView>();
            chapterPage = Object.FindFirstObjectByType<ChapterPage>(FindObjectsInactive.Include);
            levelPage = Object.FindFirstObjectByType<LevelPage>(FindObjectsInactive.Include);
        }

        [UnityTest]
        public IEnumerator Settings_ChangeAndKeepTheVolumes()
        {
            AudioLevels.Set(AudioChannel.Music, 0.5f);
            AudioLevels.Set(AudioChannel.Master, 1f);
            yield return Press(Key.DownArrow, Key.DownArrow, Key.Enter);
            Assert.That(menu.Title, Is.EqualTo(SettingsPage.Title));

            yield return Press(Key.LeftArrow, Key.LeftArrow);
            Assert.That(AudioListener.volume, Is.EqualTo(0.8f).Within(0.001f));

            yield return Press(Key.DownArrow, Key.RightArrow);
            Assert.That(AudioLevels.Get(AudioChannel.Music), Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(menu.SelectedValue, Does.Contain("60%"));

            yield return Press(Key.Escape);
            Assert.That(menu.Title, Is.EqualTo("Main menu"));
        }

        [UnityTest]
        public IEnumerator Settings_SwitchTheLanguageAtOnce()
        {
            yield return Press(Key.DownArrow, Key.DownArrow, Key.Enter, Key.UpArrow, Key.UpArrow);
            Assert.That(menu.SelectedValue, Does.Contain("English"));
            yield return Press(Key.RightArrow);
            Assert.That(Localization.Current, Is.EqualTo(Language.Hungarian));
            Assert.That(menu.SelectedValue, Does.Contain("Magyar"));
            Assert.That(menu.Title, Is.EqualTo("Beállítások"));
            yield return Press(Key.LeftArrow);
            Assert.That(menu.Title, Is.EqualTo("Settings"));
        }

        [UnityTest]
        public IEnumerator Mouse_AdjustsEveryVolume()
        {
            Mouse mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Press(Key.DownArrow, Key.DownArrow, Key.Enter);
                var channels = (AudioChannel[])System.Enum.GetValues(typeof(AudioChannel));
                foreach (AudioChannel channel in channels)
                {
                    AudioLevels.Set(channel, 1f);
                }

                yield return null;
                for (int i = 0; i < channels.Length; i++)
                {
                    Bounds value = menu.GetValueBounds(i);
                    yield return Click(mouse, new Vector3(value.min.x + 0.1f, value.center.y));
                    yield return Click(mouse, new Vector3(value.min.x + 0.1f, value.center.y));
                    Assert.That(AudioLevels.Get(channels[i]), Is.EqualTo(0.8f).Within(0.001f), $"{channels[i]}: -");

                    value = menu.GetValueBounds(i);
                    yield return Click(mouse, new Vector3(value.max.x - 0.1f, value.center.y));
                    Assert.That(AudioLevels.Get(channels[i]), Is.EqualTo(0.9f).Within(0.001f), $"{channels[i]}: +");
                }
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
            }
        }

        private static IEnumerator Click(Mouse mouse, Vector3 worldPosition)
        {
            Vector2 position = Camera.main.WorldToScreenPoint(worldPosition);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
            yield return null;
        }

        [UnityTest]
        public IEnumerator EveryLevel_CanBeStarted([Values(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31)] int levelIndex)
        {
            for (int i = 0; i < levelIndex; i++)
            {
                GameSession.SetCompleted(i, true);
            }

            // A menü az első befejezetlen pályát és annak fejezetét ajánlja fel.
            yield return Press(Key.Enter);
            Assert.That(chapterPage.IsOpen);
            Assert.That(menu.IsOpen, Is.False);
            Assert.That(chapterPage.SelectedChapter, Is.EqualTo(levelIndex / 8));
            yield return Press(Key.Enter);
            Assert.That(chapterPage.IsOpen, Is.False);
            Assert.That(levelPage.IsOpen);
            Assert.That(levelPage.SelectedLevel, Is.EqualTo(levelIndex));
            Assert.That(levelPage.LevelName, Does.StartWith($"{levelIndex + 1}."));

            // Előbb az eszközválasztó nyílik meg, az ajánlott készlettel.
            yield return Press(Key.Enter);
            Assert.That(Object.FindFirstObjectByType<LoadoutPage>().IsOpen);
            yield return Press(Key.Enter);
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(GameSession.BattleScene));
            Assert.That(GameSession.LevelIndex, Is.EqualTo(levelIndex));
            Assert.That(
                Object.FindFirstObjectByType<PartPalette>().Slots.Select(slot => slot.Part),
                Is.EqualTo(Object.FindFirstObjectByType<BattleRunner>().Level.Parts));
            Assert.That(
                Object.FindFirstObjectByType<EnemySpawner>().Schedule.WaveCount,
                Is.EqualTo(levelIndex == 0 ? 6 : 8));
        }

        [UnityTest]
        public IEnumerator LockedLevel_CannotBeStarted()
        {
            yield return Press(Key.Enter, Key.Enter, Key.RightArrow, Key.Enter);
            Assert.That(levelPage.IsOpen);
            Assert.That(levelPage.SelectedLevel, Is.EqualTo(1));
            Assert.That(levelPage.State, Does.StartWith("Locked"));

            GameSession.SetCompleted(0, true);
            yield return Press(Key.Enter);
            Assert.That(Object.FindFirstObjectByType<LoadoutPage>().IsOpen);
        }

        [UnityTest]
        public IEnumerator SecondChapter_OpensAfterTheFirst()
        {
            GameSession.SetCompleted(6, true);
            yield return Press(Key.Enter, Key.RightArrow, Key.Enter);
            Assert.That(chapterPage.IsOpen, "még zárolt");

            GameSession.SetCompleted(7, true);
            yield return Press(Key.Enter);
            Assert.That(levelPage.LevelName, Does.StartWith("9."));
            yield return Press(Key.Escape);
            Assert.That(chapterPage.IsOpen);
            Assert.That(chapterPage.SelectedChapter, Is.EqualTo(1));
            yield return Press(Key.Escape);
            Assert.That(chapterPage.IsOpen, Is.False);
            Assert.That(menu.IsOpen);
        }

        [UnityTest]
        public IEnumerator LevelRoute_StopsAtItsEnds()
        {
            yield return Press(Key.Enter, Key.Enter, Key.LeftArrow);
            Assert.That(levelPage.SelectedLevel, Is.EqualTo(0));
            for (int i = 0; i < 9; i++)
            {
                yield return Press(Key.RightArrow);
            }

            Assert.That(levelPage.SelectedLevel, Is.EqualTo(7));
        }

        [UnityTest]
        public IEnumerator Mouse_TravelsThroughTheMaps()
        {
            for (int i = 0; i < 8; i++)
            {
                GameSession.SetCompleted(i, true);
            }

            Mouse mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                yield return Press(Key.Enter);
                yield return Click(mouse, chapterPage.PositionOf(0));
                Assert.That(levelPage.IsOpen);
                Assert.That(levelPage.SelectedLevel, Is.EqualTo(0));

                // Másik állomásra kattintva odalép, a kiválasztottra kattintva belép.
                yield return Click(mouse, levelPage.PositionOf(3));
                Assert.That(levelPage.IsOpen);
                Assert.That(levelPage.SelectedLevel, Is.EqualTo(3));
                yield return Click(mouse, levelPage.PositionOf(3));
                Assert.That(levelPage.IsOpen, Is.False);
                Assert.That(Object.FindFirstObjectByType<LoadoutPage>().IsOpen);
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
            }
        }

        [UnityTest]
        public IEnumerator Profiles_KeepTheirOwnProgressAndCanBeDeleted()
        {
            GameSession.SetCompleted(0, true);

            // Új profil a második helyen: az első pályától indul.
            yield return Press(Key.DownArrow, Key.Enter);
            Assert.That(menu.Title, Is.EqualTo("Profiles"));
            Assert.That(menu.SelectedLabel, Does.Contain("Profile 1").And.Contain("1 / 40"));
            yield return Press(Key.DownArrow);
            Assert.That(menu.SelectedLabel, Is.EqualTo("New profile"));
            yield return Press(Key.Enter);
            Assert.That(Profiles.Current, Is.EqualTo(1));
            Assert.That(chapterPage.IsOpen);
            Assert.That(chapterPage.SelectedChapter, Is.EqualTo(0));
            Assert.That(GameSession.IsCompleted(0), Is.False);
            Assert.That(GameSession.IsUnlocked(1), Is.False);

            // Törlés csak megerősítés után; a megtartás az alapértelmezett.
            yield return Press(Key.Escape, Key.DownArrow, Key.Enter, Key.DownArrow, Key.DownArrow, Key.Enter);
            Assert.That(menu.Title, Does.StartWith("Delete"));
            yield return Press(Key.Enter);
            Assert.That(Profiles.Exists(1));
            yield return Press(Key.DownArrow, Key.DownArrow, Key.Enter, Key.DownArrow, Key.Enter);
            Assert.That(Profiles.Exists(1), Is.False);
            Assert.That(Profiles.Exists(0));
            Assert.That(GameSession.IsCompleted(0, 0), "a másik profil megmarad");

            // Kiválasztott profil nélkül a játék is a profilokhoz vezet.
            yield return Press(Key.Escape, Key.Enter);
            Assert.That(menu.Title, Is.EqualTo("Profiles"));
        }

        [UnityTest]
        public IEnumerator Loadout_ShowsWhichBlueprintsCanBeBuilt()
        {
            yield return Press(Key.Enter, Key.Enter, Key.Enter);
            var page = Object.FindFirstObjectByType<LoadoutPage>();
            Assert.That(page.Blueprints.BuildableCount, Is.EqualTo(2));

            // Fúró nélkül az 1. pálya egyik rajza sem építhető meg.
            for (int i = 0; i < 14; i++)
            {
                if (page.HighlightedPart.Type == Skyforge.Core.PartType.Drill && page.Loadout.Parts.Contains(page.HighlightedPart))
                {
                    yield return Press(Key.Space);
                }

                yield return Press(Key.RightArrow);
            }

            Assert.That(page.Blueprints.BuildableCount, Is.EqualTo(0));
            yield return Press(Key.R);
            Assert.That(page.Blueprints.BuildableCount, Is.EqualTo(2));

            // Másik pályát megnyitva annak a rajzai jönnek, a régiek eltűnnek.
            GameSession.SetCompleted(0, true);
            yield return Press(Key.Escape, Key.RightArrow, Key.Enter);
            yield return null;
            TextMesh[] labels = page.Blueprints.GetComponentsInChildren<TextMesh>();
            Assert.That(labels.Length, Is.EqualTo(2));
            Assert.That(labels[0].text, Does.StartWith("Bastion"));
        }

        [UnityTest]
        public IEnumerator Loadout_WithoutGround_OffersNoWheels()
        {
            for (int i = 0; i < 16; i++)
            {
                GameSession.SetCompleted(i, true);
            }

            yield return Press(Key.Enter, Key.Enter, Key.Enter);
            var page = Object.FindFirstObjectByType<LoadoutPage>();
            var offered = new System.Collections.Generic.HashSet<PartDefinition>();
            while (offered.Add(page.HighlightedPart))
            {
                Assert.That(page.HighlightedPart.Type, Is.Not.EqualTo(Skyforge.Core.PartType.Wheel));
                yield return Press(Key.RightArrow);
            }

            Assert.That(offered.Count, Is.EqualTo(12));

            // Az első sorból fölfelé ugyanannak az oszlopnak az aljára lép.
            yield return Press(Key.RightArrow, Key.RightArrow, Key.UpArrow);
            Assert.That(page.SelectedIndex, Is.EqualTo(10));
            yield return Press(Key.DownArrow);
            Assert.That(page.SelectedIndex, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator Loadout_OffersTheUpgradeInsteadOfTheOldPart()
        {
            var news = new string[2];
            var offered = new System.Collections.Generic.List<string>[2];
            for (int level = 0; level < 2; level++)
            {
                GameSession.OpenLoadout(level);
                yield return null;
                yield return null;
                var page = Object.FindFirstObjectByType<LoadoutPage>();
                news[level] = page.News;
                offered[level] = new System.Collections.Generic.List<string>();
                while (!offered[level].Contains(page.HighlightedPart.name))
                {
                    offered[level].Add(page.HighlightedPart.name);
                    yield return Press(Key.RightArrow);
                }
            }

            Assert.That(offered[0], Has.Member("LargeWheel").And.No.Member("Track"));
            Assert.That(offered[1], Has.Member("Track").And.No.Member("LargeWheel"));
            Assert.That(news[0], Is.Empty);
            Assert.That(news[1], Does.Contain("Large wheel > Track"));
        }

        [UnityTest]
        public IEnumerator Loadout_CanBeChangedAndIsRemembered()
        {
            yield return Press(Key.Enter, Key.Enter, Key.Enter);
            var page = Object.FindFirstObjectByType<LoadoutPage>();
            while (!page.Loadout.Parts.Contains(page.HighlightedPart))
            {
                yield return Press(Key.RightArrow);
            }

            PartDefinition removed = page.HighlightedPart;
            yield return Press(Key.Space);
            Assert.That(page.Loadout.Parts, Has.No.Member(removed));

            // Hiányos készlettel nem indul a pálya.
            yield return Press(Key.Enter);
            Assert.That(page.IsOpen);

            while (page.Loadout.Parts.Contains(page.HighlightedPart) || page.HighlightedPart == removed)
            {
                yield return Press(Key.RightArrow);
            }

            PartDefinition added = page.HighlightedPart;
            yield return Press(Key.Space, Key.Enter);
            yield return null;
            PartDefinition[] taken = Object.FindFirstObjectByType<PartPalette>().Slots.Select(slot => slot.Part).ToArray();
            Assert.That(taken, Has.Member(added).And.No.Member(removed));

            // Legközelebb ugyanez a készlet jön, az R az ajánlottat adja vissza.
            GameSession.OpenLoadout(0);
            yield return null;
            yield return null;
            page = Object.FindFirstObjectByType<LoadoutPage>();
            Assert.That(page.Loadout.Parts, Is.EqualTo(taken));
            yield return Press(Key.R);
            Assert.That(page.Loadout.Parts, Has.Member(removed).And.No.Member(added));

            yield return Press(Key.Escape);
            Assert.That(page.IsOpen, Is.False);
            Assert.That(Object.FindFirstObjectByType<LevelPage>().SelectedLevel, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Victory_LeadsToTheNextLevelAndIsRemembered()
        {
            Assert.That(GameSession.IsUnlocked(1), Is.False);
            GameSession.StartLevel(0);
            yield return null;
            yield return null;
            Object.FindFirstObjectByType<BattleRunner>().DeclareVictory();
            yield return null;
            yield return null;
            Assert.That(GameSession.IsCompleted(0));
            Assert.That(GameSession.IsUnlocked(1));
            Assert.That(GameSession.IsUnlocked(2), Is.False);
            Assert.That(
                Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Any(label => label.text.Contains("New parts:")),
                "a győzelem után látszik, mi nyílt meg");

            // A következő pálya előtt is lehet eszközt választani.
            yield return new WaitForSeconds(0.6f);
            yield return Press(Key.Enter);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<LoadoutPage>().IsOpen);
            yield return Press(Key.Enter);
            yield return null;
            Assert.That(GameSession.LevelIndex, Is.EqualTo(1));
            Assert.That(Object.FindFirstObjectByType<BattleRunner>().IsOver, Is.False);
        }
    }
}
