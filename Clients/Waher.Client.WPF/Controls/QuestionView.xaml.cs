using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Waher.Client.WPF.Model;
using Waher.Client.WPF.Controls.Questions;
using Waher.Networking.XMPP.Provisioning;

namespace Waher.Client.WPF.Controls
{
	/// <summary>
	/// Interaction logic for QuestionView.xaml
	/// </summary>
	public partial class QuestionView : UserControl, ITabView
	{
		private readonly ProvisioningClient provisioningClient;
		private readonly XmppAccountNode owner;

		public QuestionView(XmppAccountNode Owner, ProvisioningClient ProvisioningClient)
		{
			this.owner = Owner;
			this.provisioningClient = ProvisioningClient;

			InitializeComponent();
		}

		public void Dispose()
		{
			foreach (Question Q in this.QuestionListView.Items)
				Q.Dispose();
		}

		public XmppAccountNode Owner=> this.owner;

		public string ProvisioningJid
		{
			get { return this.provisioningClient.ProvisioningServerAddress; }
		}

		public void NewQuestion(Question Question)
		{
			// Questions received while the tab is being created may already have been loaded from the database.

			foreach (Question Listed in this.QuestionListView.Items)
			{
				if (Listed.ObjectId == Question.ObjectId)
					return;
			}

			this.QuestionListView.Items.Add(Question);
		}

		/// <summary>
		/// Removes a question that has been answered, together with other questions resolved by the same answer. The tab is
		/// closed if there are no more questions to answer.
		/// </summary>
		/// <param name="Answered">Question that has been answered.</param>
		/// <returns>Questions removed, including the question that has been answered.</returns>
		internal Question[] QuestionAnswered(Question Answered)
		{
			List<Question> Removed = [Answered];
			int i = this.QuestionListView.SelectedIndex;
			int c;

			foreach (Question Question in this.QuestionListView.Items)
			{
				if (Question != Answered && Answered.Resolves(Question))
					Removed.Add(Question);
			}

			foreach (Question Question in Removed)
			{
				this.QuestionListView.Items.Remove(Question);
				Question.Dispose();
			}

			c = this.QuestionListView.Items.Count;
			if (c == 0)
			{
				if (this.Parent is TabItem TabItem)
					MainWindow.CloseTabItem(TabItem);
			}
			else if (this.QuestionListView.SelectedIndex < 0)
				this.QuestionListView.SelectedIndex = Math.Min(i, c - 1);

			return [.. Removed];
		}

		public void NewButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO
		}

		public void OpenButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO
		}

		public void SaveAsButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO
		}

		public void SaveButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO
		}

		private void QuestionListView_SelectionChanged(object Sender, SelectionChangedEventArgs e)
		{
			this.Details.Children.Clear();

			if (this.QuestionListView.SelectedItem is Question Question)
				Question.PopulateDetailsDialog(this, this.provisioningClient);
		}
	}
}
