using System.Collections.Generic;
using UnityEngine;

namespace SaintSeiya.Game.Skills
{
    [CreateAssetMenu(menuName = "Saint Seiya/Data/Skill Loadout", fileName = "SkillLoadout_")]
    public sealed class SkillLoadoutDefinition : ScriptableObject
    {
        public const int SlotCount = 8;
        [SerializeField] private SkillDefinition[] slots = new SkillDefinition[SlotCount];

        public SkillDefinition GetSlot(int index)
        {
            if (index < 0 || index >= SlotCount)
                return null;
            return slots != null && index < slots.Length ? slots[index] : null;
        }

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (slots == null || slots.Length != SlotCount)
            {
                errors.Add("A skill loadout must contain exactly eight slots.");
                return errors;
            }

            var seen = new HashSet<string>();
            for (int i = 0; i < slots.Length; i++)
            {
                SkillDefinition skill = slots[i];
                if (skill == null || string.IsNullOrWhiteSpace(skill.StableId))
                    continue;

                if (!seen.Add(skill.StableId))
                    errors.Add("Duplicate skill ID in loadout: " + skill.StableId);
            }
            return errors;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (slots == null)
                slots = new SkillDefinition[SlotCount];
            else if (slots.Length != SlotCount)
            {
                var resized = new SkillDefinition[SlotCount];
                for (int i = 0; i < Mathf.Min(slots.Length, SlotCount); i++)
                    resized[i] = slots[i];
                slots = resized;
            }
        }
#endif
    }
}
