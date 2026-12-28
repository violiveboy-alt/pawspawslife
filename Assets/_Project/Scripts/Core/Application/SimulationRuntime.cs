#nullable enable
using System;
using AnimaLife.Domain;

namespace AnimaLife.Application
{
    /// <summary>Coordinates one deterministic simulation step without depending on Unity.</summary>
    public sealed class SimulationRuntime
    {
        private readonly SimulationClock _clock;
        private readonly SimulationScheduler _scheduler;

        public SimulationClock Clock => _clock;

        public SimulationRuntime(SimulationClock clock, SimulationScheduler scheduler)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
        }

        public bool Step(out SimulationTick tick)
        {
            if (_clock.IsPaused)
            {
                tick = _clock.CurrentTick;
                return false;
            }

            tick = _clock.Advance();
            _scheduler.RunTick(tick);
            return true;
        }

        public int Step(int requestedTicks)
        {
            if (requestedTicks < 0)
                throw new ArgumentOutOfRangeException(nameof(requestedTicks));

            int completed = 0;
            while (completed < requestedTicks && Step(out _))
                completed++;

            return completed;
        }
    }
}