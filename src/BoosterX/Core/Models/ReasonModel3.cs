using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ReasonModel3
{
	private bool _flag;

	private Guid? _nullable;

	private Guid? _nullable2;

	private ReasonKind2 _reasonKind2;

	private DoubleHandler6 _doubleHandler6;

	private DoubleHandler6 _doubleHandler62;

	private double? _nullable3;

	private double? _nullable4;

	private bool _flag2;

	private PowerModeMode _powerModeMode;

	private Guid? _nullable5;

	private Guid? _nullable6;

	private IReadOnlyList<GuidManager2> _items = Array.Empty<GuidManager2>();

	private bool _flag3 = true;

	private bool _flag4;

	public string Reason { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public Guid? GetNullable()
	{
		return _nullable;
	}

	public void SetGuid(Guid? id)
	{
		_nullable = id;
	}

	public Guid? GetNullable2()
	{
		return _nullable2;
	}

	public void SetGuid2(Guid? id)
	{
		_nullable2 = id;
	}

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

	public double? GetNullable3()
	{
		return _nullable3;
	}

	public void SetDouble(double? value)
	{
		_nullable3 = value;
	}

	public double? GetNullable4()
	{
		return _nullable4;
	}

	public void SetDouble2(double? value)
	{
		_nullable4 = value;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public PowerModeMode GetPowerModeMode()
	{
		return _powerModeMode;
	}

	public void SetPowerModeMode(PowerModeMode powerModeMode)
	{
		_powerModeMode = powerModeMode;
	}

	public Guid? GetNullable5()
	{
		return _nullable5;
	}

	public void SetGuid3(Guid? id)
	{
		_nullable5 = id;
	}

	public Guid? GetNullable6()
	{
		return _nullable6;
	}

	public void SetGuid4(Guid? id)
	{
		_nullable6 = id;
	}

	public IReadOnlyList<GuidManager2> GetReadOnlyList()
	{
		return _items;
	}

	public void SetGuidManager2(IReadOnlyList<GuidManager2> items)
	{
		_items = items;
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
