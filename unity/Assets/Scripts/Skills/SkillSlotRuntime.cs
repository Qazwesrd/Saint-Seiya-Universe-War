using System;
using SaintSeiya.Game.Combat;
using UnityEngine;

namespace SaintSeiya.Game.Skills
{
    /// <summary>Local runtime state for one configured skill slot.</summary>
    public sealed class SkillSlotRuntime
    {
        public string SkillId { get; private set; }
        public float CooldownRemaining { get; private set; }
        public bool IsReady => CooldownRemaining <= 0f;

        public SkillSlotRuntime(string skillId)
        {
            if (string.IsNullOrWhiteSpace(skillId))
                throw new ArgumentException("Skill ID is required.", nameof(skillId));
            SkillId = skillId.Trim();
        }

        public bool TryStart(SkillDefinition skill, CombatantRuntime owner)
        {
            if (skill == null || owner == null || owner.IsDead
                || owner.ControlState != CombatControlState.Normal || !IsReady)
                return false;
            if (!string.Equals(SkillId, skill.StableId, StringComparison.Ordinal))
                return false;

            int cost = Mathf.CeilToInt(skill.ResourceCost);
            if (!owner.SpendCosmo(cost))
                return false;

            CooldownRemaining = Mathf.Max(0f, skill.CooldownSeconds);
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds > 0f)
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaSeconds);
        }
    }
}
