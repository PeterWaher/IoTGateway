using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Runtime.Threading;
using Waher.Script.Objects;
using Waher.Script.Units;
using Waher.Things.Queries;

namespace Waher.Networking.XMPP.Concentrator.Queries
{
	/// <summary>
	/// Client-side Node Query object. It collects the results of the query.
	/// </summary>
	public class NodeQuery : IObservableLayer, IDisposable
	{
		private readonly MultiReadSingleWriteObject syncObj;
		private readonly string queryId;
		private readonly string to;
		private readonly string nodeID;
		private readonly string sourceID;
		private readonly string partition;
		private readonly string command;
		private readonly string language;
		private readonly string serviceToken;
		private readonly string deviceToken;
		private readonly string userToken;
		private readonly ConcentratorClient client;
		private bool isDone = false;
		private bool paused = true;
		private bool processing = false;
		private int seqNr = 0;
		private string title = string.Empty;
		private readonly List<QueryItem> result = new List<QueryItem>();
		private QueryItem[] resultFixed = null;
		private readonly Dictionary<string, QueryTable> tables = new Dictionary<string, QueryTable>();
		private QuerySection currentSection = null;
		private SortedDictionary<int, MessageEventArgs> queuedMessages = null;

		/// <summary>
		/// Client-side Node Query object. It collects the results of the query.
		/// </summary>
		/// <param name="Client">Concentrator client.</param>
		/// <param name="To">Address of concentrator server.</param>
		/// <param name="NodeID">Node ID</param>
		/// <param name="SourceID">Optional Source ID</param>
		/// <param name="Partition">Optional Partition</param>
		/// <param name="Command">Command for which to get parameters.</param>
		/// <param name="Language">Code of desired language.</param>
		/// <param name="ServiceToken">Optional Service token.</param>
		/// <param name="DeviceToken">Optional Device token.</param>
		/// <param name="UserToken">Optional User token.</param>
		public NodeQuery(ConcentratorClient Client, string To, string NodeID, string SourceID, string Partition, string Command,
			string Language, string ServiceToken, string DeviceToken, string UserToken)
		{
			this.syncObj = new MultiReadSingleWriteObject(this);
			this.queryId = Guid.NewGuid().ToString().Replace("-", string.Empty);
			this.client = Client;
			this.to = To;
			this.nodeID = NodeID;
			this.sourceID = SourceID;
			this.partition = Partition;
			this.command = Command;
			this.language = Language;
			this.serviceToken = ServiceToken;
			this.deviceToken = DeviceToken;
			this.userToken = UserToken;
		}

		/// <summary>
		/// Query ID
		/// </summary>
		public string QueryId => this.queryId;

		/// <summary>
		/// Address of concentrator server.
		/// </summary>
		public string To => this.to;

		/// <summary>
		/// Node ID
		/// </summary>
		public string NodeID => this.nodeID;

		/// <summary>
		/// Optional Source ID
		/// </summary>
		public string SourceID => this.sourceID;

		/// <summary>
		/// Optional Partition
		/// </summary>
		public string Partition => this.partition;

		/// <summary>
		/// Command for which to get parameters.
		/// </summary>
		public string Command => this.command;

		/// <summary>
		/// Code of desired language.
		/// </summary>
		public string Language => this.language;

		/// <summary>
		/// Optional Service token.
		/// </summary>
		public string ServiceToken => this.serviceToken;

		/// <summary>
		/// Optional Device token.
		/// </summary>
		public string DeviceToken => this.deviceToken;

		/// <summary>
		/// Optional User token.
		/// </summary>
		public string UserToken => this.userToken;

		/// <summary>
		/// Concentrator client managing the query.
		/// </summary>
		public ConcentratorClient Client => this.client;

		/// <summary>
		/// If the query has been completed.
		/// </summary>
		public bool IsDone => this.isDone;

