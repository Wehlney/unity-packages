using NUnit.Framework;
using Wehlney.EventBus;

namespace Wehlney.EventBus.Tests
{
    public sealed class EventBusCoreTests
    {
        private interface ITestMarker : IEventMarker { }

        private sealed record Ping(int Value) : LocalEvent, ITestMarker;

        [Test]
        public void Publish_Delivers_To_Subscriber()
        {
            var bus = new EventBus();
            var received = 0;

            bus.Subscribe<Ping>(message => received = message.Value);
            bus.Publish(new Ping(7));

            Assert.AreEqual(7, received);
        }

        [Test]
        public void Unsubscribe_Stops_Delivery()
        {
            var bus = new EventBus();
            var received = 0;

            var token = bus.Subscribe<Ping>(_ => received++);
            token.Dispose();
            bus.Publish(new Ping(1));

            Assert.AreEqual(0, received);
            Assert.IsFalse(bus.IsSubscriptionActive(token));
        }

        [Test]
        public void Sticky_Replays_Last_Value_When_Requested()
        {
            var bus = new EventBus();
            var received = 0;

            bus.EnableSticky(typeof(Ping));
            bus.Publish(new Ping(11));
            bus.Subscribe<Ping>(message => received = message.Value, replayLast: true);

            Assert.AreEqual(11, received);
        }

        [Test]
        public void Interface_Routing_Uses_Provided_Filter()
        {
            var bus = new EventBus(type => typeof(IEventMarker).IsAssignableFrom(type));
            var received = 0;

            bus.Subscribe<ITestMarker>(_ => received++);
            bus.Publish(new Ping(3));

            Assert.AreEqual(1, received);
        }

        [Test]
        public void SubscriptionBag_Clear_Unsubscribes_All_Tokens()
        {
            var bus = new EventBus();
            var bag = new SubscriptionBag();
            var received = 0;

            bus.Subscribe<Ping>(_ => received++).AddTo(bag);
            bag.Clear();
            bus.Publish(new Ping(1));

            Assert.AreEqual(0, received);
        }
    }
}
