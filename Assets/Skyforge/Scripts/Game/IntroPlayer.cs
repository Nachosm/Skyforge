using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>
    /// A játék bevezető filmje: elmesélt jelenetek egymás után, felirattal. A legelső alkalommal
    /// előbb nyelvet kell választani; a végén a gyakorlópálya indul.
    /// </summary>
    public class IntroPlayer : MonoBehaviour
    {
        /// <summary>Egy elmesélt jelenet.</summary>
        [Serializable]
        private struct Shot
        {
            public GameObject stage;
            public LocalizedText text;
            public AudioClip englishClip;
            public AudioClip hungarianClip;

            public AudioClip Clip => Localization.Current == Language.Hungarian ? hungarianClip : englishClip;
        }

        // Hangolandó értékek.
        private const float SilenceBefore = 0.7f;
        private const float SilenceAfter = 1.4f;
        private const float FadeSeconds = 0.6f;
        private const int SubtitleLength = 64;
        private const float FrameSpeed = 60f;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Shot[] shots;
        [SerializeField] private InputActionAsset controls;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private AudioSource voice;
        [SerializeField] private TextMesh subtitle;
        [SerializeField] private TextMesh skipLabel;

        [Tooltip("Az egész képet takaró fekete lap az átmenetekhez.")]
        [SerializeField] private Renderer curtain;

        [Header("Nyelvválasztás a legelső indításkor")]
        [SerializeField] private GameObject languagePage;
        [SerializeField] private TextMesh englishLabel;
        [SerializeField] private TextMesh hungarianLabel;

        [Tooltip("A kiválasztott nyelv mögött áll, és átcsúszik a másikra.")]
        [SerializeField] private Transform languageFrame;
        [SerializeField] private Color selectedColor = Color.green;
        [SerializeField] private Color normalColor = Color.white;

        private InputActionMap actions;
        private MaterialPropertyBlock block;
        private float shotTime;
        private float shotSeconds;
        private bool hasSpoken;
        private bool isLeaving;

        public bool IsChoosingLanguage => languagePage.activeSelf;

        /// <summary>A most játszott jelenet, 0-tól; nyelvválasztás közben −1.</summary>
        public int ShotIndex { get; private set; } = -1;
        public int ShotCount => shots.Length;
        public string Subtitle => subtitle.text;

        private void Start()
        {
            actions = controls.FindActionMap("Menu", throwIfNotFound: true);
            actions.Enable();
            block = new MaterialPropertyBlock();
            foreach (Shot shot in shots)
            {
                shot.stage.SetActive(false);
            }

            subtitle.text = string.Empty;
            skipLabel.text = string.Empty;
            languagePage.SetActive(!GameSession.IsPrologueFinished);
            ShowCurtain(0f);
            if (!IsChoosingLanguage)
            {
                BeginShot(0);
            }
        }

        private void Update()
        {
            if (isLeaving)
            {
                return;
            }

            if (IsChoosingLanguage)
            {
                ChooseLanguage();
                return;
            }

            if (Pressed("Back"))
            {
                Leave();
                return;
            }

            PlayShot();
        }

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        private void ChooseLanguage()
        {
            if (Pressed("Left")) SetLanguage(Language.English);
            if (Pressed("Right")) SetLanguage(Language.Hungarian);
            bool isHungarian = Localization.Current == Language.Hungarian;
            englishLabel.color = isHungarian ? normalColor : selectedColor;
            hungarianLabel.color = isHungarian ? selectedColor : normalColor;
            Vector3 place = languageFrame.localPosition;
            place.x = (isHungarian ? hungarianLabel : englishLabel).transform.localPosition.x;
            languageFrame.localPosition = Vector3.MoveTowards(languageFrame.localPosition, place, FrameSpeed * Time.deltaTime);
            if (Pressed("Select"))
            {
                sounds.Play(Sound.Place);
                languagePage.SetActive(false);
                BeginShot(0);
            }
        }

        private void SetLanguage(Language language)
        {
            if (Localization.Current != language)
            {
                Localization.Current = language;
                sounds.Play(Sound.Select);
            }
        }

        private void BeginShot(int index)
        {
            if (ShotIndex >= 0)
            {
                shots[ShotIndex].stage.SetActive(false);
            }

            ShotIndex = index;
            shotTime = 0f;
            hasSpoken = false;
            shotSeconds = SilenceBefore + shots[index].Clip.length + SilenceAfter;
            shots[index].stage.SetActive(true);
            subtitle.text = string.Empty;
            skipLabel.text = Localization.Text("Esc: skip", "Esc: átugrás");
            ShowCurtain(1f);
        }

        private void PlayShot()
        {
            shotTime += Time.deltaTime;
            Shot shot = shots[ShotIndex];
            voice.volume = AudioLevels.Get(AudioChannel.Voice);
            if (!hasSpoken && shotTime >= SilenceBefore)
            {
                hasSpoken = true;
                subtitle.text = TextWrap.Wrap(shot.text.Text, SubtitleLength);
                voice.clip = shot.Clip;
                voice.Play();
            }

            float fromEdge = Mathf.Min(shotTime, shotSeconds - shotTime);
            ShowCurtain(1f - Mathf.Clamp01(fromEdge / FadeSeconds));
            if (shotTime < shotSeconds)
            {
                return;
            }

            if (ShotIndex + 1 < shots.Length)
            {
                BeginShot(ShotIndex + 1);
            }
            else
            {
                Leave();
            }
        }

        private void Leave()
        {
            isLeaving = true;
            voice.Stop();
            GameSession.StartPrologue();
        }

        private void ShowCurtain(float opacity)
        {
            block.SetColor(BaseColor, new Color(0f, 0f, 0f, opacity));
            curtain.SetPropertyBlock(block);
            curtain.gameObject.SetActive(opacity > 0f);
        }
    }
}
