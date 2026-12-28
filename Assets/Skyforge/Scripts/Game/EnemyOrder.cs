using Skyforge.Core;

namespace Skyforge.Game
{
    /// <summary>Egy érkező ellenfél: a terve és a csomagja.</summary>
    public readonly struct EnemyOrder
    {
        public EnemyDesign Design { get; }
        public Cargo Cargo { get; }

        public EnemyOrder(EnemyDesign design, Cargo cargo)
        {
            Design = design;
            Cargo = cargo;
        }

        /// <summary>A terv neve, zárójelben a csomagéval.</summary>
        public string DisplayName =>
            Cargo == Cargo.None ? Design.DisplayName : $"{Design.DisplayName} ({CargoTexts.NameOf(Cargo)})";
    }
}
