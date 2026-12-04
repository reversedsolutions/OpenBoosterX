using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoreController10Manager
{
	private bool _flag;

	private string _text;

	private string _text2;

	private bool _flag2;

	private bool _flag3;

	private IReadOnlyList<CoreController10> _items = Array.Empty<CoreController10>();

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public IReadOnlyList<CoreController10> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCoreController10(IReadOnlyList<CoreController10> items)
	{
		_items = items;
	}
}
