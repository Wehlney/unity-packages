// File: PubSubBindings.cs
//
// Provides DI registration helpers for the PubSub system.
// 
// Design rules enforced here:
// - Concrete event types may be registered for full PubSub (Publisher + Subscriber).
// - Interfaces may ONLY be registered as Subscriber.
// - Publishing interface types is explicitly forbidden.
//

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
        /// 
        /// Interfaces are NOT allowed here.
        /// This enforces the architectural rule that only concrete event types may be published.
        /// </summary>
        /// <typeparam name="T">
        /// The concrete event type to register.
        /// Must NOT be an interface.
        /// </typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky behavior for this event type.
        /// If enabled, the last published value will be replayed to new subscribers.
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if T is an interface.
        /// </exception>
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
        /// 
        /// This method is intended for:
        /// - Marker interfaces (e.g. IFailureEvent)
        /// - Cross-cutting contracts
        /// - Base event abstractions
        /// 
        /// Both interfaces and concrete types are allowed.
        /// </summary>
        /// <typeparam name="T">
        /// The event type or interface to subscribe to.
        /// </typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky behavior for this event type.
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
        /// 
        /// Interfaces are NOT allowed.
        /// Publishing must always occur through concrete event types.
        /// </summary>
        /// <typeparam name="T">
        /// The concrete event type to publish.
        /// Must NOT be an interface.
        /// </typeparam>
        /// <param name="builder">The DI container builder.</param>
        /// <param name="sticky">
        /// Enables sticky behavior for this event type.
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if T is an interface.
        /// </exception>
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
