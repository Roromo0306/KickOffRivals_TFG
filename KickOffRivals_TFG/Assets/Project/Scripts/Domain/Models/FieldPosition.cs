namespace KickOffRivals.Domain.Models
{
    public readonly struct FieldPosition
    {
        public float X { get; }
        public float Z { get; }

        public FieldPosition(float x, float z)
        {
            X = x;
            Z = z;
        }
    }
}