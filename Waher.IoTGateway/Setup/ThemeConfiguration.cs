using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Xsl;
using Waher.Events;
using Waher.IoTGateway.ScriptExtensions.Constants;
using Waher.Networking.HTTP;
using Waher.Persistence;
using Waher.Persistence.Attributes;
using Waher.Runtime.Language;
using Waher.Runtime.Settings;
using Waher.Content.Xml;

namespace Waher.IoTGateway.Setup
{
	/// <summary>
	/// Theme Configuration
	/// </summary>
	public class ThemeConfiguration : SystemMultiStepConfiguration
	{
		/// <summary>
		/// Is included in the ETag values of files. Change it to make browsers load all files again. They keep a file as long as its ETag value is
		/// the same, also if it was incomplete when they received it, which could happen in previous versions.
		/// </summary>
		private const string ETagVersion = "1";

		private readonly static Dictionary<string, ThemeDefinition> themeDefinitions = new Dictionary<string, ThemeDefinition>();
		private static ThemeConfiguration instance = null;
		private HttpResource setTheme = null;

		private string themeId = string.Empty;
		private Dictionary<string, object> themeIdByAlternativeHost;

		/// <summary>
		/// Theme Configuration
		/// </summary>
		public ThemeConfiguration()
			: base()
		{
		}

		/// <summary>
		/// Current instance of configuration.
		/// </summary>
		public static ThemeConfiguration Instance => instance;

		/// <summary>
		/// ID of Selected theme
		/// </summary>
		[DefaultValueStringEmpty]
		public string ThemeId
		{
			get => this.themeId;
			set => this.themeId = value;
		}

		/// <summary>
		/// Gets the Theme ID that corresponds to a host.
		/// </summary>
		/// <param name="HostReference">Host reference.</param>
		/// <returns>Theme ID corresponding to host.</returns>
		public string GetThemeId(IHostReference HostReference)
		{
			string Host = DomainSettings.IsAlternativeDomain(HostReference.Host);
			if (string.IsNullOrEmpty(Host))
				return this.themeId;
			else
				return Theme.GetTheme(Host)?.Id ?? this.themeId;
		}

		/// <summary>
		/// Resource to be redirected to, to perform the configuration.
		/// </summary>
		public override string Resource => "/Settings/Theme.md";

		/// <summary>
		/// Priority of the setting. Configurations are sorted in ascending order.
		/// </summary>
		public override int Priority => 500;

		/// <summary>
		/// Gets a title for the system configuration.
		/// </summary>
		/// <param name="Language">Current language.</param>
		/// <returns>Title string</returns>
		public override Task<string> Title(Runtime.Language.Language Language)
		{
			return Language.GetStringAsync(typeof(Gateway), 5, "Theme");
		}

		/// <summary>
		/// Is called during startup to configure the system.
		/// </summary>
		public override Task ConfigureSystem()
		{
			if (!string.IsNullOrEmpty(this.themeId) && themeDefinitions.TryGetValue(this.themeId, out ThemeDefinition Def))
				Theme.CurrentTheme = Def;

			// TODO: GraphViz, PlantUml, LayoutXml for alternative domains.

			return Task.CompletedTask;
		}

		/// <summary>
		/// Sets the static instance of the configuration.
		/// </summary>
		/// <param name="Configuration">Configuration object</param>
		public override void SetStaticInstance(ISystemConfiguration Configuration)
		{
			instance = Configuration as ThemeConfiguration;
		}

