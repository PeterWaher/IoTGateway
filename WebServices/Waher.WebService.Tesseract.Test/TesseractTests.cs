using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Images;
using Waher.Events;
using Waher.Events.Console;
using Waher.Networking.HTTP;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;
using Waher.Security.JWS;
using Waher.Security.JWT;

namespace Waher.WebService.Tesseract.Test
{
	[TestClass]
	public class TesseractTests
	{
		[AssemblyInitialize]
		public static async Task AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(TesseractTests).Assembly,
				typeof(InternetContent).Assembly,
				typeof(ImageCodec).Assembly,
				typeof(JwtFactory).Assembly, 
				typeof(JwsAlgorithm).Assembly);

			Log.Register(new ConsoleEventSink());

			await Types.StartAllModules(10000);
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			await Types.StopAllModules();
		}

		[TestMethod]
		public async Task Test_001_DetectService()
		{
			TesseractApi Api = new();

			await Api.Start();
			try
			{
				Assert.IsFalse(string.IsNullOrEmpty(Api.ExecutablePath), "Executable path not found.");
			}
			finally
			{
				await Api.Stop();
			}
		}

		[TestMethod]
		[DataRow("100_pass2-uto.jpg", null, "eng")]
		[DataRow("MRZ.jpg", PageSegmentationMode.SingleUniformBlockOfText, "mrz")]
		public async Task Test_002_OcrImage(string FileName, PageSegmentationMode? Mode, string Language)
		{
			byte[] Bin = await Runtime.IO.Files.ReadAllBytesAsync(Path.Combine("Data", FileName));
			string ContentType = InternetContent.GetContentType(Path.GetExtension(FileName));
			TesseractApi Api = new();

			await Api.Start();
			try
			{
				string Text = await Api.PerformOcr(Bin, ContentType, Mode, Language);

				Assert.IsFalse(string.IsNullOrEmpty(Text), "Unable to perform OCR.");
				ConsoleOut.WriteLine(Text);
			}
			finally
			{
				await Api.Stop();
			}
		}

		[TestMethod]
		[DataRow("100_pass2-uto.jpg", null, "eng")]
		[DataRow("MRZ.jpg", PageSegmentationMode.SingleUniformBlockOfText, "mrz")]
		public async Task Test_003_ApiTests(string FileName, PageSegmentationMode? Mode, string Language)
		{
			byte[] Bin = await Runtime.IO.Files.ReadAllBytesAsync(Path.Combine("Data", FileName));
			string ContentType = InternetContent.GetContentType(Path.GetExtension(FileName));
			TesseractApi Api = new();

			using JwtFactory Factory = JwtFactory.CreateHmacSha256("test");
			Types.SetModuleParameter("JWT", Factory);

			string Token = Factory.Create();

			using HttpServer WebServer = new(8081);
			WebServer.Register(new ApiResource(Api, new JwtAuthentication("Test", null, Factory)));

			await Api.Start();
			try
			{
				Uri Uri = new("http://localhost:8081/Tesseract/Api");
				using HttpClient HttpClient = new();
				using HttpRequestMessage Request = new()
				{
					RequestUri = Uri,
					Method = HttpMethod.Post,
					Content = new ByteArrayContent(Bin)
				};

				Request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(ContentType);
				Request.Headers.Add("X-LANGUAGE", Language);

				if (Mode.HasValue)
					Request.Headers.Add("X-PSM", Mode.Value.ToString());

				Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);

				HttpResponseMessage Response = await HttpClient.SendAsync(Request);
				Response.EnsureSuccessStatusCode();

				Bin = await Response.Content.ReadAsByteArrayAsync();
				ContentType = Response.Content.Headers.ContentType.ToString();

				ContentResponse Obj = await InternetContent.DecodeAsync(ContentType, Bin, Uri);
				Obj.AssertOk();

				string Text = Obj.Decoded as string;

				Assert.IsNotNull(Text, "Unexpected response.");

				ConsoleOut.WriteLine(Text);
			}
			finally
			{
				await Api.Stop();
			}
		}

		[TestMethod]
		[DataRow("eng --psm 6")]
		[DataRow("eng\" --psm \"6")]
		[DataRow("eng\uff02 --psm \uff026")]    // Quotation marks in the ANSI code page
		[DataRow("eng\n")]
		[DataRow("--version")]
		[DataRow("../eng")]
		public async Task Test_004_InvalidLanguage(string Language)
		{
			byte[] Bin = await Runtime.IO.Files.ReadAllBytesAsync(Path.Combine("Data", "MRZ.jpg"));

			await AssertRefused<BadRequestException>(Bin, ImageCodec.ContentTypeJpg, Language);
		}

		[TestMethod]
		[DataRow(ImageCodec.ContentTypeJpg, "C:\\Images\\Private.jpg", DisplayName = "File name")]
		[DataRow(ImageCodec.ContentTypeGif, "GIF8\\..\\..\\Images\\Private.jpg", DisplayName = "File name starting as an image")]
		[DataRow(ImageCodec.ContentTypeBmp, "BM, but not an image.", DisplayName = "Image that cannot be decoded")]
		[DataRow(ImageCodec.ContentTypeSvg, "<svg xmlns=\"http://www.w3.org/2000/svg\"/>", DisplayName = "Image unknown to Tesseract")]
		public Task Test_005_InvalidImage(string ContentType, string Content)
		{
			return AssertRefused<UnsupportedMediaTypeException>(Encoding.UTF8.GetBytes(Content), ContentType, "eng");
		}

		[TestMethod]
		[DataRow("text/plain")]
		[DataRow("application/x-unknown")]
		[DataRow(ImageCodec.ContentTypeJpg + "; charset=unknown")]
		public async Task Test_006_InvalidContentType(string ContentType)
		{
			byte[] Bin = await Runtime.IO.Files.ReadAllBytesAsync(Path.Combine("Data", "MRZ.jpg"));

			await AssertRefused<UnsupportedMediaTypeException>(Bin, ContentType, "eng");
		}

		private static async Task AssertRefused<T>(byte[] Image, string ContentType, string Language)
			where T : Exception
		{
			TesseractApi Api = new();

			await Api.Start();
			try
			{
				await Assert.ThrowsExactlyAsync<T>(() =>
					Api.PerformOcr(Image, ContentType, (PageSegmentationMode?)null, Language));
			}
			finally
			{
				await Api.Stop();
			}
		}
	}
}
