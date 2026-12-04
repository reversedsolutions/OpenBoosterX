using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

public abstract class JsonContract
{
	internal bool _isEnabled;

	internal bool _isEnabled2;

	internal bool _isEnabled3;

	internal Type _targetType;

	internal JsonContractKind _jsonContractKind;

	internal JsonContractKind2 _jsonContractKind2;

	internal bool _isEnabled4;

	internal bool __value;

	internal bool _isEnabled5;

	private List<StreamingContextEventHandler> _list;

	private List<StreamingContextEventHandler> _list2;

	private List<StreamingContextEventHandler> _list3;

	private List<StreamingContextEventHandler> _list4;

	private List<SerializationErrorCallback> _list5;

	private Type __value2;

	private readonly Type _type;

	private bool? _nullable;

	private bool _flag;

	public Type _value
	{
		get
		{
			return __value2;
		}
		set
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			__value2 = value;
			__value = __value2.IsValidType7();
			_isEnabled5 = !__value2.IsValidType2() && !__value2.IsValidType8();
		}
	}

	public JsonConverter3 JsonConverter3 { get; set; }

	public JsonConverter3 JsonConverter32 { get; internal set; }

	public Func<object> Value { get; set; }

	internal JsonContract(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "underlyingType");
		_type = type;
		type = ReflectionUtils.ResolveType3(type);
		_isEnabled = ReflectionUtils.IsValidType2(type);
		_targetType = ((!_isEnabled || !ReflectionUtils.IsValidType3(type)) ? type : Nullable.GetUnderlyingType(type));
		__value2 = (_value = _targetType);
		_isEnabled2 = JToken.IsValidType(_targetType);
		_isEnabled3 = _targetType.IsValidType5();
		_jsonContractKind = (JsonContractKind)0;
	}

	public new Type GetType()
	{
		return _type;
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(bool? enabled)
	{
		_nullable = enabled;
	}

	public IList<StreamingContextEventHandler> CreateStreamingContextEventHandler()
	{
		if (_list == null)
		{
			_list = new List<StreamingContextEventHandler>();
		}
		return _list;
	}

	public IList<StreamingContextEventHandler> CreateStreamingContextEventHandler2()
	{
		if (_list2 == null)
		{
			_list2 = new List<StreamingContextEventHandler>();
		}
		return _list2;
	}

	public IList<StreamingContextEventHandler> CreateStreamingContextEventHandler3()
	{
		if (_list3 == null)
		{
			_list3 = new List<StreamingContextEventHandler>();
		}
		return _list3;
	}

	public IList<StreamingContextEventHandler> CreateStreamingContextEventHandler4()
	{
		if (_list4 == null)
		{
			_list4 = new List<StreamingContextEventHandler>();
		}
		return _list4;
	}

	public IList<SerializationErrorCallback> CreateSerializationErrorCallback()
	{
		if (_list5 == null)
		{
			_list5 = new List<SerializationErrorCallback>();
		}
		return _list5;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal void CleanupResources(object value, StreamingContext streamingContext)
	{
		if (_list4 == null)
		{
			return;
		}
		foreach (StreamingContextEventHandler item in _list4)
		{
			item(value, streamingContext);
		}
	}

	internal void CleanupResources2(object value, StreamingContext streamingContext)
	{
		if (_list3 == null)
		{
			return;
		}
		foreach (StreamingContextEventHandler item in _list3)
		{
			item(value, streamingContext);
		}
	}

	internal void CleanupResources3(object value, StreamingContext streamingContext)
	{
		if (_list2 == null)
		{
			return;
		}
		foreach (StreamingContextEventHandler item in _list2)
		{
			item(value, streamingContext);
		}
	}

	internal void CleanupResources4(object value, StreamingContext streamingContext)
	{
		if (_list == null)
		{
			return;
		}
		foreach (StreamingContextEventHandler item in _list)
		{
			item(value, streamingContext);
		}
	}

	internal void CleanupResources5(object value, StreamingContext streamingContext, ErrorModel errorModel)
	{
		if (_list5 == null)
		{
			return;
		}
		foreach (SerializationErrorCallback item in _list5)
		{
			item(value, streamingContext, errorModel);
		}
	}

	internal static StreamingContextEventHandler CreateStreamingContextEventHandlerMethodInfo(MethodInfo methodInfo)
	{
		return delegate(object value4, StreamingContext streamingConte4P1)
		{
			methodInfo.Invoke(value4, new object[1] { streamingConte4P1 });
		};
	}

	internal static SerializationErrorCallback CreateSerializationErrorCallbackMethodInfo(MethodInfo methodInfo)
	{
		return delegate(object value2, StreamingContext streamingConte2P1, ErrorModel errorModel2P2)
		{
			methodInfo.Invoke(value2, new object[2] { streamingConte2P1, errorModel2P2 });
		};
	}
}
