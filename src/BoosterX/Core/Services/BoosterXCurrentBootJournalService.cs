using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class BoosterXCurrentBootJournalService
{
	private string _text;

	private string _text2;

	private string _text3 = "BoosterXCurrentBootJournal";

	private DateTime? _timestamp;

	private ReasonKind3 _reasonKind3;

	private bool _flag;

	private bool _flag2;

	private IReadOnlyDictionary<AmdPboControl, ScopeModel> _readOnlyDictionary = new Dictionary<AmdPboControl, ScopeModel>();

	private IReadOnlyDictionary<AmdPboControl, ScopeModel> _readOnlyDictionary2 = new Dictionary<AmdPboControl, ScopeModel>();

	private IReadOnlyDictionary<string, ScopeModel> _readOnlyDictionary3 = new Dictionary<string, ScopeModel>();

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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public DateTime? GetNullable()
	{
		return _timestamp;
	}

	public void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	public ReasonKind3 GetReasonKind3()
	{
		return _reasonKind3;
	}

	public void SetReasonKind3(ReasonKind3 reasonKind3)
	{
		_reasonKind3 = reasonKind3;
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

	public IReadOnlyDictionary<AmdPboControl, ScopeModel> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, ScopeModel> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<AmdPboControl, ScopeModel> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<AmdPboControl, ScopeModel> map)
	{
		_readOnlyDictionary2 = map;
	}

	public IReadOnlyDictionary<string, ScopeModel> GetReadOnlyDictionary3()
	{
		return _readOnlyDictionary3;
	}

	public void SetReadOnlyDictionary3(IReadOnlyDictionary<string, ScopeModel> map)
	{
		_readOnlyDictionary3 = map;
	}
}
