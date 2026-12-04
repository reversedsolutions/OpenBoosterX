using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class ReasonModel7
{
	private AmdPboControl _amdPboControl;

	private long? _nullable;

	private long? _nullable2;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	public string Reason { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public long? GetNullable()
	{
		return _nullable;
	}

	public void SetInt64(long? value)
	{
		_nullable = value;
	}

	public long? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt642(long? value)
	{
		_nullable2 = value;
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

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}
}
