using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using BoosterX.Core;

namespace BoosterX.UI.Controls;

public sealed class CustomValidationRule : ValidationRule
{
	private static readonly Regex _regex = new Regex("^[a-zA-Z0-9_.-]+\\.exe$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public override ValidationResult Validate(object value, CultureInfo formatProvider)
	{
		string text = value as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			return new ValidationResult(isValid: false, LocalizationService.GetString("IFEO_ValidationEnterExe"));
		}
		text = text.Trim();
		if (!text.Contains(Path.DirectorySeparatorChar) && !text.Contains(Path.AltDirectorySeparatorChar))
		{
			if (!_regex.IsMatch(text))
			{
				return new ValidationResult(isValid: false, LocalizationService.GetString("IFEO_ValidationEndsWithExe"));
			}
			return ValidationResult.ValidResult;
		}
		return new ValidationResult(isValid: false, LocalizationService.GetString("IFEO_ValidationNameOnly"));
	}
}
