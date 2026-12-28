using System;

namespace AnimaLife.Domain
{
    public sealed class SimulationClock
    {
        public SimulationTick CurrentTick { get; private set; }
        public bool IsPaused { get; private set; }

        public SimulationClock(SimulationTick initialTick)
        {
            CurrentTick = initialTick;
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
        }

        public SimulationTick Advance()
        {
            if (!IsPaused)
                CurrentTick = CurrentTick.Add(1);

            return CurrentTick;
        }

        public SimulationTick Advance(long tickCount)
        {
            if (tickCount < 0)
                throw new ArgumentOutOfRangeException(nameof(tickCount));

            if (!IsPaused && tickCount > 0)
                CurrentTick = CurrentTick.Add(tickCount);

            return CurrentTick;
        }
    }
}
