using System;

namespace BoosterX.Core;

internal sealed class GuidManager3
{
	private Guid _guid;

	private Guid? _nullable;

	private Guid? _nullable2;

	private AcMode _acMode;

	private bool _flag;

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public Guid? GetNullable()
	{
		return _nullable;
	}

	public void SetGuid2(Guid? id)
	{
		_nullable = id;
	}

	public Guid? GetNullable2()
	{
		return _nullable2;
	}

	public void SetGuid3(Guid? id)
	{
		_nullable2 = id;
	}

	public AcMode GetAcMode()
	{
		return _acMode;
	}

	public void SetAcMode(AcMode acMode)
	{
		_acMode = acMode;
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
