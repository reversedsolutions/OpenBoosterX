namespace BoosterX.Core;

internal sealed class NameModel8
{
	private readonly string _text;

	private readonly string _text2;

	private readonly float _single;

	private readonly float _single2;

	private readonly bool _flag;

	internal string Name { get; }

	internal NameModel8(string value, string text, string text2, float amount3, float amount4, bool flag5)
	{
		_text = value;
		Name = text;
		_text2 = text2;
		_single = amount3;
		_single2 = amount4;
		_flag = flag5;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal float GetSingle()
	{
		return _single;
	}

	internal float GetSingle2()
	{
		return _single2;
	}

	internal bool GetFlag()
	{
		return _flag;
	}
}
