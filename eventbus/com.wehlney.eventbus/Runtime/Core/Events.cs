#nullable enable
using System.Collections;
using System.Linq;
using System.Reflection;

namespace Wehlney.EventBus
{
    /// <summary>
    /// Root marker interface for the event system.
    /// </summary>
    /// <remarks>
    /// Use this only as the base contract for inheritance and grouping. Do not use it
    /// directly as an event route; derive a dedicated marker interface or concrete event.
    /// </remarks>
    public interface IEventMarker
    {
    };

    public interface IBaseEvent : IEventMarker { }

    /// <summary>
    /// Base record for concrete publishable events.
    /// </summary>
    /// <remarks>
    /// This is the inheritance root for local event records. Define a specific derived
    /// record for each event instead of publishing <see cref="LocalEvent"/> directly.
    /// </remarks>
    public abstract record LocalEvent : IBaseEvent
    {
        public override string ToString()
            => $"{GetType().Name} {{ {SerializeForLog()} }}";

        protected virtual string SerializeForLog()
        {
            var props = GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead)
                .Select(p => $"{p.Name}={FormatValue(p.GetValue(this))}");

            return string.Join(", ", props);
        }

        protected static string FormatValue(object? value)
        {
            return value switch
            {
                null => "null",
                string s => $"\"{s}\"",
                IEnumerable e when value is not string
                    => $"[{string.Join(", ", e.Cast<object?>().Select(FormatValue))}]",
                _ => value.ToString() ?? "null"
            };
        }
    }

    public interface ICommand : IEventMarker { }
    public interface IStateChange : IEventMarker { }
}
