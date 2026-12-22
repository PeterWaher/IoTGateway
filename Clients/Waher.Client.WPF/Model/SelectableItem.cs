using System;
using System.ComponentModel;
using Waher.Events;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Abstract base class for selectable items.
	/// </summary>
	public abstract class SelectableItem : INotifyPropertyChanged
	{
		private bool selected = false;

		/// <summary>
		/// Abstract base class for selectable items.
		/// </summary>
		public SelectableItem()
		{
		}

		protected void Raise(EventHandler<SelectableItemEventArgs> h)
		{
			if (h is not null)
			{
				try
				{
					h(this, new SelectableItemEventArgs(this));
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
					MainWindow.ErrorBox(ex.Message);
				}
			}
		}

		/// <summary>
		/// Event raised when the value of a property shown in the GUI has changed.
		/// </summary>
		public event PropertyChangedEventHandler PropertyChanged = null;

		/// <summary>
		/// Raises the <see cref="PropertyChanged"/> event, so parts of the GUI showing the properties are updated. Has to be
		/// called from the GUI thread.
		/// </summary>
		/// <param name="PropertyNames">Names of properties that may have changed.</param>
		protected void RaisePropertyChanged(params string[] PropertyNames)
		{
			PropertyChangedEventHandler h = this.PropertyChanged;
			if (h is null)
				return;     // Not shown in the GUI.

			foreach (string PropertyName in PropertyNames)
				h(this, new PropertyChangedEventArgs(PropertyName));
		}

		/// <summary>
		/// If the node is selected.
		/// </summary>
		public bool IsSelected
		{
			get => this.selected;
			set
			{
				if (this.selected != value)
				{
					this.selected = value;
					this.RaisePropertyChanged(nameof(this.IsSelected));

					if (this.selected)
						this.OnSelected();
					else
						this.OnDeselected();
				}
			}
		}

		/// <summary>
		/// Event raised when the node has been selected.
		/// </summary>
		public event EventHandler<SelectableItemEventArgs> Selected = null;

		/// <summary>
		/// Event raised when the node has been deselected.
		/// </summary>
		public event EventHandler<SelectableItemEventArgs> Deselected = null;

		/// <summary>
		/// Raises the <see cref="Selected"/> event.
		/// </summary>
		protected virtual void OnSelected()
		{
			this.Raise(this.Selected);
		}

		/// <summary>
		/// Raises the <see cref="Deselected"/> event.
		/// </summary>
		protected virtual void OnDeselected()
		{
			this.Raise(this.Deselected);
		}

	}
}
