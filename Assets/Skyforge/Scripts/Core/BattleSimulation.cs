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

            ResolveGroundContact();
            RemoveUnitsThatLeft();
        }

        /// <summary>
        /// A becsapódás és a túlterhelés törései. Időlépésenként egy töréshullám van: a leváló
        /// részek leesnek, és földet éréskor újra ellenőrizzük őket, így az omlás fokozatos.
        /// Minden hullám legalább egy alkatrészt elpusztít, ezért az omlás biztosan véget ér.
        /// </summary>
        private void ResolveGroundContact()
        {
            for (int i = units.Count - 1; i >= 0; i--)
            {
                BattleUnit unit = units[i];
                if (!unit.IsOnGround)
                {
                    continue;
                }

                string cause = "Becsapódás";
                List<StructurePart> destroyed = Landing.ApplyDamage(unit.Structure, unit.ImpactSpeed);
                if (destroyed.Count == 0)
                {
                    cause = "Túlterhelés";
                    destroyed = StructuralLoad.FindOverloaded(unit.Structure);
                }

                if (destroyed.Count == 0)
                {
                    continue;
                }

                List<BattleUnit> pieces = unit.BreakApart(destroyed);
                units.RemoveAt(i);
                units.InsertRange(i, pieces);
                Log($"{cause} miatt eltört {destroyed.Count} alkatrész, {pieces.Count} rész maradt.");
            }
        }

        private void RemoveUnitsThatLeft()
        {
            units.RemoveAll(unit =>
            {
                if (!unit.HasLeftBattlefield)
                {
                    return false;
                }

                string side = unit.Heading == Heading.Right ? "jobb" : "bal";
                Log($"Egy {unit.Structure.Parts.Count} alkatrészes egység elhagyta a harcteret a {side} oldalon.");
                return true;
            });
        }

        private void Log(string message) =>
            log?.Invoke($"[{Time.ToString("0.00", CultureInfo.InvariantCulture)} s] {message}");
    }
}
