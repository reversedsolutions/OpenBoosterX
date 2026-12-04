namespace BoosterX.Core;

internal sealed class CoreController2
{
	private bool? _nullable;

	private bool? _nullable2;

	private bool? _nullable3;

	private bool? _nullable4;

	private bool? _nullable5;

	private bool? _nullable6;

	private bool? _nullable7;

	private bool? _nullable8;

	private bool? _nullable9;

	private bool _flag;

	private bool? _nullable10;

	private bool? _nullable11;

	private static readonly CoreController2 _coreController2 = new CoreController2();

	public CoreController2(bool? enabled = null, bool? flag = null, bool? flag2 = null, bool? flag3 = null, bool? flag4 = null, bool? flag5 = null, bool? flag6 = null, bool? flag7 = null, bool? flag8 = null, bool flag9 = false, bool? flag10 = null, bool? flag11 = null)
	{
		SetBoolean(enabled);
		SetBoolean2(flag);
		SetBoolean3(flag2);
		SetBoolean4(flag3);
		SetBoolean5(flag4);
		SetBoolean6(flag5);
		SetBoolean7(flag6);
		SetBoolean8(flag7);
		SetBoolean9(flag8);
		SetFlag(flag9);
		SetBoolean10(flag10);
		SetBoolean11(flag11);
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetBoolean2(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public bool? GetNullable3()
	{
		return _nullable3;
	}

	public void SetBoolean3(bool? enabled)
	{
		_nullable3 = enabled;
	}

	public bool? GetNullable4()
	{
		return _nullable4;
	}

	public void SetBoolean4(bool? enabled)
	{
		_nullable4 = enabled;
	}

	public bool? GetNullable5()
	{
		return _nullable5;
	}

	public void SetBoolean5(bool? enabled)
	{
		_nullable5 = enabled;
	}

	public bool? GetNullable6()
	{
		return _nullable6;
	}

	public void SetBoolean6(bool? enabled)
	{
		_nullable6 = enabled;
	}

	public bool? GetNullable7()
	{
		return _nullable7;
	}

	public void SetBoolean7(bool? enabled)
	{
		_nullable7 = enabled;
	}

	public bool? GetNullable8()
	{
		return _nullable8;
	}

	public void SetBoolean8(bool? enabled)
	{
		_nullable8 = enabled;
	}

	public bool? GetNullable9()
	{
		return _nullable9;
	}

	public void SetBoolean9(bool? enabled)
	{
		_nullable9 = enabled;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool? GetNullable10()
	{
		return _nullable10;
	}

	public void SetBoolean10(bool? enabled)
	{
		_nullable10 = enabled;
	}

	public bool? GetNullable11()
	{
		return _nullable11;
	}

	public void SetBoolean11(bool? enabled)
	{
		_nullable11 = enabled;
	}

	public bool Validate()
	{
		if (!GetFlag())
		{
			if (!GetNullable().HasValue && !GetNullable2().HasValue && !GetNullable3().HasValue && !GetNullable4().HasValue && !GetNullable5().HasValue && !GetNullable6().HasValue && !GetNullable7().HasValue && !GetNullable8().HasValue)
			{
				return !GetNullable9().HasValue;
			}
			return false;
		}
		return true;
	}

	public static CoreController2 GetInstance()
	{
		return _coreController2;
	}
}
