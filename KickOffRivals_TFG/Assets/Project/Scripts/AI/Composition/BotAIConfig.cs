using UnityEngine;
using KickOffRivals.AI.Domain;

namespace KickOffRivals.AI.Composition
{
    [CreateAssetMenu(fileName = "BotAIConfig", menuName = "Kick Off Rivals/AI/Bot AI Config")]
    public sealed class BotAIConfig : ScriptableObject
    {
        [Header("Decisiones")]
        [SerializeField, Min(0.05f)] private float decisionInterval = 0.25f;

        [SerializeField, Min(0.05f)] private float freeBallDecisionInterval = 0.10f;

        public float FreeBallDecisionInterval => freeBallDecisionInterval;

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


        [Header("Utility AI - W10")]
        [SerializeField] private bool useUtilityAI = true;

        [Header("Pesos de los criterios")]
        [SerializeField, Range(0f, 1f)] private float progressWeight = 0.20f;

        [SerializeField, Range(0f, 1f)] private float safetyWeight = 0.25f;

        [SerializeField, Range(0f, 1f)] private float distanceWeight = 0.20f;

        [SerializeField, Range(0f, 1f)] private float teamworkWeight = 0.20f;

        [SerializeField, Range(0f, 1f)] private float urgencyWeight = 0.15f;

        [Header("Prioridad de acciones")]
        [SerializeField, Min(0.1f)] private float shootBias = 1.20f;

        [SerializeField, Min(0.1f)] private float passBias = 1.06f;

        [SerializeField, Min(0.1f)] private float moveBias = 0.92f;

        [SerializeField, Min(0.1f)] private float tackleBias = 1.15f;

        [Header("Estabilidad")]
        [SerializeField, Range(0f, 1f)] private float switchMargin = 0.10f;

        [Header("Analisis de Utility AI")]
        [SerializeField] private bool showUtilityScores = true;

        [SerializeField, Min(0.25f)] private float utilityLogInterval = 2f;

        [Header("Depuracion")]
        [SerializeField] private bool showDebugLines = true;

        public bool ShowDebugLines => showDebugLines;

        public bool UseUtilityAI => useUtilityAI;
        public bool ShowUtilityScores => showUtilityScores;
        public float UtilityLogInterval => utilityLogInterval;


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

        public UtilityAISettings CreateUtilitySettings()
        {
            return new UtilityAISettings(
                progressWeight,
                safetyWeight,
                distanceWeight,
                teamworkWeight,
                urgencyWeight,
                switchMargin,
                shootBias,
                passBias,
                moveBias,
                tackleBias);
        }

    }
}
