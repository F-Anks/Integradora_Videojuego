using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace NeneshAdventure.Core
{
    public enum GameAction
    {
        MoveLeft = 0,
        MoveRight = 1,
        Jump = 2,
        Attack = 3,
        Block = 4,
        Dash = 5,
        Interact = 6,
        QuickHeal = 7,
        Inventory = 8
    }

    /// <summary>
    /// Persistent runtime keyboard bindings manager supporting interactive click-to-rebind,
    /// automatic conflict swapping, PlayerPrefs persistence, and localized keycap labels.
    /// Escape remains reserved for Pause / Cancel Rebind.
    /// </summary>
    public static class ControlBindingsManager
    {
        const string PrefsKey = "nenesh_keybinds_v1";
        const int ActionCount = 9;

        static readonly Key[] DefaultKeys =
        {
            Key.A,          // MoveLeft
            Key.D,          // MoveRight
            Key.Space,      // Jump
            Key.X,          // Attack
            Key.C,          // Block
            Key.LeftShift,  // Dash
            Key.E,          // Interact
            Key.Q,          // QuickHeal
            Key.Tab         // Inventory
        };

        static readonly Key[] _keys = new Key[ActionCount];
        static bool _loaded;

        public static event Action OnBindingsChanged;

        static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            for (int i = 0; i < ActionCount; i++) _keys[i] = DefaultKeys[i];

            string raw = PlayerPrefs.GetString(PrefsKey, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split('|');
                for (int i = 0; i < ActionCount && i < parts.Length; i++)
                {
                    if (int.TryParse(parts[i], out int kInt) && Enum.IsDefined(typeof(Key), kInt))
                    {
                        var k = (Key)kInt;
                        if (k != Key.None && k != Key.Escape)
                            _keys[i] = k;
                    }
                }
            }
        }

        public static Key GetKey(GameAction action)
        {
            EnsureLoaded();
            int idx = (int)action;
            return (idx >= 0 && idx < ActionCount) ? _keys[idx] : DefaultKeys[0];
        }

        public static void SetBinding(GameAction action, Key newKey)
        {
            EnsureLoaded();
            if (newKey == Key.None || newKey == Key.Escape) return;
            int idx = (int)action;
            if (idx < 0 || idx >= ActionCount) return;

            Key prev = _keys[idx];
            if (prev == newKey) return;

            // Swap if another action already uses newKey so there are zero silent conflicts
            for (int i = 0; i < ActionCount; i++)
            {
                if (i != idx && _keys[i] == newKey)
                {
                    _keys[i] = prev;
                    break;
                }
            }
            _keys[idx] = newKey;
            Save();
            OnBindingsChanged?.Invoke();
        }

        public static void ResetToDefaults()
        {
            EnsureLoaded();
            for (int i = 0; i < ActionCount; i++) _keys[i] = DefaultKeys[i];
            Save();
            OnBindingsChanged?.Invoke();
        }

        static void Save()
        {
            string[] parts = new string[ActionCount];
            for (int i = 0; i < ActionCount; i++) parts[i] = ((int)_keys[i]).ToString();
            PlayerPrefs.SetString(PrefsKey, string.Join("|", parts));
            PlayerPrefs.Save();
        }

        static KeyControl ResolveControl(Key k)
        {
            var kb = Keyboard.current;
            if (kb == null || k == Key.None) return null;
            return kb[k];
        }

        public static bool WasPressedThisFrame(GameAction action)
        {
            var kb = Keyboard.current;
            if (kb == null) return false;
            Key k = GetKey(action);
            var ctrl = ResolveControl(k);
            if (ctrl != null && ctrl.wasPressedThisFrame) return true;
            if (k == Key.LeftShift && kb.rightShiftKey.wasPressedThisFrame) return true;
            return false;
        }

        public static bool WasReleasedThisFrame(GameAction action)
        {
            var kb = Keyboard.current;
            if (kb == null) return false;
            Key k = GetKey(action);
            var ctrl = ResolveControl(k);
            if (ctrl != null && ctrl.wasReleasedThisFrame) return true;
            if (k == Key.LeftShift && kb.rightShiftKey.wasReleasedThisFrame) return true;
            return false;
        }

        public static bool IsPressed(GameAction action)
        {
            var kb = Keyboard.current;
            if (kb == null) return false;
            Key k = GetKey(action);
            var ctrl = ResolveControl(k);
            if (ctrl != null && ctrl.isPressed) return true;
            if (k == Key.LeftShift && kb.rightShiftKey.isPressed) return true;
            return false;
        }

        public static string GetKeyDisplayName(GameAction action)
        {
            Key k = GetKey(action);
            return FormatKey(k);
        }

        public static string FormatKey(Key k)
        {
            var lang = LocalizationTable.CurrentLanguage;
            switch (k)
            {
                case Key.Space:
                    return lang == GameLanguage.ES ? "ESPACIO" : (lang == GameLanguage.DE ? "LEER" : "SPACE");
                case Key.LeftShift:
                case Key.RightShift:
                    return "SHIFT";
                case Key.LeftCtrl:
                case Key.RightCtrl:
                    return "CTRL";
                case Key.LeftAlt:
                case Key.RightAlt:
                    return "ALT";
                case Key.Tab:
                    return "TAB";
                case Key.Enter:
                case Key.NumpadEnter:
                    return "ENTER";
                case Key.UpArrow: return lang == GameLanguage.ES ? "FLECHA ARR." : "UP";
                case Key.DownArrow: return lang == GameLanguage.ES ? "FLECHA ABJ." : "DOWN";
                case Key.LeftArrow: return lang == GameLanguage.ES ? "FLECHA IZQ." : "LEFT";
                case Key.RightArrow: return lang == GameLanguage.ES ? "FLECHA DER." : "RIGHT";
                case Key.Digit0: return "0";
                case Key.Digit1: return "1";
                case Key.Digit2: return "2";
                case Key.Digit3: return "3";
                case Key.Digit4: return "4";
                case Key.Digit5: return "5";
                case Key.Digit6: return "6";
                case Key.Digit7: return "7";
                case Key.Digit8: return "8";
                case Key.Digit9: return "9";
                default:
                    return k.ToString().ToUpperInvariant();
            }
        }

        public static string FormatPrompt(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;
            return raw
                .Replace("[E]", $"[{GetKeyDisplayName(GameAction.Interact)}]")
                .Replace("[Q]", $"[{GetKeyDisplayName(GameAction.QuickHeal)}]")
                .Replace("[TAB]", $"[{GetKeyDisplayName(GameAction.Inventory)}]")
                .Replace("[X]", $"[{GetKeyDisplayName(GameAction.Attack)}]")
                .Replace("[C]", $"[{GetKeyDisplayName(GameAction.Block)}]")
                .Replace("[ESPACIO]", $"[{GetKeyDisplayName(GameAction.Jump)}]")
                .Replace("[SPACE]", $"[{GetKeyDisplayName(GameAction.Jump)}]")
                .Replace("[LEERTASTE]", $"[{GetKeyDisplayName(GameAction.Jump)}]")
                .Replace("[SHIFT]", $"[{GetKeyDisplayName(GameAction.Dash)}]");
        }
    }
}
