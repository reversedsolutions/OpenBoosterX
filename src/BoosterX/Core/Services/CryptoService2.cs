using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CryptoService2
{
	private static string _text;

	public static void ComputeHash(string value)
	{
		string text = BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes("Bearer " + value))).Replace("-", string.Empty);
		BoosterXApiClient.Text2 = text;
	}

	public static string GetString()
	{
		return _text;
	}

	public static void SetString(string value)
	{
		_text = value;
	}

	public static async void RunAction(string value, double amount)
	{
		DateTime dateTime = DateTime.Parse(value).ToUniversalTime().AddMilliseconds(amount);
		DateTime dateTime2 = DateTime.UtcNow;
		bool flag = true;
		while (true)
		{
			SHA256 sHA = SHA256.Create();
			if (flag)
			{
				flag = false;
				string s = dateTime.ToString("dd/MM/yyyy").Replace('.', '/');
				SetString(BitConverter.ToString(sHA.ComputeHash(Encoding.ASCII.GetBytes(s))).Replace("-", string.Empty));
				DateTime dateTime3 = dateTime.Date + TimeSpan.FromDays(1.0);
				dateTime2 = dateTime3;
				await Task.Delay(dateTime3 - dateTime);
			}
			string s2 = dateTime2.ToString("dd/MM/yyyy").Replace('.', '/');
			SetString(BitConverter.ToString(sHA.ComputeHash(Encoding.ASCII.GetBytes(s2))));
			await Task.Delay(TimeSpan.FromDays(1.0));
			dateTime2 += TimeSpan.FromDays(1.0);
		}
	}
}
