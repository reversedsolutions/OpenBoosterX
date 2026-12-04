using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BoosterX.Core;

internal static class CryptoHelper10
{
	public static string ComputeHash(string value)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(value);
		using SHA1 sHA = SHA1.Create();
		return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", string.Empty).ToLower(CultureInfo.InvariantCulture);
	}

	public static byte[] ComputeHashString(string value)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(value);
		using SHA256 sHA = SHA256.Create();
		return sHA.ComputeHash(bytes);
	}
}
