using UnityEngine;

namespace SaintSeiya.Game.Combat
{
    [DisallowMultipleComponent]
    public sealed class CombatantRuntimeBehaviour : MonoBehaviour
    {
        [SerializeField] private string combatantId;
        [SerializeField] private CombatStats stats = new CombatStats
        {
            maxHealth = 100,
            physicalAttack = 20,
            physicalDefense = 5,
            magicalAttack = 15,
            magicalDefense = 5,
            maxCosmo = 100,
            maxStamina = 100
        };

        public CombatantRuntime Runtime { get; private set; }

        private void Awake()
        {
            string id = string.IsNullOrWhiteSpace(combatantId) ? gameObject.name : combatantId.Trim();
            Runtime = new CombatantRuntime(id, stats);
            var motor = GetComponent<SideViewCharacterMotor>();
            if (motor != null)
                motor.BindCombatant(Runtime);
        }

        public int ReceiveDamage(int rawDamage, DamageKind kind, bool critical = false)
        {
            return Runtime == null ? 0 : Runtime.ReceiveDamage(rawDamage, kind, critical);
        }

        public void ApplyControl(CombatControlState state, float durationSeconds)
        {
            if (Runtime != null)
                Runtime.ApplyControl(state, durationSeconds);
        }

        private void Update()
        {
            if (Runtime != null)
                Runtime.Tick(Time.deltaTime);
        }
    }
}
