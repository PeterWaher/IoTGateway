using System.Windows.Media;
using System.Xml;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Placeholder for child nodes that are being loaded, or that could not be loaded.
	/// </summary>
	/// <param name="Parent">Parent node.</param>
	/// <param name="ErrorMessage">Error message, if the child nodes could not be loaded, or null if they are being loaded.</param>
	public class Loading(TreeNode Parent, string ErrorMessage)
		: TreeNode(Parent)
	{
		private readonly string errorMessage = ErrorMessage;

		/// <summary>
		/// Placeholder for child nodes that are being loaded.
		/// </summary>
		/// <param name="Parent">Parent node.</param>
		public Loading(TreeNode Parent)
			: this(Parent, null)
		{
		}

		/// <summary>
		/// Error message, if the child nodes could not be loaded, or null if they are being loaded.
		/// </summary>
		public string ErrorMessage => this.errorMessage;

		public override string Key => string.Empty;
		public override string TypeName => string.Empty;
		public override bool CanAddChildren => false;
		public override bool CanEdit => false;
		public override bool CanDelete => false;
		public override bool CanRecycle => false;
		public override ImageSource ImageResource => XmppAccountNode.hourglass;

		public override string ToolTip
		{
			get
			{
				if (this.errorMessage is null)
					return "Items are being loaded.";
				else
					return "Items could not be loaded. Collapse and expand the parent node to try again.";
			}
		}

		public override string Header
		{
			get
			{
				// A failed attempt is not repeated here, since the header is read every time the tree is refreshed.

				if (this.errorMessage is not null)
					return "Unable to load items: " + this.errorMessage;

				this.LoadSiblings();
				return "Loading...";
			}
		}

		public override void Write(XmlWriter Output)
		{
			// Don't output.
		}
	}
}
