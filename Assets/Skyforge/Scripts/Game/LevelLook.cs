using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A pálya hangulatához színezi az eget és a háttérrétegeket.</summary>
    public class LevelLook : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private BattleRunner battle;
        [SerializeField] private Renderer[] tintedLayers;

        [Tooltip("A talaj és a táj; talaj nélküli pályán nem látszik.")]
        [SerializeField] private GameObject[] landscape;

        [Tooltip("Talaj nélküli pályán ez a háttér.")]
        [SerializeField] private GameObject wormhole;

        private void Start()
        {
            LevelDefinition level = battle.Level;
            wormhole.SetActive(!level.HasGround);
            foreach (GameObject element in landscape)
            {
                element.SetActive(level.HasGround);
            }

            Camera.main.backgroundColor = level.SkyColor;
            foreach (Renderer layer in tintedLayers)
            {
                layer.material.SetColor(BaseColor, level.BackgroundTint);
            }
        }
    }
}
