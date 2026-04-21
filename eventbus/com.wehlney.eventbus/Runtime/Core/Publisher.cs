// File: Publisher.cs

using System;

namespace Wehlney.EventBus
{
    public readonly struct Publisher<T> where T : notnull
    {
        private readonly IEventBus _bus;

        public Publisher(IEventBus bus, bool stickyEnabled)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));

            // HARD GUARD:
            // Interfaces are Marker only and shall not be used as Publishers - Use Records instead
            if (typeof(T).IsInterface)
            {
                throw new InvalidOperationException(
                    $"Publishing interface type '{typeof(T).FullName}' is not allowed. " +
                    $"Publish a concrete event type instead.");
            }

            if (stickyEnabled)
                StickyGate<T>.EnsureEnabled(_bus);
        }

        public T Publish(in T message)
        {
            _bus.Publish(message);
            return message;
        }
    }
}