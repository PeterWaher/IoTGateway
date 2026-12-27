using System;
using System.ComponentModel;
using System.IO;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Status of an installation.
	/// </summary>
	public enum InstallationStatus
	{
		/// <summary>
		/// Can be updated, repaired and uninstalled.
		/// </summary>
		Installed,

		/// <summary>
		/// Has been installed using another tool.
		/// </summary>
		OtherTool,

		/// <summary>
		/// Has been uninstalled.
		/// </summary>
		Removed
	}

	/// <summary>
	/// An installation on the computer.
	/// </summary>
	public class Installation : INotifyPropertyChanged
	{
		private const string dataFolderName = "IoT Gateway";

		private InstallationStatus status;
		private int? portNumber = null;

		/// <summary>
		/// An installation on the computer.
		/// </summary>
		/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
		/// <param name="Status">Status of the installation.</param>
		public Installation(string InstanceName, InstallationStatus Status)
		{
			this.InstanceName = InstanceName;
			this.status = Status;
		}

		/// <summary>
		/// Name of the instance. Empty for the default instance.
		/// </summary>
		public string InstanceName { get; }

		/// <summary>
		/// Displayable name of the instance.
		/// </summary>
		public string DisplayName => string.IsNullOrEmpty(this.InstanceName) ? "Default installation" : this.InstanceName;

		/// <summary>
		/// Status of the installation.
		/// </summary>
		public InstallationStatus Status
		{
			get => this.status;
			set
			{
				this.status = value;
				this.RaisePropertyChanged(nameof(this.Status));
				this.RaisePropertyChanged(nameof(this.Description));
				this.RaisePropertyChanged(nameof(this.HasAddress));
			}
		}

		/// <summary>
		/// Port number used by the instance, if known.
		/// </summary>
		public int? PortNumber
		{
			get => this.portNumber;
			set
			{
				this.portNumber = value;
				this.RaisePropertyChanged(nameof(this.PortNumber));
				this.RaisePropertyChanged(nameof(this.Description));
				this.RaisePropertyChanged(nameof(this.HasAddress));
				this.RaisePropertyChanged(nameof(this.MainPage));
				this.RaisePropertyChanged(nameof(this.BackupPage));
			}
		}

		/// <summary>
		/// Describes the installation.
		/// </summary>
		public string Description
		{
			get
			{
				return this.status switch
				{
					InstallationStatus.OtherTool => "Managed by another installation tool.",
					InstallationStatus.Removed => "Has been removed.",
					_ => this.portNumber.HasValue ? "Port " + this.portNumber.Value.ToString() : "Installed on this computer"
				};
			}
		}

		/// <summary>
		/// If the pages of the instance can be opened.
		/// </summary>
		public bool HasAddress => this.status == InstallationStatus.Installed && this.portNumber.HasValue;

		/// <summary>
		/// URL to the main page of the instance.
		/// </summary>
		public string MainPage => GetMainPage(this.portNumber ?? 80);

		/// <summary>
		/// URL to the backup page of the instance.
		/// </summary>
		public string BackupPage => this.MainPage + "Settings/Backup.md";

		/// <summary>
		/// Gets the URL to the main page of an instance.
		/// </summary>
		/// <param name="PortNumber">Port number used by the instance.</param>
		/// <returns>URL</returns>
		public static string GetMainPage(int PortNumber)
		{
			return "http://localhost:" + PortNumber.ToString() + "/";
		}

		/// <summary>
		/// Gets the program data folder of an instance.
		/// </summary>
		/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
		/// <returns>Full path of folder.</returns>
		public static string GetProgramDataFolder(string InstanceName)
		{
			string AppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

			return Path.Combine(AppData, string.IsNullOrEmpty(InstanceName) ? dataFolderName : dataFolderName + " " + InstanceName);
		}

		/// <summary>
		/// Gets the installation folder of an instance.
		/// </summary>
		/// <param name="ProductName">Name of the product.</param>
		/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
		/// <returns>Full path of folder.</returns>
		public static string GetInstallationFolder(string ProductName, string InstanceName)
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), ProductName + InstanceName);
		}

		/// <summary>
		/// Finds the installations on the computer.
		/// </summary>
		/// <param name="ProductName">Name of the product.</param>
		/// <returns>Installations found.</returns>
		public static Installation[] Find(string ProductName)
		{
			string AppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
			string[] Folders = Directory.GetDirectories(AppData, dataFolderName + "*");
			Installation[] Result = new Installation[Folders.Length];

			for (int i = 0; i < Folders.Length; i++)
			{
				string InstanceName = Path.GetFileName(Folders[i]).Substring(dataFolderName.Length).TrimStart();
				bool Exists = Directory.Exists(GetInstallationFolder(ProductName, InstanceName));

				Result[i] = new Installation(InstanceName, Exists ? InstallationStatus.Installed : InstallationStatus.OtherTool);
			}

			return Result;
		}

		/// <summary>
		/// <see cref="INotifyPropertyChanged.PropertyChanged"/>
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;

		private void RaisePropertyChanged(string PropertyName)
		{
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
		}
	}
}
