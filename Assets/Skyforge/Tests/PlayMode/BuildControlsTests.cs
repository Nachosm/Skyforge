using System.Collections;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    /// <summary>A Battle jelenetet szimulált billentyűzettel vezérli.</summary>
    public class BuildControlsTests : KeyboardTestBase
    {
        private BuildController controller;
        private EnemySpawner spawner;

        protected override string SceneName => GameSession.BattleScene;

        protected override void OnSceneLoaded()
        {
            controller = Object.FindFirstObjectByType<BuildController>();

            // Az ellenfeleket a tesztek maguk küldik be.
            spawner = Object.FindFirstObjectByType<EnemySpawner>();
            spawner.enabled = false;
        }

        /// <summary>Leereszti a kiválasztott alkatrészt, a megadott oszlopba viszi és leejti.</summary>
        private IEnumerator DropInto(int column)
        {
            yield return Press(Key.Space);
            Assert.That(controller.IsCarrying);
            while (controller.CarriedColumn != column)
            {
                yield return Press(controller.CarriedColumn < column ? Key.RightArrow : Key.LeftArrow);
            }

            yield return Press(Key.Space);
        }

        private PartType? TypeAt(int x, int y) => controller.Grid.GetPart(new GridCell(x, y))?.Type;

        [UnityTest]
        public IEnumerator Arrows_StepThroughAllPartsAndWrapAround()
        {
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
        public IEnumerator Space_LowersThePartBelowItsSlot_AndArrowsMoveIt()
        {
            var palette = Object.FindFirstObjectByType<PartPalette>();
            Transform grid = GameObject.Find("BuildGrid").transform;

            yield return Press(Key.RightArrow, Key.RightArrow);
            PartDefinition part = controller.SelectedPart;
            int childrenBefore = grid.childCount;

            yield return Press(Key.Space);
            Assert.That(controller.IsCarrying);
            Assert.That(controller.CarriedColumn, Is.EqualTo(2));
            Transform carried = grid.GetChild(childrenBefore);
            Assert.That(carried.position.x, Is.EqualTo(palette.Slots[2].transform.position.x).Within(0.001f));
            Assert.That(carried.position.y, Is.EqualTo(ScreenLayout.CarryHeight).Within(0.001f));

            // A nyilak innentől az alkatrészt viszik, a kiválasztás nem változik.
            yield return Press(Key.RightArrow);
            Assert.That(controller.CarriedColumn, Is.EqualTo(3));
            yield return Press(Enumerable.Repeat(Key.LeftArrow, 9).ToArray());
            Assert.That(controller.CarriedColumn, Is.EqualTo(0));
            yield return Press(Enumerable.Repeat(Key.RightArrow, 9).ToArray());
            Assert.That(controller.CarriedColumn, Is.EqualTo(6));
            Assert.That(controller.SelectedPart, Is.EqualTo(part));
            Assert.That(controller.Grid.PartCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator DroppedPart_FallsToTheLowestFreeCell()
        {
            Transform placed = controller.ActiveSlot.Root;

            yield return DropInto(3);
            Assert.That(controller.IsCarrying, Is.False);
            Assert.That(TypeAt(3, 0), Is.EqualTo(PartType.Wheel));

            yield return Press(Key.RightArrow, Key.RightArrow);
            yield return DropInto(3);
            Assert.That(TypeAt(3, 1), Is.EqualTo(PartType.Rocket));

            yield return new WaitForSeconds(0.6f);
            Assert.That(placed.GetChild(0).localPosition.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(placed.GetChild(1).localPosition.y, Is.EqualTo(1f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator UnconnectedColumn_IsRefusedAndThePartStaysInHand()
        {
            yield return DropInto(0);
            yield return Press(Key.RightArrow);
            yield return DropInto(2);

            Assert.That(controller.Grid.PartCount, Is.EqualTo(1));
            Assert.That(controller.IsCarrying);
            Assert.That(Object.FindFirstObjectByType<CursorView>().IsAllowed, Is.False);
            Assert.That(CoolingDownParts(), Is.EqualTo(new[] { "wheel_small" }));

            yield return Press(Key.LeftArrow);
            Assert.That(Object.FindFirstObjectByType<CursorView>().IsAllowed);
            yield return Press(Key.Space);
            Assert.That(TypeAt(1, 0), Is.EqualTo(PartType.Wheel));
        }

        [UnityTest]
        public IEnumerator UpArrow_PutsThePartBackWithoutCooldown()
        {
            Transform grid = GameObject.Find("BuildGrid").transform;
            int childrenBefore = grid.childCount;

            yield return Press(Key.Space, Key.UpArrow);
            Assert.That(controller.IsCarrying, Is.False);
            Assert.That(grid.childCount, Is.EqualTo(childrenBefore));
            Assert.That(CoolingDownParts(), Is.Empty);

            // A Backspace is visszateszi; a lehetőséget felirat jelzi.
            Assert.That(GameObject.Find("PutBackHint"), Is.Null);
            yield return Press(Key.Space);
            Assert.That(GameObject.Find("PutBackHint"), Is.Not.Null);
            yield return Press(Key.Backspace);
            Assert.That(controller.IsCarrying, Is.False);
            Assert.That(CoolingDownParts(), Is.Empty);
        }

        [UnityTest]
        public IEnumerator Cooldown_BlocksOnlyThePartThatWasPlaced()
        {
            yield return DropInto(0);
            Assert.That(CoolingDownParts(), Is.EqualTo(new[] { "wheel_small" }));

            // A kis kerék még töltődik, nem ereszthető le.
            yield return Press(Key.Space);
            Assert.That(controller.IsCarrying, Is.False);

            // A nagy kerék közben is használható.
            yield return Press(Key.RightArrow);
            yield return DropInto(0);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(2));

            // A kis kerék a saját ideje után újra használható, a nagy kerék még nem.
            yield return Press(Key.LeftArrow);
            yield return new WaitForSeconds(controller.SelectedPart.Stats.Cooldown);
            Assert.That(CoolingDownParts(), Is.EqualTo(new[] { "wheel_large" }));
            yield return DropInto(0);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator Enter_DropsTheStructureWhichLandsAndDrivesOff()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            Transform placed = controller.ActiveSlot.Root;

            // Üres rácsnál nincs mit bevetni.
            yield return Press(Key.Enter);
            Assert.That(battle.Simulation.Units, Is.Empty);

            yield return DropInto(3);
            yield return Press(Key.RightArrow);
            yield return DropInto(3);
            Transform wheel = placed.GetChild(0);
            float startX = wheel.position.x;

            yield return Press(Key.Enter);
            Assert.That(controller.Grid.PartCount, Is.EqualTo(0));
            Assert.That(placed.childCount, Is.EqualTo(0));
            BattleUnit unit = battle.Simulation.Units.Single();
            Assert.That(unit.Structure.Parts.Count, Is.EqualTo(2));

            // Függőlegesen, az építés helyéről indul.
            yield return new WaitForSeconds(0.25f);
            Assert.That(wheel.position.x, Is.EqualTo(startX).Within(0.001f));
            Assert.That(wheel.position.y, Is.LessThan(ScreenLayout.Build.YMin).And.GreaterThan(0f));

            yield return new WaitForSeconds(3.5f);
            Assert.That(unit.IsOnGround);
            Assert.That(wheel.position.y, Is.EqualTo(0f).Within(0.001f));
            Assert.That(wheel.position.x, Is.GreaterThan(startX + 1f));
        }

        [UnityTest]
        public IEnumerator TwoStructures_AreBuiltAndDeployedIndependently()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var slotsView = Object.FindFirstObjectByType<BuildSlotsView>();
            BuildSlot first = controller.ActiveSlot;

            // Az elsőbe kis kerék, a másodikba nagy kerék és kis rakéta.
            yield return DropInto(0);
            Assert.That(slotsView.MiniaturePartCount, Is.EqualTo(1), "a szerkesztett hely kis képén is látszik");
            yield return Press(Key.Tab, Key.RightArrow);
            Assert.That(slotsView.MiniaturePartCount, Is.EqualTo(0));
            BuildSlot second = controller.ActiveSlot;
            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(second.Grid.PartCount, Is.EqualTo(0));
            Assert.That(first.Root.lossyScale.x, Is.LessThan(1f), "a háttérben lévő építmény kicsiben látszik");
            yield return DropInto(5);
            yield return Press(Key.RightArrow);
            yield return DropInto(5);
            Assert.That(first.Grid.PartCount, Is.EqualTo(1));
            Assert.That(second.Grid.PartCount, Is.EqualTo(2));
            Assert.That(slotsView.MiniaturePartCount, Is.EqualTo(2));

            // A második bevetése az elsőt nem érinti.
            yield return Press(Key.Enter);
            Assert.That(second.Grid.PartCount, Is.EqualTo(0));
            Assert.That(slotsView.MiniaturePartCount, Is.EqualTo(0));
            Assert.That(first.Grid.PartCount, Is.EqualTo(1));
            Assert.That(battle.Simulation.Units.Single().Structure.Parts.Count, Is.EqualTo(2));

            // Körbeváltva az első a nagy rácson folytatható és bevethető.
            yield return Press(Key.DownArrow, Key.DownArrow);
            Assert.That(controller.ActiveSlot, Is.SameAs(first));
            Assert.That(first.Root.lossyScale.x, Is.EqualTo(1f).Within(0.001f));
            yield return Press(Key.Enter);
            Assert.That(battle.Simulation.Units.Count, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator PerfectBuild_IsHighlightedAndStrengthensTheDeployedUnit()
        {
            var list = Object.FindFirstObjectByType<BlueprintListView>();
            var battle = Object.FindFirstObjectByType<BattleRunner>();

            // Kosfej: két kerék, elöl fúró. A kerekek mérete tetszőleges.
            yield return DropInto(1);
            yield return Press(Key.RightArrow);
            yield return DropInto(2);
            Assert.That(list.Matched, Is.Null);
            yield return Press(Key.RightArrow, Key.RightArrow, Key.RightArrow);
            float normalAttack = controller.SelectedPart.Stats.Attack;
            yield return DropInto(3);
            Assert.That(list.Matched?.DisplayName, Is.EqualTo("Ram Head"));

            yield return Press(Key.Enter);
            StructurePart drill = battle.Simulation.Units.Single().Structure.GetPart(new GridCell(3, 0));
            Assert.That(drill.Stats.Attack, Is.GreaterThan(normalAttack * 1.1f));
            Assert.That(Object.FindFirstObjectByType<CaptainView>().Message, Does.Contain("Ram Head"));
            Assert.That(list.Matched, Is.Null);
        }

        [UnityTest]
        public IEnumerator WrongArrangement_GetsNoBonus()
        {
            var list = Object.FindFirstObjectByType<BlueprintListView>();
            var battle = Object.FindFirstObjectByType<BattleRunner>();

            // Ugyanazok az alkatrészek, de a fúró hátul van.
            yield return DropInto(2);
            yield return Press(Key.RightArrow);
            yield return DropInto(3);
            yield return Press(Key.RightArrow, Key.RightArrow, Key.RightArrow);
            float normalAttack = controller.SelectedPart.Stats.Attack;
            yield return DropInto(1);
            Assert.That(list.Matched, Is.Null);

            yield return Press(Key.Enter);
            StructurePart drill = battle.Simulation.Units.Single().Structure.GetPart(new GridCell(1, 0));
            Assert.That(drill.Stats.Attack, Is.EqualTo(normalAttack));
        }

        [UnityTest]
        public IEnumerator T10_DamageAndDestruction_AreVisible()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            BattleUnit enemy = spawner.Spawn(spawner.Schedule.NextEnemies[0]);
            StructurePart[] parts = enemy.Structure.Parts.ToArray();
            PartVisual[] visuals = battle.GetComponentsInChildren<PartVisual>();
            Assert.That(visuals.Any(visual => visual.IsShownDamaged), Is.False);

            parts[0].TakeDamage(1f);
            yield return null;
            Assert.That(visuals.Count(visual => visual.IsShownDamaged), Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<ShardBurst>(FindObjectsSortMode.None).Length, Is.EqualTo(1));

            // A hajtás nélküli fúró rövid idő után felrobban.
            yield return Press(Key.LeftArrow, Key.LeftArrow);
            yield return DropInto(3);
            yield return Press(Key.Enter);
            yield return new WaitUntil(() => battle.Simulation.Units.All(unit => unit.Heading == Heading.Left));
            yield return null;
            Assert.That(
                Object.FindObjectsByType<ShardBurst>(FindObjectsSortMode.None)
                    .Any(burst => burst.transform.position.x < 10f));
        }

        [UnityTest]
        public IEnumerator Victory_IsShownAndSpoken()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var status = Object.FindFirstObjectByType<BattleStatusView>();
            battle.DeclareVictory();
            yield return null;
            yield return null;
            GameObject message = status.transform.Find("GameOver").gameObject;
            Assert.That(message.activeSelf);
            Assert.That(message.GetComponent<TextMesh>().text, Does.StartWith("Level complete"));
            Assert.That(battle.IsOver);
        }

        [UnityTest]
        public IEnumerator GroundMovesAndMothershipReactsToDamage()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var ship = Object.FindFirstObjectByType<MothershipView>();
            float start = battle.TravelledDistance;
            yield return new WaitForSeconds(0.5f);
            Assert.That(battle.TravelledDistance, Is.GreaterThan(start + 0.5f));
            Assert.That(ship.IsShaking, Is.False);

            battle.Simulation.Mothership.TakeDamage(5f);
            yield return null;
            yield return null;
            Assert.That(ship.IsShaking);
        }

        [UnityTest]
        public IEnumerator Defeat_BreaksTheMothershipApart()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var ship = Object.FindFirstObjectByType<MothershipView>();
            battle.Simulation.Mothership.TakeDamage(Mothership.MaxHealth);
            yield return null;
            Assert.That(ship.IsBroken, Is.False, "előbb robbanások rázzák");
            yield return new WaitForSeconds(2f);
            Assert.That(ship.IsBroken);
            Assert.That(ship.HasDeparted, Is.False);
        }

        [UnityTest]
        public IEnumerator Victory_SendsTheMothershipOffTheScreen()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var ship = Object.FindFirstObjectByType<MothershipView>();
            battle.DeclareVictory();
            yield return new WaitForSeconds(0.3f);
            Assert.That(ship.HasDeparted, Is.False);
            yield return new WaitForSeconds(4f);
            Assert.That(ship.HasDeparted);
            Assert.That(ship.IsBroken, Is.False);
        }

        [UnityTest]
        public IEnumerator Music_MovesOnToTheNextTrack()
        {
            var music = Object.FindFirstObjectByType<MusicPlayer>();
            Assert.That(music.TrackIndex, Is.EqualTo(0));
            music.Play(1);
            yield return null;
            Assert.That(music.TrackIndex, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Pickups_AreCollectedAndHelp()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var supplies = Object.FindFirstObjectByType<SupplyController>();
            Mothership mothership = battle.Simulation.Mothership;
            mothership.TakeDamage(40f);
            supplies.Send(PickupType.Repair, 0);
            supplies.Send(PickupType.FastBuild, 0);
            yield return null;
            Assert.That(supplies.VisibleCount, Is.EqualTo(2));

            yield return DropInto(6);
            yield return Press(Key.Enter);
            Time.timeScale = 6f;
            float limit = Time.time + 60f;
            yield return new WaitUntil(() => supplies.VisibleCount == 0 || Time.time > limit);
            Time.timeScale = 1f;
            Assert.That(mothership.Health, Is.EqualTo(Mothership.MaxHealth - 40f + BattleSimulation.RepairAmount));
            Assert.That(controller.Workshop.FastBuildSeconds, Is.GreaterThan(0f));

            // A gyors gyártás alatt a cooldown a névleges idő fele alatt lejár.
            controller.Apply(Cargo.FastBuild);
            yield return Press(Key.RightArrow);
            float cooldown = controller.SelectedPart.Stats.Cooldown;
            yield return DropInto(0);
            Assert.That(CoolingDownParts(), Does.Contain("wheel_large"));
            yield return new WaitForSeconds(cooldown / 2f);
            Assert.That(CoolingDownParts(), Does.Not.Contain("wheel_large"));
        }

        [UnityTest]
        public IEnumerator Escape_PausesTheBattleAndTheBuilding()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var pause = Object.FindFirstObjectByType<PauseMenu>();
            Assert.That(pause.IsPaused, Is.False);

            yield return Press(Key.Escape);
            Assert.That(pause.IsPaused);
            float distance = battle.TravelledDistance;
            yield return Press(Key.DownArrow, Key.UpArrow);
            Assert.That(battle.TravelledDistance, Is.EqualTo(distance));
            Assert.That(controller.ActiveSlotIndex, Is.EqualTo(0), "a le nyíl most a menüt vezérli");

            yield return Press(Key.Escape);
            Assert.That(pause.IsPaused, Is.False);
            yield return new WaitForSeconds(0.1f);
            Assert.That(battle.TravelledDistance, Is.GreaterThan(distance));
        }

        [UnityTest]
        public IEnumerator KnockedOutEnemy_ExplodesAtTheEdge()
        {
            // Egy már összecsapott ellenfél, amely éppen kifelé repül a jobb szélen.
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            BattleUnit enemy = spawner.Spawn(spawner.Schedule.NextEnemies[0]);
            enemy.HasFought = true;
            enemy.VelocityX = 3f;
            yield return new WaitUntil(() => battle.Simulation.Units.Count == 0);
            yield return null;
            Assert.That(
                Object.FindObjectsByType<ShardBurst>(FindObjectsSortMode.None)
                    .Any(burst => burst.transform.position.x > ScreenLayout.Battle.XMax));
        }

        [UnityTest]
        public IEnumerator M_MutesTheSounds()
        {
            var sounds = Object.FindFirstObjectByType<SoundPlayer>();
            Assert.That(sounds.IsMuted, Is.False);
            yield return Press(Key.M);
            Assert.That(sounds.IsMuted);
            yield return Press(Key.M);
            Assert.That(sounds.IsMuted, Is.False);
        }

        [UnityTest]
        public IEnumerator SwitchingSlots_KeepsTheCarriedPart()
        {
            yield return Press(Key.Space, Key.Tab);
            Assert.That(controller.IsCarrying);
            yield return Press(Key.Space);
            Assert.That(controller.ActiveSlotIndex, Is.EqualTo(1));
            Assert.That(controller.Grid.PartCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Enemy_ArrivesMirroredFromTheRightAndFightsTheOwnUnit()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            BattleUnit enemy = spawner.Spawn(spawner.Schedule.NextEnemies[0]);
            StructurePart[] enemyParts = enemy.Structure.Parts.ToArray();
            Transform[] visuals = battle.transform.Cast<Transform>().ToArray();
            Assert.That(visuals.Length, Is.EqualTo(enemyParts.Length));
            Assert.That(visuals.All(visual => visual.localScale.x < 0f), "balra néznek");
            Assert.That(visuals.All(visual => visual.position.x > ScreenLayout.Battle.XMax));

            yield return Press(Key.RightArrow);
            yield return DropInto(3);
            yield return Press(Key.Enter);
            StructurePart ownWheel = battle.Simulation.Units.Single(unit => unit.Heading == Heading.Right).Structure.Parts[0];
            float untouched = ownWheel.Durability;

            Time.timeScale = 8f;
            yield return new WaitForSeconds(32f);
            Assert.That(enemyParts.Any(part => part.Durability < part.Stats.Durability), "az ellenfél sérült");
            Assert.That(ownWheel.Durability, Is.LessThan(untouched));
        }

        [UnityTest]
        public IEnumerator T07_Preview_AppearsWhileTheBattleGoesOn()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var preview = Object.FindFirstObjectByType<LandingPreviewView>();
            BattleUnit enemy = spawner.Spawn(spawner.Schedule.NextEnemies[0]);
            float enemyStart = enemy.X;
            Assert.That(preview.GhostCount, Is.EqualTo(0));

            // Az előnézet magától, a leeresztéskor megjelenik.
            yield return Press(Key.Space);
            Assert.That(preview.GhostCount, Is.EqualTo(1));
            yield return new WaitForSeconds(1.5f);
            Assert.That(enemy.X, Is.LessThan(enemyStart));
            Assert.That(battle.Simulation.Units.Single(), Is.SameAs(enemy));
            Assert.That(CoolingDownParts(), Is.Empty);

            // Követi a rácsot: két beépített alkatrész, majd bevetés után semmi.
            yield return Press(Key.Space, Key.RightArrow);
            yield return DropInto(0);
            Assert.That(preview.GhostCount, Is.EqualTo(2));
            yield return Press(Key.Enter);
            Assert.That(preview.GhostCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator PreviewSummary_TellsTheLevelWeightAndOutcome()
        {
            var preview = Object.FindFirstObjectByType<LandingPreviewView>();
            Assert.That(preview.Summary, Is.Empty);

            yield return Press(Key.Space);
            Assert.That(preview.Summary, Does.Contain("Altitude 1").And.Contain("Weight: 2").And.Contain("undamaged"));
            yield return Press(Key.UpArrow, Key.RightArrow, Key.RightArrow, Key.Space);
            Assert.That(preview.Summary, Does.Contain("Altitude 4").And.Contain("Weight: -4"));
            yield return Press(Key.UpArrow, Key.RightArrow, Key.RightArrow, Key.Space);
            Assert.That(preview.Summary, Does.Contain("1 part will break"));
        }

        [UnityTest]
        public IEnumerator Language_ChangesEveryLabelOfTheBattle()
        {
            string TextOf(string name) => GameObject.Find(name).GetComponent<TextMesh>().text;
            string Blueprint() => Object.FindFirstObjectByType<BlueprintListView>()
                .GetComponentsInChildren<TextMesh>()[0].text;
            yield return null;
            Assert.That(TextOf("SlotHeading"), Is.EqualTo("Builds"));
            Assert.That(Blueprint(), Does.StartWith("Ram Head"));

            Localization.Current = Language.Hungarian;
            yield return null;
            Assert.That(TextOf("SlotHeading"), Is.EqualTo("Építmények"));
            Assert.That(TextOf("WaveLabel"), Does.Contain("hullám"));
            Assert.That(TextOf("Health"), Does.StartWith("Anyahajó"));
            Assert.That(TextOf("PaceLabel"), Does.StartWith("Tempó"));
            Assert.That(Blueprint(), Does.StartWith("Kosfej"));
        }

        [UnityTest]
        public IEnumerator Battle_RunsSlowlyAtTheStart()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            Assert.That(battle.Pace, Is.EqualTo(battle.Level.StartPace).Within(0.01f));
            float start = Time.time;
            yield return new WaitForSeconds(1f);
            Assert.That(battle.Simulation.Time / (Time.time - start), Is.InRange(0.3f, 0.42f));
        }

        [UnityTest]
        public IEnumerator Pace_JumpsAfterTheBreakAndIsAnnounced()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var pace = Object.FindFirstObjectByType<PaceView>();
            spawner.enabled = true;
            yield return null;
            float start = battle.Pace;
            while (spawner.Schedule.Phase != WavePhase.Break)
            {
                spawner.Schedule.Tick(0.5f, 0f, false);
            }

            yield return null;
            Assert.That(battle.Pace, Is.EqualTo(start), "a szünetben még a régi tempó van");
            Assert.That(pace.IsBannerVisible, Is.False);

            Time.timeScale = 10f;
            yield return new WaitUntil(() => battle.Pace > start);
            Time.timeScale = 1f;
            yield return null;
            Assert.That(pace.IsBannerVisible);
            Assert.That(battle.Stage, Is.EqualTo(1));
            Assert.That(battle.StageCount, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator NextWave_IsForecastWithTimeDirectionAndHeight()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var forecast = Object.FindFirstObjectByType<WaveForecastView>();
            var captain = Object.FindFirstObjectByType<CaptainView>();
            spawner.enabled = true;
            yield return null;
            string label = GameObject.Find("WaveLabel").GetComponent<TextMesh>().text;
            Assert.That(label, Does.StartWith("Wave 1 / 6").And.EndsWith(" s"));

            Time.timeScale = 5f;
            yield return new WaitUntil(() => forecast.IsWarning && captain.Message.Contains("Drill cart"));
            Assert.That(battle.Simulation.Units, Is.Empty);
            Assert.That(captain.Message, Does.Contain("Drill cart"));
            Assert.That(forecast.Markers.Count, Is.EqualTo(1));
            Vector3 marker = forecast.Markers[0].transform.position;
            Assert.That(marker.x, Is.GreaterThan(ScreenLayout.Battle.XMax));
            Assert.That(marker.y, Is.EqualTo(0f));

            yield return new WaitUntil(() => spawner.Schedule.LaunchedWaves == 1);
            yield return null;
            Assert.That(battle.Simulation.Units.Count, Is.EqualTo(1));
            Assert.That(spawner.Schedule.NextWaveNumber, Is.EqualTo(2));
            Assert.That(forecast.IsWarning, Is.False);
        }

        [UnityTest]
        public IEnumerator Forecast_MarksEveryStoreyOfTheEnemies()
        {
            // Az 1. pálya utolsó hulláma: légi támadó a 3 magasságban és egy háromszintes torony.
            var forecast = Object.FindFirstObjectByType<WaveForecastView>();
            while (spawner.Schedule.NextWaveNumber < spawner.Schedule.WaveCount)
            {
                spawner.Schedule.Tick(0.5f, 0.5f, false);
            }

            yield return null;
            Assert.That(
                forecast.Markers.Select(marker => marker.transform.position.y),
                Is.EquivalentTo(new[] { 0f, 1f, 2f, 3f }));
        }

        [UnityTest]
        public IEnumerator EnemyDamage_IsShownAboveItAndWhenItBreaksThrough()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var labels = Object.FindFirstObjectByType<EnemyLabels>();
            BattleUnit enemy = spawner.Spawn(spawner.Schedule.NextEnemies[0]);
            string damage = $"-{enemy.BreakthroughDamage:0}";
            yield return null;
            Assert.That(labels.Texts.Single(), Does.StartWith(damage));

            enemy.Push(-ScreenLayout.Battle.Width - 5f, 0f);
            yield return new WaitUntil(() => battle.Simulation.Units.Count == 0);
            yield return null;
            Assert.That(labels.LastPopup, Does.StartWith(damage));
            Assert.That(labels.Texts, Is.Empty);
            Assert.That(
                battle.Simulation.Mothership.Health,
                Is.EqualTo(Mothership.MaxHealth - enemy.BreakthroughDamage).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator ArrivingThreats_LockTheGridAndSlowTheCooldowns()
        {
            var labels = Object.FindFirstObjectByType<EnemyLabels>();
            var view = Object.FindFirstObjectByType<WorkshopView>();
            var captain = Object.FindFirstObjectByType<CaptainView>();
            EnemyDesign design = spawner.Schedule.NextEnemies[0].Design;
            BattleUnit enemy = spawner.Spawn(new EnemyOrder(design, Cargo.GridLock));
            yield return null;
            Assert.That(labels.Texts.Single(), Does.Contain("Grid lock"));
            Assert.That(view.IsLockVisible, Is.False);

            enemy.Push(-ScreenLayout.Battle.Width - 5f, 0f);
            yield return new WaitUntil(() => controller.Workshop.LockedRows > 0);
            yield return null;
            yield return null;
            Assert.That(view.IsLockVisible);
            Assert.That(captain.Message, Does.Contain("upstairs"));

            yield return DropInto(3);
            Assert.That(TypeAt(3, 0), Is.Null);
            Assert.That(TypeAt(3, Workshop.RowsPerLock), Is.EqualTo(PartType.Wheel));

            // A zár lejártakor az építmény és a látványa is leesik.
            Time.timeScale = 10f;
            yield return new WaitUntil(() => controller.Workshop.LockedRows == 0);
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.5f);
            Assert.That(TypeAt(3, 0), Is.EqualTo(PartType.Wheel));
            Assert.That(controller.ActiveSlot.Root.GetChild(0).localPosition.y, Is.EqualTo(0f).Within(0.001f));

            controller.Apply(Cargo.CooldownJam);
            yield return null;
            Assert.That(view.Effects, Does.Contain("Cooldown jam"));
        }

        [UnityTest]
        public IEnumerator EveryCargo_HasACrateAndAName()
        {
            EnemyDesign design = spawner.Schedule.NextEnemies[0].Design;
            var labels = Object.FindFirstObjectByType<EnemyLabels>();
            foreach (Cargo cargo in System.Enum.GetValues(typeof(Cargo)))
            {
                if (cargo != Cargo.None)
                {
                    BattleUnit enemy = spawner.Spawn(new EnemyOrder(design, cargo));
                    Assert.That(enemy.Cargos, Is.EqualTo(new[] { cargo }));
                }
            }

            yield return null;
            Assert.That(labels.Texts, Is.Unique);
            Assert.That(labels.Texts.All(text => text.Contains("<color")));
        }

        [UnityTest]
        public IEnumerator Captain_ReportsTheBreakthrough()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var captain = Object.FindFirstObjectByType<CaptainView>();
            yield return null;
            string before = captain.Message;
            battle.Simulation.Mothership.TakeDamage(5f);
            yield return null;
            yield return null;
            Assert.That(captain.Message, Is.Not.EqualTo(before).And.Not.Empty);
            string first = captain.Message;

            // A következő áttörésnél más mondat jön.
            battle.Simulation.Mothership.TakeDamage(5f);
            yield return null;
            yield return null;
            Assert.That(captain.Message, Is.Not.EqualTo(first).And.Not.Empty);
        }

        [UnityTest]
        public IEnumerator DestroyedMothership_EndsTheGame_AndRRestartsIt()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var status = Object.FindFirstObjectByType<BattleStatusView>();
            GameObject message = status.transform.Find("GameOver").gameObject;
            yield return null;
            Assert.That(message.activeSelf, Is.False);

            battle.Simulation.Mothership.TakeDamage(Mothership.MaxHealth);
            yield return null;
            Assert.That(message.activeSelf);
            yield return Press(Key.Space);
            Assert.That(controller.IsCarrying, Is.False, "a játék végén nem lehet építeni");

            yield return Press(Key.R);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<BattleRunner>().IsOver, Is.False);
        }

        private static string[] CoolingDownParts() =>
            Object.FindFirstObjectByType<PartPalette>().Slots
                .Where(slot => slot.IsCoolingDown)
                .Select(slot => slot.Part.VisualId)
                .ToArray();
    }
}
