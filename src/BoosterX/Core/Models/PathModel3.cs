using System;
using System.Runtime.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[Serializable]
internal sealed class PathModel3 : BoosterXException3
{
	private readonly int _number;

	private readonly int _number2;

	public string Path { get; }

	public PathModel3()
	{
	}

	public PathModel3(string value)
		: base(value)
	{
	}

	public PathModel3(string value, Exception exception)
		: base(value, exception)
	{
	}

	public PathModel3(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	public PathModel3(string value, string text, int count2, int count3, Exception exception)
		: base(value, exception)
	{
		Path = text;
		_number = count2;
		_number2 = count3;
	}

	public int GetNumber()
	{
		return _number;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	internal static PathModel3 Create(JsonTextReader jsonTextReader, string text)
	{
		return CreateJsonTextReader(jsonTextReader, text, null);
	}

	internal static PathModel3 CreateJsonTextReader(JsonTextReader jsonTextReader, string text, Exception exception)
	{
		return CreateIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, text, exception);
	}

	internal static PathModel3 CreateIPathModel(IPathModel pathModel, string text, string text2, Exception exception)
	{
		text2 = ObjectModeData.FormatTextIPathModel(pathModel, text, text2);
		int count;
		int count2;
		if (pathModel != null && pathModel.Validate2())
		{
			count = pathModel.CalculateValue2();
			count2 = pathModel.CalculateValue3();
		}
		else
		{
			count = 0;
			count2 = 0;
		}
		return new PathModel3(text2, text, count, count2, exception);
	}
}
