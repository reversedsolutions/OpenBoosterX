using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKind11ValueModel : ValueModel6
{
	private BoosterXOptionKind11 _boosterXOptionKind11;

	public BoosterXOptionKind11ValueModel(byte[] bytes, BoosterXOptionKind11 boosterXOptionKind11)
		: base(bytes, NumberMode.Binary)
	{
		SetBoosterXOptionKind11(boosterXOptionKind11);
	}

	public BoosterXOptionKind11 GetBoosterXOptionKind11()
	{
		return _boosterXOptionKind11;
	}

	public void SetBoosterXOptionKind11(BoosterXOptionKind11 boosterXOptionKind11)
	{
		_boosterXOptionKind11 = boosterXOptionKind11;
	}
}
