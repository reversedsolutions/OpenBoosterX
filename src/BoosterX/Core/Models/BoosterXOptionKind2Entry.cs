using System;
using System.Linq;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKind2Entry
{
	private readonly BoosterXOptionKind2 _boosterXOptionKind2;

	private readonly string _text;

	private BoosterXOptionKind2Entry(BoosterXOptionKind2 boosterXOptionKind2, string text)
	{
		_boosterXOptionKind2 = boosterXOptionKind2;
		_text = text;
	}

	internal BoosterXOptionKind2 GetBoosterXOptionKind2()
	{
		return _boosterXOptionKind2;
	}

	internal string GetText()
	{
		return _text;
	}

	internal static bool TryGetValue(string value, out BoosterXOptionKind2Entry boosterXOptionKind2Entry)
	{
		boosterXOptionKind2Entry = null;
		if (!ProtocolHelper.TryGetValue(new string[2] { "--open-uri", value }, out var _))
		{
			return false;
		}
		string text = value.Substring(11);
		if (text.Length == 0)
		{
			boosterXOptionKind2Entry = new BoosterXOptionKind2Entry((BoosterXOptionKind2)0, string.Empty);
			return true;
		}
		if (text.EndsWith("/", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 1);
		}
		string[] array = text.Split('/');
		if (array.Any((string value3) => value3.Length == 0 || value3 == "." || value3 == ".." || value3.Any((char ch4) => (ch4 < 'a' || ch4 > 'z') && (ch4 < 'A' || ch4 > 'Z') && (ch4 < '0' || ch4 > '9') && ch4 != '-' && ch4 != '_' && ch4 != '.')))
		{
			return false;
		}
		BoosterXOptionKind2 boosterXOptionKind;
		switch (array[0].ToLowerInvariant())
		{
		case "fix":
			if (array.Length == 3 && (array[1].Equals("builtin", StringComparison.OrdinalIgnoreCase) || array[1].Equals("catalog", StringComparison.OrdinalIgnoreCase) || array[1].Equals("service", StringComparison.OrdinalIgnoreCase)))
			{
				boosterXOptionKind = (BoosterXOptionKind2)4;
			}
			else
			{
				if (array.Length != 4 || !array[1].Equals("tweak", StringComparison.OrdinalIgnoreCase) || !Guid.TryParseExact(array[2], "D", out var result) || !(result != Guid.Empty))
				{
					break;
				}
				boosterXOptionKind = (BoosterXOptionKind2)4;
			}
			goto IL_01ca;
		case "tweak":
		{
			if (array.Length != 2 || !Guid.TryParseExact(array[1], "D", out var result2) || !(result2 != Guid.Empty))
			{
				break;
			}
			boosterXOptionKind = (BoosterXOptionKind2)2;
			goto IL_01ca;
		}
		case "setting":
			if (array.Length != 2)
			{
				break;
			}
			boosterXOptionKind = (BoosterXOptionKind2)3;
			goto IL_01ca;
		case "page":
			{
				int num = array.Length;
				if ((uint)(num - 2) > 1u)
				{
					break;
				}
				boosterXOptionKind = (BoosterXOptionKind2)1;
				goto IL_01ca;
			}
			IL_01ca:
			boosterXOptionKind2Entry = new BoosterXOptionKind2Entry(boosterXOptionKind, string.Join("/", array.Skip(1)).ToLowerInvariant());
			return true;
		}
		return false;
	}
}
