using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A boszorkány pályájának vége: a megkímélt boszorkány visszatér, kaput nyit a saját
    /// univerzumunkba, és az anyahajó azon át távozik.
    /// </summary>
    public class HomewardView : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float OpeningSeconds = 0.9f;
        private const float TravelSeconds = 3f;
        private const float ShipSizeInPortal = 0.25f;
        private const float BobHeight = 0.2f;
        private const float ArrivalSpeed = 9f;
        private const float FlashSize = 1.25f;
        private static readonly Vector3 PlaceBesidePortal = new Vector3(-6.5f, -0.6f, -1f);

        [SerializeField] private BattleRunner battle;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("Az anyahajó mozgó teste; a kapuhoz érve eltűnik.")]
        [SerializeField] private Transform shipBody;
        [SerializeField] private Transform portal;

        private Vector3 portalScale;
        private Vector3 shipStart;
        private Transform host;
        private float openTime;
        private float flash;

        public bool IsPortalOpen => portal.gameObject.activeSelf;

        /// <summary>Az anyahajó átért a kapun.</summary>
        public bool HasShipLeft { get; private set; }

        private void Start()
        {
            portalScale = portal.localScale;
            portal.gameObject.SetActive(false);
            enabled = battle.Level.OpensPortalHome;
        }

        private void LateUpdate()
        {
            if (!battle.IsWon)
            {
                return;
            }

            if (host == null)
            {
                portal.gameObject.SetActive(true);
                host = Instantiate(battle.Level.DistantBoss, transform).transform;
                host.position = portal.position + PlaceBesidePortal + Vector3.right * 14f;
                shipStart = shipBody.position;
                sounds.Play(Sound.Supply);
            }

            openTime += Time.deltaTime;
            flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime);
            portal.localScale = portalScale *
                (Mathf.SmoothStep(0f, 1f, openTime / OpeningSeconds) * Mathf.Lerp(1f, FlashSize, flash));
            Vector3 place = portal.position + PlaceBesidePortal + Vector3.up * (Mathf.Sin(Time.time * 1.7f) * BobHeight);
            host.position = Vector3.MoveTowards(host.position, place, ArrivalSpeed * Time.deltaTime);

            if (HasShipLeft)
            {
                return;
            }

            // A szokásos távozás helyett ívben a kapuba repül, és közben egyre kisebb.
            float progress = Mathf.SmoothStep(0f, 1f, openTime / TravelSeconds);
            shipBody.position = Vector3.Lerp(shipStart, portal.position + Vector3.back, progress);
            shipBody.localScale = Vector3.one * Mathf.Lerp(1f, ShipSizeInPortal, progress * progress);
            if (progress >= 1f)
            {
                HasShipLeft = true;
                flash = 1f;
                shipBody.gameObject.SetActive(false);
            }
        }
    }
}
