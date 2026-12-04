using System.Security.Cryptography;
using System.Text;

namespace BoosterX.Core;

internal static class CryptoHelper11
{
	internal static byte[] ComputeHash(string value)
	{
		return MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(value));
	}

	internal static string BuildText(string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = ComputeHash(value);
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("X2"));
		}
		return stringBuilder.ToString();
	}
}
