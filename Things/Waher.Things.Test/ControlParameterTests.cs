using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Threading.Tasks;
using Waher.Things.ControlParameters;

namespace Waher.Things.Test
{
	/// <summary>
	/// Values of control parameters are entered as text. .NET reads numbers without colons, and hours above 23, as days.
	/// </summary>
	[TestClass]
	public class ControlParameterTests
	{
		[TestMethod]
		[DataRow("9", "09:00:00")]
		[DataRow("23", "23:00:00")]
		[DataRow("9:30", "09:30:00")]
		[DataRow("09:30:15", "09:30:15")]
		[DataRow("-3:00", "-03:00:00")]
		[DataRow("1.12:30:00", "1.12:30:00")]
		[DataRow("24", null)]
		[DataRow("24:00:00", null)]
		[DataRow("x", null)]
		public async Task Test_01_Time(string Text, string Expected)
		{
			TimeSpan? Set = null;
			TimeControlParameter Parameter = new("Time", "Page1", "Time:", "Time value",
				(_) => Task.FromResult(Set),
				(_, Value) =>
				{
					Set = Value;
					return Task.CompletedTask;
				});

			Assert.AreEqual(Expected is not null, await Parameter.SetStringValue(null, Text));
			Assert.AreEqual(Expected, Set?.ToString("c", CultureInfo.InvariantCulture));
		}
	}
}
