using System;
using System.Collections.Generic;
using System.Linq;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class MaterialIconKindManager2
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly MaterialIconKind _materialIconKind;

	private readonly string _text4;

	private readonly bool _flag;

	private readonly bool _flag2;

	private readonly IReadOnlyList<CoreItem13> _readOnlyList;

	private readonly BoosterXOptionKind13 _boosterXOptionKind13;

	private readonly long _number;

	private readonly long _number2;

	private readonly BoosterXOptionKind24 _boosterXOptionKind24;

	internal MaterialIconKindManager2(string value, string text, string text2, MaterialIconKind materialIconKind, string text4 = null, bool flag5 = false, bool flag6 = false, CoreItem13[] coreItem13Array = null, BoosterXOptionKind13 boosterXOptionKind13 = (BoosterXOptionKind13)0, long count9 = 1785799196L, long count10 = 1785799196L, BoosterXOptionKind24 boosterXOptionKind24 = (BoosterXOptionKind24)1)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		_materialIconKind = materialIconKind;
		_text4 = text4;
		_flag = flag5;
		_flag2 = flag6;
		_readOnlyList = coreItem13Array ?? Array.Empty<CoreItem13>();
		_boosterXOptionKind13 = boosterXOptionKind13;
		_number = count9;
		_number2 = count10;
		_boosterXOptionKind24 = boosterXOptionKind24;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal MaterialIconKind GetMaterialIconKind()
	{
		return _materialIconKind;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal bool GetFlag2()
	{
		return _flag2;
	}

	internal IReadOnlyList<CoreItem13> GetReadOnlyList()
	{
		return _readOnlyList;
	}

	internal BoosterXOptionKind13 GetBoosterXOptionKind13()
	{
		return _boosterXOptionKind13;
	}

	internal long GetNumber()
	{
		return _number;
	}

	internal long GetNumber2()
	{
		return _number2;
	}

	internal BoosterXOptionKind24 GetBoosterXOptionKind24()
	{
		return _boosterXOptionKind24;
	}

	internal bool Validate()
	{
		return GetReadOnlyList().Count > 0;
	}

	internal IEnumerable<string> GetString()
	{
		if (!Validate())
		{
			return new string[1] { GetText4() };
		}
		return GetReadOnlyList().Select((CoreItem13 coreItem133) => coreItem133.GetText()).Where((string value4) => !string.IsNullOrWhiteSpace(value4));
	}

	internal string GetText5()
	{
		return "steam.launcher." + GetText();
	}

	internal bool Validate2()
	{
		return ClientConfigManifestService.GetInstance().Validate("setting", GetText5());
	}

	internal bool Validate3()
	{
		return ClientConfigManifestService.GetInstance().ValidateString("setting", GetText5());
	}

	internal string GetText6()
	{
		return ClientConfigManifestService.GetInstance().FormatText("setting", GetText5());
	}

	internal bool IsValidInt64(long? value)
	{
		if (value.HasValue && value.Value >= GetNumber())
		{
			return value.Value <= GetNumber2();
		}
		return false;
	}

	internal bool IsValidInt642(long? value)
	{
		if (GetBoosterXOptionKind13() == (BoosterXOptionKind13)1)
		{
			return IsValidInt64(value);
		}
		return true;
	}

	internal bool IsValidInt643(long? value)
	{
		if (Validate3())
		{
			if (value.HasValue)
			{
				return ClientConfigManifestService.GetInstance().ValidateString("setting", FormatTextInt64(value.Value));
			}
			return true;
		}
		return false;
	}

	internal string FormatText(long? value)
	{
		if (!Validate3())
		{
			return GetText6();
		}
		if (!value.HasValue)
		{
			return string.Empty;
		}
		return ClientConfigManifestService.GetInstance().FormatText("setting", FormatTextInt64(value.Value));
	}

	internal bool ValidateBoolean(bool enabled)
	{
		return ClientConfigManifestService.GetInstance().ValidateString("setting", "steam.launcher.profile." + (enabled ? "maximum" : "optimal") + "." + GetText());
	}

	private string FormatTextInt64(long value)
	{
		return $"steam.launcher.build.{value}.{GetText()}";
	}
}
