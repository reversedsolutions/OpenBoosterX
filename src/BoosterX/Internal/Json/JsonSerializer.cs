using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Threading;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

public class JsonSerializer
{
	internal JsonSerializerKind8 _jsonSerializerKind8;

	internal JsonSerializerKind6 _jsonSerializerKind6;

	internal JsonSerializerKind4 _jsonSerializerKind4;

	internal JsonSerializerKind2 _jsonSerializerKind2;

	internal JsonSerializerKind3 _jsonSerializerKind3;

	internal JsonSerializerKind _jsonSerializerKind;

	internal NullValueHandling _nullValueHandling;

	internal JsonSerializerKind7 _jsonSerializerKind7;

	internal JsonSerializerKind9 _jsonSerializerKind9;

	internal JsonSerializerKind5 _jsonSerializerKind5;

	internal CustomCollection _customCollection;

	internal IJsonContractProvider _jsonContractProvider;

	internal INewtonsoft _iNewtonsoft;

	internal IEqualityComparer _items;

	internal ITypeProvider _typeProvider;

	internal StreamingContext _streamingContext;

	private IBoosterXService9 __value;

	private JsonSerializerResult3? _jsonSerializerResult3;

	private JsonSerializerResult2? _jsonSerializerResult2;

	private JsonTextReaderKind2? _jsonTextReaderKind2;

	private JsonTextReaderKind3? _jsonTextReaderKind3;

	private JsonSerializerResult4? _jsonSerializerResult4;

	private JsonTextReaderKind? _jsonTextReaderKind;

	private JsonSerializerResult? _jsonSerializerResult;

	private CultureInfo _cultureInfo;

	private int? _count;

	private bool _isEnabled;

	private bool? _isEnabled2;

	private string _text;

	private bool _isEnabled3;

	private EventHandler<ObjectEventArgs> _changed3Handlers;

