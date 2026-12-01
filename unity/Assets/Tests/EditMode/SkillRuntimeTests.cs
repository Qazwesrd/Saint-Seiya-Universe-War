using System.Reflection;
using NUnit.Framework;
using SaintSeiya.Game.Combat;
using SaintSeiya.Game.Skills;
using UnityEngine;

namespace SaintSeiya.Game.Tests
{
    public sealed class SkillRuntimeTests
    {
        private SkillDefinition CreateSkill(string id, float cost, float cooldown)
        {
            var skill = ScriptableObject.CreateInstance<SkillDefinition>();
            SetField(skill, "stableId", id);
            SetField(skill, "resourceCost", cost);
            SetField(skill, "cooldownSeconds", cooldown);
            return skill;
        }

        private static void SetField(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        private static CombatStats Stats()
        {
            return new CombatStats { maxHealth = 100, physicalAttack = 10, magicalAttack = 10,
                maxCosmo = 50, maxStamina = 50 };
        }

        [Test]
        public void SkillSlotSpendsCosmoAndStartsCooldown()
        {
            var skill = CreateSkill("skill_test", 5f, 2f);
            var owner = new CombatantRuntime("owner", Stats());
            var slot = new SkillSlotRuntime("skill_test");

            Assert.IsTrue(slot.TryStart(skill, owner));
            Assert.AreEqual(45, owner.Cosmo);
            Assert.IsFalse(slot.IsReady);
            Assert.IsFalse(slot.TryStart(skill, owner));

            slot.Tick(2f);
            Assert.IsTrue(slot.IsReady);
            Object.DestroyImmediate(skill);
        }

        [Test]
        public void SkillSlotRejectsInsufficientCosmo()
        {
            var skill = CreateSkill("skill_expensive", 80f, 1f);
            var owner = new CombatantRuntime("owner", Stats());
            var slot = new SkillSlotRuntime("skill_expensive");

            Assert.IsFalse(slot.TryStart(skill, owner));
            Assert.AreEqual(50, owner.Cosmo);
            Object.DestroyImmediate(skill);
        }

        [Test]
        public void SkillSlotRejectsActivationDuringCrowdControl()
        {
            var skill = CreateSkill("skill_stun_test", 5f, 1f);
            var owner = new CombatantRuntime("owner", Stats());
            owner.ApplyControl(CombatControlState.HitStun, 1f);
            var slot = new SkillSlotRuntime("skill_stun_test");

            Assert.IsFalse(slot.TryStart(skill, owner));
            Assert.AreEqual(50, owner.Cosmo);
            Object.DestroyImmediate(skill);
        }

        [Test]
        public void ComboRuntimeRequiresOrderedSkillsWithinWindow()
        {
            var first = CreateSkill("skill_first", 0f, 0f);
            var second = CreateSkill("skill_second", 0f, 0f);
            var stepOne = new ComboStep();
            var stepTwo = new ComboStep();
            SetField(stepOne, "skill", first);
            SetField(stepTwo, "skill", second);
            SetField(stepOne, "inputWindowSeconds", 0.8f);

            var combo = ScriptableObject.CreateInstance<ComboSequenceDefinition>();
            SetField(combo, "stableId", "combo_test");
            SetField(combo, "steps", new[] { stepOne, stepTwo });

            var runtime = new ComboSequenceRuntime(combo);
            Assert.IsTrue(runtime.TryAdvance("skill_first"));
            runtime.Tick(0.2f);
            Assert.IsTrue(runtime.TryAdvance("skill_second"));
            Assert.IsTrue(runtime.IsComplete);

            Object.DestroyImmediate(combo);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void ComboRuntimeResetsWhenTheWrongSkillIsPressed()
        {
            var first = CreateSkill("skill_first", 0f, 0f);
            var second = CreateSkill("skill_second", 0f, 0f);
            var stepOne = new ComboStep();
            var stepTwo = new ComboStep();
            SetField(stepOne, "skill", first);
            SetField(stepTwo, "skill", second);
            var combo = ScriptableObject.CreateInstance<ComboSequenceDefinition>();
            SetField(combo, "stableId", "combo_wrong_input");
            SetField(combo, "steps", new[] { stepOne, stepTwo });

            var runtime = new ComboSequenceRuntime(combo);
            Assert.IsTrue(runtime.TryAdvance("skill_first"));
            Assert.IsFalse(runtime.TryAdvance("skill_wrong"));
            Assert.AreEqual(0, runtime.NextStepIndex);
            Assert.IsFalse(runtime.IsComplete);

            Object.DestroyImmediate(combo);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void ComboRuntimeResetsAfterInputWindowExpires()
        {
            var first = CreateSkill("skill_first", 0f, 0f);
            var second = CreateSkill("skill_second", 0f, 0f);
            var stepOne = new ComboStep();
            var stepTwo = new ComboStep();
            SetField(stepOne, "skill", first);
            SetField(stepTwo, "skill", second);
            var combo = ScriptableObject.CreateInstance<ComboSequenceDefinition>();
            SetField(combo, "stableId", "combo_timeout");
            SetField(combo, "steps", new[] { stepOne, stepTwo });

            var runtime = new ComboSequenceRuntime(combo);
            Assert.IsTrue(runtime.TryAdvance("skill_first"));
            runtime.Tick(1f);
            Assert.IsFalse(runtime.TryAdvance("skill_second"));
            Assert.AreEqual(0, runtime.NextStepIndex);

            Object.DestroyImmediate(combo);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }
    }
}
