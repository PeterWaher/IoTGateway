using System.Threading.Tasks;
using System.Windows.Controls;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Interface for dialogs shown on top of the contents of the window.
	/// </summary>
	public interface IDialog
	{
		/// <summary>
		/// Result of the dialog. True if the user accepted it, false if the user cancelled it.
		/// </summary>
		Task<bool> Result { get; }

		/// <summary>
		/// Control that receives the keyboard focus, when the dialog is shown.
		/// </summary>
		Control InitialFocus { get; }
	}
}
