using System;

namespace BoosterX.Core;

internal sealed class AmdAutoCoSearchPolicyService
{
	private BoosterXOptionKind33 _boosterXOptionKind33;

	private int _number = -10;

	private int _number2 = 5;

	private int _number3 = 1;

	private int _number4 = 1;

	private int _number5 = 2;

	private int _number6 = 3;

	private int _number7 = 24;

	private int _number8 = 2;

	private int? _nullable;

	private int? _nullable2;

	private int _number9;

	private bool _flag;

	public BoosterXOptionKind33 GetBoosterXOptionKind33()
	{
		return _boosterXOptionKind33;
	}

	public void SetBoosterXOptionKind33(BoosterXOptionKind33 boosterXOptionKind33)
	{
		_boosterXOptionKind33 = boosterXOptionKind33;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
	}

	public int GetNumber5()
	{
		return _number5;
	}

	public void SetNumber4(int value)
	{
		_number5 = value;
	}

	public int GetNumber6()
	{
		return _number6;
	}

	public void SetNumber5(int value)
	{
		_number6 = value;
	}

	public int GetNumber7()
	{
		return _number7;
	}

	public void SetNumber6(int value)
	{
		_number7 = value;
	}

	public int GetNumber8()
	{
		return _number8;
	}

	public void SetNumber7(int value)
	{
		_number8 = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt322(int? value)
	{
		_nullable2 = value;
	}

	public int GetNumber9()
	{
		return _number9;
	}

	public void SetNumber8(int value)
	{
		_number9 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal void RunAction()
	{
		int num;
		if (GetNumber() < 0 && GetNumber2() > 0 && GetNumber3() > 0 && GetNumber5() >= 1 && GetNumber6() >= 0 && GetNumber7() >= 1 && GetNumber8() >= 1)
		{
			int? nullable = GetNullable();
			if ((!nullable.HasValue || nullable.GetValueOrDefault() < 0) && GetNumber4() >= 1 && GetNumber9() <= 0)
			{
				num = ((GetNullable().HasValue && GetNumber9() < GetNullable().Value) ? 1 : 0);
				goto IL_009d;
			}
		}
		num = 1;
		goto IL_009d;
		IL_00cd:
		bool flag;
		if (flag)
		{
			throw new ArgumentOutOfRangeException("AmdAutoCoSearchPolicy");
		}
		return;
		IL_00cb:
		bool flag2;
		flag = flag2;
		goto IL_00cd;
		IL_009d:
		flag = (byte)num != 0;
		if (num == 0)
		{
			int? nullable = GetNullable2();
			if (nullable.HasValue)
			{
				int valueOrDefault = nullable.GetValueOrDefault();
				if (valueOrDefault < -32768 || valueOrDefault >= 0)
				{
					flag2 = true;
					goto IL_00cb;
				}
			}
			flag2 = false;
			goto IL_00cb;
		}
		goto IL_00cd;
	}
}
