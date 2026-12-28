using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace AnimaLife.Domain.Tests
{
    public sealed class DomainCoreTests
    {
        private sealed class PingEvent : IDomainEvent { }

        private sealed class RecordingSystem : ITickSystem
        {
            private readonly string _name;
            private readonly List<string> _log;
            public int Order { get; }

            public RecordingSystem(string name, int order, List<string> log)
            {
                _name = name;
                Order = order;
                _log = log;
            }

            public void Tick(SimulationTick currentTick)
            {
                _log.Add(_name + ":" + currentTick.Value);
            }
        }

        [Test]
        public void EntityId_SameValue_AreEqual()
        {
            EntityId first = new EntityId("animal-001");
            EntityId second = new EntityId("animal-001");
            Assert.That(first, Is.EqualTo(second));
            Assert.That(first.IsEmpty, Is.False);
        }

        [Test]
        public void EntityId_Whitespace_Throws()
        {
            Assert.Throws<ArgumentException>(() => new EntityId("  "));
        }

        [Test]
        public void RandomSource_SameSeed_ProducesSameSequence()
        {
            var first = new XorShiftRandomSource(123456UL);
            var second = new XorShiftRandomSource(123456UL);
            for (int i = 0; i < 32; i++)
                Assert.That(first.NextUInt64(), Is.EqualTo(second.NextUInt64()));
        }

        [Test]
        public void RandomSource_NextInt_StaysInsideHalfOpenRange()
        {
            var random = new XorShiftRandomSource(42UL);
            for (int i = 0; i < 500; i++)
            {
                int value = random.NextInt(-3, 8);
                Assert.That(value, Is.GreaterThanOrEqualTo(-3));
                Assert.That(value, Is.LessThan(8));
            }
        }

        [Test]
        public void EventBus_DisposedSubscription_StopsReceivingEvents()
        {
            var bus = new EventBus();
            int received = 0;
            IDisposable subscription = bus.Subscribe<PingEvent>(_ => received++);
            bus.Publish(new PingEvent());
            subscription.Dispose();
            bus.Publish(new PingEvent());
            Assert.That(received, Is.EqualTo(1));
        }

        [Test]
        public void Scheduler_RunsByOrderAndKeepsRegistrationOrderForTies()
        {
            var log = new List<string>();
            var scheduler = new SimulationScheduler();
            scheduler.Register(new RecordingSystem("late", 20, log));
            scheduler.Register(new RecordingSystem("first", 10, log));
            scheduler.Register(new RecordingSystem("second", 10, log));
            scheduler.RunTick(new SimulationTick(7));

            Assert.That(log, Is.EqualTo(new[] { "first:7", "second:7", "late:7" }));
        }

        [Test]
        public void SimulationClock_PausePreventsAdvancement()
        {
            var clock = new SimulationClock(new SimulationTick(5));
            clock.SetPaused(true);
            Assert.That(clock.Advance(), Is.EqualTo(new SimulationTick(5)));
            Assert.That(clock.Advance(10), Is.EqualTo(new SimulationTick(5)));

            clock.SetPaused(false);
            Assert.That(clock.Advance(2), Is.EqualTo(new SimulationTick(7)));
        }
    }
}
