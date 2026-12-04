using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class VersionModel18
{
	private IReadOnlyList<Uri> _items;

	private string _text;

	public string Version { get; set; }

	public IReadOnlyList<Uri> GetReadOnlyList()
	{
		return _items;
	}

	public void SetReadOnlyList(IReadOnlyList<Uri> items)
	{
		_items = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
