using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal abstract class ErrorModelEntry
{
	private sealed class ItemComparer : IEqualityComparer<object>
	{
		bool IEqualityComparer<object>.Equals(object value, object target)
		{
			return value == target;
		}

		int IEqualityComparer<object>.GetHashCode(object value)
		{
			return RuntimeHelpers.GetHashCode(value);
		}
	}

	private ErrorModel _errorModel;

	private BoosterX.Core.DictionaryEntry3<string, object> _dictionaryEntry3;

	internal readonly JsonSerializer _jsonSerializer;

	internal readonly INewtonsoft _newtonsoft;

	protected internal JsonSerializerInternalJsonSerializer __value;

	protected internal ErrorModelEntry(JsonSerializer jsonSerializer)
	{
		ValidationUtils.ArgumentNotNull(jsonSerializer, "serializer");
		_jsonSerializer = jsonSerializer;
		_newtonsoft = jsonSerializer.INewtonsoft;
	}

	internal BoosterX.Core.DictionaryEntry3<string, object> CreateDictionaryEntry3()
	{
		if (_dictionaryEntry3 == null)
		{
			_dictionaryEntry3 = new BoosterX.Core.DictionaryEntry3<string, object>(EqualityComparer<string>.Default, new ItemComparer(), "A different value already has the Id '{0}'.", "A different Id has already been assigned for value '{0}'. This error may be caused by an object being reused multiple times during deserialization and can be fixed with the setting ObjectCreationHandling.Replace.");
		}
		return _dictionaryEntry3;
	}

	protected internal NullValueHandling ResolveNullValueHandling(TypeManager2 typeManager2, DefaultValueModel defaultValueModel)
	{
		return defaultValueModel.GetNullable3() ?? typeManager2?.GetNullable3() ?? _jsonSerializer._nullValueHandling;
	}

	private ErrorModel ResolveErrorModel(object value, object target, string text2, Exception exception)
	{
		if (_errorModel == null)
		{
			_errorModel = new ErrorModel(value, target, text2, exception);
		}
		if (_errorModel.Error != exception)
		{
			throw new InvalidOperationException("Current error context error is different to requested error.");
		}
		return _errorModel;
	}

	protected internal void RunAction()
	{
		if (_errorModel == null)
		{
			throw new InvalidOperationException("Could not clear error context. Error context is already null.");
		}
		_errorModel = null;
	}

	protected internal bool Validate(object value, JsonContract jsonContract, object obj2, IPathModel pathModel, string text4, Exception exception)
	{
		ErrorModel errorModel = ResolveErrorModel(value, obj2, text4, exception);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Error && !errorModel.GetFlag())
		{
			errorModel.SetFlag(enabled: true);
			string text5 = ((GetType() == typeof(JsonSerializerInternal)) ? "Error serializing" : "Error deserializing");
			if (jsonContract != null)
			{
				text5 = text5 + " " + jsonContract.GetType();
			}
			text5 = text5 + ". " + exception.Message;
			if (!(exception is BoosterXException3))
			{
				text5 = ObjectModeData.FormatTextIPathModel(pathModel, text4, text5);
			}
			_newtonsoft.CleanupResources(TraceLevel.Error, text5, exception);
		}
		if (jsonContract != null && value != null)
		{
			jsonContract.CleanupResources5(value, _jsonSerializer.GetStreamingContext(), errorModel);
		}
		if (!errorModel.GetFlag2())
		{
			_jsonSerializer.ApplyObjectEventArgs(new ObjectEventArgs(value, errorModel));
		}
		return errorModel.GetFlag2();
	}
}
