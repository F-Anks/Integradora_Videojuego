using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using NeneshAdventure.Core;
using NeneshAdventure.Player;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Interactive 9-row keyboard rebinding panel embedded in MainMenu Options and Pause Options.
    /// Click any keycap -> Press any key ([ESC] cancels) -> Persists via ControlBindingsManager.
    /// </summary>
    public class ControlsRebindUI : MonoBehaviour
    {
        public TMP_Text HeaderText;
        public TMP_Text HintText;
        public TMP_Text[] ActionLabels = new TMP_Text[9];
        public Button[] KeyButtons = new Button[9];
        public TMP_Text[] KeyButtonLabels = new TMP_Text[9];
        public Image[] KeyButtonImages = new Image[9];
        public Button ResetButton;
        public TMP_Text ResetButtonLabel;

        static readonly string[] ActionKeys =
        {
            "act_move_left",
            "act_move_right",
            "act_jump",
            "act_attack",
            "act_block",
            "act_dash",
            "act_interact",
            "act_heal",
            "act_inventory"
        };

        GameAction? _listeningAction;
        bool _releaseSuppressNextFrame;

        void Awake()
        {
            for (int i = 0; i < KeyButtons.Length; i++)
            {
                if (KeyButtons[i] != null)
                {
                    int idx = i;
                    KeyButtons[i].onClick.RemoveAllListeners();
                    KeyButtons[i].onClick.AddListener(() => BeginRebind((GameAction)idx));
                }
            }
            if (ResetButton != null)
            {
                ResetButton.onClick.RemoveAllListeners();
                ResetButton.onClick.AddListener(OnResetClicked);
            }
        }

        void OnEnable()
        {
            ControlBindingsManager.OnBindingsChanged += RefreshLabels;
            LocalizationTable.OnLanguageChanged += HandleLanguageChanged;
            RefreshLabels();
        }

        void OnDisable()
        {
            ControlBindingsManager.OnBindingsChanged -= RefreshLabels;
            LocalizationTable.OnLanguageChanged -= HandleLanguageChanged;
            _listeningAction = null;
            _releaseSuppressNextFrame = false;
            NeneshInputReader.SuppressGameplayInputForRebind = false;
        }

        void HandleLanguageChanged(GameLanguage _) => RefreshLabels();

        public void BeginRebind(GameAction action)
        {
            _listeningAction = action;
            NeneshInputReader.SuppressGameplayInputForRebind = true;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
            RefreshLabels();
        }

        public void OnResetClicked()
        {
            _listeningAction = null;
            NeneshInputReader.SuppressGameplayInputForRebind = false;
            ControlBindingsManager.ResetToDefaults();
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
            RefreshLabels();
        }

        void Update()
        {
            if (_releaseSuppressNextFrame)
            {
                _releaseSuppressNextFrame = false;
                NeneshInputReader.SuppressGameplayInputForRebind = false;
            }

            if (!_listeningAction.HasValue || Keyboard.current == null) return;

            var kb = Keyboard.current;
            if (kb.escapeKey.wasPressedThisFrame)
            {
                _listeningAction = null;
                _releaseSuppressNextFrame = true;
                if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
                RefreshLabels();
                return;
            }

            foreach (KeyControl kc in kb.allKeys)
            {
                if (kc == null || !kc.wasPressedThisFrame) continue;
                Key code = kc.keyCode;
                if (code == Key.None || code == Key.Escape || code == Key.LeftMeta || code == Key.RightMeta || code == Key.PrintScreen)
                    continue;

                ControlBindingsManager.SetBinding(_listeningAction.Value, code);
                _listeningAction = null;
                _releaseSuppressNextFrame = true;
                if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
                RefreshLabels();
                break;
            }
        }

        public void RefreshLabels()
        {
            if (HeaderText != null) HeaderText.text = LocalizationTable.Get("bind_header");
            if (HintText != null) HintText.text = LocalizationTable.Get("bind_hint");
            if (ResetButtonLabel != null) ResetButtonLabel.text = LocalizationTable.Get("bind_reset");

            for (int i = 0; i < 9; i++)
            {
                var action = (GameAction)i;
                if (ActionLabels != null && i < ActionLabels.Length && ActionLabels[i] != null)
                    ActionLabels[i].text = LocalizationTable.Get(ActionKeys[i]);

                bool isListening = _listeningAction.HasValue && _listeningAction.Value == action;
                if (KeyButtonLabels != null && i < KeyButtonLabels.Length && KeyButtonLabels[i] != null)
                {
                    KeyButtonLabels[i].text = isListening
                        ? LocalizationTable.Get("bind_press_key")
                        : $"[{ControlBindingsManager.GetKeyDisplayName(action)}]";
                    KeyButtonLabels[i].color = isListening ? Palette.ComicYellow : Palette.UiCream;
                }
                if (KeyButtonImages != null && i < KeyButtonImages.Length && KeyButtonImages[i] != null)
                {
                    KeyButtonImages[i].color = isListening ? new Color(1f, 0.92f, 0.55f, 1f) : Color.white;
                }
            }
        }
    }
}
