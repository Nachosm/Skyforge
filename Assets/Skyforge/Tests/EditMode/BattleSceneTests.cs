using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Skyforge.Tests
{
    public class BattleSceneTests
    {
        private const string ScenePath = "Assets/Skyforge/Scenes/Battle.unity";
        private const float Tolerance = 0.001f;

        [SetUp]
        public void OpenScene() => EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        [TearDown]
        public void CloseScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        [Test]
        public void BuildGrid_FillsItsArea()
        {
            var grid = GameObject.Find("BuildGrid").GetComponent<GridView>();
            Assert.That(grid.Columns, Is.EqualTo(GameRules.BuildColumns));
            Assert.That(grid.Rows, Is.EqualTo(GameRules.BuildRows));
            AssertBoundsMatch(grid, ScreenLayout.Build);
        }

        [Test]
        public void BattleGrid_FillsItsArea()
        {
            var grid = GameObject.Find("BattleGrid").GetComponent<GridView>();
            Assert.That(grid.Columns, Is.EqualTo(GameRules.BattleColumns));
            Assert.That(grid.Rows, Is.EqualTo(GameRules.BattleRows));
            AssertBoundsMatch(grid, ScreenLayout.Battle);
        }

        [Test]
        public void ScrollingTheColumns_KeepsTheGridArea()
        {
            var grid = GameObject.Find("BattleGrid").GetComponent<GridView>();
            Mesh mesh = grid.GetComponent<MeshFilter>().sharedMesh;
            foreach (float distance in new[] { 0.3f, 0.99f, 123.4f })
            {
                grid.ScrollColumns(distance);
                mesh.RecalculateBounds();
                AssertBoundsMatch(grid, ScreenLayout.Battle);
            }
        }

        [Test]
        public void Captain_HasTextAndVoiceForEveryLine()
        {
            var captain = new UnityEditor.SerializedObject(Object.FindFirstObjectByType<CaptainView>());
            UnityEditor.SerializedProperty entries = captain.FindProperty("entries");
            var lines = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < entries.arraySize; i++)
            {
                UnityEditor.SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                lines.Add(entry.FindPropertyRelative("line").intValue);
                Assert.That(entry.FindPropertyRelative("text.english").stringValue, Is.Not.Empty);
                Assert.That(entry.FindPropertyRelative("text.hungarian").stringValue, Is.Not.Empty);
                Assert.That(entry.FindPropertyRelative("englishClip").objectReferenceValue, Is.Not.Null);
                Assert.That(entry.FindPropertyRelative("hungarianClip").objectReferenceValue, Is.Not.Null);
            }

            Assert.That(lines.Count, Is.EqualTo(System.Enum.GetValues(typeof(CaptainLine)).Length));
        }

        [TestCase(CaptainLine.WarningGround, 5)]
        [TestCase(CaptainLine.WarningAir, 5)]
        [TestCase(CaptainLine.WarningBoth, 5)]
        [TestCase(CaptainLine.Breakthrough, 6)]
        [TestCase(CaptainLine.Critical, 4)]
        [TestCase(CaptainLine.PerfectBuild, 4)]
        [TestCase(CaptainLine.WaveCleared, 5)]
        [TestCase(CaptainLine.LastWave, 3)]
        [TestCase(CaptainLine.SupplyIncoming, 3)]
        public void Captain_HasManyLinesForFrequentEvents(CaptainLine line, int count)
        {
            var captain = new UnityEditor.SerializedObject(Object.FindFirstObjectByType<CaptainView>());
            UnityEditor.SerializedProperty entries = captain.FindProperty("entries");
            var texts = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < entries.arraySize; i++)
            {
                UnityEditor.SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("line").intValue == (int)line)
                {
                    texts.Add(entry.FindPropertyRelative("text.english").stringValue);
                }
            }

            Assert.That(texts.Count, Is.EqualTo(count));
        }

        [Test]
        public void Palette_FillsItsArea()
        {
            var grid = GameObject.Find("PartPalette").GetComponent<GridView>();
            Assert.That(grid.Columns, Is.EqualTo(GameRules.BuildColumns));
            Assert.That(grid.Rows, Is.EqualTo(1));
            AssertBoundsMatch(grid, ScreenLayout.Palette);
        }

        [Test]
        public void Ground_TouchesBattleGridAndSpansItsWidth()
        {
            Bounds ground = GameObject.Find("Ground").GetComponent<Renderer>().bounds;
            Assert.That(ground.max.y, Is.EqualTo(ScreenLayout.GroundLevel).Within(Tolerance));
            Assert.That(ground.min.x, Is.LessThan(ScreenLayout.Battle.XMin));
            Assert.That(ground.max.x, Is.GreaterThan(ScreenLayout.Battle.XMax));
        }

        [TestCase(16f / 9f)]
        [TestCase(16f / 10f)]
        [TestCase(4f / 3f)]
        [TestCase(21f / 9f)]
        public void Camera_ShowsWholeViewFromTheSide(float aspect)
        {
            var camera = Camera.main;
            camera.aspect = aspect;
            camera.GetComponent<CameraFitter>().Fit();

            Assert.That(camera.orthographic);
            Assert.That(camera.transform.forward, Is.EqualTo(Vector3.forward));

            float depth = -camera.transform.position.z;
            Vector3 min = camera.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
            Vector3 max = camera.ViewportToWorldPoint(new Vector3(1f, 1f, depth));
            Assert.That(min.x, Is.LessThanOrEqualTo(ScreenLayout.View.XMin + Tolerance));
            Assert.That(min.y, Is.LessThanOrEqualTo(ScreenLayout.View.YMin + Tolerance));
            Assert.That(max.x, Is.GreaterThanOrEqualTo(ScreenLayout.View.XMax - Tolerance));
            Assert.That(max.y, Is.GreaterThanOrEqualTo(ScreenLayout.View.YMax - Tolerance));
        }

        private static void AssertBoundsMatch(GridView grid, Area area)
        {
            Bounds bounds = grid.GetComponent<Renderer>().bounds;
            Assert.That(bounds.min.x, Is.EqualTo(area.XMin).Within(Tolerance));
            Assert.That(bounds.min.y, Is.EqualTo(area.YMin).Within(Tolerance));
            Assert.That(bounds.max.x, Is.EqualTo(area.XMax).Within(Tolerance));
            Assert.That(bounds.max.y, Is.EqualTo(area.YMax).Within(Tolerance));
        }
    }
}