		/// <summary>
		/// If query reception is paused. It can be resumed, by calling <see cref="Resume"/>. The object is paused by default,
		/// and resumed when event handlers have been properly assigned.
		/// </summary>
		public Task<bool> Paused => this.GetPaused();

		private async Task<bool> GetPaused()
		{
			await this.syncObj.BeginWrite();
			try
			{
				return this.paused;
			}
			finally
			{
				await this.syncObj.EndWrite();
			}
		}

		/// <summary>
		/// Resumes a paused query reception.
		/// </summary>
		[Obsolete("Use ResumeAsync for better asynchronous performance.")]
		public void Resume()
		{
			this.ResumeAsync().Wait();
		}

		/// <summary>
		/// Resumes a paused query reception.
		/// </summary>
		public async Task ResumeAsync()
		{
			await this.syncObj.BeginWrite();
			try
			{
				this.paused = false;
			}
			finally
			{
				await this.syncObj.EndWrite();
			}

			Task _ = Task.Run(() => this.ProcessQueued());
		}

		internal async Task Process(MessageEventArgs e)
		{
			int SequenceNr = XML.Attribute(e.Content, "seqNr", 0);

			if (await this.Queue(SequenceNr, e))
			{
				Task _ = Task.Run(() => this.ProcessQueued());
			}
			else
			{
				Log.Warning("Dropping query progress message with old sequence number.",
					new KeyValuePair<string, object>("NodeID", this.nodeID),
					new KeyValuePair<string, object>("SourceID", this.sourceID),
					new KeyValuePair<string, object>("Partition", this.partition),
					new KeyValuePair<string, object>("Command", this.command),
					new KeyValuePair<string, object>("QueryID", this.queryId),
					new KeyValuePair<string, object>("SequenceNr", SequenceNr));
			}
		}

