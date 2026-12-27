using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Access to functions in Windows that are not available through .NET.
	/// </summary>
	internal static class WindowsShell
	{
		private const int WM_SETTINGCHANGE = 0x1A;
		private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
		private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
		private const int DWMWA_BORDER_COLOR = 34;
		private const int DWMWCP_ROUND = 2;
		private const int SM_CXSIZEFRAME = 32;
		private const int SM_CXPADDEDBORDER = 92;
		private const int IDI_SHIELD = 32518;

		[DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(IntPtr Window, int Attribute, ref int Value, int Size);

		[DllImport("user32.dll")]
		private static extern int GetSystemMetrics(int Index);

		[DllImport("comctl32.dll")]
		private static extern int LoadIconWithScaleDown(IntPtr Module, IntPtr Name, int Width, int Height, out IntPtr Icon);

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DestroyIcon(IntPtr Icon);

		/// <summary>
		/// If the installer has administrator privileges.
		/// </summary>
		public static bool IsUserAdministrator
		{
			get
			{
				try
				{
					using WindowsIdentity CurrentUser = WindowsIdentity.GetCurrent();
					return new WindowsPrincipal(CurrentUser).IsInRole(WindowsBuiltInRole.Administrator);
				}
				catch (Exception)
				{
					return false;
				}
			}
		}

		/// <summary>
		/// Adapts the frame Windows draws around a window to its contents. Windows 11 also draws a border around it, and rounds the corners.
		/// </summary>
		/// <param name="Window">Window</param>
		/// <param name="Dark">If the window is shown in dark mode.</param>
		/// <param name="BorderColor">Color of border.</param>
		/// <returns>If Windows draws a border around the window.</returns>
		public static bool SetWindowFrame(Window Window, bool Dark, Color BorderColor)
		{
			IntPtr Handle = new WindowInteropHelper(Window).Handle;

			SetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, Dark ? 1 : 0);
			SetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, DWMWCP_ROUND);

			return SetWindowAttribute(Handle, DWMWA_BORDER_COLOR, BorderColor.R | (BorderColor.G << 8) | (BorderColor.B << 16));
		}

		private static bool SetWindowAttribute(IntPtr Handle, int Attribute, int Value)
		{
			return DwmSetWindowAttribute(Handle, Attribute, ref Value, sizeof(int)) == 0;	// Unknown attributes are ignored.
		}

		/// <summary>
		/// Checks if a message from Windows means that the user has changed the colors of Windows.
		/// </summary>
		/// <param name="Message">Message</param>
		/// <param name="Parameter">Second parameter of the message.</param>
		/// <returns>If the colors have been changed.</returns>
		public static bool IsColorChange(int Message, IntPtr Parameter)
		{
			return Message == WM_SETTINGCHANGE && Marshal.PtrToStringUni(Parameter) == "ImmersiveColorSet";
		}

		/// <summary>
		/// Gets the part of a maximized window that ends up outside of the screen, on each side.
		/// </summary>
		/// <param name="Window">Window</param>
		/// <returns>Margin necessary to keep the contents of the window on the screen.</returns>
		public static Thickness GetMaximizedMargin(Window Window)
		{
			DpiScale Dpi = VisualTreeHelper.GetDpi(Window);
			int NrPixels = GetSystemMetrics(SM_CXSIZEFRAME) + GetSystemMetrics(SM_CXPADDEDBORDER);

			return new Thickness(NrPixels / Dpi.DpiScaleX);
		}

		/// <summary>
		/// Loads the shield Windows uses to show that an operation requires the permission of the user.
		/// </summary>
		/// <returns>Icon, or null if not available.</returns>
		public static ImageSource? LoadShield()
		{
			IntPtr Icon = IntPtr.Zero;

			try
			{
				if (LoadIconWithScaleDown(IntPtr.Zero, new IntPtr(IDI_SHIELD), 48, 48, out Icon) != 0)
					return null;

				BitmapSource Result = Imaging.CreateBitmapSourceFromHIcon(Icon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				Result.Freeze();

				return Result;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				if (Icon != IntPtr.Zero)
					DestroyIcon(Icon);
			}
		}
	}
}
