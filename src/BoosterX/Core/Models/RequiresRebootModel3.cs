using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class RequiresRebootModel3
{
	private bool _flag;

	private IReadOnlyList<MessageModel3> _items;

	private IReadOnlyList<DeviceIdModel> _readOnlyList2;

	private string _text;

	private string _text2;

	public bool RequiresReboot { get; set; }

	public string Message { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyList<MessageModel3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetReadOnlyList(IReadOnlyList<MessageModel3> items)
	{
		_items = items;
	}

	public IReadOnlyList<DeviceIdModel> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetReadOnlyListDeviceIdModel(IReadOnlyList<DeviceIdModel> items)
	{
		_readOnlyList2 = items;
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
}
