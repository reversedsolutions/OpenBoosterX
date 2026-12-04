using System;
using BoosterX.Core;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class ReasonModel
{
	private CpuIdentityModel _cpuIdentityModel;

	private CpuIdentityModel _cpuIdentityModel2;

	private CpuIdentityModel _cpuIdentityModel3;

	private MatchedMode? _matchedMode;

	private Guid? _nullable2;

	private int? _nullable3;

	private uint? _nullable4;

	private uint? _nullable5;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private bool _flag6;

	private bool _flag7;

	private bool _flag8;

	private bool _flag9;

	private RyzenSmuCommandStatus? _ryzenSmuCommandStatus;

	private RyzenSmuResponseStatus? _ryzenSmuResponseStatus;

	private int? _nullable8;

	private uint _uInt32;

	public BlockedMode2 Status { get; set; }

	public string Reason { get; set; }

	public CpuIdentityModel GetCpuIdentityModel()
	{
		return _cpuIdentityModel;
	}

	public void SetCpuIdentityModel(CpuIdentityModel cpuIdentityModel)
	{
		_cpuIdentityModel = cpuIdentityModel;
	}

	public CpuIdentityModel GetCpuIdentityModel2()
	{
		return _cpuIdentityModel2;
	}

	public void SetCpuIdentityModel2(CpuIdentityModel cpuIdentityModel)
	{
		_cpuIdentityModel2 = cpuIdentityModel;
	}

	public CpuIdentityModel GetCpuIdentityModel3()
	{
		return _cpuIdentityModel3;
	}

	public void SetCpuIdentityModel3(CpuIdentityModel cpuIdentityModel)
	{
		_cpuIdentityModel3 = cpuIdentityModel;
	}

	public MatchedMode? GetNullable()
	{
		return _matchedMode;
	}

	public void SetMatchedMode(MatchedMode? matchedMode)
	{
		_matchedMode = matchedMode;
	}

	public Guid? GetNullable2()
	{
		return _nullable2;
	}

	public void SetGuid(Guid? id)
	{
		_nullable2 = id;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt32(int? value)
	{
		_nullable3 = value;
	}

	public uint? GetNullable4()
	{
		return _nullable4;
	}

	public void SetUInt32(uint? value)
	{
		_nullable4 = value;
	}

	public uint? GetNullable5()
	{
		return _nullable5;
	}

	public void SetUInt322(uint? value)
	{
		_nullable5 = value;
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

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}

	public bool GetFlag7()
	{
		return _flag7;
	}

	public void SetFlag6(bool enabled)
	{
		_flag7 = enabled;
	}

	public bool GetFlag8()
	{
		return _flag8;
	}

	public void SetFlag7(bool enabled)
	{
		_flag8 = enabled;
	}

	public bool GetFlag9()
	{
		return _flag9;
	}

	public void SetFlag8(bool enabled)
	{
		_flag9 = enabled;
	}

	public RyzenSmuCommandStatus? GetNullable6()
	{
		return _ryzenSmuCommandStatus;
	}

	public void SetRyzenSmuCommandStatus(RyzenSmuCommandStatus? ryzenSmuCommandStatus)
	{
		_ryzenSmuCommandStatus = ryzenSmuCommandStatus;
	}

	public RyzenSmuResponseStatus? GetNullable7()
	{
		return _ryzenSmuResponseStatus;
	}

	public void SetRyzenSmuResponseStatus(RyzenSmuResponseStatus? ryzenSmuResponseStatus)
	{
		_ryzenSmuResponseStatus = ryzenSmuResponseStatus;
	}

	public int? GetNullable8()
	{
		return _nullable8;
	}

	public void SetInt322(int? value)
	{
		_nullable8 = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}
}
