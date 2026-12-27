using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Checks if port numbers are available.
	/// </summary>
	public static class PortNumbers
	{
		private static readonly Dictionary<int, bool?> status = [];

		/// <summary>
		/// Checks if a port number is available.
		/// </summary>
		/// <param name="PortNumber">Port number</param>
		/// <returns>true, if the port number is available on all network interfaces, false if it is used by something else, and null
		/// if there are no network interfaces available.</returns>
		public static async Task<bool?> Check(int PortNumber)
		{
			lock (status)
			{
				if (status.TryGetValue(PortNumber, out bool? Result))
					return Result;
			}

			try
			{
				bool? Result = await Task.Run(() => IsAvailable(PortNumber));

				lock (status)
				{
					status[PortNumber] = Result;
				}

				return Result;
			}
			catch (Exception)
			{
				return false;
			}
		}

		/// <summary>
		/// Finds an available port number.
		/// </summary>
		/// <returns>80, if available, otherwise the first available port number from 8080 and up.</returns>
		public static async Task<int> FindAvailable()
		{
			int PortNumber = 80;

			if (await Check(PortNumber) == false)
			{
				PortNumber = 8080;

				while (PortNumber < ushort.MaxValue && await Check(PortNumber) == false)
					PortNumber++;
			}

			return PortNumber;
		}

		/// <summary>
		/// Forgets the results of earlier checks.
		/// </summary>
		public static void Clear()
		{
			lock (status)
			{
				status.Clear();
			}
		}

		/// <summary>
		/// Checks if a port number is available, by reserving it for a moment on all network interfaces.
		/// </summary>
		private static bool? IsAvailable(int PortNumber)
		{
			List<Socket> Reserved = [];

			try
			{
				foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (Interface.OperationalStatus != OperationalStatus.Up)
						continue;

					foreach (UnicastIPAddressInformation AddressInformation in Interface.GetIPProperties().UnicastAddresses)
					{
						IPAddress Address = AddressInformation.Address;

						if (Address.AddressFamily == AddressFamily.InterNetwork ? !Socket.OSSupportsIPv4 :
							Address.AddressFamily != AddressFamily.InterNetworkV6 || !Socket.OSSupportsIPv6)
						{
							continue;
						}

						Socket Reservation = new(Address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

						try
						{
							Reservation.Bind(new IPEndPoint(Address, PortNumber));
							Reserved.Add(Reservation);
						}
						catch (SocketException ex)
						{
							Reservation.Dispose();

							if (ex.SocketErrorCode != SocketError.AddressNotAvailable)
								return false;
						}
					}
				}

				return Reserved.Count == 0 ? null : true;
			}
			finally
			{
				foreach (Socket Reservation in Reserved)
					Reservation.Dispose();
			}
		}
	}
}
