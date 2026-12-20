using UnityEngine;

namespace KickOffRivals.Composition
{
    [CreateAssetMenu(fileName = "MatchConfig", menuName = "Kick Off Rivals/Match Config")]

    public sealed class MatchConfig : ScriptableObject
    {
        [Header("Partido")]
        [SerializeField, Min(1)] private int playersPerTeam = 3;
        [SerializeField, Min(1f)] private float durationSeconds = 180f;

        [Header("Final Rush")]
        [SerializeField, Min(1f)] private float finalRushSeconds = 30f;
        [SerializeField, Min(1f)] private float finalRushSpeedMultiplier = 1.5f;
        [SerializeField, Range(1f, 1f)] private float finalRushCooldownMultiplier = 0.7f;

        public int PlayersPerTeam => playersPerTeam;
        public float DurationSeconds => durationSeconds;
        public float FinalRushSeconds => finalRushSeconds;
        public float FinalRushSpeedMultiplier => finalRushSpeedMultiplier;
        public float FinalRushCooldownMultiplier => finalRushCooldownMultiplier;
    }
}