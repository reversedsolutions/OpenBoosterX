using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal sealed class DisabledModeManager
{
	private DisabledMode3 _disabledMode3;

	private string _text;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 _reasonModel4;

	public DisabledMode3 GetDisabledMode3()
	{
		return _disabledMode3;
	}

	public void SetDisabledMode3(DisabledMode3 disabledMode3)
	{
		_disabledMode3 = disabledMode3;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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

	public BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 GetReasonModel4()
	{
		return _reasonModel4;
	}

	public void SetReasonModel4(BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel4)
	{
		_reasonModel4 = reasonModel4;
	}

	internal bool Validate()
	{
		return GetDisabledMode3() == DisabledMode3.Ambiguous;
	}
}
