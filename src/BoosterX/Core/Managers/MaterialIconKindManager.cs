using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class MaterialIconKindManager
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly MaterialIconKind _materialIconKind;

	private readonly string[] __string;

	private readonly bool _flag;

	private readonly bool? _nullable;

	private readonly bool? _nullable2;

	private readonly LocalMode _localMode;

	private readonly string _text4;

	private readonly IReadOnlyList<CoreItem2> _readOnlyList;

	private readonly bool? _nullable3;

	private readonly string _text5;

	private readonly string _text6;

	private readonly string _text7;

	private readonly BoosterXOptionKind31 _boosterXOptionKind31;

	private readonly string _text8;

	private readonly string _text9;

	private readonly BoosterXOptionKind39 _boosterXOptionKind39;

	private readonly bool _flag2;

	private readonly long _number;

	private readonly long _number2;

	private readonly BoosterXOptionKind24 _boosterXOptionKind24;

	private readonly bool _flag3;

	internal MaterialIconKindManager(string value, string text, string text2, MaterialIconKind materialIconKind, string[] values, bool flag5, bool? flag6, bool? flag7, LocalMode localMode = LocalMode.Local, string text9 = null, CoreItem2[] coreItem2Array = null, bool? flag11 = null, string text12 = null, string text13 = null, string text14 = null, BoosterXOptionKind31 boosterXOptionKind31 = (BoosterXOptionKind31)0, string text16 = null, string text17 = null, BoosterXOptionKind39 boosterXOptionKind39 = (BoosterXOptionKind39)0, bool flag19 = false, long count20 = 1785799196L, long count21 = 1785799196L, BoosterXOptionKind24 boosterXOptionKind24 = (BoosterXOptionKind24)0, bool flag23 = false)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		_materialIconKind = materialIconKind;
		__string = values ?? Array.Empty<string>();
		_flag = flag5;
		_nullable = flag6;
		_nullable2 = flag7;
		_localMode = localMode;
		_text4 = text9;
		_readOnlyList = coreItem2Array ?? Array.Empty<CoreItem2>();
		_nullable3 = flag11;
		_text5 = text12;
		_text6 = text13;
		_text7 = text14;
		_boosterXOptionKind31 = boosterXOptionKind31;
		_text8 = text16;
		_text9 = text17;
		_boosterXOptionKind39 = boosterXOptionKind39;
		_flag2 = flag19;
		_number = count20;
		_number2 = count21;
		_boosterXOptionKind24 = boosterXOptionKind24;
		_flag3 = flag23;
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

	internal string[] GetString()
	{
		return __string;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal bool? GetNullable()
	{
		return _nullable;
	}

	internal bool? GetNullable2()
	{
		return _nullable2;
	}

	internal LocalMode GetLocalMode()
	{
		return _localMode;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal IReadOnlyList<CoreItem2> GetReadOnlyList()
	{
		return _readOnlyList;
	}

	internal bool? GetNullable3()
	{
		return _nullable3;
	}

	internal string GetText5()
	{
		return _text5;
	}

	internal string GetText6()
	{
		return _text6;
	}

	internal string GetText7()
	{
		return _text7;
	}

	internal BoosterXOptionKind31 GetBoosterXOptionKind31()
	{
		return _boosterXOptionKind31;
	}

	internal string GetText8()
	{
		return _text8;
	}

	internal string GetText9()
	{
		return _text9;
	}

	internal BoosterXOptionKind39 GetBoosterXOptionKind39()
	{
		return _boosterXOptionKind39;
	}

	internal bool GetFlag2()
	{
		return _flag2;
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

	internal bool GetFlag3()
	{
		return _flag3;
	}

	internal bool Validate()
	{
		if (!string.IsNullOrWhiteSpace(GetText8()))
		{
			return !string.IsNullOrWhiteSpace(GetText9());
		}
		return false;
	}

	internal bool Validate2()
	{
		return GetReadOnlyList().Count > 0;
	}

	internal string GetText10()
	{
		return "steam." + GetText();
	}

	internal bool Validate3()
	{
		return ClientConfigManifestService.GetInstance().Validate("setting", GetText10());
	}

	internal bool Validate4()
	{
		return ClientConfigManifestService.GetInstance().ValidateString("setting", GetText10());
	}

	internal string GetText11()
	{
		return ClientConfigManifestService.GetInstance().FormatText("setting", GetText10());
	}

	internal bool ValidateString(string value)
	{
		return ClientConfigManifestService.GetInstance().ValidateString("setting", "steam.profile." + value + "." + GetText());
	}

	internal bool TryGetValue(ExistsModel existsModel, out bool flag)
	{
		flag = false;
		if (existsModel == null)
		{
			return false;
		}
		if (!existsModel.Exists)
		{
			if (!GetNullable3().HasValue)
			{
				return false;
			}
			flag = GetNullable3().Value;
			return true;
		}
		if (!(existsModel.Value == "1") && !string.Equals(existsModel.Value, "true", StringComparison.OrdinalIgnoreCase))
		{
			if (!(existsModel.Value == "0") && !string.Equals(existsModel.Value, "false", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			flag = GetFlag();
			return true;
		}
		flag = !GetFlag();
		return true;
	}

	internal bool TryGetValueExistsModel(ExistsModel existsModel, out string text)
	{
		text = null;
		if (existsModel == null)
		{
			return false;
		}
		text = (existsModel.Exists ? existsModel.Value : GetText5());
		return !string.IsNullOrWhiteSpace(text);
	}

	internal ExistsModel ResolveExistsModel(bool enabled)
	{
		return ExistsModel.CreateString((GetText4() != null) ? (enabled ^ GetFlag()).ToString().ToLowerInvariant() : ((enabled ^ GetFlag()) ? "1" : "0"), (GetText4() == null) ? (GetString().Length - 1) : GetString().Length);
	}

	internal ExistsModel ResolveExistsModelString(string value)
	{
		return ExistsModel.CreateString(value, GetString().Length - 1);
	}

	internal ExistsModel ResolveExistsModelDictionaryManager3(DictionaryManager3 dictionaryManager3)
	{
		if (!dictionaryManager3.TryGetValue(GetString(), out var text))
		{
			return ExistsModel.Create(dictionaryManager3.CalculateValue(GetString()));
		}
		if (GetText4() == null)
		{
			return ExistsModel.CreateString(text, GetString().Length - 1);
		}
		NameModel4 nameModel = JObject.CreateString(text).GetNameModel4().FirstOrDefault(Matches);
		if (nameModel != null)
		{
			return ExistsModel.CreateString(JsonConvert.FormatText13(nameModel.Value, (JsonSerializerResult3)0), GetString().Length);
		}
		return ExistsModel.Create(GetString().Length);
	}

	internal string FormatText(string value, ExistsModel existsModel)
	{
		DictionaryManager3 dictionaryManager = new DictionaryManager3(value);
		if (GetText4() == null)
		{
			if (!existsModel.Exists)
			{
				return dictionaryManager.FormatText(GetString(), existsModel.ParentDepth);
			}
			return dictionaryManager.BuildText(GetString(), existsModel.Value);
		}
		string text;
		JObject jObject = (dictionaryManager.TryGetValue(GetString(), out text) ? JObject.CreateString(text) : new JObject());
		NameModel4 nameModel = jObject.GetNameModel4().FirstOrDefault(MatchesNameModel4);
		if (existsModel.Exists)
		{
			ParentModel parentModel = ParentModel.CreateString(existsModel.Value);
			if (nameModel == null)
			{
				jObject.Add(GetText4(), parentModel);
			}
			else
			{
				nameModel.Value = parentModel;
			}
		}
		else
		{
			nameModel?.RunAction8();
		}
		if (!existsModel.Exists && !jObject.GetNameModel4().Any() && existsModel.ParentDepth < GetString().Length)
		{
			return dictionaryManager.FormatText(GetString(), existsModel.ParentDepth);
		}
		return dictionaryManager.BuildText(GetString(), JsonConvert.FormatText13(jObject, (JsonSerializerResult3)0));
	}

	private bool Matches(NameModel4 nameModel4)
	{
		return string.Equals(nameModel4.Name, GetText4(), StringComparison.OrdinalIgnoreCase);
	}

	private bool MatchesNameModel4(NameModel4 nameModel4)
	{
		return string.Equals(nameModel4.Name, GetText4(), StringComparison.OrdinalIgnoreCase);
	}
}
