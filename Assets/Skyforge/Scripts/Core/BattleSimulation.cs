using System;
using System.Collections.Generic;
using System.Globalization;

namespace Skyforge.Core
{
    /// <summary>A harctér összes egysége, fix időlépéssel léptetve.</summary>
    public class BattleSimulation
    {
        private readonly List<BattleUnit> units = new List<BattleUnit>();
        private readonly Action<string> log;
        private int stepCount;

        /// <param name="log">Az események naplózója; elhagyható, például az előnézetnél.</param>
        public BattleSimulation(Action<string> log = null) => this.log = log;

        public IReadOnlyList<BattleUnit> Units => units;

        /// <summary>A szimuláció kezdete óta eltelt idő másodpercben.</summary>
        public float Time => stepCount * GameRules.FixedTimeStep;

        public void Add(BattleUnit unit) => units.Add(unit);

        /// <summary>Egy <see cref="GameRules.FixedTimeStep"/> hosszú időlépés.</summary>
        public void Step()
        {
            stepCount++;
            foreach (BattleUnit unit in units)
            {
                unit.Step(GameRules.FixedTimeStep);
            }

            units.RemoveAll(unit =>
            {
                if (!unit.HasLeftBattlefield)
                {
                    return false;
                }

                string side = unit.Heading == Heading.Right ? "jobb" : "bal";
                string time = Time.ToString("0.00", CultureInfo.InvariantCulture);
                log?.Invoke($"[{time} s] Egy {unit.Structure.Parts.Count} alkatrészes egység elhagyta a harcteret a {side} oldalon.");
                return true;
            });
        }
    }
}
