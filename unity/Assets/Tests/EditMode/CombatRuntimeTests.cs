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
            var damage = DamageResolver.Calculate(Stats(), Stats(), DamageKind.Physical, 1f);
            Assert.AreEqual(15, damage);
        }

        [Test]
        public void TrueDamageIgnoresDefense()
        {
            var damage = DamageResolver.Calculate(Stats(), Stats(), DamageKind.True, 1f);
            Assert.AreEqual(50, damage);
        }

        [Test]
        public void CriticalDamageUsesOnePointFiveMultiplier()
        {
            var damage = DamageResolver.Calculate(Stats(), Stats(), DamageKind.Physical, 1f, true);
            Assert.AreEqual(22, damage);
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
