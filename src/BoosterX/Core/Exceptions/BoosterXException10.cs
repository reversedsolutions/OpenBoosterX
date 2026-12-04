using System;
using System.Net;

namespace BoosterX.Core;

internal sealed class BoosterXException10 : Exception
{
	private readonly HttpStatusCode _httpStatusCode;

	private readonly string _text;

	private readonly int _number;

	internal BoosterXException10(HttpStatusCode httpStatusCode, string text, string text2, int count3 = 0)
		: base(text2)
	{
		_httpStatusCode = httpStatusCode;
		_text = text ?? string.Empty;
		_number = Math.Max(0, Math.Min(86400, count3));
	}

	internal HttpStatusCode GetHttpStatusCode()
	{
		return _httpStatusCode;
	}

	internal string GetText()
	{
		return _text;
	}

	internal int GetNumber()
	{
		return _number;
	}
}
