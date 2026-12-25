using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Text;
using Waher.Networking.HTTP.Authentication;
using Waher.Runtime.IO;

namespace Waher.Networking.HTTP.Test
{
	public abstract class HttpServerTests : HttpServerTestsBase
	{
		public abstract Version ProtocolVersion { get; }

		[TestMethod]
		[DataRow("HTTP_01_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_01_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_01_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_01_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_01_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_01_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_01_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_01_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_01_GET_HTTP_ContentLength(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test01.txt", (req, resp) => resp.Return("hej på dej"));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/test01.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_02_100000_rfc7540.xml", false, false, false, false, 100000)]
		[DataRow("HTTP_02_1000000_rfc7540.xml", false, false, false, false, 1000000)]
		[DataRow("HTTP_02_10000000_rfc7540.xml", false, false, false, false, 10000000)]
		[DataRow("HTTP_02_100000000_rfc7540.xml", false, false, false, false, 100000000)]
		[DataRow("HTTP_02_1000000000_rfc7540.xml", false, false, false, false, 1000000000)]
		[DataRow("HTTP_02_100000_deflate_rfc7540.xml", false, true, false, false, 100000)]
		[DataRow("HTTP_02_1000000_deflate_rfc7540.xml", false, true, false, false, 1000000)]
		[DataRow("HTTP_02_10000000_deflate_rfc7540.xml", false, true, false, false, 10000000)]
		[DataRow("HTTP_02_100000000_deflate_rfc7540.xml", false, true, false, false, 100000000)]
		[DataRow("HTTP_02_1000000000_deflate_rfc7540.xml", false, true, false, false, 1000000000)]
		[DataRow("HTTP_02_100000_gzip_rfc7540.xml", false, false, true, false, 100000)]
		[DataRow("HTTP_02_1000000_gzip_rfc7540.xml", false, false, true, false, 1000000)]
		[DataRow("HTTP_02_10000000_gzip_rfc7540.xml", false, false, true, false, 10000000)]
		[DataRow("HTTP_02_100000000_gzip_rfc7540.xml", false, false, true, false, 100000000)]
		[DataRow("HTTP_02_1000000000_gzip_rfc7540.xml", false, false, true, false, 1000000000)]
		[DataRow("HTTP_02_100000_br_rfc7540.xml", false, false, false, true, 100000)]
		[DataRow("HTTP_02_1000000_br_rfc7540.xml", false, false, false, true, 1000000)]
		[DataRow("HTTP_02_10000000_br_rfc7540.xml", false, false, false, true, 10000000)]
		[DataRow("HTTP_02_100000000_br_rfc7540.xml", false, false, false, true, 100000000)]
		[DataRow("HTTP_02_1000000000_br_rfc7540.xml", false, false, false, true, 1000000000)]
		[DataRow("HTTP_02_100000_rfc9218.xml", true, false, false, false, 100000)]
		[DataRow("HTTP_02_1000000_rfc9218.xml", true, false, false, false, 1000000)]
		[DataRow("HTTP_02_10000000_rfc9218.xml", true, false, false, false, 10000000)]
		[DataRow("HTTP_02_100000000_rfc9218.xml", true, false, false, false, 100000000)]
		[DataRow("HTTP_02_1000000000_rfc9218.xml", true, false, false, false, 1000000000)]
		[DataRow("HTTP_02_100000_deflate_rfc9218.xml", true, true, false, false, 100000)]
		[DataRow("HTTP_02_1000000_deflate_rfc9218.xml", true, true, false, false, 1000000)]
		[DataRow("HTTP_02_10000000_deflate_rfc9218.xml", true, true, false, false, 10000000)]
		[DataRow("HTTP_02_100000000_deflate_rfc9218.xml", true, true, false, false, 100000000)]
		[DataRow("HTTP_02_1000000000_deflate_rfc9218.xml", true, true, false, false, 1000000000)]
		[DataRow("HTTP_02_100000_gzip_rfc9218.xml", true, false, true, false, 100000)]
		[DataRow("HTTP_02_1000000_gzip_rfc9218.xml", true, false, true, false, 1000000)]
		[DataRow("HTTP_02_10000000_gzip_rfc9218.xml", true, false, true, false, 10000000)]
		[DataRow("HTTP_02_100000000_gzip_rfc9218.xml", true, false, true, false, 100000000)]
		[DataRow("HTTP_02_1000000000_gzip_rfc9218.xml", true, false, true, false, 1000000000)]
		[DataRow("HTTP_02_100000_br_rfc9218.xml", true, false, false, true, 100000)]
		[DataRow("HTTP_02_1000000_br_rfc9218.xml", true, false, false, true, 1000000)]
		[DataRow("HTTP_02_10000000_br_rfc9218.xml", true, false, false, true, 10000000)]
		[DataRow("HTTP_02_100000000_br_rfc9218.xml", true, false, false, true, 100000000)]
		[DataRow("HTTP_02_1000000000_br_rfc9218.xml", true, false, false, true, 1000000000)]
		public async Task Test_02_GET_HTTP_Chunked(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli, int TotalSize)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			HttpResource Resource = this.server.Register("/test02.txt", async (req, resp) =>
			{
				int i = 0;
				int j;

				resp.ContentType = PlainTextCodec.DefaultContentType;
				while (i < TotalSize)
				{
					j = Math.Min(2000, TotalSize - i);
					await resp.Write(new string('a', j));
					i += j;
				}
			});

			try
			{
				using CookieWebClient Client = new(this.ProtocolVersion);
				byte[] Data = await Client.DownloadData("http://localhost:8081/test02.txt");
				string s = Encoding.UTF8.GetString(Data);
				Assert.AreEqual(TotalSize, s.Length);
				Assert.AreEqual(new string('a', TotalSize), s);
			}
			finally
			{
				this.server.Unregister(Resource);
			}
		}

		[TestMethod]
		[DataRow("HTTP_03_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_03_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_03_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_03_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_03_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_03_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_03_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_03_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_03_GET_HTTP_Encoding(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test03.png", async (req, resp) =>
			{
				await resp.Return(new SKBitmap(320, 200));
			});

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/test03.png");
			SKBitmap Bmp = SKBitmap.Decode(Data);
			Assert.AreEqual(320, Bmp.Width);
			Assert.AreEqual(200, Bmp.Height);
		}

