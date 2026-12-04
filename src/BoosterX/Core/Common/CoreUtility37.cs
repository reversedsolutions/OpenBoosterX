using System.IO;

namespace BoosterX.Core;

internal static class CoreUtility37
{
	public static string FormatText(string value)
	{
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0015;
			}
		}
		text = string.Empty;
		goto IL_0015;
		IL_0015:
		return text;
	}

	public static bool Validate(string value)
	{
		return Path.IsPathRooted(value);
	}
}
