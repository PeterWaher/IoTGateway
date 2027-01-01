using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.Mcp.Model.ContentBlocks;
using Waher.Persistence;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Script;
using Waher.Script.Model;

namespace Waher.Networking.HTTP.Mcp.Model.Server
{
	/// <summary>
	/// Contains information about an MCP Server Tool
	/// </summary>
	public class Tool : ProtectedMethod
	{
		private const string McpToolResultTitle = "Result";
		private const string McpToolResultDescription = "Result returned after executing the tool.";

		/// <summary>
		/// Maximum number of objects that are described in full in a schema.
		/// </summary>
		private const int MaxDescribedObjects = 1000;

		/// <summary>
		/// Regular expression describing durations, in text form, for instance P1Y6M.
		/// </summary>
		private const string DurationPattern = @"^-?P(\d+Y)?(\d+M)?(\d+D)?(T(\d+H)?(\d+M)?(\d+(\.\d*)?S)?)?$";

		/// <summary>
		/// Regular expression describing time spans, in text form, for instance 1.12:30:00.
		/// </summary>
		private const string TimeSpanPattern = @"^-?(\d+\.)?\d{1,2}:\d{2}(:\d{2}(\.\d{1,7})?)?$";

		private Icons? icons = null;
		private string? newName = null;

		/// <summary>
		/// Contains information about an MCP Server Tool
		/// </summary>
		/// <param name="Method">Method to invoke when tool is executed.</param>
		/// <param name="Attributes">Attributes associated with tool.</param>
		/// <param name="MetaData">Meta-data associated with tool.</param>
		public Tool(IProtectedMethodInfo Method, McpServerToolAttribute Attributes,
			params KeyValuePair<string, object>[] MetaData)
			: base(Method, false)
		{
			this.Attributes = Attributes;
			this.MetaData = MetaData;
			this.HasStructuredReturnValue = this.HasReturnValue;

			Type ReturnType = this.Method.ReturnType;

			while (this.HasStructuredReturnValue)
			{
				if (HttpMcpServerResource.TryGetEncodingContentBlock(ReturnType,
					out IContentBlock ContentBlock))
				{
					this.HasStructuredReturnValue = ContentBlock.IsStructuredContent;
					break;
				}
				else if (typeof(IContentBlock).IsAssignableFrom(Method.ReturnType))
				{
					ContentBlock = (ContentBlock)Types.Instantiate(ReturnType);
					if (!ContentBlock.IsStructuredContent)
						this.HasStructuredReturnValue = false;
					break;
				}
				else if (ReturnType.IsGenericType &&
					ReturnType.GetGenericTypeDefinition() == typeof(Task<>))
				{
					Type[] TypeArguments = ReturnType.GetGenericArguments();
					if (TypeArguments.Length == 1)
						ReturnType = TypeArguments[0];
					else
						break;
				}
				else
					break;
			}
		}

		/// <summary>
		/// Attributes associated with tool.
		/// </summary>
		public McpServerToolAttribute Attributes { get; }

		/// <summary>
		/// Name clients use when calling the tool. It differs from the name of the method, 
		/// if the MCP server has other tools with the same name.
		/// </summary>
		public string McpName => this.newName ?? this.Method.Name;

		/// <summary>
		/// A human-readable title for the tool.
		/// </summary>
		public string Title => this.Attributes.Title;

		/// <summary>
		/// A human-readable description of the tool.
		/// 
		/// This can be used by clients to improve the LLM's understanding of available tools. 
		/// It can be thought of like a "hint" to the model.
		/// </summary>
		public string Description => this.Attributes.Description;

		/// <summary>
		/// Name of method that returns an Icon?, an an Icon[]? or an Icons? resource 
		/// representing the prompt. If null or empty, the icon of the MCP server will 
		/// be used.
		/// </summary>
		public string IconsMethod => this.Attributes.IconsMethod;

		/// <summary>
		/// If the tool can modify the environment. If false, the tool is expected to be 
		/// read-only and not cause any side effects.
		/// </summary>
		public bool CanModifyEnvironment => this.Attributes.CanModifyEnvironment;

