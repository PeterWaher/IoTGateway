using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.Provisioning;
using Waher.Persistence;
using Waher.Persistence.Attributes;

namespace Waher.Client.WPF.Controls.Questions
{
	[CollectionName("ProvisioningQuestions")]
	[TypeName(TypeNameSerialization.LocalName)]
	[Index("Key")]
	[Index("OwnerJID", "ProvisioningJID", "Created")]
	public abstract class Question : IDisposable
	{
		private Guid objectId = Guid.Empty;
		private DateTime created = DateTime.MinValue;
		private string key = string.Empty;
		private string jid = string.Empty;
		private string remoteJid = string.Empty;
		private string ownerJid = string.Empty;
		private string provisioningJid = string.Empty;
		private string sender = string.Empty;

		public Question()
		{
		}

		public virtual void Dispose()
		{
		}

		[ObjectId]
		public Guid ObjectId
		{
			get => this.objectId;
			set => this.objectId = value;
		}

		[DefaultValueDateTimeMinValue]
		public DateTime Created
		{
			get => this.created;
			set => this.created = value;
		}

		[DefaultValueStringEmpty]
		public string Key
		{
			get => this.key;
			set => this.key = value;
		}

		[DefaultValueStringEmpty]
		public string JID
		{
			get => this.jid;
			set => this.jid = value;
		}

		[DefaultValueStringEmpty]
		public string RemoteJID
		{
			get => this.remoteJid;
			set => this.remoteJid = value;
		}

		[DefaultValueStringEmpty]
		public string OwnerJID
		{
			get => this.ownerJid;
			set => this.ownerJid = value;
		}

		[DefaultValueStringEmpty]
		public string ProvisioningJID
		{
			get => this.provisioningJid;
			set => this.provisioningJid = value;
		}

		[DefaultValueStringEmpty]
		public string Sender
		{
			get => this.sender;
			set => this.sender = value;
		}

		[IgnoreMember]
		public string Date
		{
			get { return this.created.ToShortDateString(); }
		}

		[IgnoreMember]
		public string Time
		{
			get { return this.created.ToLongTimeString(); }
		}

		[IgnoreMember]
		public abstract string QuestionString
		{
			get;
		}

		public abstract void PopulateDetailsDialog(QuestionView QuestionView, ProvisioningClient ProvisioningClient);

		/// <summary>
		/// If the answer given to this question also resolves another question.
		/// </summary>
		/// <param name="Question">Question that has not been answered.</param>
		/// <returns>If the question is resolved by the answer given to this question.</returns>
		public abstract bool Resolves(Question Question);

		protected void AddJidName(string JID, ProvisioningClient ProvisioningClient, TextBlock TextBlock)
		{
			XmppClient Client = ProvisioningClient.Client;
			RosterItem Item = Client[JID];

			if (Item is not null && !string.IsNullOrEmpty(Item.Name))
			{
				TextBlock.Inlines.Add(new Run()
				{
					FontWeight = FontWeights.Bold,
					Text = Item.Name
				});
				TextBlock.Inlines.Add(" (");
				TextBlock.Inlines.Add(JID);
				TextBlock.Inlines.Add(")");
			}
			else
			{
				TextBlock.Inlines.Add(new Run()
				{
					FontWeight = FontWeights.Bold,
					Text = JID
				});
			}
		}

		protected void AddKeyValue(StackPanel Details, string Key, string Value)
		{
			TextBlock TextBlock;

			Details.Children.Add(TextBlock = new TextBlock()
			{
				TextWrapping = TextWrapping.Wrap,
				Margin = new Thickness(0, 6, 0, 6)
			});

			TextBlock.Inlines.Add(Key + ": ");
			TextBlock.Inlines.Add(new Run()
			{
				FontWeight = FontWeights.Bold,
				Text = Value
			});
		}

		public async Task Processed(QuestionView QuestionView)
		{
			Question[] Questions = await QuestionView.Dispatcher.InvokeAsync(() => QuestionView.QuestionAnswered(this));

			foreach (Question Question in Questions)
				await Database.Delete(Question);
		}
	}
}
