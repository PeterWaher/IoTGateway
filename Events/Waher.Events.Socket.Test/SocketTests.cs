using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text;
using System.Xml;
using Waher.Runtime.Inventory;
using Waher.Runtime.Queue;

namespace Waher.Events.Socket.Test
{
	[TestClass]
	public class SocketTests
	{
		private static SocketEventSink? eventSink;
		private static SocketEventRecipient? eventListener;
		private static AsyncQueue<Event>? eventsReceived;
		private static AsyncQueue<XmlDocument>? customFragmentsReceived;

		[AssemblyInitialize]
		public static Task AssemblyInitialize(TestContext _)
		{
			Types.Initialize(
				typeof(SocketTests).Assembly,
				typeof(Log).Assembly,
				typeof(SocketEventSink).Assembly);

			return Task.CompletedTask;
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			await Log.TerminateAsync();
		}

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			eventsReceived = new AsyncQueue<Event>();
			customFragmentsReceived = new AsyncQueue<XmlDocument>();

			eventListener = await SocketEventRecipient.Create(8081, false);
			eventListener.EventReceived += EventListener_EventReceived;
			eventListener.CustomFragmentReceived += EventListener_CustomFragmentReceived;

			eventSink = new SocketEventSink("Event Sink", "localhost", 8081, false);
			Log.Register(eventSink);
		}

		[ClassCleanup]
		public static async Task ClassCleanup()
		{
			if (eventSink is not null)
			{
				Log.Unregister(eventSink);
				await eventSink.DisposeAsync();
				eventSink = null;
			}

			eventListener?.Dispose();
			eventListener = null;

			eventsReceived?.Dispose();
			eventsReceived = null;

			customFragmentsReceived?.Dispose();
			customFragmentsReceived = null;
		}

		private static Task EventListener_EventReceived(object Sender, EventEventArgs e)
		{
			eventsReceived?.Queue(e.Event);
			return Task.CompletedTask;
		}

		private static Task EventListener_CustomFragmentReceived(object Sender, CustomFragmentEventArgs e)
		{
			customFragmentsReceived?.Queue(e.Fragment);
			return Task.CompletedTask;
		}

		[TestMethod]
		[DataRow(EventType.Debug)]
		[DataRow(EventType.Informational)]
		[DataRow(EventType.Notice)]
		[DataRow(EventType.Warning)]
		[DataRow(EventType.Error)]
		[DataRow(EventType.Critical)]
		[DataRow(EventType.Alert)]
		[DataRow(EventType.Emergency)]
		public async Task Test_01_EventTest(EventType Type)
		{
			Event Event = new(new DateTime(1234, 1, 2, 3, 4, 5), Type,
				"Multiple\r\nRow\r\nMessage.", "Obj", "Test", "TestEvent",
				EventLevel.Medium, "UnitTest", "Test_01", "1\r\n2\r\n3\r\n4",
				new KeyValuePair<string, object>("Test1", "Value1"),
				new KeyValuePair<string, object>("Test2", true),
				new KeyValuePair<string, object>("Test3", 123),
				new KeyValuePair<string, object>("Test4", 123.4));

			Log.Event(Event);

			Assert.IsNotNull(eventsReceived);
			Event Event2 = await eventsReceived.Wait();

			Assert.AreEqual(Event.Type, Event2.Type);
			Assert.AreEqual(Event.Level, Event2.Level);
			Assert.AreEqual(Event.Message, Event2.Message);
			Assert.AreEqual(Event.Timestamp, Event2.Timestamp);
			Assert.AreEqual(Event.Object, Event2.Object);
			Assert.AreEqual(Event.Actor, Event2.Actor);
			Assert.AreEqual(Event.EventId, Event2.EventId);
			Assert.AreEqual(Event.Facility, Event2.Facility);
			Assert.AreEqual(Event.Module, Event2.Module);
			Assert.AreEqual(Event.Tags.Length, Event2.Tags.Length);

			int i;

			for (i = 0; i < 4; i++)
			{
				Assert.AreEqual(Event.Tags[i].Key, Event2.Tags[i].Key);
				Assert.AreEqual(Event.Tags[i].Value, Event2.Tags[i].Value);
			}

			if (Type >= EventType.Critical)
				Assert.AreEqual(Event.StackTrace, Event2.StackTrace);
		}

		[TestMethod]
		public async Task Test_02_Custom()
		{
			Assert.IsNotNull(eventSink);
			await eventSink.Queue("<hello><world>Kilroy was here.</world></hello>");

			Assert.IsNotNull(customFragmentsReceived);
			XmlDocument Doc = await customFragmentsReceived.Wait();

			Assert.IsNotNull(Doc);
			Assert.IsNotNull("<hello><world>Kilroy was here.</world></hello>", Doc.OuterXml);
		}

		/// <summary>
		/// Control characters are not permitted in XML. They are encoded when the event is created. Encoded characters contain &lt;,
		/// which must be encoded in the attributes used for the object, the actor, etc.
		/// </summary>
		[TestMethod]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		public async Task Test_03_ControlCharacters(int Constructor)
		{
			KeyValuePair<string, object>[] Tags =
			[
				new KeyValuePair<string, object>("Key\u0001", "Value\u0002"),
				new KeyValuePair<string, object>("Object", new StringBuilder("Value\u0003")),
				new KeyValuePair<string, object>("Integer", 123)
			];

			Event Event = Constructor switch
			{
				1 => new Event(DateTime.UtcNow, EventType.Alert, "Row 1\u0004\r\nRow 2", "Obj\u0005", "Actor\u0006", "Id\u0007",
					EventLevel.Medium, "Facility\b", "Module\v", "Trace\f", Tags),
				2 => new Event(EventType.Alert, "Row 1\u0004\r\nRow 2", "Obj\u0005", "Actor\u0006", "Id\u0007",
					EventLevel.Medium, "Facility\b", "Module\v", "Trace\f", Tags),
				_ => new Event(EventType.Alert, new Exception("Row 1\u0004\r\nRow 2"), "Obj\u0005", "Actor\u0006", "Id\u0007",
					EventLevel.Medium, "Facility\b", "Module\v", Tags)
			};

			Log.Event(Event);

			Assert.IsNotNull(eventsReceived);
			Event Event2 = await eventsReceived.Wait().WaitAsync(TimeSpan.FromSeconds(10));

			Assert.AreEqual("Row 1<EOT>\r\nRow 2", Event2.Message);
			Assert.AreEqual("Obj<ENQ>", Event2.Object);
			Assert.AreEqual("Actor<ACK>", Event2.Actor);
			Assert.AreEqual("Id<BEL>", Event2.EventId);
			Assert.AreEqual("Facility<BS>", Event2.Facility);
			Assert.AreEqual("Module<VT>", Event2.Module);

			if (Constructor < 3)
				Assert.AreEqual("Trace<FF>", Event2.StackTrace);

			Assert.HasCount(3, Event2.Tags);
			Assert.AreEqual("Key<SOH>", Event2.Tags[0].Key);
			Assert.AreEqual("Value<STX>", Event2.Tags[0].Value);
			Assert.AreEqual("Value<ETX>", Event2.Tags[1].Value);
			Assert.AreEqual(123, Event2.Tags[2].Value);

			Assert.AreEqual("Key\u0001", Tags[0].Key, "The array of the caller must not be changed.");
			Assert.AreEqual(123, Event.Tags[2].Value);
		}
	}
}