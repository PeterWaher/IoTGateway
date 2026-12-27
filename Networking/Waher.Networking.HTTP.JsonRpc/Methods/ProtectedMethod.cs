using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using Waher.Networking.HTTP.JsonRpc.MetaData;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Runtime.Collections;
using Waher.Script;
using Waher.Security;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Information about a protected method.
	/// </summary>
	public class ProtectedMethod
	{
		/// <summary>
		/// Information about a protected method.
		/// </summary>
		/// <param name="Method">Method information.</param>
		/// <param name="CaseSensitive">If names are case sensitive.</param>
		public ProtectedMethod(IProtectedMethodInfo Method, bool CaseSensitive)
			: this(Method, CaseSensitive, Method.GetRequiredPrivileges())
		{
		}

		/// <summary>
		/// Information about a protected method.
		/// </summary>
		/// <param name="Method">bMethod information.</param>
		/// <param name="CaseSensitive">If names are case sensitive.</param>
		/// <param name="RequiredPrivileges">Required privileges</param>
		public ProtectedMethod(IProtectedMethodInfo Method,
			bool CaseSensitive, string[]? RequiredPrivileges)
		{
			IProtectedParameterInfo[] Arguments = Method.GetParameters();
			bool IsSpecialArgument;
			bool IsMetaDataArgument;
			bool IsIdArgument;
			this.Method = Method;
			this.NrArguments = Arguments.Length;
			this.NrSpecialArguments = 0;
			this.RequiredPrivileges = RequiredPrivileges ?? Array.Empty<string>();
			this.RequiresAuthentication = (RequiredPrivileges?.Length ?? 0) > 0;
			this.Arguments = new ProtectedMethodArgumentInfo[this.NrArguments];

			if (CaseSensitive)
				this.NamedArguments = new Dictionary<string, int>(StringComparer.InvariantCulture);
			else
				this.NamedArguments = new Dictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);

			foreach (IProtectedParameterInfo P in Arguments)
			{
				IsMetaDataArgument = false;
				IsIdArgument = false;

				if (P.ParameterType == typeof(IJsonRpcCall))
				{
					if (this.CallArgument is null)
					{
						this.CallArgument = P.Position;
						this.NrSpecialArguments++;
						IsSpecialArgument = true;
					}
					else
						throw new ArgumentException("Only one argument of type IJsonRpcCall is allowed.", nameof(Method));
				}
				else if (P.ParameterType == typeof(HttpRequest))
				{
					if (this.RequestArgument is null)
					{
						this.RequestArgument = P.Position;
						this.NrSpecialArguments++;
						IsSpecialArgument = true;
					}
					else
						throw new ArgumentException("Only one argument of type HttpRequest is allowed.", nameof(Method));
				}
				else if (P.ParameterType == typeof(HttpResponse))
				{
					if (this.ResponseArgument is null)
					{
						this.ResponseArgument = P.Position;
						this.NrSpecialArguments++;
						IsSpecialArgument = true;
					}
					else
						throw new ArgumentException("Only one argument of type HttpResponse is allowed.", nameof(Method));
				}
				else if (P.IsMetaDataArgument)
				{
					if (this.MetaDataArgument is null)
					{
						this.MetaDataArgument = P.Position;
						this.NrSpecialArguments++;
						IsSpecialArgument = true;
						IsMetaDataArgument = true;
					}
					else
						throw new ArgumentException("Only one meta-data argument is allowed.", nameof(Method));
				}
				else if (P.IsIdArgument)
				{
					if (this.IdArgument is null)
					{
						this.IdArgument = P.Position;
						this.NrSpecialArguments++;
						IsSpecialArgument = true;
						IsIdArgument = true;
					}
					else
						throw new ArgumentException("Only one ID argument is allowed.", nameof(Method));
				}
				else
				{
					this.NamedArguments[P.Name] = P.Position;
					IsSpecialArgument = false;
				}

				this.Arguments[P.Position] = new ProtectedMethodArgumentInfo(P, IsSpecialArgument,
					P.HasDefaultValue, P.HasDefaultValue ? P.DefaultValue : null,
					IsMetaDataArgument, IsIdArgument);
			}

			this.Documentation = Method.GetMethodDocumentation();

			this.HasReturnValue = Method.ReturnType != typeof(Task) &&
				!Expression.IsVoid(Method.ReturnType);

			if (this.HasReturnValue)
				this.ReturnValueDocumentation = Method.GetReturnValueDocumentation();
			else
				this.ReturnValueDocumentation = Array.Empty<KeyValuePair<bool, string>>();

			this.Name = Method.DocumentationName;
		}

		/// <summary>
		/// Gets available documentation for a member. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <param name="Object">Member information.</param>
		/// <returns>Array of documentation entries.</returns>
		public static KeyValuePair<bool, string>[] GetDocumentation(ICustomAttributeProvider Object)
		{
			ChunkedList<KeyValuePair<bool, string>>? Documentation = null;

			foreach (object Attribute in Object.GetCustomAttributes(
				typeof(JsonRpcDocumentationAttribute), true))
			{
				if (Attribute is JsonRpcDocumentationAttribute DocAttribute)
				{
					Documentation ??= new ChunkedList<KeyValuePair<bool, string>>();
					Documentation.Add(new KeyValuePair<bool, string>(DocAttribute.IsMarkdown, DocAttribute.Documentation));
				}
			}

			return Documentation?.ToArray() ?? Array.Empty<KeyValuePair<bool, string>>();
		}

		/// <summary>
		/// Authentication mechanisms available to authenticate users, if
		/// authentication is required.
		/// </summary>
		public HttpAuthenticationScheme[]? AuthenticationMechanisms { get; private set; }

		/// <summary>
		/// Method information.
		/// </summary>
		public IProtectedMethodInfo Method { get; }

		/// <summary>
		/// Number of arguments
		/// </summary>
		public int NrArguments { get; }

		/// <summary>
		/// Number of special arguments
		/// </summary>
		public int NrSpecialArguments { get; }

		/// <summary>
		/// Named arguments
		/// </summary>
		public Dictionary<string, int> NamedArguments { get; }

		/// <summary>
		/// Call argument index
		/// </summary>
		public int? CallArgument { get; }

		/// <summary>
		/// HTTP request argument index
		/// </summary>
		public int? RequestArgument { get; }

		/// <summary>
		/// HTTP response argument index
		/// </summary>
		public int? ResponseArgument { get; }

		/// <summary>
		/// Meta-data argument index
		/// </summary>
		public int? MetaDataArgument { get; }

		/// <summary>
		/// ID argument index
		/// </summary>
		public int? IdArgument { get; }

		/// <summary>
		/// Arguments
		/// </summary>
		public ProtectedMethodArgumentInfo[] Arguments { get; }

		/// <summary>
		/// If authentication of the user is required.
		/// </summary>
		public bool RequiresAuthentication { get; }

		/// <summary>
		/// Privileges required by the user that calls the method.
		/// </summary>
		public string[] RequiredPrivileges { get; }

		/// <summary>
		/// Available documentation for the method. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		public KeyValuePair<bool, string>[] Documentation { get; }

		/// <summary>
		/// Available documentation for the return value. Value represents documentation 
		/// text, and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		public KeyValuePair<bool, string>[] ReturnValueDocumentation { get; }

		/// <summary>
		/// If the method has a return value.
		/// </summary>
		public bool HasReturnValue { get; }

		/// <summary>
		/// Name to use in documentation.
		/// </summary>
		public string Name { get; protected set; }

		/// <summary>
		/// Full name of method.
		/// </summary>
		public string FullName => this.Method.FullName;

		/// <summary>
		/// Checks if a user is authorized to call the method.
		/// </summary>
		/// <param name="User">User to check.</param>
		/// <returns>True if the user is authorized, false otherwise.</returns>
		public bool IsAuthorized(IUser? User)
		{
			return this.IsAuthorized(User, out _);
		}

		/// <summary>
		/// Checks if a user is authorized to call the method.
		/// </summary>
		/// <param name="User">User to check.</param>
		/// <param name="MissingPrivilege">Missing privilege, if any.</param>
		/// <returns>True if the user is authorized, false otherwise.</returns>
		public bool IsAuthorized(IUser? User, out string? MissingPrivilege)
		{
			MissingPrivilege = null;

			if (!this.RequiresAuthentication)
				return true;

			if (User is null)
				return false;

			foreach (string Privilege in this.RequiredPrivileges)
			{
				if (!User.HasPrivilege(Privilege))
				{
					MissingPrivilege = Privilege;
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Asserts user is authorized to call the method. If not, a 
		/// <see cref="ForbiddenException"/> is thrown.
		/// </summary>
		/// <param name="ObjectId">Object ID to use in log events.</param>
		/// <param name="User">User accessing method.</param>
		public void AssertAuthorized(string ObjectId, IUser? User)
		{
			if (!this.IsAuthorized(User, out string? MissingPrivilege))
			{
				throw ForbiddenException.AccessDenied(ObjectId,
					User?.UserName ?? string.Empty,
					MissingPrivilege ?? string.Empty);
			}
		}

		/// <summary>
		/// Sets special arguments whose values are provided by the server, and not by the client.
		/// </summary>
		/// <param name="Id">ID of request.</param>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="Arguments">Arguments to be used in a call to the method.</param>
		public void SetSpecialArguments(object? Id, IJsonRpcCall Call, object?[] Arguments)
		{
			if (this.CallArgument.HasValue)
				Arguments[this.CallArgument.Value] = Call;

			if (this.IdArgument.HasValue)
				Arguments[this.IdArgument.Value] = Id;

			if (this.RequestArgument.HasValue)
				Arguments[this.RequestArgument.Value] = (Call as HttpJsonRpcCall)?.Request;

			if (this.ResponseArgument.HasValue)
				Arguments[this.ResponseArgument.Value] = (Call as HttpJsonRpcCall)?.Response;
		}

		/// <summary>
		/// Tries to build a request for the method, based on the provided named parameters.
		/// </summary>
		/// <param name="Id">ID of request.</param>
		/// <param name="Parameters">Named parameters.</param>
		/// <param name="MetaData">Additional Meta-Data available for the request.</param>
		/// <param name="Reason">Reason for not being able to create request.</param>
		/// <param name="Arguments">Ordered set of typed arguments, to be used in a
		/// call to the method.</param>
		/// <returns>If able to prepare a request to the method.</returns>
		public bool TryBuildRequest(object? Id, Dictionary<string, object?> Parameters,
			Dictionary<string, object?>? MetaData,
			[NotNullWhen(false)] out string? Reason,
			[NotNullWhen(true)] out object?[]? Arguments)
		{
			int c = this.NrArguments;
			bool[] ParametersSet = new bool[c];

			Arguments = new object?[c];

			foreach (KeyValuePair<string, object?> P in Parameters)
			{
				if (!this.NamedArguments.TryGetValue(P.Key, out int i))
				{
					if (this.MetaDataArgument.HasValue &&
						(P.Key == this.Arguments[this.MetaDataArgument.Value].Parameter.Name ||
						P.Key == "_meta"))
					{
						i = this.MetaDataArgument.Value;
					}
					else if (P.Key == "_meta")
						continue;
					else
					{
						Reason = "Invalid parameter name: " + P.Key;
						Arguments = null;
						return false;
					}
				}

				object? Value = P.Value;
				ProtectedMethodArgumentInfo ArgumentInfo = this.Arguments[i];

				if (ArgumentInfo.IsMetaDataArgument && !(MetaData is null))
				{
					Dictionary<string, object?>? MetaDataValue = Value as Dictionary<string, object?>;

					if (Value is null || !(MetaDataValue is null))
					{
						if (MetaDataValue is null)
							MetaDataValue = MetaData;
						else
						{
							foreach (KeyValuePair<string, object?> P2 in MetaData)
							{
								if (!MetaDataValue.ContainsKey(P2.Key))
									MetaDataValue[P2.Key] = P2.Value;
							}
						}

						Value = MetaDataValue;
					}
				}
				else if (ArgumentInfo.IsIdArgument)
					Value = Id;

				if (ParametersSet[i])
				{
					Reason = "Parameter specified more than once: " + P.Key;
					Arguments = null;
					return false;
				}

				if (!ArgumentInfo.TryConvert(Value, P.Key, out Arguments[i], out Reason))
				{
					Arguments = null;
					return false;
				}

				ParametersSet[i] = true;
			}

			ChunkedList<string>? Missing = null;

			foreach (ProtectedMethodArgumentInfo Argument in this.Arguments)
			{
				int i = Argument.Parameter.Position;

				if (Argument.IsSpecialArgument || ParametersSet[i])
					continue;

				if (Argument.HasDefaultValue)
					Arguments[i] = Argument.DefaultValue;
				else
				{
					Missing ??= new ChunkedList<string>();
					Missing.Add(Argument.Parameter.Name);
				}
			}

			if (!(Missing is null))
			{
				Reason = "Missing required parameters. Not specified: " +
					string.Join(", ", Missing.ToArray()) + ".";
				Arguments = null;
				return false;
			}

			if (this.MetaDataArgument.HasValue && !ParametersSet[this.MetaDataArgument.Value])
			{
				ProtectedMethodArgumentInfo Argument = this.Arguments[this.MetaDataArgument.Value];

				Arguments[this.MetaDataArgument.Value] = Argument.HasDefaultValue ?
					Argument.DefaultValue : MetaData;
			}

			Reason = null;

			return true;
		}

		/// <summary>
		/// Updates the authentication mechanisms available to authenticate users that
		/// want to access the method.
		/// </summary>
		public void UpdateAuthenticationMechanisms()
		{
			this.UpdateAuthenticationMechanisms(null);
		}

		/// <summary>
		/// Updates the authentication mechanisms available to authenticate users that
		/// want to access the method.
		/// </summary>
		/// <param name="ResourceMetaDataUri">Resource Meta-data URI.</param>
		public void UpdateAuthenticationMechanisms(string? ResourceMetaDataUri)
		{
			// Privileges are not made part of the authentication schemes: A user that lacks a privilege must be told access is
			// denied (403), not to log in again (401). They are checked by IJsonRpcCall.CheckAuthentication.
			// Reference: https://modelcontextprotocol.io/specification/2025-11-25/basic/authorization#error-handling

			if (this.RequiresAuthentication)
				this.AuthenticationMechanisms = JsonRpcWebService.GetAuthenticationSchemes(ResourceMetaDataUri);
		}
	}
}
