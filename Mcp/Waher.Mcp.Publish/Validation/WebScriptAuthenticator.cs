using Waher.Script.Model;

namespace Waher.Mcp.Publish.Validation
{
	/// <summary>
	/// Web script authenticator
	/// </summary>
	public class WebScriptAuthenticator : ScriptAuthenticator
	{
		private bool authentication = false;
		private bool authorization = false;

		/// <summary>
		/// Web script authenticator
		/// </summary>
		public WebScriptAuthenticator()
		{
		}

		/// <summary>
		/// If authentication is available.
		/// </summary>
		public bool Authentication
		{
			get => this.authentication;
			protected set => this.authentication = value;
		}

		/// <summary>
		/// If authorization is available.
		/// </summary>
		public bool Authorization
		{
			get => this.authorization;
			protected set => this.authorization = value;
		}

		/// <summary>
		/// Processes a script node.
		/// </summary>
		/// <param name="Node">Script node.</param>
		/// <param name="NewNode">If the node should be replaced by a new node.</param>
		/// <param name="State">State object.</param>
		/// <returns>If processing should continue.</returns>
		public override bool Process(ScriptNode Node, out ScriptNode? NewNode, object State)
		{
			if (Node is Function F)
			{
				if (F.FunctionName.StartsWith("Authenticate", System.StringComparison.OrdinalIgnoreCase))
					this.authentication = true;
				else if (F.FunctionName.StartsWith("Authorize", System.StringComparison.OrdinalIgnoreCase))
					this.authorization = true;
			}

			NewNode = null;
			return true;
		}

		/// <summary>
		/// If script is valid
		/// </summary>
		public override bool Valid => this.authentication && this.authorization;

		/// <summary>
		/// Any error message
		/// </summary>
		public override string? Message
		{
			get
			{
				if (!this.authentication)
					return "Authentication of user is lacking.";
				else if (!this.authorization)
					return "User privilege authorization of action is lacking.";
				else
					return null;
			}
		}

	}
}
