using UnityEngine;

namespace SaintSeiya.Game.Data
{
    public enum FactionId
    {
        Unassigned = 0,
        Sanctuary = 1,
        Underworld = 2,
        SeaRealm = 3,
        DivineRealm = 4,
        DarkSaints = 5
    }

    /// <summary>
    /// Schema only. No production roster entries are created until the v1.4 source roster is imported.
    /// </summary>
    [CreateAssetMenu(menuName = "Saint Seiya/Data/Character Archetype", fileName = "CharacterArchetype_")]
    public sealed class CharacterArchetypeDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string designNotes;
        [SerializeField] private FactionId faction = FactionId.Unassigned;
        [SerializeField] private bool isIndependentDarkClass;
        [SerializeField] private bool isSpecialDeityClass;

        public string StableId => stableId;
        public string DisplayName => displayName;
        public string DesignNotes => designNotes;
        public FactionId Faction => faction;
        public bool IsIndependentDarkClass => isIndependentDarkClass;
        public bool IsSpecialDeityClass => isSpecialDeityClass;

#if UNITY_EDITOR
        private void OnValidate()
        {
            stableId = stableId?.Trim();
            displayName = displayName?.Trim();
        }
#endif
    }
}
