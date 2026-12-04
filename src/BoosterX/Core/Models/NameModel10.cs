namespace BoosterX.Core;

internal sealed class NameModel10
{
	private readonly int _number;

	public string Name { get; }

	internal NameModel10(string value, int count)
	{
		Name = value;
		_number = count;
	}

	public int GetNumber()
	{
		return _number;
	}
}
