using System.Globalization;

namespace BoosterX.Core;

internal static class UInt64Helper3
{
	private static readonly string[] _entries = new string[7]
	{
		string.Empty,
		"K",
		"M",
		"B",
		"T",
		"Q",
		"Qi"
	};

	public static string FormatText(ulong value)
	{
		double num = value;
		int num2 = 0;
		while (!(num < 1000.0) && num2 < _entries.Length - 1)
		{
			num /= 1000.0;
			num2++;
		}
		string text = ((num2 == 0) ? "N0" : "0.#");
		return num.ToString(text, CultureInfo.CurrentCulture) + _entries[num2];
	}
}
