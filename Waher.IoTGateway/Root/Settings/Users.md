Title: Users
Description: Displays available users
Date: 2021-01-27
Author: Peter Waher
Master: /Master.md
JavaScript: Users.js
JavaScript: /Settings/Next.js
JavaScript: /TargetBlank.js
JavaScript: /Events.js
CSS: /Settings/Config.cssx
Cache-Control: max-age=0, no-cache, no-store
UserVariable: User
Privilege: Admin.Security.Users
Login: /Login.md

========================================================================

Users
===================

Following table displays available users, and the corresponding roles they have.

<table>
<thead>
<tr>
<th>User</th>
<th>Role\(s)</th>
<th>Meta-data</th>
<th>Actions</th>
</tr>
</thead>
<tbody>
{{
Users:=select * from Waher.Security.Users.User order by UserName;
foreach Item in Users do
(
	]]<tr><td><a target="_blank" href="User.md?UserId=((UrlEncode(Item.UserName) ))"><code>((MarkdownEncode(Item.UserName) ))</code></a></td><td>[[;
	
	foreach RoleId in Item.RoleIds do
		]]<code>((MarkdownEncode(RoleId) ))</code><br/>[[;
		
	]]</td><td>[[;
	
	if exists(Item.MetaData) then
	(
		foreach Tag in Item.MetaData do
			]]<code>((MarkdownEncode(Tag.Name) ))</code> = <code>((MarkdownEncode(Tag.Value) ))</code><br/>[[;
	);
	
	]]</td><td>
<button type="button" class="negButtonSm" onclick="DeleteUser('((HtmlAttributeEncode(Str(Item.UserName ?? "").Replace("\\","\\\\").Replace("'","\\'") ) ))')">Delete</button>
</td></tr>
[[;
)
}}
</tbody>
</table>

<button type="button" class="posButton" onclick="OpenPage('User.md?Add=1')">Add</button>
