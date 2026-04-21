using System;

namespace Wehlney.EventBus
{
    public interface IEventBus
    {
        SubscriptionToken Subscribe<T>(Action<T> handler, bool replayLast = false) where T : notnull;
        bool IsSubscriptionActive(in SubscriptionToken token);
        void Publish<T>(in T message) where T : notnull;
        void Unsubscribe(in SubscriptionToken token);

        // Sticky control (global bus, enabled per type via DI registration)
        void EnableSticky(Type type);
        void ClearLast(Type type);
    }
}