using UnityEngine;
using UnityEngine.InputSystem;
using NeneshAdventure.Core;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Reads customizable keyboard bindings via ControlBindingsManager with Gamepad fallback.
    /// Arrow keys always remain active alongside MoveLeft/MoveRight bindings; Escape pauses.
    /// </summary>
    public class NeneshInputReader : MonoBehaviour
    {
        public InputActionAsset ActionsAsset;

        public static bool SuppressGameplayInputForRebind { get; set; }

        InputAction _move;
        InputAction _jump;
        InputAction _attack;
        InputAction _block;
        InputAction _dash;
        InputAction _interact;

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
            if (SuppressGameplayInputForRebind)
            {
                ClearAll();
                return;
            }

            var kb = Keyboard.current;
            var gp = Gamepad.current;

            PausePressed = (kb != null && kb.escapeKey.wasPressedThisFrame) || (gp != null && gp.startButton.wasPressedThisFrame);
            InventoryPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Inventory) || (kb != null && kb.iKey.wasPressedThisFrame);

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

            float mx = 0f;
            if (ControlBindingsManager.IsPressed(GameAction.MoveLeft) || (kb != null && kb.leftArrowKey.isPressed)) mx -= 1f;
            if (ControlBindingsManager.IsPressed(GameAction.MoveRight) || (kb != null && kb.rightArrowKey.isPressed)) mx += 1f;
            if (Mathf.Approximately(mx, 0f) && gp != null)
                mx = gp.leftStick.x.ReadValue();
            MoveX = Mathf.Clamp(mx, -1f, 1f);

            JumpPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Jump) || (gp != null && gp.buttonSouth.wasPressedThisFrame);
            JumpReleased = ControlBindingsManager.WasReleasedThisFrame(GameAction.Jump) || (gp != null && gp.buttonSouth.wasReleasedThisFrame);
            AttackPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Attack) || (gp != null && gp.buttonWest.wasPressedThisFrame);
            BlockPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Block) || (gp != null && gp.leftShoulder.wasPressedThisFrame);
            BlockHeld = ControlBindingsManager.IsPressed(GameAction.Block) || (gp != null && gp.leftShoulder.isPressed);
            DashPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Dash) || (gp != null && gp.buttonEast.wasPressedThisFrame);
            InteractPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.Interact) || (gp != null && gp.buttonNorth.wasPressedThisFrame);
            QuickHealPressed = ControlBindingsManager.WasPressedThisFrame(GameAction.QuickHeal) || (gp != null && gp.dpad.up.wasPressedThisFrame);
        }

        void ClearAll()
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
            InventoryPressed = false;
            PausePressed = false;
        }
    }
}
