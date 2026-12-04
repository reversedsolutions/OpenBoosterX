using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace BoosterX.Core;

internal sealed class PinCryptoService
{
	private static readonly string _name = "b14ca5898a4e4133bbce2ea2315a1916";

	public static string Encrypt(string value)
	{
		byte[] iV = new byte[16];
		byte[] inArray;
		using (Aes aes = Aes.Create())
		{
			aes.Key = Encoding.UTF8.GetBytes(_name);
			aes.IV = iV;
			ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				try
				{
					StreamWriter streamWriter = new StreamWriter(cryptoStream);
					try
					{
						streamWriter.Write(value);
					}
					finally
					{
						((IDisposable)streamWriter).Dispose();
					}
					inArray = memoryStream.ToArray();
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
		return Convert.ToBase64String(inArray);
	}

	public static string Decrypt(string value)
	{
		byte[] iV = new byte[16];
		byte[] buffer = Convert.FromBase64String(value);
		using Aes aes = Aes.Create();
		aes.Key = Encoding.UTF8.GetBytes(_name);
		aes.IV = iV;
		ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
		MemoryStream memoryStream = new MemoryStream(buffer);
		try
		{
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
