using System.Net.NetworkInformation;

namespace BoosterX.Core;

internal sealed class DoubleHandler2
{
	public static double CreateDouble(string value)
	{
		return new Ping().Send(value).RoundtripTime;
	}
}
