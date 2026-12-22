Title: Database Settings
Description: Allows the user to configure database settings.
Date: 2019-02-15
Author: Peter Waher
Master: {{(Configuring:=Waher.IoTGateway.Gateway.Configuring) ? "Master.md" : "/Master.md"}}
JavaScript: /Events.js
JavaScript: /Settings/Database.js
JavaScript: /Settings/Next.js
CSS: /Settings/Config.cssx
UserVariable: User
Privilege: Admin.Data.Database
Login: /Login.md

========================================================================

Database
===================

The following options  let you decide where data is to be stored. For simple installations, a local database might be sufficient. For
clustered services requireing a shared data source, a remote database is required. Consider the options and select the alternative that 
best suits your needs.

<form id="SettingsForm" name="SettingsForm">
<fieldset>
<legend>Database Settings</legend>

{{Config:=Waher.IoTGateway.Setup.DatabaseConfiguration.Instance;
k:=0;
foreach PluginType in Waher.Runtime.Inventory.Types.GetTypesImplementingInterface(Waher.IoTGateway.Setup.Databases.IDatabasePlugin) do
(
	Plugin:=Create(PluginType);
	Title:=Plugin.Name(Language);
	]]<p>
<input name="Plugin" id="Plugin((k))" type="radio" value="((FN:=String(PluginType) ))" onclick="SelectDatabase(this);"((Config.DatabasePluginName=FN ? " checked" : ""))/>
<label for="Plugin((k++))">((MarkdownEncode(Title) ))</label>
</p>
[[;
)}}

<div id="PluginSettings">
{{if (HasSettings:=!empty(Resource:=Config.DatabasePlugin?.SettingsResource)) then
(
	Root:=Waher.IoTGateway.Gateway.RootFolder;
	if (Resource.StartsWith("/")) then
		Resource:=Resource.Substring(1);
	FileName:=System.IO.Path.Combine(Root,Resource);
	]]
((LoadMarkdown(FileName);))
[[
)}}
</div>

<p id="Fail" class="error" style="display:none">Unable to connect to database. Check settings and try again.</p>
<p id="Ok" class="message" style="display:none">Database connection successful. Press the {{Configuring?"Next button to save settings and continue":"OK button to save settings"}}.</p>
<p id="Restart" class="error" style="display:none">You will need to restart the service or computer before the changes come into effect.</p>

<p>
<button id="TestButton" type='button' onclick='TestSettings(false,false)' style='display:{{HasSettings?"inline":"none"}}'>Test</button>
{{if Configuring then ]]
<button id='NextButton' type='button' onclick='TestSettings(true,true)' style='display:((Config.Step>0?"inline":"none"))'>Next</button>
[[ else ]]
<button id='NextButton' type='button' onclick='TestSettings(true,false)' style='display:((Config.Step>0?"inline":"none"))'>OK</button>
[[}}
</p>

</fieldset>
</form>

