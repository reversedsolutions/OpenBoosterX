using System;
using System.Runtime.Serialization;

namespace BoosterX.Core;

[Serializable]
internal sealed class PathModel11 : BoosterXException3
{
	public string Path { get; }

	public PathModel11()
	{
	}

	public PathModel11(string value)
		: base(value)
	{
	}

	public PathModel11(string value, Exception exception)
		: base(value, exception)
	{
	}

	public PathModel11(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	public PathModel11(string value, string text, Exception exception)
		: base(value, exception)
	{
		Path = text;
	}

	internal static PathModel11 CreateTopModel(TopModel topModel, string text, Exception exception)
	{
		return CreateString(topModel.GetText(), text, exception);
	}

	internal static PathModel11 CreateString(string value, string text, Exception exception)
	{
		text = ObjectModeData.FormatTextIPathModel(null, value, text);
		return new PathModel11(text, value, exception);
	}
}
