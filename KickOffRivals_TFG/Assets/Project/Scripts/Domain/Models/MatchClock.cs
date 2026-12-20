using JetBrains.Annotations;
using System;
using System.Diagnostics.Tracing;

namespace KickOffRivals.Domain.Models
{
    public sealed class MatchClock
    {
        public float RemainingSeconds { get; private set; }
        public float FinalRushSeconds { get; }
        public bool IsFinished {  get; private set; }

        public bool IsFinalRush => !IsFinished && RemainingSeconds <= FinalRushSeconds;

        public event Action Changed;
        public event Action Completed;

        public MatchClock(float durationSeconds, float finalRushSeconds)
        {
            if (!IsPositiveFinite(durationSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(durationSeconds));
            } 

            if(!IsPositiveFinite(finalRushSeconds) || finalRushSeconds >= durationSeconds)
            {
                throw new ArgumentOutOfRangeException(nameof(finalRushSeconds));
            }

            RemainingSeconds = durationSeconds;
            FinalRushSeconds = finalRushSeconds;
            IsFinished = false;

        }

        public void Tick(float deltaTime)
        {
            if(float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            if(IsFinished || deltaTime == 0f)
            {
                return;
            }

            int before = (int)Math.Ceiling(RemainingSeconds);
            bool wasFinalRush = IsFinalRush;
            RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaTime);

            if(RemainingSeconds == 0f)
            {
                IsFinished = true;
            }

            int after = (int)Math.Ceiling(RemainingSeconds);

            if(before != after || wasFinalRush != IsFinalRush || IsFinished)
            {
                Changed?.Invoke();
            }

            if (IsFinished)
            {
                Completed?.Invoke();
            }
        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
        }

    }
}