using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class JsonSerializerInternalJsonSerializer : JsonSerializer
{
	private readonly JsonTextReaderHandler _jsonTextReaderHandler;

	private readonly JsonSerializerInternal _jsonSerializerInternal;

	internal readonly JsonSerializer _iBoosterXService9;

	public override IBoosterXService9 _value
	{
		get
		{
			return _iBoosterXService9._value;
		}
		set
		{
			_iBoosterXService9._value = value;
		}
	}

	public override INewtonsoft INewtonsoft
	{
		get
		{
			return _iBoosterXService9.INewtonsoft;
		}
		set
		{
			_iBoosterXService9.INewtonsoft = value;
		}
	}

	public override IEqualityComparer Items
	{
		get
		{
			return _iBoosterXService9.Items;
		}
		set
		{
			_iBoosterXService9.Items = value;
		}
	}

	public override event EventHandler<ObjectEventArgs> Changed3
	{
		add
		{
			_iBoosterXService9.Changed3 += value;
		}
		remove
		{
			_iBoosterXService9.Changed3 -= value;
		}
	}

	public JsonSerializerInternalJsonSerializer(JsonTextReaderHandler jsonTextReaderHandler)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReaderHandler, "serializerReader");
		_jsonTextReaderHandler = jsonTextReaderHandler;
		_iBoosterXService9 = jsonTextReaderHandler._jsonSerializer;
	}

	public JsonSerializerInternalJsonSerializer(JsonSerializerInternal jsonSerializerInternal)
	{
		ValidationUtils.ArgumentNotNull(jsonSerializerInternal, "serializerWriter");
		_jsonSerializerInternal = jsonSerializerInternal;
		_iBoosterXService9 = jsonSerializerInternal._jsonSerializer;
	}

	[SpecialName]
	public override CustomCollection CreateCustomCollection()
	{
		return _iBoosterXService9.CreateCustomCollection();
	}

	[SpecialName]
	public override JsonSerializerKind7 GetJsonSerializerKind7()
	{
		return _iBoosterXService9.GetJsonSerializerKind7();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7)
	{
		_iBoosterXService9.ApplyJsonSerializerKind7(jsonSerializerKind7);
	}

	[SpecialName]
	public override IJsonContractProvider GetIJsonContractProvider()
	{
		return _iBoosterXService9.GetIJsonContractProvider();
	}

	[SpecialName]
	public override void ApplyIJsonContractProvider(IJsonContractProvider jsonContractProvider)
	{
		_iBoosterXService9.ApplyIJsonContractProvider(jsonContractProvider);
	}

	[SpecialName]
	public override JsonSerializerKind3 GetJsonSerializerKind3()
	{
		return _iBoosterXService9.GetJsonSerializerKind3();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind3(JsonSerializerKind3 jsonSerializerKind3)
	{
		_iBoosterXService9.ApplyJsonSerializerKind3(jsonSerializerKind3);
	}

	[SpecialName]
	public override NullValueHandling GetNullValueHandling()
	{
		return _iBoosterXService9.GetNullValueHandling();
	}

	[SpecialName]
	public override void ApplyNullValueHandling(NullValueHandling nullValueHandling)
	{
		_iBoosterXService9.ApplyNullValueHandling(nullValueHandling);
	}

	[SpecialName]
	public override JsonSerializerKind GetJsonSerializerKind()
	{
		return _iBoosterXService9.GetJsonSerializerKind();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind(JsonSerializerKind jsonSerializerKind)
	{
		_iBoosterXService9.ApplyJsonSerializerKind(jsonSerializerKind);
	}

	[SpecialName]
	public override JsonSerializerKind2 GetJsonSerializerKind2()
	{
		return _iBoosterXService9.GetJsonSerializerKind2();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind2(JsonSerializerKind2 jsonSerializerKind2)
	{
		_iBoosterXService9.ApplyJsonSerializerKind2(jsonSerializerKind2);
	}

	[SpecialName]
	public override JsonSerializerKind4 GetJsonSerializerKind4()
	{
		return _iBoosterXService9.GetJsonSerializerKind4();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind4(JsonSerializerKind4 jsonSerializerKind4)
	{
		_iBoosterXService9.ApplyJsonSerializerKind4(jsonSerializerKind4);
	}

	[SpecialName]
	public override JsonSerializerKind8 GetJsonSerializerKind8()
	{
		return _iBoosterXService9.GetJsonSerializerKind8();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind8(JsonSerializerKind8 jsonSerializerKind8)
	{
		_iBoosterXService9.ApplyJsonSerializerKind8(jsonSerializerKind8);
	}

	[SpecialName]
	public override JsonSerializerKind5 GetJsonSerializerKind5()
	{
		return _iBoosterXService9.GetJsonSerializerKind5();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind5(JsonSerializerKind5 jsonSerializerKind5)
	{
		_iBoosterXService9.ApplyJsonSerializerKind5(jsonSerializerKind5);
	}

	[SpecialName]
	public override FormatterAssemblyStyle GetFormatterAssemblyStyle()
	{
		return _iBoosterXService9.GetFormatterAssemblyStyle();
	}

	[SpecialName]
	public override void ApplyFormatterAssemblyStyle(FormatterAssemblyStyle formatterAssemblyStyle)
	{
		_iBoosterXService9.ApplyFormatterAssemblyStyle(formatterAssemblyStyle);
	}

	[SpecialName]
	public override JsonSerializerKind6 GetJsonSerializerKind6()
	{
		return _iBoosterXService9.GetJsonSerializerKind6();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind6(JsonSerializerKind6 jsonSerializerKind6)
	{
		_iBoosterXService9.ApplyJsonSerializerKind6(jsonSerializerKind6);
	}

	[SpecialName]
	public override JsonSerializerKind9 GetJsonSerializerKind9()
	{
		return _iBoosterXService9.GetJsonSerializerKind9();
	}

	[SpecialName]
	public override void ApplyJsonSerializerKind9(JsonSerializerKind9 jsonSerializerKind9)
	{
		_iBoosterXService9.ApplyJsonSerializerKind9(jsonSerializerKind9);
	}

	[SpecialName]
	public override SerializationBinder GetSerializationBinder()
	{
		return _iBoosterXService9.GetSerializationBinder();
	}

	[SpecialName]
	public override void ApplySerializationBinder(SerializationBinder serializationBinder)
	{
		_iBoosterXService9.ApplySerializationBinder(serializationBinder);
	}

	[SpecialName]
	public override ITypeProvider GetITypeProvider()
	{
		return _iBoosterXService9.GetITypeProvider();
	}

	[SpecialName]
	public override void ApplyITypeProvider(ITypeProvider typeProvider)
	{
		_iBoosterXService9.ApplyITypeProvider(typeProvider);
	}

	[SpecialName]
	public override StreamingContext GetStreamingContext()
	{
		return _iBoosterXService9.GetStreamingContext();
	}

	[SpecialName]
	public override void ApplyStreamingContext(StreamingContext streamingContext)
	{
		_iBoosterXService9.ApplyStreamingContext(streamingContext);
	}

	[SpecialName]
	public override JsonSerializerResult3 GetJsonSerializerResult3()
	{
		return _iBoosterXService9.GetJsonSerializerResult3();
	}

	[SpecialName]
	public override void ApplyJsonSerializerResult3(JsonSerializerResult3 jsonSerializerResult3)
	{
		_iBoosterXService9.ApplyJsonSerializerResult3(jsonSerializerResult3);
	}

	[SpecialName]
	public override JsonSerializerResult2 GetJsonSerializerResult2()
	{
		return _iBoosterXService9.GetJsonSerializerResult2();
	}

	[SpecialName]
	public override void ApplyJsonSerializerResult2(JsonSerializerResult2 jsonSerializerResult2)
	{
		_iBoosterXService9.ApplyJsonSerializerResult2(jsonSerializerResult2);
	}

	[SpecialName]
	public override JsonTextReaderKind2 GetJsonTextReaderKind2()
	{
		return _iBoosterXService9.GetJsonTextReaderKind2();
	}

	[SpecialName]
	public override void ApplyJsonTextReaderKind2(JsonTextReaderKind2 jsonTextReaderKind2)
	{
		_iBoosterXService9.ApplyJsonTextReaderKind2(jsonTextReaderKind2);
	}

	[SpecialName]
	public override JsonTextReaderKind3 GetJsonTextReaderKind3()
	{
		return _iBoosterXService9.GetJsonTextReaderKind3();
	}

	[SpecialName]
	public override void ApplyJsonTextReaderKind3(JsonTextReaderKind3 jsonTextReaderKind3)
	{
		_iBoosterXService9.ApplyJsonTextReaderKind3(jsonTextReaderKind3);
	}

	[SpecialName]
	public override JsonSerializerResult4 GetJsonSerializerResult4()
	{
		return _iBoosterXService9.GetJsonSerializerResult4();
	}

	[SpecialName]
	public override void ApplyJsonSerializerResult4(JsonSerializerResult4 jsonSerializerResult4)
	{
		_iBoosterXService9.ApplyJsonSerializerResult4(jsonSerializerResult4);
	}

	[SpecialName]
	public override JsonTextReaderKind GetJsonTextReaderKind()
	{
		return _iBoosterXService9.GetJsonTextReaderKind();
	}

	[SpecialName]
	public override void ApplyJsonTextReaderKind(JsonTextReaderKind jsonTextReaderKind)
	{
		_iBoosterXService9.ApplyJsonTextReaderKind(jsonTextReaderKind);
	}

	[SpecialName]
	public override JsonSerializerResult GetJsonSerializerResult()
	{
		return _iBoosterXService9.GetJsonSerializerResult();
	}

	[SpecialName]
	public override void ApplyJsonSerializerResult(JsonSerializerResult jsonSerializerResult)
	{
		_iBoosterXService9.ApplyJsonSerializerResult(jsonSerializerResult);
	}

	[SpecialName]
	public override string GetText()
	{
		return _iBoosterXService9.GetText();
	}

	[SpecialName]
	public override void RunAction(string value)
	{
		_iBoosterXService9.RunAction(value);
	}

	[SpecialName]
	public override CultureInfo GetCultureInfo()
	{
		return _iBoosterXService9.GetCultureInfo();
	}

	[SpecialName]
	public override void ApplyCultureInfo(CultureInfo formatProvider)
	{
		_iBoosterXService9.ApplyCultureInfo(formatProvider);
	}

	[SpecialName]
	public override int? GetInt32()
	{
		return _iBoosterXService9.GetInt32();
	}

	[SpecialName]
	public override void RunAction2(int? value)
	{
		_iBoosterXService9.RunAction2(value);
	}

	[SpecialName]
	public override bool Validate()
	{
		return _iBoosterXService9.Validate();
	}

	[SpecialName]
	public override void RunAction3(bool enabled)
	{
		_iBoosterXService9.RunAction3(enabled);
	}

	internal ErrorModelEntry GetErrorModelEntry()
	{
		if (_jsonTextReaderHandler != null)
		{
			return _jsonTextReaderHandler;
		}
		return _jsonSerializerInternal;
	}

	internal override object Compute(JsonTextReader jsonTextReader, Type type)
	{
		if (_jsonTextReaderHandler != null)
		{
			return _jsonTextReaderHandler.Compute(jsonTextReader, type, flag2: false);
		}
		return _iBoosterXService9.Compute3(jsonTextReader, type);
	}

	internal override void ApplyJsonTextReader(JsonTextReader jsonTextReader, object target)
	{
		if (_jsonTextReaderHandler != null)
		{
			_jsonTextReaderHandler.ApplyJsonTextReader(jsonTextReader, target);
		}
		else
		{
			_iBoosterXService9.ApplyJsonTextReader2(jsonTextReader, target);
		}
	}

	internal override void ApplyTopModel(TopModel topModel, object target, Type type)
	{
		if (_jsonSerializerInternal != null)
		{
			_jsonSerializerInternal.ApplyTopModel(topModel, target, type);
		}
		else
		{
			_iBoosterXService9.ApplyTopModel3(topModel, target);
		}
	}
}
