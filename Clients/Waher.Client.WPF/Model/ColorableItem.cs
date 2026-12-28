using System;
using System.Windows.Media;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Abstract base class for selectable colorable item.
	/// </summary>
	public abstract class ColorableItem : SelectableItem
	{
		/// <summary>
		/// Background color of errors. Yellow text needs this red or a darker one, but darker ones look like exceptions.
		/// </summary>
		public static readonly Color ErrorBackgroundColor = Color.FromRgb(228, 0, 0);

		private Color foregroundColor;
		private Color backgroundColor;

		/// <summary>
		/// Abstract base class for selectable colorable item.
		/// </summary>
		/// <param name="ForegroundColor">Foreground Color</param>
		/// <param name="BackgroundColor">Background Color</param>
		public ColorableItem(Color ForegroundColor, Color BackgroundColor)
		{
			this.foregroundColor = ForegroundColor;
			this.backgroundColor = BackgroundColor;
		}

		/// <summary>
		/// Foreground color
		/// </summary>
		public Color ForegroundColor
		{
			get => this.foregroundColor;
			set => this.foregroundColor = value;
		}

		/// <summary>
		/// Foreground color, as a string
		/// </summary>
		public string ForegroundColorString
		{
			get { return this.foregroundColor.ToString(); }
		}

		/// <summary>
		/// Background color
		/// </summary>
		public Color BackgroundColor
		{
			get => this.backgroundColor;
			set => this.backgroundColor = value;
		}

		/// <summary>
		/// Background color, as a string
		/// </summary>
		public string BackgroundColorString 
		{
			get { return this.backgroundColor.ToString(); } 
		}

	}
}
