using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BlockedModeManager
{
	private string _text;

	private int _number;

	private BlockedMode4 _blockedMode4;

	private bool _flag;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public BlockedMode4 GetBlockedMode4()
	{
		return _blockedMode4;
	}

	public void SetBlockedMode4(BlockedMode4 blockedMode4)
	{
		_blockedMode4 = blockedMode4;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
