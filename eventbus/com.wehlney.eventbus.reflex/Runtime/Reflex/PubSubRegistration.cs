using Wehlney.EventBus;
using Reflex.Core;

namespace Wehlney.EventBus.Reflex
{
    public readonly struct PubSubRegistration<T> where T : IBaseEvent
    {
        internal PubSubRegistration(ContainerBuilder builder) => Builder = builder;
        internal ContainerBuilder Builder { get; }
    }
}