		/// <summary>
		/// Processes queued messages, one at a time, and in the order of their sequence numbers. Processing is done in parallel
		/// with the client. If messages are already being processed, nothing is done, as the task processing them also processes
		/// messages queued in the meantime.
		/// </summary>
		private async Task ProcessQueued()
		{
			MessageEventArgs e = await this.PopQueued(true);

			while (!(e is null))
			{
				try
				{
					await this.ProcessQueryProgress(e);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				e = await this.PopQueued(false);
			}
		}

		private async Task ProcessQueryProgress(MessageEventArgs e)
		{
			string s, s2;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (N is XmlElement E)
				{
					try
					{
						switch (E.LocalName)
						{
							case "title":
								this.title = XML.Attribute(E, "name");
								await this.NewTitle.Raise(this, new NodeQueryEventArgs(this, e));
								break;

							case "tableDone":
								s = XML.Attribute(E, "tableId");
								await this.TableDone(s, e);
								break;

							case "status":
								s = XML.Attribute(E, "message");
								await this.StatusMessage(s, e);
								break;

							case "queryStarted":
								await this.Started.Raise(this, new NodeQueryEventArgs(this, e));
								break;

							case "newTable":
								s = XML.Attribute(E, "tableId");
								s2 = XML.Attribute(E, "tableName");

								List<Column> Columns = new List<Column>();

								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2 is XmlElement E2 && E2.LocalName == "column")
									{
										string ColumnId = XML.Attribute(E2, "columnId");
										string Header = XML.Attribute(E2, "header");
										string SourceID = XML.Attribute(E2, "src");
										string Partition2 = XML.Attribute(E2, "pt");
										SKColor? FgColor = null;
										SKColor? BgColor = null;
										ColumnAlignment? ColumnAlignment = null;
										byte? NrDecimals = null;

										if (E2.HasAttribute("fgColor") && ConcentratorClient.TryParse(E2.GetAttribute("fgColor"), out SKColor Color))
											FgColor = Color;

										if (E2.HasAttribute("bgColor") && ConcentratorClient.TryParse(E2.GetAttribute("bgColor"), out Color))
											BgColor = Color;

										if (E2.HasAttribute("alignment") && Enum.TryParse(E2.GetAttribute("alignment"), out ColumnAlignment ColumnAlignment2))
											ColumnAlignment = ColumnAlignment2;

										if (E2.HasAttribute("nrDecimals") && byte.TryParse(E2.GetAttribute("nrDecimals"), out byte b))
											NrDecimals = b;

										Columns.Add(new Column(ColumnId, Header, SourceID, Partition2, FgColor, BgColor, ColumnAlignment, NrDecimals));
									}
								}

								await this.NewTable(new Table(s, s2, Columns.ToArray()), e);
								break;

							case "newRecords":
								s = XML.Attribute(E, "tableId");

								List<Record> Records = new List<Record>();
								List<object> Record = null;

								foreach (XmlNode N2 in E.ChildNodes)
								{
									if (N2 is XmlElement E2 && E2.LocalName == "record")
									{
										if (Record is null)
											Record = new List<object>();
										else
											Record.Clear();

										foreach (XmlNode N3 in E2.ChildNodes)
										{
											if (N3 is XmlElement E3)
											{
												switch (E3.LocalName)
												{
													case "void":
														Record.Add(null);
														break;

													case "boolean":
														if (CommonTypes.TryParse(E3.InnerText, out bool b))
															Record.Add(b);
														else
															Record.Add(null);
														break;

													case "color":
														if (ConcentratorClient.TryParse(E3.InnerText, out SKColor Color))
															Record.Add(Color);
														else
															Record.Add(null);
														break;

													case "date":
													case "dateTime":
														if (XML.TryParse(E3.InnerText, out DateTime TP))
															Record.Add(TP);
														else
															Record.Add(null);
														break;

													case "double":
														if (CommonTypes.TryParse(E3.InnerText, out double d))
															Record.Add(d);
														else
															Record.Add(null);
														break;

													case "duration":
														if (Duration.TryParse(E3.InnerText, out Duration d2))
															Record.Add(d2);
														else
															Record.Add(null);
														break;

													case "int":
														if (int.TryParse(E3.InnerText, out int i))
															Record.Add(i);
														else
															Record.Add(null);
														break;

													case "long":
														if (long.TryParse(E3.InnerText, out long l))
															Record.Add(l);
														else
															Record.Add(null);
														break;

													case "string":
														Record.Add(E3.InnerText);
														break;

													case "time":
														if (TimeSpan.TryParse(E3.InnerText, out TimeSpan TS))
															Record.Add(TS);
														else
															Record.Add(null);
														break;

													case "quantity":
														double Magnitude = XML.Attribute(E3, "m", 0.0);
														string QuantityUnit = XML.Attribute(E3, "u", string.Empty);

														if (Unit.TryParse(QuantityUnit, out Unit ParsedUnit))
															Record.Add(new PhysicalQuantity(Magnitude, ParsedUnit));
														else
														{
															Record.Add(Magnitude);
															await this.QueryMessage(QueryEventType.Error, QueryEventLevel.Minor, "Unable to parse unit " + QuantityUnit, e);
														}
														break;

													case "measurement":
														Magnitude = XML.Attribute(E3, "m", 0.0);
														QuantityUnit = XML.Attribute(E3, "u", string.Empty);
														double Error = XML.Attribute(E3, "e", 0.0);

														if (Unit.TryParse(QuantityUnit, out ParsedUnit))
															Record.Add(new Measurement(Magnitude, ParsedUnit, Error));
														else
														{
															Record.Add(Magnitude);
															await this.QueryMessage(QueryEventType.Error, QueryEventLevel.Minor, "Unable to parse unit " + QuantityUnit, e);
														}
														break;

													case "base64":
														try
														{
															string ContentType = XML.Attribute(E3, "contentType");
															byte[] Bin = Convert.FromBase64String(E3.InnerText);
															ContentResponse Decoded = await InternetContent.DecodeAsync(ContentType, Bin, null);

															if (Decoded.HasError)
															{
																await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, Decoded.Error.Message, e);
																Record.Add(null);
															}
															else
																Record.Add(Decoded.Decoded);
														}
														catch (Exception ex)
														{
															await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, ex.Message, e);
															Record.Add(null);
														}
														break;

													default:
														Record.Add(null);
														break;
												}
											}
										}

										Records.Add(new Record(Record.ToArray()));
									}
								}

								await this.NewRecords(s, Records.ToArray(), e);
								break;

							case "newObject":
								try
								{
									string ContentType = XML.Attribute(E, "contentType");
									byte[] Bin = Convert.FromBase64String(E.InnerText);
									ContentResponse Decoded = await InternetContent.DecodeAsync(ContentType, Bin, null);

									if (Decoded.HasError)
										await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, Decoded.Error.Message, e);
									else
										await this.NewObject(Decoded.Decoded, Bin, ContentType, e);
								}
								catch (Exception ex)
								{
									await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, ex.Message, e);
								}
								break;

