using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TimeSpanManager3
{
	private string _text;

	private string _text2;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	private TimeSpan _timeSpan = TimeSpan.FromSeconds(15.0);

	private Action _callback;

	private Action<int> _action2;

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

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public Action GetAction()
	{
		return _callback;
	}

	public void SetAction(Action callback)
	{
		_callback = callback;
	}

	public Action<int> GetAction2()
	{
		return _action2;
	}

	public void SetInt32(Action<int> callback)
	{
		_action2 = callback;
	}
}
