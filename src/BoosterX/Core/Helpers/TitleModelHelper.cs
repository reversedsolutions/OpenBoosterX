using System;
using System.Linq;

namespace BoosterX.Core;

internal static class TitleModelHelper
{
	internal static bool IsValidTitleModel2(TitleModel2 titleModel2)
	{
		if (titleModel2.CatalogVersion < 2 && Matches(titleModel2.ModelId, titleModel2.ModelIndex))
		{
			titleModel2.ModelId = "reasoner";
			titleModel2.ModelIndex = 2;
			titleModel2.ReasoningEffort = "low";
			return true;
		}
		return false;
	}

	internal static bool Matches(string value, int count)
	{
		if (!string.Equals(value, "elite", StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return count == 1;
			}
			return false;
		}
		return true;
	}

	internal static string FormatText(DisplayNameModel11 displayNameModel11, string text)
	{
		if (displayNameModel11 == null || !displayNameModel11.SupportsReasoning)
		{
			return string.Empty;
		}
		if (!displayNameModel11.ReasoningLevels.Contains(text))
		{
			return displayNameModel11.DefaultReasoningEffort;
		}
		return text;
	}
}
