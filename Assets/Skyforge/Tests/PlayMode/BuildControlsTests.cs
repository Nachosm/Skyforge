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
        public IEnumerator ArrowsAndWasd_MoveTheCursor()
        {
            GridCell start = controller.Cursor;

            yield return Press(Key.D, Key.W, Key.W);
            Assert.That(controller.Cursor, Is.EqualTo(start + new GridCell(1, 2)));

            yield return Press(Key.A, Key.S, Key.S);
            Assert.That(controller.Cursor, Is.EqualTo(start));

            yield return Press(Key.RightArrow, Key.UpArrow);
            Assert.That(controller.Cursor, Is.EqualTo(start + new GridCell(1, 1)));

            yield return Press(Key.LeftArrow, Key.DownArrow);
            Assert.That(controller.Cursor, Is.EqualTo(start));
        }

        [UnityTest]
        public IEnumerator Cursor_StopsAtTheEdges()
        {
            yield return Press(Enumerable.Repeat(Key.A, 10).Concat(Enumerable.Repeat(Key.S, 10)).ToArray());
            Assert.That(controller.Cursor, Is.EqualTo(new GridCell(0, 0)));

            yield return Press(Enumerable.Repeat(Key.D, 10).Concat(Enumerable.Repeat(Key.W, 10)).ToArray());
            Assert.That(controller.Cursor, Is.EqualTo(new GridCell(5, 7)));
        }

        [UnityTest]
        public IEnumerator NumberKeysAndVariantKey_SelectTheParts()
        {
            var expected = new (Key key, string visualId)[]
            {
                (Key.Digit2, "rocket_small"),
                (Key.Q, "rocket_large"),
                (Key.Digit3, "drill_small"),
                (Key.Digit4, "saucer"),
                (Key.Q, "saucer"),
                (Key.Digit1, "wheel_small"),
                (Key.Digit2, "rocket_large"),
                (Key.Q, "rocket_small")
            };

            foreach ((Key key, string visualId) in expected)
            {
                yield return Press(key);
                Assert.That(controller.SelectedPart.VisualId, Is.EqualTo(visualId));

                PartSlotView highlighted = Object.FindFirstObjectByType<PartPalette>()
                    .Slots.Single(slot => slot.IsSelected);
                Assert.That(highlighted.Part, Is.EqualTo(controller.SelectedPart));
            }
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
            yield return Press(Key.Digit3, Key.Space);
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
    }
}
