using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using Waher.Client.WPF.Model;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

namespace Waher.Client.WPF.Controls.Sniffers
{
	public class TabSniffer : SnifferBase
	{
		private readonly SnifferView view;
		private string snifferId = null;

		public TabSniffer(SnifferView View)
			: base("Tab Sniffer")
		{
			this.view = View;
			this.DisableMask();
		}

		public SnifferView View => this.view;

		public string SnifferId
		{
			get => this.snifferId;
			set => this.snifferId = value;
		}

		public override BinaryPresentationMethod BinaryPresentationMethod => BinaryPresentationMethod.Hexadecimal;

		public override Task Process(SnifferRxBinary Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.DataReceived, HexToString(Event.Data, Event.Offset, Event.Count), 
				CloneSection(Event.Data, Event.Offset, Event.Count), Colors.White, Colors.Navy));

			return Task.CompletedTask;
		}

		public override Task Process(SnifferTxBinary Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.DataTransmitted, HexToString(Event.Data, Event.Offset, Event.Count), 
				CloneSection(Event.Data, Event.Offset, Event.Count), Colors.Black, Colors.White));
			
			return Task.CompletedTask;
		}

		internal static string HexToString(byte[] Data, int Offset, int Count)
		{
			if (Data is null)
				return "<" + Count.ToString() + " bytes>";
			else
			{
				StringBuilder Output = new();
				int i = 0;
				byte b;

				while (Count-- > 0)
				{
					b = Data[Offset++];

					if (i > 0)
						Output.Append(' ');

					Output.Append(b.ToString("X2"));

					i = (i + 1) & 31;
					if (i == 0)
						Output.AppendLine();
				}

				return Output.ToString().TrimEnd();
			}
		}

		public override Task Process(SnifferRxText Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.TextReceived, Event.Text, null, Colors.White, Colors.Navy));
			return Task.CompletedTask;
		}

		public override Task Process(SnifferTxText Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.TextTransmitted, Event.Text, null, Colors.Black, Colors.White));
			return Task.CompletedTask;
		}

		public override Task Process(SnifferInformation Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.Information,	Event.Text, null, Colors.Yellow, Colors.DarkGreen));
			return Task.CompletedTask;
		}

		public override Task Process(SnifferWarning Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.Warning, Event.Text, null, Colors.Black, Colors.Yellow));
			return Task.CompletedTask;
		}

		public override Task Process(SnifferError Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.Error, Event.Text, null, Colors.White, ColorableItem.ErrorBackgroundColor));
			return Task.CompletedTask;
		}

		public override Task Process(SnifferException Event, CancellationToken Cancel)
		{
			this.view.Add(new SniffItem(Event.Timestamp, SniffItemType.Exception, Event.Text, null, Colors.White, Colors.DarkRed));
			return Task.CompletedTask;
		}
	}
}
