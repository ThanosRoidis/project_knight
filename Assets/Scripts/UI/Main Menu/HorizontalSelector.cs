using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Shared
{
    public class HorizontalSelector<T> : MonoBehaviour
    {
        [Tooltip("The input action used to navigate through the options (UI/NavigateHorizontalSelector).")]
        [SerializeField] InputActionReference navigateAction;
        private float navigateCooldown = 0.2f;
        private float nextNavigateTime = 0f;
        [SerializeField] private TextMeshProUGUI currentValueLabel;
        [SerializeField] private bool wrap = true;

        [SerializeField] protected List<T> options = new List<T>();
        protected List<T> Options
        {
            get => options;
            set {
                options = value ?? new List<T>();
                CurrentIndex = 0;
            }
        }

        protected int currentIndex = 0;

        protected int CurrentIndex
        {
            get => currentIndex;
            set {
                currentIndex = value;
                if (currentIndex < 0) currentIndex = wrap ? options.Count - 1 : 0;
                if (currentIndex >= options.Count) currentIndex = wrap ? 0 : options.Count - 1;
                UpdateLabel();
            }
        }

        // Function to execute when option value <T> is selected
        protected Action<T> applyAction;
        protected Action<T> ApplyAction { set => applyAction = value; }

        // Formatter for displaying options in the label. Defaults to ToString().
        protected Func<T, string> optionLabelFormatter = (t) => t?.ToString() ?? "";
        protected Func<T, string> OptionLabelFormatter { set => optionLabelFormatter = value ?? ((t) => t?.ToString() ?? ""); }


        protected virtual void Awake()
        {
            nextNavigateTime = Time.time;
        }

        protected virtual void Update()
        {
            if (Time.unscaledTime < nextNavigateTime)
                return;

            // Only respond if this UI element is selected via EventSystem
            if (EventSystem.current.currentSelectedGameObject != gameObject)
                return;

            Vector2 nav = navigateAction.action.ReadValue<Vector2>();
            if (nav.x < -0.5f) {
                nextNavigateTime = Time.unscaledTime + navigateCooldown;
                PreviousSelection();
            } else if (nav.x > 0.5f) {
                nextNavigateTime = Time.unscaledTime + navigateCooldown;
                NextSelection();
            }
        }

        void PreviousSelection()
        {
            CurrentIndex--;
            OnPreviousSelection();
        }

        void NextSelection()
        {
            CurrentIndex++;
            OnNextSelection();
        }

        // Default behavior: update label when selection changes. Subclasses can override.
        protected virtual void OnPreviousSelection()
        {
            UpdateLabel();
        }

        protected virtual void OnNextSelection()
        {
            UpdateLabel();
        }

        // Subclasses should override to update any UI when selection changes.
        protected void UpdateLabel()
        {
            if (options == null || options.Count == 0) {
                if (currentValueLabel != null) currentValueLabel.text = "";
                return;
            }
            if (currentValueLabel != null)
                currentValueLabel.text = optionLabelFormatter(Options[CurrentIndex]);
        }

        // Invoke the applyAction for the current value. Assign it on the inspector 
        public void ApplyCurrent()
        {
            if (options == null || options.Count == 0) return;
            applyAction?.Invoke(Options[CurrentIndex]);
        }

        // Reset selection by predicate over option indices, then update label
        public void ResetSelectedIndexByPredicate(Func<int, bool> predicate)
        {
            if (predicate == null || options == null || options.Count == 0) return;
            for (int i = 0; i < options.Count; i++) {
                if (predicate(i)) {
                    CurrentIndex = i;
                    break;
                }
            }
            UpdateLabel();
        }

        // Reset selection by predicate over option values, then update label
        public void ResetSelectedIndexByPredicate(Func<T, bool> predicate)
        {
            if (predicate == null || options == null || options.Count == 0) return;
            for (int i = 0; i < options.Count; i++) {
                if (predicate(options[i])) {
                    CurrentIndex = i;
                    break;
                }
            }
            UpdateLabel();
        }

        void OnEnable()
        {
            navigateAction.action.Enable();
        }

        void OnDisable()
        {
            navigateAction.action.Disable();
        }


        // Returns the current option value
        public T GetSelectedOption()
        {
            if (options == null || options.Count == 0){
                throw new System.Exception("No options available.");
            }
            return Options[CurrentIndex];
        }

        // Returns label text for current option (keeps compatibility with callers expecting a string)
        public string GetSelectedOptionString()
        {
            T option = GetSelectedOption();
            return optionLabelFormatter(option);
        }
    }
}