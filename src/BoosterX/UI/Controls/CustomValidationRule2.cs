using System.Globalization;
using System.IO;
using System.Windows.Controls;
using BoosterX.Core;

namespace BoosterX.UI.Controls;

public sealed class CustomValidationRule2 : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo formatProvider)
	{
		string text = value as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			return ValidationResult.ValidResult;
		}
		text = text.Trim('"');
		if (text.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
		{
			return new ValidationResult(isValid: false, LocalizationService.GetString("IFEO_ValidationInvalidPath"));
		}
		return ValidationResult.ValidResult;
	}
}
