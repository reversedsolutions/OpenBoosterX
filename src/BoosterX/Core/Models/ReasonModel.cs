using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ReasonModel
{
	private ReasonKind2 _reasonKind2;

	private DoubleHandler6 _doubleHandler6;

	private DoubleHandler6 _doubleHandler62;

	private double? _nullable;

	private double? _nullable2;

	private bool _flag;

	private PowerModeMode _powerModeMode;

	private Guid? _nullable3;

	private Guid? _nullable4;

	private IReadOnlyList<GuidManager2> _items = Array.Empty<GuidManager2>();

	private bool _flag2 = true;

	private bool _flag3;

	public string Reason { get; set; }

	public ReasonKind2 GetReasonKind2()
	{
		return _reasonKind2;
	}

	public void SetReasonKind2(ReasonKind2 reasonKind2)
	{
		_reasonKind2 = reasonKind2;
	}

	public DoubleHandler6 GetDoubleHandler6()
	{
		return _doubleHandler6;
	}

	public void SetDoubleHandler6(DoubleHandler6 doubleHandler6)
	{
		_doubleHandler6 = doubleHandler6;
	}

	public DoubleHandler6 GetDoubleHandler62()
	{
		return _doubleHandler62;
	}

	public void SetDoubleHandler62(DoubleHandler6 doubleHandler6)
	{
		_doubleHandler62 = doubleHandler6;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
	}

	public double? GetNullable2()
	{
		return _nullable2;
	}

	public void SetDouble2(double? value)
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

	public PowerModeMode GetPowerModeMode()
	{
		return _powerModeMode;
	}

	public void SetPowerModeMode(PowerModeMode powerModeMode)
	{
		_powerModeMode = powerModeMode;
	}

	public Guid? GetNullable3()
	{
		return _nullable3;
	}

	public void SetGuid(Guid? id)
	{
		_nullable3 = id;
	}

	public Guid? GetNullable4()
	{
		return _nullable4;
	}

	public void SetGuid2(Guid? id)
	{
		_nullable4 = id;
	}

	public IReadOnlyList<GuidManager2> GetReadOnlyList()
	{
		return _items;
	}

	public void SetGuidManager2(IReadOnlyList<GuidManager2> items)
	{
		_items = items;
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
}
