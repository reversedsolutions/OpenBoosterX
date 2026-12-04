using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CoreController7
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public static string Text = string.Empty;

	public static string Text2 = string.Empty;

	public static string Text3 = string.Empty;

	private static List<string> _list = new List<string> { "https://api.ipify.org", "https://ipinfo.io/ip", "https://icanhazip.com/", "https://checkip.amazonaws.com/", "https://wtfismyip.com/text", "http://api.ipify.org", "http://ipinfo.io/ip", "http://icanhazip.com/", "http://checkip.amazonaws.com/", "http://wtfismyip.com/text" };

	public static async Task<string> SendHttpRequestAsync()
	{
		await _semaphore.WaitAsync();
		try
		{
			if (Text != string.Empty && Text != "No connection")
			{
				return Text;
			}
			HttpClient httpClient = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(2.0)
			};
			string text = string.Empty;
			foreach (string item in _list)
			{
				try
				{
					text = await httpClient.GetStringAsync(item);
				}
				catch
				{
				}
				finally
				{
					text = text.Replace("\n", string.Empty);
				}
				if (Validate(text))
				{
					break;
				}
			}
			if (!(text == string.Empty) && text.Contains("."))
			{
				Text = text;
				return Text;
			}
			return "No connection";
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task<string> GetTextAsync()
	{
		if (Text2 != string.Empty)
		{
			return Text2;
		}
		return await Task.Run(delegate
		{
			try
			{
				List<string> list = new List<string>();
				IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
				foreach (IPAddress iPAddress in addressList)
				{
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
					{
						list.Add(iPAddress.ToString());
					}
				}
				Text2 = list.Last();
			}
			catch
			{
			}
			finally
			{
				if (Text2 == string.Empty)
				{
					Text2 = "1";
				}
			}
			return Text2;
		});
	}

	public static async Task<string> GetTextAsync2()
	{
		if (Text3 != string.Empty)
		{
			return Text3;
		}
		return await Task.Run(delegate
		{
			try
			{
				Text3 = NetworkInterface.GetAllNetworkInterfaces().Where((NetworkInterface networkInterfa9) => networkInterfa9.OperationalStatus == OperationalStatus.Up).Select((NetworkInterface networkInterfa10) => networkInterfa10.GetPhysicalAddress().ToString())
					.FirstOrDefault();
			}
			catch
			{
			}
			finally
			{
				if (Text3 == string.Empty)
				{
					Text3 = "1";
				}
			}
			return Text3;
		});
	}

	public static bool Validate(string value)
	{
		if (IPAddress.TryParse(value, out var address))
		{
			if (address.AddressFamily == AddressFamily.InterNetwork)
			{
				return true;
			}
			if (address.AddressFamily == AddressFamily.InterNetworkV6)
			{
				return true;
			}
		}
		return false;
	}
}
