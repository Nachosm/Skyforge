using System;
using System.Collections;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;

namespace Skyforge.Tests
{
    /// <summary>
    /// Jelenet szimulált billentyűzettel. A játékos mentett beállításait és profiljait nem érinti.
    /// </summary>
    public abstract class KeyboardTestBase
    {
        private static readonly AudioChannel[] Channels = (AudioChannel[])Enum.GetValues(typeof(AudioChannel));

        // A mentés gépszintű, ezért az egyszerre futó tesztek külön helyre írnak.
        private static readonly string TestRoot = $"SkyforgeTest{System.Diagnostics.Process.GetCurrentProcess().Id}";

        private Keyboard keyboard;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorBehavior;

        protected abstract string SceneName { get; }

        /// <summary>A prológus nélkül a menü rögtön a bevezetőre ugrana.</summary>
        protected virtual bool IsPrologueFinishedAtStart => true;

        protected virtual void OnSceneLoaded()
        {
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // A tesztek akkor is kapjanak bemenetet, ha a Game ablak nincs fókuszban.
            InputSettings settings = InputSystem.settings;
            originalBackgroundBehavior = settings.backgroundBehavior;
            originalEditorBehavior = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;

            UseTestProfiles();
            Profiles.Select(0);
            GameSession.IsPrologueFinished = IsPrologueFinishedAtStart;

            Localization.Current = Language.English;
            GameSession.LevelIndex = 0;
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync(SceneName);
            OnSceneLoaded();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorBehavior;

            AudioLevels.IsMuted = false;
            UseTestProfiles();
            foreach (AudioChannel channel in Channels)
            {
                PlayerPrefs.DeleteKey(AudioLevels.Key(channel));
            }

            PlayerPrefs.DeleteKey(Localization.Key);
            PlayerPrefs.DeleteKey($"{TestRoot}.CurrentProfile");
            PlayerPrefs.DeleteKey($"{TestRoot}.PrologueFinished");
            Profiles.Root = Profiles.DefaultRoot;
            AudioLevels.Apply();
        }

        /// <summary>Üres, a játékosétól független mentés, hogy az igazi profilok érintetlenek maradjanak.</summary>
        private static void UseTestProfiles()
        {
            Profiles.Root = TestRoot;
            for (int i = 0; i < Profiles.MaxCount; i++)
            {
                Profiles.Delete(i);
            }
        }

        protected IEnumerator Press(params Key[] keys)
        {
            foreach (Key key in keys)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }
        }
    }
}
