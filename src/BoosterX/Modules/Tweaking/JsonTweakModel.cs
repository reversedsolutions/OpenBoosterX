using System;
using System.Collections.Generic;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking;

internal sealed class JsonTweakModel
{
	private readonly IsEditableDto _isEditableDto;

	private readonly Type _type;

	private readonly string _text;

	internal JsonTweakModel(IsEditableDto isEditableDto, Type type, string text2)
	{
		_isEditableDto = isEditableDto;
		_type = type;
		_text = text2;
	}

	internal IsEditableDto GetIsEditableDto()
	{
		return _isEditableDto;
	}

	internal new Type GetType()
	{
		return _type;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return GetIsEditableDto().Name;
	}

	internal string GetText3()
	{
		return GetIsEditableDto().IconPath;
	}

	internal int CalculateValue()
	{
		return GetIsEditableDto().Level;
	}

	internal bool ContainsItem()
	{
		return GetIsEditableDto().Arguments?.Contains("LEVEL") ?? false;
	}

	internal bool ContainsItem2()
	{
		return GetIsEditableDto().Arguments?.Contains("PRO") ?? false;
	}

	internal bool Validate()
	{
		return GetIsEditableDto().ContainsItem();
	}

	internal bool ContainsItem3()
	{
		return GetIsEditableDto().Arguments?.Contains("FUTUREPROOF") ?? false;
	}

	internal IReadOnlyList<string> GetString()
	{
		return GetIsEditableDto().WillBrake ?? new List<string>();
	}

	internal bool Validate2()
	{
		return TweakCheckerService.IsValidIsEditableDto2(GetIsEditableDto());
	}

	internal string FormatText(bool enabled)
	{
		return GetIsEditableDto().FormatText(enabled);
	}

	internal bool Matches(string value)
	{
		return string.Equals(value, "DEFAULT", StringComparison.OrdinalIgnoreCase);
	}

	internal bool Validate3()
	{
		return Matches(FormatText(enabled: false));
	}

	internal int CalculateValueString(string value)
	{
		if (Validate2() && !Validate() && !string.Equals(value, "BEST", StringComparison.OrdinalIgnoreCase))
		{
			return GetIsEditableDto().RamInMB;
		}
		return 0;
	}

	internal int CalculateValue2()
	{
		return CalculateValueString(FormatText(enabled: false));
	}
}
