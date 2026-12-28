using System;
using System.Collections.Generic;

namespace AnimaLife.Domain
{
    /// <summary>Runs registered systems in stable order when a simulation tick is requested.</summary>
    public sealed class SimulationScheduler
    {
        private readonly List<Registration> _systems = new List<Registration>();
        private long _nextSequence;

        public int SystemCount => _systems.Count;

        public void Register(ITickSystem system)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));
            for (int i = 0; i < _systems.Count; i++)
            {
                if (ReferenceEquals(_systems[i].System, system))
                    throw new InvalidOperationException("System is already registered.");
            }

            _systems.Add(new Registration(system, _nextSequence++));
            _systems.Sort(Registration.Compare);
        }

        public bool Unregister(ITickSystem system)
        {
            if (system == null) return false;
            for (int i = 0; i < _systems.Count; i++)
            {
                if (!ReferenceEquals(_systems[i].System, system)) continue;
                _systems.RemoveAt(i);
                return true;
            }

            return false;
        }

        public void RunTick(SimulationTick tick)
        {
            Registration[] snapshot = _systems.ToArray();
            foreach (Registration registration in snapshot)
                registration.System.Tick(tick);
        }

        private readonly struct Registration
        {
            public ITickSystem System { get; }
            private long Sequence { get; }

            public Registration(ITickSystem system, long sequence)
            {
                System = system;
                Sequence = sequence;
            }

            public static int Compare(Registration left, Registration right)
            {
                int orderComparison = left.System.Order.CompareTo(right.System.Order);
                return orderComparison != 0
                    ? orderComparison
                    : left.Sequence.CompareTo(right.Sequence);
            }
        }
    }
}
