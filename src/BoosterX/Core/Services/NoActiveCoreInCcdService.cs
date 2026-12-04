using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class NoActiveCoreInCcdService
{
	private IReadOnlyList<UInt32Handler3> _items = Array.Empty<UInt32Handler3>();

	private int _number;

	private bool _flag;

	private string _text;

	public IReadOnlyList<UInt32Handler3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt32Handler3(IReadOnlyList<UInt32Handler3> items)
	{
		_items = items;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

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

	internal IEnumerable<UInt32Handler3> CreateUInt32Handler3(int value)
	{
		foreach (UInt32Handler3 readOnly in GetReadOnlyList())
		{
			if (readOnly.GetNumber2() == value)
			{
				yield return readOnly;
			}
		}
	}

	internal IReadOnlyList<int> GetInt32()
	{
		List<int> list = new List<int>();
		foreach (UInt32Handler3 readOnly in GetReadOnlyList())
		{
			if (!list.Contains(readOnly.GetNumber2()))
			{
				list.Add(readOnly.GetNumber2());
			}
		}
		list.Sort();
		return list;
	}

	internal static MarginModel2 ResolveMarginModel2(NoActiveCoreInCcdService noActiveCoreInCcdService, int count, int count2)
	{
		List<UInt32Handler3> list = new List<UInt32Handler3>();
		object obj;
		if (noActiveCoreInCcdService != null)
		{
			obj = noActiveCoreInCcdService.CreateUInt32Handler3(count);
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		obj = Array.Empty<UInt32Handler3>();
		goto IL_001c;
		IL_001c:
		foreach (UInt32Handler3 item in (IEnumerable<UInt32Handler3>)obj)
		{
			list.Add(item);
		}
		MarginModel2 marginModel = new MarginModel2();
		marginModel.SetNumber(count);
		marginModel.Margin = count2;
		marginModel.Targets = list;
		marginModel.SetFlag(enabled: false);
		marginModel.Reason = ((list.Count == 0) ? "NoActiveCoreInCcd" : null);
		return marginModel;
	}
}