		/// <summary>
		/// If true, the tool may perform destructive updates to its environment.
		/// If false, the tool performs only additive updates.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool CanDestroyEnvironment => this.Attributes.CanDestroyEnvironment;

		/// <summary>
		/// If true, calling the tool repeatedly with the same arguments
		/// will have no additional effect on its environment.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool Idempotent => this.Attributes.Idempotent;

		/// <summary>
		/// If true, this tool may interact with an "open world" of external
		/// entities.If false, the tool's domain of interaction is closed.
		/// </summary>
		public bool OpenWorldAccess => this.Attributes.OpenWorldAccess;

		/// <summary>
		/// Meta-data associated with tool.
		/// </summary>
		public KeyValuePair<string, object>[] MetaData { get; }

		/// <summary>
		/// If the tool returns a structured return value.
		/// </summary>
		public bool HasStructuredReturnValue { get; }

		/// <summary>
		/// Gives the tool a new name.
		/// </summary>
		/// <param name="Name">New name.</param>
		internal void Rename(string Name)
		{
			this.newName = Name;
			this.Name = Name;
		}

		/// <summary>
		/// Converts object to a generic representation.
		/// </summary>
		/// <param name="Resource">MCP Server reference.</param>
		/// <returns>Generic representation.</returns>
		public async Task<Dictionary<string, object?>> ToJson(HttpMcpServerResource Resource)
		{
			this.icons ??= await GetIcons(this.Method.WebService as HttpMcpServerResource ?? Resource, this.IconsMethod);

			Dictionary<string, object?> Annotations = new Dictionary<string, object?>()
			{
				{ "readOnlyHint", !this.CanModifyEnvironment },
				{ "destructiveHint", this.CanDestroyEnvironment },
				{ "idempotentHint", this.Idempotent },
				{ "openWorldHint", this.OpenWorldAccess }
			};
			Dictionary<string, object?> Result = new Dictionary<string, object?>()
			{
				{ "name", this.McpName },
				{ "execution", new Dictionary<string,object>()
					{
						{ "taskSupport", "optional" }
					}
				},
				{ "inputSchema", await GenerateSchema(this.Method) },
				{ "annotations", Annotations }
			};

			if (!string.IsNullOrEmpty(this.Title))
				Result.Add("title", this.Title);

			if (!string.IsNullOrEmpty(this.Description))
				Result.Add("description", this.Description);

			if (!this.icons.Empty)
				Result.Add("icons", this.icons.ToJson());

			if (this.HasStructuredReturnValue)
			{
				McpParameterAttribute? ReturnInfo = this.Method.ReturnParameter.GetCustomAttribute<McpParameterAttribute>();
				IEnumerable<McpEnumValueAttribute> EnumValues =
					this.Method.ReturnParameter.GetCustomAttributes<McpEnumValueAttribute>();

				Result.Add("outputSchema", await GenerateOutputSchema(this.Method.ReturnType,
					ReturnInfo, EnumValues));
			}

			if ((this.MetaData?.Length ?? 0) > 0)
			{
				Dictionary<string, object?> MetaData = new Dictionary<string, object?>();

				foreach (KeyValuePair<string, object> P in this.MetaData!)
					MetaData[P.Key] = P.Value;

				Result["_meta"] = MetaData;
			}

			return Result;
		}

		internal static async Task<Icons> GetIcons(HttpMcpServerResource Resource, string IconsMethod)
		{
			Icons Icons;

			if (string.IsNullOrEmpty(IconsMethod))
				Icons = new Icons();
			else
			{
				MethodInfo? MI = Resource.GetType().GetMethod(IconsMethod,
					BindingFlags.Static | BindingFlags.Instance |
					BindingFlags.Public | BindingFlags.NonPublic);

				if (MI is null)
					Icons = new Icons();
				else
				{
					object? Obj = await ScriptNode.WaitPossibleTask(MI.Invoke(Resource, null));

					if (Obj is Icons Typed)
						Icons = Typed;
					else if (Obj is Icon[] IconArray)
						Icons = new Icons(IconArray);
					else if (Obj is Icon SingleIcon)
						Icons = new Icons(SingleIcon);
					else if (Obj is null)
						Icons = new Icons();
					else
					{
						throw new ArgumentException("Method " + IconsMethod +
							"returned an invalid type: " + Obj.GetType().FullName,
							nameof(IconsMethod));
					}
				}
			}

			if (Icons.Empty)
				Icons = Resource.Icons;

			return Icons;
		}

