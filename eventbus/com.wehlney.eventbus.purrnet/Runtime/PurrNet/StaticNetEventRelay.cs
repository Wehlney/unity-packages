#nullable enable
using System;
using System.Collections.Generic;
using Wehlney.EventBus;
using PurrNet;
using PurrNet.Modules;
using PurrNet.Packing;

namespace Wehlney.EventBus.PurrNet
{
    public sealed class StaticNetEventRelay
    {
        private static StaticNetEventRelay? _instance;
        private static readonly HashSet<Type> Allowlist = new();

        private readonly IEventBus _bus;

        public StaticNetEventRelay(IEventBus bus)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _instance = this;
        }

        public static void Allow<T>() where T : NetworkEvent
            => Allowlist.Add(typeof(T));

        public static bool IsAllowed(Type t) => t != null && Allowlist.Contains(t);

        private static StaticNetEventRelay Instance
            => _instance ?? throw new InvalidOperationException("StaticNetEventRelay not initialized.");

        public static StaticNetEventRelay Resolve() => Instance;

        private void Receive<T>(T payload) where T : NetworkEvent
        {
            _bus.Publish(payload);
        }

        public void SendToObservers<T>(T payload) where T : NetworkEvent
        {
            if (!IsAllowed(typeof(T)))
                return;
            payload = payload.Origin == Origin.Local ? payload with { Origin = Origin.Server } : payload;
            ObserversEventRpc(payload);
        }

        public void SendToAll<T>(T payload) where T : NetworkEvent
        {
            // In this project, Observers RPC is equivalent to "send to all".
            SendToObservers(payload);
        }

        public void SendToScene<T>(SceneID sceneId, T payload) where T : NetworkEvent
        {
            if (!IsAllowed(typeof(T)))
                return;
            payload = payload.Origin == Origin.Local ? payload with { Origin = Origin.Server } : payload;
            var nm = InstanceHandler.NetworkManager;
            if (nm == null || !nm.isServer)
                return;

            var scenePlayers = nm.scenePlayersModule;
            if (scenePlayers == null)
                return;

            var playersModule = nm.playerModule;
            if (playersModule == null)
                return;

            if (!scenePlayers.TryGetPlayersInScene(sceneId, out var players))
                return;

            foreach (var player in players)
                TargetEventRpc(player, payload);
        }

        public void SendToPlayer<T>(PlayerID target, T payload) where T : NetworkEvent
        {
            if (!IsAllowed(typeof(T)))
                return;
            payload = payload.Origin == Origin.Local ? payload with { Origin = Origin.Server } : payload;
            TargetEventRpc(target, payload);
        }

        public void SendToServer<T>(T payload) where T : NetworkEvent
        {
            if (!IsAllowed(typeof(T)))
                return;
            payload = payload.Origin == Origin.Local ? payload with { Origin = Origin.Peer } : payload;
            ServerEventRpc(payload);
        }

        [ObserversRpc]
        private static void ObserversEventRpc<T>(T payload) where T : NetworkEvent
        {
            Instance.Receive(payload);
        }


        [TargetRpc]
        private static void TargetEventRpc<T>(PlayerID target, T payload) where T : NetworkEvent
        {
            Instance.Receive(payload);
        }



        [ServerRpc(requireOwnership: false)]
        private static void ServerEventRpc<T>(T payload, RPCInfo info = default) where T : NetworkEvent
        {
            Instance.Receive(payload);
        }
    }
}
