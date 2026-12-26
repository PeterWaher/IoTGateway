UserVariable: User
Privilege: Admin.Data.Database
Login: /Login.md

<fieldset>
<legend>MongoDB Settings</legend>

<p>
<label for="HostName">Host Name:</label> (Leave empty if on local machine)  
<input id="HostName" name="HostName" type="text" value="{{Settings:=Config.DatabasePluginSettings;HtmlAttributeEncode(Settings.Host)}}"/>
</p>

<p>
<label for="PortNumber">Port number:</label>  
<input id="PortNumber" name="PortNumber" type="number" min="1" max="65535" value="{{Settings.Port}}" style="max-width:20em"/>
</p>

<p>
<input id="UseTls" name="UseTls" type="checkbox" {{Settings.UseTls ? "checked" : ""}}/>
<label for="UseTls">Use an encrypted connection (TLS)</label>
</p>

<p>
<label for="DatabaseName">Database Name:</label>  
<input id="DatabaseName" name="DatabaseName" type="text" required value="{{HtmlAttributeEncode(Settings.Database)}}"/>
</p>

<p>
<label for="DefaultCollection">Default Collection:</label>  
<input id="DefaultCollection" name="DefaultCollection" type="text" required value="{{HtmlAttributeEncode(Settings.DefaultCollection)}}"/>
</p>

<p>
<label for="UserName">User Name:</label>  
<input id="UserName" name="UserName" type="text" value="{{HtmlAttributeEncode(Settings.UserName)}}"/>
</p>

<p>
<label for="Password">Password:</label>  
<input id="Password" name="Password" type="password" value="{{HtmlAttributeEncode(Settings.Password)}}"/>
</p>

<p>
<label for="EncryptionKey">Encryption Key:</label> (Leave empty to generate a new key)  
<input id="EncryptionKey" name="EncryptionKey" type="text" autocomplete="off" value="{{HtmlAttributeEncode(Settings.EncryptionKey)}}"/>
</p>

</fieldset>