using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class ReasonModel2
{
	private uint? _nullable;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private RyzenSmuCommandStatus? _ryzenSmuCommandStatus;

	private int? _nullable3;

	private uint _uInt32;

	private RyzenSmuResponseStatus? _ryzenSmuResponseStatus;

	private AmdPboControl _amdPboControl;

	private uint? _nullable5;

	private TransportRejectedMode? _transportRejectedMode;

	private SourceModel4 _sourceModel4;

	private SourceModel4 _sourceModel42;

	private bool _flag6;

	public BlockedMode2 Status { get; set; }

	public string Reason { get; set; }

	public SourceModel7 Before { get; set; }

	public SourceModel7 After { get; set; }

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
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

	public RyzenSmuCommandStatus? GetNullable2()
	{
		return _ryzenSmuCommandStatus;
	}

	public void SetRyzenSmuCommandStatus(RyzenSmuCommandStatus? ryzenSmuCommandStatus)
	{
		_ryzenSmuCommandStatus = ryzenSmuCommandStatus;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt32(int? value)
	{
		_nullable3 = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public RyzenSmuResponseStatus? GetNullable4()
	{
		return _ryzenSmuResponseStatus;
	}

	public void SetRyzenSmuResponseStatus(RyzenSmuResponseStatus? ryzenSmuResponseStatus)
	{
		_ryzenSmuResponseStatus = ryzenSmuResponseStatus;
	}

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public uint? GetNullable5()
	{
		return _nullable5;
	}

	public void SetUInt322(uint? value)
	{
		_nullable5 = value;
	}

	public TransportRejectedMode? GetNullable6()
	{
		return _transportRejectedMode;
	}

	public void SetTransportRejectedMode(TransportRejectedMode? transportRejectedMode)
	{
		_transportRejectedMode = transportRejectedMode;
	}

	public SourceModel4 GetSourceModel4()
	{
		return _sourceModel4;
	}

	public void SetSourceModel4(SourceModel4 sourceModel4)
	{
		_sourceModel4 = sourceModel4;
	}

	public SourceModel4 GetSourceModel42()
	{
		return _sourceModel42;
	}

	public void SetSourceModel42(SourceModel4 sourceModel4)
	{
		_sourceModel42 = sourceModel4;
	}

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}
}
