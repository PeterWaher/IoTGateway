using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Content;
using Waher.Events;
using Waher.Persistence.Attributes;
using Waher.Persistence.MongoDB.Test.Classes;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Objects;
using Waher.Security;
using Classes = Waher.Persistence.MongoDB.Test.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class ObjectMappingTests : PersistenceTestBase
	{
		private async Task<T> Load<T>(object Stored) where T : class
		{
			string Collection = await this.Provider.GetCollection(Stored);
			object Id = await this.Provider.TryGetObjectId(Stored);
			T Result;

			if (Id is null)
			{
				// Models without an ID member are stored alone in their test collection.
				Result = (await this.Provider.Find<T>(Collection, 0, 2, null)).Single();
			}
			else
				Result = await this.Provider.TryLoadObject<T>(Collection, Id);

			Assert.IsNotNull(Result);
			return Result;
		}

		private async Task<T> Specialize<T>(GenericObject Stored, T Object) where T : class
		{
			GenericObject Generalized = await this.Provider.Generalize(Object);
			Assert.AreEqual(Generalized.CollectionName, Stored.CollectionName);
			if (await this.Provider.TryGetObjectId(Object) is not null)
				Assert.AreEqual(Generalized.ObjectId, Stored.ObjectId);

			// A model may omit its type name or store only its local name.
			TypeNameAttribute Attribute = typeof(T).GetCustomAttribute<TypeNameAttribute>(true);
			if ((Attribute?.TypeNameSerialization == TypeNameSerialization.None && string.IsNullOrEmpty(Stored.TypeName)) ||
				(Attribute?.TypeNameSerialization == TypeNameSerialization.LocalName && Stored.TypeName == typeof(T).Name))
				Stored.TypeName = Generalized.TypeName;

			return Assert.IsInstanceOfType<T>(await this.Provider.Specialize(Stored));
		}

		[TestMethod]
		public async Task Test_01_PrimitiveFields()
		{
			Simple Obj = new()
			{
				Boolean1 = true,
				Boolean2 = false,
				Byte = 15,
				Short = -1234,
				Int = -23456789,
				Long = -345456456456456345,
				SByte = -45,
				UShort = 23456,
				UInt = 334534564,
				ULong = 4345345345345345,
				Char = '☀',
				Decimal = 12345.6789M,
				Double = 12345.6789,
				Single = 12345.6789f,
				String = "Today, there will be a lot of ☀.",
				ShortString = "Hello",
				DateTime = SampleTime,
				DateTimeOffset = SampleOffset,
				Guid = Guid.NewGuid(),
				NormalEnum = NormalEnum.Option3,
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4,
				CIString = "Hello World!"
			};

			Obj.TimeSpan = Obj.DateTime.TimeOfDay;

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			Simple Obj2 = await this.Load<Simple>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedSimple(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_02_NullableFieldsWithValues()
		{
			Classes.Nullable Obj = new()
			{
				Boolean1 = true,
				Byte = 15,
				Int = -23456789,
				SByte = -45,
				UInt = 334534564,
				Char = '☀',
				Double = 12345.6789,
				String = "Today, there will be a lot of ☀.",
				TimeSpan = SampleTime.TimeOfDay,
				NormalEnum = NormalEnum.Option3
			};

			await this.Provider.Insert(Obj);

			Classes.Nullable Obj2 = await this.Load<Classes.Nullable>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.TimeSpan),
				nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean1, GenObj["Boolean1"]);
			AssertEx.Same(Obj.Boolean2, GenObj["Boolean2"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(Classes.Nullable Obj, Classes.Nullable Obj2)
		{
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_03_NullableFieldsWithAlternateValues()
		{
			Classes.Nullable Obj = new()
			{
				Boolean2 = false,
				Short = -1234,
				Long = -345456456456456345,
				UShort = 23456,
				ULong = 4345345345345345,
				Decimal = 12345.6789M,
				Single = 12345.6789f,
				DateTime = SampleTime,
				Guid = Guid.NewGuid(),
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4
			};

			await this.Provider.Insert(Obj);

			Classes.Nullable Obj2 = await this.Load<Classes.Nullable>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.TimeSpan),
				nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean1, GenObj["Boolean1"]);
			AssertEx.Same(Obj.Boolean2, GenObj["Boolean2"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_04_DeclaredDefaults()
		{
			Default Obj = new()
			{
				Short = -1234,
				Long = -345456456456456345,
				UShort = 23456,
				ULong = 4345345345345345,
				Decimal = 12345.6789M,
				Single = 12345.6789f,
				DateTime = SampleTime,
				Guid = Guid.NewGuid(),
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4
			};

			await this.Provider.Insert(Obj);

			Default Obj2 = await this.Load<Default>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);
			AssertOmitted(GenObj, nameof(Obj.Boolean1), nameof(Obj.Boolean2), nameof(Obj.Byte),
				nameof(Obj.Int), nameof(Obj.SByte), nameof(Obj.UInt), nameof(Obj.Char),
				nameof(Obj.Double), nameof(Obj.String), nameof(Obj.TimeSpan), nameof(Obj.NormalEnum),
				nameof(Obj.String2));

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Guid), nameof(Obj.FlagsEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_05_OmittedDefaultValues()
		{
			Default Obj = new()
			{
				Boolean1 = false,
				Boolean2 = true,
				Byte = 15,
				Int = -23456789,
				SByte = -45,
				UInt = 334534564,
				Char = '☀',
				Double = 12345.6789,
				String = "Today, there will be a lot of ☀.",
				TimeSpan = SampleTime.TimeOfDay,
				NormalEnum = NormalEnum.Option3,
				String2 = "Hello"
			};

			await this.Provider.Insert(Obj);

			Default Obj2 = await this.Load<Default>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);
			AssertOmitted(GenObj, nameof(Obj.Short), nameof(Obj.Long), nameof(Obj.UShort),
				nameof(Obj.ULong), nameof(Obj.Decimal), nameof(Obj.Single), nameof(Obj.DateTime),
				nameof(Obj.Guid), nameof(Obj.FlagsEnum));

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.TimeSpan),
				nameof(Obj.NormalEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean1, GenObj["Boolean1"]);
			AssertEx.Same(Obj.Boolean2, GenObj["Boolean2"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.String2, GenObj["String2"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertOmitted(GenericObject Stored, params string[] Properties)
		{
			foreach (string Property in Properties)
				Assert.IsFalse(Stored.TryGetFieldValue(Property, out _), Property);
		}

		[TestMethod]
		public async Task Test_06_PrimitiveArrays()
		{
			SimpleArrays Obj = new()
			{
				Boolean = [true, false],
				Byte = [1, 2, 3],
				Short = [1, 2, 3],
				Int = [1, 2, 3],
				Long = [1, 2, 3],
				SByte = [1, 2, 3],
				UShort = [1, 2, 3],
				UInt = [1, 2, 3],
				ULong = [1, 2, 3],
				Char = ['a', 'b', 'c', '☀'],
				Decimal = [1, 2, 3],
				Double = [1, 2, 3],
				Single = [1, 2, 3],
				String = ["a", "b", "c", "Today, there will be a lot of ☀."],
				DateTime = [SampleTime, DateTime.Today, DateTime.MinValue, DateTime.MaxValue],
				TimeSpan = [SampleTime.TimeOfDay, TimeSpan.Zero],
				Guid = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()],
				NormalEnum = [NormalEnum.Option3, NormalEnum.Option1, NormalEnum.Option4],
				FlagsEnum = [FlagsEnum.Option1 | FlagsEnum.Option4, FlagsEnum.Option3],
				CIStrings = ["a", "b", "c", "Today, there will be a lot of ☀."]
			};

			await this.Provider.Insert(Obj);

			SimpleArrays Obj2 = await this.Load<SimpleArrays>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.TimeSpan),
				nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum), nameof(Obj.CIStrings));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean, GenObj["Boolean"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(SimpleArrays Obj, SimpleArrays Obj2)
		{
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.CIStrings, Obj2.CIStrings);
		}

		[TestMethod]
		public async Task Test_07_ArraysOfNullableValues()
		{
			NullableArrays Obj = new()
			{
				Boolean = [true, null, false],
				Byte = [1, null, 3],
				Short = [1, null, 3],
				Int = [1, null, 3],
				Long = [1, null, 3],
				SByte = [1, null, 3],
				UShort = [1, null, 3],
				UInt = [1, null, 3],
				ULong = [1, null, 3],
				Char = ['a', 'b', null, '☀'],
				Decimal = [1, null, 3],
				Double = [1, null, 3],
				Single = [1, null, 3],
				DateTime = [SampleTime, null, DateTime.MinValue, DateTime.MaxValue],
				TimeSpan = [SampleTime.TimeOfDay, null, TimeSpan.Zero],
				Guid = [Guid.NewGuid(), null, Guid.NewGuid()],
				NormalEnum = [NormalEnum.Option3, null, NormalEnum.Option4],
				FlagsEnum = [FlagsEnum.Option1 | FlagsEnum.Option4, null, FlagsEnum.Option3]
			};

			await this.Provider.Insert(Obj);

			NullableArrays Obj2 = await this.Load<NullableArrays>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.TimeSpan),
				nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean, GenObj["Boolean"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(NullableArrays Obj, NullableArrays Obj2)
		{
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_08_EmbeddedObjects()
		{
			Container Obj = new()
			{
				Embedded = new()
				{
					Byte = 10,
					Short = 1000,
					Int = 10000000
				},
				EmbeddedNull = null,
				MultipleEmbedded =
				[
					new()
					{
						Byte = 20,
						Short = 2000,
						Int = 20000000
					},
					new()
					{
						Byte = 30,
						Short = 3000,
						Int = 30000000
					},
					new()
					{
						Byte = 40,
						Short = 4000,
						Int = 40000000
					}
				],
				MultipleEmbeddedNullable =
				[
					new()
					{
						Byte = 20,
						Short = 2000,
						Int = 20000000
					},
					null,
					new()
					{
						Byte = 40,
						Short = 4000,
						Int = 40000000
					}
				],
				MultipleEmbeddedNull = null
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			Container Obj2 = await this.Load<Container>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Embedded.Byte, ((GenericObject)GenObj["Embedded"])["Byte"]);
			AssertEx.Same(Obj.Embedded.Short, ((GenericObject)GenObj["Embedded"])["Short"]);
			AssertEx.Same(Obj.Embedded.Int, ((GenericObject)GenObj["Embedded"])["Int"]);
			AssertEx.Same(Obj.EmbeddedNull, GenObj["EmbeddedNull"]);
			AssertEx.Same(Obj.MultipleEmbedded[0].Byte, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(0))["Byte"]);
			AssertEx.Same(Obj.MultipleEmbedded[0].Short, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(0))["Short"]);
			AssertEx.Same(Obj.MultipleEmbedded[0].Int, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(0))["Int"]);
			AssertEx.Same(Obj.MultipleEmbedded[1].Byte, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(1))["Byte"]);
			AssertEx.Same(Obj.MultipleEmbedded[1].Short, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(1))["Short"]);
			AssertEx.Same(Obj.MultipleEmbedded[1].Int, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(1))["Int"]);
			AssertEx.Same(Obj.MultipleEmbedded[2].Byte, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(2))["Byte"]);
			AssertEx.Same(Obj.MultipleEmbedded[2].Short, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(2))["Short"]);
			AssertEx.Same(Obj.MultipleEmbedded[2].Int, ((GenericObject)((Array)GenObj["MultipleEmbedded"]).GetValue(2))["Int"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Byte, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(0))["Byte"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Short, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(0))["Short"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Int, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(0))["Int"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[1], ((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(1));
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Byte, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(2))["Byte"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Short, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(2))["Short"]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Int, ((GenericObject)((Array)GenObj["MultipleEmbeddedNullable"]).GetValue(2))["Int"]);
			AssertEx.Same(Obj.MultipleEmbeddedNull, GenObj["MultipleEmbeddedNull"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(Container Obj, Container Obj2)
		{
			AssertEx.Same(Obj.Embedded.Byte, Obj2.Embedded.Byte);
			AssertEx.Same(Obj.Embedded.Short, Obj2.Embedded.Short);
			AssertEx.Same(Obj.Embedded.Int, Obj2.Embedded.Int);
			AssertEx.Same(Obj.EmbeddedNull, Obj2.EmbeddedNull);
			AssertEx.Same(Obj.MultipleEmbedded[0].Byte, Obj2.MultipleEmbedded[0].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[0].Short, Obj2.MultipleEmbedded[0].Short);
			AssertEx.Same(Obj.MultipleEmbedded[0].Int, Obj2.MultipleEmbedded[0].Int);
			AssertEx.Same(Obj.MultipleEmbedded[1].Byte, Obj2.MultipleEmbedded[1].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[1].Short, Obj2.MultipleEmbedded[1].Short);
			AssertEx.Same(Obj.MultipleEmbedded[1].Int, Obj2.MultipleEmbedded[1].Int);
			AssertEx.Same(Obj.MultipleEmbedded[2].Byte, Obj2.MultipleEmbedded[2].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[2].Short, Obj2.MultipleEmbedded[2].Short);
			AssertEx.Same(Obj.MultipleEmbedded[2].Int, Obj2.MultipleEmbedded[2].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Byte, Obj2.MultipleEmbeddedNullable[0].Byte);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Short, Obj2.MultipleEmbeddedNullable[0].Short);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Int, Obj2.MultipleEmbeddedNullable[0].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[1], Obj2.MultipleEmbeddedNullable[1]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Byte, Obj2.MultipleEmbeddedNullable[2].Byte);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Short, Obj2.MultipleEmbeddedNullable[2].Short);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Int, Obj2.MultipleEmbeddedNullable[2].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNull, Obj2.MultipleEmbeddedNull);
		}

		[TestMethod]
		public async Task Test_09_StringObjectId()
		{
			ObjectIdString Obj = new()
			{
				Value = 0x12345678
			};

			Assert.IsTrue(string.IsNullOrEmpty(Obj.ObjectId));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(string.IsNullOrEmpty(Obj.ObjectId));

			ObjectIdString Obj2 = await this.Load<ObjectIdString>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Value, GenObj["Value"]);
			Assert.AreNotEqual(Guid.Empty, GenObj.ObjectId);
			Assert.AreEqual(Obj.ObjectId,
				(await this.Provider.TryLoadObject<ObjectIdString>(GenObj.CollectionName, GenObj.ObjectId)).ObjectId);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(ObjectIdString Obj, ObjectIdString Obj2)
		{
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		[TestMethod]
		public async Task Test_10_BinaryObjectId()
		{
			ObjectIdByteArray Obj = new()
			{
				Value = 0x12345678
			};

			Assert.IsNull(Obj.ObjectId);

			await this.Provider.Insert(Obj);

			Assert.IsNotNull(Obj.ObjectId);

			ObjectIdByteArray Obj2 = await this.Load<ObjectIdByteArray>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Value, GenObj["Value"]);
			Assert.AreNotEqual(Guid.Empty, GenObj.ObjectId);
			CollectionAssert.AreEqual(Obj.ObjectId,
				(await this.Provider.TryLoadObject<ObjectIdByteArray>(GenObj.CollectionName, GenObj.ObjectId)).ObjectId);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(ObjectIdByteArray Obj, ObjectIdByteArray Obj2)
		{
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		[TestMethod]
		public async Task Test_11_PolymorphismWithLocalTypeNames()
		{
			LocalNameSubclass1 Obj1 = new()
			{
				Name = "Obj1",
				Value = 0x12345678
			};

			LocalNameSubclass2 Obj2 = new()
			{
				Name = "Obj2",
				Value = "Hello"
			};

			Assert.IsTrue(Obj1.ObjectId.Equals(Guid.Empty));
			Assert.IsTrue(Obj2.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj1);
			await this.Provider.Insert(Obj2);

			Assert.IsFalse(Obj1.ObjectId.Equals(Guid.Empty));
			Assert.IsFalse(Obj2.ObjectId.Equals(Guid.Empty));

			LocalNameSubclass1 Obj12 = Assert.IsInstanceOfType<LocalNameSubclass1>(await this.Load<LocalNameBase>(Obj1));
			LocalNameSubclass2 Obj22 = Assert.IsInstanceOfType<LocalNameSubclass2>(await this.Load<LocalNameBase>(Obj2));

			AssertEqual(Obj1, Obj12);
			AssertEqual(Obj2, Obj22);

			GenericObject Generic1 = await this.Load<GenericObject>(Obj1);
			GenericObject Generic2 = await this.Load<GenericObject>(Obj2);

			AssertEx.Same(Obj1.Name, Generic1["Name"]);
			AssertEx.Same(Obj1.Value, Generic1["Value"]);
			AssertEx.Same(Obj1.ObjectId, Generic1.ObjectId);
			AssertEx.Same(Obj2.Name, Generic2["Name"]);
			AssertEx.Same(Obj2.Value, Generic2["Value"]);
			AssertEx.Same(Obj2.ObjectId, Generic2.ObjectId);

			Obj12 = await this.Specialize(Generic1, Obj12);
			Obj22 = await this.Specialize(Generic2, Obj22);

			AssertEqual(Obj1, Obj12);
			AssertEqual(Obj2, Obj22);
		}

		private static void AssertEqual(LocalNameSubclass1 Obj, LocalNameSubclass1 Obj2)
		{
			AssertEx.Same(Obj.Name, Obj2.Name);
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		private static void AssertEqual(LocalNameSubclass2 Obj, LocalNameSubclass2 Obj2)
		{
			AssertEx.Same(Obj.Name, Obj2.Name);
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		[TestMethod]
		public async Task Test_12_PolymorphismWithFullTypeNames()
		{
			FullNameSubclass1 Obj1 = new()
			{
				Name = "Obj1",
				Value = 0x12345678
			};

			FullNameSubclass2 Obj2 = new()
			{
				Name = "Obj2",
				Value = "Hello"
			};

			Assert.IsTrue(Obj1.ObjectId.Equals(Guid.Empty));
			Assert.IsTrue(Obj2.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj1);
			await this.Provider.Insert(Obj2);

			Assert.IsFalse(Obj1.ObjectId.Equals(Guid.Empty));
			Assert.IsFalse(Obj2.ObjectId.Equals(Guid.Empty));

			FullNameSubclass1 Obj12 = Assert.IsInstanceOfType<FullNameSubclass1>(await this.Load<FullNameBase>(Obj1));
			FullNameSubclass2 Obj22 = Assert.IsInstanceOfType<FullNameSubclass2>(await this.Load<FullNameBase>(Obj2));

			AssertEqual(Obj1, Obj12);
			AssertEqual(Obj2, Obj22);

			GenericObject Generic1 = await this.Load<GenericObject>(Obj1);
			GenericObject Generic2 = await this.Load<GenericObject>(Obj2);

			Assert.AreEqual(typeof(FullNameSubclass1).FullName, Generic1.TypeName);
			Assert.AreEqual(typeof(FullNameSubclass2).FullName, Generic2.TypeName);
			AssertEx.Same(Obj1.Name, Generic1["Name"]);
			AssertEx.Same(Obj1.Value, Generic1["Value"]);
			AssertEx.Same(Obj1.ObjectId, Generic1.ObjectId);
			AssertEx.Same(Obj2.Name, Generic2["Name"]);
			AssertEx.Same(Obj2.Value, Generic2["Value"]);
			AssertEx.Same(Obj2.ObjectId, Generic2.ObjectId);

			Obj12 = await this.Specialize(Generic1, Obj12);
			Obj22 = await this.Specialize(Generic2, Obj22);

			AssertEqual(Obj1, Obj12);
			AssertEqual(Obj2, Obj22);
		}

		private static void AssertEqual(FullNameSubclass1 Obj, FullNameSubclass1 Obj2)
		{
			AssertEx.Same(Obj.Name, Obj2.Name);
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		private static void AssertEqual(FullNameSubclass2 Obj, FullNameSubclass2 Obj2)
		{
			AssertEx.Same(Obj.Name, Obj2.Name);
			AssertEx.Same(Obj.Value, Obj2.Value);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		[TestMethod]
		public async Task Test_13_NamedCollection()
		{
			CollectionTest Obj = new()
			{
				S1 = "Today, there will be a lot of ☀.",
				S2 = "Hello world.",
				S3 = "Testing, testing..."
			};

			await this.Provider.Insert(Obj);

			CollectionTest Obj2 = await this.Load<CollectionTest>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEx.Same(GenObj.CollectionName, "Test");
			AssertEx.Same(Obj.S1, GenObj["S1"]);
			AssertEx.Same(Obj.S2, GenObj["S2"]);
			AssertEx.Same(Obj.S3, GenObj["S3"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(CollectionTest Obj, CollectionTest Obj2)
		{
			AssertEx.Same(Obj.S1, Obj2.S1);
			AssertEx.Same(Obj.S2, Obj2.S2);
			AssertEx.Same(Obj.S3, Obj2.S3);
		}

		[TestMethod]
		public async Task Test_14_JaggedArrays()
		{
			ArraysOfArrays Obj = new()
			{
				Boolean = [[true, false], [false, true]],
				Byte = [[1, 2, 3], [2, 3, 4]],
				Short = [[1, 2, 3], [2, 3, 4]],
				Int = [[1, 2, 3], [2, 3, 4]],
				Long = [[1, 2, 3], [2, 3, 4]],
				SByte = [[1, 2, 3], [2, 3, 4]],
				UShort = [[1, 2, 3], [2, 3, 4]],
				UInt = [[1, 2, 3], [2, 3, 4]],
				ULong = [[1, 2, 3], [2, 3, 4]],
				Char = [['a', 'b', 'c', '☀'], ['a', 'b', 'c']],
				Decimal = [[1, 2, 3], [2, 3, 4]],
				Double = [[1, 2, 3], [2, 3, 4]],
				Single = [[1, 2, 3], [2, 3, 4]],
				String = [["a", "b", "c", "Today, there will be a lot of ☀."], ["a", "b", "c"]],
				CIStrings = [["a", "b", "c", "Today, there will be a lot of ☀."], ["a", "b", "c"]],
				DateTime = [[SampleTime, DateTime.Today, DateTime.MinValue, DateTime.MaxValue], [DateTime.MinValue, DateTime.MaxValue]],
				TimeSpan = [[SampleTime.TimeOfDay, TimeSpan.Zero], [TimeSpan.MinValue, TimeSpan.MaxValue]],
				Guid = [[Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()], [Guid.NewGuid(), Guid.NewGuid()]],
				NormalEnum = [[NormalEnum.Option3, NormalEnum.Option1, NormalEnum.Option4], [NormalEnum.Option1, NormalEnum.Option2]],
				FlagsEnum = [[FlagsEnum.Option1 | FlagsEnum.Option4, FlagsEnum.Option3], [FlagsEnum.Option2, FlagsEnum.Option3]]
			};

			await this.Provider.Insert(Obj);

			ArraysOfArrays Obj2 = await this.Load<ArraysOfArrays>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Char), nameof(Obj.CIStrings),
				nameof(Obj.TimeSpan), nameof(Obj.Guid), nameof(Obj.NormalEnum), nameof(Obj.FlagsEnum));
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Boolean, GenObj["Boolean"]);
			AssertEx.Same(Obj.Byte, GenObj["Byte"]);
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.SByte, GenObj["SByte"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.Decimal, GenObj["Decimal"]);
			AssertEx.Same(Obj.Double, GenObj["Double"]);
			AssertEx.Same(Obj.Single, GenObj["Single"]);
			AssertEx.Same(Obj.String, GenObj["String"]);
			AssertEx.Same(Obj.DateTime, GenObj["DateTime"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(ArraysOfArrays Obj, ArraysOfArrays Obj2)
		{
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.CIStrings, Obj2.CIStrings);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_15_ObsoleteMemberCallback()
		{
			ObsoleteMethod Obj = new()
			{
				Boolean1 = true,
				Boolean2 = false,
				Byte = 15,
				Short = -1234,
				Int = -23456789,
				Long = -345456456456456345,
				SByte = -45,
				UShort = 23456,
				UInt = 334534564,
				ULong = 4345345345345345,
				Char = '☀',
				Decimal = 12345.6789M,
				Double = 12345.6789,
				Single = 12345.6789f,
				String = "Today, there will be a lot of ☀.",
				DateTime = SampleTime,
				DateTimeOffset = SampleOffset,
				Guid = Guid.NewGuid(),
				NormalEnum = NormalEnum.Option3,
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4,
				CIString = "Hello World!"
			};

			Obj.TimeSpan = Obj.DateTime.TimeOfDay;

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ObsoleteMethod Obj2 = await this.Load<ObsoleteMethod>(Obj);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);
			GenObj["FormerName"] = "old value";
			ObsoleteMethod Restored = await this.Specialize(GenObj, Obj2);
			Assert.IsNotNull(Restored.ObsoleteValues);
			Assert.AreEqual("old value", Restored.ObsoleteValues["FormerName"]);
			AssertEqual(Obj, Obj2);

			await this.AssertGeneralizedSimple(Obj, GenObj);

			AssertEqual(Obj, Restored);
		}

		[TestMethod]
		public async Task Test_16_EmbeddedGenericObject()
		{
			GenericObjectProperty Obj = new()
			{
				EmbeddedObj = new GenericObject(string.Empty, string.Empty, Guid.Empty,
					new KeyValuePair<string, object>("A", 10),
					new KeyValuePair<string, object>("B", "Hello"))
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			GenericObjectProperty Obj2 = await this.Load<GenericObjectProperty>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsNotNull(Obj2.EmbeddedObj);
			Assert.AreEqual(Obj.EmbeddedObj.Count, Obj2.EmbeddedObj.Count);
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetFieldValue("A", out object A));
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetFieldValue("B", out object B));
			Assert.AreEqual(10, A);
			Assert.AreEqual("Hello", B);
		}

		[TestMethod]
		public async Task Test_17_DictionaryOfObjects()
		{
			ObjectDictionaryProperty Obj = new()
			{
				EmbeddedObj = new Dictionary<string, object>()
				{
					{ "A", 10 },
					{ "B", "Hello" }
				}
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ObjectDictionaryProperty Obj2 = await this.Load<ObjectDictionaryProperty>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsNotNull(Obj2.EmbeddedObj);
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetValue("A", out object A));
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetValue("B", out object B));
			Assert.AreEqual(10, A);
			Assert.AreEqual("Hello", B);
		}

		[TestMethod]
		public async Task Test_18_DictionaryOfScriptElements()
		{
			ElementDictionaryProperty Obj = new()
			{
				EmbeddedObj = new Dictionary<string, IElement>()
				{
					{ "A", new DoubleNumber(10) },
					{ "B", new StringValue("Hello") }
				}
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ElementDictionaryProperty Obj2 = await this.Load<ElementDictionaryProperty>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsNotNull(Obj2.EmbeddedObj);
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetValue("A", out IElement A));
			Assert.IsTrue(Obj2.EmbeddedObj.TryGetValue("B", out IElement B));
			Assert.AreEqual(10.0, A.AssociatedObjectValue);
			Assert.AreEqual("Hello", B.AssociatedObjectValue);
		}

		[TestMethod]
		public async Task Test_19_KeyValuePairsOfObjects()
		{
			ObjectEntriesProperty Obj = new()
			{
				EmbeddedObj =
				[
					new("A", 10),
					new("B", "Hello")
				]
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ObjectEntriesProperty Obj2 = await this.Load<ObjectEntriesProperty>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsNotNull(Obj2.EmbeddedObj);
			object A = null;
			object B = null;

			foreach (KeyValuePair<string, object> P in Obj2.EmbeddedObj)
			{
				switch (P.Key)
				{
					case "A":
						A = P.Value;
						break;

					case "B":
						B = P.Value;
						break;
				}
			}

			Assert.AreEqual(10, A);
			Assert.AreEqual("Hello", B);
		}

		[TestMethod]
		public async Task Test_20_KeyValuePairsOfScriptElements()
		{
			ElementEntriesProperty Obj = new()
			{
				EmbeddedObj =
				[
					new("A", new DoubleNumber(10)),
					new("B", new StringValue("Hello"))
				]
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ElementEntriesProperty Obj2 = await this.Load<ElementEntriesProperty>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsNotNull(Obj2.EmbeddedObj);
			object A = null;
			object B = null;

			foreach (KeyValuePair<string, IElement> P in Obj2.EmbeddedObj)
			{
				switch (P.Key)
				{
					case "A":
						A = P.Value.AssociatedObjectValue;
						break;

					case "B":
						B = P.Value.AssociatedObjectValue;
						break;
				}
			}

			Assert.AreEqual(10.0, A);
			Assert.AreEqual("Hello", B);
		}

		[TestMethod]
		public async Task Test_21_Duration()
		{
			Structs Obj = new()
			{
				Duration = new Content.Duration(true, 1, 2, 3, 4, 5, 6)
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			Structs Obj2 = await this.Load<Structs>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsTrue(Obj2.Duration.Negation);
			Assert.AreEqual(1, Obj2.Duration.Years);
			Assert.AreEqual(2, Obj2.Duration.Months);
			Assert.AreEqual(3, Obj2.Duration.Days);
			Assert.AreEqual(4, Obj2.Duration.Hours);
			Assert.AreEqual(5, Obj2.Duration.Minutes);
			Assert.AreEqual(6, Obj2.Duration.Seconds);
		}

		[TestMethod]
		public async Task Test_22_MinimumIntegers()
		{
			IntegerFields Obj = new()
			{
				Short = short.MinValue,
				Int = int.MinValue,
				Long = long.MinValue,
				UShort = ushort.MinValue,
				UInt = uint.MinValue,
				ULong = ulong.MinValue
			};

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			IntegerFields Obj2 = await this.Load<IntegerFields>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEqual(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_23_MaximumIntegers()
		{
			IntegerFields Obj = new()
			{
				Short = short.MaxValue,
				Int = int.MaxValue,
				Long = long.MaxValue,
				UShort = ushort.MaxValue,
				UInt = uint.MaxValue,
				ULong = ulong.MaxValue
			};

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			IntegerFields Obj2 = await this.Load<IntegerFields>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEqual(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_24_IntegerValuesAroundZero()
		{
			IntegerFields Obj = new()
			{
				Short = -1,
				Int = 0,
				Long = 1,
				UShort = 1,
				UInt = 0,
				ULong = 1
			};

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			IntegerFields Obj2 = await this.Load<IntegerFields>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEqual(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_25_UnsignedValuesBeyondSignedRange()
		{
			IntegerFields Obj = new()
			{
				Short = short.MaxValue,
				Int = int.MaxValue,
				Long = long.MaxValue,
				UShort = (ushort)short.MaxValue + 1,
				UInt = (uint)int.MaxValue + 1,
				ULong = (ulong)long.MaxValue + 1
			};

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			IntegerFields Obj2 = await this.Load<IntegerFields>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			AssertEqual(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		internal static void AssertEqual(IntegerFields Obj, IntegerFields Obj2)
		{
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		internal static void AssertEqual(IntegerFields Obj, GenericObject GenObj)
		{
			AssertEx.Same(GenObj.CollectionName, "Default");
			AssertEx.Same(Obj.Short, GenObj["Short"]);
			AssertEx.Same(Obj.Int, GenObj["Int"]);
			AssertEx.Same(Obj.Long, GenObj["Long"]);
			AssertEx.Same(Obj.UShort, GenObj["UShort"]);
			AssertEx.Same(Obj.UInt, GenObj["UInt"]);
			AssertEx.Same(Obj.ULong, GenObj["ULong"]);
			AssertEx.Same(Obj.ObjectId, GenObj.ObjectId);
		}

		[TestMethod]
		public async Task Test_26_NestedRecords()
		{
			NestedClass Obj = CreateNestedTestClass();
			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			NestedClass Obj2 = await this.Load<NestedClass>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			await this.AssertGeneralizedNested(Obj, GenObj);

			Obj2 = await this.Specialize(GenObj, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static NestedClass CreateNestedTestClass()
		{
			return new NestedClass()
			{
				UI8 = byte.MaxValue,
				UI16 = ushort.MaxValue,
				UI32 = uint.MaxValue,
				UI64 = ulong.MaxValue,
				I8 = sbyte.MaxValue,
				I16 = short.MaxValue,
				I32 = int.MaxValue,
				I64 = long.MaxValue,
				S = "Kilroy was here",
				Cis = new CaseInsensitiveString("Hello WORLD"),
				Ch = 'a',
				Bin = Encoding.UTF8.GetBytes("Hello World"),
				Id = Guid.NewGuid(),
				TS = TimeSpan.FromHours(12),
				D = Duration.Parse("P1Y2M3DT4H5M6S"),
				Null = null,
				B = true,
				Fl = float.MaxValue,
				Db = double.MaxValue,
				Dc = decimal.MaxValue,
				E = EventType.Notice,
				TP = SampleTime,
				TPO = SampleOffset,
				A = ["Kilroy", "was", "here"],
				Nested = new NestedClass()
				{
						UI8 = byte.MinValue,
					UI16 = ushort.MinValue,
					UI32 = uint.MinValue,
					UI64 = ulong.MinValue,
					I8 = sbyte.MinValue,
					I16 = short.MinValue,
					I32 = int.MinValue,
					I64 = long.MinValue,
					S = "Kilroy was here",
					Cis = new CaseInsensitiveString("Hello WORLD"),
					Ch = 'a',
					Bin = Encoding.UTF8.GetBytes("Hello World"),
					Id = Guid.NewGuid(),
					TS = TimeSpan.FromHours(12),
					D = Duration.Parse("P1Y2M3DT4H5M6S"),
					Null = null,
					B = true,
					Fl = float.MinValue,
					Db = double.MinValue,
					Dc = decimal.MinValue,
					E = EventType.Notice,
					TP = SampleTime,
					TPO = SampleOffset,
					A = ["Kilroy", "was", "here"],
					Nested = null,
				},
			};
		}
		internal static void AssertEqual(NestedClass Obj, NestedClass Obj2)
		{
			if ((Obj is null) ^ (Obj2 is null))
				Assert.Fail("Object null check fail.");

			if (Obj is null)
				return;

			AssertEx.Same(Obj.UI8, Obj2.UI8);
			AssertEx.Same(Obj.UI16, Obj2.UI16);
			AssertEx.Same(Obj.UI32, Obj2.UI32);
			AssertEx.Same(Obj.UI64, Obj2.UI64);
			AssertEx.Same(Obj.I8, Obj2.I8);
			AssertEx.Same(Obj.I16, Obj2.I16);
			AssertEx.Same(Obj.I32, Obj2.I32);
			AssertEx.Same(Obj.I64, Obj2.I64);
			AssertEx.Same(Obj.S, Obj2.S);
			AssertEx.Same(Obj.Cis, Obj2.Cis);
			AssertEx.Same(Obj.Ch, Obj2.Ch);
			AssertEx.Same(Obj.Bin, Obj2.Bin);
			AssertEx.Same(Obj.Id, Obj2.Id);
			AssertEx.Same(Obj.TS, Obj2.TS);
			AssertEx.Same(Obj.D, Obj2.D);
			AssertEx.Same(Obj.Null, Obj2.Null);
			AssertEx.Same(Obj.B, Obj2.B);
			AssertEx.Same(Obj.Fl, Obj2.Fl);
			AssertEx.Same(Obj.Db, Obj2.Db);
			AssertEx.Same(Obj.Dc, Obj2.Dc);
			AssertEx.Same(Obj.E, Obj2.E);
			AssertEx.Same(Obj.TP, Obj2.TP);
			AssertEx.Same(Obj.TPO, Obj2.TPO);
			AssertEx.Same(Obj.A, Obj2.A);

			AssertEqual(Obj.Nested, Obj2.Nested);
		}

		private async Task AssertGeneralizedNested(NestedClass Obj, GenericObject GenObj)
		{
			if ((Obj is null) ^ (GenObj is null))
				Assert.Fail("Object null check fail.");

			if (Obj is null)
				return;

			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Cis), nameof(Obj.Ch),
				nameof(Obj.Bin), nameof(Obj.Id), nameof(Obj.TS), nameof(Obj.D), nameof(Obj.E),
				nameof(Obj.TPO));
			AssertEx.Same(Obj.UI8, GenObj["UI8"]);
			AssertEx.Same(Obj.UI16, GenObj["UI16"]);
			AssertEx.Same(Obj.UI32, GenObj["UI32"]);
			AssertEx.Same(Obj.UI64, GenObj["UI64"]);
			AssertEx.Same(Obj.I8, GenObj["I8"]);
			AssertEx.Same(Obj.I16, GenObj["I16"]);
			AssertEx.Same(Obj.I32, GenObj["I32"]);
			AssertEx.Same(Obj.I64, GenObj["I64"]);
			AssertEx.Same(Obj.S, GenObj["S"]);
			AssertEx.Same(Obj.Null, GenObj["Null"]);
			AssertEx.Same(Obj.B, GenObj["B"]);
			AssertEx.Same(Obj.Fl, GenObj["Fl"]);
			AssertEx.Same(Obj.Db, GenObj["Db"]);
			AssertEx.Same(Obj.Dc, GenObj["Dc"]);
			AssertEx.Same(Obj.TP, GenObj["TP"]);
			AssertEx.Same(Obj.A, GenObj["A"]);

			await this.AssertGeneralizedNested(Obj.Nested, GenObj["Nested"] as GenericObject);
		}

		[TestMethod]
		public async Task Test_27_BinaryValue()
		{
			DockerBlob Obj = new()
			{
				Function = HashFunction.SHA256,
				Digest =
				[
					0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
					10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
					20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
					30, 31
				],
				FileName = "Some file",
				AccountName = "Some user"
			};

			await this.Provider.Insert(Obj);

			DockerBlob Obj2 = await this.Load<DockerBlob>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreEqual(Convert.ToBase64String(Obj.Digest), Convert.ToBase64String(Obj2.Digest));
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			Assert.AreNotEqual(Guid.Empty, GenObj.ObjectId);
			Assert.AreEqual(Obj.ObjectId,
				(await this.Provider.TryLoadObject<DockerBlob>(GenObj.CollectionName, GenObj.ObjectId)).ObjectId);
			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Function), nameof(Obj.Digest));
			Assert.AreEqual(Obj.FileName, GenObj["FileName"]);
			Assert.AreEqual(Obj.AccountName, GenObj["AccountName"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreEqual(Convert.ToBase64String(Obj.Digest), Convert.ToBase64String(Obj2.Digest));
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);
		}

		[TestMethod]
		public async Task Test_28_NullBinaryValue()
		{
			DockerBlob Obj = new()
			{
				FileName = "Some file",
				AccountName = "Some user"
			};

			await this.Provider.Insert(Obj);

			DockerBlob Obj2 = await this.Load<DockerBlob>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreSequenceEqual(Obj.Digest, Obj2.Digest);
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);

			GenericObject GenObj = await this.Load<GenericObject>(Obj);

			Assert.AreNotEqual(Guid.Empty, GenObj.ObjectId);
			Assert.AreEqual(Obj.ObjectId,
				(await this.Provider.TryLoadObject<DockerBlob>(GenObj.CollectionName, GenObj.ObjectId)).ObjectId);
			await this.AssertGeneralizedFields(Obj, GenObj, nameof(Obj.Function), nameof(Obj.Digest));
			Assert.AreEqual(Obj.FileName, GenObj["FileName"]);
			Assert.AreEqual(Obj.AccountName, GenObj["AccountName"]);

			Obj2 = await this.Specialize(GenObj, Obj2);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreSequenceEqual(Obj.Digest, Obj2.Digest);
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);
		}

		[TestMethod]
		public async Task Test_29_EncryptedPrimitiveFields()
		{
			SimpleEncrypted Obj = new()
			{
				Boolean1 = true,
				Boolean2 = false,
				Byte = 15,
				Short = -1234,
				Int = -23456789,
				Long = -345456456456456345,
				SByte = -45,
				UShort = 23456,
				UInt = 334534564,
				ULong = 4345345345345345,
				Char = '☀',
				Decimal = 12345.6789M,
				Double = 12345.6789,
				Single = 12345.6789f,
				String = "Today, there will be a lot of ☀.",
				DateTime = SampleTime,
				DateTimeOffset = SampleOffset,
				Guid = Guid.NewGuid(),
				NormalEnum = NormalEnum.Option3,
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4,
				CIString = "Hello World!"
			};

			Obj.TimeSpan = Obj.DateTime.TimeOfDay;

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			SimpleEncrypted Obj2 = await this.Load<SimpleEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		internal static void AssertEqual(SimpleEncrypted Obj, SimpleEncrypted Obj2)
		{
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.DateTimeOffset, Obj2.DateTimeOffset);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.CIString, Obj2.CIString);
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
		}

		[TestMethod]
		public async Task Test_30_EncryptedNullableFields()
		{
			NullableEncrypted Obj = new()
			{
				Boolean1 = true,
				Byte = 15,
				Int = -23456789,
				SByte = -45,
				UInt = 334534564,
				Char = '☀',
				Double = 12345.6789,
				String = "Today, there will be a lot of ☀.",
				TimeSpan = SampleTime.TimeOfDay,
				NormalEnum = NormalEnum.Option3
			};

			await this.Provider.Insert(Obj);

			NullableEncrypted Obj2 = await this.Load<NullableEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(NullableEncrypted Obj, NullableEncrypted Obj2)
		{
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_31_EncryptedNullableFieldsWithAlternateValues()
		{
			NullableEncrypted Obj = new()
			{
				Boolean2 = false,
				Short = -1234,
				Long = -345456456456456345,
				UShort = 23456,
				ULong = 4345345345345345,
				Decimal = 12345.6789M,
				Single = 12345.6789f,
				DateTime = SampleTime,
				Guid = Guid.NewGuid(),
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4
			};

			await this.Provider.Insert(Obj);

			NullableEncrypted Obj2 = await this.Load<NullableEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_32_EncryptedDeclaredDefaults()
		{
			DefaultEncrypted Obj = new()
			{
				Short = -1234,
				Long = -345456456456456345,
				UShort = 23456,
				ULong = 4345345345345345,
				Decimal = 12345.6789M,
				Single = 12345.6789f,
				DateTime = SampleTime,
				Guid = Guid.NewGuid(),
				FlagsEnum = FlagsEnum.Option1 | FlagsEnum.Option4
			};

			await this.Provider.Insert(Obj);

			DefaultEncrypted Obj2 = await this.Load<DefaultEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			AssertOmitted(Stored, nameof(Obj.Boolean1), nameof(Obj.Boolean2), nameof(Obj.Byte),
				nameof(Obj.Int), nameof(Obj.SByte), nameof(Obj.UInt), nameof(Obj.Char),
				nameof(Obj.Double), nameof(Obj.String), nameof(Obj.TimeSpan), nameof(Obj.NormalEnum),
				nameof(Obj.String2));
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		internal static void AssertEqual(DefaultEncrypted Obj, DefaultEncrypted Obj2)
		{
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
			AssertEx.Same(Obj.Boolean1, Obj2.Boolean1);
			AssertEx.Same(Obj.Boolean2, Obj2.Boolean2);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.String2, Obj2.String2);
		}

		[TestMethod]
		public async Task Test_33_EncryptedOmittedDefaultValues()
		{
			DefaultEncrypted Obj = new()
			{
				Boolean1 = false,
				Boolean2 = true,
				Byte = 15,
				Int = -23456789,
				SByte = -45,
				UInt = 334534564,
				Char = '☀',
				Double = 12345.6789,
				String = "Today, there will be a lot of ☀.",
				TimeSpan = SampleTime.TimeOfDay,
				NormalEnum = NormalEnum.Option3,
				String2 = "Hello"
			};

			await this.Provider.Insert(Obj);

			DefaultEncrypted Obj2 = await this.Load<DefaultEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			AssertOmitted(Stored, nameof(Obj.Short), nameof(Obj.Long), nameof(Obj.UShort),
				nameof(Obj.ULong), nameof(Obj.Decimal), nameof(Obj.Single), nameof(Obj.DateTime),
				nameof(Obj.Guid), nameof(Obj.FlagsEnum));
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		[TestMethod]
		public async Task Test_34_EncryptedPrimitiveArrays()
		{
			SimpleArraysEncrypted Obj = new()
			{
				Boolean = [true, false],
				Byte = [1, 2, 3],
				Short = [1, 2, 3],
				Int = [1, 2, 3],
				Long = [1, 2, 3],
				SByte = [1, 2, 3],
				UShort = [1, 2, 3],
				UInt = [1, 2, 3],
				ULong = [1, 2, 3],
				Char = ['a', 'b', 'c', '☀'],
				Decimal = [1, 2, 3],
				Double = [1, 2, 3],
				Single = [1, 2, 3],
				String = ["a", "b", "c", "Today, there will be a lot of ☀."],
				DateTime = [SampleTime, DateTime.Today, DateTime.MinValue, DateTime.MaxValue],
				TimeSpan = [SampleTime.TimeOfDay, TimeSpan.Zero],
				Guid = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()],
				NormalEnum = [NormalEnum.Option3, NormalEnum.Option1, NormalEnum.Option4],
				FlagsEnum = [FlagsEnum.Option1 | FlagsEnum.Option4, FlagsEnum.Option3],
				CIStrings = ["a", "b", "c", "Today, there will be a lot of ☀."]
			};

			await this.Provider.Insert(Obj);

			SimpleArraysEncrypted Obj2 = await this.Load<SimpleArraysEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(SimpleArraysEncrypted Obj, SimpleArraysEncrypted Obj2)
		{
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
			AssertEx.Same(Obj.CIStrings, Obj2.CIStrings);
		}

		[TestMethod]
		public async Task Test_35_EncryptedArraysOfNullableValues()
		{
			NullableArraysEncrypted Obj = new()
			{
				Boolean = [true, null, false],
				Byte = [1, null, 3],
				Short = [1, null, 3],
				Int = [1, null, 3],
				Long = [1, null, 3],
				SByte = [1, null, 3],
				UShort = [1, null, 3],
				UInt = [1, null, 3],
				ULong = [1, null, 3],
				Char = ['a', 'b', null, '☀'],
				Decimal = [1, null, 3],
				Double = [1, null, 3],
				Single = [1, null, 3],
				DateTime = [SampleTime, null, DateTime.MinValue, DateTime.MaxValue],
				TimeSpan = [SampleTime.TimeOfDay, null, TimeSpan.Zero],
				Guid = [Guid.NewGuid(), null, Guid.NewGuid()],
				NormalEnum = [NormalEnum.Option3, null, NormalEnum.Option4],
				FlagsEnum = [FlagsEnum.Option1 | FlagsEnum.Option4, null, FlagsEnum.Option3]
			};

			await this.Provider.Insert(Obj);

			NullableArraysEncrypted Obj2 = await this.Load<NullableArraysEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(NullableArraysEncrypted Obj, NullableArraysEncrypted Obj2)
		{
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_36_EncryptedEmbeddedObjects()
		{
			ContainerEncrypted Obj = new()
			{
				Embedded = new()
				{
					Byte = 10,
					Short = 1000,
					Int = 10000000
				},
				EmbeddedNull = null,
				MultipleEmbedded =
				[
					new()
					{
						Byte = 20,
						Short = 2000,
						Int = 20000000
					},
					new()
					{
						Byte = 30,
						Short = 3000,
						Int = 30000000
					},
					new()
					{
						Byte = 40,
						Short = 4000,
						Int = 40000000
					}
				],
				MultipleEmbeddedNullable =
				[
					new()
					{
						Byte = 20,
						Short = 2000,
						Int = 20000000
					},
					null,
					new()
					{
						Byte = 40,
						Short = 4000,
						Int = 40000000
					}
				],
				MultipleEmbeddedNull = null
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			ContainerEncrypted Obj2 = await this.Load<ContainerEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(ContainerEncrypted Obj, ContainerEncrypted Obj2)
		{
			AssertEx.Same(Obj.ObjectId, Obj2.ObjectId);
			AssertEx.Same(Obj.Embedded.Byte, Obj2.Embedded.Byte);
			AssertEx.Same(Obj.Embedded.Short, Obj2.Embedded.Short);
			AssertEx.Same(Obj.Embedded.Int, Obj2.Embedded.Int);
			AssertEx.Same(Obj.EmbeddedNull, Obj2.EmbeddedNull);
			AssertEx.Same(Obj.MultipleEmbedded[0].Byte, Obj2.MultipleEmbedded[0].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[0].Short, Obj2.MultipleEmbedded[0].Short);
			AssertEx.Same(Obj.MultipleEmbedded[0].Int, Obj2.MultipleEmbedded[0].Int);
			AssertEx.Same(Obj.MultipleEmbedded[1].Byte, Obj2.MultipleEmbedded[1].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[1].Short, Obj2.MultipleEmbedded[1].Short);
			AssertEx.Same(Obj.MultipleEmbedded[1].Int, Obj2.MultipleEmbedded[1].Int);
			AssertEx.Same(Obj.MultipleEmbedded[2].Byte, Obj2.MultipleEmbedded[2].Byte);
			AssertEx.Same(Obj.MultipleEmbedded[2].Short, Obj2.MultipleEmbedded[2].Short);
			AssertEx.Same(Obj.MultipleEmbedded[2].Int, Obj2.MultipleEmbedded[2].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Byte, Obj2.MultipleEmbeddedNullable[0].Byte);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Short, Obj2.MultipleEmbeddedNullable[0].Short);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[0].Int, Obj2.MultipleEmbeddedNullable[0].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[1], Obj2.MultipleEmbeddedNullable[1]);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Byte, Obj2.MultipleEmbeddedNullable[2].Byte);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Short, Obj2.MultipleEmbeddedNullable[2].Short);
			AssertEx.Same(Obj.MultipleEmbeddedNullable[2].Int, Obj2.MultipleEmbeddedNullable[2].Int);
			AssertEx.Same(Obj.MultipleEmbeddedNull, Obj2.MultipleEmbeddedNull);
		}

		[TestMethod]
		public async Task Test_37_EncryptedJaggedArrays()
		{
			ArraysOfArraysEncrypted Obj = new()
			{
				Boolean = [[true, false], [false, true]],
				Byte = [[1, 2, 3], [2, 3, 4]],
				Short = [[1, 2, 3], [2, 3, 4]],
				Int = [[1, 2, 3], [2, 3, 4]],
				Long = [[1, 2, 3], [2, 3, 4]],
				SByte = [[1, 2, 3], [2, 3, 4]],
				UShort = [[1, 2, 3], [2, 3, 4]],
				UInt = [[1, 2, 3], [2, 3, 4]],
				ULong = [[1, 2, 3], [2, 3, 4]],
				Char = [['a', 'b', 'c', '☀'], ['a', 'b', 'c']],
				Decimal = [[1, 2, 3], [2, 3, 4]],
				Double = [[1, 2, 3], [2, 3, 4]],
				Single = [[1, 2, 3], [2, 3, 4]],
				String = [["a", "b", "c", "Today, there will be a lot of ☀."], ["a", "b", "c"]],
				CIStrings = [["a", "b", "c", "Today, there will be a lot of ☀."], ["a", "b", "c"]],
				DateTime = [[SampleTime, DateTime.Today, DateTime.MinValue, DateTime.MaxValue], [DateTime.MinValue, DateTime.MaxValue]],
				TimeSpan = [[SampleTime.TimeOfDay, TimeSpan.Zero], [TimeSpan.MinValue, TimeSpan.MaxValue]],
				Guid = [[Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()], [Guid.NewGuid(), Guid.NewGuid()]],
				NormalEnum = [[NormalEnum.Option3, NormalEnum.Option1, NormalEnum.Option4], [NormalEnum.Option1, NormalEnum.Option2]],
				FlagsEnum = [[FlagsEnum.Option1 | FlagsEnum.Option4, FlagsEnum.Option3], [FlagsEnum.Option2, FlagsEnum.Option3]]
			};

			await this.Provider.Insert(Obj);

			ArraysOfArraysEncrypted Obj2 = await this.Load<ArraysOfArraysEncrypted>(Obj);

			AssertEqual(Obj, Obj2);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			AssertEqual(Obj, Obj2);
		}

		private static void AssertEqual(ArraysOfArraysEncrypted Obj, ArraysOfArraysEncrypted Obj2)
		{
			AssertEx.Same(Obj.Boolean, Obj2.Boolean);
			AssertEx.Same(Obj.Byte, Obj2.Byte);
			AssertEx.Same(Obj.Short, Obj2.Short);
			AssertEx.Same(Obj.Int, Obj2.Int);
			AssertEx.Same(Obj.Long, Obj2.Long);
			AssertEx.Same(Obj.SByte, Obj2.SByte);
			AssertEx.Same(Obj.UShort, Obj2.UShort);
			AssertEx.Same(Obj.UInt, Obj2.UInt);
			AssertEx.Same(Obj.ULong, Obj2.ULong);
			AssertEx.Same(Obj.Char, Obj2.Char);
			AssertEx.Same(Obj.Decimal, Obj2.Decimal);
			AssertEx.Same(Obj.Double, Obj2.Double);
			AssertEx.Same(Obj.Single, Obj2.Single);
			AssertEx.Same(Obj.String, Obj2.String);
			AssertEx.Same(Obj.CIStrings, Obj2.CIStrings);
			AssertEx.Same(Obj.DateTime, Obj2.DateTime);
			AssertEx.Same(Obj.TimeSpan, Obj2.TimeSpan);
			AssertEx.Same(Obj.Guid, Obj2.Guid);
			AssertEx.Same(Obj.NormalEnum, Obj2.NormalEnum);
			AssertEx.Same(Obj.FlagsEnum, Obj2.FlagsEnum);
		}

		[TestMethod]
		public async Task Test_38_EncryptedDuration()
		{
			StructsEncrypted Obj = new()
			{
				Duration = new Content.Duration(true, 1, 2, 3, 4, 5, 6)
			};

			Assert.IsTrue(Obj.ObjectId.Equals(Guid.Empty));

			await this.Provider.Insert(Obj);

			Assert.IsFalse(Obj.ObjectId.Equals(Guid.Empty));

			StructsEncrypted Obj2 = await this.Load<StructsEncrypted>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.IsTrue(Obj2.Duration.Negation);
			Assert.AreEqual(1, Obj2.Duration.Years);
			Assert.AreEqual(2, Obj2.Duration.Months);
			Assert.AreEqual(3, Obj2.Duration.Days);
			Assert.AreEqual(4, Obj2.Duration.Hours);
			Assert.AreEqual(5, Obj2.Duration.Minutes);
			Assert.AreEqual(6, Obj2.Duration.Seconds);
		}

		[TestMethod]
		public async Task Test_39_EncryptedBinaryValue()
		{
			DockerBlobEncrypted Obj = new()
			{
				Function = HashFunction.SHA256,
				Digest =
				[
					0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
					10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
					20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
					30, 31
				],
				FileName = "Some file",
				AccountName = "Some user"
			};

			await this.Provider.Insert(Obj);

			DockerBlobEncrypted Obj2 = await this.Load<DockerBlobEncrypted>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreEqual(Convert.ToBase64String(Obj.Digest), Convert.ToBase64String(Obj2.Digest));
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreEqual(Convert.ToBase64String(Obj.Digest), Convert.ToBase64String(Obj2.Digest));
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);
		}

		[TestMethod]
		public async Task Test_40_EncryptedNullBinaryValue()
		{
			DockerBlobEncrypted Obj = new()
			{
				FileName = "Some file",
				AccountName = "Some user"
			};

			await this.Provider.Insert(Obj);

			DockerBlobEncrypted Obj2 = await this.Load<DockerBlobEncrypted>(Obj);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreSequenceEqual(Obj.Digest, Obj2.Digest);
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);

			GenericObject Stored = await this.Load<GenericObject>(Obj);
			Assert.AreEqual(await this.Provider.GetCollection(Obj), Stored.CollectionName);
			Assert.AreNotEqual(Guid.Empty, Stored.ObjectId);

			Obj2 = await this.Specialize(Stored, Obj2);

			Assert.AreEqual(Obj.ObjectId, Obj2.ObjectId);
			Assert.AreEqual(Obj.Function, Obj2.Function);
			Assert.AreSequenceEqual(Obj.Digest, Obj2.Digest);
			Assert.AreEqual(Obj.FileName, Obj2.FileName);
			Assert.AreEqual(Obj.AccountName, Obj2.AccountName);
		}

		// TODO: Objects, by reference, nullable (incl. null strings, arrays)
		// TODO: Multidimensional arrays
	}
}
