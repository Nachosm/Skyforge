using System.Collections.Generic;

namespace Skyforge.Core
{
    public enum PartOutcome
    {
        Intact,
        Damaged,
        Destroyed
    }

    /// <summary>
    /// Egy szerkezet várható bevetése. A harctér másolatán fut ugyanaz a szimuláció, így a
    /// valódi csatát nem módosítja. Becslés: a később érkező ellenfeleket nem ismeri.
    /// </summary>
    public class LandingPreview
    {
        // Hangolandó értékek, időlépésben: a ledobás utáni rész hossza és a teljes korlát.
        private const int StepsAfterArrival = 100;
        private const int MaxFrames = 400;

        public readonly struct PartTrack
        {
            /// <summary>Az alkatrész mezője az előnézett szerkezetben.</summary>
            public readonly GridCell Cell;
            public readonly PartOutcome Outcome;

            /// <summary>Az alkatrész helye képkockánként; elpusztulás után az utolsó helye.</summary>
            public readonly (float X, float Y)[] Positions;

            public PartTrack(GridCell cell, PartOutcome outcome, (float X, float Y)[] positions)
            {
                Cell = cell;
                Outcome = outcome;
                Positions = positions;
            }
        }

        public IReadOnlyList<PartTrack> Parts { get; }
        public int FrameCount { get; }

        private LandingPreview(IReadOnlyList<PartTrack> parts, int frameCount)
        {
            Parts = parts;
            FrameCount = frameCount;
        }

        /// <param name="pace">A csata jelenlegi tempója; ledobás közben eszerint haladnak a többiek.</param>
        /// <param name="isReinforced">Védett érkezéssel számoljon-e.</param>
        public static LandingPreview Create(BattleSimulation battle, Structure structure, float pace, bool isReinforced = false)
        {
            BattleSimulation simulation = battle.Clone();
            BattleUnit dropped = BattleUnit.Drop(structure.Clone(), isReinforced);
            var parts = new List<StructurePart>(dropped.Structure.Parts);
            simulation.Add(dropped);

            var positions = new Dictionary<StructurePart, (float X, float Y)>();
            UpdatePositions(simulation, positions);
            var tracks = new List<(float X, float Y)>[parts.Count];
            for (int i = 0; i < parts.Count; i++)
            {
                tracks[i] = new List<(float X, float Y)>();
            }

            float battleSteps = 0f;
            int remaining = StepsAfterArrival;
            int frames = 0;
            while (frames < MaxFrames && remaining > 0)
            {
                if (dropped.IsDropping && Contains(simulation, dropped))
                {
                    simulation.StepDrops();
                    battleSteps += pace;
                    if (battleSteps >= 1f)
                    {
                        battleSteps -= 1f;
                        simulation.StepBattle();
                    }
                }
                else
                {
                    simulation.StepBattle();
                    remaining--;
                }

                UpdatePositions(simulation, positions);
                for (int i = 0; i < parts.Count; i++)
                {
                    tracks[i].Add(positions[parts[i]]);
                }

                frames++;
            }

            var result = new List<PartTrack>();
            HashSet<StructurePart> survivors = PartsOf(simulation);
            for (int i = 0; i < parts.Count; i++)
            {
                result.Add(new PartTrack(parts[i].Cell, OutcomeOf(parts[i], survivors), tracks[i].ToArray()));
            }

            return new LandingPreview(result, frames);
        }

        private static PartOutcome OutcomeOf(StructurePart part, HashSet<StructurePart> survivors)
        {
            // A túlterhelt alkatrész úgy törik el, hogy a tartóssága nem fogy el.
            if (part.IsDestroyed || !survivors.Contains(part))
            {
                return PartOutcome.Destroyed;
            }

            return part.Durability < part.Stats.Durability ? PartOutcome.Damaged : PartOutcome.Intact;
        }

        private static bool Contains(BattleSimulation simulation, BattleUnit searched)
        {
            foreach (BattleUnit unit in simulation.Units)
            {
                if (unit == searched)
                {
                    return true;
                }
            }

            return false;
        }

        private static void UpdatePositions(
            BattleSimulation simulation, Dictionary<StructurePart, (float X, float Y)> positions)
        {
            foreach (BattleUnit unit in simulation.Units)
            {
                foreach (StructurePart part in unit.Structure.Parts)
                {
                    positions[part] = (unit.PartX(part), unit.PartY(part));
                }
            }
        }

        private static HashSet<StructurePart> PartsOf(BattleSimulation simulation)
        {
            var parts = new HashSet<StructurePart>();
            foreach (BattleUnit unit in simulation.Units)
            {
                parts.UnionWith(unit.Structure.Parts);
            }

            return parts;
        }
    }
}