		/// <summary>
		/// Checks if the value of a parameter is provided by the server, and not by the client. Such parameters are not described to
		/// the client. Meta-data arguments that have been described using a <see cref="McpParameterAttribute"/> can be provided by
		/// both.
		/// </summary>
		/// <param name="Parameter">Parameter information.</param>
		/// <returns>If the value of the parameter is provided by the server.</returns>
		internal static bool IsProvidedByServer(IProtectedParameterInfo Parameter)
		{
			Type T = Parameter.ParameterType;

			return T == typeof(IJsonRpcCall) ||
				T == typeof(HttpRequest) ||
				T == typeof(HttpResponse) ||
				Parameter.IsIdArgument ||
				(Parameter.IsMetaDataArgument &&
				Parameter.GetCustomAttribute<McpParameterAttribute>() is null);
		}

		/// <summary>
		/// Checks that the client does not provide the value of an argument that is provided by the server.
		/// </summary>
		/// <param name="Method">Method being called.</param>
		/// <param name="Parameters">Named parameters, provided by the client.</param>
		/// <param name="Reason">Reason for not accepting the parameters.</param>
		/// <returns>If the parameters can be accepted.</returns>
		internal static bool CheckClientParameters(ProtectedMethod Method, Dictionary<string, object?> Parameters,
			[NotNullWhen(false)] out string? Reason)
		{
			if (Method.MetaDataArgument.HasValue)
			{
				IProtectedParameterInfo Parameter = Method.Arguments[Method.MetaDataArgument.Value].Parameter;

				if (IsProvidedByServer(Parameter) && Parameters.ContainsKey(Parameter.Name))
				{
					Reason = "Invalid parameter name: " + Parameter.Name;
					return false;
				}
			}

			Reason = null;
			return true;
		}

		/// <summary>
		/// Sets arguments that are provided by the server, and not by the client.
		/// </summary>
		/// <param name="Method">Method being called.</param>
		/// <param name="Id">ID of request.</param>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="MetaData">Additional Meta-Data available for the request.</param>
		/// <param name="Arguments">Arguments to be used in a call to the method.</param>
		internal static void SetServerArguments(ProtectedMethod Method, object? Id,
			IJsonRpcCall Call, Dictionary<string, object?>? MetaData, object?[] Arguments)
		{
			Method.SetSpecialArguments(Id, Call, Arguments);

			if (Method.MetaDataArgument.HasValue)
			{
				int i = Method.MetaDataArgument.Value;

				if (Arguments[i] is null && IsProvidedByServer(Method.Arguments[i].Parameter))
					Arguments[i] = MetaData;
			}
		}

		/// <summary>
		/// Generates an Input Schema for a method, based on its parameters.
		/// </summary>
		/// <param name="Method">Method information.</param>
		/// <returns>Input Schema</returns>
		internal static async Task<Dictionary<string, object?>> GenerateSchema(
			IProtectedMethodInfo Method)
		{
			IProtectedParameterInfo[] Parameters = Method.GetParameters();
			Dictionary<string, object?> Result = new Dictionary<string, object?>()
			{
				{ "type", "object" }
			};

			if (Parameters.Length == 0)
				Result["additionalProperties"] = false;
			else
			{
				Dictionary<string, object?> Properties = new Dictionary<string, object?>();
				ChunkedList<string> Required = new ChunkedList<string>();

				foreach (IProtectedParameterInfo Parameter in Parameters)
				{
					Type ParameterType = Parameter.ParameterType;
					if (IsProvidedByServer(Parameter))
						continue;

					if (!Parameter.IsOptional && !Parameter.HasDefaultValue)
						Required.Add(Parameter.Name);

					McpParameterAttribute? ParameterInfo = Parameter.GetCustomAttribute<McpParameterAttribute>();
					IEnumerable<McpEnumValueAttribute> EnumValues =
						Parameter.GetCustomAttributes<McpEnumValueAttribute>();

					Properties[Parameter.Name] = await GenerateSchema(ParameterType,
						Parameter.HasDefaultValue, Parameter.HasDefaultValue ? Parameter.DefaultValue : null,
						ParameterInfo, EnumValues);
				}

				Result["properties"] = Properties;
				Result["required"] = Required.ToArray();
			}

			return Result;
		}

