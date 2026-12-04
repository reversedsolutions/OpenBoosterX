namespace BoosterX.Core;

internal abstract class CoreController18
{
	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	protected internal CoreController18()
	{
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

	public virtual string FormatText2(string value, bool flag)
	{
		if (flag && !GetFlag3())
		{
			return value;
		}
		return FormatText(value);
	}

	public virtual string FormatText3(string value)
	{
		if (!GetFlag2())
		{
			return value;
		}
		return FormatText(value);
	}

	public virtual string FormatText4(string value)
	{
		if (!GetFlag())
		{
			return value;
		}
		return FormatText(value);
	}

	protected abstract string FormatText(string value);

	public override int GetHashCode()
	{
		return (((((GetType().GetHashCode() * 397) ^ GetFlag().GetHashCode()) * 397) ^ GetFlag2().GetHashCode()) * 397) ^ GetFlag3().GetHashCode();
	}

	public override bool Equals(object value)
	{
		return IsValidCoreController18(value as CoreController18);
	}

	protected bool IsValidCoreController18(CoreController18 coreController18)
	{
		if (coreController18 == null)
		{
			return false;
		}
		if (GetType() == coreController18.GetType() && GetFlag() == coreController18.GetFlag() && GetFlag2() == coreController18.GetFlag2())
		{
			return GetFlag3() == coreController18.GetFlag3();
		}
		return false;
	}
}
