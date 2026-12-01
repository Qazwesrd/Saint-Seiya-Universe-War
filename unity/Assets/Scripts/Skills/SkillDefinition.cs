using UnityEngine;

namespace SaintSeiya.Game.Skills
{
    public enum SkillDamageKind { Physical = 0, Magical = 1 }
    public enum SkillControlEffect { None = 0, Hitstun = 1, Knockdown = 2, Launch = 3, Airborne = 4 }

    /// <summary>Data contract for skills; balance values and actual skill assets are authored from v1.4.</summary>
    [CreateAssetMenu(menuName = "Saint Seiya/Data/Skill", fileName = "Skill_")]
    public sealed class SkillDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private SkillDamageKind damageKind;
        [SerializeField] private SkillControlEffect controlEffect;
        [SerializeField, Min(0f)] private float basePower;
        [SerializeField, Min(0f)] private float cooldownSeconds;
        [SerializeField, Min(0f)] private float resourceCost;

        public string StableId => stableId;
        public string DisplayName => displayName;
        public string Description => description;
        public SkillDamageKind DamageKind => damageKind;
        public SkillControlEffect ControlEffect => controlEffect;
        public float BasePower => basePower;
        public float CooldownSeconds => cooldownSeconds;
        public float ResourceCost => resourceCost;

#if UNITY_EDITOR
        private void OnValidate()
        {
            stableId = stableId?.Trim();
            displayName = displayName?.Trim();
            basePower = Mathf.Max(0f, basePower);
            cooldownSeconds = Mathf.Max(0f, cooldownSeconds);
            resourceCost = Mathf.Max(0f, resourceCost);
        }
#endif
    }
}
