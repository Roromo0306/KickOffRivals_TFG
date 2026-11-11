using System;

namespace KickOffRivals.Application.Services
{
    public readonly struct BallKick
    {
        public float DirectionX { get; }
        public float DirectionZ { get; }

        public float Speed {  get; }

        public BallKick(float x, float z, float speed)
        {
            double magnitude = Math.Sqrt((double)x*x + (double)z*z);

            if(magnitude < 0.0001 || double.IsNaN(magnitude) || double.IsInfinity(magnitude) || float.IsNaN(speed) || float.IsInfinity(speed) || speed <= 0f)
            {
                throw new ArgumentException("Los parámetros del golpe no son válidos.");
            }

            DirectionX = (float)(x/magnitude);
            DirectionZ = (float)(z / magnitude);
            Speed = speed;
        }
    }
}