
using UnityEngine;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Composition
{
    [CreateAssetMenu(
        fileName = "BotAIConfig",
        menuName = "Kick Off Rivals/AI/Bot AI Config")]
    public sealed class BotAIConfig : ScriptableObject
    {
        [Header("Decisiones")]
        [SerializeField, Min(0.05f)] private float decisionInterval = 0.25f;

        [SerializeField, Min(0.1f)] private float actionInterval = 1f;

        [Header("Movimiento")]
        [SerializeField, Min(0.05f)] private float stopDistance = 0.4f;

        [SerializeField, Min(1f)] private float turningSpeed = 600f;

        [Header("Acciones")]
        [SerializeField, Min(0.1f)] private float shootingRange = 7f;

        [SerializeField, Min(0.1f)] private float pressureRange = 2.3f;

        [SerializeField, Min(0.1f)] private float passingRange = 9f;

        [SerializeField, Min(0.1f)] private float tackleRange = 1.35f;

        [SerializeField, Min(0.1f)] private float tackleCooldown = 2.2f;

        [Header("Posicionamiento")]
        [SerializeField, Min(0.1f)] private float supportLead = 2.5f;

        [SerializeField, Min(0.1f)] private float supportLateral = 2.1f;

        [SerializeField, Min(0.1f)] private float defenseAdvance = 3.2f;

        [Header("Depuracion")]
        [SerializeField] private bool showDebugLines = true;

        public bool ShowDebugLines => showDebugLines;

        public BotSettings CreateSettings()
        {
            return new BotSettings(
                decisionInterval,
                stopDistance,
                shootingRange,
                pressureRange,
                passingRange,
                tackleRange,
                tackleCooldown,
                supportLead,
                supportLateral,
                defenseAdvance,
                turningSpeed,
                actionInterval);
        }
    }
}
