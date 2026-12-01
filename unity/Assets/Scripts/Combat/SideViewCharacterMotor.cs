using System;
using SaintSeiya.Game.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaintSeiya.Game.Combat
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class SideViewCharacterMotor : MonoBehaviour
    {
        [Header("Optional custom Input Actions; built-in keyboard/gamepad defaults are used when empty")]
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference dodgeAction;
        [SerializeField] private InputActionReference guardAction;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float jumpHeight = 2.2f;
        [SerializeField, Min(0f)] private float gravity = 22f;

        [Header("Dodge")]
        [SerializeField, Min(0f)] private float dodgeSpeed = 9f;
        [SerializeField, Min(0.01f)] private float dodgeDuration = 0.18f;
        [SerializeField, Min(0f)] private float dodgeCooldown = 0.75f;
        [SerializeField, Min(0)] private int dodgeStaminaCost = 20;

        private CharacterController controller;
        private CombatantRuntime combatant;
        private InputActionMap fallbackMap;
        private InputAction fallbackMove;
        private InputAction fallbackJump;
        private InputAction fallbackDodge;
        private InputAction fallbackGuard;
        private float verticalVelocity;
        private float dodgeTimeRemaining;
        private float dodgeCooldownRemaining;
        private float dodgeDirection = 1f;
        private float facingDirection = 1f;
        private float touchMove;
        private bool guardHeld;

        public event Action DodgeStarted;
        public event Action GuardChanged;

        private InputAction MoveInput => moveAction != null && moveAction.action != null ? moveAction.action : fallbackMove;
        private InputAction JumpInput => jumpAction != null && jumpAction.action != null ? jumpAction.action : fallbackJump;
        private InputAction DodgeInput => dodgeAction != null && dodgeAction.action != null ? dodgeAction.action : fallbackDodge;
        private InputAction GuardInput => guardAction != null && guardAction.action != null ? guardAction.action : fallbackGuard;

        public void BindCombatant(CombatantRuntime runtime)
        {
            combatant = runtime;
            if (combatant == null || combatant.IsDead)
                SetGuard(false);
            else if (guardHeld)
                combatant.SetGuarding(true);
        }

        // These methods are the bridge for future on-screen mobile controls.
        public void SetTouchMove(float horizontal) => touchMove = Mathf.Clamp(horizontal, -1f, 1f);
        public void TouchJump() => TryJump();
        public void TouchDodge() => TryDodge();
        public void TouchGuard(bool pressed) => SetGuard(pressed);

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            CreateFallbackActions();
        }

        private void OnEnable()
        {
            EnableAction(MoveInput);
            Subscribe(JumpInput, OnJump);
            Subscribe(DodgeInput, OnDodge);
            Subscribe(GuardInput, OnGuardStarted, OnGuardCanceled);
        }

        private void OnDisable()
        {
            Unsubscribe(JumpInput, OnJump);
            Unsubscribe(DodgeInput, OnDodge);
            Unsubscribe(GuardInput, OnGuardStarted, OnGuardCanceled);
            DisableAction(MoveInput);
            SetGuard(false);
            dodgeTimeRemaining = 0f;
        }

        private void OnDestroy()
        {
            if (fallbackMap != null)
                fallbackMap.Dispose();
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            if (delta <= 0f || controller == null)
                return;

            dodgeCooldownRemaining = Mathf.Max(0f, dodgeCooldownRemaining - delta);
            dodgeTimeRemaining = Mathf.Max(0f, dodgeTimeRemaining - delta);

            bool canAct = combatant == null
                || (!combatant.IsDead && combatant.ControlState == CombatControlState.Normal);
            Vector2 actionMove = canAct && MoveInput != null
                ? MoveInput.ReadValue<Vector2>() : Vector2.zero;
            float horizontalInput = canAct
                ? (Mathf.Abs(touchMove) > 0.01f ? touchMove : actionMove.x)
                : 0f;

            if (Mathf.Abs(horizontalInput) > 0.01f && dodgeTimeRemaining <= 0f)
            {
                facingDirection = Mathf.Sign(horizontalInput);
                transform.rotation = Quaternion.LookRotation(Vector3.right * facingDirection, Vector3.up);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * delta;

            float horizontalSpeed = dodgeTimeRemaining > 0f
                ? dodgeDirection * dodgeSpeed
                : horizontalInput * moveSpeed;
            controller.Move(new Vector3(horizontalSpeed, verticalVelocity, 0f) * delta);
        }

        private void OnJump(InputAction.CallbackContext context) => TryJump();
        private void OnDodge(InputAction.CallbackContext context) => TryDodge();
        private void OnGuardStarted(InputAction.CallbackContext context) => SetGuard(true);
        private void OnGuardCanceled(InputAction.CallbackContext context) => SetGuard(false);

        private void TryJump()
        {
            if (combatant != null && (combatant.IsDead || combatant.ControlState != CombatControlState.Normal))
                return;
            if (controller != null && controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        private void TryDodge()
        {
            if (combatant == null || combatant.IsDead
                || combatant.ControlState != CombatControlState.Normal
                || dodgeTimeRemaining > 0f || dodgeCooldownRemaining > 0f)
                return;
            if (!combatant.SpendStamina(dodgeStaminaCost))
                return;

            float inputDirection = MoveInput != null ? MoveInput.ReadValue<Vector2>().x : 0f;
            dodgeDirection = Mathf.Abs(touchMove) > 0.01f ? Mathf.Sign(touchMove)
                : Mathf.Abs(inputDirection) > 0.01f ? Mathf.Sign(inputDirection) : facingDirection;
            dodgeTimeRemaining = dodgeDuration;
            dodgeCooldownRemaining = dodgeCooldown;
            DodgeStarted?.Invoke();
        }

        private void SetGuard(bool guarded)
        {
            bool effectiveGuard = guarded && combatant != null && !combatant.IsDead
                && combatant.ControlState == CombatControlState.Normal;
            if (guardHeld == effectiveGuard)
                return;
            guardHeld = effectiveGuard;
            if (combatant != null)
                combatant.SetGuarding(effectiveGuard);
            GuardChanged?.Invoke();
        }

        private void CreateFallbackActions()
        {
            fallbackMap = new InputActionMap("Player");
            fallbackMove = fallbackMap.AddAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            fallbackMove.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            fallbackMove.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            fallbackMove.AddBinding("<Gamepad>/leftStick");

            fallbackJump = fallbackMap.AddAction("Jump", InputActionType.Button);
            fallbackJump.AddBinding("<Keyboard>/space");
            fallbackJump.AddBinding("<Gamepad>/buttonSouth");

            fallbackDodge = fallbackMap.AddAction("Dodge", InputActionType.Button);
            fallbackDodge.AddBinding("<Keyboard>/leftShift");
            fallbackDodge.AddBinding("<Gamepad>/buttonEast");

            fallbackGuard = fallbackMap.AddAction("Guard", InputActionType.Button);
            fallbackGuard.AddBinding("<Keyboard>/leftCtrl");
            fallbackGuard.AddBinding("<Gamepad>/leftShoulder");
        }

        private static void EnableAction(InputAction action)
        {
            if (action != null) action.Enable();
        }

        private static void DisableAction(InputAction action)
        {
            if (action != null) action.Disable();
        }

        private static void Subscribe(InputAction action, Action<InputAction.CallbackContext> performed)
        {
            if (action == null) return;
            action.performed += performed;
            action.Enable();
        }

        private static void Subscribe(InputAction action,
            Action<InputAction.CallbackContext> started, Action<InputAction.CallbackContext> canceled)
        {
            if (action == null) return;
            action.started += started;
            action.canceled += canceled;
            action.Enable();
        }

        private static void Unsubscribe(InputAction action, Action<InputAction.CallbackContext> performed)
        {
            if (action == null) return;
            action.performed -= performed;
            action.Disable();
        }

        private static void Unsubscribe(InputAction action,
            Action<InputAction.CallbackContext> started, Action<InputAction.CallbackContext> canceled)
        {
            if (action == null) return;
            action.started -= started;
            action.canceled -= canceled;
            action.Disable();
        }
    }
}
