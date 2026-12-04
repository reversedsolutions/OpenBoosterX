using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal class JObject : HasValuesModel2, IDictionary<string, ParentModel>, ICollection<KeyValuePair<string, ParentModel>>, IEnumerable<KeyValuePair<string, ParentModel>>, IEnumerable, INotifyPropertyChanged, ICustomTypeDescriptor, INotifyPropertyChanging
{
	private sealed class SubEntry : BoosterX.Core.BinaryOperationBinderHandler<JObject>
	{
		public override bool TryGetValue(JObject jObject, GetMemberBinder getMemberBinder, out object obj2)
		{
			obj2 = jObject[getMemberBinder.Name];
			return true;
		}

		public override bool CreateBoolean(JObject jObject, SetMemberBinder setMemberBinder, object obj2)
		{
			ParentModel parentModel = obj2 as ParentModel;
			if (parentModel == null)
			{
				parentModel = new HasValuesModel(obj2);
			}
			jObject[setMemberBinder.Name] = parentModel;
			return true;
		}

		public override IEnumerable<string> ResolveString(JObject jObject)
		{
			return jObject.GetNameModel4().Select((NameModel4 nameModel47) => nameModel47.Name);
		}
	}

	private readonly KeysModel _keysModel = new KeysModel();

	private PropertyChangedEventHandler _propertyChangedHandlers;

	private PropertyChangingEventHandler _propertyChangingHandlers;

	public override BoosterX.UI.ObjectMode Type => BoosterX.UI.ObjectMode.Object;

	public override ParentModel this[object key]
	{
		get
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is string key2))
			{
				throw new ArgumentException("Accessed JObject values with invalid key value: {0}. Object property name expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			return this[key2];
		}
		set
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is string key2))
			{
				throw new ArgumentException("Set JObject values with invalid key value: {0}. Object property name expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			this[key2] = value;
		}
	}

	public ParentModel this[string key]
	{
		get
		{
			ValidationUtils.ArgumentNotNull(key, "propertyName");
			return ResolveNameModel4String(key, StringComparison.Ordinal)?.Value;
		}
		set
		{
			NameModel4 nameModel = ResolveNameModel4String(key, StringComparison.Ordinal);
			if (nameModel != null)
			{
				nameModel.Value = value;
				return;
			}
			RunAction2(key);
			Add(key, value);
			RunAction(key);
		}
	}

	ICollection<ParentModel> IDictionary<string, ParentModel>.Values
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	ICollection<string> IDictionary<string, ParentModel>.Keys => _keysModel.Keys;

	bool ICollection<KeyValuePair<string, ParentModel>>.IsReadOnly => false;

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public event PropertyChangingEventHandler PropertyChanging
	{
		[CompilerGenerated]
		add
		{
			PropertyChangingEventHandler propertyChangingEventHandler = _propertyChangingHandlers;
			PropertyChangingEventHandler propertyChangingEventHandler2;
			do
			{
				propertyChangingEventHandler2 = propertyChangingEventHandler;
				PropertyChangingEventHandler value2 = (PropertyChangingEventHandler)Delegate.Combine(propertyChangingEventHandler2, value);
				propertyChangingEventHandler = Interlocked.CompareExchange(ref _propertyChangingHandlers, value2, propertyChangingEventHandler2);
			}
			while ((object)propertyChangingEventHandler != propertyChangingEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			PropertyChangingEventHandler propertyChangingEventHandler = _propertyChangingHandlers;
			PropertyChangingEventHandler propertyChangingEventHandler2;
			do
			{
				propertyChangingEventHandler2 = propertyChangingEventHandler;
				PropertyChangingEventHandler value2 = (PropertyChangingEventHandler)Delegate.Remove(propertyChangingEventHandler2, value);
				propertyChangingEventHandler = Interlocked.CompareExchange(ref _propertyChangingHandlers, value2, propertyChangingEventHandler2);
			}
			while ((object)propertyChangingEventHandler != propertyChangingEventHandler2);
		}
	}

	public JObject()
	{
	}

	public JObject(JObject jObject)
		: base(jObject, null)
	{
	}

	internal JObject(JObject jObject, CoreItem3 coreItem3)
		: base(jObject, coreItem3)
	{
	}

	public JObject(params object[] args)
		: this((object)args)
	{
	}

	public JObject(object value)
	{
		RunAction5(value);
	}

	public override Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		Task task = topModel.ApplyCancellationTokenAsync9(cancellationToken);
		if (!task.IsValidTask())
		{
			return ApplyTaskAsync(task, 0, topModel, cancellationToken, jsonConverter3Array);
		}
		int num = 0;
		while (true)
		{
			if (num < _keysModel.Count)
			{
				task = _keysModel[num].ApplyTopModelAsync(topModel, cancellationToken, jsonConverter3Array);
				if (!task.IsValidTask())
				{
					break;
				}
				num++;
				continue;
			}
			return topModel.ApplyCancellationTokenAsync13(cancellationToken);
		}
		return ApplyTaskAsync(task, num + 1, topModel, cancellationToken, jsonConverter3Array);
	}

	public static Task<JObject> ResolveJObjectAsync(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveJObjectAsyncJsonTextReader(jsonTextReader, null, cancellationToken);
	}

	public static async Task<JObject> ResolveJObjectAsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JObject from JsonReader.");
		}
		await jsonTextReader.IsValidCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (jsonTextReader.GetJsonToken() != JsonToken.StartObject)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JObject from JsonReader. Current JsonReader item is not an object: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		JObject jObject = new JObject();
		jObject.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		await jObject.ApplyJsonTextReaderAsync(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return jObject;
	}

	[SpecialName]
	protected internal override IList<ParentModel> GetParentModel()
	{
		return _keysModel;
	}

	internal override bool IsValidParentModel(ParentModel parentModel)
	{
		if (!(parentModel is JObject jObject))
		{
			return false;
		}
		return _keysModel.IsValidKeysModel(jObject._keysModel);
	}

	internal override int CalculateValue(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return -1;
		}
		return _keysModel.CalculateValue(parentModel);
	}

	internal override bool Validate(int value, ParentModel parentModel, bool flag2, bool flag3)
	{
		if (parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.Comment)
		{
			return false;
		}
		return base.Validate(value, parentModel, flag2, flag3);
	}

	internal override void ApplyParentModel(ParentModel parentModel, ParentModel parentModel2)
	{
		ValidationUtils.ArgumentNotNull(parentModel, "o");
		if (parentModel.Type != BoosterX.UI.ObjectMode.Property)
		{
			throw new ArgumentException("Can not add {0} to {1}.".FormatTextString(CultureInfo.InvariantCulture, parentModel.GetType(), GetType()));
		}
		NameModel4 nameModel = (NameModel4)parentModel;
		if (parentModel2 != null)
		{
			NameModel4 nameModel2 = (NameModel4)parentModel2;
			if (nameModel.Name == nameModel2.Name)
			{
				return;
			}
		}
		if (_keysModel.TryGetValue(nameModel.Name, out parentModel2))
		{
			throw new ArgumentException("Can not add property {0} to {1}. Property with the same name already exists on object.".FormatTextString(CultureInfo.InvariantCulture, nameModel.Name, GetType()));
		}
	}

	internal override void AddEntry(object value, StringComparisonManager stringComparisonManager)
	{
		if (!(value is JObject jObject))
		{
			return;
		}
		foreach (KeyValuePair<string, ParentModel> item in jObject)
		{
			NameModel4 nameModel = ResolveNameModel4String(item.Key, stringComparisonManager?.GetStringComparison() ?? StringComparison.Ordinal);
			if (nameModel == null)
			{
				Add(item.Key, item.Value);
			}
			else if (item.Value != null)
			{
				if (nameModel.Value is HasValuesModel2 hasValuesModel && hasValuesModel.Type == item.Value.Type)
				{
					hasValuesModel.RunAction16(item.Value, stringComparisonManager);
				}
				else if (!IsValidParentModel4(item.Value) || (stringComparisonManager != null && stringComparisonManager.GetBoosterXOptionKind34() == (BoosterXOptionKind34)1))
				{
					nameModel.Value = item.Value;
				}
			}
		}
	}

	private static bool IsValidParentModel4(ParentModel parentModel)
	{
		if (parentModel.Type == BoosterX.UI.ObjectMode.Null)
		{
			return true;
		}
		if (parentModel is HasValuesModel hasValuesModel && hasValuesModel.Value == null)
		{
			return true;
		}
		return false;
	}

	internal void ApplyNameModel4(NameModel4 nameModel4)
	{
		RunAction(nameModel4.Name);
		if (_listChangedHandlers != null)
		{
			ApplyListChangedEventArgs(new ListChangedEventArgs(ListChangedType.ItemChanged, CalculateValue(nameModel4)));
		}
		if (_collectionChangedHandlers != null)
		{
			ApplyNotifyCollectionChangedEventArgs(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, nameModel4, nameModel4, CalculateValue(nameModel4)));
		}
	}

	internal void ApplyNameModel42(NameModel4 nameModel4)
	{
		RunAction2(nameModel4.Name);
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3)
	{
		return new JObject(this, coreItem3);
	}

	public IEnumerable<NameModel4> GetNameModel4()
	{
		return _keysModel.Cast<NameModel4>();
	}

	public NameModel4 ResolveNameModel4(string value)
	{
		return ResolveNameModel4String(value, StringComparison.Ordinal);
	}

	public NameModel4 ResolveNameModel4String(string value, StringComparison stringComparison)
	{
		if (value == null)
		{
			return null;
		}
		if (_keysModel.TryGetValue(value, out var parentModel))
		{
			return (NameModel4)parentModel;
		}
		if (stringComparison != StringComparison.Ordinal)
		{
			for (int i = 0; i < _keysModel.Count; i++)
			{
				NameModel4 nameModel = (NameModel4)_keysModel[i];
				if (string.Equals(nameModel.Name, value, stringComparison))
				{
					return nameModel;
				}
			}
		}
		return null;
	}

	public BoosterX.Core.ItemRecord<ParentModel> CreateItemRecord2()
	{
		return new BoosterX.Core.ItemRecord<ParentModel>(GetNameModel4().Select((NameModel4 nameModel410) => nameModel410.Value));
	}

	public static JObject Create(JsonTextReader jsonTextReader)
	{
		return CreateJsonTextReader(jsonTextReader, null);
	}

	public static JObject CreateJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !jsonTextReader.Validate())
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JObject from JsonReader.");
		}
		jsonTextReader.Validate4();
		if (jsonTextReader.GetJsonToken() != JsonToken.StartObject)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JObject from JsonReader. Current JsonReader item is not an object: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		JObject jObject = new JObject();
		jObject.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		jObject.ApplyJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		return jObject;
	}

	public new static JObject CreateString(string value)
	{
		return Create2(value, null);
	}

	public static JObject Create2(string value, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		JsonTextReader jsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			JObject result = CreateJsonTextReader(jsonTextReader, boosterXOptionKindManager);
			while (jsonTextReader.Validate())
			{
			}
			return result;
		}
		finally
		{
			((IDisposable)jsonTextReader).Dispose();
		}
	}

	public static JObject Create3(object value)
	{
		return Create4(value, JsonSerializer.GetInstance2());
	}

	public static JObject Create4(object value, JsonSerializer jsonSerializer)
	{
		ParentModel parentModel = ParentModel.Create(value, jsonSerializer);
		if (parentModel.Type != BoosterX.UI.ObjectMode.Object)
		{
			throw new ArgumentException("Object serialized to {0}. JObject instance expected.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		}
		return (JObject)parentModel;
	}

	public override void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array)
	{
		topModel.RunAction10();
		for (int i = 0; i < _keysModel.Count; i++)
		{
			_keysModel[i].ApplyTopModel(topModel, jsonConverter3Array);
		}
		topModel.RunAction11();
	}

	public new ParentModel ResolveParentModel(string value)
	{
		return ResolveParentModelString(value, StringComparison.Ordinal);
	}

	public ParentModel ResolveParentModelString(string value, StringComparison stringComparison)
	{
		if (value == null)
		{
			return null;
		}
		return ResolveNameModel4String(value, stringComparison)?.Value;
	}

	public bool TryGetValueString(string value, StringComparison stringComparison, out ParentModel parentModel)
	{
		parentModel = ResolveParentModelString(value, stringComparison);
		return parentModel != null;
	}

	public void Add(string value, ParentModel parentModel)
	{
		RunAction5(new NameModel4(value, parentModel));
	}

	void IDictionary<string, ParentModel>.Add(string value, ParentModel parentModel)
	{

		this.Add(value, parentModel);
	}

	public bool ContainsKey(string value)
	{
		ValidationUtils.ArgumentNotNull(value, "propertyName");
		return _keysModel.CreateBoolean(value);
	}

	bool IDictionary<string, ParentModel>.ContainsKey(string value)
	{

		return this.ContainsKey(value);
	}

	public bool Remove(string value)
	{
		NameModel4 nameModel = ResolveNameModel4String(value, StringComparison.Ordinal);
		if (nameModel == null)
		{
			return false;
		}
		nameModel.RunAction8();
		return true;
	}

	bool IDictionary<string, ParentModel>.Remove(string value)
	{

		return this.Remove(value);
	}

	public bool TryGetValue(string value, out ParentModel parentModel)
	{
		NameModel4 nameModel = ResolveNameModel4String(value, StringComparison.Ordinal);
		if (nameModel == null)
		{
			parentModel = null;
			return false;
		}
		parentModel = nameModel.Value;
		return true;
	}

	bool IDictionary<string, ParentModel>.TryGetValue(string value, out ParentModel parentModel)
	{

		return this.TryGetValue(value, out parentModel);
	}

	void ICollection<KeyValuePair<string, ParentModel>>.Add(KeyValuePair<string, ParentModel> keyValuePair)
	{
		RunAction5(new NameModel4(keyValuePair.Key, keyValuePair.Value));
	}

	void ICollection<KeyValuePair<string, ParentModel>>.Clear()
	{
		RunAction14();
	}

	bool ICollection<KeyValuePair<string, ParentModel>>.Contains(KeyValuePair<string, ParentModel> keyValuePair)
	{
		NameModel4 nameModel = ResolveNameModel4String(keyValuePair.Key, StringComparison.Ordinal);
		if (nameModel == null)
		{
			return false;
		}
		return nameModel.Value == keyValuePair.Value;
	}

	void ICollection<KeyValuePair<string, ParentModel>>.CopyTo(KeyValuePair<string, ParentModel>[] keyValuePairArray, int count)
	{
		if (keyValuePairArray == null)
		{
			throw new ArgumentNullException("array");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", "arrayIndex is less than 0.");
		}
		if (count >= keyValuePairArray.Length && count != 0)
		{
			throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
		}
		if (base.Count > keyValuePairArray.Length - count)
		{
			throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
		}
		int num = 0;
		foreach (NameModel4 item in _keysModel)
		{
			keyValuePairArray[count + num] = new KeyValuePair<string, ParentModel>(item.Name, item.Value);
			num++;
		}
	}

	bool ICollection<KeyValuePair<string, ParentModel>>.Remove(KeyValuePair<string, ParentModel> keyValuePair)
	{
		if (!((ICollection<KeyValuePair<string, ParentModel>>)this).Contains(keyValuePair))
		{
			return false;
		}
		((IDictionary<string, ParentModel>)this).Remove(keyValuePair.Key);
		return true;
	}

	internal override int CalculateValue4()
	{
		return CalculateValue5();
	}

	public IEnumerator<KeyValuePair<string, ParentModel>> GetEnumerator()
	{
		foreach (NameModel4 item in _keysModel)
		{
			yield return new KeyValuePair<string, ParentModel>(item.Name, item.Value);
		}
	}

	IEnumerator<KeyValuePair<string, ParentModel>> IEnumerable<KeyValuePair<string, ParentModel>>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	protected virtual void RunAction(string value)
	{
		_propertyChangedHandlers?.Invoke(this, new PropertyChangedEventArgs(value));
	}

	protected virtual void RunAction2(string value)
	{
		_propertyChangingHandlers?.Invoke(this, new PropertyChangingEventArgs(value));
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return ((ICustomTypeDescriptor)this).GetProperties((Attribute[])null);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributeArray)
	{
		PropertyDescriptor[] array = new PropertyDescriptor[base.Count];
		int num = 0;
		using (IEnumerator<KeyValuePair<string, ParentModel>> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				array[num] = new ComponentTypeModel(enumerator.Current.Key);
				num++;
			}
		}
		return new PropertyDescriptorCollection(array);
	}

	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return AttributeCollection.Empty;
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return null;
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return null;
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return new TypeConverter();
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return null;
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return null;
	}

	object ICustomTypeDescriptor.GetEditor(Type type)
	{
		return null;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributeArray)
	{
		return EventDescriptorCollection.Empty;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return EventDescriptorCollection.Empty;
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor propertyDescriptor)
	{
		if (propertyDescriptor is ComponentTypeModel)
		{
			return this;
		}
		return null;
	}

	protected override DynamicMetaObject CreateDynamicMetaObject(Expression expression)
	{
		return new BoosterX.Internal.Json.DynamicProxyMetaObject<JObject>(expression, this, new SubEntry());
	}

	private async Task ApplyTaskAsync(Task task, int count, TopModel topModel, CancellationToken cancellationToken, JsonConverter3[] jsonConverter3Array)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		while (count < _keysModel.Count)
		{
			await _keysModel[count].ApplyTopModelAsync(topModel, cancellationToken, jsonConverter3Array).ConfigureAwait(continueOnCapturedContext: false);
			count++;
		}
		await topModel.ApplyCancellationTokenAsync13(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}
}
