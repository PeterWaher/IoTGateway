Title: Roles
Description: Displays available roles
Date: 2021-01-27
Author: Peter Waher
Master: /Master.md
JavaScript: Roles.js
JavaScript: /Settings/Next.js
JavaScript: /TargetBlank.js
JavaScript: /Events.js
CSS: /Settings/Config.cssx
Cache-Control: max-age=0, no-cache, no-store
UserVariable: User
Privilege: Admin.Security.Roles
Login: /Login.md

========================================================================

Roles
===================

Following table displays available roles, and the corresponding privileges they provide.

<table>
<thead>
<tr>
<th>Role</th>
<th>Description</th>
<th>Privileges</th>
<th>Actions</th>
</tr>
</thead>
<tbody>
{{
Roles:=select * from Waher.Security.Users.Role order by Id;
foreach Role in Roles do
(
	]]<tr><td><a target="_blank" href="Role.md?RoleId=((UrlEncode(Role.Id) ))"><code>((MarkdownEncode(Role.Id) ))</code></a></td><td>

((MarkdownEncode(Role.Description) ))

</td><td>

[[;

	foreach Privilege in Role.Privileges do
	(
		if Privilege.Include then ]]+[[ else ]]-[[;
		]]<code>((MarkdownEncode(Privilege.Expression) ))</code>  
[[
	);

	]]

</td><td>
<button type="button" class="negButtonSm" onclick="DeleteRole('((HtmlAttributeEncode(Str(Role.Id ?? "").Replace("\\","\\\\").Replace("'","\\'") ) ))')">Delete</button>
</td></tr>
[[;
)
}}
</tbody>
</table>

<button type="button" class="posButton" onclick="OpenPage('Role.md?Add=1')">Add</button>
