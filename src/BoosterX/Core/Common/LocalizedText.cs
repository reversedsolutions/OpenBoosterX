using System;
using System.Globalization;

namespace BoosterX.Core;

internal sealed class LocalizedText
{
	private readonly string _text;

	private readonly string _text2;

	private readonly object[] __object;

	private LocalizedText(string value, string text, object[] args)
	{
		_text = value;
		_text2 = text;
		__object = args ?? Array.Empty<object>();
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}

	public object[] GetObject()
	{
		return __object;
	}

	public static LocalizedText Create(string value, object[] args)
	{
		return new LocalizedText(value, null, args);
	}

	public static LocalizedText CreateString(string value)
	{
		return new LocalizedText(null, value ?? string.Empty, null);
	}

	public string GetText3()
	{
		if (GetText() == null)
		{
			return GetText2() ?? string.Empty;
		}
		string @string = LocalizationService.GetString(GetText());
		if (GetObject().Length != 0)
		{
			return string.Format(CultureInfo.CurrentCulture, @string, GetObject());
		}
		return @string;
	}
}
