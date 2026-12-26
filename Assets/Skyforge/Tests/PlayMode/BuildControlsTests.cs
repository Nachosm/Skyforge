using System.Collections;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    /// <summary>A Battle jelenetet szimulált billentyűzettel vezérli.</summary>
    public class BuildControlsTests
    {
        private Keyboard keyboard;
        private BuildController controller;
        private InputSettings.BackgroundBehavior originalBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode originalEditorBehavior;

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

            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync("Battle");
            controller = Object.FindFirstObjectByType<BuildController>();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = originalEditorBehavior;
        }

        private IEnumerator Press(params Key[] keys)
        {
            foreach (Key key in keys)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator Wasd_MovesOnlyTheCursor()
        {
            GridCell start = controller.Cursor;
            PartDefinition part = controller.SelectedPart;

            yield return Press(Key.D, Key.W, Key.W);
            Assert.That(controller.Cursor, Is.EqualTo(start + new GridCell(1, 2)));

            yield return Press(Key.A, Key.S, Key.S);
            Assert.That(controller.Cursor, Is.EqualTo(start));
            Assert.That(controller.SelectedPart, Is.EqualTo(part));
        }

        [UnityTest]
        public IEnumerator Cursor_StopsAtTheEdges()
        {
            yield return Press(Enumerable.Repeat(Key.A, 10).Concat(Enumerable.Repeat(Key.S, 10)).ToArray());
            Assert.That(controller.Cursor, Is.EqualTo(new GridCell(0, 0)));

            yield return Press(Enumerable.Repeat(Key.D, 10).Concat(Enumerable.Repeat(Key.W, 10)).ToArray());
            Assert.That(controller.Cursor, Is.EqualTo(new GridCell(6, 7)));
        }

        [UnityTest]
        public IEnumerator Arrows_StepThroughAllPartsAndWrapAround()
        {
            GridCell start = controller.Cursor;
            var palette = Object.FindFirstObjectByType<PartPalette>();
            Transform arrow = palette.transform.Find("SelectionArrow");
            string[] order =
            {
                "wheel_small", "wheel_large", "rocket_small", "rocket_large", "drill_small", "drill_large", "saucer"
            };

            foreach (string visualId in order)
            {
                Assert.That(controller.SelectedPart.VisualId, Is.EqualTo(visualId));

                // A nyíl a kiválasztott alkatrész alatt van.
                PartSlotView slot = palette.Slots.Single(candidate => candidate.Part == controller.SelectedPart);
                Assert.That(arrow.position.x, Is.EqualTo(slot.transform.position.x).Within(0.001f));
                Assert.That(arrow.position.y, Is.LessThan(slot.transform.position.y));

                yield return Press(Key.RightArrow);
            }

            Assert.That(controller.SelectedPart.VisualId, Is.EqualTo("wheel_small"));
            yield return Press(Key.LeftArrow);
            Assert.That(controller.SelectedPart.VisualId, Is.EqualTo("saucer"));
            Assert.That(controller.Cursor, Is.EqualTo(start));
        }

        [UnityTest]
        public IEnumerator PaletteSlots_LineUpWithTheBuildColumns()
        {
            Transform grid = GameObject.Find("BuildGrid").transform;
            PartSlotView[] slots = Object.FindFirstObjectByType<PartPalette>().Slots.ToArray();
            Assert.That(slots.Length, Is.EqualTo(GameRules.BuildColumns));
            for (int column = 0; column < slots.Length; column++)
            {
                float columnX = grid.TransformPoint(new Vector3(column, 0f, 0f)).x;
                Assert.That(slots[column].transform.position.x, Is.EqualTo(columnX).Within(0.001f));
            }

            yield break;
        }

        [UnityTest]
        public IEnumerator Space_PlacesOnlyOnFreeConnectedCells()
        {
            GridCell first = controller.Cursor;
            Transform grid = GameObject.Find("BuildGrid").transform;
            int childrenBefore = grid.childCount;

            yield return Press(Key.Space);
            Assert.That(controller.Grid.GetPart(first)?.Type, Is.EqualTo(PartType.Wheel));

            // Foglalt mező: a kerék marad.
            yield return Press(Key.RightArrow, Key.RightArrow, Key.RightArrow, Key.RightArrow, Key.Space);
            Assert.That(controller.SelectedPart.Type, Is.EqualTo(PartType.Drill));
            Assert.That(controller.Grid.GetPart(first)?.Type, Is.EqualTo(PartType.Wheel));

            // Átlósan szomszédos mező: nincs kapcsolat.
            yield return Press(Key.D, Key.W, Key.Space);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(1));

            // Közvetlenül a kerék fölött már építhető.
            yield return Press(Key.A, Key.Space);
            Assert.That(controller.Grid.GetPart(first + GridCell.Up)?.Type, Is.EqualTo(PartType.Drill));
            Assert.That(controller.Grid.PartCount, Is.EqualTo(2));
            Assert.That(grid.childCount, Is.EqualTo(childrenBefore + 2));
        }

        [UnityTest]
        public IEnumerator Cooldown_BlocksOnlyThePartThatWasPlaced()
        {
            GridCell first = controller.Cursor;
            var cursorView = Object.FindFirstObjectByType<CursorView>();

            yield return Press(Key.Space, Key.W);
            Assert.That(cursorView.State, Is.EqualTo(CursorState.Waiting));
            Assert.That(CoolingDownParts(), Is.EqualTo(new[] { "wheel_small" }));

            // A kis kerék még töltődik.
            yield return Press(Key.Space);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(1));

            // A nagy kerék és a rakéta közben is használható.
            yield return Press(Key.RightArrow, Key.Space, Key.W, Key.RightArrow, Key.Space, Key.W);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(3));
            Assert.That(CoolingDownParts(), Is.EquivalentTo(new[] { "wheel_small", "wheel_large", "rocket_small" }));

            // A kis kerék a saját ideje után újra beépíthető, a nagy kerék még nem.
            yield return Press(Key.LeftArrow, Key.LeftArrow);
            yield return new WaitForSeconds(controller.SelectedPart.Stats.Cooldown);
            Assert.That(controller.SelectedPart.VisualId, Is.EqualTo("wheel_small"));
            Assert.That(cursorView.State, Is.EqualTo(CursorState.Allowed));
            Assert.That(CoolingDownParts(), Does.Contain("wheel_large"));

            yield return Press(Key.Space);
            Assert.That(controller.Grid.GetPart(first + new GridCell(0, 3))?.Type, Is.EqualTo(PartType.Wheel));
        }

        [UnityTest]
        public IEnumerator RefusedPlacement_DoesNotStartTheCooldown()
        {
            yield return Press(Key.Space, Key.RightArrow, Key.Space);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(1));
            Assert.That(CoolingDownParts(), Is.EqualTo(new[] { "wheel_small" }));
        }

        [UnityTest]
        public IEnumerator Enter_DropsTheStructureWhichLandsAndDrivesOff()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            Transform grid = GameObject.Find("BuildGrid").transform;
            int childrenBefore = grid.childCount;

            // Üres rácsnál nincs mit bevetni.
            yield return Press(Key.Enter);
            Assert.That(battle.Simulation.Units, Is.Empty);

            GridCell first = controller.Cursor;
            yield return Press(Key.Space, Key.W, Key.RightArrow, Key.Space);
            Transform wheel = grid.GetChild(childrenBefore);
            Vector3 start = wheel.position;

            yield return Press(Key.Enter);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(0));
            Assert.That(controller.Grid.CanPlace(first));
            Assert.That(grid.childCount, Is.EqualTo(childrenBefore));
            BattleUnit unit = battle.Simulation.Units.Single();
            Assert.That(unit.Structure.Parts.Count, Is.EqualTo(2));

            // Függőlegesen, az építés helyéről indul.
            yield return new WaitForSeconds(0.5f);
            Assert.That(wheel.position.x, Is.EqualTo(start.x).Within(0.001f));
            Assert.That(wheel.position.y, Is.LessThan(start.y).And.GreaterThan(start.y - 2f));

            Time.timeScale = 5f;
            yield return new WaitForSeconds(5f);
            Time.timeScale = 1f;
            Assert.That(unit.IsOnGround);
            Assert.That(wheel.position.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(wheel.position.x, Is.GreaterThan(start.x + 1f));
        }

        private static string[] CoolingDownParts() =>
            Object.FindFirstObjectByType<PartPalette>().Slots
                .Where(slot => slot.IsCoolingDown)
                .Select(slot => slot.Part.VisualId)
                .ToArray();
    }
}
