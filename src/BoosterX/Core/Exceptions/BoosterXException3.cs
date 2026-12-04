using System;
using System.Runtime.Serialization;

namespace BoosterX.Core;

[Serializable]
internal class BoosterXException3 : Exception
{
	public BoosterXException3()
	{
	}

	public BoosterXException3(string value)
		: base(value)
	{
	}

	public BoosterXException3(string value, Exception exception)
		: base(value, exception)
	{
	}

	public BoosterXException3(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	internal static BoosterXException3 Create(IPathModel pathModel, string text, string text2)
	{
		text2 = ObjectModeData.FormatTextIPathModel(pathModel, text, text2);
		return new BoosterXException3(text2);
	}
}
