using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A pálya hangulatához színezi az eget és a háttérrétegeket.</summary>
    public class LevelLook : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private BattleRunner battle;
        [SerializeField] private Renderer[] tintedLayers;

        private void Start()
        {
            LevelDefinition level = battle.Level;
            Camera.main.backgroundColor = level.SkyColor;
            foreach (Renderer layer in tintedLayers)
            {
                layer.material.SetColor(BaseColor, level.BackgroundTint);
            }
        }
    }
}
