Title: Remote Endpoint {{Str(EP).Replace("\r"," ").Replace("\n"," ")}}
Description: Page containing information about a specific remote endpoint.
Date: 2020-05-26
Author: Peter Waher
Copyright: /Copyright.md
Master: /Master.md
JavaScript: RemoteEndpoint.js
JavaScript: /Events.js
UserVariable: User
Login: /Login.md
Privilege: Admin.Communication.Endpoints
Parameter: EP

================================================================================================================================

Endpoint details
===================

| {{Obj:=Waher.IoTGateway.Gateway.LoginAuditor.GetAnnotatedStateObject(EP);
MarkdownEncode((Obj?.Endpoint)??(NotFound("Endpoint not found in database: "+EP)))}}             ||
|:--------------------------------|:----------------------------------------------|
| Created:                        | {{MarkdownEncode(Obj.Created.ToString())}}    |
| Last Protocol:                  | {{MarkdownEncode(Obj.LastProtocol)}}          |
| Last Failed:                    | {{Obj.LastFailed}}                            |
| Blocked:                        | {{Obj.Blocked ? "✔" : "✗"}}                 |
| Reason:                         | {{MarkdownEncode(Obj.Reason)}}                |
| City:                           | {{MarkdownEncode(Obj.City)}}                  |
| Region:                         | {{MarkdownEncode(Obj.Region)}}                |
| Country:                        | {{MarkdownEncode(Obj.Country)}}               |
| Country Code:                   | {{MarkdownEncode(Obj.Code)}}                  |
| Flag:                           | {{(Obj.Flag ?? "") like ":[\\w\\-]+:" ? Obj.Flag : ""}} |

<button type="button" onclick="ClearStatus('{{HtmlAttributeEncode(Str(EP ?? "").Replace("\\","\\\\").Replace("'","\\'"))}}')" title="Clear block and state status from endpoint.">Clear Status</button>

<fieldset>
<legend>WHOIS Information</legend>

```base64
{{Base64Encode(Utf8Encode(Obj.WhoIs ?? ""))}}
```

</fieldset>