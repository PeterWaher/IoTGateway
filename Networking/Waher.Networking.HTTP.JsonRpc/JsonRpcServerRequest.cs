using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Script;
using Waher.Script.Model;

namespace Waher.Networking.HTTP.JsonRpc
{
	/// <summary>
	/// Server-side information about a JSON-RPC request.
	/// </summary>
	public class JsonRpcServerRequest : IDisposable
	{
		/// <summary>
		/// Batch of requests made in a single request.
		/// </summary>
		public JsonRpcServerRequest?[]? BatchRequests { get; set; } = null;

		/// <summary>
		/// Encoded Response object.
		/// </summary>
		public Dictionary<string, object?>? ResponseObject { get; set; } = null;

		/// <summary>
		/// Response array
		/// </summary>
		public Dictionary<string, object?>[]? ResponseArray { get; set; } = null;

		/// <summary>
		/// Response
		/// </summary>
		public object? Response { get; set; } = null;

		/// <summary>
		/// Parameters in request, as a dictionary.
		/// </summary>
		public Dictionary<string, object?>? ParametersObj { get; set; } = null;

		/// <summary>
		/// Method information.
		/// </summary>
		public JsonRpcMethodInfo? MethodInfo { get; set; } = null;

		/// <summary>
		/// Parameters in request, as an array.
		/// </summary>
		public Array? ParametersArray { get; set; } = null;

		/// <summary>
		/// JSON-RPC version
		/// </summary>
		public string JsonVersion { get; set; } = string.Empty;

		/// <summary>
		/// Request identifier
		/// </summary>
		public object? Id { get; set; } = null;

		/// <summary>
		/// Error code
		/// </summary>
		public int? ErrorCode { get; set; } = null;

		/// <summary>
		/// HTTP status code to return. Default is 204 (No Content).
		/// </summary>
		public int StatusCode { get; set; } = 204;

		/// <summary>
		/// HTTP status message to return. Default is "No Content".
		/// </summary>
		public string StatusMessage { get; set; } = "No Content";

		/// <summary>
		/// Error message
		/// </summary>
		public string? ErrorMessage { get; set; } = null;

		/// <summary>
		/// Result object.
		/// </summary>
		public object? Result { get; set; } = null;

		/// <summary>
		/// If the request object contains a result.
		/// </summary>
		public bool IsResult { get; set; } = false;

		/// <summary>
		/// If the request object contains an error.
		/// </summary>
		public bool IsError { get; set; } = false;

		/// <summary>
		/// Sets an error response to the request.
		/// </summary>
		/// <param name="ErrorCode">Error code</param>
		/// <param name="ErrorMessage">Error message</param>
		/// <param name="StatusCode">HTTP status code</param>
		/// <param name="StatusMessage">HTTP status message</param>
		public void SetError(int ErrorCode, string ErrorMessage, int StatusCode,
			string StatusMessage)
		{
			this.ErrorCode = ErrorCode;
			this.ErrorMessage = ErrorMessage;
			this.StatusCode = StatusCode;
			this.StatusMessage = StatusMessage;
		}

		/// <summary>
		/// Reports that a response from the client has been accepted.
		/// </summary>
		private void SetAccepted()
		{
			this.StatusCode = 202;
			this.StatusMessage = "Accepted";
		}

		/// <summary>
		/// Disposes of the request object, and any associated dispoable response resources.
		/// </summary>
		public void Dispose()
		{
			if (this.Result is IDisposable Disposable)
				Disposable.Dispose();

			if (!(this.BatchRequests is null))
			{
				int i, c = this.BatchRequests.Length;

				for (i = 0; i < c; i++)
					this.BatchRequests[i]?.Dispose();

				this.BatchRequests = null;
			}

			this.Result = null;
		}

