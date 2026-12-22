function FormDataStoreHandler()
{
	const SESSION_STORAGE_NAME = "events_form_data";
	let enabled = true;
	let includeDisabled = false;
	let includeHidden = true;

	function GenerateQuerySelector(element)
	{
		let idPart = "";
		const attribs = {};
		const tagName = element.tagName;

		if (element.id != "")
			idPart = `#${element.id}`;
		if (element.name)
			attribs["name"] = element.name;

		if (element.getAttribute("type") === "radio")
			attribs["value"] = element.value

		const attribsString = Object.entries(attribs).map(([attribName, value]) => `[${attribName}="${CSS.escape(value)}"]`).join("");

		return tagName + attribsString + idPart;
	}

	function GetDataInputElements()
	{
		const formElements = [];

		let baseQuerySelection = ":not([data-refresh-nosave])";

		if (!includeDisabled)
			baseQuerySelection += ":not([disabled])";
		if (!includeHidden)
			baseQuerySelection += ":not([hidden])";

		const inputs = Array.from(document.querySelectorAll("input:not([type=file])" + baseQuerySelection));
		const textareas = Array.from(document.querySelectorAll("textarea" + baseQuerySelection));
		const selections = Array.from(document.querySelectorAll("select" + baseQuerySelection));

		const all = [
			...inputs.map(input =>
			{
				const type = input.getAttribute("type");

				return {
					querySelector: GenerateQuerySelector(input),
					value: type !== "radio" && type !== "checkbox" ? input.value : input.checked
				};
			}),
			...[...textareas, ...selections].map(input =>
			({
				querySelector: GenerateQuerySelector(input),
				value: input.value
			})
			)
		];

		all.forEach(element =>
		{
			const querySelector = element.querySelector;
			switch (document.querySelectorAll(querySelector).length)
			{
				case 0:
					console.warn(`malfunctional query selector "${querySelector}"`);
					break;
				case 1:
					formElements.push(element);
					break;
				default:
					console.warn(`query selector not unique "${querySelector}"`);
			}
		});

		return formElements;
	}

	function SetValue(element, value)
	{
		switch (element.tagName)
		{
			case "SELECT":
			case "TEXTAREA":
				element.value = value;
				break;
			case "INPUT":
				const type = element.getAttribute("type");
				if (type === "checkbox" || type === "radio")
					element.checked = value;
				else
					element.value = value;
				break;
		}
	}

	function Save()
	{
		if (!enabled)
			return;

		const dataInputElements = GetDataInputElements();

		sessionStorage.setItem(SESSION_STORAGE_NAME, JSON.stringify(dataInputElements));
	}

	function Load()
	{
		if (!enabled)
			return;

		const string = sessionStorage.getItem(SESSION_STORAGE_NAME);
		let json;
		try { json = JSON.parse(string); } catch (e) { json = null; }

		if (json)
		{
			json.forEach(entry =>
			{
				const querySelector = entry.querySelector;
				const value = entry.value;

				const applicableElements = document.querySelectorAll(querySelector);

				switch (applicableElements.length)
				{
					case 0:
						console.warn(`no such element found "${querySelector}"}`);
						break;
					case 1:
						SetValue(applicableElements[0], value);
						break;
					default:
						console.warn(`query selector not unique "${querySelector}"}`);
				}
			});
		}
	}

	function Clear()
	{
		sessionStorage.removeItem(SESSION_STORAGE_NAME);
	}

	return {
		get enabled() { return enabled; },
		set enabled(value) { enabled = value; },

		get includeDisabled() { return includeDisabled; },
		set includeDisabled(value) { includeDisabled = value; },

		get includeHidden() { return includeHidden; },
		set includeHidden(value) { includeHidden = value; },

		Save,
		Load,
		Clear,
	};
}

function CheckEvents(TabID)
{
	try
	{
		if ("WebSocket" in window)
		{
			CheckEventsWS(TabID);
			return;
		}
	}
	catch (e)
	{
		// Try fallback mechanism
	}

	CheckEventsXHTTP(TabID);
}

function FindNeuronDomain()
{
	var Meta = document.getElementsByTagName('meta');
	var c = Meta.length;
	var i;

	for (i = 0; i < c; i++)
	{
		var Name = Meta[i].getAttribute("name");
		if (Name && Name.toLowerCase() == "neuron")
		{
			var Domain = Meta[i].getAttribute("content");

			if (Domain)
				return Domain;
			else
				break;
		}
	}

	return window.location.host;
}

