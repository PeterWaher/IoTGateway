using System.ComponentModel;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// State of a step in the installation.
	/// </summary>
	public enum ProgressStepState
	{
		/// <summary>
		/// Being executed.
		/// </summary>
		Running,

		/// <summary>
		/// Completed.
		/// </summary>
		Completed,

		/// <summary>
		/// Failed.
		/// </summary>
		Failed
	}

	/// <summary>
	/// A step in the installation.
	/// </summary>
	/// <param name="Description">Describes the step.</param>
	public class ProgressStep(string Description) : INotifyPropertyChanged
	{
		private string description = Description.TrimEnd('.');
		private ProgressStepState state = ProgressStepState.Running;

		/// <summary>
		/// Describes the step.
		/// </summary>
		public string Description => this.state == ProgressStepState.Running ? this.description + "..." : this.description;

		/// <summary>
		/// State of the step.
		/// </summary>
		public ProgressStepState State => this.state;

		/// <summary>
		/// Called when the step has ended.
		/// </summary>
		/// <param name="State">Result</param>
		/// <param name="Description">Describes the result. If null, the description of the step is kept.</param>
		public void End(ProgressStepState State, string? Description)
		{
			if (!string.IsNullOrEmpty(Description))
				this.description = Description!.TrimEnd('.');

			this.state = State;

			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.State)));
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Description)));
		}

		/// <summary>
		/// <see cref="INotifyPropertyChanged.PropertyChanged"/>
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;
	}
}
