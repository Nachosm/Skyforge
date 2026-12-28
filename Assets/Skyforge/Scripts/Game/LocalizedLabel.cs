using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Állandó felirat, amely a nyelvvel együtt változik.</summary>
    [RequireComponent(typeof(TextMesh))]
    public class LocalizedLabel : MonoBehaviour
    {
        [SerializeField] private LocalizedText text;

        private void OnEnable()
        {
            Localization.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => Localization.Changed -= Refresh;

        private void Refresh() => GetComponent<TextMesh>().text = text.Text;
    }
}
