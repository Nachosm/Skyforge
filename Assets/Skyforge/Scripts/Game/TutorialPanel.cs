using System;
using System.Collections.Generic;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    public enum TutorialKey
    {
        Left,
        Right,
        Up,
        Space,
        Enter,
        Tab
    }

    /// <summary>
    /// A prológus feladattáblája: a teendő, a hozzá tartozó billentyűk rajza, és egy lüktető
    /// keret a képernyő azon része körül, amelyről éppen szó van.
    /// </summary>
    public class TutorialPanel : MonoBehaviour
    {
        // Hangolandó értékek.
        private const int LineLength = 56;
        private const float KeyGap = 0.25f;
        private const float WideKey = 2.6f;
        private const float PressesPerSecond = 0.8f;
        private const float PressDepth = 0.12f;
        private const float FrameThickness = 0.12f;
        private const float FrameMargin = 0.2f;
        private const float FramePulse = 0.14f;

        [SerializeField] private TextMesh stepLabel;
        [SerializeField] private TextMesh taskLabel;
        [SerializeField] private TextMesh hintLabel;

        [Tooltip("A billentyűk jobb széle; innen balra sorakoznak.")]
        [SerializeField] private Transform keyAnchor;

        [Tooltip("Kikapcsolt minta: egy mező széles billentyű Cap, Label és Arrow gyerekkel.")]
        [SerializeField] private Transform keyTemplate;

        [Tooltip("A keret négy oldala: bal, jobb, lent, fent.")]
        [SerializeField] private Transform[] frameSides;
        [SerializeField] private Color taskColor = Color.white;
        [SerializeField] private Color doneColor = Color.green;

        private readonly List<Transform> keys = new List<Transform>();
        private Area? highlight;

        public string Task => taskLabel.text;
        public string Hint => hintLabel.text;

        public void Show(int number, int count, IReadOnlyList<TutorialKey> shownKeys, Area? highlightedArea)
        {
            gameObject.SetActive(true);
            stepLabel.text = Localization.Text($"Training  {number} / {count}", $"Gyakorlás  {number} / {count}");
            highlight = highlightedArea;
            ShowKeys(shownKeys);
            MoveFrame();
        }

        public void SetTexts(string task, string hint, bool isDone)
        {
            taskLabel.text = isDone ? Localization.Text("Well done!", "Remek!") : TextWrap.Wrap(task, LineLength);
            taskLabel.color = isDone ? doneColor : taskColor;
            hintLabel.text = isDone ? string.Empty : TextWrap.Wrap(hint, LineLength);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Update()
        {
            // A billentyűk egymás után „lenyomódnak”, hogy látsszon, mit kell nyomni.
            float turn = Mathf.Repeat(Time.time * PressesPerSecond, 1f) * keys.Count;
            for (int i = 0; i < keys.Count; i++)
            {
                float press = Mathf.Max(0f, Mathf.Sin((turn - i) * Mathf.PI)) * (turn >= i && turn < i + 1 ? 1f : 0f);
                keys[i].localScale = Vector3.one * (1f - PressDepth * press);
            }

            MoveFrame();
        }

        private void ShowKeys(IReadOnlyList<TutorialKey> shownKeys)
        {
            foreach (Transform key in keys)
            {
                Destroy(key.gameObject);
            }

            keys.Clear();
            float right = 0f;
            for (int i = shownKeys.Count - 1; i >= 0; i--)
            {
                float width = ArrowAngle(shownKeys[i]) == null ? WideKey : 1f;
                Transform key = Instantiate(keyTemplate, keyAnchor);
                key.gameObject.SetActive(true);
                key.localPosition = new Vector3(right - width / 2f, 0f, 0f);
                Fill(key, shownKeys[i], width);
                keys.Insert(0, key);
                right -= width + KeyGap;
            }
        }

        private static void Fill(Transform key, TutorialKey name, float width)
        {
            Transform cap = key.Find("Cap");
            cap.localScale = new Vector3(cap.localScale.x + width - 1f, cap.localScale.y, cap.localScale.z);
            Transform face = key.Find("Face");
            face.localScale = new Vector3(face.localScale.x + width - 1f, face.localScale.y, face.localScale.z);
            Transform arrow = key.Find("Arrow");
            float? angle = ArrowAngle(name);
            arrow.gameObject.SetActive(angle != null);
            arrow.localRotation = Quaternion.Euler(0f, 0f, angle ?? 0f);
            key.Find("Label").GetComponent<TextMesh>().text = angle != null ? string.Empty : name.ToString();
        }

        /// <summary>A nyílbillentyűk iránya; a többinél nincs.</summary>
        private static float? ArrowAngle(TutorialKey key) => key switch
        {
            TutorialKey.Left => 180f,
            TutorialKey.Right => 0f,
            TutorialKey.Up => 90f,
            _ => (float?)null
        };

        private void MoveFrame()
        {
            foreach (Transform side in frameSides)
            {
                side.gameObject.SetActive(highlight != null);
            }

            if (!(highlight is Area area))
            {
                return;
            }

            float margin = FrameMargin + FramePulse * (0.5f + 0.5f * Mathf.Sin(Time.time * 5f));
            float width = area.Width + 2f * margin;
            float height = area.Height + 2f * margin;
            Place(frameSides[0], area.XMin - margin, area.CenterY, FrameThickness, height);
            Place(frameSides[1], area.XMax + margin, area.CenterY, FrameThickness, height);
            Place(frameSides[2], area.CenterX, area.YMin - margin, width, FrameThickness);
            Place(frameSides[3], area.CenterX, area.YMax + margin, width, FrameThickness);
        }

        private static void Place(Transform side, float x, float y, float width, float height)
        {
            side.position = new Vector3(x, y, side.position.z);
            side.localScale = new Vector3(width, height, 1f);
        }
    }
}
