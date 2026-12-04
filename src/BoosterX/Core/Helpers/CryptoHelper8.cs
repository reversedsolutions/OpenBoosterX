using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace BoosterX.Core;

internal static class CryptoHelper8
{
	private static readonly TimeSpan _duration = TimeSpan.FromHours(24.0);

	private static readonly JavaScriptSerializer _javaScriptSerializer = new JavaScriptSerializer();

	internal static bool TryGetValue(string value, string text, string text2, string text3, out TimeSpan timeout)
	{
		timeout = TimeSpan.Zero;
		if (value.IsNullOrEmptyOrLiteralNull())
		{
			return false;
		}
		try
		{
			string[] array = value.Split('.');
			if (array.Length != 3)
			{
				return false;
			}
			string s = array[0] + "." + array[1];
			byte[] signature = ResolveByte(array[2]);
			string text4 = GetText();
			if (text4.IsNullOrEmptyOrLiteralNull())
			{
				return false;
			}
			using (RSA rSA = RSA.Create())
			{
				rSA.FromXmlString(text4);
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				if (!rSA.VerifyData(bytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
				{
					return false;
				}
			}
			string @string = Encoding.UTF8.GetString(ResolveByte(array[1]));
			return TryGetValueDictionary(_javaScriptSerializer.Deserialize<Dictionary<string, object>>(@string) ?? new Dictionary<string, object>(), text, text2, text3, out timeout);
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception, flag: false);
			return false;
		}
	}

	internal static bool TryGetValueDictionary(Dictionary<string, object> map, string text, string text2, string text3, out TimeSpan timeout)
	{
		timeout = TimeSpan.Zero;
		if (map != null && !string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && map.TryGetValue("hwid", out var value) && string.Equals(Convert.ToString(value), text, StringComparison.OrdinalIgnoreCase) && map.TryGetValue("key", out var value2) && string.Equals(Convert.ToString(value2), text2, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(text3) || (map.TryGetValue("nonce", out var value3) && string.Equals(Convert.ToString(value3), text3, StringComparison.Ordinal))))
		{
			if (map.TryGetValue("exp", out var value4) && long.TryParse(Convert.ToString(value4, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result <= DateTimeOffset.MaxValue.ToUnixTimeSeconds() && result >= new DateTimeOffset(DateTime.UtcNow.Subtract(_duration)).ToUnixTimeSeconds() && map.TryGetValue("keyExp", out var value5) && double.TryParse(Convert.ToString(value5, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !double.IsNaN(result2) && !double.IsInfinity(result2) && !(result2 <= 0.0) && result2 < TimeSpan.MaxValue.TotalSeconds)
			{
				timeout = TimeSpan.FromSeconds(result2);
				return true;
			}
			return false;
		}
		return false;
	}

	private static string GetText()
	{
		return "<RSAKeyValue><Modulus>TAzk8ykdYYRrJMiedRR4hIGY2jX6dEE0nplfnRAfLMgmt+NvQQHJSe3nskKD12o071TEW7gDM5ZSQfKtoJkVOHU6AQoUSmWAArGqS4CtQpdzp3CSoLOr/xE5LxhLwuTbQMW5Mtm0m71kXrMncNcEYR6WDrszNIIbyvZXx+kjNPqdMFXvbYucK1ay0JYlpbGlBXIHKeHW00ivNdk68vkCjxdNmhCIThZQaWbyqBAJZ1t3zJNNmnMtjToUUlNl3KbnEoGgPu44OC2CCgzANqJaLh9rDByamWADIYX2NJLYxluKVZqLHuF5v2A0L1YgMzCp34luCP1Eqavnc/7/v/E7iw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
	}

	internal static bool Validate(string value, string text)
	{
		if (value.IsNullOrEmptyOrLiteralNull() || text.IsNullOrEmptyOrLiteralNull())
		{
			return false;
		}
		try
		{
			using RSA rSA = RSA.Create();
			rSA.FromXmlString(GetText());
			byte[] bytes = Encoding.UTF8.GetBytes("boosterx-client-config-v1\n" + value);
			return rSA.VerifyData(bytes, Convert.FromBase64String(text), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception, flag: false);
			return false;
		}
	}

	private static byte[] ResolveByte(string value)
	{
		value = value.Replace('-', '+').Replace('_', '/');
		switch (value.Length % 4)
		{
		case 2:
			value += "==";
			break;
		case 3:
			value += "=";
			break;
		}
		return Convert.FromBase64String(value);
	}
}
