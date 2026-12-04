using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal sealed class JsonSerializerInternal : ErrorModelEntry
{
	private Type _targetType;

	private int _count;

	private readonly List<object> _list = new List<object>();

	public JsonSerializerInternal(JsonSerializer jsonSerializer)
		: base(jsonSerializer)
	{
	}

	public void ApplyTopModel(TopModel topModel, object target, Type type)
	{
		if (topModel == null)
		{
			throw new ArgumentNullException("jsonWriter");
		}
		_targetType = type;
		_count = _list.Count + 1;
		JsonContract jsonContract = ResolveJsonContract(target);
		try
		{
			if (Validate(target, null, jsonContract, null, null))
			{
				ApplyTopModel4(topModel, target);
			}
			else
			{
				ApplyTopModel3(topModel, target, jsonContract, null, null, null);
			}
		}
		catch (Exception exception)
		{
			if (!Validate(null, jsonContract, null, null, topModel.Path, exception))
			{
				RunAction();
				throw;
			}
			ApplyTopModel12(topModel, 0);
		}
		finally
		{
			_targetType = null;
		}
	}

	private JsonSerializerInternalJsonSerializer CreateJsonSerializerInternalJsonSerializer()
	{
		if (__value == null)
		{
			__value = new JsonSerializerInternalJsonSerializer(this);
		}
		return __value;
	}

	private JsonContract ResolveJsonContract(object value)
	{
		if (value == null)
		{
			return null;
		}
		return ResolveJsonContract2(value);
	}

	private JsonContract ResolveJsonContract2(object value)
	{
		return _jsonSerializer._jsonContractProvider.ResolveJsonContract(value.GetType());
	}

	private void ApplyTopModel2(TopModel topModel, object target, EmptyModeJsonContract emptyModeJsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		if (emptyModeJsonContract.GetEmptyMode() == EmptyMode.Bytes && IsValidJsonSerializerKind82((JsonSerializerKind8)1, emptyModeJsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2))
		{
			topModel.RunAction10();
			ApplyTopModel10(topModel, emptyModeJsonContract._value);
			topModel.RunAction9("$value", flag: false);
			TopModel.ApplyTopModel(topModel, emptyModeJsonContract.GetEmptyMode(), target);
			topModel.RunAction11();
		}
		else
		{
			TopModel.ApplyTopModel(topModel, emptyModeJsonContract.GetEmptyMode(), target);
		}
	}

	private void ApplyTopModel3(TopModel topModel, object target, JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		object obj;
		if (defaultValueModel != null)
		{
			obj = defaultValueModel.GetJsonConverter3();
			if (obj != null)
			{
				goto IL_0065;
			}
		}
		if (defaultValueModel2 != null)
		{
			obj = defaultValueModel2.GetJsonConverter33();
			if (obj != null)
			{
				goto IL_0065;
			}
		}
		if (jsonConverterJsonContract != null)
		{
			obj = jsonConverterJsonContract.GetJsonConverter3();
			if (obj != null)
			{
				goto IL_0065;
			}
		}
		obj = jsonContract.JsonConverter3 ?? _jsonSerializer.ResolveJsonConverter3(jsonContract.GetType()) ?? jsonContract.JsonConverter32;
		goto IL_0065;
		IL_0065:
		JsonConverter3 jsonConverter = (JsonConverter3)obj;
		if (jsonConverter != null && jsonConverter.CanExecute())
		{
			AddEntryTopModel(topModel, jsonConverter, target, jsonContract, jsonConverterJsonContract, defaultValueModel2);
			return;
		}
		switch (jsonContract._jsonContractKind2)
		{
		case (JsonContractKind2)1:
			AddEntry(topModel, target, (TypeManager2)jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			break;
		case (JsonContractKind2)2:
		{
			TypeManager typeManager2 = (TypeManager)jsonContract;
			if (!typeManager2.GetFlag())
			{
				AddEntry2(topModel, (IEnumerable)target, typeManager2, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			}
			else
			{
				AddEntry3(topModel, (Array)target, typeManager2, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			}
			break;
		}
		case (JsonContractKind2)3:
			ApplyTopModel2(topModel, target, (EmptyModeJsonContract)jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			break;
		case (JsonContractKind2)4:
			ApplyTopModel5(topModel, target, (CoreItem14)jsonContract);
			break;
		case (JsonContractKind2)5:
		{
			TypeManager3 typeManager = (TypeManager3)jsonContract;
			IDictionary dictionary3;
			if (!(target is IDictionary dictionary))
			{
				IDictionary dictionary2 = typeManager.ResolveIKeysModel(target);
				dictionary3 = dictionary2;
			}
			else
			{
				dictionary3 = dictionary;
			}
			AddEntry6(topModel, dictionary3, typeManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			break;
		}
		case (JsonContractKind2)6:
			AddEntry5(topModel, (IDynamicMetaObjectProvider)target, (TypeKeyedCollectionManager)jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			break;
		case (JsonContractKind2)7:
			AddEntry4(topModel, (ISerializable)target, (CoreItem)jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			break;
		case (JsonContractKind2)8:
			((ParentModel)target).ApplyTopModel(topModel, _jsonSerializer.CreateCustomCollection().ToArray());
			break;
		}
	}

	private bool? ResolveBoolean(JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		bool? result = null;
		if (defaultValueModel != null)
		{
			result = defaultValueModel.GetNullable2();
		}
		if (!result.HasValue && defaultValueModel2 != null)
		{
			result = defaultValueModel2.GetNullable8();
		}
		if (!result.HasValue && jsonConverterJsonContract != null)
		{
			result = jsonConverterJsonContract.GetNullable2();
		}
		if (!result.HasValue)
		{
			result = jsonContract.GetNullable();
		}
		return result;
	}

	private bool Validate(object value, DefaultValueModel defaultValueModel, JsonContract jsonContract, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		if (value == null)
		{
			return false;
		}
		if (jsonContract._jsonContractKind2 != (JsonContractKind2)3 && jsonContract._jsonContractKind2 != (JsonContractKind2)4)
		{
			bool? flag = ResolveBoolean(jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
			if (!flag.HasValue)
			{
				flag = ((jsonContract._jsonContractKind2 != (JsonContractKind2)2) ? new bool?(IsValidJsonSerializerKind4(_jsonSerializer._jsonSerializerKind4, (JsonSerializerKind4)1)) : new bool?(IsValidJsonSerializerKind4(_jsonSerializer._jsonSerializerKind4, (JsonSerializerKind4)2)));
			}
			if (!flag.GetValueOrDefault())
			{
				return false;
			}
			return _jsonSerializer.CreateIBoosterXService9().Validate(this, value);
		}
		return false;
	}

	private bool Validate2(object value, TypeManager2 typeManager2, DefaultValueModel defaultValueModel)
	{
		if (value == null && ResolveNullValueHandling(typeManager2, defaultValueModel) == (NullValueHandling)1)
		{
			return false;
		}
		if (IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)1) && ArgumentOutOfRangeExceptionHelper.Matches(value, defaultValueModel.Compute()))
		{
			return false;
		}
		return true;
	}

	private bool ContainsItem(TopModel topModel, object target, DefaultValueModel defaultValueModel, JsonContract jsonContract, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		if (target == null)
		{
			return true;
		}
		if (jsonContract._jsonContractKind2 != (JsonContractKind2)3 && jsonContract._jsonContractKind2 != (JsonContractKind2)4)
		{
			JsonSerializerKind2? jsonSerializerKind = null;
			if (defaultValueModel != null)
			{
				jsonSerializerKind = defaultValueModel.GetNullable5();
			}
			if (!jsonSerializerKind.HasValue && defaultValueModel2 != null)
			{
				jsonSerializerKind = defaultValueModel2.GetNullable10();
			}
			if (!jsonSerializerKind.HasValue && jsonConverterJsonContract != null)
			{
				jsonSerializerKind = jsonConverterJsonContract.GetNullable3();
			}
			if ((_jsonSerializer._items != null) ? _list.Matches2(target, _jsonSerializer._items) : _list.Contains(target))
			{
				string text = "Self referencing loop detected";
				if (defaultValueModel != null)
				{
					text += " for property '{0}'".FormatText(CultureInfo.InvariantCulture, defaultValueModel.GetText());
				}
				text += " with type '{0}'.".FormatText(CultureInfo.InvariantCulture, target.GetType());
				switch (jsonSerializerKind.GetValueOrDefault(_jsonSerializer._jsonSerializerKind2))
				{
				case (JsonSerializerKind2)0:
					throw PathModel3.CreateIPathModel(null, topModel.GetText(), text, null);
				case (JsonSerializerKind2)1:
					if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
					{
						_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, text + ". Skipping serializing self referenced value."), null);
					}
					return false;
				case (JsonSerializerKind2)2:
					if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
					{
						_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, text + ". Serializing self referenced value."), null);
					}
					return true;
				}
			}
			return true;
		}
		return true;
	}

	private void ApplyTopModel4(TopModel topModel, object target)
	{
		string text = FormatText(topModel, target);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Writing object reference to Id '{0}' for {1}.".FormatTextString(CultureInfo.InvariantCulture, text, target.GetType())), null);
		}
		topModel.RunAction10();
		topModel.RunAction9("$ref", flag: false);
		topModel.ApplyDateTime(text);
		topModel.RunAction11();
	}

	private string FormatText(TopModel topModel, object target)
	{
		try
		{
			return _jsonSerializer.CreateIBoosterXService9().FormatText(this, target);
		}
		catch (Exception exception)
		{
			throw PathModel3.CreateIPathModel(null, topModel.GetText(), "Error writing object reference for '{0}'.".FormatText(CultureInfo.InvariantCulture, target.GetType()), exception);
		}
	}

	internal static bool TryGetValue(object value, Type type, out string text2)
	{
		if (JsonTypeReflector.TryGetValue(type, out var typeConverter))
		{
			text2 = typeConverter.ConvertToInvariantString(value);
			return true;
		}
		if (value is Type type2)
		{
			text2 = type2.AssemblyQualifiedName;
			return true;
		}
		text2 = null;
		return false;
	}

	private void ApplyTopModel5(TopModel topModel, object target, CoreItem14 coreItem14)
	{
		ApplyTopModel6(topModel, coreItem14, target);
		TryGetValue(target, coreItem14.GetType(), out var text);
		topModel.ApplyDateTime(text);
		ApplyTopModel7(topModel, coreItem14, target);
	}

	private void ApplyTopModel6(TopModel topModel, JsonContract jsonContract, object obj2)
	{
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Started serializing {0}".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType())), null);
		}
		jsonContract.CleanupResources(obj2, _jsonSerializer._streamingContext);
	}

	private void ApplyTopModel7(TopModel topModel, JsonContract jsonContract, object obj2)
	{
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Finished serializing {0}".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType())), null);
		}
		jsonContract.CleanupResources2(obj2, _jsonSerializer._streamingContext);
	}

	private void AddEntry(TopModel topModel, object target, TypeManager2 typeManager2, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		ApplyTopModel6(topModel, typeManager2, target);
		_list.Add(target);
		ApplyTopModel8(topModel, target, typeManager2, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		int top = topModel.Top;
		for (int i = 0; i < typeManager2.TypeKeyedCollection.Count; i++)
		{
			DefaultValueModel defaultValueModel3 = typeManager2.TypeKeyedCollection[i];
			try
			{
				if (TryGetValueTopModel(topModel, target, typeManager2, defaultValueModel, defaultValueModel3, out var jsonContract, out var obj))
				{
					defaultValueModel3.ApplyTopModel(topModel);
					ApplyTopModel3(topModel, obj, jsonContract, defaultValueModel3, typeManager2, defaultValueModel);
				}
			}
			catch (Exception exception)
			{
				if (!Validate(target, typeManager2, defaultValueModel3.GetText(), null, topModel.GetText(), exception))
				{
					throw;
				}
				ApplyTopModel12(topModel, top);
			}
		}
		IEnumerable<KeyValuePair<object, object>> enumerable = typeManager2.GetKeyValueEnumeratorDelegate()?.Invoke(target);
		if (enumerable != null)
		{
			foreach (KeyValuePair<object, object> item in enumerable)
			{
				JsonContract jsonContract2 = ResolveJsonContract2(item.Key);
				JsonContract jsonContract3 = ResolveJsonContract(item.Value);
				string text = TryResolve(topModel, item.Key, jsonContract2, out var _);
				text = ((typeManager2.String != null) ? typeManager2.String(text) : text);
				if (Validate(item.Value, null, jsonContract3, typeManager2, defaultValueModel))
				{
					topModel.RemoveEntry(text);
					ApplyTopModel4(topModel, item.Value);
				}
				else if (ContainsItem(topModel, item.Value, null, jsonContract3, typeManager2, defaultValueModel))
				{
					topModel.RemoveEntry(text);
					ApplyTopModel3(topModel, item.Value, jsonContract3, null, typeManager2, defaultValueModel);
				}
			}
		}
		topModel.RunAction11();
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, typeManager2, target);
	}

	private bool TryGetValueTopModel(TopModel topModel, object target, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel, DefaultValueModel defaultValueModel2, out JsonContract jsonContract, out object obj6)
	{
		if (!defaultValueModel2.GetFlag() && defaultValueModel2.GetFlag2() && IsValidTopModel2(topModel, defaultValueModel2, target) && IsValidTopModel3(topModel, defaultValueModel2, target))
		{
			if (defaultValueModel2.GetJsonContract() == null)
			{
				defaultValueModel2.SetJsonContract(_jsonSerializer._jsonContractProvider.ResolveJsonContract(defaultValueModel2.TargetType));
			}
			obj6 = defaultValueModel2.GetBoosterXService5().Compute(target);
			jsonContract = (defaultValueModel2.GetJsonContract().__value ? defaultValueModel2.GetJsonContract() : ResolveJsonContract(obj6));
			if (Validate2(obj6, jsonConverterJsonContract as TypeManager2, defaultValueModel2))
			{
				if (Validate(obj6, defaultValueModel2, jsonContract, jsonConverterJsonContract, defaultValueModel))
				{
					defaultValueModel2.ApplyTopModel(topModel);
					ApplyTopModel4(topModel, obj6);
					return false;
				}
				if (!ContainsItem(topModel, obj6, defaultValueModel2, jsonContract, jsonConverterJsonContract, defaultValueModel))
				{
					return false;
				}
				if (obj6 == null)
				{
					TypeManager2 typeManager = jsonConverterJsonContract as TypeManager2;
					switch (defaultValueModel2._defaultValueResult ?? (typeManager?.GetNullable2()).GetValueOrDefault())
					{
					case (DefaultValueResult)2:
						throw PathModel3.CreateIPathModel(null, topModel.GetText(), "Cannot write a null value for property '{0}'. Property requires a value.".FormatText(CultureInfo.InvariantCulture, defaultValueModel2.GetText()), null);
					case (DefaultValueResult)3:
						throw PathModel3.CreateIPathModel(null, topModel.GetText(), "Cannot write a null value for property '{0}'. Property requires a non-null value.".FormatText(CultureInfo.InvariantCulture, defaultValueModel2.GetText()), null);
					}
				}
				return true;
			}
		}
		jsonContract = null;
		obj6 = null;
		return false;
	}

	private void ApplyTopModel8(TopModel topModel, object target, JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		topModel.RunAction10();
		if ((ResolveBoolean(jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2) ?? IsValidJsonSerializerKind4(_jsonSerializer._jsonSerializerKind4, (JsonSerializerKind4)1)) && (defaultValueModel == null || defaultValueModel.GetFlag3() || ContainsItemJsonConverterJsonContract(jsonConverterJsonContract, defaultValueModel)))
		{
			ApplyTopModel9(topModel, jsonContract.GetType(), target);
		}
		if (IsValidJsonSerializerKind82((JsonSerializerKind8)1, jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2))
		{
			ApplyTopModel10(topModel, jsonContract.GetType());
		}
	}

	private bool ContainsItemJsonConverterJsonContract(JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel)
	{
		if (!(jsonConverterJsonContract is TypeManager2 typeManager))
		{
			return false;
		}
		return typeManager.TypeKeyedCollection2.Contains(defaultValueModel.GetText());
	}

	private void ApplyTopModel9(TopModel topModel, Type type, object obj2)
	{
		string text = FormatText(topModel, obj2);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
		{
			_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Writing object reference Id '{0}' for {1}.".FormatTextString(CultureInfo.InvariantCulture, text, type)), null);
		}
		topModel.RunAction9("$id", flag: false);
		topModel.ApplyDateTime(text);
	}

	private void ApplyTopModel10(TopModel topModel, Type type)
	{
		string text = ReflectionUtils.FormatText(type, _jsonSerializer._jsonSerializerKind6, _jsonSerializer._typeProvider);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
		{
			_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Writing type name '{0}' for {1}.".FormatTextString(CultureInfo.InvariantCulture, text, type)), null);
		}
		topModel.RunAction9("$type", flag: false);
		topModel.ApplyDateTime(text);
	}

	private bool IsValidJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7, JsonSerializerKind7 jsonSerializerKind72)
	{
		return (jsonSerializerKind7 & jsonSerializerKind72) == jsonSerializerKind72;
	}

	private bool IsValidJsonSerializerKind4(JsonSerializerKind4 jsonSerializerKind4, JsonSerializerKind4 jsonSerializerKind42)
	{
		return (jsonSerializerKind4 & jsonSerializerKind42) == jsonSerializerKind42;
	}

	private bool IsValidJsonSerializerKind8(JsonSerializerKind8 jsonSerializerKind8, JsonSerializerKind8 jsonSerializerKind82)
	{
		return (jsonSerializerKind8 & jsonSerializerKind82) == jsonSerializerKind82;
	}

	private void AddEntryTopModel(TopModel topModel, JsonConverter3 jsonConverter3, object obj2, JsonContract jsonContract, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel)
	{
		if (Validate(obj2, null, jsonContract, jsonConverterJsonContract, defaultValueModel))
		{
			ApplyTopModel4(topModel, obj2);
		}
		else if (ContainsItem(topModel, obj2, null, jsonContract, jsonConverterJsonContract, defaultValueModel))
		{
			_list.Add(obj2);
			if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
			{
				_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Started serializing {0} with converter {1}.".FormatTextString(CultureInfo.InvariantCulture, obj2.GetType(), jsonConverter3.GetType())), null);
			}
			jsonConverter3.WriteJson(topModel, obj2, CreateJsonSerializerInternalJsonSerializer());
			if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
			{
				_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "Finished serializing {0} with converter {1}.".FormatTextString(CultureInfo.InvariantCulture, obj2.GetType(), jsonConverter3.GetType())), null);
			}
			_list.RemoveAt(_list.Count - 1);
		}
	}

	private void AddEntry2(TopModel topModel, IEnumerable enumerable, TypeManager typeManager, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		object obj = ((enumerable is IIsReadOnlyModel isReadOnlyModel) ? isReadOnlyModel.Value : enumerable);
		ApplyTopModel6(topModel, typeManager, obj);
		_list.Add(obj);
		bool flag = IsValidTopModel(topModel, obj, typeManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		topModel.RunAction5();
		int top = topModel.Top;
		int num = 0;
		foreach (object item in enumerable)
		{
			try
			{
				JsonContract jsonContract = typeManager.GetJsonContract2() ?? ResolveJsonContract(item);
				if (Validate(item, null, jsonContract, typeManager, defaultValueModel))
				{
					ApplyTopModel4(topModel, item);
				}
				else if (ContainsItem(topModel, item, null, jsonContract, typeManager, defaultValueModel))
				{
					ApplyTopModel3(topModel, item, jsonContract, null, typeManager, defaultValueModel);
				}
			}
			catch (Exception exception)
			{
				if (!Validate(obj, typeManager, num, null, topModel.GetText(), exception))
				{
					throw;
				}
				ApplyTopModel12(topModel, top);
			}
			finally
			{
				num++;
			}
		}
		topModel.RunAction6();
		if (flag)
		{
			topModel.RunAction11();
		}
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, typeManager, obj);
	}

	private void AddEntry3(TopModel topModel, Array array, TypeManager typeManager, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		ApplyTopModel6(topModel, typeManager, array);
		_list.Add(array);
		bool num = IsValidTopModel(topModel, array, typeManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		ApplyTopModel11(topModel, array, typeManager, defaultValueModel, topModel.Top, CollectionHelper.GetValue<int>());
		if (num)
		{
			topModel.RunAction11();
		}
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, typeManager, array);
	}

	private void ApplyTopModel11(TopModel topModel, Array array, TypeManager typeManager, DefaultValueModel defaultValueModel, int count4, int[] int32Array)
	{
		int num = int32Array.Length;
		int[] array2 = new int[num + 1];
		for (int i = 0; i < num; i++)
		{
			array2[i] = int32Array[i];
		}
		topModel.RunAction5();
		for (int j = array.GetLowerBound(num); j <= array.GetUpperBound(num); j++)
		{
			array2[num] = j;
			if (array2.Length == array.Rank)
			{
				object value = array.GetValue(array2);
				try
				{
					JsonContract jsonContract = typeManager.GetJsonContract2() ?? ResolveJsonContract(value);
					if (Validate(value, null, jsonContract, typeManager, defaultValueModel))
					{
						ApplyTopModel4(topModel, value);
					}
					else if (ContainsItem(topModel, value, null, jsonContract, typeManager, defaultValueModel))
					{
						ApplyTopModel3(topModel, value, jsonContract, null, typeManager, defaultValueModel);
					}
				}
				catch (Exception exception)
				{
					if (!Validate(array, typeManager, j, null, topModel.GetText(), exception))
					{
						throw;
					}
					ApplyTopModel12(topModel, count4 + 1);
				}
			}
			else
			{
				ApplyTopModel11(topModel, array, typeManager, defaultValueModel, count4 + 1, array2);
			}
		}
		topModel.RunAction6();
	}

	private bool IsValidTopModel(TopModel topModel, object target, TypeManager typeManager, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		bool num = ResolveBoolean(typeManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2) ?? IsValidJsonSerializerKind4(_jsonSerializer._jsonSerializerKind4, (JsonSerializerKind4)2);
		bool flag = num;
		flag = num && (defaultValueModel == null || defaultValueModel.GetFlag3() || ContainsItemJsonConverterJsonContract(jsonConverterJsonContract, defaultValueModel));
		bool flag2 = IsValidJsonSerializerKind82((JsonSerializerKind8)2, typeManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		bool num2 = flag || flag2;
		if (num2)
		{
			topModel.RunAction10();
			if (flag)
			{
				ApplyTopModel9(topModel, ((JsonContract)typeManager).GetType(), target);
			}
			if (flag2)
			{
				ApplyTopModel10(topModel, target.GetType());
			}
			topModel.RunAction9("$values", flag: false);
		}
		if (typeManager.GetJsonContract() == null)
		{
			typeManager.ApplyJsonContract(_jsonSerializer._jsonContractProvider.ResolveJsonContract(typeManager.GetType() ?? typeof(object)));
		}
		return num2;
	}

	[SecuritySafeCritical]
	private void AddEntry4(TopModel topModel, ISerializable serializable, CoreItem coreItem, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		if (!JsonTypeReflector.Validate4())
		{
			string value = "Type '{0}' implements ISerializable but cannot be serialized using the ISerializable interface because the current application is not fully trusted and ISerializable can expose secure data." + Environment.NewLine + "To fix this error either change the environment to be fully trusted, change the application to not deserialize the type, add JsonObjectAttribute to the type or change the JsonSerializer setting ContractResolver to use a new DefaultContractResolver with IgnoreSerializableInterface set to true." + Environment.NewLine;
			value = value.FormatText(CultureInfo.InvariantCulture, serializable.GetType());
			throw PathModel3.CreateIPathModel(null, topModel.GetText(), value, null);
		}
		ApplyTopModel6(topModel, coreItem, serializable);
		_list.Add(serializable);
		ApplyTopModel8(topModel, serializable, coreItem, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		SerializationInfo serializationInfo = new SerializationInfo(coreItem.GetType(), new FormatterConverter());
		serializable.GetObjectData(serializationInfo, _jsonSerializer._streamingContext);
		SerializationInfoEnumerator enumerator = serializationInfo.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			JsonContract jsonContract = ResolveJsonContract(current.Value);
			if (Validate(current.Value, null, jsonContract, coreItem, defaultValueModel))
			{
				topModel.RemoveEntry(current.Name);
				ApplyTopModel4(topModel, current.Value);
			}
			else if (ContainsItem(topModel, current.Value, null, jsonContract, coreItem, defaultValueModel))
			{
				topModel.RemoveEntry(current.Name);
				ApplyTopModel3(topModel, current.Value, jsonContract, null, coreItem, defaultValueModel);
			}
		}
		topModel.RunAction11();
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, coreItem, serializable);
	}

	private void AddEntry5(TopModel topModel, IDynamicMetaObjectProvider dynamicMetaObjectProvider, TypeKeyedCollectionManager typeKeyedCollectionManager, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		ApplyTopModel6(topModel, typeKeyedCollectionManager, dynamicMetaObjectProvider);
		_list.Add(dynamicMetaObjectProvider);
		ApplyTopModel8(topModel, dynamicMetaObjectProvider, typeKeyedCollectionManager, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		int top = topModel.Top;
		for (int i = 0; i < typeKeyedCollectionManager.GetTypeKeyedCollection().Count; i++)
		{
			DefaultValueModel defaultValueModel3 = typeKeyedCollectionManager.GetTypeKeyedCollection()[i];
			if (!defaultValueModel3.GetFlag4())
			{
				continue;
			}
			try
			{
				if (TryGetValueTopModel(topModel, dynamicMetaObjectProvider, typeKeyedCollectionManager, defaultValueModel, defaultValueModel3, out var jsonContract, out var obj))
				{
					defaultValueModel3.ApplyTopModel(topModel);
					ApplyTopModel3(topModel, obj, jsonContract, defaultValueModel3, typeKeyedCollectionManager, defaultValueModel);
				}
			}
			catch (Exception exception)
			{
				if (!Validate(dynamicMetaObjectProvider, typeKeyedCollectionManager, defaultValueModel3.GetText(), null, topModel.GetText(), exception))
				{
					throw;
				}
				ApplyTopModel12(topModel, top);
			}
		}
		foreach (string item in dynamicMetaObjectProvider.ResolveString())
		{
			if (!typeKeyedCollectionManager.TryGetValue(dynamicMetaObjectProvider, item, out var obj2))
			{
				continue;
			}
			try
			{
				JsonContract jsonContract2 = ResolveJsonContract(obj2);
				if (Validate3(obj2) && ContainsItem(topModel, obj2, null, jsonContract2, typeKeyedCollectionManager, defaultValueModel))
				{
					string value = ((typeKeyedCollectionManager.String != null) ? typeKeyedCollectionManager.String(item) : item);
					topModel.RemoveEntry(value);
					ApplyTopModel3(topModel, obj2, jsonContract2, null, typeKeyedCollectionManager, defaultValueModel);
				}
			}
			catch (Exception exception2)
			{
				if (!Validate(dynamicMetaObjectProvider, typeKeyedCollectionManager, item, null, topModel.GetText(), exception2))
				{
					throw;
				}
				ApplyTopModel12(topModel, top);
			}
		}
		topModel.RunAction11();
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, typeKeyedCollectionManager, dynamicMetaObjectProvider);
	}

	private bool Validate3(object value)
	{
		if (_jsonSerializer._nullValueHandling == (NullValueHandling)1 && value == null)
		{
			return false;
		}
		if (IsValidJsonSerializerKind7(_jsonSerializer._jsonSerializerKind7, (JsonSerializerKind7)1) && (value == null || ArgumentOutOfRangeExceptionHelper.Matches(value, ReflectionUtils.ComputeType(value.GetType()))))
		{
			return false;
		}
		return true;
	}

	private bool IsValidJsonSerializerKind82(JsonSerializerKind8 jsonSerializerKind8, JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		JsonSerializerKind8 jsonSerializerKind9 = defaultValueModel?.GetNullable7() ?? defaultValueModel2?.GetNullable9() ?? jsonConverterJsonContract?.GetNullable4() ?? _jsonSerializer._jsonSerializerKind8;
		if (IsValidJsonSerializerKind8(jsonSerializerKind9, jsonSerializerKind8))
		{
			return true;
		}
		if (IsValidJsonSerializerKind8(jsonSerializerKind9, (JsonSerializerKind8)4))
		{
			if (defaultValueModel != null)
			{
				if (jsonContract._targetType != defaultValueModel.GetJsonContract()._value)
				{
					return true;
				}
			}
			else if (jsonConverterJsonContract != null)
			{
				if (jsonConverterJsonContract.GetJsonContract() == null || jsonContract._targetType != jsonConverterJsonContract.GetJsonContract()._value)
				{
					return true;
				}
			}
			else if (_targetType != null && _list.Count == _count)
			{
				JsonContract jsonContract2 = _jsonSerializer._jsonContractProvider.ResolveJsonContract(_targetType);
				if (jsonContract._targetType != jsonContract2._value)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AddEntry6(TopModel topModel, IDictionary dictionary, TypeManager3 typeManager3, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2)
	{
		object obj = ((dictionary is IKeysModel keysModel) ? keysModel.Value : dictionary);
		ApplyTopModel6(topModel, typeManager3, obj);
		_list.Add(obj);
		ApplyTopModel8(topModel, obj, typeManager3, defaultValueModel, jsonConverterJsonContract, defaultValueModel2);
		if (((JsonConverterJsonContract)typeManager3).GetJsonContract() == null)
		{
			typeManager3.ApplyJsonContract(_jsonSerializer._jsonContractProvider.ResolveJsonContract(typeManager3.GetType2() ?? typeof(object)));
		}
		if (typeManager3.GetJsonContract() == null)
		{
			typeManager3.SetJsonContract(_jsonSerializer._jsonContractProvider.ResolveJsonContract(typeManager3.GetType() ?? typeof(object)));
		}
		int top = topModel.Top;
		foreach (System.Collections.DictionaryEntry item in dictionary)
		{
			string text = TryResolve(topModel, item.Key, typeManager3.GetJsonContract(), out var flag);
			text = ((typeManager3.String != null) ? typeManager3.String(text) : text);
			try
			{
				object value = item.Value;
				JsonContract jsonContract = typeManager3.GetJsonContract2() ?? ResolveJsonContract(value);
				if (Validate(value, null, jsonContract, typeManager3, defaultValueModel))
				{
					topModel.RunAction9(text, flag);
					ApplyTopModel4(topModel, value);
				}
				else if (ContainsItem(topModel, value, null, jsonContract, typeManager3, defaultValueModel))
				{
					topModel.RunAction9(text, flag);
					ApplyTopModel3(topModel, value, jsonContract, null, typeManager3, defaultValueModel);
				}
			}
			catch (Exception exception)
			{
				if (!Validate(obj, typeManager3, text, null, topModel.GetText(), exception))
				{
					throw;
				}
				ApplyTopModel12(topModel, top);
			}
		}
		topModel.RunAction11();
		_list.RemoveAt(_list.Count - 1);
		ApplyTopModel7(topModel, typeManager3, obj);
	}

	private string TryResolve(TopModel topModel, object target, JsonContract jsonContract, out bool flag3)
	{
		if (jsonContract._jsonContractKind2 == (JsonContractKind2)3)
		{
			EmptyModeJsonContract emptyModeJsonContract = (EmptyModeJsonContract)jsonContract;
			switch (emptyModeJsonContract.GetEmptyMode())
			{
			default:
			{
				flag3 = true;
				if (emptyModeJsonContract._isEnabled3 && EnumUtils.TryGetValueType(emptyModeJsonContract._targetType, target, null, out var text))
				{
					return text;
				}
				return Convert.ToString(target, CultureInfo.InvariantCulture);
			}
			case EmptyMode.Single:
			case EmptyMode.SingleNullable:
			{
				float num2 = (float)target;
				flag3 = false;
				return num2.ToString("R", CultureInfo.InvariantCulture);
			}
			case EmptyMode.Double:
			case EmptyMode.DoubleNullable:
			{
				double num = (double)target;
				flag3 = false;
				return num.ToString("R", CultureInfo.InvariantCulture);
			}
			case EmptyMode.DateTime:
			case EmptyMode.DateTimeNullable:
			{
				DateTime timestamp = DateTimeExtensions2.ResolveDateTime((DateTime)target, topModel.GetJsonTextReaderKind2());
				flag3 = false;
				StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
				DateTimeExtensions2.ApplyTextWriter(stringWriter2, timestamp, topModel.GetJsonSerializerResult2(), topModel.Name, topModel.GetCultureInfo());
				return stringWriter2.ToString();
			}
			case EmptyMode.DateTimeOffset:
			case EmptyMode.DateTimeOffsetNullable:
			{
				flag3 = false;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				DateTimeExtensions2.ApplyTextWriter2(stringWriter, (DateTimeOffset)target, topModel.GetJsonSerializerResult2(), topModel.Name, topModel.GetCultureInfo());
				return stringWriter.ToString();
			}
			}
		}
		if (TryGetValue(target, target.GetType(), out var text2))
		{
			flag3 = true;
			return text2;
		}
		flag3 = true;
		return target.ToString();
	}

	private void ApplyTopModel12(TopModel topModel, int count)
	{
		RunAction();
		if (topModel.GetTopResult() == (TopResult)5)
		{
			topModel.RunAction2();
		}
		while (topModel.Top > count)
		{
			topModel.RunAction20();
		}
	}

	private bool IsValidTopModel2(TopModel topModel, DefaultValueModel defaultValueModel, object obj2)
	{
		if (defaultValueModel.Predicate == null)
		{
			return true;
		}
		bool flag = defaultValueModel.Predicate(obj2);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
		{
			_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "ShouldSerialize result for property '{0}' on {1}: {2}".FormatText2(CultureInfo.InvariantCulture, defaultValueModel.GetText(), defaultValueModel.GetType(), flag)), null);
		}
		return flag;
	}

	private bool IsValidTopModel3(TopModel topModel, DefaultValueModel defaultValueModel, object obj2)
	{
		if (defaultValueModel.Predicate3 == null)
		{
			return true;
		}
		bool flag = defaultValueModel.Predicate3(obj2);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
		{
			_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, topModel.Path, "IsSpecified result for property '{0}' on {1}: {2}".FormatText2(CultureInfo.InvariantCulture, defaultValueModel.GetText(), defaultValueModel.GetType(), flag)), null);
		}
		return flag;
	}
}
