using System;

namespace AnimaLife.Domain
{
    public readonly struct SimulationTick : IEquatable<SimulationTick>, IComparable<SimulationTick>
    {
        public long Value { get; }

        public SimulationTick(long value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Simulation tick cannot be negative.");

            Value = value;
        }

        public SimulationTick Add(long ticks)
        {
            if (ticks < 0)
                throw new ArgumentOutOfRangeException(nameof(ticks), "Cannot move simulation time backwards.");

            return new SimulationTick(checked(Value + ticks));
        }

        public int CompareTo(SimulationTick other) => Value.CompareTo(other.Value);
        public bool Equals(SimulationTick other) => Value == other.Value;
        public override bool Equals(object obj) => obj is SimulationTick other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value.ToString();

        public static bool operator ==(SimulationTick left, SimulationTick right) => left.Equals(right);
        public static bool operator !=(SimulationTick left, SimulationTick right) => !left.Equals(right);
        public static bool operator <(SimulationTick left, SimulationTick right) => left.Value < right.Value;
        public static bool operator >(SimulationTick left, SimulationTick right) => left.Value > right.Value;
    }
}