function CheckEventsWS(TabID)
{
	var Location = window.location;
	var Uri;

	if (Location.protocol === "https:")
		Uri = "wss:";
	else
		Uri = "ws:";

	Uri += "//" + FindNeuronDomain() + "/ClientEventsWS";

	console.log("Connecting to server for client events using Websocket.");

	var EventSocket = new WebSocket(Uri, ["ls"]);
	var PingTimer = null;
	var ResumeTimer = null;
	var Deferred = null;
	var Opened = false;
	var Registered = false;
	var Closed = false;

	function Register()
	{
		EventSocket.send(JSON.stringify({
			"cmd": "Register",
			"tabId": TabID,
			"location": window.location.href
		}));

		Registered = true;
	}

	function Unregister()
	{
		if (Registered && EventSocket.readyState === WebSocket.OPEN)
		{
			console.log("Unregistering Tab.");

			EventSocket.send(JSON.stringify({
				"cmd": "Unregister"
			}));
		}

		Registered = false;
	}

	function RemoveListeners()
	{
		window.removeEventListener("beforeunload", PageLeaving);
		window.removeEventListener("pagehide", PageHidden);
		document.removeEventListener("visibilitychange", VisibilityChanged);
	}

	function Reconnect()
	{
		RemoveListeners();

		if (EventCheckingEnabled)
		{
			if (Opened)
			{
				// Events pushed while disconnected are queued by the server, and delivered
				// to the page when it has been reloaded.

				PageOutOfSync = true;
				CheckEventsWS(TabID);
			}
			else
				CheckEventsXHTTP(TabID);
		}
	}

	function ConnectionLost()
	{
		if (Closed)
			return;

		Closed = true;
		Registered = false;

		if (PingTimer)
		{
			window.clearInterval(PingTimer);
			PingTimer = null;
		}

		if (!ResumeTimer)	// While leaving the page, reconnection waits until it is known that the page remains.
			Reconnect();
	}

	async function Start()
	{
		if (PageOutOfSync)
		{
			console.log("Websocket reopened. Reloading page to synchronize content.");

			await ClearCacheAsync(null);
			Reload(null);
			return;
		}

		console.log("Websocket opened. Registring Tab for client events: " + TabID);

		Register();

		if (Deferred)
		{
			// Events received while the page was being left, before the server received the
			// request to unregister the Tab.

			var Events = Deferred;
			Deferred = null;

			for (var Event of Events)
				EvaluateEvent(Event);
		}

		if (!PingTimer)
		{
			PingTimer = window.setInterval(function ()
			{
				if (EventSocket.readyState === WebSocket.OPEN)
				{
					if (Registered)
					{
						console.log("Ping");

						EventSocket.send(JSON.stringify({
							"cmd": "Ping"
						}));
					}
				}
				else
					ConnectionLost();
			}, 10000);
		}
	}

	function PageLeaving()
	{
		if (Closed || ResumeTimer)
			return;

		// Events pushed while the next page loads are queued by the server, and delivered to
		// the next page. If the page remains (for instance if a file is downloaded, or if the
		// navigation is cancelled), client events are resumed.

		Unregister();

		ResumeTimer = window.setTimeout(async function ()
		{
			ResumeTimer = null;

			if (Closed)
				Reconnect();
			else if (EventSocket.readyState === WebSocket.OPEN)
			{
				console.log("Page remains. Resuming client events.");
				await Start();
			}
		}, 10000);
	}

	function PageHidden()
	{
		console.log("Unloading page.");

		EventCheckingEnabled = false;
		Closed = true;

		if (PingTimer)
		{
			window.clearInterval(PingTimer);
			PingTimer = null;
		}

		if (ResumeTimer)
		{
			window.clearTimeout(ResumeTimer);
			ResumeTimer = null;
		}

		RemoveListeners();
		Unregister();

		if (EventSocket.readyState === WebSocket.OPEN)
			EventSocket.close(1000, "Page closed.");
	}

	function VisibilityChanged()
	{
		if (document.visibilityState === "visible" && Registered &&
			EventSocket.readyState === WebSocket.OPEN)
		{
			// Timers of hidden pages may be throttled. Registering the Tab again makes
			// sure the server has not lost track of it while pings were delayed.

			console.log("Page visible. Registering Tab again.");
			Register();
		}
	}

	EventSocket.onopen = async function ()
	{
		Opened = true;

		if (Closed)
			EventSocket.close(1000, "Page closed.");
		else if (!ResumeTimer)	// If the page is being left, the connection is used only if the page remains.
			await Start();
	};

	window.addEventListener("beforeunload", PageLeaving);
	window.addEventListener("pagehide", PageHidden);
	document.addEventListener("visibilitychange", VisibilityChanged);

	EventSocket.onmessage = async function (event)
	{
		if (PageOutOfSync)
		{
			console.log("Reloading page to synchronize content.");

			await ClearCacheAsync(null);
			Reload(null);
			return;
		}

		var Event;
		var s = event.data;
		if (s === "" || s === null)
			return;

		try
		{
			Event = JSON.parse(s);
		}
		catch (e)
		{
			console.log(e);
			console.log(s);
		}

		if (Closed)
			return;		// Page closed.

		if (ResumeTimer)
		{
			// Page is being left. Events are processed only if the page remains, so that they
			// do not interfere with the navigation.

			if (!Deferred)
				Deferred = [];

			Deferred.push(Event);
			return;
		}

		EvaluateEvent(Event);
	};

	EventSocket.onerror = function ()
	{
		console.log("Connection error.");
		ConnectionLost();
	};

	EventSocket.onclose = function ()
	{
		console.log("Connection closed.");
		ConnectionLost();
	};
}

