using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReadyModeEntry : ICloseCommand
{
	private ReadyMode _readyMode;

	private bool _flag;

	public ReadyMode GetReadyMode()
	{
		return _readyMode;
	}

	public void SetReadyMode(ReadyMode readyMode)
	{
		_readyMode = readyMode;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public CmdDto ResolveCmdDto(long value)
	{
		return new EvtDto(value)
		{
			Command = (GetFlag() ? DispatchMode.Unsubscribe : DispatchMode.Subscribe),
			Evt = GetReadyMode()
		};
	}

	CmdDto ICloseCommand.ResolveCmdDto(long value)
	{

		return this.ResolveCmdDto(value);
	}
}
