using System;
using UnityEngine;

namespace SaintSeiya.Game.Combat
{
    public enum DamageKind { Physical = 0, Magical = 1, True = 2 }
    public enum CombatControlState { Normal = 0, HitStun = 1, Knockdown = 2, Airborne = 3, GuardBreak = 4 }

    [Serializable]
    public struct CombatStats
    {
        [Min(1)] public int maxHealth;
        [Min(0)] public int physicalAttack;
        [Min(0)] public int physicalDefense;
        [Min(0)] public int magicalAttack;
        [Min(0)] public int magicalDefense;
        [Min(0)] public int maxCosmo;
        [Min(0)] public int maxStamina;

        public static CombatStats CreateDefault()
        {
            return new CombatStats { maxHealth = 100, physicalAttack = 10, physicalDefense = 5,
                magicalAttack = 10, magicalDefense = 5, maxCosmo = 100, maxStamina = 100 };
        }
    }

    [Serializable]
    public sealed class CombatantRuntime
    {
        public string StableId { get; private set; }
        public CombatStats Stats { get; private set; }
        public int Health { get; private set; }
        public int Cosmo { get; private set; }
        public int Stamina { get; private set; }
        public bool IsDead => Health <= 0;
        public bool IsGuarding { get; private set; }
        public CombatControlState ControlState { get; private set; }
        public float ControlTimeRemaining { get; private set; }

        public CombatantRuntime(string stableId, CombatStats stats)
        {
            if (string.IsNullOrWhiteSpace(stableId))
                throw new ArgumentException("Combatant ID is required.", nameof(stableId));
            StableId = stableId.Trim();
            var normalizedStats = stats;
            normalizedStats.maxHealth = Mathf.Max(1, normalizedStats.maxHealth);
            normalizedStats.maxCosmo = Mathf.Max(0, normalizedStats.maxCosmo);
            normalizedStats.maxStamina = Mathf.Max(0, normalizedStats.maxStamina);
            normalizedStats.physicalAttack = Mathf.Max(0, normalizedStats.physicalAttack);
            normalizedStats.physicalDefense = Mathf.Max(0, normalizedStats.physicalDefense);
            normalizedStats.magicalAttack = Mathf.Max(0, normalizedStats.magicalAttack);
            normalizedStats.magicalDefense = Mathf.Max(0, normalizedStats.magicalDefense);
            Stats = normalizedStats;
            Health = Stats.maxHealth;
            Cosmo = Stats.maxCosmo;
            Stamina = Stats.maxStamina;
            ControlState = CombatControlState.Normal;
        }

        public int ReceiveDamage(int rawDamage, DamageKind kind, bool isCritical = false, float criticalMultiplier = 1.5f)
        {
            if (IsDead || rawDamage <= 0) return 0;
            int defense = kind == DamageKind.Physical ? Stats.physicalDefense
                : kind == DamageKind.Magical ? Stats.magicalDefense : 0;
            float guardMultiplier = IsGuarding ? 0.35f : 1f;
            float criticalScale = isCritical ? Mathf.Max(1f, criticalMultiplier) : 1f;
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(0, rawDamage - defense) * guardMultiplier * criticalScale));
            int applied = Mathf.Min(Health, finalDamage);
            Health -= applied;
            return applied;
        }

        public bool SpendCosmo(int amount)
        {
            if (amount < 0 || Cosmo < amount || IsDead) return false;
            Cosmo -= amount;
            return true;
        }

        public bool SpendStamina(int amount)
        {
            if (amount < 0 || Stamina < amount || IsDead) return false;
            Stamina -= amount;
            return true;
        }

        public void RestoreHealth(int amount)
        {
            if (amount > 0 && !IsDead) Health = Mathf.Min(Stats.maxHealth, Health + amount);
        }
        public void RestoreCosmo(int amount)
        {
            if (amount > 0 && !IsDead) Cosmo = Mathf.Min(Stats.maxCosmo, Cosmo + amount);
        }
        public void RestoreStamina(int amount)
        {
            if (amount > 0 && !IsDead) Stamina = Mathf.Min(Stats.maxStamina, Stamina + amount);
        }

        public void SetGuarding(bool guarding)
        {
            IsGuarding = guarding && !IsDead && ControlState == CombatControlState.Normal;
        }

        public void ApplyControl(CombatControlState state, float durationSeconds)
        {
            if (IsDead || state == CombatControlState.Normal || durationSeconds <= 0f) return;
            int incomingPriority = ControlPriority(state);
            int currentPriority = ControlPriority(ControlState);
            if (ControlState == CombatControlState.Normal)
            {
                ControlState = state;
                ControlTimeRemaining = durationSeconds;
            }
            else if (incomingPriority > currentPriority)
            {
                ControlState = state;
                ControlTimeRemaining = Mathf.Max(ControlTimeRemaining, durationSeconds);
            }
            else if (incomingPriority == currentPriority)
                ControlTimeRemaining = Mathf.Max(ControlTimeRemaining, durationSeconds);

            IsGuarding = false;
        }

        private static int ControlPriority(CombatControlState state)
        {
            switch (state)
            {
                case CombatControlState.HitStun: return 1;
                case CombatControlState.Airborne: return 2;
                case CombatControlState.Knockdown: return 3;
                case CombatControlState.GuardBreak: return 4;
                default: return 0;
            }
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || ControlState == CombatControlState.Normal) return;
            ControlTimeRemaining = Mathf.Max(0f, ControlTimeRemaining - deltaSeconds);
            if (ControlTimeRemaining <= 0f) ControlState = CombatControlState.Normal;
        }
    }

    public static class DamageResolver
    {
        /// <summary>Returns raw attack power before target defense, guard, and critical-hit modifiers.</summary>
        public static int CalculateRaw(CombatStats attacker, DamageKind kind, float powerRatio)
        {
            if (powerRatio <= 0f) return 0;
            int attack = kind == DamageKind.Physical ? attacker.physicalAttack
                : kind == DamageKind.Magical ? attacker.magicalAttack
                : attacker.physicalAttack + attacker.magicalAttack;
            return Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(1, attack) * powerRatio));
        }
    }
}
