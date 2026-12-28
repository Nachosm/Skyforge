using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A mentett profilok, legfeljebb három. Mindegyiknek saját haladása és eszközkészletei
    /// vannak; a hangerő és a nyelv közös.
    /// </summary>
    public static class Profiles
    {
        public const int MaxCount = 3;

        /// <summary>A mentések közös előtagja; a tesztek másikat használnak.</summary>
        public static string Root { get; set; } = DefaultRoot;
        public const string DefaultRoot = "Skyforge";

        /// <summary>A kiválasztott profil sorszáma, 0-tól.</summary>
        public static int Current => PlayerPrefs.GetInt($"{Root}.CurrentProfile", 0);
        public static bool HasCurrent => Exists(Current);

        /// <summary>
        /// Az első profil a korábbi, profil nélküli mentést viszi tovább, ezért már egyetlen
        /// teljesített pályától is létezőnek számít.
        /// </summary>
        public static bool Exists(int profile) =>
            PlayerPrefs.HasKey(ExistsKey(profile)) || (profile == 0 && CountCompleted(profile) > 0);

        /// <summary>Kiválasztja a profilt; az üres helyen újat hoz létre.</summary>
        public static void Select(int profile)
        {
            PlayerPrefs.SetInt($"{Root}.CurrentProfile", profile);
            PlayerPrefs.SetInt(ExistsKey(profile), 1);
            PlayerPrefs.Save();
        }

        public static int CountCompleted(int profile)
        {
            int count = 0;
            for (int level = 0; level < GameSession.MaxLevels; level++)
            {
                count += GameSession.IsCompleted(level, profile) ? 1 : 0;
            }

            return count;
        }

        /// <summary>Végleg törli a profil haladását és készleteit; a helye üres lesz.</summary>
        public static void Delete(int profile)
        {
            GameSession.DeleteProgress(profile);
            PlayerPrefs.DeleteKey(ExistsKey(profile));
            PlayerPrefs.Save();
        }

        /// <summary>A profil mentéseinek előtagja.</summary>
        public static string Prefix(int profile) => profile == 0 ? Root : $"{Root}.Profile{profile + 1}";

        private static string ExistsKey(int profile) => $"{Root}.Profile{profile + 1}.Exists";
    }
}
