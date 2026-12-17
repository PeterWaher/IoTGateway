using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Waher.Security.ACME.Test.Responders;
using Waher.Security.PKCS;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Issues certificates, using an ACME server, and a challenge responder that publishes the
	/// responses to the challenges presented by the server.
	/// </summary>
	internal static class Issuance
	{
		/// <summary>
		/// Issues a certificate, for a new RSA key.
		/// </summary>
		/// <param name="Account">ACME account.</param>
		/// <param name="Responder">Publishes responses to challenges.</param>
		/// <param name="Timeout">Maximum time to wait for the server to validate challenges,
		/// and to issue the certificate.</param>
		/// <param name="DomainNames">Domain names to include in the certificate.</param>
		/// <returns>Certificate chain.</returns>
		public static async Task<X509Certificate2[]> IssueCertificate(AcmeAccount Account,
			IChallengeResponder Responder, TimeSpan Timeout, params string[] DomainNames)
		{
			using RSA RSA = RSA.Create(2048);

			X509Certificate2[] Certificates = await IssueCertificate(Account, Responder, Timeout,
				new RsaSha256(RSA), DomainNames);

			// The certificate contains the public key of the request.

			using (RSA PublicKey = Certificates[0].GetRSAPublicKey())
			{
				Assert.AreEqual(Convert.ToHexString(RSA.ExportParameters(false).Modulus),
					Convert.ToHexString(PublicKey.ExportParameters(false).Modulus));
			}

			return Certificates;
		}

		/// <summary>
		/// Issues a certificate, for a given key.
		/// </summary>
		/// <param name="Account">ACME account.</param>
		/// <param name="Responder">Publishes responses to challenges.</param>
		/// <param name="Timeout">Maximum time to wait for the server to validate challenges,
		/// and to issue the certificate.</param>
		/// <param name="Key">Key of the certificate. The certificate request is signed using
		/// the key.</param>
		/// <param name="DomainNames">Domain names to include in the certificate.</param>
		/// <returns>Certificate chain.</returns>
		public static async Task<X509Certificate2[]> IssueCertificate(AcmeAccount Account,
			IChallengeResponder Responder, TimeSpan Timeout, ISignatureAlgorithm Key,
			params string[] DomainNames)
		{
			AcmeOrder Order = await Account.OrderCertificate(DomainNames, null, null);
			AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();

			try
			{
				foreach (AcmeAuthorization Authorization in Authorizations)
				{
					if (Authorization.Wildcard == true)
						Assert.IsTrue(Array.IndexOf(DomainNames, "*." + Authorization.Value) >= 0);

					if (Authorization.Status == AcmeAuthorizationStatus.valid)
						continue;   // Authorizations can be reused.

					AcmeChallenge Challenge = await Responder.Publish(Authorization);
					Assert.IsNotNull(Challenge, "No challenge to respond to, for " + Authorization.Value);

					await Challenge.AcknowledgeChallenge();
				}

				foreach (AcmeAuthorization Authorization in Authorizations)
				{
					AcmeAuthorization Authorization2 = await Authorization.PollWhile(AcmeAuthorizationStatus.pending, Timeout);
					Assert.AreEqual(AcmeAuthorizationStatus.valid, Authorization2.Status, Authorization2.Value);
				}
			}
			finally
			{
				await Responder.Clear();
			}

			Order = await Order.PollWhile(AcmeOrderStatus.pending, Timeout);
			Assert.AreEqual(AcmeOrderStatus.ready, Order.Status);

			Order = await Order.FinalizeOrder(new PKCS.CertificateRequest(Key)
			{
				CommonName = DomainNames[0].Length <= 64 ? DomainNames[0] : null,   // RFC 5280: At most 64 characters.
				SubjectAlternativeNames = DomainNames
			});

			// Certificates can be issued asynchronously.

			Order = await Order.PollWhile(AcmeOrderStatus.processing, Timeout);
			Assert.AreEqual(AcmeOrderStatus.valid, Order.Status);
			Assert.IsNotNull(Order.Certificate);

			X509Certificate2[] Certificates = await Order.DownloadCertificate();
			Assert.IsTrue(Certificates.Length > 0);

			// The certificate contains the requested domain names. Callers check the public key.

			SortedSet<string> Expected = new SortedSet<string>(DomainNames, StringComparer.OrdinalIgnoreCase);
			SortedSet<string> Issued = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (X509Extension Extension in Certificates[0].Extensions)
			{
				if (Extension is X509SubjectAlternativeNameExtension AltNames)
				{
					foreach (string DomainName in AltNames.EnumerateDnsNames())
						Issued.Add(DomainName);
				}
			}

			Assert.AreEqual(string.Join(", ", Expected), string.Join(", ", Issued));

			return Certificates;
		}
	}
}
