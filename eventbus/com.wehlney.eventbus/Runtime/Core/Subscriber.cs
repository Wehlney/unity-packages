// File: Subscriber.cs

using System;

namespace Wehlney.EventBus
{
    public readonly struct Subscriber<T> where T : notnull
    {
        private readonly IEventBus _bus;

        public Subscriber(IEventBus bus, bool stickyEnabled)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            if (stickyEnabled)
                StickyGate<T>.EnsureEnabled(_bus);
        }

        public SubscriptionToken Subscribe(Action<T> handler, bool replayLast = false)
			=> _bus.Subscribe(handler, replayLast);
    }
}