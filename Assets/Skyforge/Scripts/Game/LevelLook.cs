using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A pálya hangulatához színezi az eget és a háttérrétegeket.</summary>
    public class LevelLook : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int Tint = Shader.PropertyToID("_Tint");

        [SerializeField] private BattleRunner battle;
        [SerializeField] private Renderer[] tintedLayers;

        [Tooltip("A talaj és a táj; talaj nélküli pályán nem látszik.")]
        [SerializeField] private GameObject[] landscape;

        [Tooltip("Talaj nélküli pályán ez a háttér.")]
        [SerializeField] private Renderer wormhole;

        private void Start()
        {
            LevelDefinition level = battle.Level;
            wormhole.gameObject.SetActive(!level.HasGround);
            wormhole.material.SetColor(Tint, level.BackgroundTint);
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
