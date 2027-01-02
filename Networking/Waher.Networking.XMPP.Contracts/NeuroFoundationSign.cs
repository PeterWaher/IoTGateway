using System;
using System.Security.Cryptography;
using System.Text;
using Waher.Events;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Contains what clients and servers have in common, when clients log in to download attachments, using the HTTP authentication scheme
	/// NeuroFoundation.Sign.
	///
	/// The server sends a nonce. The client signs the nonce together with the origin of the server, for instance https://example.com, using the keys of its
	/// legal identity. A dishonest server can therefore not pass on the nonce of another server, and use the signature to log in there as the client. Older
	/// clients and servers only use the nonce.
	/// </summary>
	public static class NeuroFoundationSign
	{
		private const int NonceLength = 128;

		// Nonces begin with this text, if the server supports origins. The text is part of the nonce, since a dishonest server can hide everything else that
		// another server sends, to get an older signature without origin. Servers only accept their own nonces.
		private static readonly byte[] originSupported = Encoding.ASCII.GetBytes("NeuroFoundation.Sign/2");

		/// <summary>
		/// Creates a nonce for a client to sign. It shows that the server supports origins.
		/// </summary>
		/// <returns>Nonce</returns>
		public static byte[] CreateNonce()
		{
			byte[] Result = new byte[NonceLength];

			originSupported.CopyTo(Result, 0);
			RandomNumberGenerator.Fill(Result.AsSpan(originSupported.Length));

			return Result;
		}

		/// <summary>
		/// Checks if what a server wants the client to sign is a nonce. Payment orders, contracts and identities are texts, signed with the same keys.
		/// Whoever offers a download must not be able to get a signature of a text, or of a file.
		/// </summary>
		/// <param name="Data">Data to sign.</param>
		/// <returns>If the data has the length of a nonce, and is not a text.</returns>
		internal static bool IsNonce(byte[] Data)
		{
			return Data.Length == NonceLength && !Data.AsSpan().SequenceEqual(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(Data)));
		}

		/// <summary>
		/// Checks if the server that created a nonce supports origins.
		/// </summary>
		/// <param name="Nonce">Nonce</param>
		/// <returns>If the origin must be signed also.</returns>
		internal static bool IsOriginSupported(byte[] Nonce)
		{
			return Nonce.AsSpan().StartsWith(originSupported);
		}

		/// <summary>
		/// Gets the origin of an address, as defined in RFC 6454: Scheme, host name, and port number, if it is not the default port of the scheme.
		/// </summary>
		/// <param name="Address">Address that returned the nonce. If the client has been redirected, it differs from the address it was asked to download.</param>
		/// <returns>Origin, for instance https://example.com, in lower case. International names are encoded using Punycode.</returns>
		public static string GetOrigin(Uri Address)
		{
			return new UriBuilder(Address.Scheme, Address.IdnHost, Address.Port).Uri.GetLeftPart(UriPartial.Authority);
		}

		/// <summary>
		/// Gets the data to sign.
		/// </summary>
		/// <param name="Nonce">Nonce from the server.</param>
		/// <param name="Origin">Origin of the server. If null or empty, only the nonce is signed, as older clients and servers do.</param>
		/// <returns>Data to sign.</returns>
		public static byte[] GetDataToSign(byte[] Nonce, string Origin)
		{
			return Nonce.Join(Encoding.UTF8.GetBytes(Origin ?? string.Empty));
		}
	}
}