	public virtual IBoosterXService9 _value
	{
		get
		{
			return CreateIBoosterXService9();
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "Reference resolver cannot be null.");
			}
			__value = value;
		}
	}

	public virtual INewtonsoft INewtonsoft
	{
		get
		{
			return _iNewtonsoft;
		}
		set
		{
			_iNewtonsoft = value;
		}
	}

	public virtual IEqualityComparer Items
	{
		get
		{
			return _items;
		}
		set
		{
			_items = value;
		}
	}

	public virtual event EventHandler<ObjectEventArgs> Changed3
	{
		add
		{
			EventHandler<ObjectEventArgs> eventHandler = _changed3Handlers;
			EventHandler<ObjectEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ObjectEventArgs> value2 = (EventHandler<ObjectEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref _changed3Handlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ObjectEventArgs> eventHandler = _changed3Handlers;
			EventHandler<ObjectEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ObjectEventArgs> value2 = (EventHandler<ObjectEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref _changed3Handlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public JsonSerializer()
	{
		_jsonSerializerKind2 = (JsonSerializerKind2)0;
		_jsonSerializerKind3 = (JsonSerializerKind3)0;
		_nullValueHandling = (NullValueHandling)0;
		_jsonSerializerKind7 = (JsonSerializerKind7)0;
		_jsonSerializerKind = (JsonSerializerKind)0;
		_jsonSerializerKind4 = (JsonSerializerKind4)0;
		_jsonSerializerKind9 = (JsonSerializerKind9)0;
		_jsonSerializerKind8 = (JsonSerializerKind8)0;
		_jsonSerializerKind5 = (JsonSerializerKind5)0;
		_streamingContext = ErrorModel3._streamingContext;
		_typeProvider = CustomSerializationBinder._customSerializationBinder;
		_cultureInfo = ErrorModel3._cultureInfo;
		_jsonContractProvider = ShouldSerializeService.GetIJsonContractProvider();
	}

	public virtual SerializationBinder GetSerializationBinder()
	{
		if (_typeProvider is SerializationBinder result)
		{
			return result;
		}
		if (!(_typeProvider is SerializationBinderEntry serializationBinderEntry))
		{
			throw new InvalidOperationException("Cannot get SerializationBinder because an ISerializationBinder was previously set.");
		}
		return serializationBinderEntry.SerializationBinder;
	}

	public virtual void ApplySerializationBinder(SerializationBinder serializationBinder)
	{
		if (serializationBinder == null)
		{
			throw new ArgumentNullException("serializationBinder", "Serialization binder cannot be null.");
		}
		_typeProvider = (serializationBinder as ITypeProvider) ?? new SerializationBinderEntry(serializationBinder);
	}

	public virtual ITypeProvider GetITypeProvider()
	{
		return _typeProvider;
	}

	public virtual void ApplyITypeProvider(ITypeProvider typeProvider)
	{
		if (typeProvider == null)
		{
			throw new ArgumentNullException("value", "Serialization binder cannot be null.");
		}
		_typeProvider = typeProvider;
	}

	public virtual JsonSerializerKind8 GetJsonSerializerKind8()
	{
		return _jsonSerializerKind8;
	}

	public virtual void ApplyJsonSerializerKind8(JsonSerializerKind8 jsonSerializerKind8)
	{
		if (jsonSerializerKind8 < (JsonSerializerKind8)0 || jsonSerializerKind8 > (JsonSerializerKind8)4)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind8 = jsonSerializerKind8;
	}

	public virtual FormatterAssemblyStyle GetFormatterAssemblyStyle()
	{
		return (FormatterAssemblyStyle)_jsonSerializerKind6;
	}

	public virtual void ApplyFormatterAssemblyStyle(FormatterAssemblyStyle formatterAssemblyStyle)
	{
		if (formatterAssemblyStyle < FormatterAssemblyStyle.Simple || formatterAssemblyStyle > FormatterAssemblyStyle.Full)
		{
			throw new ArgumentOutOfRangeException("formatterAssemblyStyle");
		}
		_jsonSerializerKind6 = (JsonSerializerKind6)formatterAssemblyStyle;
	}

	public virtual JsonSerializerKind6 GetJsonSerializerKind6()
	{
		return _jsonSerializerKind6;
	}

	public virtual void ApplyJsonSerializerKind6(JsonSerializerKind6 jsonSerializerKind6)
	{
		if (jsonSerializerKind6 < (JsonSerializerKind6)0 || jsonSerializerKind6 > (JsonSerializerKind6)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind6 = jsonSerializerKind6;
	}

	public virtual JsonSerializerKind4 GetJsonSerializerKind4()
	{
		return _jsonSerializerKind4;
	}

	public virtual void ApplyJsonSerializerKind4(JsonSerializerKind4 jsonSerializerKind4)
	{
		if (jsonSerializerKind4 < (JsonSerializerKind4)0 || jsonSerializerKind4 > (JsonSerializerKind4)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind4 = jsonSerializerKind4;
	}

	public virtual JsonSerializerKind2 GetJsonSerializerKind2()
	{
		return _jsonSerializerKind2;
	}

	public virtual void ApplyJsonSerializerKind2(JsonSerializerKind2 jsonSerializerKind2)
	{
		if (jsonSerializerKind2 < (JsonSerializerKind2)0 || jsonSerializerKind2 > (JsonSerializerKind2)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind2 = jsonSerializerKind2;
	}

	public virtual JsonSerializerKind3 GetJsonSerializerKind3()
	{
		return _jsonSerializerKind3;
	}

	public virtual void ApplyJsonSerializerKind3(JsonSerializerKind3 jsonSerializerKind3)
	{
		if (jsonSerializerKind3 < (JsonSerializerKind3)0 || jsonSerializerKind3 > (JsonSerializerKind3)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind3 = jsonSerializerKind3;
	}

	public virtual NullValueHandling GetNullValueHandling()
	{
		return _nullValueHandling;
	}

	public virtual void ApplyNullValueHandling(NullValueHandling nullValueHandling)
	{
		if (nullValueHandling < (NullValueHandling)0 || nullValueHandling > (NullValueHandling)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_nullValueHandling = nullValueHandling;
	}

	public virtual JsonSerializerKind7 GetJsonSerializerKind7()
	{
		return _jsonSerializerKind7;
	}

	public virtual void ApplyJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7)
	{
		if (jsonSerializerKind7 < (JsonSerializerKind7)0 || jsonSerializerKind7 > (JsonSerializerKind7)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind7 = jsonSerializerKind7;
	}

	public virtual JsonSerializerKind GetJsonSerializerKind()
	{
		return _jsonSerializerKind;
	}

	public virtual void ApplyJsonSerializerKind(JsonSerializerKind jsonSerializerKind)
	{
		if (jsonSerializerKind < (JsonSerializerKind)0 || jsonSerializerKind > (JsonSerializerKind)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind = jsonSerializerKind;
	}

	public virtual JsonSerializerKind9 GetJsonSerializerKind9()
	{
		return _jsonSerializerKind9;
	}

	public virtual void ApplyJsonSerializerKind9(JsonSerializerKind9 jsonSerializerKind9)
	{
		if (jsonSerializerKind9 < (JsonSerializerKind9)0 || jsonSerializerKind9 > (JsonSerializerKind9)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind9 = jsonSerializerKind9;
	}

	public virtual JsonSerializerKind5 GetJsonSerializerKind5()
	{
		return _jsonSerializerKind5;
	}

	public virtual void ApplyJsonSerializerKind5(JsonSerializerKind5 jsonSerializerKind5)
	{
		if (jsonSerializerKind5 < (JsonSerializerKind5)0 || jsonSerializerKind5 > (JsonSerializerKind5)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerKind5 = jsonSerializerKind5;
	}

	public virtual CustomCollection CreateCustomCollection()
	{
		if (_customCollection == null)
		{
			_customCollection = new CustomCollection();
		}
		return _customCollection;
	}

	public virtual IJsonContractProvider GetIJsonContractProvider()
	{
		return _jsonContractProvider;
	}

	public virtual void ApplyIJsonContractProvider(IJsonContractProvider jsonContractProvider)
	{
		_jsonContractProvider = jsonContractProvider ?? ShouldSerializeService.GetIJsonContractProvider();
	}

	public virtual StreamingContext GetStreamingContext()
	{
		return _streamingContext;
	}

	public virtual void ApplyStreamingContext(StreamingContext streamingContext)
	{
		_streamingContext = streamingContext;
	}

	public virtual JsonSerializerResult3 GetJsonSerializerResult3()
	{
		return _jsonSerializerResult3.GetValueOrDefault();
	}

	public virtual void ApplyJsonSerializerResult3(JsonSerializerResult3 jsonSerializerResult3)
	{
		_jsonSerializerResult3 = jsonSerializerResult3;
	}

	public virtual JsonSerializerResult2 GetJsonSerializerResult2()
	{
		return _jsonSerializerResult2.GetValueOrDefault();
	}

	public virtual void ApplyJsonSerializerResult2(JsonSerializerResult2 jsonSerializerResult2)
	{
		_jsonSerializerResult2 = jsonSerializerResult2;
	}

	public virtual JsonTextReaderKind2 GetJsonTextReaderKind2()
	{
		return _jsonTextReaderKind2.GetValueOrDefault((JsonTextReaderKind2)3);
	}

	public virtual void ApplyJsonTextReaderKind2(JsonTextReaderKind2 jsonTextReaderKind2)
	{
		_jsonTextReaderKind2 = jsonTextReaderKind2;
	}

	public virtual JsonTextReaderKind3 GetJsonTextReaderKind3()
	{
		return _jsonTextReaderKind3.GetValueOrDefault((JsonTextReaderKind3)1);
	}

	public virtual void ApplyJsonTextReaderKind3(JsonTextReaderKind3 jsonTextReaderKind3)
	{
		_jsonTextReaderKind3 = jsonTextReaderKind3;
	}

	public virtual JsonTextReaderKind GetJsonTextReaderKind()
	{
		return _jsonTextReaderKind.GetValueOrDefault();
	}

	public virtual void ApplyJsonTextReaderKind(JsonTextReaderKind jsonTextReaderKind)
	{
		_jsonTextReaderKind = jsonTextReaderKind;
	}

	public virtual JsonSerializerResult4 GetJsonSerializerResult4()
	{
		return _jsonSerializerResult4.GetValueOrDefault();
	}

	public virtual void ApplyJsonSerializerResult4(JsonSerializerResult4 jsonSerializerResult4)
	{
		_jsonSerializerResult4 = jsonSerializerResult4;
	}

	public virtual JsonSerializerResult GetJsonSerializerResult()
	{
		return _jsonSerializerResult.GetValueOrDefault();
	}

	public virtual void ApplyJsonSerializerResult(JsonSerializerResult jsonSerializerResult)
	{
		_jsonSerializerResult = jsonSerializerResult;
	}

	public virtual string GetText()
	{
		return _text ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
	}

	public virtual void RunAction(string value)
	{
		_text = value;
		_isEnabled3 = true;
	}

	public virtual CultureInfo GetCultureInfo()
	{
		return _cultureInfo ?? ErrorModel3._cultureInfo;
	}

	public virtual void ApplyCultureInfo(CultureInfo formatProvider)
	{
		_cultureInfo = formatProvider;
	}

	public virtual int? GetInt32()
	{
		return _count;
	}

	public virtual void RunAction2(int? value)
	{
		if (value <= 0)
		{
			throw new ArgumentException("Value must be positive.", "value");
		}
		_count = value;
		_isEnabled = true;
	}

	public virtual bool Validate()
	{
		return _isEnabled2.GetValueOrDefault();
	}

	public virtual void RunAction3(bool enabled)
	{
		_isEnabled2 = enabled;
	}

	internal bool Validate2()
	{
		return _isEnabled2.HasValue;
	}

	public static JsonSerializer GetInstance()
	{
		return new JsonSerializer();
	}

	public static JsonSerializer Create(ErrorModel3 errorModel3)
	{
		JsonSerializer instance = GetInstance();
		if (errorModel3 != null)
		{
			ApplyJsonSerializer(instance, errorModel3);
		}
		return instance;
	}

	public static JsonSerializer GetInstance2()
	{
		return Create(JsonConvert.ErrorModel3?.Invoke());
	}

	public static JsonSerializer CreateErrorModel3(ErrorModel3 errorModel3)
	{
		JsonSerializer instance = GetInstance2();
		if (errorModel3 != null)
		{
			ApplyJsonSerializer(instance, errorModel3);
		}
		return instance;
	}

	private static void ApplyJsonSerializer(JsonSerializer jsonSerializer, ErrorModel3 errorModel3)
	{
		if (!CollectionHelper.IsValidCollection(errorModel3.Items))
		{
			for (int i = 0; i < errorModel3.Items.Count; i++)
			{
				jsonSerializer.CreateCustomCollection().Insert(i, errorModel3.Items[i]);
			}
		}
		if (errorModel3._jsonSerializerKind8.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind8(errorModel3.GetJsonSerializerKind8());
		}
		if (errorModel3._jsonSerializerKind5.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind5(errorModel3.GetJsonSerializerKind5());
		}
		if (errorModel3._jsonSerializerKind6.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind6(errorModel3.GetJsonSerializerKind6());
		}
		if (errorModel3._jsonSerializerKind4.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind4(errorModel3.GetJsonSerializerKind4());
		}
		if (errorModel3._jsonSerializerKind2.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind2(errorModel3.GetJsonSerializerKind2());
		}
		if (errorModel3._jsonSerializerKind3.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind3(errorModel3.GetJsonSerializerKind3());
		}
		if (errorModel3._jsonSerializerKind.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind(errorModel3.GetJsonSerializerKind());
		}
		if (errorModel3._nullValueHandling.HasValue)
		{
			jsonSerializer.ApplyNullValueHandling(errorModel3.GetNullValueHandling());
		}
		if (errorModel3._jsonSerializerKind7.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind7(errorModel3.GetJsonSerializerKind7());
		}
		if (errorModel3._jsonSerializerKind9.HasValue)
		{
			jsonSerializer.ApplyJsonSerializerKind9(errorModel3.GetJsonSerializerKind9());
		}
		if (errorModel3._streamingContext2.HasValue)
		{
			jsonSerializer.ApplyStreamingContext(errorModel3.GetStreamingContext());
		}
		if (errorModel3._isEnabled.HasValue)
		{
			jsonSerializer._isEnabled2 = errorModel3._isEnabled;
		}
		if (errorModel3.Error != null)
		{
			jsonSerializer.Changed3 += errorModel3.Error;
		}
		if (errorModel3.GetJsonContractProvider() != null)
		{
			jsonSerializer.ApplyIJsonContractProvider(errorModel3.GetJsonContractProvider());
		}
		if (errorModel3.GetFunc() != null)
		{
			jsonSerializer._value = errorModel3.GetFunc()();
		}
		if (errorModel3.GetNewtonsoft() != null)
		{
			jsonSerializer.INewtonsoft = errorModel3.GetNewtonsoft();
		}
		if (errorModel3.GetEqualityComparer() != null)
		{
			jsonSerializer.Items = errorModel3.GetEqualityComparer();
		}
		if (errorModel3.GetTypeProvider() != null)
		{
			jsonSerializer.ApplyITypeProvider(errorModel3.GetTypeProvider());
		}
		if (errorModel3._jsonSerializerResult3.HasValue)
		{
			jsonSerializer._jsonSerializerResult3 = errorModel3._jsonSerializerResult3;
		}
		if (errorModel3._jsonSerializerResult2.HasValue)
		{
			jsonSerializer._jsonSerializerResult2 = errorModel3._jsonSerializerResult2;
		}
		if (errorModel3._jsonTextReaderKind2.HasValue)
		{
			jsonSerializer._jsonTextReaderKind2 = errorModel3._jsonTextReaderKind2;
		}
		if (errorModel3._jsonTextReaderKind3.HasValue)
		{
			jsonSerializer._jsonTextReaderKind3 = errorModel3._jsonTextReaderKind3;
		}
		if (errorModel3._name2)
		{
			jsonSerializer._text = errorModel3._name;
			jsonSerializer._isEnabled3 = errorModel3._name2;
		}
		if (errorModel3._jsonSerializerResult4.HasValue)
		{
			jsonSerializer._jsonSerializerResult4 = errorModel3._jsonSerializerResult4;
		}
		if (errorModel3._jsonTextReaderKind.HasValue)
		{
			jsonSerializer._jsonTextReaderKind = errorModel3._jsonTextReaderKind;
		}
		if (errorModel3._jsonSerializerResult.HasValue)
		{
			jsonSerializer._jsonSerializerResult = errorModel3._jsonSerializerResult;
		}
		if (errorModel3._cultureInfo2 != null)
		{
			jsonSerializer._cultureInfo = errorModel3._cultureInfo2;
		}
		if (errorModel3._isEnabled2)
		{
			jsonSerializer._count = errorModel3._count;
			jsonSerializer._isEnabled = errorModel3._isEnabled2;
		}
	}

	[DebuggerStepThrough]
	public void ApplyTextReader(TextReader reader, object target)
	{
		ApplyJsonTextReader2(new TextReaderJsonTextReader(reader), target);
	}

	[DebuggerStepThrough]
	public void ApplyJsonTextReader2(JsonTextReader jsonTextReader, object target)
	{
		ApplyJsonTextReader(jsonTextReader, target);
	}

	internal virtual void ApplyJsonTextReader(JsonTextReader jsonTextReader, object target)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		ValidationUtils.ArgumentNotNull(target, "target");
		TryResolve(jsonTextReader, out var formatProvider, out var jsonTextReaderKind, out var jsonTextReaderKind2, out var jsonTextReaderKind3, out var count, out var text);
		PathModel6 pathModel = ((INewtonsoft == null || INewtonsoft.GetTraceLevel() < TraceLevel.Verbose) ? null : CreatePathModel6(jsonTextReader));
		new JsonTextReaderHandler(this).ApplyJsonTextReader(pathModel ?? jsonTextReader, target);
		if (pathModel != null)
		{
			INewtonsoft.CleanupResources(TraceLevel.Verbose, pathModel.GetText3(), null);
		}
		ApplyJsonTextReader3(jsonTextReader, formatProvider, jsonTextReaderKind, jsonTextReaderKind2, jsonTextReaderKind3, count, text);
	}

	[DebuggerStepThrough]
	public object ComputeJsonTextReader(JsonTextReader jsonTextReader)
	{
		return Compute3(jsonTextReader, null);
	}

	[DebuggerStepThrough]
	public object ComputeTextReader(TextReader reader, Type type)
	{
		return Compute3(new TextReaderJsonTextReader(reader), type);
	}

	[DebuggerStepThrough]
	public T Compute2<T>(JsonTextReader jsonTextReader)
	{
		return (T)Compute3(jsonTextReader, typeof(T));
	}

	[DebuggerStepThrough]
	public object Compute3(JsonTextReader jsonTextReader, Type type)
	{
		return Compute(jsonTextReader, type);
	}

	internal virtual object Compute(JsonTextReader jsonTextReader, Type type)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		TryResolve(jsonTextReader, out var formatProvider, out var jsonTextReaderKind, out var jsonTextReaderKind2, out var jsonTextReaderKind3, out var count, out var text);
		PathModel6 pathModel = ((INewtonsoft == null || INewtonsoft.GetTraceLevel() < TraceLevel.Verbose) ? null : CreatePathModel6(jsonTextReader));
		object result = new JsonTextReaderHandler(this).Compute(pathModel ?? jsonTextReader, type, Validate());
		if (pathModel != null)
		{
			INewtonsoft.CleanupResources(TraceLevel.Verbose, pathModel.GetText3(), null);
		}
		ApplyJsonTextReader3(jsonTextReader, formatProvider, jsonTextReaderKind, jsonTextReaderKind2, jsonTextReaderKind3, count, text);
		return result;
	}

	internal void TryResolve(JsonTextReader jsonTextReader, out CultureInfo formatProvider, out JsonTextReaderKind2? jsonTextReaderKind2, out JsonTextReaderKind3? jsonTextReaderKind3, out JsonTextReaderKind? jsonTextReaderKind, out int? count5, out string text6)
	{
		if (_cultureInfo != null && !_cultureInfo.Equals(jsonTextReader.CultureInfo))
		{
			formatProvider = jsonTextReader.CultureInfo;
			jsonTextReader.CultureInfo = _cultureInfo;
		}
		else
		{
			formatProvider = null;
		}
		if (_jsonTextReaderKind2.HasValue && jsonTextReader.GetJsonTextReaderKind2() != _jsonTextReaderKind2)
		{
			jsonTextReaderKind2 = jsonTextReader.GetJsonTextReaderKind2();
			jsonTextReader.ApplyJsonTextReaderKind2(_jsonTextReaderKind2.GetValueOrDefault());
		}
		else
		{
			jsonTextReaderKind2 = null;
		}
		if (_jsonTextReaderKind3.HasValue && jsonTextReader.GetJsonTextReaderKind3() != _jsonTextReaderKind3)
		{
			jsonTextReaderKind3 = jsonTextReader.GetJsonTextReaderKind3();
			jsonTextReader.ApplyJsonTextReaderKind3(_jsonTextReaderKind3.GetValueOrDefault());
		}
		else
		{
			jsonTextReaderKind3 = null;
		}
		if (_jsonTextReaderKind.HasValue && jsonTextReader.GetJsonTextReaderKind() != _jsonTextReaderKind)
		{
			jsonTextReaderKind = jsonTextReader.GetJsonTextReaderKind();
			jsonTextReader.ApplyJsonTextReaderKind(_jsonTextReaderKind.GetValueOrDefault());
		}
		else
		{
			jsonTextReaderKind = null;
		}
		if (_isEnabled && jsonTextReader.GetNullable() != _count)
		{
			count5 = jsonTextReader.GetNullable();
			jsonTextReader.RunActionInt32(_count);
		}
		else
		{
			count5 = null;
		}
		if (_isEnabled3 && jsonTextReader.GetText2() != _text)
		{
			text6 = jsonTextReader.GetText2();
			jsonTextReader.SetText(_text);
		}
		else
		{
			text6 = null;
		}
		if (jsonTextReader is TextReaderJsonTextReader textReaderJsonTextReader && textReaderJsonTextReader.CharHandler == null && _jsonContractProvider is ShouldSerializeService shouldSerializeService)
		{
			textReaderJsonTextReader.CharHandler = shouldSerializeService.GetCustomCharHandler();
		}
	}

	private void ApplyJsonTextReader3(JsonTextReader jsonTextReader, CultureInfo formatProvider, JsonTextReaderKind2? jsonTextReaderKind2, JsonTextReaderKind3? jsonTextReaderKind3, JsonTextReaderKind? jsonTextReaderKind, int? count5, string text6)
	{
		if (formatProvider != null)
		{
			jsonTextReader.CultureInfo = formatProvider;
		}
		if (jsonTextReaderKind2.HasValue)
		{
			jsonTextReader.ApplyJsonTextReaderKind2(jsonTextReaderKind2.GetValueOrDefault());
		}
		if (jsonTextReaderKind3.HasValue)
		{
			jsonTextReader.ApplyJsonTextReaderKind3(jsonTextReaderKind3.GetValueOrDefault());
		}
		if (jsonTextReaderKind.HasValue)
		{
			jsonTextReader.ApplyJsonTextReaderKind(jsonTextReaderKind.GetValueOrDefault());
		}
		if (_isEnabled)
		{
			jsonTextReader.RunActionInt32(count5);
		}
		if (_isEnabled3)
		{
			jsonTextReader.SetText(text6);
		}
		if (jsonTextReader is TextReaderJsonTextReader textReaderJsonTextReader && textReaderJsonTextReader.CharHandler != null && _jsonContractProvider is ShouldSerializeService shouldSerializeService && textReaderJsonTextReader.CharHandler == shouldSerializeService.GetCustomCharHandler())
		{
			textReaderJsonTextReader.CharHandler = null;
		}
	}

	public void ApplyTextWriter(TextWriter writer, object target)
	{
		ApplyTopModel3(new TextWriterTopModel(writer), target);
	}

	public void ApplyTopModel2(TopModel topModel, object target, Type type)
	{
		ApplyTopModel(topModel, target, type);
	}

	public void ApplyTextWriter2(TextWriter writer, object target, Type type)
	{
		ApplyTopModel2(new TextWriterTopModel(writer), target, type);
	}

	public void ApplyTopModel3(TopModel topModel, object target)
	{
		ApplyTopModel(topModel, target, null);
	}

	private PathModel6 CreatePathModel6(JsonTextReader jsonTextReader)
	{
		PathModel6 pathModel = new PathModel6(jsonTextReader);
		if (jsonTextReader.GetJsonToken() != 0)
		{
			pathModel.RunAction10();
		}
		return pathModel;
	}

	internal virtual void ApplyTopModel(TopModel topModel, object target, Type type)
	{
		ValidationUtils.ArgumentNotNull(topModel, "jsonWriter");
		JsonSerializerResult3? jsonSerializerResult = null;
		if (_jsonSerializerResult3.HasValue && topModel.GetJsonSerializerResult3() != _jsonSerializerResult3)
		{
			jsonSerializerResult = topModel.GetJsonSerializerResult3();
			topModel.ApplyJsonSerializerResult3(_jsonSerializerResult3.GetValueOrDefault());
		}
		JsonSerializerResult2? jsonSerializerResult2 = null;
		if (_jsonSerializerResult2.HasValue && topModel.GetJsonSerializerResult2() != _jsonSerializerResult2)
		{
			jsonSerializerResult2 = topModel.GetJsonSerializerResult2();
			topModel.ApplyJsonSerializerResult2(_jsonSerializerResult2.GetValueOrDefault());
		}
		JsonTextReaderKind2? jsonTextReaderKind = null;
		if (_jsonTextReaderKind2.HasValue && topModel.GetJsonTextReaderKind2() != _jsonTextReaderKind2)
		{
			jsonTextReaderKind = topModel.GetJsonTextReaderKind2();
			topModel.ApplyJsonTextReaderKind2(_jsonTextReaderKind2.GetValueOrDefault());
		}
		JsonSerializerResult4? jsonSerializerResult3 = null;
		if (_jsonSerializerResult4.HasValue && topModel.GetJsonSerializerResult4() != _jsonSerializerResult4)
		{
			jsonSerializerResult3 = topModel.GetJsonSerializerResult4();
			topModel.ApplyJsonSerializerResult4(_jsonSerializerResult4.GetValueOrDefault());
		}
		JsonSerializerResult? jsonSerializerResult4 = null;
		if (_jsonSerializerResult.HasValue && topModel.GetJsonSerializerResult() != _jsonSerializerResult)
		{
			jsonSerializerResult4 = topModel.GetJsonSerializerResult();
			topModel.ApplyJsonSerializerResult(_jsonSerializerResult.GetValueOrDefault());
		}
		CultureInfo cultureInfo = null;
		if (_cultureInfo != null && !_cultureInfo.Equals(topModel.GetCultureInfo()))
		{
			cultureInfo = topModel.GetCultureInfo();
			topModel.SetCultureInfo(_cultureInfo);
		}
		string name = null;
		if (_isEnabled3 && topModel.Name != _text)
		{
			name = topModel.Name;
			topModel.Name = _text;
		}
		StringWriterTopModel stringWriterTopModel = ((INewtonsoft == null || INewtonsoft.GetTraceLevel() < TraceLevel.Verbose) ? null : new StringWriterTopModel(topModel));
		new JsonSerializerInternal(this).ApplyTopModel(stringWriterTopModel ?? topModel, target, type);
		if (stringWriterTopModel != null)
		{
			INewtonsoft.CleanupResources(TraceLevel.Verbose, stringWriterTopModel.GetText(), null);
		}
		if (jsonSerializerResult.HasValue)
		{
			topModel.ApplyJsonSerializerResult3(jsonSerializerResult.GetValueOrDefault());
		}
		if (jsonSerializerResult2.HasValue)
		{
			topModel.ApplyJsonSerializerResult2(jsonSerializerResult2.GetValueOrDefault());
		}
		if (jsonTextReaderKind.HasValue)
		{
			topModel.ApplyJsonTextReaderKind2(jsonTextReaderKind.GetValueOrDefault());
		}
		if (jsonSerializerResult3.HasValue)
		{
			topModel.ApplyJsonSerializerResult4(jsonSerializerResult3.GetValueOrDefault());
		}
		if (jsonSerializerResult4.HasValue)
		{
			topModel.ApplyJsonSerializerResult(jsonSerializerResult4.GetValueOrDefault());
		}
		if (_isEnabled3)
		{
			topModel.Name = name;
		}
		if (cultureInfo != null)
		{
			topModel.SetCultureInfo(cultureInfo);
		}
	}

	internal IBoosterXService9 CreateIBoosterXService9()
	{
		if (__value == null)
		{
			__value = new DictionaryEntry3Handler();
		}
		return __value;
	}

	internal JsonConverter3 ResolveJsonConverter3(Type type)
	{
		return ResolveJsonConverter32(_customCollection, type);
	}

	internal static JsonConverter3 ResolveJsonConverter32(IList<JsonConverter3> items, Type type)
	{
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				JsonConverter3 jsonConverter = items[i];
				if (jsonConverter.CanConvert(type))
				{
					return jsonConverter;
				}
			}
		}
		return null;
	}

	internal void ApplyObjectEventArgs(ObjectEventArgs e)
	{
		_changed3Handlers?.Invoke(this, e);
	}
}
