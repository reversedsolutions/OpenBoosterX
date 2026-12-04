using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class PathModel6 : JsonTextReader, IPathModel
{
	private readonly JsonTextReader _jsonTextReader;

	private readonly TextWriterTopModel _textWriterTopModel;

	private readonly StringWriter _stringWriter;

	public override string Path => _jsonTextReader.Path;

	public override object Value => _jsonTextReader.Value;

	public override Type TargetType => _jsonTextReader.TargetType;

	public PathModel6(JsonTextReader jsonTextReader)
	{
		_jsonTextReader = jsonTextReader;
		_stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		_stringWriter.Write("Deserialized JSON: " + Environment.NewLine);
		_textWriterTopModel = new TextWriterTopModel(_stringWriter);
		_textWriterTopModel.ApplyJsonSerializerResult3((JsonSerializerResult3)1);
	}

	public string GetText3()
	{
		return _stringWriter.ToString();
	}

	public override bool Validate()
	{
		bool result = _jsonTextReader.Validate();
		RunAction10();
		return result;
	}

	public override int? GetInt32()
	{
		int? @int = _jsonTextReader.GetInt32();
		RunAction10();
		return @int;
	}

	public override string GetText()
	{
		string text = _jsonTextReader.GetText();
		RunAction10();
		return text;
	}

	public override byte[] IsWhitespace()
	{
		byte[] result = _jsonTextReader.IsWhitespace();
		RunAction10();
		return result;
	}

	public override decimal? GetDecimal()
	{
		decimal? @decimal = _jsonTextReader.GetDecimal();
		RunAction10();
		return @decimal;
	}

	public override double? GetDouble()
	{
		double? @double = _jsonTextReader.GetDouble();
		RunAction10();
		return @double;
	}

	public override bool? IsWhitespace2()
	{
		bool? result = _jsonTextReader.IsWhitespace2();
		RunAction10();
		return result;
	}

	public override DateTime? GetDateTime()
	{
		DateTime? dateTime = _jsonTextReader.GetDateTime();
		RunAction10();
		return dateTime;
	}

	public override DateTimeOffset? GetDateTimeOffset()
	{
		DateTimeOffset? dateTimeOffset = _jsonTextReader.GetDateTimeOffset();
		RunAction10();
		return dateTimeOffset;
	}

	public void RunAction10()
	{
		_textWriterTopModel.ApplyJsonTextReader(_jsonTextReader, flag: false, flag2: false, flag3: true);
	}

	[SpecialName]
	public override int CalculateValue()
	{
		return _jsonTextReader.CalculateValue();
	}

	[SpecialName]
	public override char GetChar()
	{
		return _jsonTextReader.GetChar();
	}

	[SpecialName]
	protected internal override void ApplyChar(char ch)
	{
		_jsonTextReader.ApplyChar(ch);
	}

	[SpecialName]
	public override JsonToken GetJsonToken()
	{
		return _jsonTextReader.GetJsonToken();
	}

	public override void RunAction()
	{
		_jsonTextReader.RunAction();
	}

	bool IPathModel.Validate2()
	{
		if (_jsonTextReader is IPathModel pathModel)
		{
			return pathModel.Validate2();
		}
		return false;
	}

	int IPathModel.CalculateValue2()
	{
		if (!(_jsonTextReader is IPathModel pathModel))
		{
			return 0;
		}
		return pathModel.CalculateValue2();
	}

	int IPathModel.CalculateValue3()
	{
		if (!(_jsonTextReader is IPathModel pathModel))
		{
			return 0;
		}
		return pathModel.CalculateValue3();
	}
}
