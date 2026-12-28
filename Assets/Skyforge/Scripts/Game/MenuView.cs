using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>Egy menüpont. A feliratok minden képkockában frissülnek.</summary>
    public class MenuItem
    {
        public Func<string> Label;

        /// <summary>Állítható menüpontnál az érték, külön oszlopban: „-  50%  +”.</summary>
        public Func<string> Value;

        /// <summary>A kijelölt menüponthoz tartozó magyarázat; elhagyható.</summary>
        public Func<string> Detail;
        public Action Select;

        /// <summary>Hamis esetén a menüpont halvány, és nem választható; elhagyható.</summary>
        public Func<bool> IsAvailable;

        /// <summary>Állítható menüpontnál a bal (−1) és jobb (+1) nyíl.</summary>
        public Action<int> Adjust;
    }

    /// <summary>Billentyűzettel és egérrel is kezelhető, egyoszlopos menü.</summary>
    public class MenuView : MonoBehaviour
    {
        [SerializeField] private InputActionAsset controls;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private TextMesh detailLabel;

        [Tooltip("Kikapcsolt minta; az első menüpont helyén.")]
        [SerializeField] private TextMesh itemTemplate;

        [Tooltip("Kikapcsolt minta az állítható menüpontok értékéhez, az első sorban.")]
        [SerializeField] private TextMesh valueTemplate;
        [SerializeField, Min(0.1f)] private float lineHeight = 1.25f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color selectedColor = Color.green;
        [SerializeField] private Color unavailableColor = Color.gray;
        [SerializeField] private Color selectedUnavailableColor = Color.red;

        // Ennyi sor fér ki teljes méretben; több sornál a betűk és a sorközök arányosan kisebbek.
        private const float FullSizeLines = 5.5f;

        private readonly List<TextMesh> labels = new List<TextMesh>();
        private readonly List<TextMesh> values = new List<TextMesh>();
        private IReadOnlyList<MenuItem> items = Array.Empty<MenuItem>();
        private InputActionMap actions;
        private Action back;
        private Func<string> describeTitle;
        private int openedFrame;
        private float compactness = 1f;
        private Vector2 lastPointer;

        public bool IsOpen => gameObject.activeSelf;
        public string Title => titleLabel.text;
        public int SelectedIndex { get; private set; }
        public string SelectedLabel => items[SelectedIndex].Label();
        public string SelectedValue => items[SelectedIndex].Value();

        /// <summary>Az érték helye a képernyő síkjában; a bal fele csökkent, a jobb növel.</summary>
        public Bounds GetValueBounds(int index) => values[index].GetComponent<Renderer>().bounds;

        /// <param name="onBack">Escape hatására fut; elhagyható.</param>
        public void Open(Func<string> title, IReadOnlyList<MenuItem> menuItems, Action onBack = null, int selectedIndex = 0)
        {
            gameObject.SetActive(true);
            actions ??= controls.FindActionMap("Menu", throwIfNotFound: true);
            actions.Enable();
            describeTitle = title;
            items = menuItems;
            compactness = Mathf.Min(1f, FullSizeLines / items.Count);
            back = onBack;
            SelectedIndex = selectedIndex;

            // Az a billentyű, amely megnyitotta, itt már ne számítson.
            openedFrame = Time.frameCount;
            Rebuild(labels, itemTemplate);
            Rebuild(values, valueTemplate);

            Refresh();
        }

        private void Rebuild(List<TextMesh> lines, TextMesh template)
        {
            foreach (TextMesh line in lines)
            {
                Destroy(line.gameObject);
            }

            lines.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                TextMesh line = Instantiate(template, template.transform.parent);
                line.transform.localPosition += Vector3.down * (i * lineHeight * compactness);
                line.transform.localScale *= Mathf.Lerp(0.5f, 1f, compactness);
                line.gameObject.SetActive(true);
                lines.Add(line);
            }
        }

        public void Close() => gameObject.SetActive(false);

        private void Update()
        {
            if (Time.frameCount > openedFrame)
            {
                HandleInput();
            }

            if (IsOpen)
            {
                Refresh();
            }
        }

        private void HandleInput()
        {
            if (Pressed("Up")) MoveSelection(-1);
            if (Pressed("Down")) MoveSelection(1);

            MenuItem selected = items[SelectedIndex];
            if (Pressed("Left")) Adjust(selected, -1);
            if (Pressed("Right")) Adjust(selected, 1);

            if (Pressed("Back"))
            {
                back?.Invoke();
            }
            else if (Pressed("Select"))
            {
                Activate(selected);
            }
            else
            {
                HandlePointer();
            }
        }

        private void HandlePointer()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            Vector2 pointer = mouse.position.ReadValue();
            bool hasMoved = pointer != lastPointer;
            lastPointer = pointer;
            bool isClicked = mouse.leftButton.wasPressedThisFrame;
            if (!hasMoved && !isClicked)
            {
                return;
            }

            Vector2 position = Camera.main.ScreenToWorldPoint(pointer);
            for (int i = 0; i < labels.Count; i++)
            {
                bool isOnValue = items[i].Value != null && IsOver(GetValueBounds(i), position);
                if (!isOnValue && !IsOver(labels[i].GetComponent<Renderer>().bounds, position))
                {
                    continue;
                }

                SelectedIndex = i;
                if (isClicked && isOnValue)
                {
                    Adjust(items[i], position.x < GetValueBounds(i).center.x ? -1 : 1);
                }
                else if (isClicked)
                {
                    Activate(items[i]);
                }

                return;
            }
        }

        private bool IsOver(Bounds bounds, Vector2 position) =>
            Mathf.Abs(position.y - bounds.center.y) <= lineHeight * compactness / 2f &&
            position.x >= bounds.min.x && position.x <= bounds.max.x;

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        private void MoveSelection(int direction)
        {
            SelectedIndex = (SelectedIndex + direction + items.Count) % items.Count;
            sounds.Play(Sound.Select);
        }

        private void Adjust(MenuItem item, int direction)
        {
            if (item.Adjust != null)
            {
                item.Adjust(direction);
                sounds.Play(Sound.Select);
            }
        }

        private void Activate(MenuItem item)
        {
            if (!IsAvailable(item))
            {
                sounds.Play(Sound.Warning);
            }
            else if (item.Select != null)
            {
                sounds.Play(Sound.Place);
                item.Select();
            }
        }

        private static bool IsAvailable(MenuItem item) => item.IsAvailable?.Invoke() ?? true;

        private Color ColorOf(int index)
        {
            bool isSelected = index == SelectedIndex;
            return IsAvailable(items[index])
                ? isSelected ? selectedColor : normalColor
                : isSelected ? selectedUnavailableColor : unavailableColor;
        }

        private void Refresh()
        {
            for (int i = 0; i < items.Count; i++)
            {
                labels[i].text = items[i].Label();
                values[i].text = items[i].Value?.Invoke() ?? string.Empty;
                labels[i].color = values[i].color = ColorOf(i);
            }

            titleLabel.text = describeTitle();
            detailLabel.text = items[SelectedIndex].Detail?.Invoke() ?? string.Empty;
        }
    }
}
