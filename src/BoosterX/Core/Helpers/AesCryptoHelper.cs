using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BoosterX.Core;

internal sealed class AesCryptoHelper
{
	public static string FormatText(string value)
	{
		byte[] iV = new byte[16];
		byte[] inArray;
		using (Aes aes = Aes.Create())
		{
			aes.KeySize = 256;
			Encoding uTF = Encoding.UTF8;
			string name = CoreItem12._name;
			byte[] bytes = uTF.GetBytes(name + BoosterXApiClient.Text2.ToString().Substring(0, 10));
			IEnumerable<byte> bytes2 = Encoding.UTF8.GetBytes(PinCryptoService.Encrypt("Z4shit4") + BoosterXApiClient.Text2.ToString().Substring(10, 15));
			byte[] array = bytes.Concat(bytes2).ToArray();
			if (array.Length > 32)
			{
				array = array.Take(32).ToArray();
			}
			aes.Key = array;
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

	public static string FormatTextString(string value)
	{
		byte[] iV = new byte[16];
		byte[] buffer = Convert.FromBase64String(value);
		using Aes aes = Aes.Create();
		aes.KeySize = 256;
		Encoding uTF = Encoding.UTF8;
		string name = CoreItem12._name;
		byte[] bytes = uTF.GetBytes(name + BoosterXApiClient.Text2.ToString().Substring(0, 10));
		IEnumerable<byte> bytes2 = Encoding.UTF8.GetBytes(PinCryptoService.Encrypt("Z4shit4") + BoosterXApiClient.Text2.ToString().Substring(10, 15));
		byte[] array = bytes.Concat(bytes2).ToArray();
		if (array.Length > 32)
		{
			array = array.Take(32).ToArray();
		}
		aes.Key = array;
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
