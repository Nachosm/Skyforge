using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A játék összes alkatrésze, az eszközválasztó sorrendjében. Az alkatrészek fejlődési
    /// vonalakat alkotnak; minden pályán a vonal akkor elérhető legfejlettebb tagja választható.
    /// </summary>
    [CreateAssetMenu(menuName = "Skyforge/Part Collection", fileName = "PartCollection")]
    public class PartCollection : ScriptableObject
    {
        [SerializeField] private PartDefinition[] parts;

        public IReadOnlyList<PartDefinition> Parts => parts;

        /// <summary>A pályára vihető alkatrészek.</summary>
        /// <param name="levelIndex">A pálya sorszáma 0-tól.</param>
        public IReadOnlyList<PartDefinition> GetAvailable(int levelIndex, LevelDefinition level) =>
            parts.Where(part => part.IsCurrentAt(levelIndex + 1) && level.Allows(part)).ToArray();

        /// <summary>A pályán először megjelenő, oda is vihető alkatrészek; az induló készlet nem számít újnak.</summary>
        public IReadOnlyList<PartDefinition> GetNew(int levelIndex, LevelDefinition level) => HasFreshToolkit(levelIndex, level)
            ? new PartDefinition[0]
            : parts.Where(part => part.UnlockLevel == levelIndex + 1 && level.Allows(part)).ToArray();

        /// <summary>Egy eszközkészlet első pályája, ahol még minden eszköz új.</summary>
        private bool HasFreshToolkit(int levelIndex, LevelDefinition level) =>
            GetAvailable(levelIndex, level).All(part => part.UnlockLevel == levelIndex + 1);

        /// <summary>Az alkatrész, amelynek ez a továbbfejlesztett változata; null, ha a vonal első tagja.</summary>
        public PartDefinition PredecessorOf(PartDefinition part) => parts.FirstOrDefault(other => other.Upgrade == part);

        /// <summary>Hányadik változat a vonalában, 1-től.</summary>
        public int VersionOf(PartDefinition part)
        {
            int version = 1;
            for (PartDefinition older = PredecessorOf(part); older != null; older = PredecessorOf(older))
            {
                version++;
            }

            return version;
        }

        /// <summary>A pálya újdonságai egy mondatban; üres, ha nincs.</summary>
        public string DescribeNew(int levelIndex, LevelDefinition level)
        {
            if (levelIndex > 0 && HasFreshToolkit(levelIndex, level))
            {
                return Localization.Text("A whole new toolkit, the old parts stay behind", "Teljesen új eszközkészlet, a régi eszközök itt nem használhatók");
            }

            IReadOnlyList<PartDefinition> all = GetNew(levelIndex, level);
            var sentences = new List<string>();
            PartDefinition[] fresh = all.Where(part => PredecessorOf(part) == null).ToArray();
            if (fresh.Length > 0)
            {
                sentences.Add(Localization.Text("New: ", "Új: ") + string.Join(", ", fresh.Select(part => part.DisplayName)));
            }

            PartDefinition[] upgraded = all.Except(fresh).ToArray();
            if (upgraded.Length > 0)
            {
                sentences.Add(Localization.Text("Upgraded: ", "Továbbfejlesztve: ") + string.Join(
                    ", ", upgraded.Select(part => $"{PredecessorOf(part).DisplayName} > {part.DisplayName}")));
            }

            return string.Join("   ", sentences);
        }

        /// <summary>A pálya újdonságainak neve, felsorolva; üres, ha nincs.</summary>
        public string ListNew(int levelIndex, LevelDefinition level) => HasFreshToolkit(levelIndex, level)
            ? Localization.Text("a whole new toolkit", "teljesen új készlet")
            : string.Join(", ", GetNew(levelIndex, level).Select(part => part.DisplayName));

        /// <summary>A pályára mentett készlet, vagy az ajánlott, ha nincs érvényes mentés.</summary>
        public IReadOnlyList<PartDefinition> GetLoadout(int levelIndex, LevelDefinition level)
        {
            IReadOnlyList<PartDefinition> available = GetAvailable(levelIndex, level);
            List<PartDefinition> chosen = GameSession.GetLoadout(levelIndex)
                .Select(id => available.FirstOrDefault(part => part.VisualId == id))
                .Where(part => part != null)
                .Distinct()
                .ToList();
            return Loadout.IsUsable(chosen) ? chosen : level.Parts;
        }
    }
}