		internal static async Task<Dictionary<string, object?>> GenerateOutputSchema(
			Type ReturnType, McpParameterAttribute? ParameterInfo,
			IEnumerable<McpEnumValueAttribute> EnumValues)
		{
			object ResultSchema = await GenerateSchema(ReturnType, false, null, ParameterInfo, EnumValues);
			Dictionary<string, object?> Result = new Dictionary<string, object?>()
			{
				{ "type", "object" },
				{ "title", McpToolResultTitle },
				{ "description", McpToolResultDescription },
			};

			// Clients validate results using the properties of the schema. The contents of 
			// a dictionary is returned as it is. Results of other types are encoded, and can 
			// contain null values, for instance. The schemas of such types are therefore not 
			// used for validation, only as information.

			if (ReturnType == typeof(Dictionary<string, object?>) ||
				ReturnType == typeof(Task<Dictionary<string, object?>>))
			{
				Result["properties"] = new Dictionary<string, object?>()
				{
					{ "result", ResultSchema }
				};
			}
			else
				Result["result"] = ResultSchema;

			if (Expression.IsVoid(ReturnType))
				Result["required"] = Array.Empty<string>();
			else
				Result["required"] = new string[] { "result" };

			return Result;
		}

		/// <summary>
		/// Generates an Input/Output Schema element for a given type.
		/// </summary>
		/// <param name="T">Type to generate information about.</param>
		/// <param name="HasDefault">Indicates if the type is associated with a default value.</param>
		/// <param name="Default">The default value.</param>
		/// <param name="ParameterInfo">Parameter information.</param>
		/// <param name="EnumValues">Enumeration values.</param>
		/// <returns>Schema element.</returns>
		internal static Task<object> GenerateSchema(Type T, bool HasDefault, object? Default,
			McpParameterAttribute? ParameterInfo, IEnumerable<McpEnumValueAttribute> EnumValues)
		{
			return GenerateSchema(T, HasDefault, Default, ParameterInfo, EnumValues, new DescribedObjects());
		}

		/// <summary>
		/// Keeps track of the objects described in a schema. Objects can refer to objects of the same type, directly or
		/// indirectly, and describing them would never end.
		/// </summary>
		private class DescribedObjects
		{
			private readonly HashSet<Type> path = new HashSet<Type>();
			private int count = 0;

			/// <summary>
			/// Checks if the properties of an object should be described. If the method returns true, <see cref="End(Type)"/>
			/// must be called when the properties have been described.
			/// </summary>
			/// <param name="T">Type of object.</param>
			/// <returns>If properties should be described.</returns>
			public bool Begin(Type T)
			{
				if (this.count >= MaxDescribedObjects || !this.path.Add(T))
					return false;

				this.count++;
				return true;
			}

			/// <summary>
			/// Called when the properties of an object have been described.
			/// </summary>
			/// <param name="T">Type of object.</param>
			public void End(Type T)
			{
				this.path.Remove(T);
			}
		}

