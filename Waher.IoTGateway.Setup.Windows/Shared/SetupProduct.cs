using System;
using System.Windows;
using Waher.Events;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Delegate for methods that install, update or repair an instance of a product.
	/// </summary>
	/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
	/// <param name="PortNumber">Port number, for new installations. If null, an existing instance is updated or repaired.</param>
	/// <returns>If there were errors.</returns>
	public delegate bool InstallHandler(string InstanceName, int? PortNumber);

	/// <summary>
	/// Delegate for methods that uninstall an instance of a product.
	/// </summary>
	/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
	/// <returns>If there were errors.</returns>
	public delegate bool UninstallHandler(string InstanceName);

	/// <summary>
	/// Describes the product that is being installed. This is what differs between the installers. The look is defined by the brushes
	/// in <c>App.xaml</c>, together with the files <c>Emblem.png</c> and <c>Setup.ico</c>, in the project of each installer.
	/// </summary>
	public class SetupProduct
	{
		/// <summary>
		/// Describes the product that is being installed.
		/// </summary>
		/// <param name="Name">Name of the product. Also the name of the installation folder of the default instance. The names of other
		/// instances are appended to it.</param>
		/// <param name="DisplayName">Displayable name of the product.</param>
		/// <param name="NrFilesExpected">Number of files that are copied during an installation.</param>
		/// <param name="Install">Method that installs, updates or repairs an instance.</param>
		/// <param name="Uninstall">Method that uninstalls an instance.</param>
		/// <param name="GetPort">Method that finds the port number of an instance, given its program data folder.</param>
		public SetupProduct(string Name, string DisplayName, int NrFilesExpected, InstallHandler Install, UninstallHandler Uninstall,
			Func<string, int?> GetPort)
		{
			this.Name = Name;
			this.DisplayName = DisplayName;
			this.NrFilesExpected = NrFilesExpected;
			this.Install = Install;
			this.Uninstall = Uninstall;
			this.GetPort = GetPort;
		}

		/// <summary>
		/// Name of the product. Also the name of the installation folder of the default instance. The names of other instances are
		/// appended to it.
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// Displayable name of the product.
		/// </summary>
		public string DisplayName { get; }

		/// <summary>
		/// Number of files that are copied during an installation.
		/// </summary>
		public int NrFilesExpected { get; }

		/// <summary>
		/// Method that installs, updates or repairs an instance.
		/// </summary>
		public InstallHandler Install { get; }

		/// <summary>
		/// Method that uninstalls an instance.
		/// </summary>
		public UninstallHandler Uninstall { get; }

		/// <summary>
		/// Method that finds the port number of an instance, given its program data folder.
		/// </summary>
		public Func<string, int?> GetPort { get; }

		/// <summary>
		/// Short description, shown below the name of the product.
		/// </summary>
		public string Tagline { get; set; } = string.Empty;

		/// <summary>
		/// Company publishing the product.
		/// </summary>
		public string Publisher { get; set; } = string.Empty;

		/// <summary>
		/// Link to more information about the product.
		/// </summary>
		public string Link { get; set; } = string.Empty;

		/// <summary>
		/// Optional note, shown together with the installations found on the computer.
		/// </summary>
		public string Note { get; set; } = string.Empty;

		/// <summary>
		/// Optional method, called when an event is logged during an installation. It can be used to perform actions with the privileges
		/// of the user, as the installation itself is performed with administrator privileges.
		/// </summary>
		public Action<Event>? InstallationEvent { get; set; }

		/// <summary>
		/// Optional method that creates an introduction to the product. It is shown below the result, when an instance has been installed or
		/// updated.
		/// </summary>
		public Func<UIElement>? Introduction { get; set; }
	}
}
