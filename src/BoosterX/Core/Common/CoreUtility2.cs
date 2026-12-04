using System.Text.RegularExpressions;

namespace BoosterX.Core;

internal static class CoreUtility2
{
	private static readonly Regex _regex = new Regex("S-1-(?:\\d+-){2,}\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("sha256:[a-f0-9]{32,128}", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex3 = new Regex("\\{[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}\\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex4 = new Regex("_[a-f0-9]{32}", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex5 = new Regex("[_\\-\\s]+$", RegexOptions.Compiled);

	public static string NormalizeText(string value)
	{
		string input = value ?? string.Empty;
		input = _regex.Replace(input, string.Empty);
		input = _regex2.Replace(input, string.Empty);
		input = _regex3.Replace(input, string.Empty);
		input = _regex4.Replace(input, string.Empty);
		return _regex5.Replace(input.Trim(), string.Empty);
	}

	public static string FormatText(string value, string text)
	{
		string text2 = (string.IsNullOrWhiteSpace(value) ? "Legacy" : value.Trim());
		return "autorun:" + text2.ToLowerInvariant() + ":" + NormalizeText(text).ToLowerInvariant();
	}
}
