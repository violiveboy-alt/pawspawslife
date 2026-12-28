#nullable enable
using System;

namespace AnimaLife.Domain
{
    public sealed class SaveEnvelope<TPayload>
    {
        public int SchemaVersion { get; }
        public string GameVersion { get; }
        public DateTime SavedAtUtc { get; }
        public ulong WorldSeed { get; }
        public TPayload Payload { get; }

        public SaveEnvelope(
            int schemaVersion,
            string gameVersion,
            DateTime savedAtUtc,
            ulong worldSeed,
            TPayload payload)
        {
            if (schemaVersion <= 0)
                throw new ArgumentOutOfRangeException(nameof(schemaVersion));
            if (string.IsNullOrWhiteSpace(gameVersion))
                throw new ArgumentException("Game version is required.", nameof(gameVersion));
            if (ReferenceEquals(payload, null))
                throw new ArgumentNullException(nameof(payload));

            SchemaVersion = schemaVersion;
            GameVersion = gameVersion.Trim();
            SavedAtUtc = savedAtUtc.Kind == DateTimeKind.Utc
                ? savedAtUtc
                : savedAtUtc.ToUniversalTime();
            WorldSeed = worldSeed;
            Payload = payload;
        }
    }
}
