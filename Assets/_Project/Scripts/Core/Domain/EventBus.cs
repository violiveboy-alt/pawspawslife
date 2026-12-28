#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace AnimaLife.Domain
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers =
            new Dictionary<Type, List<Delegate>>();

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
            where TEvent : IDomainEvent
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            Type eventType = typeof(TEvent);
            if (!_handlers.TryGetValue(eventType, out List<Delegate>? list))
            {
                list = new List<Delegate>();
                _handlers.Add(eventType, list);
            }

            list.Add(handler);
            return new Subscription<TEvent>(this, handler);
        }

        public void Publish<TEvent>(TEvent domainEvent)
            where TEvent : IDomainEvent
        {
            if (domainEvent == null) throw new ArgumentNullException(nameof(domainEvent));
            if (!_handlers.TryGetValue(typeof(TEvent), out List<Delegate>? list))
                return;

            Delegate[] snapshot = list.ToArray();
            foreach (Delegate item in snapshot)
                ((Action<TEvent>)item)(domainEvent);
        }

        private void Unsubscribe<TEvent>(Action<TEvent> handler)
            where TEvent : IDomainEvent
        {
            if (!_handlers.TryGetValue(typeof(TEvent), out List<Delegate>? list))
                return;

            list.Remove(handler);
            if (list.Count == 0)
                _handlers.Remove(typeof(TEvent));
        }

        private sealed class Subscription<TEvent> : IDisposable
            where TEvent : IDomainEvent
        {
            private EventBus? _owner;
            private Action<TEvent>? _handler;

            public Subscription(EventBus owner, Action<TEvent> handler)
            {
                _owner = owner;
                _handler = handler;
            }

            public void Dispose()
            {
                if (_owner == null || _handler == null) return;
                _owner.Unsubscribe(_handler);
                _owner = null;
                _handler = null;
            }
        }
    }
}
