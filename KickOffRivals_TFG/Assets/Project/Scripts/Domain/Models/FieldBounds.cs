using JetBrains.Annotations;
using System;

namespace KickOffRivals.Domain.Models
{
    public sealed class FieldBounds
    {
        public float HalfWidth { get; }
        public float HalfDepth { get; }

        public FieldBounds(float halfWidth, float halfDepth)
        {
            if(float.IsNaN(halfWidth) || float.IsInfinity(halfWidth) || halfWidth <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(halfWidth));   
            }

            if (float.IsNaN(halfDepth) || float.IsInfinity(halfDepth) || halfDepth <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(halfDepth));
            }

            HalfWidth = halfWidth;
            HalfDepth = halfDepth;
        }

        public FieldPosition Clamp(FieldPosition position)
        {
            float clampedX = Math.Max(-HalfWidth, Math.Min(HalfWidth, position.X));
            float clampedZ = Math.Max(-HalfDepth, Math.Min(HalfDepth, position.Z));

            return new FieldPosition(clampedX, clampedZ);
        }


    }
    
}