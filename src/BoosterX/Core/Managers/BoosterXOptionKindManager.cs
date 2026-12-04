using System;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKindManager
{
	private BoosterXOptionKind20 _boosterXOptionKind20;

	private BoosterXOptionKind _boosterXOptionKind;

	private BoosterXOptionKind6 _boosterXOptionKind6;

	public BoosterXOptionKindManager()
	{
		_boosterXOptionKind = (BoosterXOptionKind)1;
		_boosterXOptionKind20 = (BoosterXOptionKind20)0;
		_boosterXOptionKind6 = (BoosterXOptionKind6)0;
	}

	public BoosterXOptionKind20 GetBoosterXOptionKind20()
	{
		return _boosterXOptionKind20;
	}

	public void ApplyBoosterXOptionKind20(BoosterXOptionKind20 boosterXOptionKind20)
	{
		if (boosterXOptionKind20 < (BoosterXOptionKind20)0 || boosterXOptionKind20 > (BoosterXOptionKind20)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_boosterXOptionKind20 = boosterXOptionKind20;
	}

	public BoosterXOptionKind GetBoosterXOptionKind()
	{
		return _boosterXOptionKind;
	}

	public void ApplyBoosterXOptionKind(BoosterXOptionKind boosterXOptionKind)
	{
		if (boosterXOptionKind < (BoosterXOptionKind)0 || boosterXOptionKind > (BoosterXOptionKind)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_boosterXOptionKind = boosterXOptionKind;
	}

	public BoosterXOptionKind6 GetBoosterXOptionKind6()
	{
		return _boosterXOptionKind6;
	}

	public void ApplyBoosterXOptionKind6(BoosterXOptionKind6 boosterXOptionKind6)
	{
		if (boosterXOptionKind6 < (BoosterXOptionKind6)0 || boosterXOptionKind6 > (BoosterXOptionKind6)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_boosterXOptionKind6 = boosterXOptionKind6;
	}
}
