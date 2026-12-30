using System.Collections;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    /// <summary>A kötelező prológus: bevezető film, majd a gyakorlópálya minden lépése billentyűkkel.</summary>
    public class PrologueTests : KeyboardTestBase
    {
        private PrologueController prologue;
        private BuildController builder;
        private BattleRunner battle;
        private TutorialPanel panel;

        protected override string SceneName => GameSession.MenuScene;
        protected override bool IsPrologueFinishedAtStart => false;

        private static string Scene => SceneManager.GetActiveScene().name;

        private IEnumerator OpenTraining()
        {
            GameSession.StartPrologue();
            yield return null;
            yield return null;
            prologue = Object.FindFirstObjectByType<PrologueController>();
            builder = Object.FindFirstObjectByType<BuildController>();
            battle = Object.FindFirstObjectByType<BattleRunner>();
            panel = Object.FindFirstObjectByType<TutorialPanel>();
        }

        private IEnumerator WaitForStep(int index)
        {
            float limit = Time.time + 60f;
            yield return new WaitUntil(() => prologue.StepIndex >= index || Time.time > limit);
            Assert.That(prologue.StepIndex, Is.EqualTo(index), panel.Task + " / " + panel.Hint);
        }

        /// <summary>Kiválasztja a típus első kész alkatrészét, és a megadott oszlopba ejti.</summary>
        private IEnumerator Place(string part, int column)
        {
            // Győzelem után a műhely már nem fogad billentyűt.
            while (!battle.IsOver && builder.SelectedPart.name != part)
            {
                yield return Press(Key.RightArrow);
            }

            float limit = Time.time + 20f;
            while (!battle.IsOver && !builder.IsCarrying && Time.time < limit)
            {
                yield return Press(Key.Space);
            }

            while (!battle.IsOver && builder.CarriedColumn != column)
            {
                yield return Press(builder.CarriedColumn < column ? Key.RightArrow : Key.LeftArrow);
            }

            yield return Press(Key.Space);
        }

        private IEnumerator BuildCart()
        {
            yield return Place("SmallWheel", 0);
            yield return Place("SmallWheel", 1);
            yield return Place("SmallDrill", 2);
        }

        private IEnumerator BuildFlyer()
        {
            yield return Place("SmallRocket", 0);
            yield return Place("SmallRocket", 1);
            yield return Place("SmallDrill", 2);
        }

        [UnityTest]
        public IEnumerator FirstStart_AsksForTheLanguageThenPlaysTheFilm()
        {
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.IntroScene));
            var intro = Object.FindFirstObjectByType<IntroPlayer>();
            Assert.That(intro.IsChoosingLanguage);
            yield return Press(Key.Escape);
            Assert.That(intro.IsChoosingLanguage, "a nyelvet ki kell választani");
            yield return Press(Key.RightArrow);
            Assert.That(Localization.Current, Is.EqualTo(Language.Hungarian));
            yield return Press(Key.Enter);
            Assert.That(intro.ShotIndex, Is.EqualTo(0));

            Time.timeScale = 10f;
            int seen = 0;
            while (Scene == GameSession.IntroScene)
            {
                seen = Mathf.Max(seen, intro.ShotIndex + 1);
                yield return null;
            }

            Assert.That(seen, Is.EqualTo(5));
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.BattleScene));
            Assert.That(Object.FindFirstObjectByType<BattleRunner>().IsPrologue);
        }

        [UnityTest]
        public IEnumerator Film_CanBeSkippedButTheTrainingCannotBeLeft()
        {
            yield return null;
            yield return Press(Key.Enter);
            yield return Press(Key.Escape);
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.BattleScene));
            Assert.That(GameSession.IsPrologueFinished, Is.False);

            // A szünet menüjének utolsó pontja most a játékból lép ki, nem a főmenübe.
            yield return Press(Key.Escape);
            var menu = Object.FindFirstObjectByType<MenuView>();
            yield return Press(Key.UpArrow);
            Assert.That(menu.SelectedLabel, Is.EqualTo("Quit game"));
            yield return Press(Key.Escape);
        }

        [UnityTest]
        public IEnumerator Training_CanBeFinishedStepByStep()
        {
            yield return OpenTraining();
            Assert.That(prologue.StepCount, Is.EqualTo(13));
            Time.timeScale = 3f;
            yield return Press(Key.Enter);
            yield return WaitForStep(1);
            yield return Press(Key.RightArrow);
            yield return WaitForStep(2);

            // Rossz alkatrészre segítség jön.
            yield return Press(Key.Space);
            yield return null;
            Assert.That(panel.Hint, Does.Contain("not a wheel"));
            yield return Press(Key.UpArrow, Key.LeftArrow, Key.Space);
            yield return WaitForStep(3);
            yield return Press(Key.UpArrow);
            yield return WaitForStep(4);
            yield return Press(Key.Space, Key.Space);
            yield return WaitForStep(5);
            yield return Place("SmallWheel", 1);
            yield return Place("SmallDrill", 2);
            yield return WaitForStep(6);
            yield return Press(Key.Enter);
            yield return WaitForStep(7);
            yield return WaitForStep(8);
            Assert.That(battle.Simulation.Mothership.Health, Is.EqualTo(Mothership.MaxHealth), "a tervrajz elég az ellenfélhez");
            yield return BuildFlyer();
            yield return WaitForStep(9);
            yield return Press(Key.Enter);
            yield return WaitForStep(10);
            yield return Press(Key.Tab);
            yield return WaitForStep(11);
            yield return Place("SmallWheel", 0);
            yield return Press(Key.Enter);
            yield return WaitForStep(12);

            float limit = Time.time + 200f;
            while (!battle.IsOver && Time.time < limit)
            {
                yield return BuildCart();
                yield return Press(Key.Enter);
                yield return BuildFlyer();
                yield return Press(Key.Enter);
                yield return null;
            }

            Assert.That(battle.IsWon);
            yield return null;
            yield return null;
            Assert.That(GameSession.IsPrologueFinished);
            Assert.That(GameSession.IsCompleted(0), Is.False, "a prológus nem számozott pálya");
            Time.timeScale = 1f;
            Assert.That(Scene, Is.EqualTo(GameSession.BattleScene), "a felirat olvasható marad");
            yield return new WaitForSeconds(1f);
            yield return Press(Key.Enter);
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.MenuScene));
            Assert.That(Object.FindFirstObjectByType<MenuView>().IsOpen, "többször már nem indul magától");
        }

        [UnityTest]
        public IEnumerator MissedEnemy_ComesAgainAndTheShipIsRepaired()
        {
            yield return OpenTraining();
            Time.timeScale = 5f;
            yield return Press(Key.Enter);
            yield return WaitForStep(1);
            yield return Press(Key.RightArrow);
            yield return WaitForStep(2);
            yield return Press(Key.LeftArrow, Key.Space);
            yield return WaitForStep(3);
            yield return Press(Key.UpArrow);
            yield return WaitForStep(4);
            yield return Press(Key.Space, Key.Space);
            yield return WaitForStep(5);
            yield return Place("SmallWheel", 1);
            yield return Place("SmallDrill", 2);
            yield return WaitForStep(6);

            // Aki nem küldi el a kocsit, annak az ellenfél átjut.
            yield return new WaitUntil(() => battle.Simulation.Mothership.Health < Mothership.MaxHealth);
            yield return new WaitUntil(() => battle.Simulation.Mothership.Health >= Mothership.MaxHealth);
            yield return Press(Key.Enter);
            yield return WaitForStep(7);
            yield return new WaitUntil(() => battle.Simulation.Units.Any(unit => unit.Heading == Heading.Left));
            Assert.That(battle.IsOver, Is.False);
        }

        [UnityTest]
        public IEnumerator FinishedPrologue_StartsOnlyFromTheChapterPage()
        {
            GameSession.IsPrologueFinished = true;
            GameSession.OpenMenu();
            yield return null;
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.MenuScene));
            yield return Press(Key.Enter);
            var page = Object.FindFirstObjectByType<ChapterPage>();
            Assert.That(page.SelectedChapter, Is.EqualTo(0));
            yield return Press(Key.LeftArrow);
            Assert.That(page.IsPrologueSelected);
            yield return Press(Key.Enter);
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.IntroScene));
            Assert.That(Object.FindFirstObjectByType<IntroPlayer>().IsChoosingLanguage, Is.False);
            yield return Press(Key.Escape);
            yield return null;
            Assert.That(Scene, Is.EqualTo(GameSession.BattleScene));
            Assert.That(Object.FindFirstObjectByType<BattleRunner>().IsPrologue);
        }

        [UnityTest]
        public IEnumerator OrdinaryLevels_HaveNoTutorial()
        {
            GameSession.StartLevel(0);
            yield return null;
            yield return null;
            Assert.That(Object.FindFirstObjectByType<TutorialPanel>(), Is.Null);
            Assert.That(Object.FindFirstObjectByType<EnemySpawner>().IsHeld, Is.False);
        }
    }
}
