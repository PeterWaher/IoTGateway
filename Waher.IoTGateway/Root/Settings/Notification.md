Title: Notification Settings
Description: Allows the user to configure notification settings.
Date: 2019-01-12
Author: Peter Waher
Master: {{(Configuring:=Waher.IoTGateway.Gateway.Configuring) ? "Master.md" : "/Master.md"}}
JavaScript: /Events.js
JavaScript: /Settings/Notification.js
JavaScript: /Settings/Next.js
CSS: /Settings/Config.cssx
UserVariable: User
Privilege: Admin.Communication.Notification
Login: /Login.md

========================================================================

Notifications
===================

When important events occur in the application, notifications can be sent to one or more addresses. If you want to enable this feature,
enter one or more addresses below to which notifications will be sent.

<form>
<fieldset>
<legend>Notification Settings</legend>

<p>
<label for="NotificationAddresses">Send notifications to: (One XMPP{{if Waher.IoTGateway.Setup.XmppConfiguration.Instance.Mail then ]] or eMail[[}} address per row)</label>  
<textarea id="NotificationAddresses" name="NotificationAddresses" autofocus rows="10" title="Notifications will be sent to these addresses.">{{
ConfigClass:=Waher.IoTGateway.Setup.NotificationConfiguration;
Config:=ConfigClass.Instance;
foreach Address in Config.Addresses do ]]((Replace(Address,"</textarea>","</textarea >","i") ))
[[}}</textarea>
</p>

<p>
<label for="NotificationUrls">Call the following Web Hooks: (One URL per row)</label>  
<textarea id="NotificationUrls" name="NotificationUrls" rows="10" title="Notifications will be posted to these URLs.">{{
foreach Url in Config.Urls do ]]((Replace(Url,"</textarea>","</textarea >","i") ))
[[}}</textarea>
</p>

<p>Press the Test button to send a test-notification to the notification addresses.</p>
<p id="TestError" class="error" style="display:none">Unable to send a notification. Please verify the addresses, and try again.</p>
<p id="NextMessage" class="message" style="display:none">Notification sent. Please check that they are received properly.
{{if Waher.IoTGateway.Setup.XmppConfiguration.Instance.Mail then ]]
(You might need to check the spam folder.)
[[}}
</p>

<button type='button' onclick='TestAddresses(true,false)'>Test</button>
{{if Configuring then ]]
<button id='NextButton' type='button' onclick='TestAddresses(false,true)'>Next</button>
[[ else ]]
<button id='NextButton' type='button' onclick='TestAddresses(false,false)'>OK</button>
[[;}}

</fieldset>
</form>
