namespace BoosterX.Core;

internal struct LengthRecord2
{
	private readonly char[] __char;

	private readonly int _number;

	private readonly int _length;

	public char this[int index] => __char[index];

	public int Length => _length;

	public LengthRecord2(char[] chars, int count, int count2)
	{
		__char = chars;
		_number = count;
		_length = count2;
	}

	public char[] GetChar()
	{
		return __char;
	}

	public int GetNumber()
	{
		return _number;
	}

	public override string ToString()
	{
		return new string(__char, _number, _length);
	}
}
