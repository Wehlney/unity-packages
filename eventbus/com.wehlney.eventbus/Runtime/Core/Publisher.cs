using System;

namespace Wehlney.EventBus
{
    public readonly struct Publisher<T> where T : notnull
    {
        private readonly IEventBus _bus;

        public Publisher(IEventBus bus, bool stickyEnabled)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));

            // Interfaces are marker routes only; publishers must use concrete event records.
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