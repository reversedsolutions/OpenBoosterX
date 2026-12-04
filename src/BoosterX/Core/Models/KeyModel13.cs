namespace BoosterX.Core;

internal sealed class KeyModel13
{
	private double? _nullable;

	private double? _nullable2;

	private double? _nullable3;

	public string Key { get; set; }

	public string Name { get; }

	public string Frame { get; }

	public string Cpu { get; }

	public string Gpu { get; }

	public KeyModel13(string value, string text, string text2, string text3)
	{
		Name = value;
		Frame = text;
		Cpu = text2;
		Gpu = text3;
	}

	internal double? GetNullable()
	{
		return _nullable;
	}

	internal void SetDouble(double? value)
	{
		_nullable = value;
	}

	internal double? GetNullable2()
	{
		return _nullable2;
	}

	internal void SetDouble2(double? value)
	{
		_nullable2 = value;
	}

	internal double? GetNullable3()
	{
		return _nullable3;
	}

	internal void SetDouble3(double? value)
	{
		_nullable3 = value;
	}
}
