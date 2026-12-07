using UnityEngine;
using UnityEngine.InputSystem;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Reads InputSystem_Actions (Player action map) with direct Keyboard fallback.
    /// Jump is strictly Space (plus Gamepad South); Move is A/D or Arrow keys;
    /// Attack = X, Block/Parry = C, Dash = Shift, Interact = E, Inventory = Tab/I, Pause = ESC.
    /// </summary>
    public class NeneshInputReader : MonoBehaviour
    {
        public InputActionAsset ActionsAsset;

        InputAction _move;
        InputAction _jump;
        InputAction _attack;
        InputAction _block;
        InputAction _dash;
        InputAction _interact;
        InputAction _inventory;
        InputAction _pause;

        public float MoveX { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpReleased { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool BlockPressed { get; private set; }
        public bool BlockHeld { get; private set; }
        public bool DashPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool QuickHealPressed { get; private set; }
        public bool InventoryPressed { get; private set; }
        public bool PausePressed { get; private set; }

        public bool GameplayBlocked { get; set; }

        void OnEnable()
        {
            if (ActionsAsset != null)
            {
                var map = ActionsAsset.FindActionMap("Player", false);
                if (map != null)
                {
                    _move = map.FindAction("Move");
                    _jump = map.FindAction("Jump");
                    _attack = map.FindAction("Attack");
                    _block = map.FindAction("Block");
                    _dash = map.FindAction("Dash");
                    _interact = map.FindAction("Interact");
                    _inventory = map.FindAction("Inventory");
                    _pause = map.FindAction("Pause");
                    map.Enable();
                }
            }
        }

        void OnDisable()
        {
            if (ActionsAsset != null)
            {
                var map = ActionsAsset.FindActionMap("Player", false);
                map?.Disable();
            }
        }

        void Update()
        {
            var kb = Keyboard.current;

            PausePressed = (_pause != null && _pause.WasPressedThisFrame()) || (kb != null && kb.escapeKey.wasPressedThisFrame);
            InventoryPressed = (_inventory != null && _inventory.WasPressedThisFrame()) || (kb != null && (kb.tabKey.wasPressedThisFrame || kb.iKey.wasPressedThisFrame));

            if (GameplayBlocked)
            {
                MoveX = 0f;
                JumpPressed = false;
                JumpReleased = false;
                AttackPressed = false;
                BlockPressed = false;
                BlockHeld = false;
                DashPressed = false;
                InteractPressed = false;
                QuickHealPressed = false;
                return;
            }

            float mx = _move != null ? _move.ReadValue<Vector2>().x : 0f;
            if (Mathf.Approximately(mx, 0f) && kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) mx -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) mx += 1f;
            }
            MoveX = Mathf.Clamp(mx, -1f, 1f);

            JumpPressed = (_jump != null && _jump.WasPressedThisFrame()) || (kb != null && kb.spaceKey.wasPressedThisFrame);
            JumpReleased = (_jump != null && _jump.WasReleasedThisFrame()) || (kb != null && kb.spaceKey.wasReleasedThisFrame);
            AttackPressed = (_attack != null && _attack.WasPressedThisFrame()) || (kb != null && kb.xKey.wasPressedThisFrame);
            BlockPressed = (_block != null && _block.WasPressedThisFrame()) || (kb != null && kb.cKey.wasPressedThisFrame);
            BlockHeld = (_block != null && _block.IsPressed()) || (kb != null && kb.cKey.isPressed);
            DashPressed = (_dash != null && _dash.WasPressedThisFrame()) || (kb != null && (kb.leftShiftKey.wasPressedThisFrame || kb.rightShiftKey.wasPressedThisFrame));
            InteractPressed = (_interact != null && _interact.WasPressedThisFrame()) || (kb != null && kb.eKey.wasPressedThisFrame);
            QuickHealPressed = kb != null && kb.qKey.wasPressedThisFrame;
        }
    }
}
