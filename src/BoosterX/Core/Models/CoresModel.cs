using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CoresModel
{
	private string _text;

	private RestoreStatus _restoreStatus;

	private string _text2;

	private bool? _nullable;

	private bool _flag;

	private bool _flag2;

	private int _number;

	private int _number2;

	private int _number3;

	private double _amount;

	private IReadOnlyList<CandidateModel> _items = Array.Empty<CandidateModel>();

	private int? _nullable2;

	private bool _flag3;

	private bool _flag4;

	private Guid _guid;

	private CandidateMode2 _candidateMode2;

	private IReadOnlyDictionary<string, int> _readOnlyDictionary = new Dictionary<string, int>();

	private AmdWindowsValidationScope _amdWindowsValidationScope;

	private string _text3;

	private bool _flag5;

	private VersionModel17 _versionModel17;

	private string _text4;

	private string _text5;

	private BeforeDispatchMode _beforeDispatchMode;

	private bool _flag6;

	private bool _flag7;

	private bool _flag8;

	private BoosterX.UI.UnavailableMode _unavailableMode;

	private string _text6;

	private bool _flag9;

	public NotStartedMode State { get; set; }

	public IReadOnlyList<RecommendedValueModel> Cores { get; set; } = Array.Empty<RecommendedValueModel>();


	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public RestoreStatus GetRestoreStatus()
	{
		return _restoreStatus;
	}

	public void SetRestoreStatus(RestoreStatus restoreStatus)
	{
		_restoreStatus = restoreStatus;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public IReadOnlyList<CandidateModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCandidateModel(IReadOnlyList<CandidateModel> items)
	{
		_items = items;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt32(int? value)
	{
		_nullable2 = value;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public CandidateMode2 GetCandidateMode2()
	{
		return _candidateMode2;
	}

	public void SetCandidateMode2(CandidateMode2 candidateMode2)
	{
		_candidateMode2 = candidateMode2;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary = map;
	}

	public AmdWindowsValidationScope GetAmdWindowsValidationScope()
	{
		return _amdWindowsValidationScope;
	}

	public void SetAmdWindowsValidationScope(AmdWindowsValidationScope amdWindowsValidationScope)
	{
		_amdWindowsValidationScope = amdWindowsValidationScope;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public VersionModel17 GetVersionModel17()
	{
		return _versionModel17;
	}

	public void SetVersionModel17(VersionModel17 versionModel17)
	{
		_versionModel17 = versionModel17;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	public BeforeDispatchMode GetBeforeDispatchMode()
	{
		return _beforeDispatchMode;
	}

	public void SetBeforeDispatchMode(BeforeDispatchMode beforeDispatchMode)
	{
		_beforeDispatchMode = beforeDispatchMode;
	}

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}

	public bool GetFlag7()
	{
		return _flag7;
	}

	public void SetFlag6(bool enabled)
	{
		_flag7 = enabled;
	}

	public bool GetFlag8()
	{
		return _flag8;
	}

	public void SetFlag7(bool enabled)
	{
		_flag8 = enabled;
	}

	public BoosterX.UI.UnavailableMode GetUnavailableMode()
	{
		return _unavailableMode;
	}

	public void SetUnavailableMode(BoosterX.UI.UnavailableMode unavailableMode)
	{
		_unavailableMode = unavailableMode;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}

	public bool GetFlag9()
	{
		return _flag9;
	}

	public void SetFlag8(bool enabled)
	{
		_flag9 = enabled;
	}
}
