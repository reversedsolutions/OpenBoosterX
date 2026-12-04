using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class KeyModel8
{
	private readonly int _number;

	public string Key { get; set; }

	public string Title { get; }

	public string Summary { get; }

	public IReadOnlyList<KeyModel13> Rows { get; }

	public KeyModel8(string value, string text, IReadOnlyList<KeyModel13> items, int count3)
	{
		Title = value;
		Summary = text;
		Rows = items;
		_number = count3;
	}

	public int GetNumber()
	{
		return _number;
	}

	public IReadOnlyList<string> GetString()
	{
		return new string[1] { Summary }.Concat(Rows.Select((KeyModel13 keyModel133) => keyModel133.Name + ": " + keyModel133.Frame + " / " + keyModel133.Cpu + " / " + keyModel133.Gpu)).Where((string value4) => !string.IsNullOrWhiteSpace(value4)).ToArray();
	}
}
