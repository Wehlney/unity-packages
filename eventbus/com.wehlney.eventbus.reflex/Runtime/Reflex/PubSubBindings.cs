using System;
using Wehlney.EventBus;
using Reflex.Core;
using Reflex.Enums;

namespace Wehlney.EventBus.Reflex
{
    public static class PubSubBindings
    {
        /// <summary>
        /// Registers publisher and subscriber bindings for a concrete event type; sticky bindings replay the last value to late subscribers.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when T is an interface.</exception>
        public static PubSubRegistration<T> RegisterPubSub<T>(this ContainerBuilder builder, bool sticky = false)
            where T : IBaseEvent
        {
            if (typeof(T).IsInterface)
                throw new InvalidOperationException(
                    $"Cannot register PubSub for interface '{typeof(T).FullName}'. " +
                    $"Interfaces may only be registered as Subscriber.");

            RegisterPublisher<T>(builder, sticky);
            RegisterSubscriber<T>(builder, sticky);

            return new PubSubRegistration<T>(builder);
        }

        /// <summary>
        /// Registers a subscriber binding. Interfaces are allowed for marker or cross-cutting event routes.
        /// </summary>
        public static void RegisterSubscriber<T>(this ContainerBuilder builder, bool sticky = false)
            where T : IEventMarker
        {
            builder.RegisterFactory(
                c => new Subscriber<T>(c.Resolve<IEventBus>(), sticky),
                lifetime: Lifetime.Singleton,
                resolution: Resolution.Lazy,
                contracts: new[] { typeof(Subscriber<T>) });

        }

        /// <summary>
        /// Registers a publisher binding for a concrete event type.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when T is an interface.</exception>
        public static PubSubRegistration<T> RegisterPublisher<T>(this ContainerBuilder builder, bool sticky = false)
            where T : IBaseEvent
        {
            if (typeof(T).IsInterface)
                throw new InvalidOperationException(
                    $"Cannot register Publisher for interface '{typeof(T).FullName}'. " +
                    $"Publishing interface types is not allowed.");

            builder.RegisterFactory(
                c => new Publisher<T>(c.Resolve<IEventBus>(), sticky),
                lifetime: Lifetime.Singleton,
                resolution: Resolution.Lazy,
                contracts: new[] { typeof(Publisher<T>) });

            return new PubSubRegistration<T>(builder);
        }
    }
}
