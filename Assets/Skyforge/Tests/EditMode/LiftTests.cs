using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class LiftTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void TotalMass_IsPositiveEvenForRockets()
        {
            Assert.That(TestParts.Build("rwd").TotalMass, Is.EqualTo(11f));
        }

        [TestCase("w", 0f, TestName = "Kerék: a talajon marad")]
        [TestCase("d", 0f, TestName = "Fúró: a talajon marad")]
        [TestCase("r", 3f, TestName = "Kis rakéta: 1 + 4 / 2")]
        [TestCase("R", 5f, TestName = "Nagy rakéta: 1 + 8 / 2")]
        [TestCase("RR", 7f, TestName = "Két nagy rakéta: a harctér teteje korlátozza")]
        [TestCase("rw", 2f, TestName = "Kis rakéta kis kerékkel")]
        [TestCase("rW", 1f, TestName = "Kis rakéta nagy kerékkel")]
        [TestCase("rd", 1f, TestName = "Kis rakéta kis fúróval: éppen repül")]
        [TestCase("rD", 0f, TestName = "Kis rakéta nagy fúróval: túl nehéz")]
        [TestCase("Rd", 3f, TestName = "Nagy rakéta kis fúróval: egész szintre kerekítve")]
        [TestCase("S", 5f, TestName = "Csészealj önmagában")]
        [TestCase("Sw", 4f, TestName = "Csészealj kis kerékkel")]
        [TestCase("Sd", 3f, TestName = "Csészealj kis fúróval")]
        [TestCase("SS", 5f, TestName = "Két csészealj nem repül magasabban")]
        [TestCase("Srd", 5f, TestName = "Csészealj rakétával és fúróval")]
        public void TargetHeight_FollowsTheSpecification(string row, float expected)
        {
            Assert.That(Lift.TargetHeight(TestParts.Build(row)), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void MoreWeight_LowersTheRocket()
        {
            float light = Lift.TargetHeight(TestParts.Build("R"));
            float heavier = Lift.TargetHeight(TestParts.Build("Rw"));
            float heaviest = Lift.TargetHeight(TestParts.Build("RwW"));
            Assert.That(heavier, Is.LessThanOrEqualTo(light));
            Assert.That(heaviest, Is.LessThan(heavier));
        }

        [Test]
        public void TallStructure_StaysInsideTheBattlefield()
        {
            Assert.That(Lift.TargetHeight(TestParts.Build("R", "R", "R")), Is.EqualTo(5f).Within(Tolerance));
            Assert.That(
                Lift.TargetHeight(TestParts.Build("R", "R", "R", "R", "R", "R", "R", "R")),
                Is.EqualTo(0f));
        }

        [Test]
        public void EmptyRowsBelowTheStructure_DoNotCount()
        {
            Assert.That(Lift.TargetHeight(TestParts.Build("R", ".", ".")), Is.EqualTo(5f).Within(Tolerance));
        }
    }
}
