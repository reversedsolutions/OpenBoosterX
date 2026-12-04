using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class AmdPboPmLayoutOptionManager
{
	private readonly AmdPboPmLayoutOption _amdPboPmLayoutOption;

	private int _count;

	private int _number2;

	private int _number3;

	private int _count2;

	private int _number;

	private double? _amount;

	private double? _valueOrDefault;

	private double? _nullable3;

	private int _number4;

	private int _number5;

	private int _number6;

	private int _number7;

	private BoosterXOptionKind36 _boosterXOptionKind36;

	internal AmdPboPmLayoutOptionManager(AmdPboPmLayoutOption amdPboPmLayoutOption)
	{
		_amdPboPmLayoutOption = amdPboPmLayoutOption;
	}

	internal BoosterXOptionKind36 GetBoosterXOptionKind36()
	{
		return _boosterXOptionKind36;
	}

	private void SetBoosterXOptionKind36(BoosterXOptionKind36 boosterXOptionKind36)
	{
		_boosterXOptionKind36 = boosterXOptionKind36;
	}

	internal bool Validate()
	{
		return GetBoosterXOptionKind36() == (BoosterXOptionKind36)2;
	}

	internal double? GetNullable()
	{
		return _valueOrDefault;
	}

	internal double? GetNullable2()
	{
		return _amount;
	}

	internal double? GetNullable3()
	{
		return _nullable3;
	}

	internal int GetNumber()
	{
		return _number;
	}

	internal int GetNumber2()
	{
		return _number2;
	}

	internal int GetNumber3()
	{
		return _number3;
	}

	internal int GetNumber4()
	{
		return _number4;
	}

	internal int GetNumber5()
	{
		return _number5;
	}

	internal int GetNumber6()
	{
		return _number6;
	}

	internal int GetNumber7()
	{
		return _number7;
	}

	internal bool IsValidSingle(float? value, double amount)
	{
		_count2++;
		bool flag;
		if (flag = value.HasValue)
		{
			flag = _amdPboPmLayoutOption switch
			{
				(AmdPboPmLayoutOption)2 => value.Value >= 3f, 
				(AmdPboPmLayoutOption)1 => value.Value >= 80f, 
				_ => value.Value <= 25f, 
			};
		}
		bool flag2 = flag;
		if (Validate())
		{
			_number6++;
			if (!flag2)
			{
				_number7++;
				_count = 0;
				return true;
			}
			_count++;
			_number3++;
			_number2 = Math.Max(_number2, _count);
			return true;
		}
		if (!flag2)
		{
			_count = 0;
			_number = _count2;
			_amount = null;
			SetBoosterXOptionKind36((BoosterXOptionKind36)0);
			return false;
		}
		if (_count == 0)
		{
			_number = _count2 - 1;
		}
		_count++;
		_number3++;
		_number2 = Math.Max(_number2, _count);
		if (_count == 3)
		{
			_amount = amount;
			double valueOrDefault = _valueOrDefault.GetValueOrDefault();
			if (!_valueOrDefault.HasValue)
			{
				valueOrDefault = amount;
				_valueOrDefault = valueOrDefault;
			}
			SetBoosterXOptionKind36((BoosterXOptionKind36)1);
		}
		if (_amount.HasValue && amount - _amount.Value >= MinimumModelManagerHelper._duration2.TotalMilliseconds)
		{
			SetBoosterXOptionKind36((BoosterXOptionKind36)2);
			_nullable3 = amount;
			_number4 = _count;
			_number5 = _count2;
			return true;
		}
		return false;
	}
}
