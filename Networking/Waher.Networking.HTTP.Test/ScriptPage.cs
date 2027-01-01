using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Runtime.Inventory;
using Waher.Script;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Represents pages that consist of script. When such a page is accessed, the script is executed in the session of the client, and the
	/// result is returned.
	/// </summary>
	public class ScriptPage : IContentDecoder, IContentConverter
	{
		public const string ContentType = "text/x-script-page";
		public const string FileExtension = "scriptpage";

		public ScriptPage()
		{
		}

		public string[] ContentTypes => [ContentType];
		public string[] FileExtensions => [FileExtension];
		public string[] FromContentTypes => [ContentType];
		public string[] ToContentTypes => ["text/html"];
		public Grade ConversionGrade => Grade.Excellent;

		public bool TryGetContentType(string FileExtension, out string ContentType)
		{
			bool Result = string.Equals(FileExtension, ScriptPage.FileExtension, StringComparison.OrdinalIgnoreCase);
			ContentType = Result ? ScriptPage.ContentType : string.Empty;
			return Result;
		}

		public bool TryGetFileExtension(string ContentType, out string FileExtension)
		{
			bool Result = string.Equals(ContentType, ScriptPage.ContentType, StringComparison.OrdinalIgnoreCase);
			FileExtension = Result ? ScriptPage.FileExtension : string.Empty;
			return Result;
		}

		public bool Decodes(string ContentType, out Grade Grade)
		{
			Grade = ContentType == ScriptPage.ContentType ? Grade.Excellent : Grade.NotAtAll;
			return Grade != Grade.NotAtAll;
		}

		public Task<ContentResponse> DecodeAsync(string ContentType, byte[] Data, Encoding Encoding,
			KeyValuePair<string, string>[] Fields, Uri BaseUri, ICodecProgress Progress)
		{
			return Task.FromResult(new ContentResponse(ContentType, Encoding.UTF8.GetString(Data), Data));
		}

		public async Task<bool> ConvertAsync(ConversionState State)
		{
			using StreamReader Reader = new(State.From);
			Expression Script = new(await Reader.ReadToEndAsync());
			object Result = await Script.EvaluateAsync(State.Session);

			await State.To.WriteAsync(Result as byte[] ?? Encoding.UTF8.GetBytes(Result?.ToString() ?? string.Empty));

			return true;
		}
	}
}
