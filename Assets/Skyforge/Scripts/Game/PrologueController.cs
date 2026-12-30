using System;
using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A gyakorlópálya: lépésenként tanítja az irányítást. Minden lépés egy teendő, amelyet a
    /// játékosnak valóban el kell végeznie; a végén két könnyű hullám következik.
    /// </summary>
    public class PrologueController : MonoBehaviour
    {
        private class Step
        {
            public CaptainLine Line;
            public Func<string> Task;
            public TutorialKey[] Keys = Array.Empty<TutorialKey>();
            public Area? Highlight;
            public Action Begin;
            public Func<bool> IsDone;

            /// <summary>Segítség, ha a játékos elakadt; elhagyható.</summary>
            public Func<string> Hint;
        }

        // Hangolandó értékek.
        private const float SecondsBetweenSteps = 1.3f;
        private const float SecondsBeforeRetry = 1.5f;
        private const float SecondsBeforeRepair = 2.5f;
        private const float EnemyHeadStart = 7f;
        private const int CrateRow = 0;

        private static readonly Area FirstBlueprint = new Area(13f, 15.8f, 18.6f, 18.4f);
        private static readonly Area SecondBlueprint = new Area(19.3f, 15.8f, 24.9f, 18.4f);
        private static readonly Area PartInfo = new Area(-0.5f, 16.7f, 12.6f, 18.4f);
        private static readonly Area Slots = new Area(14.4f, 11.6f, 21.9f, 15f);
        private static readonly Area HullLabel = new Area(25.8f, 17.4f, 31.5f, 18.5f);
        private static readonly Area AltitudeNumbers = new Area(-1.4f, -0.5f, -0.6f, 7.5f);

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private SupplyController supplies;
        [SerializeField] private BuildController builder;
        [SerializeField] private CaptainView captain;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private TutorialPanel panel;

        [Header("Gyakorló ellenfelek")]
        [SerializeField] private EnemyDesign groundTarget;
        [SerializeField] private EnemyDesign flyingTarget;

        private Step[] steps;
        private float doneTime;
        private float damagedTime;
        private bool isDone;

        private PartDefinition firstPart;
        private bool hasCarried;
        private int partsBefore;
        private int firstSlot;
        private bool hasCollected;
        private bool isTargetMissed;
        private bool hasMissed;
        private EnemyDesign target;
        private float retryTime;

        /// <summary>A jelenlegi lépés, 0-tól.</summary>
        public int StepIndex { get; private set; }
        public int StepCount => steps.Length;
        public bool IsWaitingForPlayer => !isDone;

        private void Start()
        {
            enabled = battle.IsPrologue;
            if (!enabled)
            {
                panel.Hide();
                return;
            }

            spawner.IsHeld = true;
            battle.Simulation.PickupCollected += _ => hasCollected = true;
            battle.Simulation.BrokeThrough += _ => isTargetMissed = hasMissed = true;
            steps = CreateSteps();
            BeginStep(0);
        }

        private Step[] CreateSteps() => new[]
        {
            new Step
            {
                Line = CaptainLine.PrologueWelcome,
                Task = () => Localization.Text(
                    "The workshop is above, the battlefield below. Press Enter to begin.",
                    "Fent van a műhely, lent a harctér. Nyomj Entert a kezdéshez."),
                Keys = new[] { TutorialKey.Enter },
                IsDone = () => builder.IsDeployPressed
            },
            new Step
            {
                Line = CaptainLine.PrologueChoose,
                Task = () => Localization.Text(
                    "Choose another part with the left and right arrows.",
                    "Válassz másik alkatrészt a bal és a jobb nyíllal."),
                Keys = new[] { TutorialKey.Left, TutorialKey.Right },
                Highlight = PartInfo,
                Begin = () => firstPart = builder.SelectedPart,
                IsDone = () => builder.SelectedPart != firstPart
            },
            new Step
            {
                Line = CaptainLine.ProloguePickUp,
                Task = () => Localization.Text(
                    "Go to the small wheel, then press Space to pick it up.",
                    "Lépj a kis kerékre, majd a Space billentyűvel vedd fel."),
                Keys = new[] { TutorialKey.Left, TutorialKey.Right, TutorialKey.Space },
                Highlight = ScreenLayout.Palette,
                IsDone = () => builder.IsCarrying && IsWheel(builder.SelectedPart),
                Hint = () => builder.IsCarrying
                    ? Localization.Text("This is not a wheel. Put it back with the up arrow.", "Ez nem kerék. Tedd vissza a fel nyíllal.")
                    : string.Empty
            },
            new Step
            {
                Line = CaptainLine.ProloguePutBack,
                Task = () => Localization.Text(
                    "Put the part back with the up arrow or Backspace.",
                    "Tedd vissza az alkatrészt a fel nyíllal vagy a Backspace billentyűvel."),
                Keys = new[] { TutorialKey.Up },
                Highlight = CarryArea,
                Begin = () =>
                {
                    hasCarried = builder.IsCarrying;
                    partsBefore = builder.Grid.PartCount;
                },
                IsDone = HasPutBack,
                Hint = () => builder.IsCarrying
                    ? string.Empty
                    : Localization.Text("Pick up a part first with Space.", "Előbb vegyél fel egy alkatrészt a Space billentyűvel.")
            },
            new Step
            {
                Line = CaptainLine.PrologueFirstPart,
                Task = () => Localization.Text(
                    "Space picks up the wheel, the arrows move it, Space drops it.",
                    "A Space felveszi a kereket, a nyilak viszik, a Space ledobja."),
                Keys = new[] { TutorialKey.Space, TutorialKey.Left, TutorialKey.Right, TutorialKey.Space },
                Highlight = ScreenLayout.Build,
                Begin = () => partsBefore = builder.Grid.PartCount,
                IsDone = () => builder.Grid.PartCount > partsBefore
            },
            new Step
            {
                Line = CaptainLine.PrologueCart,
                Task = () => Localization.Text(
                    "Copy the blueprint: wheel, wheel and a drill on the right, side by side.",
                    "Másold le a tervrajzot: két kerék, tőlük jobbra egy fúró, szorosan egymás mellett."),
                Keys = new[] { TutorialKey.Space, TutorialKey.Left, TutorialKey.Right },
                Highlight = FirstBlueprint,
                IsDone = () => HasBuilt(0),
                Hint = DescribeWrongBuild
            },
            new Step
            {
                Line = CaptainLine.PrologueDeploy,
                Task = () => Localization.Text(
                    "Press Enter to send your cart into battle.",
                    "Nyomj Entert, és küldd csatába a kocsidat."),
                Keys = new[] { TutorialKey.Enter },
                Highlight = ScreenLayout.Build,
                Begin = () => SendTarget(groundTarget),
                IsDone = HasOwnVehicle
            },
            new Step
            {
                Line = CaptainLine.PrologueFight,
                Task = () => Localization.Text(
                    "Stop the enemy before it reaches the left edge! Build another cart if you need one.",
                    "Állítsd meg az ellenfelet, mielőtt a bal szélre ér! Ha kell, építs még egy kocsit."),
                Highlight = HullLabel,
                IsDone = IsTargetDestroyed,
                Hint = DescribeMiss
            },
            new Step
            {
                Line = CaptainLine.PrologueFly,
                Task = () => Localization.Text(
                    "Build the second blueprint: rocket, rocket and a drill on the right.",
                    "Építsd meg a második tervrajzot: két rakéta, tőlük jobbra egy fúró."),
                Keys = new[] { TutorialKey.Space, TutorialKey.Left, TutorialKey.Right },
                Highlight = SecondBlueprint,
                IsDone = () => HasBuilt(1),
                Hint = DescribeWrongBuild
            },
            new Step
            {
                Line = CaptainLine.PrologueAltitude,
                Task = () => Localization.Text(
                    "The enemy flies at altitude 4, and so will your ship. Launch it with Enter and stop the enemy!",
                    "Az ellenfél a 4. szinten repül, a te géped is oda száll. Indítsd Enterrel, és állítsd meg!"),
                Keys = new[] { TutorialKey.Enter },
                Highlight = AltitudeNumbers,
                Begin = () => SendTarget(flyingTarget),
                IsDone = IsTargetDestroyed,
                Hint = DescribeMiss
            },
            new Step
            {
                Line = CaptainLine.PrologueSlots,
                Task = () => Localization.Text(
                    "Switch to the next build with Tab or the down arrow.",
                    "Válts a következő építményre a Tab billentyűvel vagy a le nyíllal."),
                Keys = new[] { TutorialKey.Tab },
                Highlight = Slots,
                Begin = () => firstSlot = builder.ActiveSlotIndex,
                IsDone = () => builder.ActiveSlotIndex != firstSlot
            },
            new Step
            {
                Line = CaptainLine.PrologueCrate,
                Task = () => Localization.Text(
                    "Collect the crate: build anything on wheels and send it with Enter.",
                    "Szedd fel a ládát: építs bármit kerekekre, és küldd el Enterrel."),
                Keys = new[] { TutorialKey.Space, TutorialKey.Enter },
                Begin = () => hasCollected = false,
                IsDone = HasCollectedCrate
            },
            new Step
            {
                Line = CaptainLine.PrologueExam,
                Task = () => Localization.Text(
                    "Stop both waves! Build before they arrive: cart for the ground, rockets for altitude 4.",
                    "Állítsd meg mindkét hullámot! Építs előre: kocsit a földre, rakétásat a 4. szintre."),
                Begin = () => spawner.IsHeld = false,
                IsDone = () => false
            }
        };

        private static Area CarryArea => new Area(
            ScreenLayout.Build.XMin, ScreenLayout.CarryHeight - 0.5f, ScreenLayout.Build.XMax, ScreenLayout.CarryHeight + 0.5f);

        private void BeginStep(int index)
        {
            StepIndex = index;
            isDone = false;
            hasMissed = false;
            Step step = steps[index];
            step.Begin?.Invoke();

            // Az első lépést a pálya nyitómondata magyarázza.
            if (index > 0)
            {
                captain.Explain(step.Line);
            }

            panel.Show(index + 1, steps.Length, step.Keys, step.Highlight);
            ShowTexts();
        }

        private void Update()
        {
            if (battle.IsOver)
            {
                panel.Hide();
                return;
            }

            if (Time.timeScale <= 0f)
            {
                return;
            }

            KeepShipAlive();
            if (!isDone && steps[StepIndex].IsDone())
            {
                isDone = true;
                doneTime = 0f;
                sounds.Play(Sound.Supply);
            }

            ShowTexts();
            if (isDone)
            {
                doneTime += Time.deltaTime;
                if (doneTime >= SecondsBetweenSteps)
                {
                    BeginStep(StepIndex + 1);
                }
            }
        }

        private void ShowTexts()
        {
            Step step = steps[StepIndex];
            panel.SetTexts(step.Task(), step.Hint?.Invoke() ?? string.Empty, isDone);
        }

        /// <summary>A gyakorlás alatt az anyahajó nem pusztulhat el: a találat után megjavul.</summary>
        private void KeepShipAlive()
        {
            Mothership ship = battle.Simulation.Mothership;
            damagedTime = ship.Health < Mothership.MaxHealth ? damagedTime + Time.deltaTime : 0f;
            if (damagedTime >= SecondsBeforeRepair)
            {
                ship.Repair(Mothership.MaxHealth);
            }
        }

        private static bool IsWheel(PartDefinition part) => part.Type == PartType.Wheel;

        private bool HasPutBack()
        {
            bool wasCarried = hasCarried;
            hasCarried = builder.IsCarrying;
            int parts = builder.Grid.PartCount;
            bool wasDropped = parts != partsBefore;
            partsBefore = parts;
            return wasCarried && !hasCarried && !wasDropped;
        }

        private bool HasBuilt(int blueprint) =>
            builder.Grid.PartCount > 0 &&
            battle.Level.Blueprints[blueprint].Blueprint.Matches(builder.Grid.CreateStructure());

        private string DescribeWrongBuild() => builder.Grid.PartCount >= 3
            ? Localization.Text(
                "This is not the blueprint. Send it away with Enter and start again.",
                "Ez nem a tervrajz. Küldd el Enterrel, és kezdd újra.")
            : string.Empty;

        private string DescribeMiss() => hasMissed
            ? Localization.Text(
                "It got through and damaged our ship. We repaired it: try again!",
                "Átjutott, és megsebezte a hajónkat. Megjavítottuk: próbáld újra!")
            : string.Empty;

        private bool HasOwnVehicle() => battle.Simulation.Units.Any(unit => unit.Heading == Heading.Right);
        private bool HasEnemy() => battle.Simulation.Units.Any(unit => unit.Heading == Heading.Left);

        private void SendTarget(EnemyDesign design)
        {
            target = design;
            retryTime = 0f;
            isTargetMissed = false;
            spawner.Spawn(new EnemyOrder(design, Cargo.None)).Push(-EnemyHeadStart, 0f);
        }

        /// <summary>Aki átjut, helyette új ellenfél jön, amíg egyet meg nem állít a játékos.</summary>
        private bool IsTargetDestroyed()
        {
            if (HasEnemy())
            {
                return false;
            }

            if (!isTargetMissed)
            {
                return true;
            }

            retryTime += Time.deltaTime;
            if (retryTime >= SecondsBeforeRetry)
            {
                SendTarget(target);
            }

            return false;
        }

        private bool HasCollectedCrate()
        {
            if (!hasCollected && battle.Simulation.Pickups.Count == 0)
            {
                supplies.Send(PickupType.Repair, CrateRow);
                captain.Explain(CaptainLine.PrologueCrate);
            }

            return hasCollected;
        }
    }
}
