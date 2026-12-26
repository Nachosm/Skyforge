using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using UnityEditor;

namespace Skyforge.Tests
{
    public class ProjectSetupTests
    {
        [Test]
        public void GridSizes_MatchSpecification()
        {
            Assert.That(GameRules.BuildColumns, Is.EqualTo(6));
            Assert.That(GameRules.BuildRows, Is.EqualTo(8));
            Assert.That(GameRules.BattleColumns, Is.EqualTo(32));
            Assert.That(GameRules.BattleRows, Is.EqualTo(8));
        }

        // A szimuláció csak akkor marad determinisztikus és az előnézethez
        // külön példányban futtatható, ha nem függ a Unity motortól.
        [Test]
        public void CoreAssembly_DoesNotReferenceUnity()
        {
            var unityReferences = typeof(GameRules).Assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .Where(name => name.StartsWith("UnityEngine") || name.StartsWith("UnityEditor"));

            Assert.That(unityReferences, Is.Empty);
        }

        [Test]
        public void ProductName_IsSkyforge()
        {
            Assert.That(PlayerSettings.productName, Is.EqualTo("Skyforge"));
        }
    }
}
