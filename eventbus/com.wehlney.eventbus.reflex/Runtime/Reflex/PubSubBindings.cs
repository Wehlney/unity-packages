using System;
using Wehlney.EventBus;
using Reflex.Core;
using Reflex.Enums;

namespace Wehlney.EventBus.Reflex
{
    public static class PubSubBindings
    {
        /// <summary>
        /// Registers both <see cref="Publisher{T}"/> and <see cref="Subscriber{T}"/> for a concrete event type.
        /// </summary>
        /// <remarks>
        /// Interfaces are not allowed here. Publishable events must be concrete event records,
        /// while interfaces are subscriber-only routes.
        /// </remarks>
        /// <typeparam name="T">The concrete event type to register.</typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky behavior for this event type.
        /// If enabled, the last published value is replayed to new subscribers.
        /// </param>
        /// <exception cref="InvalidOperationException">Thrown if T is an interface.</exception>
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
        /// Registers a <see cref="Subscriber{T}"/> only.
        /// </summary>
        /// <remarks>
        /// Use this for marker interfaces, cross-cutting event contracts, and base event
        /// abstractions. Both interfaces and concrete event types are valid subscriber routes.
        /// </remarks>
        /// <typeparam name="T">The event type or interface to subscribe to.</typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky replay for this subscriber route.
        /// </param>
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
        /// Registers a <see cref="Publisher{T}"/> only.
        /// </summary>
        /// <remarks>
        /// Interfaces are not allowed. Publishing must happen through concrete event records so
        /// routing can dispatch to the concrete type and any registered subscriber interfaces.
        /// </remarks>
        /// <typeparam name="T">The concrete event type to publish.</typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky behavior for this event type.
        /// </param>
        /// <exception cref="InvalidOperationException">Thrown if T is an interface.</exception>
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
