using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class ErrorMessageModel6
{
	private bool _flag;

	private CancelledMode _cancelledMode;

	private IReadOnlyList<string> _items = new List<string>();

	private IReadOnlyList<string> _readOnlyList2 = new List<string>();

	private IReadOnlyList<MessageModel5> _readOnlyList3 = new List<MessageModel5>();

	private IReadOnlyList<string> _readOnlyList4 = new List<string>();

	public string ErrorMessage { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public CancelledMode GetCancelledMode()
	{
		return _cancelledMode;
	}

	public void SetCancelledMode(CancelledMode cancelledMode)
	{
		_cancelledMode = cancelledMode;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public IReadOnlyList<string> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetString2(IReadOnlyList<string> items)
	{
		_readOnlyList2 = items;
	}

	public IReadOnlyList<MessageModel5> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetMessageModel5(IReadOnlyList<MessageModel5> items)
	{
		_readOnlyList3 = items;
	}

	public IReadOnlyList<string> GetReadOnlyList4()
	{
		return _readOnlyList4;
	}

	public void SetString3(IReadOnlyList<string> items)
	{
		_readOnlyList4 = items;
	}
}
