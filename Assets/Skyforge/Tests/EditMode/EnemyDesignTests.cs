using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class EnemyDesignTests
    {
        private static IEnumerable<EnemyDesign> Designs() =>
            AssetDatabase.FindAssets("t:EnemyDesign", new[] { "Assets/Skyforge/Data/Enemies" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<EnemyDesign>);

        [Test]
        public void Designs_AreConnectedStableAndMobile()
        {
            Assert.That(Designs(), Is.Not.Empty);
            foreach (EnemyDesign design in Designs())
            {
                Structure structure = design.CreateStructure();
                Assert.That(structure.FindComponents().Count, Is.EqualTo(1), design.name);

                bool isGrounded = Lift.TargetHeight(structure) <= 0f;
                Assert.That(Drive.TargetSpeed(structure, isGrounded), Is.GreaterThan(0f), design.name);
                if (isGrounded)
                {
                    Assert.That(StructuralLoad.FindOverloaded(structure), Is.Empty, design.name);
                }
            }
        }

        [Test]
        public void GroundEnemies_InOneWave_ArriveFasterFirst()
        {
            var plan = AssetDatabase.LoadAssetAtPath<WavePlan>("Assets/Skyforge/Data/WavePlan.asset");
            Assert.That(plan.Waves.Count, Is.EqualTo(20));
            foreach (Wave<EnemyDesign> wave in plan.Waves)
            {
                Assert.That(wave.Enemies, Is.Not.Empty.And.All.Not.Null);
                float[] speeds = wave.Enemies
                    .Select(design => design.CreateStructure())
                    .Where(structure => Lift.TargetHeight(structure) <= 0f)
                    .Select(structure => Drive.TargetSpeed(structure, true))
                    .ToArray();
                Assert.That(speeds, Is.Ordered.Descending);
            }
        }

        [Test]
        public void DrillsOfTheEnemy_FaceThePlayer()
        {
            foreach (EnemyDesign design in Designs())
            {
                Structure structure = design.CreateStructure();
                Assert.That(
                    structure.Parts.Any(part =>
                        part.Cell.X == structure.LeftmostColumn && part.Stats.Type == PartType.Drill),
                    design.name);
            }
        }
    }
}
