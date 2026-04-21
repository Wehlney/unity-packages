#nullable enable
using System.Collections;
using System.Linq;
using System.Reflection;

namespace Wehlney.EventBus
{
    //Base Record & Base Marker
    /// <summary>
    /// Root marker interface for the PubSub event system.
    ///
    /// This interface is intended strictly as a base contract for
    /// inheritance and grouping within the PubSub infrastructure.
    ///
    /// Do NOT use this interface directly as an event type.
    /// Always derive a dedicated marker interface or concrete event from it.
    /// </summary>
    public interface IEventMarker
    {
    };

    public interface IBaseEvent : IEventMarker { }


    /// <summary>
    /// Abstract base record for all concrete publishable events.
    ///
    /// This type exists solely as an inheritance root for the PubSub system.
    /// It must not be used as a standalone event.
    ///
    /// Always create a specific derived record when defining an event.
    /// </summary>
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

    // Semantics
    public interface ICommand : IEventMarker { }
    public interface IStateChange : IEventMarker { }

    // Outcome / Result markers
}
