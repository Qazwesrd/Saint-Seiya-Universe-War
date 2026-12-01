using System;
using SaintSeiya.Game.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaintSeiya.Game.Combat
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class SideViewCharacterMotor : MonoBehaviour
    {
        [Header("Input Actions")]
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
        private float verticalVelocity;
        private float dodgeTimeRemaining;
        private float dodgeCooldownRemaining;
        private float dodgeDirection = 1f;
        private float facingDirection = 1f;
        private bool guardHeld;

        public event Action DodgeStarted;
        public event Action GuardChanged;

        public void BindCombatant(CombatantRuntime runtime)
        {
            combatant = runtime;
            if (combatant == null || combatant.IsDead)
                SetGuard(false);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            EnableAction(moveAction);
            Subscribe(jumpAction, OnJump);
            Subscribe(dodgeAction, OnDodge);
            Subscribe(guardAction, OnGuardStarted, OnGuardCanceled);
        }

        private void OnDisable()
        {
            Unsubscribe(jumpAction, OnJump);
            Unsubscribe(dodgeAction, OnDodge);
            Unsubscribe(guardAction, OnGuardStarted, OnGuardCanceled);
            DisableAction(moveAction);
            SetGuard(false);
            dodgeTimeRemaining = 0f;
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
            Vector2 input = canAct && moveAction != null && moveAction.action != null
                ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

            if (Mathf.Abs(input.x) > 0.01f && dodgeTimeRemaining <= 0f)
            {
                facingDirection = Mathf.Sign(input.x);
                transform.rotation = Quaternion.LookRotation(Vector3.right * facingDirection, Vector3.up);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * delta;

            float horizontalSpeed = dodgeTimeRemaining > 0f
                ? dodgeDirection * dodgeSpeed
                : input.x * moveSpeed;

            controller.Move(new Vector3(horizontalSpeed, verticalVelocity, 0f) * delta);
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (combatant != null && (combatant.IsDead || combatant.ControlState != CombatControlState.Normal))
                return;
            if (controller != null && controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        private void OnDodge(InputAction.CallbackContext context)
        {
            if (combatant == null || combatant.IsDead
                || combatant.ControlState != CombatControlState.Normal
                || dodgeTimeRemaining > 0f || dodgeCooldownRemaining > 0f)
                return;
            if (!combatant.SpendStamina(dodgeStaminaCost))
                return;

            float inputDirection = moveAction != null && moveAction.action != null
                ? moveAction.action.ReadValue<Vector2>().x : 0f;
            dodgeDirection = Mathf.Abs(inputDirection) > 0.01f
                ? Mathf.Sign(inputDirection) : facingDirection;
            dodgeTimeRemaining = dodgeDuration;
            dodgeCooldownRemaining = dodgeCooldown;
            DodgeStarted?.Invoke();
        }

        private void OnGuardStarted(InputAction.CallbackContext context)
        {
            SetGuard(true);
        }

        private void OnGuardCanceled(InputAction.CallbackContext context)
        {
            SetGuard(false);
        }

        private void SetGuard(bool guarded)
        {
            if (guardHeld == guarded)
                return;
            guardHeld = guarded;
            if (combatant != null)
                combatant.SetGuarding(guarded);
            GuardChanged?.Invoke();
        }

        private static void EnableAction(InputActionReference reference)
        {
            if (reference != null && reference.action != null)
                reference.action.Enable();
        }

        private static void DisableAction(InputActionReference reference)
        {
            if (reference != null && reference.action != null)
                reference.action.Disable();
        }

        private static void Subscribe(InputActionReference reference, Action<InputAction.CallbackContext> performed)
        {
            if (reference == null || reference.action == null)
                return;
            reference.action.performed += performed;
            reference.action.Enable();
        }

        private static void Subscribe(InputActionReference reference,
            Action<InputAction.CallbackContext> started, Action<InputAction.CallbackContext> canceled)
        {
            if (reference == null || reference.action == null)
                return;
            reference.action.started += started;
            reference.action.canceled += canceled;
            reference.action.Enable();
        }

        private static void Unsubscribe(InputActionReference reference, Action<InputAction.CallbackContext> performed)
        {
            if (reference == null || reference.action == null)
                return;
            reference.action.performed -= performed;
            reference.action.Disable();
        }

        private static void Unsubscribe(InputActionReference reference,
            Action<InputAction.CallbackContext> started, Action<InputAction.CallbackContext> canceled)
        {
            if (reference == null || reference.action == null)
                return;
            reference.action.started -= started;
            reference.action.canceled -= canceled;
            reference.action.Disable();
        }
    }
}
