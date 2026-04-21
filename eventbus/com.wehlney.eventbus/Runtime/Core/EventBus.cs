#nullable enable

using System;
using System.Collections.Generic;

namespace Wehlney.EventBus
{
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, HandlerBucket> _buckets = new(capacity: 64);
        private readonly Dictionary<Type, Type[]> _routeCache = new(capacity: 128);

        private readonly HashSet<Type> _stickyEnabled = new();
        private readonly Dictionary<Type, object> _lastValues = new(capacity: 64);

        private readonly Func<Type, bool>? _isRoutableInterface;
        private readonly Action<string>? _diagnosticLog;

        public EventBus(Func<Type, bool>? isRoutableInterface = null, Action<string>? diagnosticLog = null)
        {
            _isRoutableInterface = isRoutableInterface;
            _diagnosticLog = diagnosticLog;
        }

        public void EnableSticky(Type type)
        {
            if (type is null) throw new ArgumentNullException(nameof(type));
            _stickyEnabled.Add(type);
        }

        public void ClearLast(Type type)
        {
            if (type is null) throw new ArgumentNullException(nameof(type));
            _lastValues.Remove(type);
        }

        public SubscriptionToken Subscribe<T>(Action<T> handler, bool replayLast = false) where T : notnull
        {
            if (handler is null) throw new ArgumentNullException(nameof(handler));

            var key = typeof(T);
            var bucket = GetOrCreateBucket(key);

            var wrapped = Wrap(handler);

            var (index, version) = bucket.Add(wrapped);
            var token = new SubscriptionToken(this, key, index, version);

            if (replayLast)
                ReplayLastIfAvailable(handler, key);

            return token;
        }

        public bool IsSubscriptionActive(in SubscriptionToken token)
        {
            if (!IsTokenForThisBus(token)) return false;

            return _buckets.TryGetValue(token.Key!, out var bucket)
                   && bucket.IsActive(token.Index, token.Version);
        }

        public void Publish<T>(in T message) where T : notnull
        {
            if (message is null) throw new ArgumentNullException(nameof(message));

            var route = GetRoute(message.GetType());
            StoreSticky(route, message!);
            Dispatch(route, message!);
        }

        public void Unsubscribe(in SubscriptionToken token)
        {
            if (!IsTokenForThisBus(token)) return;

            if (_buckets.TryGetValue(token.Key!, out var bucket))
                bucket.Remove(token.Index, token.Version);
        }

        // ----------------------------
        // Helpers
        // ----------------------------

        private HandlerBucket GetOrCreateBucket(Type key)
        {
            if (_buckets.TryGetValue(key, out var bucket))
                return bucket;

            bucket = new HandlerBucket(initialCapacity: 8);
            _buckets.Add(key, bucket);
            return bucket;
        }

        private Action<object> Wrap<T>(Action<T> handler) where T : notnull
            => o =>
            {


#if UNITY_EDITOR

                var targetType = handler.Target?.GetType().FullName ?? "<static>";
                var methodName = handler.Method.Name;

                _diagnosticLog?.Invoke(
                    $"[EventBus Invoke] Event={typeof(T).FullName} Target={targetType} Method={methodName}");
#endif
                handler((T)o);
            };

        private void ReplayLastIfAvailable<T>(Action<T> handler, Type key) where T : notnull
        {
            if (_lastValues.TryGetValue(key, out var last))
                handler((T)last);
        }

        private bool IsTokenForThisBus(in SubscriptionToken token)
            => token.Bus == this && token.Key is not null;

        private Type[] GetRoute(Type runtimeType)
        {
            if (_routeCache.TryGetValue(runtimeType, out var cached))
                return cached;

            var route = BuildTypeRoute(runtimeType, _isRoutableInterface);
            _routeCache[runtimeType] = route;
            return route;
        }

        private static Type[] BuildTypeRoute(Type runtimeType, Func<Type, bool>? isRoutableInterface)
        {
            var set = new HashSet<Type>();

            // Base chain
            for (Type? t = runtimeType; t != null && t != typeof(object); t = t.BaseType)
                set.Add(t);

            // Interfaces (optional)
            if (isRoutableInterface is not null)
            {
                foreach (var itf in runtimeType.GetInterfaces())
                    if (isRoutableInterface(itf))
                        set.Add(itf);
            }

            // Stable order: base chain first, then interfaces
            var route = new List<Type>(set.Count);

            for (Type? t = runtimeType; t != null && t != typeof(object); t = t.BaseType)
                if (set.Contains(t))
                    route.Add(t);

            if (isRoutableInterface is not null)
            {
                foreach (var itf in runtimeType.GetInterfaces())
                    if (set.Contains(itf))
                        route.Add(itf);
            }

            return route.ToArray();
        }

        private void StoreSticky(Type[] route, object message)
        {
            foreach (var t in route)
                if (_stickyEnabled.Contains(t))
                    _lastValues[t] = message;
        }

        private void Dispatch(Type[] route, object message)
        {
            foreach (var t in route)
                if (_buckets.TryGetValue(t, out var bucket))
                    bucket.InvokeAll(message);
        }

        private sealed class HandlerBucket
        {
            private Action<object>?[] _handlers;
            private int[] _versions;

            private int _count;
            private int _freeHead;
            private int _activeCount;

            public HandlerBucket(int initialCapacity)
            {
                _handlers = new Action<object>?[initialCapacity];
                _versions = new int[initialCapacity];
                _freeHead = -1;
            }

            public (int index, int version) Add(Action<object> handler)
            {
                if (_freeHead >= 0)
                    return AddIntoFreeSlot(handler);

                EnsureCapacityForOneMore();

                int index = _count++;
                _handlers[index] = handler;

                int version = ++_versions[index];
                _activeCount++;

                return (index, version);
            }

            public void Remove(int index, int tokenVersion)
            {
                if ((uint)index >= (uint)_count) return;
                if (_handlers[index] is null) return;
                if (_versions[index] != tokenVersion) return;

                _handlers[index] = null;

                _versions[index] = _freeHead;
                _freeHead = index;

                _activeCount--;
            }

            public void InvokeAll(object message)
            {
                if (_activeCount == 0) return;

                for (int i = 0; i < _count; i++)
                {
                    var h = _handlers[i];
                    if (h is not null)
                        h(message);
                }
            }

            public bool IsActive(int index, int version)
            {
                if ((uint)index >= (uint)_count) return false;
                return _handlers[index] is not null && _versions[index] == version;
            }

            private (int index, int version) AddIntoFreeSlot(Action<object> handler)
            {
                int index = _freeHead;
                _freeHead = _versions[index];

                _handlers[index] = handler;

                int version = ++_versions[index];
                _activeCount++;

                return (index, version);
            }

            private void EnsureCapacityForOneMore()
            {
                if (_count < _handlers.Length) return;

                int newSize = _handlers.Length * 2;
                Array.Resize(ref _handlers, newSize);
                Array.Resize(ref _versions, newSize);
            }
        }
    }
}

#nullable restore
