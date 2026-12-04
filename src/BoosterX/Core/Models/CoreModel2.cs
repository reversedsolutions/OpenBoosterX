using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoreModel2
{
	private CoreItem16 _coreItem16;

	private UInt32Entry2 _uInt32Entry2;

	private int _number;

	private LegacyMode _legacyMode;

	private int _number2;

	private AlgorithmVersionModel _algorithmVersionModel;

	private Guid _guid;

	private int _number3;

	private IReadOnlyList<int> _items = Array.Empty<int>();

	private IReadOnlyDictionary<string, int> _readOnlyDictionary;

	private IReadOnlyDictionary<int, int> _readOnlyDictionary2;

	private IReadOnlyDictionary<int, int> _readOnlyDictionary3;

	private AmdAutoCoOption _amdAutoCoOption;

	private bool _flag;

	private bool _flag2;

	private BootIdentityModel _bootIdentityModel;

	private string _text;

	private Action<string> _callback;

	private Action<string, IReadOnlyList<int>> _action2;

	private string _text2;

	public NormalizedCoreIndexModel Core { get; set; }

	public bool Baseline { get; set; }

	public CoreItem16 GetCoreItem16()
	{
		return _coreItem16;
	}

	public void SetCoreItem16(CoreItem16 coreItem16)
	{
		_coreItem16 = coreItem16;
	}

	public UInt32Entry2 GetUInt32Entry2()
	{
		return _uInt32Entry2;
	}

	public void SetUInt32Entry2(UInt32Entry2 uInt32Entry2)
	{
		_uInt32Entry2 = uInt32Entry2;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public LegacyMode GetLegacyMode()
	{
		return _legacyMode;
	}

	public void SetLegacyMode(LegacyMode legacyMode)
	{
		_legacyMode = legacyMode;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public AlgorithmVersionModel GetAlgorithmVersionModel()
	{
		return _algorithmVersionModel;
	}

	public void SetAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel)
	{
		_algorithmVersionModel = algorithmVersionModel;
	}

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<int, int> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<int, int> map)
	{
		_readOnlyDictionary2 = map;
	}

	public IReadOnlyDictionary<int, int> GetReadOnlyDictionary3()
	{
		return _readOnlyDictionary3;
	}

	public void SetReadOnlyDictionary3(IReadOnlyDictionary<int, int> map)
	{
		_readOnlyDictionary3 = map;
	}

	public AmdAutoCoOption GetAmdAutoCoOption()
	{
		return _amdAutoCoOption;
	}

	public void SetAmdAutoCoOption(AmdAutoCoOption amdAutoCoOption)
	{
		_amdAutoCoOption = amdAutoCoOption;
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

	public bool Validate()
	{
		bool result;
		if (!(result = GetFlag2() || GetReadOnlyList().Count > 1))
		{
			LegacyMode legacyMode = GetLegacyMode();
			bool flag = (((uint)(legacyMode - 10) <= 7u || (uint)(legacyMode - 19) <= 1u) ? true : false);
			result = flag;
		}
		return result;
	}

	public BootIdentityModel GetBootIdentityModel()
	{
		return _bootIdentityModel;
	}

	public void SetBootIdentityModel(BootIdentityModel bootIdentityModel)
	{
		_bootIdentityModel = bootIdentityModel;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public Action<string> GetAction()
	{
		return _callback;
	}

	public void SetString(Action<string> callback)
	{
		_callback = callback;
	}

	public Action<string, IReadOnlyList<int>> GetAction2()
	{
		return _action2;
	}

	public void SetString2(Action<string, IReadOnlyList<int>> callback)
	{
		_action2 = callback;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}
}
