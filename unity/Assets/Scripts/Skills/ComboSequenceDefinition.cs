using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaintSeiya.Game.Skills
{
    [Serializable]
    public sealed class ComboStep
    {
        [SerializeField] private SkillDefinition skill;
        [SerializeField, Min(0.05f)] private float inputWindowSeconds = 0.8f;
        [SerializeField, Min(0f)] private float cancelWindowSeconds = 0.2f;

        public SkillDefinition Skill => skill;
        public float InputWindowSeconds => inputWindowSeconds;
        public float CancelWindowSeconds => cancelWindowSeconds;
    }

    [CreateAssetMenu(menuName = "Saint Seiya/Data/Combo Sequence", fileName = "Combo_")]
    public sealed class ComboSequenceDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField] private ComboStep[] steps = Array.Empty<ComboStep>();

        public string StableId => stableId;
        public string DisplayName => displayName;
        public int StepCount => steps == null ? 0 : steps.Length;
        public ComboStep GetStep(int index)
        {
            return steps != null && index >= 0 && index < steps.Length ? steps[index] : null;
        }

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(stableId))
                errors.Add("Combo stable ID is required.");
            if (steps == null || steps.Length < 2)
                errors.Add("A combo must contain at least two skill steps.");
            if (steps != null)
            {
                for (int i = 0; i < steps.Length; i++)
                {
                    if (steps[i] == null || steps[i].Skill == null)
                        errors.Add("Combo step " + i + " has no skill.");
                }
            }
            return errors;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            stableId = stableId == null ? string.Empty : stableId.Trim();
            displayName = displayName == null ? string.Empty : displayName.Trim();
        }
#endif
    }

    /// <summary>Runtime validator for the next expected skill in a player-configured combo.</summary>
    public sealed class ComboSequenceRuntime
    {
        private readonly ComboSequenceDefinition definition;
        private int nextStepIndex;
        private float inputTimeRemaining;

        public bool IsComplete { get; private set; }
        public int NextStepIndex => nextStepIndex;

        public ComboSequenceRuntime(ComboSequenceDefinition definition)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (definition.Validate().Count > 0)
                throw new ArgumentException("Combo definition is invalid.", nameof(definition));
            this.definition = definition;
        }

        public bool TryAdvance(string skillId)
        {
            if (IsComplete || string.IsNullOrWhiteSpace(skillId))
                return false;

            if (nextStepIndex > 0 && inputTimeRemaining <= 0f)
                Reset();

            ComboStep step = definition.GetStep(nextStepIndex);
            if (step == null || step.Skill == null
                || !string.Equals(step.Skill.StableId, skillId, StringComparison.Ordinal))
            {
                Reset();
                return false;
            }

            nextStepIndex++;
            if (nextStepIndex >= definition.StepCount)
            {
                IsComplete = true;
                inputTimeRemaining = 0f;
                return true;
            }

            inputTimeRemaining = step.InputWindowSeconds;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || nextStepIndex == 0 || IsComplete)
                return;

            inputTimeRemaining = Mathf.Max(0f, inputTimeRemaining - deltaSeconds);
            if (inputTimeRemaining <= 0f)
                Reset();
        }

        public void Reset()
        {
            nextStepIndex = 0;
            inputTimeRemaining = 0f;
            IsComplete = false;
        }
    }
}
