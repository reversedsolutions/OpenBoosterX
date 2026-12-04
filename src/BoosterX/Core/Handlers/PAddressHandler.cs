using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace BoosterX.Core;

internal sealed class PAddressHandler
{
	public static IPAddress GetPAddress()
	{
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (GatewayIPAddressInformation gatewayAddress in networkInterface.GetIPProperties().GatewayAddresses)
			{
				if (gatewayAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					return gatewayAddress.Address;
				}
			}
		}
		return null;
	}
}
