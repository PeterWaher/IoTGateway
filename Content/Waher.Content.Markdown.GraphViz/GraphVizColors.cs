using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SkiaSharp;
using Waher.Script.Graphs;
using Waher.Script.Graphs.Functions.Colors;

namespace Waher.Content.Markdown.GraphViz
{
	/// <summary>
	/// Adds default colors to a graph, so that its lines and texts can be seen in the current theme. GraphViz makes them
	/// black otherwise. The colors are added to the graph itself, not provided as command-line arguments, as such arguments
	/// override default colors defined in the graph.
	/// </summary>
	internal class GraphVizColors
	{
		private static readonly Regex tokens = new Regex(
			@"(?'Comment'//[^\n]*|#[^\n]*|/\*.*?(\*/|\z))" +
			@"|""(?'Value'([^""\\]|\\(.|\z))*)(""|\z)" +									// String
			@"|(?'Value'<((?'Open'<)|(?'-Open'>)|[^<>])*((?(Open)(?!))>|\z))" +				// HTML
			@"|->|--" +																		// Edge operators
			@"|(?'Value'-?[\w.]+)" +														// Name or number
			@"|\S",																			// Separators
			RegexOptions.Singleline | RegexOptions.ExplicitCapture | RegexOptions.Compiled);

		private static readonly Regex filledStyles = new Regex(@"\b(filled|striped|wedged|radial)\b", RegexOptions.Singleline | RegexOptions.Compiled);

		private readonly List<KeyValuePair<int, Func<string>>> insertions = new List<KeyValuePair<int, Func<string>>>();
		private readonly Dictionary<string, Attributes> nodes = new Dictionary<string, Attributes>();
		private readonly List<Scope> groups = new List<Scope>();
		private readonly ResultType type;
		private readonly string textColor;
		private readonly SKColor pageColor = SKColors.White;
		private readonly bool drawsGroups;

		private GraphVizColors(string Language, ResultType Type, string TextColor, string PageColor)
		{
			this.type = Type;
			this.textColor = TextColor;

			if (!string.IsNullOrEmpty(PageColor) && Graph.TryConvertToColor(PageColor, out SKColor Color))
				this.pageColor = Color;

			switch (Language.ToLower())
			{
				case "sfdp":
				case "twopi":
				case "circo":
					this.drawsGroups = false;
					break;

				default:
					this.drawsGroups = true;
					break;
			}
		}

		/// <summary>
		/// Adds default colors to a graph. No rows are added, to keep row numbers in error messages.
		/// </summary>
		/// <param name="GraphText">Text representation of the graph.</param>
		/// <param name="Language">GraphViz program that will draw the graph.</param>
		/// <param name="Type">Type of result the program will generate.</param>
		/// <param name="TextColor">Color of text.</param>
		/// <param name="PageColor">Color of the page the graph is displayed on. Can be null, if not known.</param>
		/// <returns>Text representation of the graph, including default colors.</returns>
		public static string AddDefaultColors(string GraphText, string Language, ResultType Type, string TextColor, string PageColor)
		{
			GraphVizColors Colors = new GraphVizColors(Language, Type, TextColor, PageColor);
			StringBuilder sb = new StringBuilder();
			int Position = 0;

			Colors.Parse(GraphText);

			foreach (KeyValuePair<int, Func<string>> Insertion in Colors.insertions)
			{
				sb.Append(GraphText, Position, Insertion.Key - Position);
				sb.Append(Insertion.Value());
				Position = Insertion.Key;
			}

			sb.Append(GraphText, Position, GraphText.Length - Position);

			return sb.ToString();
		}

