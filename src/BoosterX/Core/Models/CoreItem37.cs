using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoreItem37
{
	private readonly string _text;

	private readonly IReadOnlyList<object> _readOnlyList;

	public CoreItem37(string value, params object[] args)
	{
		_text = value;
		_readOnlyList = args ?? Array.Empty<object>();
	}

	public string GetText()
	{
		return _text;
	}

	public IReadOnlyList<object> GetReadOnlyList()
	{
		return _readOnlyList;
	}
}
