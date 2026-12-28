#nullable enable
using System;
using System.IO;
using AnimaLife.Application;
using AnimaLife.Infrastructure;
using NUnit.Framework;

namespace AnimaLife.Domain.Tests
{
    public sealed class SavePersistenceTests
    {
        public sealed class TestPayload
        {
            public string DisplayName { get; set; } = string.Empty;
            public int Level { get; set; }
        }

        private string _directory = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "AnimaLifeTests",
                Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void JsonRepository_RoundTripsEnvelopeAndPayload()
        {
            var repository = new JsonSaveRepository<TestPayload>(_directory);
            var service = new SaveGameService<TestPayload>(repository, 1, "0.1.0");

            service.Save("slot_01", 987654321UL, new TestPayload
            {
                DisplayName = "Moss",
                Level = 4
            });

            var loaded = service.Load("slot_01");

            Assert.That(loaded.SchemaVersion, Is.EqualTo(1));
            Assert.That(loaded.GameVersion, Is.EqualTo("0.1.0"));
            Assert.That(loaded.WorldSeed, Is.EqualTo(987654321UL));
            Assert.That(loaded.Payload.DisplayName, Is.EqualTo("Moss"));
            Assert.That(loaded.Payload.Level, Is.EqualTo(4));
            Assert.That(service.Exists("slot_01"), Is.True);
        }

        [Test]
        public void JsonRepository_RejectsPathTraversalSlot()
        {
            var repository = new JsonSaveRepository<TestPayload>(_directory);

            Assert.Throws<ArgumentException>(() => repository.Exists("../outside"));
        }

        [Test]
        public void JsonRepository_DeletesExistingSlot()
        {
            var repository = new JsonSaveRepository<TestPayload>(_directory);
            var service = new SaveGameService<TestPayload>(repository, 1, "0.1.0");
            service.Save("quick", 1UL, new TestPayload { DisplayName = "Fern" });

            Assert.That(service.Delete("quick"), Is.True);
            Assert.That(service.Exists("quick"), Is.False);
            Assert.That(service.Delete("quick"), Is.False);
        }
    }
}
