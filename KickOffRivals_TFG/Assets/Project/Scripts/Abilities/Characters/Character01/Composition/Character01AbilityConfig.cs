using UnityEngine;
using KickOffRivals.Domain.Models;

namespace KickOffRivals.Composition
{
    [CreateAssetMenu(fileName = "Character01AbilityConfig", menuName = "Kick Off Rivals/Abilities/Character 01")]
    public sealed class Character01AbilityConfig : ScriptableObject
    {
        [Header("Habilidad normal")]
        [SerializeField] private float normalCooldown = 8f;
        [SerializeField] private float passWindow = 4f;
        [SerializeField] private float passMultiplier = 1.3f;

        [SerializeField]
        private float receiverSpeedMultiplier = 1.2f;

        [SerializeField]
        private float receiverBuffDuration = 2f;

        [Header("Ultimate")]
        [SerializeField] private float zoneRadius = 3f;
        [SerializeField] private float zoneDuration = 5f;

        [SerializeField]
        private float zoneSpeedMultiplier = 1.2f;

        [Header("Carga de ultimate - provisional")]
        [SerializeField, Range(0.01f, 1f)]
        private float passCharge = 0.15f;

        [SerializeField, Range(0.01f, 1f)]
        private float tackleCharge = 0.20f;

        [SerializeField, Range(0.01f, 1f)]
        private float orbCharge = 0.30f;

        public Character01AbilitySettings CreateSettings()
        {
            return new Character01AbilitySettings(
                normalCooldown,
                passWindow,
                passMultiplier,
                receiverSpeedMultiplier,
                receiverBuffDuration,
                zoneRadius,
                zoneDuration,
                zoneSpeedMultiplier,
                passCharge,
                tackleCharge,
                orbCharge);
        }
    }
}
