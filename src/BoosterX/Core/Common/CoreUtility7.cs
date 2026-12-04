using System;

namespace BoosterX.Core;

internal static class CoreUtility7
{
	internal static int CalculateValue(LibreHardwareOption libreHardwareOption, string text)
	{
		switch (libreHardwareOption)
		{
		default:
			return 0;
		case (LibreHardwareOption)0:
			switch (text)
			{
			case "Core Max":
				return 60;
			case "CPU Cores":
				return 80;
			case "CPU Package":
				return 100;
			case "Core (Tdie)":
				return 90;
			case "Core (Tctl)":
				return 85;
			case "Core Average":
				return 70;
			case "Core (Tctl/Tdie)":
				return 95;
			default:
				if (text.StartsWith("Core #", StringComparison.Ordinal))
				{
					return 0;
				}
				return 1;
			}
		case (LibreHardwareOption)1:
			if (!(text == "CPU Total"))
			{
				if (!(text == "Total"))
				{
					return 1;
				}
				return 90;
			}
			return 100;
		case (LibreHardwareOption)2:
			switch (text)
			{
			default:
				return 1;
			case "CPU Cores":
				return 90;
			case "CPU Package":
			case "Package":
				return 100;
			}
		case (LibreHardwareOption)3:
			switch (text)
			{
			case "Cores (Average)":
				return 100;
			default:
				if (text.Contains("Core") && !text.Contains("Effective"))
				{
					return 50;
				}
				if (!text.Contains("Bus") && !text.Contains("Effective"))
				{
					return 10;
				}
				if (!text.Contains("Bus"))
				{
					return 5;
				}
				return 0;
			case "CPU Core #1":
			case "Core #1":
			case "P-Core #1":
				return 90;
			}
		}
	}
}
