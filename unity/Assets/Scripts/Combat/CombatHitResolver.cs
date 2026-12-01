namespace SaintSeiya.Game.Combat
{
    /// <summary>
    /// Single authoritative hit-resolution path shared by player attacks, skills, and enemy attacks.
    /// Damage is resolved against target defense/guard before control effects are applied.
    /// </summary>
    public static class CombatHitResolver
    {
        public static int ApplyRaw(
            CombatantRuntime attacker,
            CombatantRuntime target,
            int rawDamage,
            DamageKind damageKind,
            bool critical,
            CombatControlState controlEffect,
            float controlDurationSeconds,
            float criticalMultiplier = 1.5f)
        {
            if (attacker == null || target == null || attacker == target
                || attacker.IsDead || target.IsDead || rawDamage <= 0)
                return 0;

            int applied = target.ReceiveDamage(rawDamage, damageKind, critical, criticalMultiplier);
            if (applied > 0 && controlEffect != CombatControlState.Normal
                && controlDurationSeconds > 0f)
                target.ApplyControl(controlEffect, controlDurationSeconds);

            return applied;
        }

        public static int ApplyScaled(
            CombatantRuntime attacker,
            CombatantRuntime target,
            DamageKind damageKind,
            float powerRatio,
            bool critical,
            CombatControlState controlEffect,
            float controlDurationSeconds,
            float criticalMultiplier = 1.5f)
        {
            if (attacker == null)
                return 0;

            int rawDamage = DamageResolver.CalculateRaw(attacker.Stats, damageKind, powerRatio);
            return ApplyRaw(attacker, target, rawDamage, damageKind, critical,
                controlEffect, controlDurationSeconds, criticalMultiplier);
        }
    }
}
