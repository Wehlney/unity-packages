#nullable enable
using System.Collections;
using System.Linq;
using System.Reflection;
using Wehlney.EventBus;
using PurrNet.Packing;

namespace Wehlney.EventBus.PurrNet
{
    public enum Origin
    {
        Server,
        Peer,
        Local
    }

    public abstract record NetworkEvent(Origin Origin = Origin.Local) : IBaseEvent, IPackedAuto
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
}
