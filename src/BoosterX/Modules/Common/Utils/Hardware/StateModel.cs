using BoosterX.Core;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class StateModel
{
	private MatisseMode _matisseMode;

	private int? _nullable;

	private RyzenSmuCommandRequest _ryzenSmuCommandRequest;

	private uint? _nullable2;

	private MinimumModel _minimumModel;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private string _text;

	public State17 State { get; set; }

	public MatisseMode GetMatisseMode()
	{
		return _matisseMode;
	}

	public void SetMatisseMode(MatisseMode matisseMode)
	{
		_matisseMode = matisseMode;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public RyzenSmuCommandRequest GetRyzenSmuCommandRequest()
	{
		return _ryzenSmuCommandRequest;
	}

	public void SetRyzenSmuCommandRequest(RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		_ryzenSmuCommandRequest = ryzenSmuCommandRequest;
	}

	public uint? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt32(uint? value)
	{
		_nullable2 = value;
	}

	public MinimumModel GetMinimumModel()
	{
		return _minimumModel;
	}

	public void SetMinimumModel(MinimumModel minimumModel)
	{
		_minimumModel = minimumModel;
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

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
