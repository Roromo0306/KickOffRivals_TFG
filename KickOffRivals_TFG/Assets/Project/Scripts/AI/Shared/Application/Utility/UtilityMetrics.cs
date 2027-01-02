
using System;
using KickOffRivals.AI.Domain;
using KickOffRivals.Domain.Models;
using PlasticPipe.PlasticProtocol.Messages;

namespace KickOffRivals.AI.Application
{
    public static class UtilityMetrics
    {
        public static float Clamp01(float value)
        {
            return Math.Max(0f, Math.Min(1f, value));
        }

        public static float Distance(FieldPosition a, FieldPosition b)
        {
            float dx = a.X - b.X;
            float dz = a.Z - b.Z;

            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        public static void Direction(FieldPosition from, FieldPosition to, out float x, out float z)
        {
            x = to.X - from.X;
            z = to.Z - from.Z;

            float length = (float)Math.Sqrt(x * x + z * z);

            if (length <= 0.0001f)
            {
                x = 1f;
                z = 0f;
                return;
            }

            x /= length;
            z /= length;
        }

        public static float OpenSpace(BotContext context, FieldPosition position, float pressureRange)
        {
            float nearest = float.MaxValue;

            foreach (var player in context.Players)
            {
                if (player.Side == context.Self.Side)
                {
                    continue;
                }


                nearest = Math.Min(nearest, Distance(position, player.Position));
            }

            if (nearest == float.MaxValue)
            {
                return 1f;
            }

            return Clamp01(nearest / pressureRange);
        }

        public static float TeamSeparation(BotContext context, FieldPosition position, float desiredDistance)
        {
            float nearest = float.MaxValue;

            foreach (var player in context.Players)
            {
                if (player.Side != context.Self.Side || player.Id == context.Self.Id)
                {
                    continue;
                }

                nearest = Math.Min(nearest, Distance(position, player.Position));
            }

            if (nearest == float.MaxValue)
            {
                return 1f;
            }

            return Clamp01(nearest / desiredDistance);
        }

        public static float LineSafety(BotContext context, FieldPosition from, FieldPosition to)
        {
            float ax = to.X - from.X;
            float az = to.Z - from.Z;

            float lengthSquared = ax * ax + az * az;

            if (lengthSquared <= 0.0001f)
            {
                return 0f;
            }

            float minimumClearance = float.MaxValue;

            foreach (var opponent in context.Players)
            {
                if (opponent.Side == context.Self.Side)
                {
                    continue;
                }

                float px = opponent.Position.X - from.X;
                float pz = opponent.Position.Z - from.Z;

                float t = (px * ax + pz * az) / lengthSquared;

                // No considerar interceptores situados claramente detras del pase o del tiro.
                if (t <= 0.08f || t >= 0.94f)
                {
                    continue;
                }

                float closestX = from.X + ax * t;
                float closestZ = from.Z + az * t;

                float dx = opponent.Position.X - closestX;
                float dz = opponent.Position.Z - closestZ;

                float clearance = (float)Math.Sqrt(dx * dx + dz * dz);

                minimumClearance = Math.Min(minimumClearance, clearance);
            }

            if (minimumClearance == float.MaxValue)
            {
                return 1f;
            }

            //1.5 unidades libres equivalen a una trayectoria inicialmente segura.
            return Clamp01(minimumClearance / 1.5f);
        }

        public static float ShotAngleQuality(BotContext context)
        {
            Direction(context.OwnGoal, context.OpponentGoal, out float axisX, out float axisZ);

            Direction(context.Self.Position, context.OpponentGoal, out float shotX, out float shotZ);

            float dot = axisX * shotX + axisZ * shotZ;

            return Clamp01((dot + 1f) * 0.5f);
        }
    }
}
