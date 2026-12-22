using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Gives access to text in the clipboard. Nodes check if the clipboard contains something that can be pasted each time buttons and
	/// menu items are updated, i.e. each time the user clicks or presses a key. The clipboard is therefore only read if its contents
	/// have changed.
	/// </summary>
	internal static class ClipboardText
	{
		private static uint sequenceNumber = 0;
		private static string text = null;

		[DllImport("user32.dll")]
		private static extern uint GetClipboardSequenceNumber();

		/// <summary>
		/// Text in the clipboard, or null if the clipboard does not contain text, or is not available. The same string instance is
		/// returned until the contents of the clipboard changes. Only available on the GUI thread.
		/// </summary>
		public static string Text
		{
			get
			{
				uint Number = GetClipboardSequenceNumber();

				if (Number == 0 || Number != sequenceNumber)
				{
					try
					{
						text = Clipboard.ContainsText() ? Clipboard.GetText() : null;
						sequenceNumber = Number;
					}
					catch (Exception)
					{
						text = null;    // The clipboard is being used by another application. Try again next time.
						sequenceNumber = 0;
					}
				}

				return text;
			}
		}
	}
}