							case "queryMessage":
								QueryEventType Type = XML.Attribute(E, "type", QueryEventType.Information);
								QueryEventLevel Level = XML.Attribute(E, "level", QueryEventLevel.Minor);

								await this.QueryMessage(Type, Level, E.InnerText, e);
								break;

							case "endSection":
								await this.EndSection(e);
								break;

							case "queryDone":
								await this.Done.Raise(this, new NodeQueryEventArgs(this, e));
								break;

							case "beginSection":
								s = XML.Attribute(E, "header");
								await this.BeginSection(s, e);
								break;

							case "queryAborted":
								await this.Aborted.Raise(this, new NodeQueryEventArgs(this, e));
								break;

							default:
								await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, "Unrecognized sniffer event received: " + E.OuterXml, e);
								break;
						}
					}
					catch (Exception ex)
					{
						await this.QueryMessage(QueryEventType.Exception, QueryEventLevel.Major, ex.Message, e);
					}
				}
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.isDone)
			{
				this.isDone = true;

				try
				{
					this.client.AbortQuery(this.to, this.nodeID, this.sourceID, this.partition, this.command, this.queryId,
						this.language, this.serviceToken, this.deviceToken, this.userToken, null, null);
				}
				catch (Exception)
				{
					// Ignore
				}
			}
		}

		/// <summary>
		/// Title os response report.
		/// </summary>
		public string Title => this.title;

		/// <summary>
		/// Raised when the result report gets a new title.
		/// </summary>
		public event EventHandlerAsync<NodeQueryEventArgs> NewTitle = null;

		/// <summary>
		/// Raised when the result report has started.
		/// </summary>
		public event EventHandlerAsync<NodeQueryEventArgs> Started = null;

		/// <summary>
		/// Raised when the result report is completed.
		/// </summary>
		public event EventHandlerAsync<NodeQueryEventArgs> Done = null;

		/// <summary>
		/// Raised when the result report is aborted.
		/// </summary>
		public event EventHandlerAsync<NodeQueryEventArgs> Aborted = null;

		internal Task NewTable(Table Table, MessageEventArgs e)
		{
			QueryTable Table2;

			lock (this.result)
			{
				if (!(this.currentSection is null))
				{
					Table2 = new QueryTable(this.currentSection, Table);

					this.currentSection.Add(Table2);
				}
				else
				{
					Table2 = new QueryTable(null, Table);

					this.result.Add(Table2);
					this.resultFixed = null;
				}
			}

			lock (this.tables)
			{
				this.tables[Table.TableId] = Table2;
			}

			return this.TableAdded.Raise(this, new NodeQueryTableEventArgs(Table2, this, e));
		}

		/// <summary>
		/// Event raised when a new table has been added to the report.
		/// </summary>
		public event EventHandlerAsync<NodeQueryTableEventArgs> TableAdded = null;

		internal Task NewRecords(string TableId, Record[] Records, MessageEventArgs e)
		{
			QueryTable Table;

			lock (this.tables)
			{
				if (!this.tables.TryGetValue(TableId, out Table))
					return Task.CompletedTask;
			}

			Table.Add(Records);

			return this.TableUpdated.Raise(this, new NodeQueryTableUpdatedEventArgs(Table, this, Records, e));
		}

		/// <summary>
		/// Event raised when records has been added to a table.
		/// </summary>
		public event EventHandlerAsync<NodeQueryTableUpdatedEventArgs> TableUpdated = null;

		internal Task TableDone(string TableId, MessageEventArgs e)
		{
			QueryTable Table;

			lock (this.tables)
			{
				if (!this.tables.TryGetValue(TableId, out Table))
					return Task.CompletedTask;
			}

			Table.Done();

			return this.TableCompleted.Raise(this, new NodeQueryTableEventArgs(Table, this, e));
		}

		/// <summary>
		/// Event raised when a table has been completed.
		/// </summary>
		public event EventHandlerAsync<NodeQueryTableEventArgs> TableCompleted = null;

		internal Task NewObject(object Object, byte[] Binary, string ContentType, MessageEventArgs e)
		{
			QueryObject Obj;

			lock (this.result)
			{
				if (!(this.currentSection is null))
				{
					Obj = new QueryObject(this.currentSection, Object, Binary, ContentType);

					this.currentSection.Add(Obj);
				}
				else
				{
					Obj = new QueryObject(null, Object, Binary, ContentType);

					this.result.Add(Obj);
					this.resultFixed = null;
				}
			}

			return this.ObjectAdded.Raise(this, new NodeQueryObjectEventArgs(Obj, this, e));
		}

		/// <summary>
		/// Raised when an object has been added to the report.
		/// </summary>
		public event EventHandlerAsync<NodeQueryObjectEventArgs> ObjectAdded = null;

		internal Task BeginSection(string Header, MessageEventArgs e)
		{
			QuerySection Section;

			lock (this.result)
			{
				if (!(this.currentSection is null))
				{
					Section = new QuerySection(this.currentSection, Header);

					this.currentSection.Add(Section);
				}
				else
				{
					Section = new QuerySection(null, Header);

					this.result.Add(Section);
					this.resultFixed = null;
				}

				this.currentSection = Section;
			}

			return this.SectionAdded.Raise(this, new NodeQuerySectionEventArgs(Section, this, e));
		}

		/// <summary>
		/// Event raised when a new section has been added to the result set.
		/// </summary>
		public event EventHandlerAsync<NodeQuerySectionEventArgs> SectionAdded = null;

		internal Task EndSection(MessageEventArgs e)
		{
			QuerySection Section;

			lock (this.result)
			{
				if (this.currentSection is null)
					return Task.CompletedTask;

				Section = this.currentSection;
				this.currentSection = this.currentSection.Parent as QuerySection;
			}

			return this.SectionCompleted.Raise(this, new NodeQuerySectionEventArgs(Section, this, e));
		}

		/// <summary>
		/// Event raised when a section has been compelted in the result set.
		/// </summary>
		public event EventHandlerAsync<NodeQuerySectionEventArgs> SectionCompleted = null;

		internal Task StatusMessage(string Message, MessageEventArgs e)
		{
			return this.StatusMessageReceived.Raise(this, new NodeQueryStatusMessageEventArgs(Message, this, e));
		}

		/// <summary>
		/// Raised when a new status message has been received.
		/// </summary>
		public event EventHandlerAsync<NodeQueryStatusMessageEventArgs> StatusMessageReceived = null;

		internal Task QueryMessage(QueryEventType Type, QueryEventLevel Level, string Message, MessageEventArgs e)
		{
			return this.EventMessageReceived.Raise(this, new NodeQueryEventMessageEventArgs(Type, Level, Message, this, e));
		}

		/// <summary>
		/// Raised when a new event message has been received.
		/// </summary>
		public event EventHandlerAsync<NodeQueryEventMessageEventArgs> EventMessageReceived = null;

		/// <summary>
		/// Result set
		/// </summary>
		public QueryItem[] Result
		{
			get
			{
				QueryItem[] Result = this.resultFixed;
				if (!(Result is null))
					return Result;

				lock (this.result)
				{
					Result = this.resultFixed = this.result.ToArray();
				}

				return Result;
			}
		}

		/// <summary>
		/// Queues a message for processing.
		/// </summary>
		/// <param name="SequenceNr">Sequence number of message.</param>
		/// <param name="e">Message</param>
		/// <returns>If the message was queued (true), or if it has an old sequence number (false).</returns>
		private async Task<bool> Queue(int SequenceNr, MessageEventArgs e)
		{
			await this.syncObj.BeginWrite();
			try
			{
				if (SequenceNr <= this.seqNr)
					return false;

				if (this.queuedMessages is null)
					this.queuedMessages = new SortedDictionary<int, MessageEventArgs>();

				this.queuedMessages[SequenceNr] = e;

				return true;
			}
			finally
			{
				await this.syncObj.EndWrite();
			}
		}

		/// <summary>
		/// Gets the next message to process from the queue.
		/// </summary>
		/// <param name="Start">If processing is to be started (true), or is being continued (false).</param>
		/// <returns>Next message to process, or null if the next message has not been received, if reception is paused, or if
		/// another task is processing messages.</returns>
		private async Task<MessageEventArgs> PopQueued(bool Start)
		{
			await this.syncObj.BeginWrite();
			try
			{
				if (Start && (this.paused || this.processing))
					return null;

				if (!(this.queuedMessages is null) &&
					this.queuedMessages.TryGetValue(this.seqNr + 1, out MessageEventArgs e))
				{
					this.seqNr++;
					this.queuedMessages.Remove(this.seqNr);
					this.processing = true;

					return e;
				}

				this.processing = false;

				return null;
			}
			finally
			{
				await this.syncObj.EndWrite();
			}
		}

		#region IObservableLayer

		/// <summary>
		/// If events raised from the communication layer are decoupled, i.e. executed
		/// in parallel with the source that raised them.
		///
		/// Note: Query results are processed in parallel with the client. The events are however raised one at a time, since the
		/// order of the results is important.
		/// </summary>
		public bool DecoupledEvents => false;

		/// <summary>
		/// Called to inform the viewer of something.
		/// </summary>
		/// <param name="Comment">Comment.</param>
		public void Information(string Comment) => this.client.Information(Comment);

		/// <summary>
		/// Called to inform the viewer of something.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Comment">Comment.</param>
		public void Information(DateTime Timestamp, string Comment) => this.client.Information(Timestamp, Comment);

		/// <summary>
		/// Called to inform the viewer of a warning state.
		/// </summary>
		/// <param name="Warning">Warning.</param>
		public void Warning(string Warning) => this.client.Warning(Warning);

		/// <summary>
		/// Called to inform the viewer of a warning state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Warning">Warning.</param>
		public void Warning(DateTime Timestamp, string Warning) => this.client.Warning(Timestamp, Warning);

		/// <summary>
		/// Called to inform the viewer of an error state.
		/// </summary>
		/// <param name="Error">Error.</param>
		public void Error(string Error) => this.client.Error(Error);

		/// <summary>
		/// Called to inform the viewer of an error state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Error">Error.</param>
		public void Error(DateTime Timestamp, string Error) => this.client.Error(Timestamp, Error);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Exception">Exception.</param>
		public void Exception(string Exception) => this.client.Exception(Exception);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Exception">Exception.</param>
		public void Exception(DateTime Timestamp, string Exception) => this.client.Exception(Timestamp, Exception);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Exception">Exception.</param>
		public void Exception(Exception Exception) => this.client.Exception(Exception);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Exception">Exception.</param>
		public void Exception(DateTime Timestamp, Exception Exception) => this.client.Exception(Timestamp, Exception);

		#endregion
	}
}
