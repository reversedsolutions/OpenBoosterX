using System;

namespace BoosterX.Core;

internal sealed class CoreController23
{
	internal enum Kind
	{

	}

	private string _text;

	private int _count;

	private readonly string _name = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

	private readonly int _count2 = 16;

	private bool _isEnabled;

	internal void RunAction()
	{
		_text = GetText4();
		_count = 1;
		_isEnabled = true;
	}

	protected static int CalculateValue(Kind kind)
	{
		return (int)kind;
	}

	private bool Validate()
	{
		int num = (int)Math.Floor(Math.Log10(_count) + 1.0);
		if (_text.Length + 1 + num + 1 + 1 > CalculateValue((Kind)12))
		{
			return false;
		}
		return true;
	}

	private bool ValidateInt32(int value)
	{
		if (value - 1 == int.MaxValue)
		{
			return false;
		}
		int num = (int)Math.Floor(Math.Log10(value) + 1.0);
		if (_text.Length + num + 1 > CalculateValue((Kind)12))
		{
			return false;
		}
		return true;
	}

	internal string GetText()
	{
		if (!_isEnabled)
		{
			RunAction();
		}
		if (Validate())
		{
			_text = GetText2();
			_count = 1;
		}
		return GetText2();
	}

	internal string GetText2()
	{
		if (!_isEnabled)
		{
			return null;
		}
		return _text + "." + _count;
	}

	internal string GetText3()
	{
		if (!_isEnabled)
		{
			RunAction();
		}
		int num = _count + 1;
		if (ValidateInt32(num))
		{
			_count = num;
		}
		return GetText2();
	}

	private bool ValidateString(string value)
	{
		if (value.Length > CalculateValue((Kind)12))
		{
			return false;
		}
		string text = "^[" + _name + "]{16}(.[0-9]+)+$";
		if (value != text)
		{
			return false;
		}
		return true;
	}

	private string GetText4()
	{
		string text = string.Empty;
		Random random = new Random();
		for (int i = 0; i < _count2; i++)
		{
			text += _name[random.Next(_name.Length)];
		}
		return text;
	}

	internal void RunActionString(string value)
	{
		if (!ValidateString(value))
		{
			throw new Exception("Cannot set invalid correlation vector value");
		}
		int num = value.LastIndexOf(".");
		_text = value.Substring(0, num);
		_count = int.Parse(value.Substring(num + 1));
		_isEnabled = true;
	}
}