function CheckEventsXHTTP(TabID)
{
	var xhttp = new XMLHttpRequest();
	var ResumeTimer = null;
	var Stopped = false;

	function SendRequest()
	{
		Stopped = false;

		xhttp.open("POST", "/ClientEvents", true);
		xhttp.setRequestHeader("Content-Type", "text/plain");
		xhttp.setRequestHeader("X-TabID", TabID);

		if (PageOutOfSync)
			xhttp.setRequestHeader("X-PageOutOfSync", "1");	// Server responds directly, and keeps queued events for the reloaded page.

		xhttp.send(window.location.href);
	}

	function StopRequest()
	{
		Stopped = true;
		xhttp.abort();
	}

	function PageLeaving()
	{
		if (!EventCheckingEnabled || ResumeTimer)
			return;

		// The pending request is stopped, so that events pushed while the next page loads are
		// queued by the server, and delivered to the next page. If the page remains (for
		// instance if a file is downloaded, or if the navigation is cancelled), client events
		// are resumed.

		console.log("Pausing client events.");

		StopRequest();

		ResumeTimer = window.setTimeout(function ()
		{
			ResumeTimer = null;

			if (EventCheckingEnabled)
			{
				console.log("Page remains. Resuming client events.");
				SendRequest();
			}
		}, 10000);
	}

	function PageHidden()
	{
		console.log("Unloading page.");

		EventCheckingEnabled = false;

		if (ResumeTimer)
		{
			window.clearTimeout(ResumeTimer);
			ResumeTimer = null;
		}

		window.removeEventListener("beforeunload", PageLeaving);
		window.removeEventListener("pagehide", PageHidden);

		StopRequest();
	}

	xhttp.onreadystatechange = async function ()
	{
		if (xhttp.readyState === 4)
		{
			if (Stopped)
				return;		// Request stopped while the page is being left.

			if (xhttp.status === 200)
			{
				if (PageOutOfSync)
				{
					console.log("Reloading page to synchronize content.");

					await ClearCacheAsync(null);
					Reload(null);
					return;
				}

				var Events;
				var i, c;

				try
				{
					var s = xhttp.responseText;

					if (s && s !== "")
					{
						try
						{
							Events = JSON.parse(s);
						}
						catch (e)
						{
							console.log(e);
							console.log(s);
						}

						if (Events)
						{
							c = Events.length;
							for (i = 0; i < c; i++)
								EvaluateEvent(Events[i]);
						}
					}
				}
				finally
				{
					if (EventCheckingEnabled && !ResumeTimer)	// While leaving the page, requests are resumed only if the page remains.
					{
						console.log("Ping");
						SendRequest();
					}
				}
			}
			else
			{
				ShowError(xhttp);

				if (EventCheckingEnabled)
				{
					window.setTimeout(function ()
					{
						console.log("Reconnecting");

						PageOutOfSync = true;

						if (EventCheckingEnabled && !ResumeTimer)
							SendRequest();
					}, 5000);
				}
			}
		};
	};

	window.addEventListener("beforeunload", PageLeaving);
	window.addEventListener("pagehide", PageHidden);

	EventCheckingEnabled = true;

	console.log("Connecting to server for client events using XML/HTTP-Request.");

	SendRequest();
}