		private void CheckLoaded()
		{
			if (themeDefinitions.Count > 0)
				return;

			string ThemesFolder = Path.Combine(Gateway.AppDataFolder, "Root", "Themes");
			if (!Directory.Exists(ThemesFolder))
				return;

			XmlSchema Schema = XSL.LoadSchema(typeof(Gateway).Namespace + ".Schema.Theme.xsd", typeof(Gateway).Assembly);
			ThemeDefinition Def;

			foreach (string FileName in Directory.GetFiles(ThemesFolder, "*.xml", SearchOption.AllDirectories))
			{
				try
				{
					XmlDocument Doc = XML.LoadFromFile(FileName, true);

					XSL.Validate(FileName, Doc, "Theme", "http://waher.se/Schema/Theme.xsd", Schema);

					Def = new ThemeDefinition(Doc);
					themeDefinitions[Def.Id] = Def;
				}
				catch (Exception ex)
				{
					Log.Exception(ex, FileName);
					continue;
				}
			}
		}

		/// <summary>
		/// Initializes the setup object.
		/// </summary>
		/// <param name="WebServer">Current Web Server object.</param>
		public override async Task InitSetup(HttpServer WebServer)
		{
			await base.InitSetup(WebServer);

			await this.UpdateETagSalt(WebServer);

			this.CheckLoaded();

			bool Update = false;

			if (!string.IsNullOrEmpty(this.themeId) && !themeDefinitions.ContainsKey(this.themeId))
			{
				this.themeId = string.Empty;
				this.Step = 0;
				this.Completed = DateTime.MinValue;
				this.Complete = false;

				Update = true;
			}

			if (string.IsNullOrEmpty(this.themeId) && themeDefinitions.Count == 1)
			{
				foreach (ThemeDefinition Def2 in themeDefinitions.Values)
				{
					this.themeId = Def2.Id;

					await this.MakeCompleted();
					Update = false;

					break;
				}
			}

			if (Update)
			{
				this.Updated = DateTime.Now;
				await Database.Update(this);
			}

			if (!string.IsNullOrEmpty(this.themeId) && themeDefinitions.TryGetValue(this.themeId, out ThemeDefinition Def))
				Theme.CurrentTheme = Def;
			else if (themeDefinitions.TryGetValue("CactusRose", out Def))
				Theme.CurrentTheme = Def;
			else
			{
				foreach (ThemeDefinition Def2 in themeDefinitions.Values)
				{
					Theme.CurrentTheme = Def2;
					break;
				}
			}

			this.themeIdByAlternativeHost = new Dictionary<string, object>(StringComparer.InvariantCultureIgnoreCase);
			foreach (KeyValuePair<string, object> P in await HostSettings.GetHostValuesAsync("ThemeId"))
				this.themeIdByAlternativeHost[P.Key] = P.Value;

			foreach (KeyValuePair<string, object> P in this.themeIdByAlternativeHost)
			{
				if (P.Value is string ThemeId && themeDefinitions.TryGetValue(ThemeId, out Def))
					Theme.SetTheme(P.Key, Def);
			}

			this.setTheme = WebServer.Register("/Settings/SetTheme", null, this.SetTheme, true, false, true);
		}

		private Task UpdateETagSalt(HttpServer WebServer)
		{
			return WebServer.SetETagSalt(this.Updated.Ticks.ToString() + "." + ETagVersion);
		}

		/// <summary>
		/// Unregisters the setup object.
		/// </summary>
		/// <param name="WebServer">Current Web Server object.</param>
		public override Task UnregisterSetup(HttpServer WebServer)
		{
			WebServer.Unregister(this.setTheme);

			return base.UnregisterSetup(WebServer);
		}

		/// <summary>
		/// Minimum required privilege for a user to be allowed to change the configuration defined by the class.
		/// </summary>
		protected override string ConfigPrivilege => "Admin.Presentation.Theme";

