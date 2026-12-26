using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Egy alkatrész helye a választósávban.</summary>
    public class PartSlotView : MonoBehaviour
    {
        [SerializeField] private Transform visualAnchor;
        [SerializeField] private TextMesh keyLabel;
        [SerializeField] private TextMesh nameLabel;
        [SerializeField] private GameObject highlight;

        public PartDefinition Part { get; private set; }
        public bool IsSelected => highlight.activeSelf;

        public void Initialize(PartDefinition part, PartVisualLibrary visuals)
        {
            Part = part;
            keyLabel.text = ((int)part.Type + 1).ToString();
            nameLabel.text = part.DisplayName;
            visuals.Create(part.VisualId, visualAnchor, Vector3.zero);
        }

        public void SetSelected(bool selected) => highlight.SetActive(selected);
    }
}
