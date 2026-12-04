using System;
using System.Collections.Generic;
using System.IO;
using Gameloop.Vdf;
using Gameloop.Vdf.Linq;

namespace BoosterX.Core;

internal sealed class VPropertyManager
{
	private readonly string _text;

	private VProperty _vProperty;

	public VPropertyManager(string value)
	{
		_text = value;
	}

	public string GetText()
	{
		return _text;
	}

	public VPropertyManager ReadFile()
	{
		VdfSerializerSettings settings = new VdfSerializerSettings
		{
			UsesEscapeSequences = true,
			UsesConditionals = true,
			MaximumTokenSize = 8192
		};
		string value = File.ReadAllText(_text);
		_vProperty = VdfConvert.Deserialize(value, settings);
		return this;
	}

	public VToken ResolveVToken(List<string> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		VToken vToken = null;
		if (items.Count < 1)
		{
			return _vProperty;
		}
		foreach (string item in items)
		{
			vToken = ((vToken != null) ? vToken[item] : _vProperty.Value[item]);
			if (vToken == null)
			{
				return null;
			}
		}
		return vToken;
	}

	public string FormatText(List<string> items, string text)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items.Count < 1)
		{
			return ResolveVToken(new List<string> { text })?.ToString();
		}
		return ResolveVToken(items)?.Value<string>(text);
	}

	public VPropertyManager ResolveVPropertyManager(List<string> items, string text, string text2)
	{
		dynamic val = null;
		if (items.Count < 1)
		{
			val = ResolveVToken(items);
			val.Value[text] = new VValue(text2);
		}
		else
		{
			val = ResolveVToken(items);
			val[text] = new VValue(text2);
		}
		return this;
	}

	public void WriteFile()
	{
		File.WriteAllText(_text, VdfConvert.Serialize(_vProperty));
	}
}