function EvaluateEvent(Event)
{
	if (PendingEvents)
	{
		PendingEvents.push(Event);
		return;
	}

	if (Event && Event.type.match(/^[a-zA-Z0-9]+(\.[a-zA-Z0-9]+)*$/g))
	{
		try
		{
			console.log(Event.type);
			eval(Event.type + "(Event.data)");
		}
		catch (e)
		{
			console.log(e);
		}
	}
}

function CloseEvents()
{
	console.log("Stopping event reception.");
	EventCheckingEnabled = false;
}

function ShowError(xhttp)
{
	console.log("Error received: " + xhttp.responseText);

	if (xhttp.responseText.length > 0 && typeof Popup !== "undefined" && Popup)
		Popup.Alert(xhttp.responseText);
}

function CreateGUID()
{
	function Segment()
	{
		return Math.floor((1 + Math.random()) * 0x10000).toString(16).substring(1);
	}

	return Segment() + Segment() + '-' + Segment() + '-' + Segment() + '-' + Segment() + '-' + Segment() + Segment() + Segment();
}

function NOP(Data)
{
}

async function ClearCacheAsync(Data)
{
	try
	{
		console.log("Clearing cache.");

		var Keys = await caches.keys();
		var Tasks = Keys.map(Key => caches.delete(Key));

		await Promise.all(Tasks);

		console.log("Cache has been cleared.");
	}
	catch (e)
	{
		console.log(e);
	}
}

function Reload(Data)
{
	ClearReloadTimer();
	try
	{
		FormDataStore.Save();
	}
	catch (e)
	{
		console.log(e);
	}

	window.location.reload(false);
}

function ClearReloadTimer()
{
	if (ReloadTimer)
	{
		window.clearTimeout(ReloadTimer);
		ReloadTimer = null;
	}
}

function SetReloadTimer()
{
	ClearReloadTimer();
	ReloadTimer = window.setTimeout(async function ()
	{
		await ClearCacheAsync();
		Reload(null);
	}, 3000);
}

function OpenUrl(Url)
{
	window.open(Url, "_blank");
}

function EndsWith(String, Suffix)
{
	var c = String.length;
	var d = Suffix.length;

	if (c < d)
		return false;

	return String.substring(c - d, c) === Suffix;
}

function CheckServerInstance(ID)
{
	if (ServerID === "")
		ServerID = ID;
	else if (ServerID !== ID)
		Reload(null);
}

function POST(Content, Resource)
{
	if (Resource === undefined)
		Resource = window.location.href;

	var xhttp = new XMLHttpRequest();
	xhttp.onreadystatechange = function ()
	{
		if (xhttp.readyState === 4)
		{
			if (xhttp.status === 200)
			{
				var s = xhttp.responseText;
				var i = s.indexOf("<body>");
				var j = s.indexOf("</body>");

				if (i >= 0 && j >= i)
				{
					s = s.substring(i + 6, j);
					document.body.innerHTML = s;
				}
			}
			else
				ShowError(xhttp);
		};
	};

	xhttp.open("POST", Resource, true);
	xhttp.setRequestHeader("Content-Type", "application/json");
	xhttp.send(JSON.stringify({ "tab": TabID, "data": Content }));
}

