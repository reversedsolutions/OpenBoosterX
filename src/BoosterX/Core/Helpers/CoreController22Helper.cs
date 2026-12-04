using System;
using System.IO;

namespace BoosterX.Core;

internal static class CoreController22Helper
{
	public static CoreController22 ResolveCoreController22(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		value = value.Trim();
		if (value.StartsWith("\"", StringComparison.Ordinal))
		{
			int num = value.IndexOf('"', 1);
			if (num > 1)
			{
				CoreController22 coreController = new CoreController22();
				coreController.SetText(value.Substring(1, num - 1));
				coreController.SetTextString(value.Substring(num + 1).Trim());
				return coreController;
			}
		}
		int num2 = value.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
		if (num2 > 0)
		{
			CoreController22 coreController2 = new CoreController22();
			coreController2.SetText(value.Substring(0, num2 + 4).Trim());
			coreController2.SetTextString(value.Substring(num2 + 4).Trim());
			return coreController2;
		}
		int num3 = value.IndexOf(' ');
		if (num3 > 0)
		{
			string text = value.Substring(0, num3).Trim();
			if (File.Exists(Environment.ExpandEnvironmentVariables(text)))
			{
				CoreController22 coreController3 = new CoreController22();
				coreController3.SetText(text);
				coreController3.SetTextString(value.Substring(num3 + 1).Trim());
				return coreController3;
			}
		}
		CoreController22 coreController4 = new CoreController22();
		coreController4.SetFlag(enabled: true);
		coreController4.SetText(value);
		return coreController4;
	}
}
