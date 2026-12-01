using UnityEngine;
using UnityEngine.InputSystem;

namespace SaintSeiya.Game.Combat
{
    [DisallowMultipleComponent]
    public sealed class TrainingAttackController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float attackRange = 1.15f;
        [SerializeField, Min(0.1f)] private float hitRadius = 0.8f;
        [SerializeField, Min(0f)] private float attackCooldown = 0.45f;
        [SerializeField, Min(0f)] private float hitStunSeconds = 0.25f;

        private CombatantRuntimeBehaviour owner;
        private float cooldownRemaining;

        private void Awake()
        {
            owner = GetComponent<CombatantRuntimeBehaviour>();
        }

        private void Update()
        {
            cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
            bool pressed = (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
                || (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame);
            if (pressed)
                TryAttack();
        }

        public void TouchAttack() => TryAttack();

        public bool TryAttack()
        {
            if (owner == null || owner.Runtime == null || owner.Runtime.IsDead
                || owner.Runtime.ControlState != CombatControlState.Normal || cooldownRemaining > 0f)
                return false;

            cooldownRemaining = attackCooldown;
            Vector3 center = transform.position + transform.forward * attackRange + Vector3.up * 0.85f;
            Collider[] hits = Physics.OverlapSphere(center, hitRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                CombatantRuntimeBehaviour target = hits[i].GetComponentInParent<CombatantRuntimeBehaviour>();
                if (target == null || target == owner || target.Runtime == null || target.Runtime.IsDead)
                    continue;

                int rawDamage = DamageResolver.CalculateRaw(owner.Runtime.Stats, DamageKind.Physical, 1f);
                int applied = target.ReceiveDamage(rawDamage, DamageKind.Physical);
                if (applied > 0)
                    target.ApplyControl(CombatControlState.HitStun, hitStunSeconds);
                return applied > 0;
            }
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Vector3 center = transform.position + transform.forward * attackRange + Vector3.up * 0.85f;
            Gizmos.DrawWireSphere(center, hitRadius);
        }
    }
}
