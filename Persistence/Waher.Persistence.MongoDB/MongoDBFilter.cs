using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Translates a persistence filter into a MongoDB query and, when needed,
	/// a predicate to apply to the objects returned by that query.
	/// </summary>
	internal class MongoDBFilter
	{
		private static readonly FilterDefinitionBuilder<BsonDocument> builder = Builders<BsonDocument>.Filter;
		private readonly FilterDefinition<BsonDocument> query;
		private readonly Predicate<object> matches;
		private readonly Predicate<object> postFilter;

		private MongoDBFilter(FilterDefinition<BsonDocument> Query, Predicate<object> Matches, Predicate<object> PostFilter = null)
		{
			this.query = Query;
			this.matches = Matches;
			this.postFilter = PostFilter;
		}

		internal static FilterDefinition<BsonDocument> Create(Filter Filter, ObjectSerializer Serializer, out Predicate<object> PostFilter)
		{
			MongoDBFilter Result = Translate(Filter, Serializer);
			PostFilter = Result.postFilter;
			return Result.query;
		}

		private static MongoDBFilter Translate(Filter Filter, ObjectSerializer Serializer)
		{
			if (Filter is null)
				return new MongoDBFilter(builder.Empty, _ => true);

			if (Filter is FilterAnd || Filter is FilterOr)
			{
				MongoDBFilter[] Children = ((FilterChildren)Filter).ChildFilters.Select(Child => Translate(Child, Serializer)).ToArray();
				MongoDBFilter[] Inexact = Children.Where(Child => Child.postFilter is not null).ToArray();
				if (Filter is FilterAnd)
				{
					return new MongoDBFilter(Children.Length == 0 ? builder.Empty : builder.And(Children.Select(Child => Child.query)),
						Obj => Children.All(Child => Child.matches(Obj)),
						Inexact.Length == 0 ? null : Obj => Inexact.All(Child => Child.postFilter(Obj)));
				}
				else
				{
					Predicate<object> Matches = Obj => Children.Any(Child => Child.matches(Obj));
					FilterDefinition<BsonDocument> Query = Children.Length == 0 ? new BsonDocument("$expr", false) :
						Children.Any(Child => Child.query == builder.Empty) ? builder.Empty : builder.Or(Children.Select(Child => Child.query));
					return new MongoDBFilter(Query, Matches, Inexact.Length == 0 ? null : Matches);
				}
			}

			if (Filter is FilterNot Not)
			{
				MongoDBFilter Child = Translate(Not.ChildFilter, Serializer);
				Predicate<object> Matches = Obj => !Child.matches(Obj);
				// Negating a superset would exclude genuine matches.
				if (Child.postFilter is not null)
					return new MongoDBFilter(builder.Empty, Matches, Matches);
				else if (Child.query == builder.Empty)
					return new MongoDBFilter(new BsonDocument("$expr", false), Matches);
				else
					return new MongoDBFilter(builder.Not(Child.query), Matches);
			}

			if (Filter is FilterFieldLikeRegEx Like)
				return TranslateRegex(Like, Serializer);

			if (Filter is FilterFieldValue Field)
			{
				Predicate<object> Matches = Obj => TryGetValue(Serializer, Obj, Field.FieldName, out object Value) &&
					MongoDBProvider.Compare(Field, Value);

				// Both historical DateTimeOffset formats represent an instant, but have different BSON orderings.
				// Case insensitive strings in members of type object are stored without their lower-case versions.
				if (Field.Value is DateTimeOffset || (Field.Value is DateTime && HasOffset(Serializer, Field.FieldName)) ||
					(Field.Value is CaseInsensitiveString && IsDynamic(Serializer, Field.FieldName)))
				{
					return new MongoDBFilter(builder.Empty, Matches, Matches);
				}

				FilterDefinition<BsonDocument> Query = MongoDBProvider.Convert(Field, Serializer);

				// Members of type object can also contain dates with an offset. These are stored as documents.
				if (Field.Value is DateTime && IsDynamic(Serializer, Field.FieldName))
					return new MongoDBFilter(Query | builder.Gte<BsonValue>(Serializer.ToShortName(Field.FieldName), new BsonDocument()), Matches, Matches);
				else
					return new MongoDBFilter(Query, Matches);
			}

			if (Filter is ICustomFilter Custom)
				return new MongoDBFilter(builder.Empty, Custom.Passes, Custom.Passes);

			throw new NotSupportedException("Filters of type " + Filter.GetType().FullName + " not supported.");
		}

		private static bool HasOffset(ObjectSerializer Serializer, string FieldName)
		{
			return Serializer.TryGetFieldType(FieldName, null, out Type Type) &&
				(Type == typeof(DateTimeOffset) || Type == typeof(DateTimeOffset?));
		}

		private static bool IsDynamic(ObjectSerializer Serializer, string FieldName)
		{
			return Serializer.TryGetFieldType(FieldName, null, out Type Type) && MongoDBProvider.IsDynamic(Type);
		}

		// A sequence of ASCII literals or positive ASCII classes, with an optional greedy
		// trailing wildcard, has the same first-match semantics in .NET and PCRE.
		private static readonly Regex commonPattern = new(@"\A(?:[A-Za-z0-9 _-]|\[(?:[A-Za-z0-9](?:-[A-Za-z0-9])?)+\])*(?:\.\*)?\z",
			RegexOptions.CultureInvariant);

		private static MongoDBFilter TranslateRegex(FilterFieldLikeRegEx Filter, ObjectSerializer Serializer)
		{
			string Pattern = Filter.RegularExpression;
			Regex Sensitive = new(Pattern, RegexOptions.Singleline);
			Regex Insensitive = null;

			bool Compare(object Value)
			{
				if (Value is null)
					return false;

				string Text = Value.ToString();
				if (Text is null)
					return false;

				Regex Expression = Value is CaseInsensitiveString ? Insensitive ??= new Regex(Pattern, RegexOptions.Singleline | RegexOptions.IgnoreCase) : Sensitive;
				Match Match = Expression.Match(Text);
				return Match.Success && Match.Index == 0 && Match.Length == Text.Length;
			}

			Predicate<object> Matches = Obj => TryGetValue(Serializer, Obj, Filter.FieldName, out object Value) && Compare(Value);
			string Name = Serializer.ToShortName(Filter.FieldName);
			if (!Serializer.TryGetFieldType(Filter.FieldName, null, out Type Type) || Name == "_id" ||
				Serializer.IsEncryptedField(Filter.FieldName) || (Type != typeof(string) && Type != typeof(CaseInsensitiveString)))
			{
				// A non-string BSON value can still have a matching .NET string representation.
				return new MongoDBFilter(builder.Empty, Matches, Matches);
			}

			string Body = Pattern.StartsWith(@"\A", StringComparison.Ordinal) ? Pattern[2..] :
				Pattern.StartsWith('^') ? Pattern[1..] : Pattern;
			if (Body.EndsWith(@"\z", StringComparison.Ordinal))
				Body = Body[..^2];
			else if (Body.EndsWith('$'))
				Body = Body[..^1];

			string Simple = Body.StartsWith("(?s:", StringComparison.Ordinal) && Body.EndsWith(')') ? Body[4..^1] : Body;
			bool Common = Simple.Length <= 512 && commonPattern.IsMatch(Simple);
			bool IgnoreCase = Type == typeof(CaseInsensitiveString);
			bool Exact = Common && (!IgnoreCase || !Simple.Any(char.IsAsciiLetter));
			FilterDefinition<BsonDocument> Query;
			if (Common)
			{
				string Anchored = @"\A" + Simple + @"\z";
				string Options = Simple.EndsWith(".*", StringComparison.Ordinal) ? "s" : string.Empty;
				// ASCII case folds are shared. Include other characters as candidates for .NET's culture-specific folds.
				Query = Exact ? builder.Regex(Name, new BsonRegularExpression(Anchored, Options)) :
					builder.Regex(Name, new BsonRegularExpression(Anchored + @"|[^\x00-\x7f]", "i" + Options));
			}
			else
			{
				// Only a mandatory literal prefix is safe when the engines can choose different matches.
				// Alternation, inline options and an optional final atom can all invalidate a prefix.
				int i = 0;
				if (!Body.Contains('|') && !Body.Contains("(?", StringComparison.Ordinal))
				{
					while (i < Body.Length && i < 512 && (char.IsAsciiLetterOrDigit(Body[i]) || Body[i] == ' '))
						i++;

					if (i > 0 && i < Body.Length && (Body[i] == '?' || Body[i] == '*' || Body[i] == '{'))
						i--;
				}

				if (i == 0)
					Query = builder.Type(Name, BsonType.String);
				else if (IgnoreCase)
					Query = builder.Regex(Name, new BsonRegularExpression(@"\A" + Body[..i] + @"|[^\x00-\x7f]", "i"));
				else
					Query = builder.Regex(Name, new BsonRegularExpression(@"\A" + Body[..i]));
			}

			if (Serializer.TryGetDefault(Filter.FieldName, out object Default) && Compare(Default))
				Query |= builder.Exists(Name, false);

			return new MongoDBFilter(Query, Matches, Exact ? null : Matches);
		}

		private static bool TryGetValue(ObjectSerializer Serializer, object Obj, string FieldName, out object Value)
		{
			Value = Obj;
			foreach (string Part in FieldName.Split('.'))
			{
				if (Value is GenericObject Generic && (Part == "_id" || Part == nameof(GenericObject.ObjectId)))
				{
					Value = Generic.ObjectId;
					continue;
				}

				if (Value is null || Serializer.ProviderInstance.GetObjectSerializer(Value.GetType()) is not ObjectSerializer Current ||
					!Current.TryGetFieldValue(Part == "_id" ? Current.ObjectIdMemberName ?? Part : Part, Value, out Value))
				{
					return false;
				}

				// Generic objects contain values as they are stored together with their types.
				if (Value is GenericObject Typed && Typed.TryGetFieldValue("_valueType", out _))
					Value = Serializer.ProviderInstance.ReadDynamic(Serializer.ProviderInstance.WriteValue(Typed));
				else if (Value is IElement Element)
					Value = Element.AssociatedObjectValue;
			}

			return true;
		}
	}
}
