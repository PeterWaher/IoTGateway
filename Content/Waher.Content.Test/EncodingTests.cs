using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using Waher.Content.Html;
using Waher.Content.Images;
using Waher.Content.Multipart;

namespace Waher.Content.Test
{
	/// <summary>
	/// Content is encoded using one of the content types the caller accepts.
	/// </summary>
	[TestClass]
	public class EncodingTests
	{
		private static SKBitmap CreateBitmap()
		{
			SKBitmap Bitmap = new(32, 16);
			Bitmap.Erase(SKColors.Orange);

			return Bitmap;
		}

		[TestMethod]
		[DataRow(SKEncodedImageFormat.Webp, ImageCodec.ContentTypeWebP)]
		[DataRow(SKEncodedImageFormat.Png, ImageCodec.ContentTypePng)]
		[DataRow(SKEncodedImageFormat.Jpeg, ImageCodec.ContentTypeJpg)]
		[DataRow(SKEncodedImageFormat.Jpeg, ImageCodec.ContentTypeJpg, ImageCodec.ContentTypeBmp)]
		[DataRow(SKEncodedImageFormat.Png, ImageCodec.ContentTypePng, ImageCodec.ContentTypeGif, "text/plain")]
		public async Task Test_01_Images(SKEncodedImageFormat ExpectedFormat, string ExpectedContentType, params string[] OtherContentTypes)
		{
			using SKBitmap Bitmap = CreateBitmap();
			using SKImage Image = SKImage.FromBitmap(Bitmap);

			foreach (object Object in new object[] { Bitmap, Image })
			{
				ContentResponse Encoded = await InternetContent.EncodeAsync(Object, null, [ExpectedContentType, .. OtherContentTypes]);
				Encoded.AssertOk();

				using SKData Data = SKData.CreateCopy(Encoded.Encoded);
				using SKCodec Codec = SKCodec.Create(Data);

				Assert.AreEqual(ExpectedContentType, Encoded.ContentType);
				Assert.AreEqual(ExpectedFormat, Codec.EncodedFormat);
				Assert.AreEqual(Bitmap.Width, Codec.Info.Width);
				Assert.AreEqual(Bitmap.Height, Codec.Info.Height);
			}
		}

		/// <summary>
		/// SkiaSharp cannot encode images using all formats. If it is not possible, the result is an error, not an image in
		/// another format.
		/// </summary>
		[TestMethod]
		[DataRow(ImageCodec.ContentTypeBmp)]
		[DataRow(ImageCodec.ContentTypeGif)]
		[DataRow(ImageCodec.ContentTypeIcon)]
		[DataRow(ImageCodec.ContentTypeTiff)]
		[DataRow(ImageCodec.ContentTypeBmp, ImageCodec.ContentTypeGif, ImageCodec.ContentTypeIcon)]
		[DataRow(ImageCodec.ContentTypeSvg)]
		public async Task Test_02_ImageFormatsNotEncoded(params string[] AcceptedContentTypes)
		{
			using SKBitmap Bitmap = CreateBitmap();

			ContentResponse Encoded = await InternetContent.EncodeAsync(Bitmap, null, AcceptedContentTypes);

			if (Encoded.HasError)
				Assert.IsNull(Encoded.Encoded);
			else
				Assert.Contains(Encoded.ContentType, AcceptedContentTypes);
		}

		[TestMethod]
		public async Task Test_03_AllContentTypesAccepted()
		{
			ContentAlternatives Alternatives = new([await EmbeddedContent.Encode("Hello")]);
			using SKBitmap Bitmap = CreateBitmap();

			foreach (string[] AcceptedContentTypes in new string[][] { null, [], ["*"] })
			{
				ContentResponse Encoded = await InternetContent.EncodeAsync(Alternatives, null, AcceptedContentTypes);
				Encoded.AssertOk();
				Assert.StartsWith("multipart/alternative; boundary=", Encoded.ContentType);

				Encoded = await InternetContent.EncodeAsync(Bitmap, null, AcceptedContentTypes);
				Encoded.AssertOk();
				Assert.AreEqual(ImageCodec.ContentTypeWebP, Encoded.ContentType);
			}
		}

		[TestMethod]
		public async Task Test_04_Text()
		{
			Dictionary<string, object> Object = new() { { "A", 1 } };

			ContentResponse Encoded = await InternetContent.EncodeAsync(Object, Encoding.UTF8, "text/x-json");
			Encoded.AssertOk();
			Assert.AreEqual("text/x-json; charset=utf-8", Encoded.ContentType);

			HtmlDocument Html = new("<html><body><p>Hello</p></body></html>");

			Encoded = await InternetContent.EncodeAsync(Html, Encoding.UTF8, "application/xhtml+xml");
			Encoded.AssertOk();
			Assert.AreEqual("application/xhtml+xml; charset=utf-8", Encoded.ContentType);

			Encoded = await InternetContent.EncodeAsync(Html, Encoding.UTF8, ImageCodec.ContentTypePng);
			Assert.IsTrue(Encoded.HasError);
		}

		/// <summary>
		/// A WebP image can be at most 16383 pixels wide or high. Larger images are encoded using the next accepted format.
		/// </summary>
		[TestMethod]
		public async Task Test_05_LargeImage()
		{
			using SKBitmap Bitmap = new(16384, 1);
			Bitmap.Erase(SKColors.Orange);

			ContentResponse Encoded = await InternetContent.EncodeAsync(Bitmap, null);
			Encoded.AssertOk();
			Assert.AreEqual(ImageCodec.ContentTypePng, Encoded.ContentType);

			Encoded = await InternetContent.EncodeAsync(Bitmap, null, ImageCodec.ContentTypeWebP);
			Assert.IsTrue(Encoded.HasError);
		}
	}
}
