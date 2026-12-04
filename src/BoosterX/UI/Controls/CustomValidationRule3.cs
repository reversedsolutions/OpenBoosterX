using System.Globalization;
using System.Windows.Controls;
using BoosterX.Core;

namespace BoosterX.UI.Controls;

public sealed class CustomValidationRule3 : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo formatProvider)
	{
		string value2 = value as string;
		if (string.IsNullOrWhiteSpace(value2))
		{
			return ValidationResult.ValidResult;
		}
		if (UInt64Helper.TryGetValue(value2, out var _))
		{
			return ValidationResult.ValidResult;
		}
		return new ValidationResult(isValid: false, LocalizationService.GetString("IFEO_ValidationHexOrDecimal"));
	}
}
