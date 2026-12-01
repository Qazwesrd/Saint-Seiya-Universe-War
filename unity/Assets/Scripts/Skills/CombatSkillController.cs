using System;
using SaintSeiya.Game.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SaintSeiya.Game.Skills
{
    /// <summary>
    /// Connects the eight configured skill slots to local combat execution.
    /// This is a prototype delivery layer; animation events and authored hitboxes replace overlap attacks later.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatSkillController : MonoBehaviour
    {
        [SerializeField] private SkillLoadoutDefinition loadout;
        [SerializeField, Min(0.1f)] private float hitRange = 1.6f;
        [SerializeField, Min(0.1f)] private float hitRadius = 0.85f;
        [SerializeField, Min(0f)] private float hitHeight = 0.9f;
        [SerializeField, Range(0f, 1f)] private float criticalChance;
        [SerializeField, Min(1f)] private float criticalMultiplier = 1.5f;

        private readonly SkillSlotRuntime[] slots = new SkillSlotRuntime[SkillLoadoutDefinition.SlotCount];
        private CombatantRuntimeBehaviour owner;
        private System.Random random;

        public event Action<int, SkillDefinition> SkillStarted;
        public event Action<int, SkillDefinition, int> SkillHit;

        private void Awake()
        {
            owner = GetComponent<CombatantRuntimeBehaviour>();
            random = new System.Random();
            for (int i = 0; i < slots.Length; i++)
            {
                SkillDefinition skill = loadout == null ? null : loadout.GetSlot(i);
                if (skill != null && !string.IsNullOrWhiteSpace(skill.StableId))
                    slots[i] = new SkillSlotRuntime(skill.StableId);
            }
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            for (int i = 0; i < slots.Length; i++)
                slots[i]?.Tick(delta);

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame) TryUseSlot(0);
            if (keyboard.digit2Key.wasPressedThisFrame) TryUseSlot(1);
            if (keyboard.digit3Key.wasPressedThisFrame) TryUseSlot(2);
            if (keyboard.digit4Key.wasPressedThisFrame) TryUseSlot(3);
            if (keyboard.digit5Key.wasPressedThisFrame) TryUseSlot(4);
            if (keyboard.digit6Key.wasPressedThisFrame) TryUseSlot(5);
            if (keyboard.digit7Key.wasPressedThisFrame) TryUseSlot(6);
            if (keyboard.digit8Key.wasPressedThisFrame) TryUseSlot(7);
        }

        public bool TryUseSlot(int index)
        {
            if (index < 0 || index >= slots.Length || owner == null || owner.Runtime == null
                || owner.Runtime.IsDead || owner.Runtime.ControlState != CombatControlState.Normal
                || loadout == null)
                return false;

            SkillDefinition skill = loadout.GetSlot(index);
            SkillSlotRuntime slot = slots[index];
            if (skill == null || slot == null || !slot.TryStart(skill, owner.Runtime))
                return false;

            SkillStarted?.Invoke(index, skill);
            ExecuteHit(index, skill);
            return true;
        }

        private void ExecuteHit(int slotIndex, SkillDefinition skill)
        {
            Vector3 center = transform.position + transform.forward * hitRange + Vector3.up * hitHeight;
            Collider[] hits = Physics.OverlapSphere(center, hitRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                CombatantRuntimeBehaviour target = hits[i].GetComponentInParent<CombatantRuntimeBehaviour>();
                if (target == null || target == owner || target.Runtime == null || target.Runtime.IsDead)
                    continue;

                DamageKind damageKind = skill.DamageKind == SkillDamageKind.Magical
                    ? DamageKind.Magical : DamageKind.Physical;
                int rawDamage = DamageResolver.CalculateRaw(owner.Runtime.Stats, damageKind, skill.BasePower);
                bool critical = random.NextDouble() < criticalChance;
                if (critical)
                    rawDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage * criticalMultiplier));
                int applied = target.ReceiveDamage(rawDamage, damageKind);
                if (applied > 0)
                {
                    CombatControlState control = ToControlState(skill.ControlEffect);
                    if (control != CombatControlState.Normal)
                        target.ApplyControl(control, 0.35f);
                    SkillHit?.Invoke(slotIndex, skill, applied);
                }
                return;
            }
        }

        private static CombatControlState ToControlState(SkillControlEffect effect)
        {
            switch (effect)
            {
                case SkillControlEffect.Hitstun: return CombatControlState.HitStun;
                case SkillControlEffect.Knockdown: return CombatControlState.Knockdown;
                case SkillControlEffect.Launch:
                case SkillControlEffect.Airborne: return CombatControlState.Airborne;
                default: return CombatControlState.Normal;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 center = transform.position + transform.forward * hitRange + Vector3.up * hitHeight;
            Gizmos.DrawWireSphere(center, hitRadius);
        }
    }
}
