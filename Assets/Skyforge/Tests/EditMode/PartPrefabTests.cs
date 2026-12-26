using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Game;
using UnityEditor;
using UnityEngine;

namespace Skyforge.Tests
{
    public class PartPrefabTests
    {
        private static IEnumerable<string> VisualIds() => AssetDatabase
            .FindAssets("t:PartDefinition", new[] { "Assets/Skyforge/Data/Parts" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(path => AssetDatabase.LoadAssetAtPath<PartDefinition>(path).VisualId);

        private static GameObject Create(string visualId) => AssetDatabase
            .LoadAssetAtPath<PartVisualLibrary>("Assets/Skyforge/Data/PartVisualLibrary.asset")
            .Create(visualId, null, Vector3.zero);

        private static Bounds BoundsOf(GameObject visual)
        {
            // Az alaplap minden alkatrésznél egyforma, a formát a többi rész adja.
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>()
                .Where(renderer => renderer.name != "Plate").ToArray();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
            }

            return bounds;
        }

        [Test]
        public void EveryPart_FitsInItsCellAndHasAnOutline()
        {
            foreach (string visualId in VisualIds())
            {
                GameObject visual = Create(visualId);
                Bounds bounds = BoundsOf(visual);
                bool hasOutline = visual.GetComponentsInChildren<Renderer>()
                    .Any(renderer => renderer.sharedMaterials.Any(material => material.shader.name == "Skyforge/Outline"));
                bool isDamagedLook = visual.GetComponent<PartVisual>().IsShownDamaged;
                Object.DestroyImmediate(visual);

                Assert.That(bounds.min.x, Is.GreaterThanOrEqualTo(-0.5f), visualId);
                Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(-0.5f), visualId);
                Assert.That(bounds.max.x, Is.LessThanOrEqualTo(0.5f), visualId);
                Assert.That(bounds.max.y, Is.LessThanOrEqualTo(0.5f), visualId);
                Assert.That(hasOutline, visualId);
                Assert.That(isDamagedLook, Is.False, visualId);
            }
        }

        [TestCase("wheel_small", "wheel_large")]
        [TestCase("rocket_small", "rocket_large")]
        [TestCase("drill_small", "drill_large")]
        public void LargeVariant_IsClearlyBigger(string smallId, string largeId)
        {
            GameObject small = Create(smallId);
            GameObject large = Create(largeId);
            float smallHeight = BoundsOf(small).size.y;
            float largeHeight = BoundsOf(large).size.y;
            Object.DestroyImmediate(small);
            Object.DestroyImmediate(large);
            Assert.That(largeHeight, Is.GreaterThan(smallHeight * 1.3f));
        }
    }
}
