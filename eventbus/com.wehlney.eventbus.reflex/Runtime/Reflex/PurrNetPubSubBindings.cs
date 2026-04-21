// File: PurrNetPubSubBindings.cs

using Wehlney.EventBus;
using Wehlney.EventBus.PurrNet;
using PurrNet.Packing;
using Reflex.Core;
using Reflex.Enums;

namespace Wehlney.EventBus.Reflex
{
    public static class PurrNetPubSubBindings
    {
        public static void RegisterPurrNetPubSubExtension(this ContainerBuilder builder, bool skip = false)
        {
            if (skip) return;

            // Static RPC relay service (holds IEventBus instance for static RPC entrypoints).
            builder.RegisterType(typeof(StaticNetEventRelay), new[] { typeof(StaticNetEventRelay) }, Lifetime.Singleton, Resolution.Eager);
        }

        /// <summary>
        /// Marks event type T as network-shareable by registering a binder that adds it to the registry.
        /// Must be called AFTER RegisterPurrNetPubSubExtension (so registry exists).
        /// </summary>
        public static PubSubRegistration<T> EnableNetworkSharing<T>(this PubSubRegistration<T> reg, bool skip = false)
            where T : NetworkEvent, IPackedAuto
        {
            if (skip) return reg;
            StaticNetEventRelay.Allow<T>();

            return reg;
        }
    }
}
