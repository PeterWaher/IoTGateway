using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;
using Waher.Client.WPF.Controls.SensorData;
using Waher.Client.WPF.Model;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Events;
using Waher.Networking.XMPP.Sensor;
using Waher.Things;
using Waher.Things.SensorData;

namespace Waher.Client.WPF.Controls
{
	/// <summary>
	/// Interaction logic for SensorDataView.xaml
	/// </summary>
	[SupportedOSPlatform("windows")]
	public partial class SensorDataView : UserControl, ITabView
	{
		private SensorDataClientRequest request;
		private readonly TreeNode node;
		private readonly Dictionary<string, bool> nodes = [];
		private readonly Dictionary<string, bool> failed = [];
		private readonly HashSet<object> received = new(ReferenceEqualityComparer.Instance);
		private readonly bool subscription;
		private SensorDataReadoutState state = SensorDataReadoutState.Requested;
		private int nrFields = 0;
		private bool widthsLoaded = false;
		private bool disposed = false;

		public SensorDataView(SensorDataClientRequest Request, TreeNode Node, bool Subscription)
		{
			this.request = Request;
			this.node = Node;
			this.subscription = Subscription;

			this.InitializeComponent();

			if (this.request is not null)
				this.RegisterEvents(this.request);
		}

		private void RegisterEvents(SensorDataClientRequest Request)
		{
			Request.OnErrorsReceived += this.Request_OnErrorsReceived;
			Request.OnFieldsReceived += this.Request_OnFieldsReceived;
			Request.OnStateChanged += this.Request_OnStateChanged;

			// The readout may already have started. What has been received so far is shown after the event handlers have been
			// registered, so nothing is lost. Items reported again by an event are ignored.

			this.Request_OnErrorsReceived(this, Request.Errors);
			this.Request_OnFieldsReceived(this, Request.ReadFields);
			this.Request_OnStateChanged(this, Request.State);
		}

		private void UnregisterEvents(SensorDataClientRequest Request)
		{
			Request.OnErrorsReceived -= this.Request_OnErrorsReceived;
			Request.OnFieldsReceived -= this.Request_OnFieldsReceived;
			Request.OnStateChanged -= this.Request_OnStateChanged;
		}

