using UnityEngine;

namespace SaintSeiya.Game.Combat
{
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class TrainingDummyAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float moveSpeed = 2.2f;
        [SerializeField, Min(0.1f)] private float detectionRange = 8f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.45f;
        [SerializeField, Min(0.1f)] private float attackRadius = 0.75f;
        [SerializeField, Min(0f)] private float attackDamage = 12f;
        [SerializeField, Min(0f)] private float attackWindup = 0.35f;
        [SerializeField, Min(0f)] private float attackCooldown = 1.4f;
        [SerializeField, Min(0f)] private float hitStunSeconds = 0.3f;
        [SerializeField, Min(0f)] private float gravity = 22f;

        private CharacterController controller;
        private CombatantRuntimeBehaviour owner;
        private float verticalVelocity;
        private float attackWindupRemaining;
        private float attackCooldownRemaining;
        private bool attackPending;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            owner = GetComponent<CombatantRuntimeBehaviour>();
        }

        public void SetTarget(Transform value)
        {
            target = value;
            CancelPendingAttack();
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            if (delta <= 0f || controller == null || owner == null || owner.Runtime == null)
                return;

            if (owner.Runtime.IsDead)
            {
                CancelPendingAttack();
                return;
            }

            attackCooldownRemaining = Mathf.Max(0f, attackCooldownRemaining - delta);
            bool canAct = owner.Runtime.ControlState == CombatControlState.Normal;
            if (!canAct)
                CancelPendingAttack();
            else if (attackPending)
            {
                attackWindupRemaining = Mathf.Max(0f, attackWindupRemaining - delta);
                if (attackWindupRemaining <= 0f)
                {
                    attackPending = false;
                    ResolveAttack();
                }
            }

            float horizontal = 0f;
            CombatantRuntimeBehaviour targetCombatant = target == null
                ? null : target.GetComponent<CombatantRuntimeBehaviour>();
            bool targetIsValid = targetCombatant != null && targetCombatant.Runtime != null
                && !targetCombatant.Runtime.IsDead;

            if (canAct && targetIsValid)
            {
                float dx = target.position.x - transform.position.x;
                float distance = Mathf.Abs(dx);
                if (distance <= detectionRange)
                {
                    if (Mathf.Abs(dx) > 0.05f && !attackPending)
                        transform.rotation = Quaternion.LookRotation(Vector3.right * Mathf.Sign(dx), Vector3.up);

                    if (distance > attackRange && !attackPending)
                        horizontal = Mathf.Sign(dx) * moveSpeed;
                    else if (distance <= attackRange && attackCooldownRemaining <= 0f && !attackPending)
                        BeginAttack();
                }
                else
                    CancelPendingAttack();
            }
            else
                CancelPendingAttack();

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * delta;
            controller.Move(new Vector3(horizontal, verticalVelocity, 0f) * delta);
        }

        private void BeginAttack()
        {
            attackPending = true;
            attackWindupRemaining = attackWindup;
            attackCooldownRemaining = attackCooldown;
        }

        private void CancelPendingAttack()
        {
            attackPending = false;
            attackWindupRemaining = 0f;
        }

        private void ResolveAttack()
        {
            if (target == null || owner == null || owner.Runtime == null
                || owner.Runtime.IsDead || owner.Runtime.ControlState != CombatControlState.Normal)
                return;

            Vector3 center = transform.position + transform.forward * attackRange + Vector3.up * 0.85f;
            Collider[] hits = Physics.OverlapSphere(center, attackRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                CombatantRuntimeBehaviour victim = hits[i].GetComponentInParent<CombatantRuntimeBehaviour>();
                if (victim == null || victim.transform != target || victim.Runtime == null || victim.Runtime.IsDead)
                    continue;

                int rawDamage = Mathf.Max(1, Mathf.RoundToInt(attackDamage));
                CombatHitResolver.ApplyRaw(owner.Runtime, victim.Runtime, rawDamage,
                    DamageKind.Physical, false, CombatControlState.HitStun, hitStunSeconds);
                return;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Vector3 center = transform.position + transform.forward * attackRange + Vector3.up * 0.85f;
            Gizmos.DrawWireSphere(center, attackRadius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
