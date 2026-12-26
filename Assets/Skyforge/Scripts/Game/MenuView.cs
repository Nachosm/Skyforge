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

        /// <summary>A kijelölt menüponthoz tartozó magyarázat; elhagyható.</summary>
        public Func<string> Detail;
        public Action Select;

        /// <summary>Állítható menüpontnál a bal (−1) és jobb (+1) nyíl.</summary>
        public Action<int> Adjust;
    }

    /// <summary>Billentyűzettel és egérrel is kezelhető, egyoszlopos menü.</summary>
    public class MenuView : MonoBehaviour
    {
        private const float LineHeight = 1.25f;

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private TextMesh titleLabel;
        [SerializeField] private TextMesh detailLabel;

        [Tooltip("Kikapcsolt minta; az első menüpont helyén.")]
        [SerializeField] private TextMesh itemTemplate;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color selectedColor = Color.green;

        private readonly List<TextMesh> labels = new List<TextMesh>();
        private IReadOnlyList<MenuItem> items = Array.Empty<MenuItem>();
        private InputActionMap actions;
        private Action back;
        private int openedFrame;
        private Vector2 lastPointer;

        public bool IsOpen => gameObject.activeSelf;
        public string Title => titleLabel.text;
        public int SelectedIndex { get; private set; }
        public string SelectedLabel => items[SelectedIndex].Label();

        /// <param name="onBack">Escape hatására fut; elhagyható.</param>
        public void Open(string title, IReadOnlyList<MenuItem> menuItems, Action onBack = null, int selectedIndex = 0)
        {
            gameObject.SetActive(true);
            actions ??= controls.FindActionMap("Menu", throwIfNotFound: true);
            actions.Enable();
            titleLabel.text = title;
            items = menuItems;
            back = onBack;
            SelectedIndex = selectedIndex;

            // Az a billentyű, amely megnyitotta, itt már ne számítson.
            openedFrame = Time.frameCount;
            foreach (TextMesh label in labels)
            {
                Destroy(label.gameObject);
            }

            labels.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                TextMesh label = Instantiate(itemTemplate, itemTemplate.transform.parent);
                label.transform.localPosition += Vector3.down * (i * LineHeight);
                label.gameObject.SetActive(true);
                labels.Add(label);
            }

            Refresh();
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
                Bounds bounds = labels[i].GetComponent<Renderer>().bounds;
                if (Mathf.Abs(position.y - bounds.center.y) > LineHeight / 2f ||
                    position.x < bounds.min.x || position.x > bounds.max.x)
                {
                    continue;
                }

                SelectedIndex = i;
                if (isClicked && items[i].Adjust != null)
                {
                    // A felirat jobb felén kattintva nő, a bal felén csökken.
                    Adjust(items[i], position.x < bounds.center.x ? -1 : 1);
                }
                else if (isClicked)
                {
                    Activate(items[i]);
                }

                return;
            }
        }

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
            if (item.Select != null)
            {
                sounds.Play(Sound.Place);
                item.Select();
            }
        }

        private void Refresh()
        {
            for (int i = 0; i < items.Count; i++)
            {
                labels[i].text = items[i].Label();
                labels[i].color = i == SelectedIndex ? selectedColor : normalColor;
            }

            detailLabel.text = items[SelectedIndex].Detail?.Invoke() ?? string.Empty;
        }
    }
}
