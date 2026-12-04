using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TitleModel8
{
	private readonly bool _flag;

	public string Id { get; }

	public LocalizedText Title { get; }

	public LocalizedText Description { get; }

	public IReadOnlyList<TitleModel15> Findings { get; }

	public TitleModel8(string value, LocalizedText localizedText, LocalizedText localizedText2, IReadOnlyList<TitleModel15> items, bool flag4 = false)
	{
		Id = value;
		Title = localizedText;
		Description = localizedText2;
		Findings = items ?? Array.Empty<TitleModel15>();
		_flag = flag4;
	}

	public bool GetFlag()
	{
		return _flag;
	}
}
