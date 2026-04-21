namespace Wehlney.EventBus
{
    internal static class StickyGate<T> where T : notnull
    {
        private static bool _enabled;

        public static void EnsureEnabled(IEventBus bus)
        {
            if (_enabled) return;
            _enabled = true;
            bus.EnableSticky(typeof(T));
        }
    }
}