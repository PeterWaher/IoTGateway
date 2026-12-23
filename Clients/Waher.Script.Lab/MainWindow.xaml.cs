using Microsoft.Win32;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Waher.Content.Images;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Wpf;
using Waher.Events;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Runtime.Inventory;
using Waher.Runtime.Inventory.Loader;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Graphs;
using Waher.Script.Objects;
using Waher.Script.Objects.Matrices;

namespace Waher.Script.Lab
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		[SupportedOSPlatform("windows")]
		internal static readonly string registryKey = Registry.CurrentUser + @"\Software\Waher Data AB\Waher.Script.Lab";

		private const int maxPendingOutput = 1000;

		private readonly List<string> pendingOutput = [];
		private readonly Variables variables;
		private readonly Task typesLoaded;
		private bool outputUpdatePending = false;
		private static string appDataFolder;
		private static FilesProvider databaseProvider;

		public MainWindow()
		{
			this.InitializeComponent();

			Log.RegisterAlertExceptionType(true,
				typeof(OutOfMemoryException),
				typeof(StackOverflowException),
				typeof(AccessViolationException),
				typeof(InsufficientMemoryException));

			Log.RegisterExceptionToUnnest(typeof(ExternalException));
			Log.RegisterExceptionToUnnest(typeof(System.Security.Authentication.AuthenticationException));

			this.variables = new Variables()
			{
				ConsoleOut = new PrintOutput(this)
			};

			this.Cursor = Cursors.AppStarting;
			this.typesLoaded = Task.Run(LoadTypes);
			Task.Run(this.Initialize);

			this.Input.Focus();
		}

		/// <summary>
		/// Initializes the inventory engine, registering types and interfaces available in the application folder.
		/// </summary>
		private static void LoadTypes()
		{
			string Folder = Path.GetDirectoryName(typeof(App).Assembly.Location);
			TypesLoader.Initialize(Folder);
		}

		/// <summary>
		/// Opens the database, and starts all modules. This may take time, especially if the database has to be repaired. It is therefore
		/// not done by the GUI thread.
		/// </summary>
		private async Task Initialize()
		{
			try
			{
				try
				{
					await this.typesLoaded;
				}
				finally
				{
					await this.Dispatcher.InvokeAsync(() => this.Cursor = null);    // Script can be executed.
				}

				appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ScriptLab");
				if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) && !Directory.Exists(appDataFolder))
					appDataFolder = appDataFolder.Replace("/usr/share", "/usr/local/share");
				else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) && !Directory.Exists(appDataFolder))
					appDataFolder = appDataFolder.Replace("/usr/share", "/var/lib");

				databaseProvider = await FilesProvider.CreateAsync(Path.Combine(appDataFolder, "Data"), "Default", 8192, 10000, 8192, Encoding.UTF8, 3600000);
				await databaseProvider.RepairIfInproperShutdown(string.Empty);
				await databaseProvider.Start();
				Database.Register(databaseProvider);

				await Types.StartAllModules(10000);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				await this.Dispatcher.InvokeAsync(() =>
					this.AddBlocks(this.HistoryPanel.Children.Count, this.CreateErrorBlock(ex)));
			}
		}

		private void Input_PreviewKeyDown(object Sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
				{
					e.Handled = true;
					this.ExecuteButton_Click(Sender, e);
				}
			}
		}

		private async void ExecuteButton_Click(object Sender, RoutedEventArgs e)
		{
			Expression Exp;
			TextBlock ScriptBlock;
			UIElement ResultBlock = null;

			try
			{
				await this.typesLoaded;     // Functions are not known until types have been loaded.

				string s = this.Input.Text.Trim();
				if (string.IsNullOrEmpty(s))
					return;

				Exp = new Expression(s);

				ScriptBlock = new TextBlock()
				{
					Text = this.Input.Text,
					FontFamily = new FontFamily("Courier New"),
					TextWrapping = TextWrapping.Wrap
				};

				ScriptBlock.PreviewMouseDown += this.TextBlock_PreviewMouseDown;

				this.ShowPendingOutput();   // Text already printed is shown above the new script.
				this.HistoryPanel.Children.Add(ScriptBlock);
				this.HistoryScrollViewer.ScrollToBottom();

				this.Input.Text = string.Empty;
				this.Input.Focus();
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				MessageBox.Show(this, ex.Message, "Unable to parse script.", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			await Task.Run(async () =>
			{
				try
				{
					IElement Ans;

					async Task ShowResult(IElement Result)
					{
						Func<UIElement> CreateBlock = await this.RenderResult(Result);

						await this.Dispatcher.InvokeAsync(() =>
							ResultBlock = this.ShowResult(ScriptBlock, ResultBlock, CreateBlock));
					}

					Task Preview(object sender2, PreviewEventArgs e2)
					{
						return ShowResult(e2.Preview);
					};

					this.variables.OnPreview += Preview;
					try
					{
						Ans = await Exp.Root.EvaluateAsync(this.variables);
					}
					catch (ScriptReturnValueException ex)
					{
						Ans = ex.ReturnValue;
					}
					catch (Exception ex)
					{
						Ans = new ObjectValue(ex);
					}
					finally
					{
						this.variables.OnPreview -= Preview;
					}

					this.variables["Ans"] = Ans;

					await ShowResult(Ans);
				}
				catch (Exception ex)
				{
					this.Dispatcher.Invoke(() =>
					{
						ex = Log.UnnestException(ex);
						MessageBox.Show(this, ex.Message, "Unable to parse script.", MessageBoxButton.OK, MessageBoxImage.Error);
					});
				}
			});
		}

		/// <summary>
		/// Renders a result. Rendering graphs and tables may take time. It is therefore done by the thread executing the script,
		/// and not by the GUI thread.
		/// </summary>
		/// <param name="Result">Result to render.</param>
		/// <returns>Method that creates the block showing the result. It has to be called from the GUI thread.</returns>
		private async Task<Func<UIElement>> RenderResult(IElement Result)
		{
			try
			{
				if (Result is Graph G)
				{
					PixelInformation Pixels = G.CreatePixels(this.variables, out object[] States);
					return this.RenderImage(Pixels, G, States);
				}
				else if (Result.AssociatedObjectValue is SKImage Img)
					return this.RenderImage(PixelInformation.FromImage(Img), null, null);
				else if (Result.AssociatedObjectValue is Exception ex)
					return () => this.CreateErrorBlock(ex);
				else if (Result.AssociatedObjectValue is ObjectMatrix M && M.ColumnNames is not null)
				{
					StringBuilder Markdown = new();

					foreach (string s2 in M.ColumnNames)
					{
						Markdown.Append("| ");
						Markdown.Append(MarkdownDocument.Encode(s2));
					}

					Markdown.AppendLine(" |");

					foreach (string _ in M.ColumnNames)
						Markdown.Append("|---");

					Markdown.AppendLine("|");

					int x, y;

					for (y = 0; y < M.Rows; y++)
					{
						for (x = 0; x < M.Columns; x++)
						{
							Markdown.Append("| ");

							object Item = M.GetElement(x, y).AssociatedObjectValue;
							if (Item is not null)
							{
								if (Item is not string s2)
									s2 = Expression.ToExpressionString(Item);

								s2 = s2.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "<br/>");
								Markdown.Append(MarkdownDocument.Encode(s2));
							}
						}

						Markdown.AppendLine(" |");
					}

					MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown.ToString(), GetMarkdownSettings());
					string XAML = await Doc.GenerateXAML(GetXamlSettings());

					return () => (UIElement)XamlReader.Parse(XAML);
				}
				else
				{
					string s = Result.ToString();
					return () => this.CreateTextBlock(s, Colors.Red, FontWeights.Normal);
				}
			}
			catch (Exception ex)
			{
				return () => this.CreateErrorBlock(ex);
			}
		}

		private Func<UIElement> RenderImage(PixelInformation Pixels, Graph Graph, object[] States)
		{
			byte[] Bin = Pixels.EncodeAsPng();
			BitmapImage BitmapImage = new();

			using (MemoryStream ms = new(Bin))
			{
				BitmapImage.BeginInit();
				BitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				BitmapImage.StreamSource = ms;
				BitmapImage.EndInit();
			}

			BitmapImage.Freeze();       // Allows the GUI thread to show it.

			return () => this.CreateImageBlock(BitmapImage, Bin, Pixels.Width, Pixels.Height, Graph, States);
		}

		/// <summary>
		/// Shows a result below the script. Has to be called from the GUI thread.
		/// </summary>
		/// <param name="ScriptBlock">Block showing the script.</param>
		/// <param name="PreviewBlock">Block showing a preview of the result, if any. It is replaced by the result.</param>
		/// <param name="CreateBlock">Method that creates the block showing the result.</param>
		/// <returns>Block showing the result.</returns>
		private UIElement ShowResult(TextBlock ScriptBlock, UIElement PreviewBlock, Func<UIElement> CreateBlock)
		{
			UIElement ResultBlock;

			try
			{
				ResultBlock = CreateBlock();
			}
			catch (Exception ex)
			{
				ResultBlock = this.CreateErrorBlock(ex);
			}

			if (PreviewBlock is not null)
				this.HistoryPanel.Children.Remove(PreviewBlock);

			this.AddBlocks(this.HistoryPanel.Children.IndexOf(ScriptBlock) + 1, ResultBlock);

			return ResultBlock;
		}

		public static MarkdownSettings GetMarkdownSettings()
		{
			return new MarkdownSettings(null, false);
		}

		public static XamlSettings GetXamlSettings()
		{
			return new XamlSettings()
			{
				TableCellRowBackgroundColor1 = "#20404040",
				TableCellRowBackgroundColor2 = "#10808080"
			};
		}

		private TextBlock CreateErrorBlock(Exception ex)
		{
			ex = Log.UnnestException(ex);

			if (ex is AggregateException ex2)
			{
				StringBuilder sb = new();

				foreach (Exception ex3 in ex2.InnerExceptions)
				{
					if (sb.Length > 0)
						sb.AppendLine();

					sb.Append(ex3.Message);
				}

				return this.CreateTextBlock(sb.ToString(), Colors.Red, FontWeights.Bold);
			}
			else
				return this.CreateTextBlock(ex.Message, Colors.Red, FontWeights.Bold);
		}

		private TextBlock CreateTextBlock(string s, Color cl, FontWeight FontWeight)
		{
			TextBlock TextBlock = new()
			{
				Text = s,
				FontFamily = new FontFamily("Courier New"),
				Foreground = new SolidColorBrush(cl),
				TextWrapping = TextWrapping.Wrap,
				FontWeight = FontWeight
			};

			TextBlock.PreviewMouseDown += this.TextBlock_PreviewMouseDown;

			return TextBlock;
		}

		private void AddBlocks(int Index, params UIElement[] Blocks)
		{
			bool AtEnd = this.HistoryScrollViewer.VerticalOffset >= this.HistoryScrollViewer.ScrollableHeight - 1;

			foreach (UIElement Block in Blocks)
				this.HistoryPanel.Children.Insert(Index++, Block);

			if (AtEnd)
				this.HistoryScrollViewer.ScrollToBottom();      // Otherwise, the user is viewing earlier results.
		}

		private void TextBlock_PreviewMouseDown(object Sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			this.Input.Text = ((TextBlock)Sender).Text;
			this.Input.SelectAll();
			this.Input.Focus();
		}

		private Image CreateImageBlock(BitmapImage BitmapImage, byte[] Bin, int Width, int Height, Graph Graph, object[] States)
		{
			Image ImageBlock = new()
			{
				Source = BitmapImage,
				Width = Width,
				Height = Height,
				Tag = new Tuple<byte[], int, int, Graph, object[]>(Bin, Width, Height, Graph, States)
			};

			ImageBlock.PreviewMouseDown += this.ImageBlock_PreviewMouseDown;

			return ImageBlock;
		}

		private void ImageBlock_PreviewMouseDown(object Sender, MouseButtonEventArgs e)
		{
			Image ImageBlock = (Image)Sender;

			e.Handled = true;

			if (e.ChangedButton == MouseButton.Left)
			{
				Point P = e.GetPosition(ImageBlock);
				string Script;

				if (ImageBlock.Tag is Tuple<byte[], int, int, Graph, object[]> Image && Image.Item4 is not null && Image.Item5 is not null)
				{
					double X = ((double)P.X) * Image.Item2 / ImageBlock.ActualWidth;
					double Y = ((double)P.Y) * Image.Item3 / ImageBlock.ActualHeight;

					Script = Image.Item4.GetBitmapClickScript(X, Y, Image.Item5);
				}
				else
					Script = "[" + P.X.ToString() + "," + P.Y.ToString() + "]";

				this.Input.Text = Script;
				this.ExecuteButton_Click(this, e);
			}
			else if (e.ChangedButton == MouseButton.Right)
			{
				BitmapImage Image = (BitmapImage)ImageBlock.Source;

				SaveFileDialog Dialog = new()
				{
					Title = "Save Image",
					DefaultExt = ImageCodec.FileExtensionPng,
					Filter = "PNG files (*.png)|*.png|All Image files (*.bmp, *.gif, *.jpg, *.jpeg, *.png, *.tif, *.tiff)|*.bmp;*.gif;*.jpg;*.jpeg;*.png;*.tif;*.tiff|All files (*.*)|*.*",
					OverwritePrompt = true
				};

				bool? Result = Dialog.ShowDialog(this);
				if (Result.HasValue && Result.Value)
				{
					string Extension = System.IO.Path.GetExtension(Dialog.FileName).ToLower();
					if (Extension.StartsWith('.'))
						Extension = Extension[1..];

					BitmapEncoder Encoder = Extension switch
					{
						ImageCodec.FileExtensionJpg or "jpeg" => new JpegBitmapEncoder(),
						ImageCodec.FileExtensionBmp => new BmpBitmapEncoder(),
						ImageCodec.FileExtensionGif => new GifBitmapEncoder(),
						ImageCodec.FileExtensionTiff or "tiff" => new TiffBitmapEncoder(),
						_ => new PngBitmapEncoder(),
					};

					try
					{
						Encoder.Frames.Add(BitmapFrame.Create(Image));

						using FileStream File = new(Dialog.FileName, System.IO.FileMode.Create);
						Encoder.Save(File);
					}
					catch (Exception ex)
					{
						ex = Log.UnnestException(ex);
						MessageBox.Show(this, ex.Message, "Unable to save image.", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
		}

		/// <summary>
		/// Shows printed text. The method can be called from any thread. Text is collected, and shown about 100 ms later, so the GUI
		/// is not updated once for every text printed. If text is printed faster than it can be shown, the script has to wait.
		/// </summary>
		/// <param name="Output">Text to show.</param>
		internal void Print(string Output)
		{
			lock (this.pendingOutput)
			{
				while (this.pendingOutput.Count >= maxPendingOutput && !this.Dispatcher.CheckAccess())
					Monitor.Wait(this.pendingOutput);

				this.pendingOutput.Add(Output);

				if (this.outputUpdatePending)
					return;

				this.outputUpdatePending = true;
			}

			Task.Delay(100).ContinueWith((_) =>
				this.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.ShowPendingOutput)), TaskScheduler.Default);
		}

		private void ShowPendingOutput()
		{
			string[] Output;

			lock (this.pendingOutput)
			{
				Output = [.. this.pendingOutput];
				this.pendingOutput.Clear();
				this.outputUpdatePending = false;

				Monitor.PulseAll(this.pendingOutput);
			}

			if (Output.Length > 0)
			{
				this.AddBlocks(this.HistoryPanel.Children.Count,
					Array.ConvertAll(Output, (s) => this.CreateTextBlock(s, Colors.Blue, FontWeights.Normal)));
			}
		}

		[SupportedOSPlatform("windows")]
		private void Window_Loaded(object Sender, RoutedEventArgs e)
		{
			object Value;

			try
			{
				Value = Registry.GetValue(registryKey, "WindowLeft", (int)this.Left);
				if (Value is not null && Value is int L)
					this.Left = L;

				Value = Registry.GetValue(registryKey, "WindowTop", (int)this.Top);
				if (Value is not null && Value is int T)
					this.Top = T;

				Value = Registry.GetValue(registryKey, "WindowWidth", (int)this.Width);
				if (Value is not null && Value is int W)
					this.Width = W;

				Value = Registry.GetValue(registryKey, "WindowHeight", (int)this.Height);
				if (Value is not null && Value is int H)
					this.Height = H;

				Value = Registry.GetValue(registryKey, "WindowState", this.WindowState.ToString());
				if (Value is not null && Value is string s)
					this.WindowState = (WindowState)Enum.Parse(typeof(WindowState), s);
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				MessageBox.Show(this, ex.Message, "Unable to load values from registry.", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		[SupportedOSPlatform("windows")]
		private void Window_Closing(object Sender, System.ComponentModel.CancelEventArgs e)
		{
			// A minimized or maximized window does not have the size it is given when it is restored.

			Rect Bounds = this.WindowState == WindowState.Normal ? new Rect(this.Left, this.Top, this.Width, this.Height) : this.RestoreBounds;
			WindowState State = this.WindowState == WindowState.Minimized ? WindowState.Normal : this.WindowState;

			Registry.SetValue(registryKey, "WindowLeft", (int)Bounds.Left, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowTop", (int)Bounds.Top, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowWidth", (int)Bounds.Width, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowHeight", (int)Bounds.Height, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowState", State.ToString(), RegistryValueKind.String);

			// Modules, including the database, are stopped by another thread, as the GUI thread waits for them.

			Task.Run(Stop).Wait(10000);
		}

		private static async Task Stop()
		{
			try
			{
				await Types.StopAllModules();
				await Log.TerminateAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}
	}
}
