using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;

namespace BoosterX.Core;

internal static class WmiQueryHelper3
{
	internal sealed class NameItem
	{
		private readonly string _text;

		public string Name { get; }

		public NameItem(string value, string text)
		{
			Name = value;
			_text = text;
		}

		public string GetText()
		{
			return _text;
		}
	}

	private static readonly Lazy<IReadOnlyList<NameItem>> _lazy = new Lazy<IReadOnlyList<NameItem>>(QueryWmi);

	public static string GetText()
	{
		return FormatTextString("10DE");
	}

	public static string FormatText(string value)
	{
		if (!TryGetValue(value, out var text2, out var text3))
		{
			return string.Empty;
		}
		string text = "VEN_" + text2 + "&DEV_" + text3;
		NameItem nameItem3 = _lazy.Value.FirstOrDefault((NameItem nameItem2) => nameItem2.GetText().IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
		string text4;
		if (nameItem3 != null)
		{
			text4 = nameItem3.Name;
			if (text4 != null)
			{
				goto IL_0062;
			}
		}
		text4 = FormatTextString(text2);
		goto IL_0062;
		IL_0062:
		return text4;
	}

	public static string GetText2()
	{
		List<string> source = _lazy.Value.Select((NameItem nameItem8) => nameItem8.Name).ToList();
		string text = source.FirstOrDefault((string value9) => value9.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		string text2 = source.FirstOrDefault((string value10) => value10.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 && value10.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 && value10.IndexOf("Graphics", StringComparison.OrdinalIgnoreCase) >= 0);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return source.FirstOrDefault((string value11) => value11.IndexOf("Integrated", StringComparison.OrdinalIgnoreCase) >= 0) ?? string.Empty;
	}

	internal static bool TryGetValue(string value, out string text, out string text2)
	{
		text = string.Empty;
		text2 = string.Empty;
		if (!string.IsNullOrWhiteSpace(value) && value.StartsWith("id,", StringComparison.OrdinalIgnoreCase))
		{
			int num = value.IndexOf(':');
			if (num >= 0 && num + 9 <= value.Length)
			{
				string text3 = value.Substring(num + 1, 8);
				if (text3.Any((char ch12) => !Uri.IsHexDigit(ch12)))
				{
					return false;
				}
				text2 = text3.Substring(0, 4).ToUpperInvariant();
				text = text3.Substring(4, 4).ToUpperInvariant();
				return true;
			}
			return false;
		}
		return false;
	}

	private static string FormatTextString(string value)
	{
		string text = "VEN_" + value;
		NameItem nameItem6 = _lazy.Value.FirstOrDefault((NameItem nameItem4) => nameItem4.GetText().IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
		if (nameItem6 != null)
		{
			return nameItem6.Name;
		}
		string text2 = value.ToUpperInvariant() switch
		{
			"1002" => "AMD", 
			"8086" => "Intel", 
			"10DE" => "NVIDIA", 
			_ => string.Empty, 
		};
		if (string.IsNullOrEmpty(text2))
		{
			return string.Empty;
		}
		NameItem nameItem7 = _lazy.Value.FirstOrDefault((NameItem nameItem5) => nameItem5.Name.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0);
		string text3;
		if (nameItem7 != null)
		{
			text3 = nameItem7.Name;
			if (text3 != null)
			{
				goto IL_00d3;
			}
		}
		text3 = string.Empty;
		goto IL_00d3;
		IL_00d3:
		return text3;
	}

	private static IReadOnlyList<NameItem> QueryWmi()
	{
		List<NameItem> list = new List<NameItem>();
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, PNPDeviceID FROM Win32_VideoController");
			try
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					if (item is ManagementObject managementObject)
					{
						string value = managementObject["Name"]?.ToString()?.Trim();
						string text = managementObject["PNPDeviceID"]?.ToString()?.Trim();
						if (!string.IsNullOrWhiteSpace(value))
						{
							list.Add(new NameItem(value, text ?? string.Empty));
						}
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
		}
		return list.GroupBy((NameItem nameItem13) => (!string.IsNullOrEmpty(nameItem13.GetText())) ? ("PNP:" + nameItem13.GetText()) : ("NAME:" + nameItem13.Name), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, NameItem> grouping14) => grouping14.First()).ToList();
	}
}
