using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StateModel9
{
	private Guid _guid;

	private LegacyMode _legacyMode;

	private int _number;

	private int _number2;

	private IReadOnlyList<int> _items = Array.Empty<int>();

	private IReadOnlyList<int> _readOnlyList2 = Array.Empty<int>();

	private IReadOnlyDictionary<int, CandidateMode2> _readOnlyDictionary = new Dictionary<int, CandidateMode2>();

	private IReadOnlyList<int> _readOnlyList3 = Array.Empty<int>();

	private int _number3;

	private int? _nullable;

	private string _text;

	private string _text2;

	private TimeSpan _timeSpan;

	private TimeSpan? _timeout;

	private int? _nullable3;

	private int? _nullable4;

	private float? _nullable5;

	private string _text3;

	private BoosterX.UI.UnavailableMode _unavailableMode;

	private string _text4;

	private IReadOnlyDictionary<string, int> _readOnlyDictionary2;

	private bool _flag;

	public NotStartedMode State { get; set; }

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public LegacyMode GetLegacyMode()
	{
		return _legacyMode;
	}

	public void SetLegacyMode(LegacyMode legacyMode)
	{
		_legacyMode = legacyMode;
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

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	public IReadOnlyList<int> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetInt322(IReadOnlyList<int> items)
	{
		_readOnlyList2 = items;
	}

	public IReadOnlyDictionary<int, CandidateMode2> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<int, CandidateMode2> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyList<int> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetInt323(IReadOnlyList<int> items)
	{
		_readOnlyList3 = items;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt324(int? value)
	{
		_nullable = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public TimeSpan? GetNullable2()
	{
		return _timeout;
	}

	public void SetTimeSpan2(TimeSpan? timeout)
	{
		_timeout = timeout;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt325(int? value)
	{
		_nullable3 = value;
	}

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt326(int? value)
	{
		_nullable4 = value;
	}

	public float? GetNullable5()
	{
		return _nullable5;
	}

	public void SetSingle(float? value)
	{
		_nullable5 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public BoosterX.UI.UnavailableMode GetUnavailableMode()
	{
		return _unavailableMode;
	}

	public void SetUnavailableMode(BoosterX.UI.UnavailableMode unavailableMode)
	{
		_unavailableMode = unavailableMode;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary2 = map;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
