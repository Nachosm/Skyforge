using UnityEngine;

namespace Skyforge.Game
{
    public enum CursorState
    {
        /// <summary>A kiválasztott alkatrész most beépíthető.</summary>
        Allowed,

        /// <summary>A mező jó, de a kiválasztott alkatrész még töltődik.</summary>
        Waiting,

        /// <summary>Erre a mezőre nem lehet építeni.</summary>
        Blocked
    }

    /// <summary>Az építési kurzor kerete; a színe jelzi, hogy lehet-e építeni.</summary>
    public class CursorView : MonoBehaviour
    {
        [SerializeField] private Renderer[] frame;
        [SerializeField] private Material allowedMaterial;
        [SerializeField] private Material waitingMaterial;
        [SerializeField] private Material blockedMaterial;

        public CursorState State { get; private set; }

        public void Show(Vector2 localPosition, CursorState state)
        {
            State = state;
            transform.localPosition = new Vector3(localPosition.x, localPosition.y, transform.localPosition.z);

            Material material = state switch
            {
                CursorState.Allowed => allowedMaterial,
                CursorState.Waiting => waitingMaterial,
                _ => blockedMaterial
            };

            foreach (Renderer part in frame)
            {
                part.sharedMaterial = material;
            }
        }
    }
}