		/// <summary>
		/// Finds where colors need to be inserted.
		/// </summary>
		/// <param name="GraphText">Text representation of the graph.</param>
		private void Parse(string GraphText)
		{
			List<Match> Tokens = new List<Match>();
			Scope Scope = null;
			Attributes List = null;
			string Subgraph = string.Empty;
			string Element = null;
			bool IsEdge = false;
			bool IsNode = false;
			int ListStart = 0;
			int i, c;

			foreach (Match M in tokens.Matches(GraphText))
			{
				if (!M.Groups["Comment"].Success)
					Tokens.Add(M);
			}

			for (i = 0, c = Tokens.Count; i < c; i++)
			{
				string Token = Tokens[i].Value;
				string Previous = i > 0 ? Tokens[i - 1].Value : string.Empty;
				int End = Tokens[i].Index + Tokens[i].Length;

				if (Scope is null && Token != "{")
					continue;

				if (Tokens[i].Groups["Value"].Success && i < c - 2 && Tokens[i + 1].Value == "=")
				{
					(List ?? Scope.Groups).Set(Tokens[i].Groups["Value"].Value, Tokens[i + 2].Groups["Value"].Value);
					i += 2;
					continue;
				}

				if (!(List is null) && Token != "]")
					continue;

				switch (Token.ToLower())
				{
					case "subgraph":
						if (i < c - 1 && Tokens[i + 1].Groups["Value"].Success)
							Subgraph = Tokens[++i].Groups["Value"].Value;
						break;

					case "{":
						Scope = new Scope(Scope, this.drawsGroups && Subgraph.StartsWith("cluster", StringComparison.Ordinal), IsEdge);
						Subgraph = string.Empty;
						Element = null;
						IsEdge = false;

						if (Scope.Parent is null)
							this.Insert(End, this.GetGraphColors);
						else if (Scope.Group == Scope)
							this.AddGroup(End, Scope);
						break;

					case "}":
						IsEdge = Scope.IsEdge;
						Element = null;
						Scope = Scope.Parent;

						if (Scope is null)
							return;
						break;

					case "graph":
					case "node":
					case "edge":
						Element = Token.ToLower();
						IsEdge = false;
						break;

					case "->":
					case "--":
						IsEdge = true;
						break;

					case "[":
						ListStart = End;
						IsNode = false;

						if (IsEdge || Element is null)
							List = new Attributes();
						else if (Element == "graph")
							List = Scope.Groups;
						else if (Element == "edge")
							List = Scope.Edges;
						else
						{
							List = Element == "node" ? Scope.Nodes : this.nodes[Element];
							IsNode = true;
						}
						break;

					case "]":
						if (IsNode)
							this.SetTextColor(ListStart, List);

						List = null;
						IsNode = false;
						break;

					default:
						if (Tokens[i].Groups["Value"].Success && Previous != ":" && Previous != "+")
						{
							if (Previous != "->" && Previous != "--" && Previous != ",")
								IsEdge = false;

							Element = Token;
							this.AddNode(Token, Scope);
						}
						break;
				}
			}
		}

		/// <summary>
		/// Inserts text into the graph.
		/// </summary>
		/// <param name="Position">Where to insert the text.</param>
		/// <param name="GetText">Method returning the text. It is called when the entire graph has been parsed, as attributes
		/// defined at the end of a group affect how the entire group is drawn.</param>
		private void Insert(int Position, Func<string> GetText)
		{
			this.insertions.Add(new KeyValuePair<int, Func<string>>(Position, GetText));
		}

		/// <summary>
		/// Adds a node, or a reference to a node.
		/// </summary>
		/// <param name="Name">Name of node, as written in the graph.</param>
		/// <param name="Scope">Current scope.</param>
		private void AddNode(string Name, Scope Scope)
		{
			if (!this.nodes.TryGetValue(Name, out Attributes Node))
				this.nodes[Name] = Scope.Nodes.Clone();
			else if (!(Scope.Group is null) && !Scope.Group.Contains(Node.Group))
			{
				Node.Group = Scope.Group;

				if (Node.FontColor is null && Node.TextColor is null)
					Scope.Group.OtherNodes.Add(Name);
			}
		}

		/// <summary>
		/// Adds a group of nodes, drawn as a box surrounding the nodes.
		/// </summary>
		/// <param name="Position">Where the contents of the group starts.</param>
		/// <param name="Group">Group</param>
		private void AddGroup(int Position, Scope Group)
		{
			string Format = string.Empty;

			if (Group.Groups.FontColor is null)
				Format += " fontcolor={0};";

			if (Group.Nodes.FontColor is null && Group.Nodes.TextColor is null)
				Format += " node [fontcolor={0}];";

			if (Group.Edges.FontColor is null)
				Format += " edge [fontcolor={0}];";

			this.groups.Add(Group);
			this.Insert(Position, () => this.GetGroupColors(Group, Format));
		}

