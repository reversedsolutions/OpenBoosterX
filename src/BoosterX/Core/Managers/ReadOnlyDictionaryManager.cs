using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ReadOnlyDictionaryManager
{
	private bool _flag;

	private string _text;

	private IReadOnlyDictionary<int, SourceModel> _readOnlyDictionary = new Dictionary<int, SourceModel>();

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public IReadOnlyDictionary<int, SourceModel> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<int, SourceModel> map)
	{
		_readOnlyDictionary = map;
	}
}
