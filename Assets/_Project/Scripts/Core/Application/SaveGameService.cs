#nullable enable
using System;
using AnimaLife.Domain;

namespace AnimaLife.Application
{
    /// <summary>Creates versioned save envelopes and delegates storage to an adapter.</summary>
    public sealed class SaveGameService<TPayload>
    {
        private readonly ISaveRepository<TPayload> _repository;
        private readonly int _schemaVersion;
        private readonly string _gameVersion;

        public SaveGameService(
            ISaveRepository<TPayload> repository,
            int schemaVersion,
            string gameVersion)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            if (schemaVersion <= 0)
                throw new ArgumentOutOfRangeException(nameof(schemaVersion));
            if (string.IsNullOrWhiteSpace(gameVersion))
                throw new ArgumentException("Game version is required.", nameof(gameVersion));

            _schemaVersion = schemaVersion;
            _gameVersion = gameVersion.Trim();
        }

        public void Save(string slot, ulong worldSeed, TPayload payload)
        {
            var envelope = new SaveEnvelope<TPayload>(
                _schemaVersion,
                _gameVersion,
                DateTime.UtcNow,
                worldSeed,
                payload);
            _repository.Save(slot, envelope);
        }

        public SaveEnvelope<TPayload> Load(string slot)
        {
            SaveEnvelope<TPayload> envelope = _repository.Load(slot);
            if (envelope == null)
                throw new InvalidOperationException("The requested save slot does not exist.");
            if (envelope.SchemaVersion != _schemaVersion)
                throw new InvalidOperationException(
                    "Unsupported save schema version: " + envelope.SchemaVersion + ".");
            return envelope;
        }

        public bool Exists(string slot) => _repository.Exists(slot);
        public bool Delete(string slot) => _repository.Delete(slot);
    }
}