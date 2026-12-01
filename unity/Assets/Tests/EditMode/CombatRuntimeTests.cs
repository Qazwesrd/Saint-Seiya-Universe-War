using NUnit.Framework;
using SaintSeiya.Game.Combat;

namespace SaintSeiya.Game.Tests
{
    public sealed class CombatRuntimeTests
    {
        private static CombatStats Stats()
        {
            return new CombatStats
            {
                maxHealth = 100,
                physicalAttack = 20,
                physicalDefense = 5,
                magicalAttack = 30,
                magicalDefense = 8,
                maxCosmo = 50,
                maxStamina = 40
            };
        }

        [Test]
        public void PhysicalDamageSubtractsDefense()
        {
            var rawDamage = DamageResolver.CalculateRaw(Stats(), DamageKind.Physical, 1f);
            var target = new CombatantRuntime("target", Stats());
            Assert.AreEqual(20, rawDamage);
            Assert.AreEqual(15, target.ReceiveDamage(rawDamage, DamageKind.Physical));
        }

        [Test]
        public void TrueDamageIgnoresDefense()
        {
            var rawDamage = DamageResolver.CalculateRaw(Stats(), DamageKind.True, 1f);
            var target = new CombatantRuntime("target", Stats());
            Assert.AreEqual(50, rawDamage);
            Assert.AreEqual(50, target.ReceiveDamage(rawDamage, DamageKind.True));
        }

        [Test]
        public void CriticalDamageUsesOnePointFiveMultiplier()
        {
            var target = new CombatantRuntime("target", Stats());
            Assert.AreEqual(22, target.ReceiveDamage(20, DamageKind.Physical, true));
        }

        [Test]
        public void GuardReducesIncomingDamage()
        {
            var target = new CombatantRuntime("test_target", Stats());
            target.SetGuarding(true);
            var applied = target.ReceiveDamage(20, DamageKind.True);
            Assert.AreEqual(7, applied);
            Assert.AreEqual(93, target.Health);
        }

        [Test]
        public void DamageCannotReduceHealthBelowZero()
        {
            var target = new CombatantRuntime("test_target", Stats());
            var applied = target.ReceiveDamage(500, DamageKind.True);
            Assert.AreEqual(100, applied);
            Assert.AreEqual(0, target.Health);
            Assert.IsTrue(target.IsDead);
            Assert.AreEqual(0, target.ReceiveDamage(10, DamageKind.True));
        }

        [Test]
        public void ControlStateExpiresAfterItsDuration()
        {
            var target = new CombatantRuntime("test_target", Stats());
            target.ApplyControl(CombatControlState.Knockdown, 1f);
            target.Tick(0.4f);
            Assert.AreEqual(CombatControlState.Knockdown, target.ControlState);
            target.Tick(0.6f);
            Assert.AreEqual(CombatControlState.Normal, target.ControlState);
        }

        [Test]
        public void StrongerControlEffectIsNotOverwrittenByWeakerEffect()
        {
            var target = new CombatantRuntime("test_target", Stats());
            target.ApplyControl(CombatControlState.Knockdown, 0.8f);
            target.ApplyControl(CombatControlState.HitStun, 1.2f);
            Assert.AreEqual(CombatControlState.Knockdown, target.ControlState);
            target.Tick(0.9f);
            Assert.AreEqual(CombatControlState.Normal, target.ControlState);
        }

        [Test]
        public void StrongerControlEffectReplacesWeakerEffect()
        {
            var target = new CombatantRuntime("test_target", Stats());
            target.ApplyControl(CombatControlState.HitStun, 0.8f);
            target.ApplyControl(CombatControlState.Knockdown, 0.4f);
            Assert.AreEqual(CombatControlState.Knockdown, target.ControlState);
            Assert.AreEqual(0.8f, target.ControlTimeRemaining, 0.001f);
        }

        [Test]
        public void SharedHitResolverAppliesDefenseCriticalAndControlInOnePass()
        {
            var attacker = new CombatantRuntime("attacker", Stats());
            var target = new CombatantRuntime("target", Stats());

            int applied = CombatHitResolver.ApplyRaw(attacker, target, 20, DamageKind.Physical,
                true, CombatControlState.HitStun, 0.4f, 1.5f);

            Assert.AreEqual(22, applied);
            Assert.AreEqual(78, target.Health);
            Assert.AreEqual(CombatControlState.HitStun, target.ControlState);
        }

        [Test]
        public void SharedHitResolverRejectsSelfHitsAndDeadAttackers()
        {
            var attacker = new CombatantRuntime("attacker", Stats());
            Assert.AreEqual(0, CombatHitResolver.ApplyRaw(attacker, attacker, 20,
                DamageKind.True, false, CombatControlState.Normal, 0f));

            var target = new CombatantRuntime("target", Stats());
            attacker.ReceiveDamage(100, DamageKind.True);
            Assert.AreEqual(0, CombatHitResolver.ApplyRaw(attacker, target, 20,
                DamageKind.True, false, CombatControlState.Normal, 0f));
            Assert.AreEqual(100, target.Health);
        }

        [Test]
        public void ResourceSpendingRejectsInsufficientAmount()
        {
            var target = new CombatantRuntime("test_target", Stats());
            Assert.IsFalse(target.SpendCosmo(51));
            Assert.AreEqual(50, target.Cosmo);
            Assert.IsTrue(target.SpendCosmo(20));
            Assert.AreEqual(30, target.Cosmo);
        }
    }
}
