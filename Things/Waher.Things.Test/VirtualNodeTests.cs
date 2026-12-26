using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.DataForms.DataTypes;
using Waher.Networking.XMPP.DataForms.FieldTypes;
using Waher.Things.Virtual;

namespace Waher.Things.Test
{
	/// <summary>
	/// Values of the properties of a virtual node are edited as text in forms, and must keep their types.
	/// </summary>
	[TestClass]
	public class VirtualNodeTests
	{
		private static async Task<(object, string)> Edit(object Value, string Text)
		{
			MetaDataValue Tag = new() { Name = "Tag", Value = Value };
			VirtualNode Node = new() { MetaData = [Tag] };
			Field Field = new TextSingleField(null, "Tag", "Tag:", false, [Text], null, string.Empty, new StringDataType(), null,
				string.Empty, false, false, false);

			await Node.ValidateCustomProperty(Field);

			if (!Field.HasError)
				await Node.SetCustomProperty(Field);

			return (Tag.Value, Field.Error);
		}

		[TestMethod]
		[DataRow("a", "b", "b")]
		[DataRow(5, "7", 7)]
		[DataRow(5L, "7", 7L)]
		[DataRow((short)5, "-7", (short)-7)]
		[DataRow((byte)5, "7", (byte)7)]
		[DataRow(5.5, "7.5", 7.5)]
		[DataRow(false, "true", true)]
		public async Task Test_01_SetValue(object Value, string Text, object Expected)
		{
			(object Result, string Error) = await Edit(Value, Text);

			Assert.IsTrue(string.IsNullOrEmpty(Error), Error);
			Assert.AreEqual(Expected, Result);
		}

		[TestMethod]
		public async Task Test_02_SetTime()
		{
			(object Result, string Error) = await Edit(TimeSpan.FromHours(8), "9");

			Assert.IsTrue(string.IsNullOrEmpty(Error), Error);
			Assert.AreEqual(TimeSpan.FromHours(9), Result);
		}

		[TestMethod]
		[DataRow(5, "x")]
		[DataRow((short)5, "40000")]
		[DataRow((byte)5, "256")]
		public async Task Test_03_InvalidValue(object Value, string Text)
		{
			(object Result, string Error) = await Edit(Value, Text);

			Assert.IsFalse(string.IsNullOrEmpty(Error));
			Assert.AreEqual(Value, Result);
		}
	}
}