function LoadContent(Id)
{
	if (ContentQueue === null)
	{
		ContentQueue = [];

		var xhttp = new XMLHttpRequest();
		xhttp.onreadystatechange = function ()
		{
			if (xhttp.readyState === 4)
			{
				if (xhttp.status === 200)
				{
					console.log("Received asynchronous content " + Id);

					var Div = document.getElementById("id" + Id);
					if (Div)
						SetDynamicHtml(Div, xhttp.responseText);

					if (xhttp.getResponseHeader("X-More") === "1")
					{
						console.log("Loading more asynchronous content from " + Id);
						xhttp.open("GET", "/ClientEvents/" + Id, true);
						xhttp.send();
						return;
					}
				}
				else
				{
					console.log("Unable to receive asynchronous content " + Id);
					ShowError(xhttp);
				}

				if (ContentQueue.length === 0)
				{
					console.log("Loading of asynchronous content completed.");
					ContentQueue = null;
				}
				else
				{
					Id = ContentQueue.shift();
					console.log("Loading asynchronous content " + Id);
					xhttp.open("GET", "/ClientEvents/" + Id, true);
					xhttp.send();
				}
			};
		};

		console.log("Loading asynchronous content " + Id);
		xhttp.open("GET", "/ClientEvents/" + Id, true);
		xhttp.send();
	}
	else
	{
		console.log("Queueing loading of asynchronous content " + Id);
		ContentQueue.push(Id);
	}
}

function SetDynamicHtml(ParentElement, Html)
{
	var Script = [];
	var HtmlLower = Html.toLocaleLowerCase();
	var i = HtmlLower.indexOf("<script");

	while (i >= 0)
	{
		var j = HtmlLower.indexOf("</script>", i + 7);
		if (j < 0)
			break;

		Script.push(Html.substring(i + 8, j));

		Html = Html.substring(0, i) + Html.substring(j + 9);
		HtmlLower = HtmlLower.substring(0, i) + HtmlLower.substring(j + 9);

		i = HtmlLower.indexOf("<script", i);
	}

	ParentElement.innerHTML = Html;

	var c = Script.length;

	for (i = 0; i < c; i++)
	{
		try
		{
			eval(Script[i]);
		}
		catch (e)
		{
			console.log(e);
		}
	}
}

async function CallServer(Resource, RequestPayload, Language)
{
	var Request = new Promise((SetResult, SetException) =>
	{
		var xhttp = new XMLHttpRequest();
		xhttp.onreadystatechange = function ()
		{
			if (xhttp.readyState == 4)
			{
				var Response = xhttp.responseText;

				if (xhttp.status === 200)
				{
					Response = JSON.parse(Response);
					SetResult(Response);
				}
				else
				{
					var Error =
					{
						"message": Response,
						"statusCode": xhttp.status,
						"statusMessage": xhttp.statusText
					};

					SetException(Error);
				}

				delete xhttp;
			}
		};

		if (RequestPayload)
		{
			xhttp.open("POST", Resource, true);

			if (!(RequestPayload instanceof FormData))
				xhttp.setRequestHeader("Content-Type", "application/json");
		}
		else
			xhttp.open("GET", Resource, true);

		xhttp.setRequestHeader("Accept", "application/json");
		xhttp.setRequestHeader("X-TabID", TabID);

		if (Language)
			xhttp.setRequestHeader("Accept-Language", Language);

		if (RequestPayload instanceof FormData)
			xhttp.send(RequestPayload);
		else
			xhttp.send(JSON.stringify(RequestPayload));
	});

	return await Request;
}

var ContentQueue = null;
var TabID;
var ServerID = "";
var EventCheckingEnabled = true;
var PageOutOfSync = false;
var ReloadTimer = null;

try
{
	if (window.name.length === 36)
		TabID = window.name;
	else
		TabID = window.name = CreateGUID();
}
catch (e)
{
	TabID = CreateGUID();
}

var PendingEvents = null;
if (document.readyState === "loading")
{
	PendingEvents = [];
	document.addEventListener("DOMContentLoaded", function ()
	{
		window.setTimeout(function ()
		{
			var Events = PendingEvents;
			PendingEvents = null;
			for (var Event of Events)
				EvaluateEvent(Event);
		}, 0);
	}, { once: true });
}

CheckEvents(TabID);

window.addEventListener("pageshow", async function (Event)
{
	if (Event.persisted)
	{
		// Page restored from the back/forward cache. Its connection for client events was
		// closed when the page was hidden.

		console.log("Page restored. Reloading page to synchronize content.");

		await ClearCacheAsync(null);
		Reload(null);
	}
});

window.FormDataStore = window.FormDataStore || FormDataStoreHandler();

window.addEventListener("load", () =>
{
	FormDataStore.Load();
	FormDataStore.Clear();
}); 