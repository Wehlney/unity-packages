using System;
using System.Reflection;
using NUnit.Framework;
using Wehlney.EventBus.PurrNet;

namespace Wehlney.EventBus.PurrNet.Tests
{
    public sealed class PurrNetEventBusTests
    {
        private sealed record TestNetworkPing(int Value) : NetworkEvent;

        [Test]
        public void NetworkEvent_Defaults_To_Local_Origin()
        {
            var message = new TestNetworkPing(4);

            Assert.AreEqual(Origin.Local, message.Origin);
        }

        [Test]
        public void StaticRelay_Allowlist_Starts_Closed_For_Unregistered_Event()
        {
            Assert.IsFalse(StaticNetEventRelay.IsAllowed(typeof(UnregisteredNetworkPing)));
        }

        [Test]
        public void StaticRelay_Allow_Adds_Event_To_Allowlist()
        {
            StaticNetEventRelay.Allow<TestNetworkPing>();

            Assert.IsTrue(StaticNetEventRelay.IsAllowed(typeof(TestNetworkPing)));
        }

        [Test]
        public void StaticRelay_Resolve_Fails_Safely_When_Not_Initialized()
        {
            var instanceField = typeof(StaticNetEventRelay).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            instanceField!.SetValue(null, null);

            Assert.Throws<InvalidOperationException>(() => StaticNetEventRelay.Resolve());
        }

        private sealed record UnregisteredNetworkPing(int Value) : NetworkEvent;
    }
}
