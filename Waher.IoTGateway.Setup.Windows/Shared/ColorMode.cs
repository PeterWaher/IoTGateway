using Microsoft.Win32;
using System;
using System.Windows;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Selects the colors of the window: Dark mode or light mode. The colors are defined in <c>Colors.xaml</c>, and in <c>App.xaml</c> in the
	/// project of each installer.
	/// </summary>
	internal static class ColorMode
	{
		private const string personalizationKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

		private static ResourceDictionary? selected = null;

		/// <summary>
		/// If the window is shown in dark mode.
		/// </summary>
		public static bool IsDark { get; private set; }

		/// <summary>
		/// If the user has selected dark mode for applications in the settings of Windows.
		/// </summary>
		public static bool IsWindowsDark
		{
			get
			{
				try
				{
					return Registry.GetValue(personalizationKey, "AppsUseLightTheme", null) is int UseLight && UseLight == 0;
				}
				catch (Exception)
				{
					return false;
				}
			}
		}

		/// <summary>
		/// Selects the colors to use. A visible window changes immediately.
		/// </summary>
		/// <param name="Dark">If dark mode is to be used (true), or light mode (false).</param>
		public static void Select(bool Dark)
		{
			ResourceDictionary Resources = Application.Current.Resources;
			ResourceDictionary Shared = new() { Source = new Uri("pack://application:,,,/Shared/Colors.xaml") };
			ResourceDictionary Colors = new();
			string Mode = Dark ? "Dark" : "Light";

			Colors.MergedDictionaries.Add((ResourceDictionary)Shared[Mode]);
			Colors.MergedDictionaries.Add((ResourceDictionary)Resources[Mode]);	// The colors of the product have precedence.

			Resources.MergedDictionaries.Add(Colors);

			if (selected is not null)
				Resources.MergedDictionaries.Remove(selected);

			selected = Colors;
			IsDark = Dark;
		}
	}
}