		/// <summary>
		/// Sets the color of the text in a node, or nodes, if the graph does not define it.
		/// </summary>
		/// <param name="Position">Where the attribute list starts.</param>
		/// <param name="Node">Attributes of node, or default attributes of nodes, including the attributes in the list.</param>
		private void SetTextColor(int Position, Attributes Node)
		{
			string Color = this.GetTextColor(Node.Fill);

			if (Node.FontColor is null && Color != Node.TextColor)
			{
				Scope Group = Node.Group;

				Node.TextColor = Color;
				this.Insert(Position, () => "fontcolor=" + Quote(Color ?? this.GetTextColor(Group)) + ", ");
			}
		}

		/// <summary>
		/// Gets the default colors of the graph.
		/// </summary>
		/// <returns>Statements to insert into the graph.</returns>
		private string GetGraphColors()
		{
			string TextColor = "fontcolor=" + Quote(this.textColor) + "];";
			string LineColor = "color=" + Quote(this.GetLineColor()) + ", ";
			string NodeColor = LineColor;

			foreach (Attributes Node in this.nodes.Values)
			{
				if (Node.Filled && !Node.HasColor)
				{
					NodeColor = string.Empty;   // Without a color of its own, the node would be filled using the line color.
					break;
				}
			}

			return " graph [" + LineColor + TextColor + " node [" + NodeColor + TextColor + " edge [" + LineColor + TextColor;
		}

		/// <summary>
		/// Gets the default colors of a group.
		/// </summary>
		/// <param name="Group">Group</param>
		/// <param name="Format">Statements setting the text color, where the graph does not define it.</param>
		/// <returns>Statements to insert into the group.</returns>
		private string GetGroupColors(Scope Group, string Format)
		{
			StringBuilder sb = new StringBuilder();
			string Color = this.GetTextColor(Group);

			if (Group.Groups.Filled && !Group.Groups.HasColor)	// Would be filled using the line color otherwise.
				sb.Append(" color=" + Quote(Group.Groups.Fill) + ";");

			if (Color != this.GetTextColor(Group.Parent.Group))
			{
				Color = Quote(Color);
				sb.Append(string.Format(Format, Color));

				foreach (string Name in Group.OtherNodes)
					sb.Append(" " + Name + " [fontcolor=" + Color + "];");
			}

			return sb.ToString();
		}

		/// <summary>
		/// Gets the default color of lines.
		/// </summary>
		/// <returns>Color of lines.</returns>
		private string GetLineColor()
		{
			if (IsDark(this.pageColor) && Graph.TryConvertToColor(this.textColor, out SKColor Color))
			{
				SKColor MiddleTone = Blend.BlendColors(this.pageColor, Color, 0.4);

				foreach (Scope Group in this.groups)
				{
					if (Group.Groups.Fill is null)
						continue;

					SKColor Fill = this.GetFillColor(Group.Groups.Fill);

					// Lines crossing a light group on a dark page must be visible on both.

					if (GetContrast(Fill, MiddleTone) > GetContrast(Fill, Color))
						return Graph.ToRGBAStyle(MiddleTone);
				}
			}

			return this.textColor;
		}

		/// <summary>
		/// Gets the default color of text in a group.
		/// </summary>
		/// <param name="Group">Group, or null if text is not in a group.</param>
		/// <returns>Color of text.</returns>
		private string GetTextColor(Scope Group)
		{
			return this.GetTextColor(Group?.Groups.Fill) ?? this.textColor;
		}

		/// <summary>
		/// Gets the default color of text in a filled box.
		/// </summary>
		/// <param name="Fill">Fill color, or null if the box is not filled.</param>
		/// <returns>Color of text, or null if the box is not filled.</returns>
		private string GetTextColor(string Fill)
		{
			if (Fill is null)
				return null;
			else
				return IsDark(this.GetFillColor(Fill)) ? "white" : "black";
		}

		/// <summary>
		/// Gets a fill color, as displayed on the page.
		/// </summary>
		/// <param name="Fill">Fill color, as defined in the graph.</param>
		/// <returns>Color. If not recognized, white is returned, as GraphViz uses black text if no color is specified.</returns>
		private SKColor GetFillColor(string Fill)
		{
			if (this.type == ResultType.Png && Fill.ToLower() == "green")
				return SKColors.Lime;   // In images, GraphViz uses a lighter green than web browsers do.
			else if (!Graph.TryConvertToColor(Fill, out SKColor Color))
				return SKColors.White;
			else if (Color.Alpha < 255)
				return Blend.BlendColors(this.pageColor, Color.WithAlpha(255), Color.Alpha / 255.0);
			else
				return Color;
		}

