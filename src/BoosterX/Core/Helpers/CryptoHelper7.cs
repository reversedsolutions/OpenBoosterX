using System;
using System.IO;
using System.Security.Cryptography;

namespace BoosterX.Core;

internal static class CryptoHelper7
{
	private static readonly byte[] _buffer = new byte[16]
	{
		132, 239, 196, 184, 54, 17, 156, 32, 65, 147,
		152, 195, 243, 242, 188, 239
	};

	public static byte[] ResolveByte(ISystemManager2 systemManager2)
	{
		string text = CryptoHelper10.ComputeHash(CoreUtility20.BuildText(systemManager2));
		return CryptoHelper10.ComputeHashString("allUsersGenericIdIS" + text);
	}

	public static byte[] GetByte()
	{
		return _buffer;
	}

	public static string FormatText(byte[] bytes, byte[] bytes2, byte[] bytes3)
	{
		MemoryStream memoryStream = new MemoryStream(bytes, 64, bytes.Length - 64, writable: false);
		try
		{
			using Aes aes = Aes.Create();
			aes.Mode = CipherMode.CBC;
			aes.Key = bytes2;
			aes.IV = bytes3;
			using ICryptoTransform transform = aes.CreateDecryptor(bytes2, bytes3);
			CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
			try
			{
				StreamReader streamReader = new StreamReader(cryptoStream);
				try
				{
					return streamReader.ReadToEnd();
				}
				finally
				{
					((IDisposable)streamReader).Dispose();
				}
			}
			finally
			{
				((IDisposable)cryptoStream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}
}