		/// <summary>
		/// Is called when the view is closed. The GUI does not wait for the network.
		/// </summary>
		public async void Dispose()
		{
			try
			{
				await this.DisposeAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		public async Task DisposeAsync()
		{ 
			SensorDataClientRequest Request = this.request;

			this.disposed = true;

			if (Request is not null)
				this.UnregisterEvents(Request);

			if (this.widthsLoaded && this.SensorDataListView.View is GridView GridView)
			{
				Registry.SetValue(MainWindow.registryKey, "SensorDataTimestampWidth", (int)GridView.Columns[0].Width, RegistryValueKind.DWord);
				Registry.SetValue(MainWindow.registryKey, "SensorDataFieldWidth", (int)GridView.Columns[1].Width, RegistryValueKind.DWord);
				Registry.SetValue(MainWindow.registryKey, "SensorDataValueWidth", (int)GridView.Columns[2].Width, RegistryValueKind.DWord);
				Registry.SetValue(MainWindow.registryKey, "SensorDataUnitWidth", (int)GridView.Columns[3].Width, RegistryValueKind.DWord);
				Registry.SetValue(MainWindow.registryKey, "SensorDataStatusWidth", (int)GridView.Columns[4].Width, RegistryValueKind.DWord);
				Registry.SetValue(MainWindow.registryKey, "SensorDataTypeWidth", (int)GridView.Columns[5].Width, RegistryValueKind.DWord);
			}

			this.Node?.ViewClosed();

			if (Request is SensorDataSubscriptionRequest Subscription)
				await Subscription.Unsubscribe();
		}

		public TreeNode Node => this.node;

		private void UserControl_SizeChanged(object Sender, SizeChangedEventArgs e)
		{
			if (this.SensorDataListView.View is GridView GridView)
			{
				GridView.Columns[2].Width = Math.Max(this.ActualWidth - GridView.Columns[0].ActualWidth - GridView.Columns[1].ActualWidth -
					GridView.Columns[3].ActualWidth - GridView.Columns[4].ActualWidth - GridView.Columns[5].ActualWidth -
					SystemParameters.VerticalScrollBarWidth - 8, 10);
			}
		}

		private Task Request_OnErrorsReceived(object _, IEnumerable<ThingError> NewErrors)
		{
			MainWindow.UpdateGui(this.OnErrorsReceived, NewErrors);
			return Task.CompletedTask;
		}

		private Task OnErrorsReceived(object P)
		{
			IEnumerable<ThingError> NewErrors = (IEnumerable<ThingError>)P;
			string LastKey = null;
			string Key;

			lock (this.nodes)
			{
				foreach (ThingError Error in NewErrors)
				{
					if (!this.received.Add(Error))
						continue;

					Key = Error.Key;
					if (LastKey is null || Key != LastKey)
					{
						LastKey = Key;
						this.failed[Key] = true;
						this.nodes[Key] = true;
					}

					this.SensorDataListView.Items.Add(new ErrorItem(Error));
				}

				this.NodesFailedLabel.Content = this.failed.Count.ToString();
				this.NodesTotalLabel.Content = this.nodes.Count.ToString();
			}
		
			return Task.CompletedTask;
		}

		private Task Request_OnFieldsReceived(object _, IEnumerable<Field> NewFields)
		{
			MainWindow.UpdateGui(this.OnFieldsReceived, NewFields);
			return Task.CompletedTask;
		}

		private Task OnFieldsReceived(object P)
		{
			IEnumerable<Field> NewFields = (IEnumerable<Field>)P;
			string LastKey = null;
			string Key;

			lock (this.nodes)
			{
				foreach (Field Field in NewFields)
				{
					if (!this.received.Add(Field))
						continue;

					Key = Field.Thing.Key;
					if (LastKey is null || Key != LastKey)
					{
						LastKey = Key;
						this.nodes[Key] = true;
					}

					this.SensorDataListView.Items.Add(new FieldItem(Field));
					this.nrFields++;
				}

				this.NodesTotalLabel.Content = this.nodes.Count.ToString();
				this.FieldsLabel.Content = this.nrFields.ToString();
			}
		
			return Task.CompletedTask;
		}

		private Task Request_OnStateChanged(object _, SensorDataReadoutState NewState)
		{
			MainWindow.UpdateGui(this.OnStateChanged, NewState);
			return Task.CompletedTask;
		}

		private Task OnStateChanged(object P)
		{
			SensorDataReadoutState NewState = (SensorDataReadoutState)P;

			if (NewState == SensorDataReadoutState.Accepted && this.state != SensorDataReadoutState.Requested)
				return Task.CompletedTask;      // The response to the request can be processed after the first values.

			this.state = NewState;

			switch (NewState)
			{
				case SensorDataReadoutState.Requested:
					this.StateLabel.Content = "Requested";
					break;

				case SensorDataReadoutState.Accepted:
					this.StateLabel.Content = "Accepted";
					break;

				case SensorDataReadoutState.Started:
					this.StateLabel.Content = "Started";
					break;

				case SensorDataReadoutState.Receiving:
					this.StateLabel.Content = "Receiving";
					break;

				case SensorDataReadoutState.Done:
					this.StateLabel.Content = "Done";
					this.Done();
					break;

				case SensorDataReadoutState.Cancelled:
					this.StateLabel.Content = "Cancelled";
					break;

				case SensorDataReadoutState.Failure:
					this.StateLabel.Content = "Failure";
					this.Done();
					break;

				default:
					this.StateLabel.Content = NewState.ToString();
					break;
			}

			return Task.CompletedTask;
		}

		private void Done()
		{
			lock (this.nodes)
			{
				this.NodesTotalLabel.Content = this.nodes.Count;
				this.NodesOkLabel.Content = this.nodes.Count - this.failed.Count;
			}

			if (this.subscription && !this.disposed && this.request is not null and not SensorDataSubscriptionRequest)
				this.Subscribe();
		}

		/// <summary>
		/// Subscribes to new values, when the first readout is done. The GUI does not wait for the network.
		/// </summary>
		private async void Subscribe()
		{
			try
			{
				List<FieldSubscriptionRule> Rules = [];
				Field Field;

				foreach (object Item in this.SensorDataListView.Items)
				{
					if (Item is not FieldItem FieldItem)
						continue;       // Error

					Field = FieldItem.Field;

					if (Field is BooleanField B)
						Rules.Add(new FieldSubscriptionRule(Field.Name, B.Value ? 1 : 0, 1));
					else if (Field is QuantityField Q)
						Rules.Add(new FieldSubscriptionRule(Field.Name, Q.Value, 1));
					else if (Field is Int32Field I32)
						Rules.Add(new FieldSubscriptionRule(Field.Name, I32.Value, 1));
					else if (Field is Int64Field I64)
						Rules.Add(new FieldSubscriptionRule(Field.Name, I64.Value, 1));
					else if (Field is StringField || Field is TimeField || Field is DateField || Field is DateTimeField || Field is DurationField)
						Rules.Add(new FieldSubscriptionRule(Field.Name, string.Empty, 1));
				}

				this.UnregisterEvents(this.request);
				this.request = null;

				SensorDataSubscriptionRequest Subscription = await this.node.SubscribeSensorDataMomentaryReadout([.. Rules]);
				if (Subscription is null)
					return;

				if (this.disposed)
				{
					await Subscription.Unsubscribe();   // The view was closed in the meantime.
					return;
				}

				this.request = Subscription;
				this.state = SensorDataReadoutState.Requested;
				this.RegisterEvents(Subscription);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				this.StateLabel.Content = "Unable to subscribe: " + ex.Message;
			}
		}

		public void NewButton_Click(object Sender, RoutedEventArgs e)
		{
			this.SensorDataListView.Items.Clear();
			this.received.Clear();
			this.nrFields = 0;
			this.FieldsLabel.Content = "0";
		}

		public void SaveButton_Click(object Sender, RoutedEventArgs e)
		{
			this.SaveAsButton_Click(Sender, e);
		}

		public void SaveAsButton_Click(object Sender, RoutedEventArgs e)
		{
			SaveFileDialog Dialog = new()
			{
				AddExtension = true,
				CheckPathExists = true,
				CreatePrompt = false,
				DefaultExt = "html",
				Filter = "XML Files (*.xml)|*.xml|HTML Files (*.html,*.htm)|*.html;*.htm|All Files (*.*)|*.*",
				Title = "Save Sensor data readout"
			};

			bool? Result = Dialog.ShowDialog(MainWindow.FindWindow(this));

			if (Result.HasValue && Result.Value)
			{
				try
				{
					if (Dialog.FilterIndex == 2)
					{
						StringBuilder Xml = new();
						using (XmlWriter w = XmlWriter.Create(Xml, XML.WriterSettings(true, true)))
						{
							this.SaveAsXml(w);
						}

						string Html = XSL.Transform(Xml.ToString(), sensorDataToHtml);

						File.WriteAllText(Dialog.FileName, Html, System.Text.Encoding.UTF8);
					}
					else
					{
						using FileStream f = File.Create(Dialog.FileName);
						using XmlWriter w = XmlWriter.Create(f, XML.WriterSettings(true, false));
						
						this.SaveAsXml(w);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(MainWindow.FindWindow(this), ex.Message, "Unable to save file.", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private static readonly XslCompiledTransform sensorDataToHtml = XSL.LoadTransform("Waher.Client.WPF.Transforms.SensorDataToHTML.xslt");
		private static readonly XmlSchema schema1 = XSL.LoadSchema(typeof(MainWindow).Namespace + ".Schema.SensorData.xsd");
		private static readonly XmlSchema schema2 = XSL.LoadSchema(typeof(MainWindow).Namespace + ".Schema.sensor-data.xsd");
		private const string sensorDataNamespace = "http://waher.se/Schema/SensorData.xsd";
		private const string sensorDataRoot = "SensorData";

		private void SaveAsXml(XmlWriter w)
		{
			List<Field> Fields = [];

			foreach (object Item in this.SensorDataListView.Items)
			{
				if (Item is FieldItem FieldItem)
					Fields.Add(FieldItem.Field);
			}

			w.WriteStartElement(sensorDataRoot, sensorDataNamespace);
			w.WriteAttributeString("state", this.StateLabel.Content.ToString());
			w.WriteAttributeString("nodesOk", this.NodesOkLabel.Content.ToString());
			w.WriteAttributeString("nodesFailed", this.NodesFailedLabel.Content.ToString());
			w.WriteAttributeString("nodesTotal", this.NodesTotalLabel.Content.ToString());
			w.WriteAttributeString("fields", this.FieldsLabel.Content.ToString());
			// TODO: Nr errors.

			if (Fields.Count > 0)
				SensorDataServerRequest.OutputFields(w, Fields, this.request?.Id ?? string.Empty, true, null);

			w.WriteEndElement();
			w.Flush();
		}

		public void OpenButton_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				OpenFileDialog Dialog = new()
				{
					AddExtension = true,
					CheckFileExists = true,
					CheckPathExists = true,
					DefaultExt = "xml",
					Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
					Multiselect = false,
					ShowReadOnly = true,
					Title = "Open sensor data readout"
				};

				bool? Result = Dialog.ShowDialog(MainWindow.FindWindow(this));

				if (Result.HasValue && Result.Value)
				{
					XmlDocument Xml = XML.LoadFromFile(Dialog.FileName, true);
					this.Load(Xml, Dialog.FileName);
				}
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				MessageBox.Show(ex.Message, "Unable to load file.", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		public void Load(XmlDocument Xml, string FileName)
		{
			XmlElement E;

			XSL.Validate(FileName, Xml, sensorDataRoot, sensorDataNamespace, schema1, schema2);

			this.SensorDataListView.Items.Clear();
			this.received.Clear();
			this.nodes.Clear();
			this.failed.Clear();
			this.nrFields = 0;

			this.StateLabel.Content = XML.Attribute(Xml.DocumentElement, "state", string.Empty);
			this.NodesOkLabel.Content = XML.Attribute(Xml.DocumentElement, "nodesOk", string.Empty);
			this.NodesFailedLabel.Content = XML.Attribute(Xml.DocumentElement, "nodesFailed", string.Empty);
			this.NodesTotalLabel.Content = XML.Attribute(Xml.DocumentElement, "nodesTotal", string.Empty);
			this.FieldsLabel.Content = XML.Attribute(Xml.DocumentElement, "fields", string.Empty);

			foreach (XmlNode N in Xml.DocumentElement.ChildNodes)
			{
				E = N as XmlElement;
				if (E is null)
					continue;

				switch (E.LocalName)
				{
					case "resp":
						Tuple<List<Field>, List<ThingError>> Response = SensorClient.ParseFields(E, out bool _);

						if (Response.Item1 is not null)
						{
							foreach (Field Field in Response.Item1)
							{
								this.nodes[Field.Thing.Key] = true;
								this.SensorDataListView.Items.Add(new FieldItem(Field));
								this.nrFields++;
							}
						}

						if (Response.Item2 is not null)
						{
							foreach (ThingError Error in Response.Item2)
							{
								string Key = Error.Key;
								this.failed[Key] = true;
								this.nodes[Key] = true;
							}
						}

						this.NodesFailedLabel.Content = this.failed.Count.ToString();
						this.NodesTotalLabel.Content = this.nodes.Count.ToString();

						break;
				}
			}
		}

		private void UserControl_Loaded(object Sender, RoutedEventArgs e)
		{
			if (this.widthsLoaded)
				return;     // The view is loaded each time its tab is selected.

			this.widthsLoaded = true;

			if (this.SensorDataListView.View is GridView GridView)
			{
				object Value;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataTimestampWidth", (int)GridView.Columns[0].Width);
				if (Value is not null && Value is int i && i > 0)
					GridView.Columns[0].Width = i;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataFieldWidth", (int)GridView.Columns[1].Width);
				if (Value is not null && Value is int i2 && i2 > 0)
					GridView.Columns[1].Width = i2;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataValueWidth", (int)GridView.Columns[2].Width);
				if (Value is not null && Value is int i3 && i3 > 0)
					GridView.Columns[2].Width = i3;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataUnitWidth", (int)GridView.Columns[3].Width);
				if (Value is not null && Value is int i4 && i4 > 0)
					GridView.Columns[3].Width = i4;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataStatusWidth", (int)GridView.Columns[4].Width);
				if (Value is not null && Value is int i5 && i5 > 0)
					GridView.Columns[4].Width = i5;

				Value = Registry.GetValue(MainWindow.registryKey, "SensorDataTypeWidth", (int)GridView.Columns[5].Width);
				if (Value is not null && Value is int i6 && i6 > 0)
					GridView.Columns[5].Width = i6;
			}

		}

	}
}
