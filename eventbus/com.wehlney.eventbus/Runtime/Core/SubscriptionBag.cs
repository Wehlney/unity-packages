using System;
using System.Collections.Generic;

namespace Wehlney.EventBus
{
    /// <summary>
    /// Owns subscription tokens without storing them as IDisposable, avoiding boxing on dispose.
    /// </summary>
    public sealed class SubscriptionBag : IDisposable
    {
        private readonly List<SubscriptionToken> _tokens = new(8);
        private bool _disposed;

        public void Add(in SubscriptionToken token)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SubscriptionBag));
            if (!token.IsCreated) return;

            _tokens.Add(token);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Reverse Dispose is stable for chained unsubscribes
            for (int i = _tokens.Count - 1; i >= 0; i--)
            {
                _tokens[i].Dispose();
            }

            _tokens.Clear();
        }

        public void Clear()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SubscriptionBag));

            for (int i = _tokens.Count - 1; i >= 0; i--)
            {
                _tokens[i].Dispose();
            }

            _tokens.Clear();
        }
    }

    public static class SubscriptionTokenExtensions
    {
		public static SubscriptionToken WithExtraDispose(this in SubscriptionToken token, Action extraDispose)
		{
			if (!token.IsCreated)
				return token;
			if (extraDispose == null)
				return token;

			return new SubscriptionToken(token.Bus, token.Key, token.Index, token.Version, extraDispose);
		}

        public static SubscriptionToken AddTo(this in SubscriptionToken token, SubscriptionBag bag)
        {
            bag.Add(token);
            return token;
        }
    }
}