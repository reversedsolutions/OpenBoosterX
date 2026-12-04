using System;

namespace BoosterX.Core;

internal sealed class SingleManager2
{
	private float? _nullable;

	private float? _nullable2;

	private float? _nullable3;

	private float? _nullable4;

	private float? _nullable5;

	private string _text = "Unavailable";

	private DateTime? _timestamp;

	public float? GetNullable()
	{
		return _nullable;
	}

	public void SetSingle(float? value)
	{
		_nullable = value;
	}

	public float? GetNullable2()
	{
		return _nullable2;
	}

	public void SetSingle2(float? value)
	{
		_nullable2 = value;
	}

	public float? GetNullable3()
	{
		return _nullable3;
	}

	public void SetSingle3(float? value)
	{
		_nullable3 = value;
	}

	public float? GetNullable4()
	{
		return _nullable4;
	}

	public void SetSingle4(float? value)
	{
		_nullable4 = value;
	}

	public float? GetNullable5()
	{
		return _nullable5;
	}

	public void SetSingle5(float? value)
	{
		_nullable5 = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public DateTime? GetNullable6()
	{
		return _timestamp;
	}

	public void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	internal bool Validate()
	{
		return false;
	}

	internal static SingleManager2 Create(SingleManager5 singleManager5, string text, DateTime? timestamp)
	{
		SingleManager2 singleManager6 = new SingleManager2();
		singleManager6.SetSingle(singleManager5?.GetNullable5());
		singleManager6.SetSingle2(singleManager5?.GetNullable6());
		singleManager6.SetSingle3(singleManager5?.GetNullable7());
		singleManager6.SetSingle4(singleManager5?.GetNullable9());
		singleManager6.SetSingle5(singleManager5?.GetNullable10());
		singleManager6.SetText(text);
		singleManager6.SetDateTime(timestamp);
		return singleManager6;
	}
}
