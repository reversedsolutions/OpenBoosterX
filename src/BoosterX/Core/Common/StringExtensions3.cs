using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

public static class StringExtensions3
{
	public static string FormatText(this string value)
	{
		IEnumerable<char> values = value.ToCharArray().Reverse();
		return string.Join(string.Empty, values);
	}
}
