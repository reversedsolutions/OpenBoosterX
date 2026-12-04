using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CustomValueModel3 : ValueModel6
{
	private int _number2;

	private readonly bool _flag;

	public CustomValueModel3(object value, bool flag)
		: base(value, NumberMode.String)
	{
		_flag = flag;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}
}