		private static async Task<object> GenerateSchema(Type T, bool HasDefault, object? Default,
			McpParameterAttribute? ParameterInfo, IEnumerable<McpEnumValueAttribute> EnumValues,
			DescribedObjects Described)
		{
			Dictionary<string, object?> Result = new Dictionary<string, object?>();
			bool EmitDefault = HasDefault;

			if (T.IsEnum)
			{
				ChunkedList<Dictionary<string, object?>>? ValuesAndTitles = null;

				if (!(EnumValues is null))
				{
					foreach (McpEnumValueAttribute EnumValue in EnumValues)
					{
						ValuesAndTitles ??= new ChunkedList<Dictionary<string, object?>>();
						ValuesAndTitles.Add(new Dictionary<string, object?>()
						{
							{ "const", EnumValue.Value.ToString() },
							{ "title", EnumValue.Title ?? EnumValue.Value.ToString() }
						});
					}
				}

				if (ValuesAndTitles is null)
				{
					ValuesAndTitles = new ChunkedList<Dictionary<string, object?>>();

					string[] Names = Enum.GetNames(T);
					Array.Sort(Names);

					foreach (string Name in Names)
					{
						ValuesAndTitles.Add(new Dictionary<string, object?>()
						{
							{ "const", Name },
							{ "title", Name }
						});
					}
				}

				if (Attribute.IsDefined(T, typeof(FlagsAttribute)))
				{
					Result["type"] = "array";
					Result["items"] = new Dictionary<string, object?>()
					{
						{ "anyOf", ValuesAndTitles }
					};
				}
				else
				{
					Result["type"] = "string";
					Result["oneOf"] = ValuesAndTitles;
				}
			}
			else
			{
				switch (Type.GetTypeCode(T))
				{
					case TypeCode.Empty:
						Result["type"] = "null";
						break;

					case TypeCode.Object:
						if (T == typeof(CaseInsensitiveString))
							Result["type"] = "string";
						else if (T == typeof(BigInteger))
						{
							Result["type"] = "integer";

							if (Default is BigInteger Integer && Integer >= long.MinValue && Integer <= long.MaxValue)
								Default = (long)Integer;	// To be encoded as a number.
						}
						else if (T == typeof(Array))
							Result["type"] = "array";
						else if (T == typeof(Uri))
						{
							Result["type"] = "string";
							Result["format"] = "uri";
						}
						else if (T == typeof(Duration))
						{
							// Values can be negative, and contain decimals, which the "duration" format
							// in JSON Schema does not permit.

							Result["type"] = "string";
							Result["pattern"] = DurationPattern;
							Default = Default?.ToString();
						}
						else if (T == typeof(TimeSpan))
						{
							Result["type"] = "string";
							Result["pattern"] = TimeSpanPattern;
							Default = Default?.ToString();
						}
						else if (T.IsArray)
						{
							Result["type"] = "array";
							Result["items"] = await GenerateSchema(T.GetElementType()!, false, null, null,
								Array.Empty<McpEnumValueAttribute>(), Described);
						}
						else if (T == typeof(Dictionary<string, object?>))
						{
							EmitDefault = false;
							Result["type"] = "object";
							//Result["additionalProperties"] = true;// new Dictionary<string, object?>();
						}
						else if (T == typeof(CustomEncoding))
						{
							Result["type"] = "string";
							Result["pattern"] = McpFileUploadParameterAttribute.Base64Pattern;

							if (Default is CustomEncoding CustomEncoding)
								Default = Convert.ToBase64String(CustomEncoding.Encoded);
						}
						else
						{
							if (T.IsGenericType)
							{
								Type GenericType = T.GetGenericTypeDefinition();

								if (GenericType == typeof(Nullable<>) ||
									GenericType == typeof(Task<>))
								{
									return await GenerateSchema(T.GenericTypeArguments[0], true, Default,
										ParameterInfo, EnumValues, Described);
								}
							}

							EmitDefault = false;
							Result["type"] = "object";

							if (!Described.Begin(T))
								break;

							Dictionary<string, object?> Properties = new Dictionary<string, object?>();
							Result["properties"] = Properties;

							foreach (FieldInfo FI in T.GetFields(BindingFlags.Public | BindingFlags.Instance))
							{
								Type FieldType = FI.FieldType;
								McpParameterAttribute FieldInfo = FI.GetCustomAttribute<McpParameterAttribute>(true);
								IEnumerable<McpEnumValueAttribute> EnumValues2 =
									FI.GetCustomAttributes<McpEnumValueAttribute>(true);

								object? FieldDefault = Default is null ? null : FI.GetValue(Default);
								Properties[FI.Name] = await GenerateSchema(FieldType, !(Default is null),
									FieldDefault, FieldInfo, EnumValues2, Described);
							}

							foreach (PropertyInfo PI in T.GetProperties(BindingFlags.Public | BindingFlags.Instance))
							{
								Type PropertyType = PI.PropertyType;
								McpParameterAttribute PropertyInfo = PI.GetCustomAttribute<McpParameterAttribute>(true);
								IEnumerable<McpEnumValueAttribute> EnumValues2 =
									PI.GetCustomAttributes<McpEnumValueAttribute>(true);

								object? PropertyDefault = Default is null ? null : PI.GetValue(Default);
								Properties[PI.Name] = await GenerateSchema(PropertyType, !(Default is null),
									PropertyDefault, PropertyInfo, EnumValues2, Described);
							}

							Described.End(T);
						}
						break;

					case TypeCode.DBNull:
						Result["type"] = "null";
						break;

					case TypeCode.Boolean:
						Result["type"] = "boolean";
						break;

					case TypeCode.Char:
						Result["type"] = "string";
						break;

					case TypeCode.SByte:
						Result["type"] = "integer";
						Result["minimum"] = sbyte.MinValue;
						Result["maximum"] = sbyte.MaxValue;
						break;

					case TypeCode.Byte:
						Result["type"] = "integer";
						Result["minimum"] = byte.MinValue;
						Result["maximum"] = byte.MaxValue;
						break;

					case TypeCode.Int16:
						Result["type"] = "integer";
						Result["minimum"] = short.MinValue;
						Result["maximum"] = short.MaxValue;
						break;

					case TypeCode.UInt16:
						Result["type"] = "integer";
						Result["minimum"] = ushort.MinValue;
						Result["maximum"] = ushort.MaxValue;
						break;

					case TypeCode.Int32:
						Result["type"] = "integer";
						Result["minimum"] = int.MinValue;
						Result["maximum"] = int.MaxValue;
						break;

					case TypeCode.UInt32:
						Result["type"] = "integer";
						Result["minimum"] = uint.MinValue;
						Result["maximum"] = uint.MaxValue;
						break;

					case TypeCode.Int64:
						Result["type"] = "integer";
						Result["minimum"] = long.MinValue;
						Result["maximum"] = long.MaxValue;
						break;

					case TypeCode.UInt64:
						Result["type"] = "integer";
						Result["minimum"] = ulong.MinValue;
						Result["maximum"] = ulong.MaxValue;
						break;

					case TypeCode.Single:
					case TypeCode.Double:
					case TypeCode.Decimal:
						Result["type"] = "number";
						break;

					case TypeCode.DateTime:
						{
							Result["type"] = "string";
							Result["format"] = "date-time";
						}
						break;

					case TypeCode.String:
						Result["type"] = "string";
						break;
				}
			}

			if (EmitDefault &&
				!(Default is null) &&
				(ParameterInfo is null ||
				await ParameterInfo.IsValid(Default)))
			{
				Result["default"] = Default;
			}

			ParameterInfo?.Annotate(Result);

			return Result;
		}

		/// <summary>
		/// Tries to build a request for the method, based on the provided named parameters.
		/// </summary>
		/// <param name="Id">ID of request.</param>
		/// <param name="Parameters">Named parameters.</param>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="MetaData">Additional Meta-Data available for the request.</param>
		/// <param name="Reason">Reason for not being able to create request.</param>
		/// <param name="Arguments">Ordered set of typed arguments, to be used in a
		/// call to the method.</param>
		/// <returns>If able to prepare a request to the method.</returns>
		public bool TryBuildRequest(object? Id, Dictionary<string, object?> Parameters,
			IJsonRpcCall Call, Dictionary<string, object?>? MetaData,
			[NotNullWhen(false)] out string? Reason,
			[NotNullWhen(true)] out object?[]? Arguments)
		{
			Arguments = null;

			if (!CheckClientParameters(this, Parameters, out Reason) ||
				!this.TryBuildRequest(Id, Parameters, MetaData, out Reason, out Arguments))
			{
				return false;
			}

			SetServerArguments(this, Id, Call, MetaData, Arguments);

			return true;
		}

	}
}
