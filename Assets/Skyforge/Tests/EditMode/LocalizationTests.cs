using System.Linq;
using NUnit.Framework;
using Skyforge.Game;
using UnityEditor;
using UnityEngine;

namespace Skyforge.Tests
{
    public class LocalizationTests
    {
        private Language original;

        [SetUp]
        public void RememberLanguage() => original = Localization.Current;

        [TearDown]
        public void RestoreLanguage() => Localization.Current = original;

        [Test]
        public void English_IsTheDefault()
        {
            PlayerPrefs.DeleteKey(Localization.Key);
            Assert.That(Localization.Current, Is.EqualTo(Language.English));
            Assert.That(Localization.Text("yes", "igen"), Is.EqualTo("yes"));
        }

        [Test]
        public void ChosenLanguage_IsKeptAndAnnounced()
        {
            int changes = 0;
            void Count() => changes++;
            Localization.Changed += Count;
            Localization.Current = Language.Hungarian;
            Localization.Changed -= Count;
            Assert.That(changes, Is.EqualTo(1));
            Assert.That(Localization.Text("yes", "igen"), Is.EqualTo("igen"));
        }

        [TestCase("displayName", "PartDefinition", "EnemyDesign", "BlueprintDefinition", "LevelDefinition")]
        [TestCase("description", "LevelDefinition")]
        public void EveryAsset_HasBothTexts(string field, params string[] types)
        {
            foreach (string path in types
                .SelectMany(type => AssetDatabase.FindAssets($"t:{type}", new[] { "Assets/Skyforge/Data" }))
                .Select(AssetDatabase.GUIDToAssetPath))
            {
                var asset = new SerializedObject(AssetDatabase.LoadAssetAtPath<ScriptableObject>(path));
                Assert.That(asset.FindProperty($"{field}.english").stringValue, Is.Not.Empty, path);
                Assert.That(asset.FindProperty($"{field}.hungarian").stringValue, Is.Not.Empty, path);
            }
        }
    }
}