		private async Task SetTheme(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string ThemeId))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			string TabID = Request.Header["X-TabID"];
			if (string.IsNullOrEmpty(TabID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			if (!themeDefinitions.TryGetValue(ThemeId, out ThemeDefinition Def))
			{
				await Response.SendResponse(new NotFoundException("Theme not found: " + ThemeId));
				return;
			}

			string Host = DomainSettings.IsAlternativeDomain(Request.Host);
			if (string.IsNullOrEmpty(Host))
			{
				Theme.CurrentTheme = Def;

				this.themeId = Def.Id;

				if (this.Step <= 0)
					this.Step = 1;
			}
			else
			{
				lock (this.themeIdByAlternativeHost)
				{
					this.themeIdByAlternativeHost[Host] = Def;
				}

				await HostSettings.SetAsync(Host.ToLower(), "ThemeId", Def.Id);

				Theme.SetTheme(Host, Def);

				// TODO: GraphViz, PlantUml, LayoutXml colors.
			}

			this.Updated = DateTime.Now;
			await Database.Update(this);

			await this.UpdateETagSalt(Gateway.HttpServer);

			await ClientEvents.PushEvent(new string[] { TabID }, "ThemeOk", JSON.Encode(new KeyValuePair<string, object>[]
			{
				new KeyValuePair<string, object>("themeId", Def.Id),
				new KeyValuePair<string, object>("cssUrl", Def.CSSX),
			}, false), true, "User");

			// Other tabs are reloaded, as they can contain theme-dependent content apart from
			// their style sheets.

			await ClientEvents.PushEvent(GetOtherTabIDs(TabID, Def), "Reload", string.Empty);

			Response.StatusCode = 200;
			Response.StatusMessage = "OK";
		}

		/// <summary>
		/// Gets the Tab IDs of other open tabs, that display pages using a given theme.
		/// </summary>
		/// <param name="TabID">Tab ID of the tab where the theme was selected.</param>
		/// <param name="Definition">Theme definition.</param>
		/// <returns>Tab IDs</returns>
		private static string[] GetOtherTabIDs(string TabID, ThemeDefinition Definition)
		{
			List<string> Result = new List<string>();

			foreach (string TabID2 in ClientEvents.GetTabIDs())
			{
				if (TabID2 == TabID)
					continue;

				Uri Uri = ClientEvents.GetTabIDInformation(TabID2)?.Uri;
				if (Uri is null)
					continue;

				string Host = DomainSettings.IsAlternativeDomain(Uri.Host);
				ThemeDefinition Def = string.IsNullOrEmpty(Host) ? Theme.CurrentTheme : Theme.GetTheme(Host);

				if (Def == Definition)
					Result.Add(TabID2);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Gets available theme definitions.
		/// </summary>
		/// <returns>Array of theme definitions.</returns>
		public static ThemeDefinition[] GetDefinitions()
		{
			ThemeDefinition[] Result = new ThemeDefinition[themeDefinitions.Count];
			themeDefinitions.Values.CopyTo(Result, 0);

			Array.Sort(Result, (t1, t2) => t1.Title.CompareTo(t2.Title));

			return Result;
		}

		/// <summary>
		/// Tries to get the theme definition, given its ID.
		/// </summary>
		/// <param name="ThemeId">Theme ID</param>
		/// <param name="Definition">Definition if found.</param>
		/// <returns>If a theme with the corresponding ID was found.</returns>
		public static bool TryGetTheme(string ThemeId, out ThemeDefinition Definition)
		{
			return themeDefinitions.TryGetValue(ThemeId, out Definition);
		}

		/// <summary>
		/// ID of theme to use.
		/// </summary>
		public const string GATEWAY_THEME_ID = nameof(GATEWAY_THEME_ID);

		/// <summary>
		/// Environment configuration by configuring values available in environment variables.
		/// </summary>
		/// <returns>If the configuration was changed, and can be considered completed.</returns>
		public override Task<bool> EnvironmentConfiguration()
		{
			string Value = Environment.GetEnvironmentVariable(GATEWAY_THEME_ID);
			if (string.IsNullOrEmpty(Value))
				return Task.FromResult(false);

			this.CheckLoaded();

			if (!themeDefinitions.ContainsKey(Value))
			{
				this.LogEnvironmentError("Theme not found.", GATEWAY_THEME_ID, Value);
				return Task.FromResult(false);
			}

			this.themeId = Value;

			return Task.FromResult(true);
		}

	}
}
