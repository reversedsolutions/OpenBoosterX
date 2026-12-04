using System;
using System.Runtime.Serialization;

namespace BoosterX.Core;

[Serializable]
internal sealed class PathModel9 : BoosterXException3
{
	private readonly int _number;

	private readonly int _number2;

	public string Path { get; }

	public PathModel9()
	{
	}

	public PathModel9(string value)
		: base(value)
	{
	}

	public PathModel9(string value, Exception exception)
		: base(value, exception)
	{
	}

	public PathModel9(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	internal PathModel9(string value, Exception exception, string text2, int count3, int count4)
		: base(value, exception)
	{
		Path = text2;
		_number = count3;
		_number2 = count4;
	}

	public int GetNumber()
	{
		return _number;
	}

	public int GetNumber2()
	{
		return _number2;
	}
}
