using System;

namespace Wehlney.EventBus
{
    public readonly struct SubscriptionToken : IDisposable
    {
        internal readonly IEventBus Bus;
        internal readonly Type Key;
        internal readonly int Index;
        internal readonly int Version;
		internal readonly Action ExtraDispose;

        internal SubscriptionToken(IEventBus bus, Type key, int index, int version)
        {
            Bus = bus;
            Key = key;
            Index = index;
            Version = version;
			ExtraDispose = null;
        }

		internal SubscriptionToken(IEventBus bus, Type key, int index, int version, Action extraDispose)
		{
			Bus = bus;
			Key = key;
			Index = index;
			Version = version;
			ExtraDispose = extraDispose;
		}


        public bool IsCreated => Bus is not null;
        public bool IsActive => Bus is not null && Bus.IsSubscriptionActive(this);

        // IMPORTANT: store this token as SubscriptionToken (NOT IDisposable) to avoid boxing allocs.
		public void Dispose()
		{
			try
			{
				Bus?.Unsubscribe(this);
			}
			finally
			{
				ExtraDispose?.Invoke();
			}
		}
    }
}