		/// <summary>
		/// Checks if a color is dark, i.e. if white text is easier to read than black text, on top of it.
		/// </summary>
		/// <param name="Color">Color</param>
		/// <returns>If the color is dark.</returns>
		private static bool IsDark(SKColor Color)
		{
			return GetContrast(Color, SKColors.White) > GetContrast(Color, SKColors.Black);
		}

		/// <summary>
		/// Gets the contrast ratio between two colors.
		/// </summary>
		/// <param name="Color1">Color 1</param>
		/// <param name="Color2">Color 2</param>
		/// <returns>Contrast ratio, between 1 (same luminance) and 21 (black and white).</returns>
		private static double GetContrast(SKColor Color1, SKColor Color2)
		{
			double L1 = GetLuminance(Color1);
			double L2 = GetLuminance(Color2);

			return (Math.Max(L1, L2) + 0.05) / (Math.Min(L1, L2) + 0.05);
		}

		private static double GetLuminance(SKColor Color)
		{
			return
				0.2126 * Math.Pow(Color.Red / 255.0, 2.2) +
				0.7152 * Math.Pow(Color.Green / 255.0, 2.2) +
				0.0722 * Math.Pow(Color.Blue / 255.0, 2.2);
		}

		private static string Quote(string Value)
		{
			return "\"" + Value.Replace("\"", "\\\"") + "\"";
		}

		/// <summary>
		/// Color attributes of a node or a group, or default attributes of nodes, edges or groups. Attributes that are not
		/// defined are null.
		/// </summary>
		private class Attributes
		{
			public Scope Group = null;          // Group in which nodes are drawn.
			public string Color = null;
			public string FillColor = null;
			public string BackgroundColor = null;
			public string FontColor = null;     // As defined in the graph.
			public string TextColor = null;     // As inserted into the graph. Null = same as text outside of the node.
			public bool Filled = false;
			public bool IsSubgraph = false;

			public bool HasColor => !(this.Color is null) || !(this.FillColor is null);

			/// <summary>
			/// Color behind the text, or null if not filled.
			/// </summary>
			public string Fill
			{
				get
				{
					if (this.Filled)
						return this.FillColor ?? this.Color ?? this.BackgroundColor ?? "lightgrey";
					else
						return this.BackgroundColor;
				}
			}

			public Attributes Clone()
			{
				return (Attributes)this.MemberwiseClone();
			}

			public void Set(string Name, string Value)
			{
				if (string.IsNullOrEmpty(Value))
					Value = null;

				switch (Name)
				{
					case "color":
						this.Color = Value;
						break;

					case "fillcolor":
						this.FillColor = Value;
						break;

					case "fontcolor":
						this.FontColor = Value;
						break;

					case "style":
						this.Filled = !(Value is null) && filledStyles.IsMatch(Value);
						break;

					case "bgcolor":
						if (this.IsSubgraph)    // The theme defines the background color of the graph itself.
							this.BackgroundColor = Value;
						break;
				}
			}
		}

		/// <summary>
		/// A graph or a subgraph. New subgraphs and nodes get the default attributes defined so far in the scope they are
		/// created in.
		/// </summary>
		private class Scope
		{
			public readonly Scope Parent;
			public readonly Scope Group;        // Innermost group containing the contents of the scope, or null if none.
			public readonly bool IsEdge;        // If the scope is part of a statement defining edges.
			public readonly Attributes Nodes;
			public readonly Attributes Edges;
			public readonly Attributes Groups;  // Attributes of the scope itself, and default attributes of its subgraphs.
			public readonly List<string> OtherNodes = new List<string>();   // Nodes first used outside of the group.

			public Scope(Scope Parent, bool IsGroup, bool IsEdge)
			{
				this.Parent = Parent;
				this.Group = IsGroup ? this : Parent?.Group;
				this.IsEdge = IsEdge;
				this.Nodes = Parent?.Nodes.Clone() ?? new Attributes();
				this.Edges = Parent?.Edges.Clone() ?? new Attributes();
				this.Groups = Parent?.Groups.Clone() ?? new Attributes();
				this.Nodes.Group = this.Group;
				this.Groups.IsSubgraph = !(Parent is null);
			}

			public bool Contains(Scope Group)
			{
				while (!(Group is null) && Group != this)
					Group = Group.Parent.Group;

				return Group == this;
			}
		}
	}
}
