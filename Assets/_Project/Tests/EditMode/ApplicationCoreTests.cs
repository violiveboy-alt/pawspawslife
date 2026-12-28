using System;
using System.Collections.Generic;
using AnimaLife.Domain;
using NUnit.Framework;

namespace AnimaLife.Application.Tests
{
    public sealed class ApplicationCoreTests
    {
        private sealed class RecordingSystem : ITickSystem
        {
            private readonly List<long> _ticks;
            public int Order => 0;

            public RecordingSystem(List<long> ticks) => _ticks = ticks;
            public void Tick(SimulationTick tick) => _ticks.Add(tick.Value);
        }

        private sealed class MemoryRepository<T> : ISaveRepository<T>
        {
            private readonly Dictionary<string, SaveEnvelope<T>> _saves =
                new Dictionary<string, SaveEnvelope<T>>();

            public void Save(string slot, SaveEnvelope<T> envelope) => _saves[slot] = envelope;
            public SaveEnvelope<T> Load(string slot) => _saves[slot];
            public bool Exists(string slot) => _saves.ContainsKey(slot);
            public bool Delete(string slot) => _saves.Remove(slot);
        }

        [Test]
        public void Runtime_StepsSchedulerAndStopsWhenPaused()
        {
            var ticks = new List<long>();
            var clock = new SimulationClock(new SimulationTick(2));
            var scheduler = new SimulationScheduler();
            scheduler.Register(new RecordingSystem(ticks));
            var runtime = new SimulationRuntime(clock, scheduler);

            Assert.That(runtime.Step(3), Is.EqualTo(3));
            Assert.That(ticks, Is.EqualTo(new long[] { 3, 4, 5 }));

            clock.SetPaused(true);
            Assert.That(runtime.Step(2), Is.EqualTo(0));
            Assert.That(clock.CurrentTick.Value, Is.EqualTo(5));
        }

        [Test]
        public void SaveService_RoundTripsEnvelopeMetadata()
        {
            var repository = new MemoryRepository<string>();
            var service = new SaveGameService<string>(repository, 1, "0.1.0");

            service.Save("slot-1", 987UL, "world-state");
            var loaded = service.Load("slot-1");

            Assert.That(loaded.Payload, Is.EqualTo("world-state"));
            Assert.That(loaded.WorldSeed, Is.EqualTo(987UL));
            Assert.That(loaded.SchemaVersion, Is.EqualTo(1));
            Assert.That(loaded.GameVersion, Is.EqualTo("0.1.0"));
            Assert.That(loaded.SavedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
        }

        [Test]
        public void SaveService_RejectsUnsupportedSchema()
        {
            var repository = new MemoryRepository<string>();
            repository.Save("old", new SaveEnvelope<string>(
                2, "0.2.0", DateTime.UtcNow, 1UL, "payload"));
            var service = new SaveGameService<string>(repository, 1, "0.1.0");

            Assert.Throws<InvalidOperationException>(() => service.Load("old"));
        }

        [Test]
        public void SaveService_ReportsMissingSlot()
        {
            var service = new SaveGameService<string>(new MemoryRepository<string>(), 1, "0.1.0");
            Assert.Throws<InvalidOperationException>(() => service.Load("missing"));
        }
    }
}