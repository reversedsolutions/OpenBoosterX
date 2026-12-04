namespace BoosterX.Core;

internal sealed class SingleManager
{
	private double _amount;

	private int _count;

	private float? _nullable;

	private float? _nullable2;

	private float? _nullable3;

	internal float? GetNullable()
	{
		return _nullable;
	}

	private void SetNullable(float? value)
	{
		_nullable = value;
	}

	internal float? GetNullable2()
	{
		return _nullable2;
	}

	private void SetNullableSingle(float? value)
	{
		_nullable2 = value;
	}

	internal float? GetNullable3()
	{
		return _nullable3;
	}

	private void SetNullable2(float? value)
	{
		_nullable3 = value;
	}

	internal float? GetSingle()
	{
		if (_count != 0)
		{
			return (float)(_amount / (double)_count);
		}
		return null;
	}

	internal void ApplySingle(float? value)
	{
		SetNullable(value);
		if (value.HasValue)
		{
			SetNullableSingle((!GetNullable2().HasValue || value.Value < GetNullable2().Value) ? value : GetNullable2());
			SetNullable2((!GetNullable3().HasValue || value.Value > GetNullable3().Value) ? value : GetNullable3());
			_amount += value.Value;
			_count++;
		}
	}
}
