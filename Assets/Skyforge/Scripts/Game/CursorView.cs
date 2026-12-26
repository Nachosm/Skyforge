using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Az építési kurzor kerete; a színe jelzi, hogy a mezőre lehet-e építeni.</summary>
    public class CursorView : MonoBehaviour
    {
        [SerializeField] private Renderer[] frame;
        [SerializeField] private Material allowedMaterial;
        [SerializeField] private Material blockedMaterial;

        public void Show(Vector2 localPosition, bool canPlace)
        {
            transform.localPosition = new Vector3(localPosition.x, localPosition.y, transform.localPosition.z);
            foreach (Renderer part in frame)
            {
                part.sharedMaterial = canPlace ? allowedMaterial : blockedMaterial;
            }
        }
    }
}