		/// <summary>
		/// Prepares a response to the request.
		/// </summary>
		/// <param name="WebService">JSON-RPC web service object reference.</param>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <returns>If a response has been returned</returns>
		public async Task<bool> BuildResponse(JsonRpcWebService WebService,
			IJsonRpcCall Call)
		{
			bool HasSniffer = Call.Server.HasSniffers;

			if (this.IsResult)
			{
				if (this.Id is null)
				{
					this.SetError(-32600, "Missing id attribute.",
						BadRequestException.Code, BadRequestException.StatusMessage);
					return false;
				}

				string RequestId = this.Id.ToString();

				if (WebService.TryGetRequest(RequestId, out IJsonRpcClientRequest? Request) &&
					!Request.IsFinalResult(this.Result))
				{
					this.SetAccepted();
					return false;	// The request remains, and waits for its final result.
				}

				Request = WebService.PopClientRequest(RequestId);
				if (Request is null)
				{
					// Note: 404 Not Found would tell MCP clients that the session has ended.

					this.SetError(-32600, "Id attribute not recognized or obsolete.",
						BadRequestException.Code, BadRequestException.StatusMessage);
					return false;
				}

				await Request.ReportResult(this.Result);
				this.SetAccepted();
				return false;
			}
			else if (this.IsError && !(this.Id is null))
			{
				IJsonRpcClientRequest? Request = WebService.PopClientRequest(this.Id.ToString());
				if (Request is null)
				{
					this.SetError(-32600, "Id attribute not recognized or obsolete.",
						BadRequestException.Code, BadRequestException.StatusMessage);
					return false;
				}

				await Request.ReportError(this.ErrorCode, this.ErrorMessage ?? "Unable to perform request.");
				this.SetAccepted();
				return false;
			}

			if (this.BatchRequests is null)
			{
				this.ResponseObject = new Dictionary<string, object?>();

				if (!string.IsNullOrEmpty(this.JsonVersion))
					this.ResponseObject["jsonrpc"] = this.JsonVersion;

				if (!(this.Id is null))
					this.ResponseObject["id"] = this.Id;

				if (this.MethodInfo is null && !this.ErrorCode.HasValue)
				{
					this.SetError(-32600, "Missing method.",
						BadRequestException.Code, BadRequestException.StatusMessage);
				}

				if (!this.ErrorCode.HasValue)
				{
					try
					{
						int i, c = this.MethodInfo!.NrArguments;
						int NrParametersSet = 0;
						object?[]? Parameters = null;

						if (!(this.ParametersObj is null))
						{
							if (!this.MethodInfo.TryBuildRequest(
								this.Id?.ToString() ?? string.Empty,
								this.ParametersObj, null, out string? Reason,
								out Parameters))
							{
								this.SetError(-32602, Reason,
									BadRequestException.Code, BadRequestException.StatusMessage);
							}
						}
						else if (!(this.ParametersArray is null))
						{
							if (this.ParametersArray.Length != c - this.MethodInfo.NrSpecialArguments)
							{
								this.SetError(-32602, "Invalid number of parameters.",
									BadRequestException.Code, BadRequestException.StatusMessage);
							}
							else
							{
								int Index = 0;

								Parameters = new object?[c];

								for (i = 0; i < c; i++)
								{
									ProtectedMethodArgumentInfo ArgumentInfo = this.MethodInfo.Arguments[i];
									if (ArgumentInfo.IsSpecialArgument)
										continue;

									object? Value = this.ParametersArray.GetValue(Index++);

									if (!ArgumentInfo.TryConvert(Value, Index.ToString(),
										out Parameters[i], out string? Reason))
									{
										this.SetError(-32602, Reason,
											BadRequestException.Code, BadRequestException.StatusMessage);
										break;
									}
								}
							}
						}
						else
						{
							Parameters = new object?[c];

							if (NrParametersSet != c - this.MethodInfo.NrSpecialArguments)
							{
								foreach (ProtectedMethodArgumentInfo Argument in this.MethodInfo.Arguments)
								{
									if (!Argument.IsSpecialArgument &&
										Argument.HasDefaultValue)
									{
										Parameters[Argument.Parameter.Position] = Argument.DefaultValue;
										NrParametersSet++;
									}
								}
							}

							if (NrParametersSet != c - this.MethodInfo.NrSpecialArguments)
							{
								this.SetError(-32600, "Missing required parameters.",
									BadRequestException.Code, BadRequestException.StatusMessage);
							}
						}

						if (!this.ErrorCode.HasValue)
						{
							Parameters ??= new object?[c];

							if (this.MethodInfo.NrSpecialArguments > 0)
								this.MethodInfo.SetSpecialArguments(this.Id, Call, Parameters);

							if (HasSniffer)
							{
								StringBuilder sb = new StringBuilder();
								bool First = true;

								sb.Append(this.MethodInfo.Method.Name);
								sb.Append('(');

								foreach (object? P in Parameters)
								{
									if (First)
										First = false;
									else
										sb.Append(',');

									sb.Append(Expression.ToExpressionString(P));
								}

								sb.Append(')');

								Call.Server.Information(sb.ToString());
							}

							IJsonRpcSession? Session = await WebService.TryGetSession(Call, false);

							await Call.CheckAuthentication(Session,
								this.MethodInfo.RequiresAuthentication,
								this.MethodInfo.AuthenticationMechanisms,
								this.MethodInfo.RequiredPrivileges);

							if (Call.ResponseSent)
								return true;

							this.Result = await this.MethodInfo.Method.Execute(
								WebService, Parameters);

							if (HasSniffer)
							{
								if (this.Result is null)
									Call.Server.Information("Result: null");
								else if (Expression.IsVoid(this.Result.GetType()))
									Call.Server.Information("Result: void");
								else
								{
									Call.Server.Information("Result: " +
										Expression.ToExpressionString(this.Result));
								}
							}

							if (Call.ResponseSent)
								return true;
						}
					}
					catch (Exception ex)
					{
						if (HasSniffer)
							Call.Server.Exception(ex);

						this.SetError(-32603, Log.UnnestException(ex).Message,
							InternalServerErrorException.Code, InternalServerErrorException.StatusMessage);
					}
				}

				if (this.ErrorCode.HasValue)
				{
					this.ResponseObject["error"] = new Dictionary<string, object>()
					{
						{ "code", this.ErrorCode.Value },
						{ "message", this.ErrorMessage ?? string.Empty }
					};
				}
				else if (Expression.IsNullOrVoid(this.Result))
					this.ResponseObject["result"] = new Dictionary<string, object>();
				else
					this.ResponseObject["result"] = this.Result;

				this.Response = this.ResponseObject;

				if (!(this.Id is null) && this.StatusCode == 204)
				{
					this.StatusCode = 200;
					this.StatusMessage = "OK";
				}
			}
			else
			{
				int i, c = this.BatchRequests.Length;
				int j, d = 0;

				for (i = 0; i < c; i++)
				{
					if (!(this.BatchRequests[i]!.Id is null))
						d++;
				}

				this.ResponseArray = new Dictionary<string, object?>[d];

				for (i = j = 0; i < c; i++)
				{
					JsonRpcServerRequest Request = this.BatchRequests[i]!;

					if (await Request.BuildResponse(WebService, Call))
						return true;

					if (!(Request.Id is null))
						this.ResponseArray[j++] = Request.ResponseObject!;
				}

				this.Response = this.ResponseArray;

				if (this.StatusCode == 204)
				{
					this.StatusCode = 200;
					this.StatusMessage = "OK";
				}
			}

			return false;
		}
	}
}
