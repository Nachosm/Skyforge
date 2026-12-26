using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy alkatrész egymezőnyi helye a választósávban.</summary>
    public class PartSlotView : MonoBehaviour
    {
        [Tooltip("Az alkatrészt takaró árnyék, amely a töltődéssel lefelé fogy el.")]
        [SerializeField] private Transform cooldownShade;
        [SerializeField] private TextMesh cooldownLabel;

        public PartDefinition Part { get; private set; }
        public bool IsCoolingDown => cooldownShade.gameObject.activeSelf;

        public void Initialize(PartDefinition part, PartVisualLibrary visuals)
        {
            Part = part;
            visuals.Create(part.VisualId, transform, Vector3.zero);
        }

        public void ShowCooldown(Cooldown cooldown)
        {
            cooldownShade.gameObject.SetActive(!cooldown.IsReady);
            cooldownLabel.gameObject.SetActive(!cooldown.IsReady);
            if (cooldown.IsReady)
            {
                return;
            }

            float height = cooldown.RemainingFraction;

            Vector3 scale = cooldownShade.localScale;
            scale.y = height;
            cooldownShade.localScale = scale;

            Vector3 position = cooldownShade.localPosition;
            position.y = (height - 1f) / 2f;
            cooldownShade.localPosition = position;

            cooldownLabel.text = Mathf.CeilToInt(cooldown.Remaining).ToString();
        }
    }
}