		[TestMethod]
		[DataRow("HTTP_04_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_04_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_04_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_04_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_04_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_04_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_04_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_04_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_04_GET_HTTPS(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test04.txt", (req, resp) => resp.Return("hej på dej"));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("https://localhost:8088/test04.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_05_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_05_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_05_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_05_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_05_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_05_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_05_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_05_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_05_Authentication_Basic(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test05.txt", (req, resp) => resp.Return("hej på dej"), new BasicAuthentication("Test05", this));

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.Credentials = new NetworkCredential("User", "Password");
			byte[] Data = await Client.DownloadData("http://localhost:8081/test05.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_06_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_06_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_06_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_06_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_06_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_06_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_06_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_06_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_06_Authentication_Digest(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test06.txt", (req, resp) => resp.Return("hej på dej"), new DigestAuthentication("Test06", this));

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.Credentials = new NetworkCredential("User", "Password");
			byte[] Data = await Client.DownloadData("http://localhost:8081/test06.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_07_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_07_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_07_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_07_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_07_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_07_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_07_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_07_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_07_EmbeddedResource(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpEmbeddedResource("/test07.png", "Waher.Networking.HTTP.Test.Data.Frog-300px.png", typeof(HttpServerTests).Assembly));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/test07.png");
			SKBitmap Bmp = SKBitmap.Decode(Data);
			Assert.AreEqual(300, Bmp.Width);
			Assert.AreEqual(184, Bmp.Height);
		}

		[TestMethod]
		[DataRow("HTTP_08_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_08_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_08_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_08_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_08_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_08_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_08_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_08_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_08_FolderResource_GET(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test08", "Data", false, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Test08/BarnSwallowIsolated-300px.png");
			SKBitmap Bmp = SKBitmap.Decode(Data);
			Assert.AreEqual(300, Bmp.Width);
			Assert.AreEqual(264, Bmp.Height);
		}

		[TestMethod]
		[DataRow("HTTP_09__10_kB_1024_rfc7540.xml", false, false, false, false, 10 * 1024)]            // 10 kB	(k=1024)
		[DataRow("HTTP_09_100_kB_1024_rfc7540.xml", false, false, false, false, 100 * 1024)]           // 100 kB	(k=1024)
		[DataRow("HTTP_09___1_MB_1024_rfc7540.xml", false, false, false, false, 1024 * 1024)]          // 1 MB		(k=1024)
		[DataRow("HTTP_09__10_MB_1024_rfc7540.xml", false, false, false, false, 10 * 1024 * 1024)]     // 10 MB	(k=1024)
		[DataRow("HTTP_09_100_MB_1024_rfc7540.xml", false, false, false, false, 100 * 1024 * 1024)]    // 100 MB	(k=1024)
		[DataRow("HTTP_09_500_MB_1024_rfc7540.xml", false, false, false, false, 500 * 1024 * 1024)]    // 500 MB	(k=1024)
		[DataRow("HTTP_09__10_kB_1000_rfc7540.xml", false, false, false, false, 10 * 1000)]            // 10 kB	(k=1000)
		[DataRow("HTTP_09_100_kB_1000_rfc7540.xml", false, false, false, false, 100 * 1000)]           // 100 kB	(k=1000)
		[DataRow("HTTP_09___1_MB_1000_rfc7540.xml", false, false, false, false, 1000 * 1000)]          // 1 MB		(k=1000)
		[DataRow("HTTP_09__10_MB_1000_rfc7540.xml", false, false, false, false, 10 * 1000 * 1000)]     // 10 MB	(k=1000)
		[DataRow("HTTP_09_100_MB_1000_rfc7540.xml", false, false, false, false, 100 * 1000 * 1000)]    // 100 MB	(k=1000)
		[DataRow("HTTP_09_500_MB_1000_rfc7540.xml", false, false, false, false, 500 * 1000 * 1000)]    // 500 MB	(k=1000)
		[DataRow("HTTP_09__10_kB_1024_rfc9218.xml", true, false, false, false, 10 * 1024)]            // 10 kB	(k=1024)
		[DataRow("HTTP_09_100_kB_1024_rfc9218.xml", true, false, false, false, 100 * 1024)]           // 100 kB	(k=1024)
		[DataRow("HTTP_09___1_MB_1024_rfc9218.xml", true, false, false, false, 1024 * 1024)]          // 1 MB		(k=1024)
		[DataRow("HTTP_09__10_MB_1024_rfc9218.xml", true, false, false, false, 10 * 1024 * 1024)]     // 10 MB	(k=1024)
		[DataRow("HTTP_09_100_MB_1024_rfc9218.xml", true, false, false, false, 100 * 1024 * 1024)]    // 100 MB	(k=1024)
		[DataRow("HTTP_09_500_MB_1024_rfc9218.xml", true, false, false, false, 500 * 1024 * 1024)]    // 500 MB	(k=1024)
		[DataRow("HTTP_09__10_kB_1000_rfc9218.xml", true, false, false, false, 10 * 1000)]            // 10 kB	(k=1000)
		[DataRow("HTTP_09_100_kB_1000_rfc9218.xml", true, false, false, false, 100 * 1000)]           // 100 kB	(k=1000)
		[DataRow("HTTP_09___1_MB_1000_rfc9218.xml", true, false, false, false, 1000 * 1000)]          // 1 MB		(k=1000)
		[DataRow("HTTP_09__10_MB_1000_rfc9218.xml", true, false, false, false, 10 * 1000 * 1000)]     // 10 MB	(k=1000)
		[DataRow("HTTP_09_100_MB_1000_rfc9218.xml", true, false, false, false, 100 * 1000 * 1000)]    // 100 MB	(k=1000)
		[DataRow("HTTP_09_500_MB_1000_rfc9218.xml", true, false, false, false, 500 * 1000 * 1000)]    // 500 MB	(k=1000)
		public async Task Test_09_FolderResource_PUT_File(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli, int FileSize)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			string Resource = "/Test09";
			if (!this.server.TryGetResource(ref Resource, false, out _, out _))
				this.server.Register(new HttpFolderResource(Resource, "Data", true, false, true, false));

			StringBuilder sb = new();
			int i = 0;

			while (sb.Length < FileSize)
			{
				if (i > 0)
					sb.Append('_');

				sb.Append(i);
				i++;
			}

			if (sb.Length > FileSize)
				sb.Length = FileSize;

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			string s1 = sb.ToString();
			string FileName = "string_" + FileSize.ToString() + ".txt";
			byte[] Data0 = Utf8.GetBytes(s1);
			await Client.UploadData("http://localhost:8081/Test09/" + FileName, HttpMethod.Put, Data0);

			byte[] Data = await Client.DownloadData("http://localhost:8081/Test09/" + FileName);
			string s2 = Utf8.GetString(Data);

			string r1 = ToRows(s1);
			string r2 = ToRows(s2);

			File.WriteAllText("Data\\s1_" + FileSize.ToString() + ".txt", r1);
			File.WriteAllText("Data\\s2_" + FileSize.ToString() + ".txt", r2);

			if (s1 != s2)
			{
				Console.Out.WriteLine();
				Console.Out.WriteLine("First diff");
				Console.Out.WriteLine("===============");

				string[] Rows1 = r1.Split("\r\n", StringSplitOptions.None);
				string[] Rows2 = r2.Split("\r\n", StringSplitOptions.None);
				int c = Math.Min(Rows1.Length, Rows2.Length);

				for (i = 0; i < c; i++)
				{
					if (Rows1[i] != Rows2[i])
					{
						Console.Out.WriteLine("orignal:");
						Console.Out.WriteLine(Rows1[i]);
						Console.Out.WriteLine("vs:");
						Console.Out.WriteLine(Rows2[i]);
						break;
					}
				}

				Assert.AreEqual(s1.Length, s2.Length);
				Assert.HasCount(Data0.Length, Data);
				Assert.AreEqual(s1, s2);
				Assert.AreEqual(Convert.ToBase64String(Data0), Convert.ToBase64String(Data));
			}
		}

