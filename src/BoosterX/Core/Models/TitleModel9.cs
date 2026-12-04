using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TitleModel9
{
	private readonly IReadOnlyList<string> _readOnlyList;

	public string Id { get; }

	public string Title { get; }

	public TitleModel9(string value, string text, params string[] values)
	{
		Id = value;
		Title = text;
		_readOnlyList = values ?? Array.Empty<string>();
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _readOnlyList;
	}
}
