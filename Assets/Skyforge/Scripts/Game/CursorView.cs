using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Keret azon a mezőn, ahová a leeresztett alkatrész esne: zöld, ha lehet, piros, ha nem.</summary>
    public class CursorView : MonoBehaviour
    {
        [SerializeField] private Renderer[] frame;
        [SerializeField] private Material allowedMaterial;
        [SerializeField] private Material blockedMaterial;

        public bool IsAllowed { get; private set; }

        public void Show(Vector2 localPosition, bool isAllowed)
        {
            IsAllowed = isAllowed;
            gameObject.SetActive(true);
            transform.localPosition = new Vector3(localPosition.x, localPosition.y, transform.localPosition.z);
            foreach (Renderer part in frame)
            {
                part.sharedMaterial = isAllowed ? allowedMaterial : blockedMaterial;
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