		private static string ToRows(string s)
		{
			StringBuilder sb = new();
			int i = 0, c = s.Length;
			int j;

			while (i < c)
			{
				j = Math.Min(c - i, 76);
				sb.AppendLine(s.Substring(i, j));
				i += j;
			}

			return sb.ToString();
		}

		[TestMethod]
		[DataRow("HTTP_10_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_10_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_10_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_10_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_10_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_10_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_10_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_10_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_10_FolderResource_PUT_File_NotAllowed(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test10", "Data", false, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);

			await Assert.ThrowsAsync<HttpRequestException>(async () =>
				await Client.UploadData("http://localhost:8081/Test10/string.txt", HttpMethod.Put, Utf8.GetBytes(new string('Ω', 100000))));
		}

		[TestMethod]
		[DataRow("HTTP_11_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_11_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_11_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_11_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_11_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_11_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_11_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_11_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_11_FolderResource_DELETE_File(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test11", "Data", true, true, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			await Client.UploadData("http://localhost:8081/Test11/string.txt", HttpMethod.Put, Utf8.GetBytes(new string('Ω', 100000)));

			await Client.UploadData("http://localhost:8081/Test11/string.txt", HttpMethod.Delete, []);
		}

		[TestMethod]
		[DataRow("HTTP_12_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_12_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_12_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_12_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_12_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_12_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_12_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_12_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_12_FolderResource_DELETE_File_NotAllowed(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test12", "Data", true, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			await Client.UploadData("http://localhost:8081/Test12/string.txt", HttpMethod.Put, Utf8.GetBytes(new string('Ω', 100000)));

			await Assert.ThrowsAsync<HttpRequestException>(async () =>
				await Client.UploadData("http://localhost:8081/Test12/string.txt", HttpMethod.Delete, []));
		}

		[TestMethod]
		[DataRow("HTTP_13_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_13_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_13_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_13_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_13_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_13_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_13_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_13_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_13_FolderResource_PUT_CreateFolder(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test13", "Data", true, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			string s1 = new('Ω', 100000);
			await Client.UploadData("http://localhost:8081/Test13/Folder/string.txt", HttpMethod.Put, Utf8.GetBytes(s1));

			byte[] Data = await Client.DownloadData("http://localhost:8081/Test13/Folder/string.txt");
			string s2 = Utf8.GetString(Data);

			Assert.AreEqual(s1, s2);
		}

		[TestMethod]
		[DataRow("HTTP_14_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_14_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_14_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_14_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_14_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_14_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_14_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_14_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_14_FolderResource_DELETE_Folder(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test14", "Data", true, true, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			await Client.UploadData("http://localhost:8081/Test14/Folder/string.txt", HttpMethod.Put, Utf8.GetBytes(new string('Ω', 100000)));

			await Client.UploadData("http://localhost:8081/Test14/Folder", HttpMethod.Delete, []);
		}

		[TestMethod]
		[DataRow("HTTP_15_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_15_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_15_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_15_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_15_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_15_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_15_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_15_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_15_GET_Single_Closed_Range(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test15", "Data", false, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Test15/Text.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			Request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(100, 119);

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			byte[] Data = await Response.Content.ReadAsByteArrayAsync(CancellationToken.None);

			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("89012345678901234567", s);
		}

		[TestMethod]
		[DataRow("HTTP_16_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_16_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_16_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_16_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_16_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_16_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_16_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_16_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_16_GET_Single_Open_Range1(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test16", "Data", false, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Test16/Text.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			Request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(980, null);

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			byte[] Data = await Response.Content.ReadAsByteArrayAsync(CancellationToken.None);

			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("89012345678901234567890", s);
		}

		[TestMethod]
		[DataRow("HTTP_17_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_17_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_17_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_17_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_17_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_17_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_17_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_17_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_17_GET_Single_Open_Range2(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test17", "Data", false, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Test17/Text.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			Request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(null, 20);

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			byte[] Data = await Response.Content.ReadAsByteArrayAsync(CancellationToken.None);

			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("12345678901234567890", s);
		}

		[TestMethod]
		[DataRow("HTTP_18_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_18_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_18_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_18_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_18_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_18_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_18_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_18_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_18_GET_MultipleRanges(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test18", "Data", false, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Test18/Text.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			Request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(100, 199);
			Request.Headers.Range.Ranges.Add(new System.Net.Http.Headers.RangeItemHeaderValue(null, 100));

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			byte[] Data = await Response.Content.ReadAsByteArrayAsync(CancellationToken.None);
			string s = Encoding.UTF8.GetString(Data);
			string s2 = await Files.ReadAllTextAsync("Data/MultiRangeResponse.txt");

			int i = s.IndexOf("--");
			int j = s.IndexOf("\r\n", i);
			string Boundary = s.Substring(i + 2, j - i - 2);

			Assert.AreEqual(s2, s.Replace(Boundary, "463d71b7a34048709e1bb217940feea6"));
		}

		[TestMethod]
		[DataRow("HTTP_19_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_19_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_19_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_19_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_19_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_19_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_19_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_19_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_19_PUT_Range(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test19", "Data", true, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Put, "http://localhost:8081/Test19/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			byte[] Data = new byte[20];
			int i;

			for (i = 0; i < 20; i++)
				Data[i] = (byte)'1';

			Request.Content = new ByteArrayContent(Data);
			Request.Content.Headers.ContentRange = new System.Net.Http.Headers.ContentRangeHeaderValue(20, 39, 40);

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			for (i = 0; i < 20; i++)
				Data[i] = (byte)'2';

			using HttpRequestMessage Request2 = new(HttpMethod.Put, "http://localhost:8081/Test19/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			Request2.Content = new ByteArrayContent(Data);
			Request2.Content.Headers.ContentRange = new System.Net.Http.Headers.ContentRangeHeaderValue(0, 19, 40);

			using HttpResponseMessage Response2 = await Client.SendAsync(Request2, CancellationToken.None);
			Response2.EnsureSuccessStatusCode();

			using HttpRequestMessage Request3 = new(HttpMethod.Get, "http://localhost:8081/Test19/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpResponseMessage Response3 = await Client.SendAsync(Request3, CancellationToken.None);
			Response3.EnsureSuccessStatusCode();

			Data = await Response3.Content.ReadAsByteArrayAsync(CancellationToken.None);

			string s = Encoding.ASCII.GetString(Data);

			Assert.AreEqual("2222222222222222222211111111111111111111", s);
		}

		[TestMethod]
		[DataRow("HTTP_20_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_20_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_20_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_20_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_20_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_20_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_20_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_20_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_20_PATCH_Range(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register(new HttpFolderResource("/Test20", "Data", true, false, true, false));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Patch, "http://localhost:8081/Test20/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			byte[] Data = new byte[20];
			int i;

			for (i = 0; i < 20; i++)
				Data[i] = (byte)'1';

			Request.Content = new ByteArrayContent(Data);
			Request.Content.Headers.ContentRange = new System.Net.Http.Headers.ContentRangeHeaderValue(20, 39, 40);

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			for (i = 0; i < 20; i++)
				Data[i] = (byte)'2';

			using HttpRequestMessage Request2 = new(HttpMethod.Patch, "http://localhost:8081/Test20/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			Request2.Content = new ByteArrayContent(Data);
			Request2.Content.Headers.ContentRange = new System.Net.Http.Headers.ContentRangeHeaderValue(0, 19, 40);

			using HttpResponseMessage Response2 = await Client.SendAsync(Request2, CancellationToken.None);
			Response2.EnsureSuccessStatusCode();

			using HttpRequestMessage Request3 = new(HttpMethod.Get, "http://localhost:8081/Test20/String2.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpResponseMessage Response3 = await Client.SendAsync(Request3, CancellationToken.None);
			Response3.EnsureSuccessStatusCode();

			Data = await Response3.Content.ReadAsByteArrayAsync(CancellationToken.None);

			string s = Encoding.ASCII.GetString(Data);

			Assert.AreEqual("2222222222222222222211111111111111111111", s);
		}

		[TestMethod]
		[DataRow("HTTP_21_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_21_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_21_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_21_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_21_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_21_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_21_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_21_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_21_HEAD(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test21.png", async (req, resp) =>
			{
				await resp.Return(new SKBitmap(320, 200));
			});

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpRequestMessage Request = new(HttpMethod.Head, "http://localhost:8081/test21.png")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			Assert.IsTrue(Response.Content.Headers.ContentLength > 0);

			byte[] Data = await Response.Content.ReadAsByteArrayAsync(CancellationToken.None);

			Assert.IsEmpty(Data);
		}

		[TestMethod]
		[DataRow("HTTP_22_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_22_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_22_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_22_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_22_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_22_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_22_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_22_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_22_Cookies(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test22_1.txt", async (req, resp) =>
			{
				resp.SetCookie(new Cookie("word1", "hej", "localhost", "/"));
				resp.SetCookie(new Cookie("word2", "på", "localhost", "/"));
				resp.SetCookie(new Cookie("word3", "dej", "localhost", "/"));

				await resp.Return("hejsan");
			});

			this.server.Register("/test22_2.txt", async (req, resp) =>
			{
				await resp.Return(req.Header.Cookie["word1"] + " " + req.Header.Cookie["word2"] + " " + req.Header.Cookie["word3"]);
			});

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/test22_1.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hejsan", s);

			Data = await Client.DownloadData("http://localhost:8081/test22_2.txt");
			s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_23_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_23_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_23_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_23_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_23_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_23_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_23_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_23_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_23_Conditional_GET_IfModifiedSince_1(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			DateTime LastModified = File.GetLastWriteTime("Data\\BarnSwallowIsolated-300px.png");

			this.server.Register(new HttpFolderResource("/Test23", "Data", false, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.IfModifiedSince = LastModified.AddMinutes(1);

			await Assert.ThrowsAsync<HttpRequestException>(async () =>
				await Client.DownloadData("http://localhost:8081/Test23/BarnSwallowIsolated-300px.png"));
		}

		[TestMethod]
		[DataRow("HTTP_24_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_24_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_24_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_24_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_24_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_24_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_24_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_24_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_24_Conditional_GET_IfModifiedSince_2(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			DateTime LastModified = File.GetLastWriteTime("Data\\BarnSwallowIsolated-300px.png");

			this.server.Register(new HttpFolderResource("/Test24", "Data", false, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.IfModifiedSince = LastModified.AddMinutes(-1);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Test24/BarnSwallowIsolated-300px.png");
			SKBitmap Bmp = SKBitmap.Decode(Data);
			Assert.AreEqual(300, Bmp.Width);
			Assert.AreEqual(264, Bmp.Height);
		}

		[TestMethod]
		[DataRow("HTTP_25_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_25_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_25_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_25_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_25_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_25_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_25_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_25_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_25_Conditional_PUT_IfUnmodifiedSince_1(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			DateTime LastModified = File.GetLastWriteTime("Data\\Temp.txt");

			this.server.Register(new HttpFolderResource("/Test25", "Data", true, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			string s1 = new('Ω', 100000);
			Client.IfUnmodifiedSince = LastModified.AddMinutes(-1);

			await Assert.ThrowsAsync<HttpRequestException>(async () =>
				await Client.UploadData("http://localhost:8081/Test25/Temp.txt", HttpMethod.Put, Utf8.GetBytes(s1)));
		}

		[TestMethod]
		[DataRow("HTTP_26_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_26_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_26_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_26_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_26_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_26_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_26_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_26_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_26_Conditional_PUT_IfUnmodifiedSince_2(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			DateTime LastModified = File.GetLastWriteTime("Data\\Temp.txt");

			this.server.Register(new HttpFolderResource("/Test26", "Data", true, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			UTF8Encoding Utf8 = new(true);
			string s1 = new('Ω', 100000);
			Client.IfUnmodifiedSince = LastModified.AddMinutes(1);
			await Client.UploadData("http://localhost:8081/Test26/Temp.txt", HttpMethod.Put, Utf8.GetBytes(s1));
		}

		[TestMethod]
		[DataRow("HTTP_27_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_27_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_27_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_27_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_27_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_27_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_27_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_27_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_27_NotAcceptable(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register(new HttpFolderResource("/Test27", "Data", false, false, true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.Accept = "text/x-test4";

			await Assert.ThrowsAsync<HttpRequestException>(async () =>
				await Client.DownloadData("http://localhost:8081/Test27/Text.txt"));
		}

		[TestMethod]
		[DataRow("HTTP_28_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_28_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_28_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_28_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_28_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_28_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_28_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_28_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_28_Content_Conversion(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			HttpFolderResource Resource = new("/Test28", "Data", false, false, true, false);
			Resource.AllowTypeConversion(PlainTextCodec.DefaultContentType, "text/x-test1", "text/x-test2", "text/x-test3");

			this.server.Register(Resource);

			using CookieWebClient Client = new(this.ProtocolVersion);
			Client.Accept = "text/x-test3";
			byte[] Data = await Client.DownloadData("http://localhost:8081/Test28/Text.txt");
			MemoryStream ms = new(Data);
			StreamReader r = new(ms);
			string s = r.ReadToEnd();
			Assert.AreEqual("1234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890\r\nConverter 1 was here.\r\nConverter 2 was here.\r\nConverter 3 was here.", s);
		}

		[TestMethod]
		[DataRow("HTTP_29_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_29_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_29_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_29_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_29_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_29_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_29_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_29_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_29_ReverseProxy(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/Remote/test29.txt", (req, resp) => resp.Return("hej på dej"));
			this.server.Register(new HttpReverseProxyResource("/Proxy29", "localhost", 8081, "/Remote", false, TimeSpan.FromSeconds(10)));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Proxy29/test29.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_30_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_30_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_30_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_30_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_30_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_30_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_30_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_30_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_30_ReverseProxy_WithQuery(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/Remote/test30.txt", async (req, resp) =>
			{
				if (!req.Header.TryGetQueryParameter("A", out string A))
					throw new BadRequestException();

				if (!req.Header.TryGetQueryParameter("B", out string B))
					throw new BadRequestException();

				if (!req.Header.TryGetQueryParameter("C", out string C))
					throw new BadRequestException();

				await resp.Return(A + " " + B + " " + C);
			});
			this.server.Register(new HttpReverseProxyResource("/Proxy30", "localhost", 8081, "/Remote", false, TimeSpan.FromSeconds(10)));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Proxy30/test30.txt?A=" +
				WebUtility.UrlEncode("hej") + "&B=" + WebUtility.UrlEncode("på") + "&C=" +
				WebUtility.UrlEncode("dej"));
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_31_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_31_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_31_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_31_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_31_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_31_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_31_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_31_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_31_ReverseProxy_Cookies(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/Remote/test31/SetA", null, async (req, resp) =>
			{
				req.Session["A"] = (await req.DecodeDataAsync()).Decoded;
			}, true, false, true);
			this.server.Register("/Remote/test31/SetB", null, async (req, resp) =>
			{
				req.Session["B"] = (await req.DecodeDataAsync()).Decoded;
			}, true, false, true);
			this.server.Register("/Remote/test31/SetC", null, async (req, resp) =>
			{
				req.Session["C"] = (await req.DecodeDataAsync()).Decoded;
			}, true, false, true);
			this.server.Register("/Remote/test31.txt", async (req, resp) =>
			{
				string A = req.Session["A"]?.ToString();
				string B = req.Session["B"]?.ToString();
				string C = req.Session["C"]?.ToString();

				await resp.Return(A + " " + B + " " + C);
			}, true, false, true);
			this.server.Register(new HttpReverseProxyResource("/Proxy31", "localhost", 8081, "/Remote", false, TimeSpan.FromSeconds(10)));

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			using HttpRequestMessage Request = new(HttpMethod.Post, "http://localhost:8081/Proxy31/test31/SetA")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = new StringContent("hej")
			};

			using HttpResponseMessage Response = await Client.SendAsync(Request, CancellationToken.None);
			Response.EnsureSuccessStatusCode();

			using HttpRequestMessage Request2 = new(HttpMethod.Post, "http://localhost:8081/Proxy31/test31/SetB")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = new StringContent("på")
			};

			using HttpResponseMessage Response2 = await Client.SendAsync(Request2, CancellationToken.None);
			Response2.EnsureSuccessStatusCode();

			using HttpRequestMessage Request3 = new(HttpMethod.Post, "http://localhost:8081/Proxy31/test31/SetC")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = new StringContent("dej")
			};

			using HttpResponseMessage Response3 = await Client.SendAsync(Request3, CancellationToken.None);
			Response3.EnsureSuccessStatusCode();

			using HttpRequestMessage Request4 = new(HttpMethod.Get, "http://localhost:8081/Proxy31/test31.txt")
			{
				Version = this.ProtocolVersion,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			using HttpResponseMessage Response4 = await Client.SendAsync(Request4, CancellationToken.None);
			Response4.EnsureSuccessStatusCode();

			byte[] Data = await Response4.Content.ReadAsByteArrayAsync(CancellationToken.None);
			string s = Encoding.UTF8.GetString(Data);

			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_32_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_32_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_32_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_32_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_32_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_32_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_32_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_32_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_32_TemporaryRedirect(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/New32/test.txt", (req, resp) => resp.Return("hej på dej"));
			this.server.Register(new HttpRedirectionResource("/Old32", "/New32", true, false));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Old32/test.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_33_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_33_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_33_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_33_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_33_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_33_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_33_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_33_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_33_PermanentRedirect(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/New33/test.txt", (req, resp) => resp.Return("hej på dej"));
			this.server.Register(new HttpRedirectionResource("/Old33", "/New33", true, true));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Old33/test.txt");
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_01_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_01_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_01_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_01_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_01_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_01_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_01_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_01_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_34_Absolute_Form(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			if (this.ProtocolVersion == HttpVersion.Version20)
				Assert.Inconclusive("WebProxy does not support HTTP/2");

			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test01.txt", (req, resp) => resp.Return("hej på dej"));

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/test01.txt", true);
			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_35_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_35_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_35_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_35_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_35_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_35_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_35_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_35_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_35_ReverseProxy(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			this.server.Register("/Remote/test35.txt", (req, resp) => resp.Return("hej på dej"));
			this.server.Register(new HttpReverseProxyResource("/Proxy35", TimeSpan.FromSeconds(10))
			{
				AllowLocalAddresses = true
			});

			using CookieWebClient Client = new(this.ProtocolVersion);
			byte[] Data = await Client.DownloadData("http://localhost:8081/Proxy35/" + 
				WebUtility.UrlEncode("http://localhost:8081/Remote/test35.txt"));

			string s = Encoding.UTF8.GetString(Data);
			Assert.AreEqual("hej på dej", s);
		}

		[TestMethod]
		[DataRow("HTTP_36_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_36_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_36_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_36_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_36_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_36_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_36_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_36_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_36_IdempotencyKey_Replay(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			int Executions = 0;
			this.server.Register("/test36.txt", null, (req, resp) =>
			{
				resp.StatusCode = 201;
				return resp.Return("Execution " + Interlocked.Increment(ref Executions));
			});

			using HttpClient Client = this.CreateIdempotentClient();
			for (int i = 0; i < 3; i++)
			{
				using StringContent Content = new("first");
				using HttpResponseMessage Response = await Client.PostAsync("http://localhost:8081/test36.txt", Content);
				Assert.AreEqual(HttpStatusCode.Created, Response.StatusCode);
				Assert.IsTrue(Response.Content.Headers.Contains("Content-Length"));
				Assert.AreEqual((long)Encoding.UTF8.GetByteCount("Execution 1"), Response.Content.Headers.ContentLength);
				Assert.IsFalse(Response.Headers.TransferEncodingChunked == true);
				Assert.AreEqual("Execution 1", await Response.Content.ReadAsStringAsync());
			}

			Assert.AreEqual(1, Executions);
		}

		[TestMethod]
		[DataRow("HTTP_37_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_37_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_37_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_37_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_37_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_37_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_37_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_37_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_37_IdempotencyKey_OutstandingRequest(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			int Executions = 0;
			TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);
			this.server.Register("/test37.txt", null, async (req, resp) =>
			{
				if (Interlocked.Increment(ref Executions) == 1)
				{
					Started.SetResult();
					await Release.Task;
				}

				await resp.Return("done");
			});

			using HttpClient Client = this.CreateIdempotentClient();
			using StringContent Content = new("first");
			Task<HttpResponseMessage> First = Client.PostAsync("http://localhost:8081/test37.txt", Content);
			try
			{
				await Started.Task.WaitAsync(Client.Timeout);
				using StringContent RetryContent = new("first");
				using HttpResponseMessage Retry = await Client.PostAsync("http://localhost:8081/test37.txt", RetryContent);
				Assert.AreEqual(HttpStatusCode.Conflict, Retry.StatusCode);
				Assert.AreEqual("application/problem+json", Retry.Content.Headers.ContentType?.MediaType);
			}
			finally
			{
				Release.SetResult();
				using HttpResponseMessage Response = await First;
				Response.EnsureSuccessStatusCode();
			}

			Assert.AreEqual(1, Executions);
		}

		[TestMethod]
		[DataRow("HTTP_38_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_38_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_38_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_38_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_38_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_38_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_38_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_38_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_38_IdempotencyKey_ChangedPayload(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			int Executions = 0;
			this.server.Register("/test38.txt", null, (req, resp) =>
				resp.Return("Execution " + Interlocked.Increment(ref Executions)));

			using HttpClient Client = this.CreateIdempotentClient();
			using StringContent Content = new("first");
			using HttpResponseMessage Response = await Client.PostAsync("http://localhost:8081/test38.txt", Content);
			Response.EnsureSuccessStatusCode();

			using StringContent RetryContent = new("other");
			using HttpResponseMessage Retry = await Client.PostAsync("http://localhost:8081/test38.txt", RetryContent);
			Assert.AreEqual(HttpStatusCode.UnprocessableEntity, Retry.StatusCode);
			Assert.AreEqual("application/problem+json", Retry.Content.Headers.ContentType?.MediaType);
			Assert.AreEqual(1, Executions);
		}

		[TestMethod]
		[DataRow("HTTP_39_headers_only_rfc7540.xml", false, false, false, false, false)]
		[DataRow("HTTP_39_headers_only_deflate_rfc7540.xml", false, true, false, false, false)]
		[DataRow("HTTP_39_headers_only_gzip_rfc7540.xml", false, false, true, false, false)]
		[DataRow("HTTP_39_headers_only_br_rfc7540.xml", false, false, false, true, false)]
		[DataRow("HTTP_39_headers_only_rfc9218.xml", true, false, false, false, false)]
		[DataRow("HTTP_39_headers_only_deflate_rfc9218.xml", true, true, false, false, false)]
		[DataRow("HTTP_39_headers_only_gzip_rfc9218.xml", true, false, true, false, false)]
		[DataRow("HTTP_39_headers_only_br_rfc9218.xml", true, false, false, true, false)]
		[DataRow("HTTP_39_generated_rfc7540.xml", false, false, false, false, true)]
		[DataRow("HTTP_39_generated_deflate_rfc7540.xml", false, true, false, false, true)]
		[DataRow("HTTP_39_generated_gzip_rfc7540.xml", false, false, true, false, true)]
		[DataRow("HTTP_39_generated_br_rfc7540.xml", false, false, false, true, true)]
		[DataRow("HTTP_39_generated_rfc9218.xml", true, false, false, false, true)]
		[DataRow("HTTP_39_generated_deflate_rfc9218.xml", true, true, false, false, true)]
		[DataRow("HTTP_39_generated_gzip_rfc9218.xml", true, false, true, false, true)]
		[DataRow("HTTP_39_generated_br_rfc9218.xml", true, false, false, true, true)]
		public async Task Test_39_IdempotencyKey_HEAD(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli, bool GenerateBodyForHead)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			byte[] Data = Encoding.UTF8.GetBytes("hej på dej");
			int Executions = 0;
			TaskCompletionSource Sent = new(TaskCreationOptions.RunContinuationsAsynchronously);
			this.server.Register("/test39.txt", async (req, resp) =>
			{
				Interlocked.Increment(ref Executions);
				resp.ContentType = PlainTextCodec.DefaultContentType;
				resp.ContentLength = Data.Length;
				if (!resp.OnlyHeader || GenerateBodyForHead)
					await resp.Write(true, Data);

				await resp.SendResponse();
				Sent.TrySetResult();
			});

			using HttpClient Client = this.CreateIdempotentClient();
			using CancellationTokenSource Timeout = new(Client.Timeout);
			for (int i = 0; i < 3; i++)
			{
				using HttpRequestMessage Request = new(HttpMethod.Head, "http://localhost:8081/test39.txt")
				{
					Version = this.ProtocolVersion,
					VersionPolicy = HttpVersionPolicy.RequestVersionExact
				};
				using HttpResponseMessage Response = await Client.SendAsync(Request,
					HttpCompletionOption.ResponseHeadersRead, Timeout.Token);
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.AreEqual((long)Data.Length, Response.Content.Headers.ContentLength);
				Assert.AreEqual(PlainTextCodec.DefaultContentType, Response.Content.Headers.ContentType?.MediaType);
				Assert.IsEmpty(await Response.Content.ReadAsByteArrayAsync(Timeout.Token));

				if (i == 0)
					await Sent.Task.WaitAsync(Timeout.Token);
			}

			Assert.AreEqual(1, Executions);
		}

		[TestMethod]
		[DataRow("HTTP_40_get_rfc7540.xml", false, false, false, false, false)]
		[DataRow("HTTP_40_get_deflate_rfc7540.xml", false, true, false, false, false)]
		[DataRow("HTTP_40_get_gzip_rfc7540.xml", false, false, true, false, false)]
		[DataRow("HTTP_40_get_br_rfc7540.xml", false, false, false, true, false)]
		[DataRow("HTTP_40_get_rfc9218.xml", true, false, false, false, false)]
		[DataRow("HTTP_40_get_deflate_rfc9218.xml", true, true, false, false, false)]
		[DataRow("HTTP_40_get_gzip_rfc9218.xml", true, false, true, false, false)]
		[DataRow("HTTP_40_get_br_rfc9218.xml", true, false, false, true, false)]
		[DataRow("HTTP_40_head_rfc7540.xml", false, false, false, false, true)]
		[DataRow("HTTP_40_head_deflate_rfc7540.xml", false, true, false, false, true)]
		[DataRow("HTTP_40_head_gzip_rfc7540.xml", false, false, true, false, true)]
		[DataRow("HTTP_40_head_br_rfc7540.xml", false, false, false, true, true)]
		[DataRow("HTTP_40_head_rfc9218.xml", true, false, false, false, true)]
		[DataRow("HTTP_40_head_deflate_rfc9218.xml", true, true, false, false, true)]
		[DataRow("HTTP_40_head_gzip_rfc9218.xml", true, false, true, false, true)]
		[DataRow("HTTP_40_head_br_rfc9218.xml", true, false, false, true, true)]
		public async Task Test_40_IdempotencyKey_Chunked(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli, bool Head)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			int Executions = 0;
			TaskCompletionSource Sent = new(TaskCreationOptions.RunContinuationsAsynchronously);
			this.server.Register("/test40.txt", async (req, resp) =>
			{
				Interlocked.Increment(ref Executions);
				resp.ContentType = PlainTextCodec.DefaultContentType;
				await resp.Write("First part\n");
				await resp.Flush(false);
				await resp.Write("Second part\n");
				await resp.SendResponse();
				Sent.TrySetResult();
			});

			using HttpClient Client = this.CreateIdempotentClient();
			using CancellationTokenSource Timeout = new(Client.Timeout);
			if (Head)
				Client.DefaultRequestHeaders.AcceptEncoding.ParseAdd("deflate, gzip, br");

			HttpMethod Method = Head ? HttpMethod.Head : HttpMethod.Get;
			string Expected = Head ? string.Empty : "First part\nSecond part\n";
			for (int i = 0; i < 3; i++)
			{
				using HttpRequestMessage Request = new(Method, "http://localhost:8081/test40.txt")
				{
					Version = this.ProtocolVersion,
					VersionPolicy = HttpVersionPolicy.RequestVersionExact
				};
				using HttpResponseMessage Response = await Client.SendAsync(Request,
					HttpCompletionOption.ResponseHeadersRead, Timeout.Token);
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.AreEqual(PlainTextCodec.DefaultContentType, Response.Content.Headers.ContentType?.MediaType);
				if (Head)
				{
					Assert.IsFalse(Response.Content.Headers.Contains("Content-Length"));
					Assert.AreEqual(SupportDeflate, Response.Content.Headers.ContentEncoding.Contains("deflate"));
					Assert.AreEqual(SupportGZip, Response.Content.Headers.ContentEncoding.Contains("gzip"));
					Assert.AreEqual(SupportBrotli, Response.Content.Headers.ContentEncoding.Contains("br"));
				}
				else if (i == 0)
				{
					Assert.IsNull(Response.Content.Headers.ContentLength);
					if (this.ProtocolVersion == HttpVersion.Version11)
						Assert.IsTrue(Response.Headers.TransferEncodingChunked == true);
				}

				if (this.ProtocolVersion == HttpVersion.Version20)
					Assert.IsFalse(Response.Headers.TransferEncodingChunked == true);

				Assert.AreEqual(Expected, await Response.Content.ReadAsStringAsync(Timeout.Token));
				if (i == 0)
					await Sent.Task.WaitAsync(Timeout.Token);
			}

			Assert.AreEqual(1, Executions);
		}

		[TestMethod]
		[DataRow("HTTP_41_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_41_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_41_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_41_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_41_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_41_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_41_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_41_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_41_IdempotencyKey_RetryAfterLastByte(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);

			int Executions = 0;
			TaskCompletionSource Finish = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
			this.server.Register("/test41.txt", null, async (req, resp) =>
			{
				try
				{
					Interlocked.Increment(ref Executions);
					resp.ContentType = PlainTextCodec.DefaultContentType;
					resp.ContentLength = 2;
					await resp.Write("OK");
					await resp.Flush(false);
					await Finish.Task;
					await resp.SendResponse();
				}
				finally
				{
					Finished.TrySetResult();
				}
			});

			using HttpClient Client = this.CreateIdempotentClient();
			try
			{
				for (int i = 0; i < 2; i++)
				{
					using StringContent Content = new("first");
					using HttpResponseMessage Response = await Client.PostAsync("http://localhost:8081/test41.txt", Content);
					Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
					Assert.AreEqual("OK", await Response.Content.ReadAsStringAsync());
				}

				Assert.AreEqual(1, Executions);
			}
			finally
			{
				Finish.TrySetResult();
				await Finished.Task.WaitAsync(Client.Timeout);
			}
		}

		[TestMethod]
		[DataRow("HTTP_42_rfc7540.xml", false, false, false, false)]
		[DataRow("HTTP_42_deflate_rfc7540.xml", false, true, false, false)]
		[DataRow("HTTP_42_gzip_rfc7540.xml", false, false, true, false)]
		[DataRow("HTTP_42_br_rfc7540.xml", false, false, false, true)]
		[DataRow("HTTP_42_rfc9218.xml", true, false, false, false)]
		[DataRow("HTTP_42_deflate_rfc9218.xml", true, true, false, false)]
		[DataRow("HTTP_42_gzip_rfc9218.xml", true, false, true, false)]
		[DataRow("HTTP_42_br_rfc9218.xml", true, false, false, true)]
		public async Task Test_42_POST_NestedContent(string SnifferFileName, bool NoRfc7540Priorities,
			bool SupportDeflate, bool SupportGZip, bool SupportBrotli)
		{
			this.Setup(true, SnifferFileName, NoRfc7540Priorities, SupportDeflate, SupportGZip, SupportBrotli);
			this.server.Register("/test42.txt", null, async (req, resp) =>
			{
				ContentResponse Content = await req.DecodeDataAsync();
				if (Content.HasError)
					await resp.SendResponse(new BadRequestException(Content.Error.Message));
				else
					await resp.Return("OK");
			});

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Timeout = TimeSpan.FromSeconds(10)
			};

			foreach (int Levels in new int[] { 50000, 50 })		// The server still responds after the first request.
			{
				using StringContent Content = new(new string('[', Levels) + new string(']', Levels), Encoding.UTF8, "application/json");
				using HttpResponseMessage Response = await Client.PostAsync("http://localhost:8081/test42.txt", Content);
				Assert.AreEqual(Levels > 100 ? HttpStatusCode.BadRequest : HttpStatusCode.OK, Response.StatusCode);
			}
		}

		/// <summary>
		/// Values can come from the request. Line breaks in them must not add headers, or contents, to the response.
		/// </summary>
		[TestMethod]
		public async Task Test_43_Line_Breaks_In_Header_Values()
		{
			this.Setup(true, "HTTP_43.xml", false, false, false, false);
			this.server.Register("/test43.txt", (req, resp) =>
			{
				resp.SetHeader("X-Test", "a\r\nX-Injected: b\nX-Injected: c\0d");
				return resp.Return("OK");
			});

			using HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Timeout = TimeSpan.FromSeconds(10)
			};
			using HttpResponseMessage Response = await Client.GetAsync("http://localhost:8081/test43.txt");

			Assert.AreEqual("OK", await Response.Content.ReadAsStringAsync());
			Assert.IsFalse(Response.Headers.Contains("X-Injected"));
			Assert.AreEqual("a  X-Injected: b X-Injected: c d", string.Join(", ", Response.Headers.GetValues("X-Test")));
		}

		private HttpClient CreateIdempotentClient()
		{
			HttpClient Client = new()
			{
				DefaultRequestVersion = this.ProtocolVersion,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Timeout = TimeSpan.FromSeconds(10)
			};
			Client.DefaultRequestHeaders.Add("Idempotency-Key", "\"" + Guid.NewGuid().ToString() + "\"");
			return Client;
		}
	}
}
