using System;
using System.Linq;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class DescriptionModel9
{
	private readonly string _text;

	public string Name { get; }

	public string Description { get; }

	public string Header { get; }

	public MaterialIconKind Icon { get; }

	internal DescriptionModel9(NameDto2 nameDto2)
	{
		Name = LocalizationService.GetString(nameDto2.Name);
		Description = LocalizationService.GetString(nameDto2.Description);
		_text = nameDto2.Header;
		Header = LocalizationService.GetString(nameDto2.Header);
		if (Enum.TryParse<MaterialIconKind>(string.Concat((nameDto2.IconPath ?? string.Empty).Split('-').Select((string value3) => StringExtensions.FormatText2(value3))), out var result))
		{
			Icon = result;
		}
	}

	public string GetText()
	{
		return _text;
	}
}
