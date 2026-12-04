using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal abstract class HasValuesModel2 : ParentModel, IEnumerable<ParentModel>, IEnumerable, IList, IList<ParentModel>, ICollection<ParentModel>, ICollection, ITypedList, IBindingList, INotifyCollectionChanged
{
	internal ListChangedEventHandler _listChangedHandlers;

	internal AddingNewEventHandler _addingNewEventHandler;

	internal NotifyCollectionChangedEventHandler _collectionChangedHandlers;

	private object _state;

	private bool _isEnabled;

	public override bool HasValues => GetParentModel().Count > 0;

	public override ParentModel First
	{
		get
		{
			IList<ParentModel> parentModel = GetParentModel();
			if (parentModel.Count <= 0)
			{
				return null;
			}
			return parentModel[0];
		}
	}

	public override ParentModel Last
	{
		get
		{
			IList<ParentModel> parentModel = GetParentModel();
			int count = parentModel.Count;
			if (count <= 0)
			{
				return null;
			}
			return parentModel[count - 1];
		}
	}

	object IList.this[int index]
	{
		get
		{
			return CreateParentModel2(index);
		}
		set
		{
			RunAction3(index, CreateParentModel9(value));
		}
	}

	public int Count => GetParentModel().Count;

	PropertyDescriptor IBindingList.SortProperty => null;

	ParentModel IList<ParentModel>.this[int index]
	{
		get
		{
			return CreateParentModel2(index);
		}
		set
		{
			RunAction3(index, value);
		}
	}

	bool ICollection<ParentModel>.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot
	{
		get
		{
			if (_state == null)
			{
				Interlocked.CompareExchange(ref _state, new object(), null);
			}
			return _state;
		}
	}

	bool IBindingList.AllowEdit => true;

	bool IBindingList.AllowNew => true;

	bool IBindingList.AllowRemove => true;

	bool IBindingList.IsSorted => false;

	ListSortDirection IBindingList.SortDirection => ListSortDirection.Ascending;

	bool IBindingList.SupportsChangeNotification => true;

	bool IBindingList.SupportsSearching => false;

	bool IBindingList.SupportsSorting => false;

	public event ListChangedEventHandler ListChanged
	{
		add
		{
			_listChangedHandlers = (ListChangedEventHandler)Delegate.Combine(_listChangedHandlers, value);
		}
		remove
		{
			_listChangedHandlers = (ListChangedEventHandler)Delegate.Remove(_listChangedHandlers, value);
		}
	}

	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		add
		{
			_collectionChangedHandlers = (NotifyCollectionChangedEventHandler)Delegate.Combine(_collectionChangedHandlers, value);
		}
		remove
		{
			_collectionChangedHandlers = (NotifyCollectionChangedEventHandler)Delegate.Remove(_collectionChangedHandlers, value);
		}
	}

	internal HasValuesModel2()
	{
	}

	internal HasValuesModel2(HasValuesModel2 hasValuesModel2, CoreItem3 coreItem3)
		: this()
	{
		ValidationUtils.ArgumentNotNull(hasValuesModel2, "other");
		bool num = coreItem3?.GetFlag() ?? true;
		bool flag = num;
		if (num)
		{
			ApplyParentModel4(this, hasValuesModel2);
		}
		int num2 = 0;
		foreach (ParentModel item in (IEnumerable<ParentModel>)hasValuesModel2)
		{
			ValidateInt32(num2, item, flag2: false, flag);
			num2++;
		}
	}

	internal async Task ApplyJsonTextReaderAsync(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		int num = jsonTextReader.CalculateValue();
		if (!(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading {0} from JsonReader.".FormatText(CultureInfo.InvariantCulture, GetType().Name));
		}
		await ApplyJsonTextReaderAsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (jsonTextReader.CalculateValue() > num)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Unexpected end of content while loading {0}.".FormatText(CultureInfo.InvariantCulture, GetType().Name));
		}
	}

	private async Task ApplyJsonTextReaderAsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		IPathModel pathModel = jsonTextReader as IPathModel;
		HasValuesModel2 hasValuesModel = this;
		do
		{
			if (hasValuesModel is NameModel4 nameModel && nameModel.Value != null)
			{
				if (hasValuesModel == this)
				{
					break;
				}
				hasValuesModel = hasValuesModel.Parent;
			}
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.StartObject:
			{
				JObject jObject = new JObject();
				jObject.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(jObject);
				hasValuesModel = jObject;
				break;
			}
			case JsonToken.StartArray:
			{
				JArray jArray = new JArray();
				jArray.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(jArray);
				hasValuesModel = jArray;
				break;
			}
			case JsonToken.StartConstructor:
			{
				NameModel24 nameModel2 = new NameModel24(jsonTextReader.Value.ToString());
				nameModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(nameModel2);
				hasValuesModel = nameModel2;
				break;
			}
			case JsonToken.PropertyName:
			{
				NameModel4 nameModel3 = ResolveNameModel4(jsonTextReader, boosterXOptionKindManager, pathModel, hasValuesModel);
				if (nameModel3 != null)
				{
					hasValuesModel = nameModel3;
				}
				else
				{
					await jsonTextReader.ApplyCancellationTokenAsync(default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
				}
				break;
			}
			case JsonToken.Comment:
				if (boosterXOptionKindManager != null && boosterXOptionKindManager.GetBoosterXOptionKind20() == (BoosterXOptionKind20)1)
				{
					HasValuesModel hasValuesModel2 = HasValuesModel.Create9(jsonTextReader.Value.ToString());
					hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
					hasValuesModel.RunAction5(hasValuesModel2);
				}
				break;
			case JsonToken.Null:
			{
				HasValuesModel hasValuesModel2 = HasValuesModel.GetInstance();
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.Undefined:
			{
				HasValuesModel hasValuesModel2 = HasValuesModel.GetInstance2();
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.EndObject:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.EndArray:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.EndConstructor:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Date:
			case JsonToken.Bytes:
			{
				HasValuesModel hasValuesModel2 = new HasValuesModel(jsonTextReader.Value);
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.None:
				break;
			default:
				throw new InvalidOperationException("The JsonReader should not be on a token of type {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
			}
		}
		while (await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
	}

	public void Subscribe(AddingNewEventHandler addingNewEventHandler)
	{
		_addingNewEventHandler = (AddingNewEventHandler)Delegate.Combine(_addingNewEventHandler, addingNewEventHandler);
	}

	public void Unsubscribe(AddingNewEventHandler addingNewEventHandler)
	{
		_addingNewEventHandler = (AddingNewEventHandler)Delegate.Remove(_addingNewEventHandler, addingNewEventHandler);
	}

	protected internal abstract IList<ParentModel> GetParentModel();

	internal void RunAction11()
	{
		if (_isEnabled)
		{
			throw new InvalidOperationException("Cannot change {0} during a collection change event.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
	}

	internal virtual IList<ParentModel> GetParentModel2()
	{
		return new List<ParentModel>();
	}

	protected virtual void ApplyAddingNewEventArgs(AddingNewEventArgs e)
	{
		_addingNewEventHandler?.Invoke(this, e);
	}

	protected internal virtual void ApplyListChangedEventArgs(ListChangedEventArgs e)
	{
		ListChangedEventHandler listChangedHandlers = _listChangedHandlers;
		if (listChangedHandlers != null)
		{
			_isEnabled = true;
			try
			{
				listChangedHandlers(this, e);
			}
			finally
			{
				_isEnabled = false;
			}
		}
	}

	protected internal virtual void ApplyNotifyCollectionChangedEventArgs(NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedEventHandler collectionChangedHandlers = _collectionChangedHandlers;
		if (collectionChangedHandlers != null)
		{
			_isEnabled = true;
			try
			{
				collectionChangedHandlers(this, e);
			}
			finally
			{
				_isEnabled = false;
			}
		}
	}

	internal bool IsValidHasValuesModel2(HasValuesModel2 hasValuesModel2)
	{
		if (hasValuesModel2 == this)
		{
			return true;
		}
		IList<ParentModel> parentModel = GetParentModel();
		IList<ParentModel> parentModel2 = hasValuesModel2.GetParentModel();
		if (parentModel.Count != parentModel2.Count)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < parentModel.Count)
			{
				if (!parentModel[num].IsValidParentModel(parentModel2[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public override BoosterX.Core.ItemRecord<ParentModel> CreateItemRecord()
	{
		return new BoosterX.Core.ItemRecord<ParentModel>(GetParentModel());
	}

	public override IEnumerable<T> Compute2<T>()
	{
		return GetParentModel().Compute4<ParentModel, T>();
	}

	public IEnumerable<ParentModel> GetParentModel6()
	{
		return CreateParentModel7(enabled: false);
	}

	public IEnumerable<ParentModel> GetParentModel7()
	{
		return CreateParentModel7(enabled: true);
	}

	internal IEnumerable<ParentModel> CreateParentModel7(bool enabled)
	{
		if (enabled)
		{
			yield return this;
		}
		foreach (ParentModel item in GetParentModel())
		{
			yield return item;
			if (!(item is HasValuesModel2 hasValuesModel))
			{
				continue;
			}
			foreach (ParentModel item2 in hasValuesModel.GetParentModel6())
			{
				yield return item2;
			}
		}
	}

	internal bool Validate3(object value)
	{
		if (value is IEnumerable && !(value is string) && !(value is ParentModel))
		{
			return !(value is byte[]);
		}
		return false;
	}

	internal ParentModel ResolveParentModel3(ParentModel parentModel, bool flag, bool flag2)
	{
		if (parentModel == null)
		{
			return HasValuesModel.GetInstance();
		}
		if (flag)
		{
			return parentModel;
		}
		if (parentModel.Parent != null || parentModel == this || (parentModel.HasValues && base.Root == parentModel))
		{
			CoreItem3 coreItem = (flag2 ? null : CoreItem3._coreItem3);
			parentModel = parentModel.CreateParentModel(coreItem);
		}
		return parentModel;
	}

	internal abstract int CalculateValue(ParentModel parentModel);

	internal virtual bool Validate(int value, ParentModel parentModel, bool flag2, bool flag3)
	{
		IList<ParentModel> parentModel2 = GetParentModel();
		if (value > parentModel2.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Index must be within the bounds of the List.");
		}
		RunAction11();
		parentModel = ResolveParentModel3(parentModel, flag2, flag3);
		ParentModel parentModel3 = ((value == 0) ? null : parentModel2[value - 1]);
		ParentModel parentModel4 = ((value == parentModel2.Count) ? null : parentModel2[value]);
		ApplyParentModel(parentModel, null);
		parentModel.Parent = this;
		parentModel.Previous = parentModel3;
		if (parentModel3 != null)
		{
			parentModel3.Next = parentModel;
		}
		parentModel.Next = parentModel4;
		if (parentModel4 != null)
		{
			parentModel4.Previous = parentModel;
		}
		parentModel2.Insert(value, parentModel);
		if (_listChangedHandlers != null)
		{
			ApplyListChangedEventArgs(new ListChangedEventArgs(ListChangedType.ItemAdded, value));
		}
		if (_collectionChangedHandlers != null)
		{
			ApplyNotifyCollectionChangedEventArgs(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, parentModel, value));
		}
		return true;
	}

	internal virtual void RunAction4(int value)
	{
		IList<ParentModel> parentModel = GetParentModel();
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("value", "Index is less than 0.");
		}
		if (value >= parentModel.Count)
		{
			throw new ArgumentOutOfRangeException("value", "Index is equal to or greater than Count.");
		}
		RunAction11();
		ParentModel parentModel2 = parentModel[value];
		ParentModel parentModel3 = ((value == 0) ? null : parentModel[value - 1]);
		ParentModel parentModel4 = ((value == parentModel.Count - 1) ? null : parentModel[value + 1]);
		if (parentModel3 != null)
		{
			parentModel3.Next = parentModel4;
		}
		if (parentModel4 != null)
		{
			parentModel4.Previous = parentModel3;
		}
		parentModel2.Parent = null;
		parentModel2.Previous = null;
		parentModel2.Next = null;
		parentModel.RemoveAt(value);
		if (_listChangedHandlers != null)
		{
			ApplyListChangedEventArgs(new ListChangedEventArgs(ListChangedType.ItemDeleted, value));
		}
		if (_collectionChangedHandlers != null)
		{
			ApplyNotifyCollectionChangedEventArgs(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, parentModel2, value));
		}
	}

	internal virtual bool IsValidParentModel2(ParentModel parentModel)
	{
		if (parentModel != null)
		{
			int num = CalculateValue(parentModel);
			if (num >= 0)
			{
				RunAction4(num);
				return true;
			}
		}
		return false;
	}

	internal virtual ParentModel CreateParentModel2(int value)
	{
		return GetParentModel()[value];
	}

	internal virtual void RunAction3(int value, ParentModel parentModel)
	{
		IList<ParentModel> parentModel2 = GetParentModel();
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Index is less than 0.");
		}
		if (value >= parentModel2.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Index is equal to or greater than Count.");
		}
		ParentModel parentModel3 = parentModel2[value];
		if (!Matches(parentModel3, parentModel))
		{
			RunAction11();
			parentModel = ResolveParentModel3(parentModel, flag: false, flag2: true);
			ApplyParentModel(parentModel, parentModel3);
			ParentModel parentModel4 = ((value == 0) ? null : parentModel2[value - 1]);
			ParentModel parentModel5 = ((value == parentModel2.Count - 1) ? null : parentModel2[value + 1]);
			parentModel.Parent = this;
			parentModel.Previous = parentModel4;
			if (parentModel4 != null)
			{
				parentModel4.Next = parentModel;
			}
			parentModel.Next = parentModel5;
			if (parentModel5 != null)
			{
				parentModel5.Previous = parentModel;
			}
			parentModel2[value] = parentModel;
			parentModel3.Parent = null;
			parentModel3.Previous = null;
			parentModel3.Next = null;
			if (_listChangedHandlers != null)
			{
				ApplyListChangedEventArgs(new ListChangedEventArgs(ListChangedType.ItemChanged, value));
			}
			if (_collectionChangedHandlers != null)
			{
				ApplyNotifyCollectionChangedEventArgs(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, parentModel, parentModel3, value));
			}
		}
	}

	internal virtual void ResetState()
	{
		RunAction11();
		IList<ParentModel> parentModel = GetParentModel();
		foreach (ParentModel item in parentModel)
		{
			item.Parent = null;
			item.Previous = null;
			item.Next = null;
		}
		parentModel.Clear();
		if (_listChangedHandlers != null)
		{
			ApplyListChangedEventArgs(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}
		if (_collectionChangedHandlers != null)
		{
			ApplyNotifyCollectionChangedEventArgs(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	internal virtual void ApplyParentModel2(ParentModel parentModel, ParentModel parentModel2)
	{
		if (parentModel != null && parentModel.Parent == this)
		{
			int value = CalculateValue(parentModel);
			RunAction3(value, parentModel2);
		}
	}

	internal virtual bool IsValidParentModel3(ParentModel parentModel)
	{
		return CalculateValue(parentModel) != -1;
	}

	internal virtual void CleanupResources(Array array, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", "arrayIndex is less than 0.");
		}
		if (count >= array.Length && count != 0)
		{
			throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
		}
		if (Count > array.Length - count)
		{
			throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
		}
		int num = 0;
		foreach (ParentModel item in GetParentModel())
		{
			array.SetValue(item, count + num);
			num++;
		}
	}

	internal static bool Matches(ParentModel parentModel, ParentModel parentModel2)
	{
		if (parentModel is HasValuesModel hasValuesModel)
		{
			if (parentModel2 == null)
			{
				return hasValuesModel.Type == BoosterX.UI.ObjectMode.Null;
			}
			return hasValuesModel.Equals(parentModel2);
		}
		return false;
	}

	internal virtual void ApplyParentModel(ParentModel parentModel, ParentModel parentModel2)
	{
		ValidationUtils.ArgumentNotNull(parentModel, "o");
		if (parentModel.Type == BoosterX.UI.ObjectMode.Property)
		{
			throw new ArgumentException("Can not add {0} to {1}.".FormatTextString(CultureInfo.InvariantCulture, parentModel.GetType(), GetType()));
		}
	}

	public virtual void RunAction5(object value)
	{
		ValidateInt32(GetParentModel().Count, value, flag2: false, flag3: true);
	}

	internal bool Validate4(object value)
	{
		return ValidateInt32(GetParentModel().Count, value, flag2: false, flag3: true);
	}

	internal void ApplyParentModel5(ParentModel parentModel)
	{
		ValidateInt32(GetParentModel().Count, parentModel, flag2: true, flag3: true);
	}

	public void RunAction12(object value)
	{
		ValidateInt32(0, value, flag2: false, flag3: true);
	}

	internal bool ValidateInt32(int value, object target, bool flag2, bool flag3)
	{
		if (Validate3(target))
		{
			IEnumerable obj = (IEnumerable)target;
			int num = value;
			foreach (object item in obj)
			{
				ValidateInt32(num, item, flag2, flag3);
				num++;
			}
			return true;
		}
		ParentModel parentModel = CreateParentModel8(target);
		return Validate(value, parentModel, flag2, flag3);
	}

	internal static ParentModel CreateParentModel8(object value)
	{
		if (value is ParentModel result)
		{
			return result;
		}
		return new HasValuesModel(value);
	}

	public TopModel CreateTopModel()
	{
		return new HasValuesModelTopModel(this);
	}

	public void RunAction13(object value)
	{
		ResetState();
		RunAction5(value);
	}

	public void RunAction14()
	{
		ResetState();
	}

	internal abstract void AddEntry(object value, StringComparisonManager stringComparisonManager);

	public void RunAction15(object value)
	{
		if (value != null)
		{
			RunAction17(value);
			AddEntry(value, null);
		}
	}

	public void RunAction16(object value, StringComparisonManager stringComparisonManager)
	{
		if (value != null)
		{
			RunAction17(value);
			AddEntry(value, stringComparisonManager);
		}
	}

	private void RunAction17(object value)
	{
		if (value.GetType().IsSubclassOf(typeof(ParentModel)) || Validate3(value))
		{
			return;
		}
		throw new ArgumentException("Could not determine JSON object type for type {0}.".FormatText(CultureInfo.InvariantCulture, value.GetType()), "value");
	}

	internal void ApplyJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		int num = jsonTextReader.CalculateValue();
		if (!jsonTextReader.Validate())
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading {0} from JsonReader.".FormatText(CultureInfo.InvariantCulture, GetType().Name));
		}
		ApplyJsonTextReader2(jsonTextReader, boosterXOptionKindManager);
		if (jsonTextReader.CalculateValue() > num)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Unexpected end of content while loading {0}.".FormatText(CultureInfo.InvariantCulture, GetType().Name));
		}
	}

	internal void ApplyJsonTextReader2(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "r");
		IPathModel pathModel = jsonTextReader as IPathModel;
		HasValuesModel2 hasValuesModel = this;
		do
		{
			if (hasValuesModel is NameModel4 nameModel && nameModel.Value != null)
			{
				if (hasValuesModel == this)
				{
					break;
				}
				hasValuesModel = hasValuesModel.Parent;
			}
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.StartObject:
			{
				JObject jObject = new JObject();
				jObject.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(jObject);
				hasValuesModel = jObject;
				break;
			}
			case JsonToken.StartArray:
			{
				JArray jArray = new JArray();
				jArray.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(jArray);
				hasValuesModel = jArray;
				break;
			}
			case JsonToken.StartConstructor:
			{
				NameModel24 nameModel2 = new NameModel24(jsonTextReader.Value.ToString());
				nameModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(nameModel2);
				hasValuesModel = nameModel2;
				break;
			}
			case JsonToken.PropertyName:
			{
				NameModel4 nameModel3 = ResolveNameModel4(jsonTextReader, boosterXOptionKindManager, pathModel, hasValuesModel);
				if (nameModel3 != null)
				{
					hasValuesModel = nameModel3;
				}
				else
				{
					jsonTextReader.RunAction5();
				}
				break;
			}
			case JsonToken.Comment:
				if (boosterXOptionKindManager != null && boosterXOptionKindManager.GetBoosterXOptionKind20() == (BoosterXOptionKind20)1)
				{
					HasValuesModel hasValuesModel2 = HasValuesModel.Create9(jsonTextReader.Value.ToString());
					hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
					hasValuesModel.RunAction5(hasValuesModel2);
				}
				break;
			case JsonToken.Null:
			{
				HasValuesModel hasValuesModel2 = HasValuesModel.GetInstance();
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.Undefined:
			{
				HasValuesModel hasValuesModel2 = HasValuesModel.GetInstance2();
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.EndObject:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.EndArray:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.EndConstructor:
				if (hasValuesModel == this)
				{
					return;
				}
				hasValuesModel = hasValuesModel.Parent;
				break;
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Boolean:
			case JsonToken.Date:
			case JsonToken.Bytes:
			{
				HasValuesModel hasValuesModel2 = new HasValuesModel(jsonTextReader.Value);
				hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
				hasValuesModel.RunAction5(hasValuesModel2);
				break;
			}
			case JsonToken.None:
				break;
			default:
				throw new InvalidOperationException("The JsonReader should not be on a token of type {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
			}
		}
		while (jsonTextReader.Validate());
	}

	private static NameModel4 ResolveNameModel4(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, IPathModel pathModel, HasValuesModel2 hasValuesModel2)
	{
		BoosterXOptionKind6 boosterXOptionKind = boosterXOptionKindManager?.GetBoosterXOptionKind6() ?? ((BoosterXOptionKind6)0);
		JObject obj = (JObject)hasValuesModel2;
		string text = jsonTextReader.Value.ToString();
		NameModel4 nameModel = obj.ResolveNameModel4String(text, StringComparison.Ordinal);
		if (nameModel != null)
		{
			switch (boosterXOptionKind)
			{
			case (BoosterXOptionKind6)1:
				return null;
			case (BoosterXOptionKind6)2:
				throw PathModel8.CreateJsonTextReader(jsonTextReader, "Property with the name '{0}' already exists in the current JSON object.".FormatText(CultureInfo.InvariantCulture, text));
			}
		}
		NameModel4 nameModel2 = new NameModel4(text);
		nameModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
		if (nameModel == null)
		{
			hasValuesModel2.RunAction5(nameModel2);
		}
		else
		{
			nameModel.ApplyParentModel3(nameModel2);
		}
		return nameModel2;
	}

	internal int CalculateValue5()
	{
		int num = 0;
		foreach (ParentModel item in GetParentModel())
		{
			num ^= item.CalculateValue4();
		}
		return num;
	}

	string ITypedList.GetListName(PropertyDescriptor[] propertyDescriptorArray)
	{
		return string.Empty;
	}

	PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] propertyDescriptorArray)
	{
		ICustomTypeDescriptor obj = First as ICustomTypeDescriptor;
		PropertyDescriptorCollection propertyDescriptorCollection;
		if (obj != null)
		{
			propertyDescriptorCollection = obj.GetProperties();
			if (propertyDescriptorCollection != null)
			{
				goto IL_0025;
			}
		}
		propertyDescriptorCollection = new PropertyDescriptorCollection(CollectionHelper.GetValue<PropertyDescriptor>());
		goto IL_0025;
		IL_0025:
		return propertyDescriptorCollection;
	}

	int IList<ParentModel>.IndexOf(ParentModel parentModel)
	{
		return CalculateValue(parentModel);
	}

	void IList<ParentModel>.Insert(int value, ParentModel parentModel)
	{
		Validate(value, parentModel, flag2: false, flag3: true);
	}

	void IList<ParentModel>.RemoveAt(int value)
	{
		RunAction4(value);
	}

	void ICollection<ParentModel>.Add(ParentModel parentModel)
	{
		RunAction5(parentModel);
	}

	void ICollection<ParentModel>.Clear()
	{
		ResetState();
	}

	bool ICollection<ParentModel>.Contains(ParentModel parentModel)
	{
		return IsValidParentModel3(parentModel);
	}

	void ICollection<ParentModel>.CopyTo(ParentModel[] parentModelArray, int count)
	{
		CleanupResources(parentModelArray, count);
	}

	bool ICollection<ParentModel>.Remove(ParentModel parentModel)
	{
		return IsValidParentModel2(parentModel);
	}

	private ParentModel CreateParentModel9(object value)
	{
		if (value == null)
		{
			return null;
		}
		if (!(value is ParentModel result))
		{
			throw new ArgumentException("Argument is not a JToken.");
		}
		return result;
	}

	int IList.Add(object value)
	{
		RunAction5(CreateParentModel9(value));
		return Count - 1;
	}

	void IList.Clear()
	{
		ResetState();
	}

	bool IList.Contains(object value)
	{
		return IsValidParentModel3(CreateParentModel9(value));
	}

	int IList.IndexOf(object value)
	{
		return CalculateValue(CreateParentModel9(value));
	}

	void IList.Insert(int value, object target)
	{
		Validate(value, CreateParentModel9(target), flag2: false, flag3: false);
	}

	void IList.Remove(object value)
	{
		IsValidParentModel2(CreateParentModel9(value));
	}

	void IList.RemoveAt(int value)
	{
		RunAction4(value);
	}

	void ICollection.CopyTo(Array array, int count)
	{
		CleanupResources(array, count);
	}

	void IBindingList.AddIndex(PropertyDescriptor propertyDescriptor)
	{
	}

	object IBindingList.AddNew()
	{
		AddingNewEventArgs addingNewEventArgs = new AddingNewEventArgs();
		ApplyAddingNewEventArgs(addingNewEventArgs);
		if (addingNewEventArgs.NewObject == null)
		{
			throw new BoosterXException3("Could not determine new value to add to '{0}'.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
		if (!(addingNewEventArgs.NewObject is ParentModel parentModel))
		{
			throw new BoosterXException3("New item to be added to collection must be compatible with {0}.".FormatText(CultureInfo.InvariantCulture, typeof(ParentModel)));
		}
		RunAction5(parentModel);
		return parentModel;
	}

	void IBindingList.ApplySort(PropertyDescriptor propertyDescriptor, ListSortDirection listSortDirection)
	{
		throw new NotSupportedException();
	}

	int IBindingList.Find(PropertyDescriptor propertyDescriptor, object target)
	{
		throw new NotSupportedException();
	}

	void IBindingList.RemoveIndex(PropertyDescriptor propertyDescriptor)
	{
	}

	void IBindingList.RemoveSort()
	{
		throw new NotSupportedException();
	}

	internal static void AddEntryHasValuesModel2(HasValuesModel2 hasValuesModel2, IEnumerable enumerable, StringComparisonManager stringComparisonManager)
	{
		if (stringComparisonManager != null)
		{
			switch (stringComparisonManager.GetBoosterXOptionKind32())
			{
			default:
				throw new ArgumentOutOfRangeException("settings", "Unexpected merge array handling when merging JSON.");
			case (BoosterXOptionKind32)1:
			{
				HashSet<ParentModel> hashSet = new HashSet<ParentModel>(hasValuesModel2, ParentModel.CreateParentModelHandler8());
				{
					foreach (object item in enumerable)
					{
						ParentModel parentModel2 = CreateParentModel8(item);
						if (hashSet.Add(parentModel2))
						{
							hasValuesModel2.RunAction5(parentModel2);
						}
					}
					return;
				}
			}
			case (BoosterXOptionKind32)2:
				if (hasValuesModel2 == enumerable)
				{
					return;
				}
				hasValuesModel2.ResetState();
				{
					foreach (object item2 in enumerable)
					{
						hasValuesModel2.RunAction5(CreateParentModel8(item2));
					}
					return;
				}
			case (BoosterXOptionKind32)3:
			{
				int num = 0;
				{
					foreach (object item3 in enumerable)
					{
						if (num < hasValuesModel2.Count)
						{
							if (hasValuesModel2[num] is HasValuesModel2 hasValuesModel3)
							{
								hasValuesModel3.RunAction16(item3, stringComparisonManager);
							}
							else if (item3 != null)
							{
								ParentModel parentModel = CreateParentModel8(item3);
								if (parentModel.Type != BoosterX.UI.ObjectMode.Null)
								{
									hasValuesModel2[num] = parentModel;
								}
							}
						}
						else
						{
							hasValuesModel2.RunAction5(CreateParentModel8(item3));
						}
						num++;
					}
					return;
				}
			}
			case (BoosterXOptionKind32)0:
				break;
			}
		}
		foreach (object item4 in enumerable)
		{
			hasValuesModel2.RunAction5(CreateParentModel8(item4));
		}
	}
}
