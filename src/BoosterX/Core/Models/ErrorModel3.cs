using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ErrorModel3
{
	internal static readonly StreamingContext _streamingContext;

	internal static readonly CultureInfo _cultureInfo;

	internal JsonSerializerResult3? _jsonSerializerResult3;

	internal JsonSerializerResult2? _jsonSerializerResult2;

	internal JsonTextReaderKind2? _jsonTextReaderKind2;

	internal JsonTextReaderKind3? _jsonTextReaderKind3;

	internal JsonSerializerResult4? _jsonSerializerResult4;

	internal JsonTextReaderKind? _jsonTextReaderKind;

	internal JsonSerializerResult? _jsonSerializerResult;

	internal CultureInfo _cultureInfo2;

	internal bool? _isEnabled;

	internal int? _count;

	internal bool _isEnabled2;

	internal string _name;

	internal bool _name2;

	internal JsonSerializerKind6? _jsonSerializerKind6;

	internal JsonSerializerKind7? _jsonSerializerKind7;

	internal JsonSerializerKind4? _jsonSerializerKind4;

	internal NullValueHandling? _nullValueHandling;

	internal JsonSerializerKind? _jsonSerializerKind;

	internal JsonSerializerKind3? _jsonSerializerKind3;

	internal JsonSerializerKind2? _jsonSerializerKind2;

	internal StreamingContext? _streamingContext2;

	internal JsonSerializerKind9? _jsonSerializerKind9;

	internal JsonSerializerKind8? _jsonSerializerKind8;

	internal JsonSerializerKind5? _jsonSerializerKind5;

	private IJsonContractProvider _jsonContractProvider;

	private IEqualityComparer _equalityComparer;

	private Func<IBoosterXService9> _selector;

	private INewtonsoft _newtonsoft;

	private ITypeProvider _typeProvider;

	public IList<JsonConverter3> Items { get; set; }

	public EventHandler<ObjectEventArgs> Error { get; set; }

	public string Name
	{
		get
		{
			return _name ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
		}
		set
		{
			_name = value;
			_name2 = true;
		}
	}

	public CultureInfo CultureInfo
	{
		get
		{
			return _cultureInfo2 ?? _cultureInfo;
		}
		set
		{
			_cultureInfo2 = value;
		}
	}

	static ErrorModel3()
	{
		_streamingContext = default(StreamingContext);
		_cultureInfo = CultureInfo.InvariantCulture;
	}

	[DebuggerStepThrough]
	public ErrorModel3()
	{
		Items = new List<JsonConverter3>();
	}

	public ErrorModel3(ErrorModel3 errorModel3)
	{
		_jsonTextReaderKind = errorModel3._jsonTextReaderKind;
		_jsonSerializerResult4 = errorModel3._jsonSerializerResult4;
		_jsonTextReaderKind3 = errorModel3._jsonTextReaderKind3;
		_jsonTextReaderKind2 = errorModel3._jsonTextReaderKind2;
		_jsonSerializerResult2 = errorModel3._jsonSerializerResult2;
		_jsonSerializerResult3 = errorModel3._jsonSerializerResult3;
		_count = errorModel3._count;
		_isEnabled2 = errorModel3._isEnabled2;
		_name = errorModel3._name;
		_name2 = errorModel3._name2;
		_streamingContext2 = errorModel3._streamingContext2;
		Error = errorModel3.Error;
		SetTypeProvider(errorModel3.GetTypeProvider());
		SetNewtonsoft(errorModel3.GetNewtonsoft());
		_cultureInfo2 = errorModel3._cultureInfo2;
		SetFunc(errorModel3.GetFunc());
		SetEqualityComparer(errorModel3.GetEqualityComparer());
		SetJsonContractProvider(errorModel3.GetJsonContractProvider());
		_jsonSerializerKind9 = errorModel3._jsonSerializerKind9;
		_jsonSerializerKind6 = errorModel3._jsonSerializerKind6;
		_jsonSerializerKind5 = errorModel3._jsonSerializerKind5;
		_jsonSerializerKind8 = errorModel3._jsonSerializerKind8;
		_jsonSerializerKind4 = errorModel3._jsonSerializerKind4;
		Items = errorModel3.Items.ToList();
		_jsonSerializerKind7 = errorModel3._jsonSerializerKind7;
		_nullValueHandling = errorModel3._nullValueHandling;
		_jsonSerializerKind = errorModel3._jsonSerializerKind;
		_jsonSerializerKind3 = errorModel3._jsonSerializerKind3;
		_jsonSerializerKind2 = errorModel3._jsonSerializerKind2;
		_isEnabled = errorModel3._isEnabled;
		_jsonSerializerResult = errorModel3._jsonSerializerResult;
	}

	public JsonSerializerKind2 GetJsonSerializerKind2()
	{
		return _jsonSerializerKind2.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind2(JsonSerializerKind2 jsonSerializerKind2)
	{
		_jsonSerializerKind2 = jsonSerializerKind2;
	}

	public JsonSerializerKind3 GetJsonSerializerKind3()
	{
		return _jsonSerializerKind3.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind3(JsonSerializerKind3 jsonSerializerKind3)
	{
		_jsonSerializerKind3 = jsonSerializerKind3;
	}

	public JsonSerializerKind GetJsonSerializerKind()
	{
		return _jsonSerializerKind.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind(JsonSerializerKind jsonSerializerKind)
	{
		_jsonSerializerKind = jsonSerializerKind;
	}

	public NullValueHandling GetNullValueHandling()
	{
		return _nullValueHandling.GetValueOrDefault();
	}

	public void ApplyNullValueHandling(NullValueHandling nullValueHandling)
	{
		_nullValueHandling = nullValueHandling;
	}

	public JsonSerializerKind7 GetJsonSerializerKind7()
	{
		return _jsonSerializerKind7.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7)
	{
		_jsonSerializerKind7 = jsonSerializerKind7;
	}

	public JsonSerializerKind4 GetJsonSerializerKind4()
	{
		return _jsonSerializerKind4.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind4(JsonSerializerKind4 jsonSerializerKind4)
	{
		_jsonSerializerKind4 = jsonSerializerKind4;
	}

	public JsonSerializerKind8 GetJsonSerializerKind8()
	{
		return _jsonSerializerKind8.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind8(JsonSerializerKind8 jsonSerializerKind8)
	{
		_jsonSerializerKind8 = jsonSerializerKind8;
	}

	public JsonSerializerKind5 GetJsonSerializerKind5()
	{
		return _jsonSerializerKind5.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind5(JsonSerializerKind5 jsonSerializerKind5)
	{
		_jsonSerializerKind5 = jsonSerializerKind5;
	}

	public FormatterAssemblyStyle GetFormatterAssemblyStyle()
	{
		return (FormatterAssemblyStyle)GetJsonSerializerKind6();
	}

	public void ApplyFormatterAssemblyStyle(FormatterAssemblyStyle formatterAssemblyStyle)
	{
		ApplyJsonSerializerKind6((JsonSerializerKind6)formatterAssemblyStyle);
	}

	public JsonSerializerKind6 GetJsonSerializerKind6()
	{
		return _jsonSerializerKind6.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind6(JsonSerializerKind6 jsonSerializerKind6)
	{
		_jsonSerializerKind6 = jsonSerializerKind6;
	}

	public JsonSerializerKind9 GetJsonSerializerKind9()
	{
		return _jsonSerializerKind9.GetValueOrDefault();
	}

	public void ApplyJsonSerializerKind9(JsonSerializerKind9 jsonSerializerKind9)
	{
		_jsonSerializerKind9 = jsonSerializerKind9;
	}

	public IJsonContractProvider GetJsonContractProvider()
	{
		return _jsonContractProvider;
	}

	public void SetJsonContractProvider(IJsonContractProvider jsonContractProvider)
	{
		_jsonContractProvider = jsonContractProvider;
	}

	public IEqualityComparer GetEqualityComparer()
	{
		return _equalityComparer;
	}

	public void SetEqualityComparer(IEqualityComparer equalityComparer)
	{
		_equalityComparer = equalityComparer;
	}

	public IBoosterXService9 GetIBoosterXService9()
	{
		return GetFunc()?.Invoke();
	}

	public void ApplyIBoosterXService9(IBoosterXService9 boosterXService9)
	{
		SetFunc((boosterXService9 != null) ? ((Func<IBoosterXService9>)(() => boosterXService9)) : null);
	}

	public Func<IBoosterXService9> GetFunc()
	{
		return _selector;
	}

	public void SetFunc(Func<IBoosterXService9> selector)
	{
		_selector = selector;
	}

	public INewtonsoft GetNewtonsoft()
	{
		return _newtonsoft;
	}

	public void SetNewtonsoft(INewtonsoft newtonsoft)
	{
		_newtonsoft = newtonsoft;
	}

	public SerializationBinder GetSerializationBinder()
	{
		if (GetTypeProvider() == null)
		{
			return null;
		}
		if (!(GetTypeProvider() is SerializationBinderEntry serializationBinderEntry))
		{
			throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
		}
		return serializationBinderEntry.SerializationBinder;
	}

	public void ApplySerializationBinder(SerializationBinder serializationBinder)
	{
		SetTypeProvider((serializationBinder == null) ? null : new SerializationBinderEntry(serializationBinder));
	}

	public ITypeProvider GetTypeProvider()
	{
		return _typeProvider;
	}

	public void SetTypeProvider(ITypeProvider typeProvider)
	{
		_typeProvider = typeProvider;
	}

	public StreamingContext GetStreamingContext()
	{
		return _streamingContext2 ?? _streamingContext;
	}

	public void ApplyStreamingContext(StreamingContext streamingContext)
	{
		_streamingContext2 = streamingContext;
	}

	public int? CreateInt32()
	{
		if (!_isEnabled2)
		{
			return 64;
		}
		return _count;
	}

	public void RunAction(int? value)
	{
		if (value <= 0)
		{
			throw new ArgumentException("Value must be positive.", "value");
		}
		_count = value;
		_isEnabled2 = true;
	}

	public JsonSerializerResult3 GetJsonSerializerResult3()
	{
		return _jsonSerializerResult3.GetValueOrDefault();
	}

	public void ApplyJsonSerializerResult3(JsonSerializerResult3 jsonSerializerResult3)
	{
		_jsonSerializerResult3 = jsonSerializerResult3;
	}

	public JsonSerializerResult2 GetJsonSerializerResult2()
	{
		return _jsonSerializerResult2.GetValueOrDefault();
	}

	public void ApplyJsonSerializerResult2(JsonSerializerResult2 jsonSerializerResult2)
	{
		_jsonSerializerResult2 = jsonSerializerResult2;
	}

	public JsonTextReaderKind2 GetJsonTextReaderKind2()
	{
		return _jsonTextReaderKind2.GetValueOrDefault((JsonTextReaderKind2)3);
	}

	public void ApplyJsonTextReaderKind2(JsonTextReaderKind2 jsonTextReaderKind2)
	{
		_jsonTextReaderKind2 = jsonTextReaderKind2;
	}

	public JsonTextReaderKind3 GetJsonTextReaderKind3()
	{
		return _jsonTextReaderKind3.GetValueOrDefault((JsonTextReaderKind3)1);
	}

	public void ApplyJsonTextReaderKind3(JsonTextReaderKind3 jsonTextReaderKind3)
	{
		_jsonTextReaderKind3 = jsonTextReaderKind3;
	}

	public JsonSerializerResult4 GetJsonSerializerResult4()
	{
		return _jsonSerializerResult4.GetValueOrDefault();
	}

	public void ApplyJsonSerializerResult4(JsonSerializerResult4 jsonSerializerResult4)
	{
		_jsonSerializerResult4 = jsonSerializerResult4;
	}

	public JsonTextReaderKind GetJsonTextReaderKind()
	{
		return _jsonTextReaderKind.GetValueOrDefault();
	}

	public void ApplyJsonTextReaderKind(JsonTextReaderKind jsonTextReaderKind)
	{
		_jsonTextReaderKind = jsonTextReaderKind;
	}

	public JsonSerializerResult GetJsonSerializerResult()
	{
		return _jsonSerializerResult.GetValueOrDefault();
	}

	public void ApplyJsonSerializerResult(JsonSerializerResult jsonSerializerResult)
	{
		_jsonSerializerResult = jsonSerializerResult;
	}

	public bool Validate()
	{
		return _isEnabled.GetValueOrDefault();
	}

	public void RunActionBoolean(bool enabled)
	{
		_isEnabled = enabled;
	}
}
