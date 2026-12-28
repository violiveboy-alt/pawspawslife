#nullable enable
using System;

namespace AnimaLife.Domain
{
    public readonly struct EntityId : IEquatable<EntityId>
    {
        private readonly string? _value;

        public string Value => _value ?? string.Empty;
        public bool IsEmpty => string.IsNullOrEmpty(_value);

        public EntityId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Entity ID cannot be null or whitespace.", nameof(value));

            _value = value.Trim();
        }

        public static EntityId NewId() => new EntityId(Guid.NewGuid().ToString("N"));

        public bool Equals(EntityId other) =>
            string.Equals(Value, other.Value, StringComparison.Ordinal);

        public override bool Equals(object? obj) => obj is EntityId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value;

        public static bool operator ==(EntityId left, EntityId right) => left.Equals(right);
        public static bool operator !=(EntityId left, EntityId right) => !left.Equals(right);
    }
}
