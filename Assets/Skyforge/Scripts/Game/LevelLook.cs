using System;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A pálya látványvilága: a megfelelő háttérelemek, a pálya színeivel.</summary>
    public class LevelLook : MonoBehaviour
    {
        /// <summary>Egy háttérelem, és hogy hol látszik.</summary>
        [Serializable]
        private struct Element
        {
            public Renderer renderer;

            [Tooltip("Ezekben a látványvilágokban látszik.")]
            public Scenery[] sceneries;

            [Tooltip("Csak akkor látszik, ha a pályának van talaja.")]
            public bool needsGround;

            [Tooltip("A pálya háttérszíne színezi.")]
            public bool isTinted;
        }

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int Tint = Shader.PropertyToID("_Tint");

        [SerializeField] private BattleRunner battle;
        [SerializeField] private Element[] elements;

        [Tooltip("A technikai világok anyahajója.")]
        [SerializeField] private GameObject mothership;

        [Tooltip("A varázsvilágban ez a felhőgálya az anyahajó.")]
        [SerializeField] private GameObject cloudGalleon;

        private void Start()
        {
            LevelDefinition level = battle.Level;
            mothership.SetActive(level.Toolkit == Toolkit.Technology);
            cloudGalleon.SetActive(level.Toolkit == Toolkit.Magic);
            Camera.main.backgroundColor = level.SkyColor;
            foreach (Element element in elements)
            {
                bool isVisible = element.sceneries.Contains(level.Scenery) && (level.HasGround || !element.needsGround);
                element.renderer.gameObject.SetActive(isVisible);
                if (isVisible && element.isTinted)
                {
                    Material material = element.renderer.material;
                    material.SetColor(material.HasProperty(Tint) ? Tint : BaseColor, level.BackgroundTint);
                }
            }
        }
    }
}
