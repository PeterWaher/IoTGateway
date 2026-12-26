using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Runtime.Inventory;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Represents pages and script, i.e. files that the server executes when they are accessed. If such a file is
	/// executed, <see cref="Executed"/> is added in front of its contents.
	/// </summary>
	public class TestPage : IContentDecoder, IContentConverter
	{
		public const string ContentType = "text/x-test-page";
		public const string FileExtension = "testpage";
		public const string Executed = "Executed: ";

		public TestPage()
		{
		}

		public string[] ContentTypes => [ContentType];
		public string[] FileExtensions => [FileExtension];
		public string[] FromContentTypes => [ContentType];
		public string[] ToContentTypes => ["text/html"];
		public Grade ConversionGrade => Grade.Excellent;

		public bool TryGetContentType(string FileExtension, out string ContentType)
		{
			bool Result = string.Equals(FileExtension, TestPage.FileExtension, StringComparison.OrdinalIgnoreCase);
			ContentType = Result ? TestPage.ContentType : string.Empty;
			return Result;
		}

		public bool TryGetFileExtension(string ContentType, out string FileExtension)
		{
			bool Result = string.Equals(ContentType, TestPage.ContentType, StringComparison.OrdinalIgnoreCase);
			FileExtension = Result ? TestPage.FileExtension : string.Empty;
			return Result;
		}

		public bool Decodes(string ContentType, out Grade Grade)
		{
			Grade = ContentType == TestPage.ContentType ? Grade.Excellent : Grade.NotAtAll;
			return Grade != Grade.NotAtAll;
		}

		public Task<ContentResponse> DecodeAsync(string ContentType, byte[] Data, Encoding Encoding,
			KeyValuePair<string, string>[] Fields, Uri BaseUri, ICodecProgress Progress)
		{
			return Task.FromResult(new ContentResponse(ContentType, Encoding.UTF8.GetString(Data), Data));
		}

		public async Task<bool> ConvertAsync(ConversionState State)
		{
			await State.To.WriteAsync(Encoding.UTF8.GetBytes(Executed));
			await State.From.CopyToAsync(State.To);

			return true;
		}
	}
}
