using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    /// <summary>
    /// Képes, vízszintes választó. A bal és jobb nyíl lép, az Enter vagy a Space belép, az Esc
    /// visszalép; egérrel a képekre lehet kattintani.
    /// </summary>
    public abstract class MapPage : MonoBehaviour
    {
        private static readonly int Brightness = Shader.PropertyToID("_Brightness");
        private const float LockedBrightness = 0.22f;

        [SerializeField] private InputActionAsset controls;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("Ezek a menü elemei, amelyek ilyenkor nem látszanak.")]
        [SerializeField] private GameObject[] hiddenWhileOpen;
        [SerializeField] private TextMesh backLabel;

        private MaterialPropertyBlock block;
        private InputActionMap actions;
        private Action back;
        private int openedFrame;
        private Vector2 lastPointer;

        public bool IsOpen => gameObject.activeSelf;
        public int SelectedIndex { get; private set; }

        protected abstract int ItemCount { get; }

        /// <summary>Az egér alatti elem választása kattintás nélkül is.</summary>
        protected abstract bool SelectsOnHover { get; }
        protected abstract bool IsAvailable(int index);

        /// <summary>Az elem ezen a helyen, vagy −1.</summary>
        protected abstract int FindItem(Vector2 position);
        protected abstract void Enter(int index);
        protected abstract void Refresh();

        protected void Open(int selectedIndex, Action onBack)
        {
            SetVisible(true);
            actions = controls.FindActionMap("Menu", throwIfNotFound: true);
            actions.Enable();
            back = onBack;
            SelectedIndex = selectedIndex;

            // Az a billentyű, amely megnyitotta, itt már ne számítson.
            openedFrame = Time.frameCount;
        }

        public void Close() => SetVisible(false);

        private void SetVisible(bool isVisible)
        {
            gameObject.SetActive(isVisible);
            foreach (GameObject hidden in hiddenWhileOpen)
            {
                hidden.SetActive(!isVisible);
            }
        }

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
            if (Pressed("Left")) MoveTo(SelectedIndex - 1);
            if (Pressed("Right")) MoveTo(SelectedIndex + 1);
            if (Pressed("Back"))
            {
                GoBack();
            }
            else if (Pressed("Select"))
            {
                TryEnter();
            }
            else
            {
                HandlePointer();
            }
        }

        private bool Pressed(string actionName) => actions[actionName].WasPressedThisFrame();

        private void MoveTo(int index)
        {
            if (index >= 0 && index < ItemCount && index != SelectedIndex)
            {
                SelectedIndex = index;
                sounds.Play(Sound.Select);
            }
        }

        private void TryEnter()
        {
            if (!IsAvailable(SelectedIndex))
            {
                sounds.Play(Sound.Warning);
                return;
            }

            sounds.Play(Sound.Place);
            Close();
            Enter(SelectedIndex);
        }

        private void GoBack()
        {
            Close();
            back();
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
            if (!isClicked && !(hasMoved && SelectsOnHover))
            {
                return;
            }

            Vector2 position = Camera.main.ScreenToWorldPoint(pointer);
            if (isClicked && Contains(backLabel.GetComponent<Renderer>().bounds, position))
            {
                GoBack();
                return;
            }

            int index = FindItem(position);
            if (index < 0)
            {
                return;
            }

            // A kiválasztott képre kattintva belép, a többire kattintva előbb odalép.
            if (isClicked && (index == SelectedIndex || SelectsOnHover))
            {
                MoveTo(index);
                TryEnter();
            }
            else
            {
                MoveTo(index);
            }
        }

        protected static bool Contains(Bounds bounds, Vector2 position) =>
            position.x >= bounds.min.x && position.x <= bounds.max.x &&
            position.y >= bounds.min.y && position.y <= bounds.max.y;

        /// <summary>Egy bolygó vagy örvény; a zárolt sötét.</summary>
        protected void ShowIcon(Renderer icon, bool isAvailable)
        {
            block ??= new MaterialPropertyBlock();
            block.Clear();
            block.SetFloat(Brightness, isAvailable ? 1f : LockedBrightness);
            icon.SetPropertyBlock(block);
        }
    }
}
