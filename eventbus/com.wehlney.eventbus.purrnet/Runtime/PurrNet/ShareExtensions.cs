using System;
using Wehlney.EventBus;
using PurrNet;

namespace Wehlney.EventBus.PurrNet
{
    public static class ShareExtensions
    {
        private static NetworkManager GetManagerOrThrow()
            => InstanceHandler.NetworkManager
               ?? throw new InvalidOperationException("NetworkManager not available.");

        public static T ShareToServer<T>(this T payload)
            where T : NetworkEvent
        {
            var nm = GetManagerOrThrow();
            if (nm.isServer)
                return payload;

            StaticNetEventRelay.Resolve().SendToServer(payload);
            return payload;
        }

        public static T ShareToAll<T>(this T payload)
            where T : NetworkEvent
        {
            var nm = GetManagerOrThrow();
            if (!nm.isServer)
                return payload;

            StaticNetEventRelay.Resolve().SendToAll(payload);
            return payload;
        }

		public static T Share<T>(this T payload, PlayerID target)
            where T : NetworkEvent
        {
            var nm = GetManagerOrThrow();
            if (!nm.isServer)
                return payload;

			StaticNetEventRelay.Resolve().SendToPlayer(target, payload);
            return payload;
        }

		public static T Share<T>(this T payload, System.Collections.Generic.IReadOnlyList<PlayerID> targets)
            where T : NetworkEvent
        {
            if (targets is null) throw new ArgumentNullException(nameof(targets));
            if (targets.Count == 0) return payload;

            var nm = GetManagerOrThrow();
            if (!nm.isServer)
                return payload;

            var relay = StaticNetEventRelay.Resolve();
            foreach (var target in targets)
				relay.SendToPlayer(target, payload);

            return payload;
        }

        public static T ShareToScene<T>(this T payload, SceneID sceneId)
            where T : NetworkEvent
        {
            var nm = GetManagerOrThrow();
            if (!nm.isServer)
                return payload;

            StaticNetEventRelay.Resolve().SendToScene(sceneId, payload);
            return payload;
        }

    }
}