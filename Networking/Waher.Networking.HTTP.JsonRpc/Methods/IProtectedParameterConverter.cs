using System.Diagnostics.CodeAnalysis;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Interface for parameters that convert and validate received values themselves.
	/// Values of other parameters are converted to the type of the parameter.
	/// </summary>
	public interface IProtectedParameterConverter : IProtectedParameterInfo
	{
		/// <summary>
		/// Tries to convert a value received in a call, to a value the method accepts.
		/// </summary>
		/// <param name="Value">Value received.</param>
		/// <param name="Converted">Converted value, if the received value is valid.</param>
		/// <param name="Reason">Reason why the received value is not valid.</param>
		/// <returns>If the received value is valid.</returns>
		bool TryConvert(object? Value, out object? Converted,
			[NotNullWhen(false)] out string? Reason);
	}
}