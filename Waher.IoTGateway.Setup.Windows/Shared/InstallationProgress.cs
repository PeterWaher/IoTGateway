using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Events.Files;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Keeps track of the progress of an installation, using the events that are logged.
	/// </summary>
	public class InstallationProgress : EventSink
	{
		private readonly ConcurrentQueue<ProgressStep> steps = new();
		private readonly Action<Event>? eventCallback;
		private ProgressStep? currentStep = null;
		private bool errorsInStep = false;
		private int nrFilesCopied = 0;
		private int nrFilesSkipped = 0;
		private int nrFilesDeleted = 0;
		private int nrEvents = 0;
		private long logFileSize = 0;

		/// <summary>
		/// Keeps track of the progress of an installation, using the events that are logged.
		/// </summary>
		/// <param name="EventCallback">Optional method to call, when an event is logged.</param>
		public InstallationProgress(Action<Event>? EventCallback)
			: base("Installation progress event sink")
		{
			this.eventCallback = EventCallback;
		}

		/// <summary>
		/// Number of files copied.
		/// </summary>
		public int NrFilesCopied => this.nrFilesCopied;

		/// <summary>
		/// Number of files that did not need to be copied.
		/// </summary>
		public int NrFilesSkipped => this.nrFilesSkipped;

		/// <summary>
		/// Number of files deleted.
		/// </summary>
		public int NrFilesDeleted => this.nrFilesDeleted;

		/// <summary>
		/// Gets the next step in the installation, that has not been shown yet.
		/// </summary>
		/// <param name="Step">Step</param>
		/// <returns>If there was a step.</returns>
		public bool TryGetNextStep([MaybeNullWhen(false)] out ProgressStep Step) => this.steps.TryDequeue(out Step);

		/// <summary>
		/// Called when the operation starts.
		/// </summary>
		public void Start()
		{
			this.StartStep("Preparing");
		}

		/// <summary>
		/// Processes an event logged by the installer itself.
		/// </summary>
		/// <param name="Event">Event that has been logged.</param>
		public override Task Queue(Event Event)
		{
			this.Process(Event);
			return Task.CompletedTask;
		}

		/// <summary>
		/// Processes the log file of a process with administrator privileges, that performs the installation. The process has no
		/// connection to the window, apart from the log file. Events that have been added to it since last time are logged.
		/// </summary>
		/// <param name="FileName">Log file of the process.</param>
		/// <param name="TempFileName">Temporary file, to where the log file can be copied.</param>
		/// <returns>If the file could be processed. If not, it needs to be processed again.</returns>
		public bool ProcessLogFile(string FileName, string TempFileName)
		{
			try
			{
				FileInfo LogFile = new(FileName);
				if (!LogFile.Exists || LogFile.Length == this.logFileSize)
					return true;

				File.Copy(FileName, TempFileName, true);

				string Xml = File.ReadAllText(TempFileName);
				if (!Xml.EndsWith("</EventOutput>", StringComparison.Ordinal))
					Xml += "</EventOutput>";

				XmlDocument Doc = XML.ParseXml(Xml);

				if (EventExtensions.TryParse(Doc, out Event[] Events))
				{
					while (this.nrEvents < Events.Length)
					{
						Event Event = Events[this.nrEvents++];

						Log.Event(Event);
						this.Process(Event);
					}

					this.logFileSize = new FileInfo(TempFileName).Length;

					return true;
				}
			}
			catch (Exception)
			{
				// The process was writing to the file. It is read again shortly.
			}

			return false;
		}

		private void Process(Event Event)
		{
			switch (Event.EventId)
			{
				case "FileCopy":
				case "FileSkip":
					if (this.nrFilesCopied == 0 && this.nrFilesSkipped == 0)
						this.StartStep("Copying files");

					if (Event.EventId == "FileCopy")
						this.nrFilesCopied++;
					else
						this.nrFilesSkipped++;
					break;

				case "FileDelete":
					this.nrFilesDeleted++;
					break;

				case "InstallationStatus":
					// Informational events describe a new step. Other events describe the result of the current step.

					if (Event.Type <= EventType.Informational)
						this.StartStep(Event.Message);
					else
						this.EndStep(IsError(Event) ? ProgressStepState.Failed : ProgressStepState.Completed, Event.Message);
					break;

				default:
					this.errorsInStep |= IsError(Event);
					break;
			}

			try
			{
				this.eventCallback?.Invoke(Event);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static bool IsError(Event Event)
		{
			return Event.Type >= EventType.Error;
		}

		private void StartStep(string Description)
		{
			this.EndStep(this.errorsInStep ? ProgressStepState.Failed : ProgressStepState.Completed, null);

			this.currentStep = new ProgressStep(Description);
			this.steps.Enqueue(this.currentStep);
		}

		private void EndStep(ProgressStepState State, string? Description)
		{
			this.currentStep?.End(State, Description);
			this.currentStep = null;
			this.errorsInStep = false;
		}
	}
}
