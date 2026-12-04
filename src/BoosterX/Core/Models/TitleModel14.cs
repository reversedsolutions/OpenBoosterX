using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class TitleModel14
{
	private readonly IReadOnlyList<string> _items;

	private readonly int _number;

	public string Title { get; }

	public IReadOnlyList<IsHeadingModel> Rows { get; }

	public string Key { get; }

	internal TitleModel14(string value, IReadOnlyList<string> items, int count2 = 0)
	{
		Title = value;
		_items = items;
		_number = count2;
		Rows = items.Select((string value3) => new IsHeadingModel(value3)).ToArray();
	}

	internal TitleModel14(string value, string text, IReadOnlyList<IsHeadingModel> items)
	{
		Key = value;
		Title = text;
		Rows = items;
		_items = items.Select((IsHeadingModel isHeadingModel4) => isHeadingModel4.Name + ": " + isHeadingModel4.Value).ToArray();
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public int GetNumber()
	{
		return _number;
	}
}
