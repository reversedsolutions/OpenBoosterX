using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BoosterX.Core;

internal static class CoreUtility8
{
	public static PowerShellUtilsHelper.NameItem ResolveNameItem(IReadOnlyList<PowerShellUtilsHelper.NameItem> items, string text, string text2, string text3)
	{
		if (items != null && items.Count != 0)
		{
			PowerShellUtilsHelper.NameItem nameItem5 = items.FirstOrDefault((PowerShellUtilsHelper.NameItem nameItem2) => string.Equals(nameItem2.GetText3(), text, StringComparison.OrdinalIgnoreCase));
			if (nameItem5 == null)
			{
				nameItem5 = items.FirstOrDefault((PowerShellUtilsHelper.NameItem nameItem3) => string.Equals(nameItem3.GetText4(), text2, StringComparison.OrdinalIgnoreCase));
			}
			text3 = (string.IsNullOrWhiteSpace(text3) ? FormatTextString(text) : text3);
			return nameItem5 ?? items.FirstOrDefault((PowerShellUtilsHelper.NameItem nameItem4) => string.Equals(nameItem4.Name, text3, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	public static string FormatText(PowerShellUtilsHelper.NameItem nameItem, string text)
	{
		if (nameItem != null && !string.IsNullOrWhiteSpace(nameItem.DisplayName) && !nameItem.DisplayName.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
		{
			return nameItem.DisplayName.Trim();
		}
		string text2;
		if (string.IsNullOrWhiteSpace(nameItem?.Name))
		{
			text2 = text;
			if (text2 == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text2 = nameItem.Name.Trim();
		}
		return text2;
	}

	public static string FormatTextNameItem(PowerShellUtilsHelper.NameItem nameItem)
	{
		if (nameItem != null && !string.IsNullOrWhiteSpace(nameItem.InstallLocation) && Directory.Exists(nameItem.InstallLocation))
		{
			return ProcessUtilsHelper.CopyFile(nameItem.InstallLocation);
		}
		return string.Empty;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf('_');
		if (num <= 0)
		{
			return value;
		}
		return value.Substring(0, num);
	}
}
