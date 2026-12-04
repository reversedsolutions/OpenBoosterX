using System.IO;

namespace BoosterX.Core;

internal sealed class Int64Handler2
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly long? _nullable;

	internal Int64Handler2(string value, string text, string text2, long? count3 = null)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		_nullable = count3;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal long? GetNullable()
	{
		return _nullable;
	}

	internal bool Validate()
	{
		if (!string.IsNullOrWhiteSpace(GetText()))
		{
			return File.Exists(GetText2());
		}
		return false;
	}
}
