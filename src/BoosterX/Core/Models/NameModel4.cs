using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class NameModel4 : HasValuesModel2
{
	internal sealed class CountItem : IEnumerable<ParentModel>, IEnumerable, IList<ParentModel>, ICollection<ParentModel>
	{
		internal ParentModel _count;

		public int Count => (_count != null) ? 1 : 0;

		public bool IsReadOnly => false;

		public ParentModel this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				return _count;
			}
			set
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				_count = value;
			}
		}

		public IEnumerator<ParentModel> GetEnumerator()
		{
			if (_count != null)
			{
				yield return _count;
			}
		}

		IEnumerator<ParentModel> IEnumerable<ParentModel>.GetEnumerator()
		{

			return this.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(ParentModel parentModel)
		{
			_count = parentModel;
		}

		void ICollection<ParentModel>.Add(ParentModel parentModel)
		{

			this.Add(parentModel);
		}

		public void Clear()
		{
			_count = null;
		}

		void ICollection<ParentModel>.Clear()
		{

			this.Clear();
		}

		public bool Contains(ParentModel parentModel)
		{
			return _count == parentModel;
		}

		bool ICollection<ParentModel>.Contains(ParentModel parentModel)
		{

			return this.Contains(parentModel);
		}

		public void CopyTo(ParentModel[] parentModelArray, int count)
		{
			if (_count != null)
			{
				parentModelArray[count] = _count;
			}
		}

		void ICollection<ParentModel>.CopyTo(ParentModel[] parentModelArray, int count)
		{

			this.CopyTo(parentModelArray, count);
		}

		public bool Remove(ParentModel parentModel)
		{
			if (_count == parentModel)
			{
				_count = null;
				return true;
			}
			return false;
		}

		bool ICollection<ParentModel>.Remove(ParentModel parentModel)
		{

			return this.Remove(parentModel);
		}

		public int IndexOf(ParentModel parentModel)
		{
			if (_count != parentModel)
			{
				return -1;
			}
			return 0;
		}

		int IList<ParentModel>.IndexOf(ParentModel parentModel)
		{

			return this.IndexOf(parentModel);
		}

		public void Insert(int value, ParentModel parentModel)
		{
			if (value == 0)
			{
				_count = parentModel;
			}
		}

		void IList<ParentModel>.Insert(int value, ParentModel parentModel)
		{

			this.Insert(value, parentModel);
		}

		public void RemoveAt(int value)
		{
			if (value == 0)
			{
				_count = null;
			}
		}

		void IList<ParentModel>.RemoveAt(int value)
		{

			this.RemoveAt(value);
		}
	}

	private readonly CountItem __value = new CountItem();

	private readonly string _name;

	public string Name
	{
		[DebuggerStepThrough]
		get
		{
			return _name;
		}
	}

	public ParentModel Value
	{
		[DebuggerStepThrough]
		get
		{
			return __value._count;
		}
		set
		{
			RunAction11();
			ParentModel parentModel = value ?? HasValuesModel.GetInstance();
			if (__value._count == null)
			{
				Validate(0, parentModel, flag2: false, flag3: true);
			}
			else
			{
				RunAction3(0, parentModel);
			}
		}
	}

	public override BoosterX.UI.ObjectMode Type
	{
		[DebuggerStepThrough]
		get
		{
			return BoosterX.UI.ObjectMode.Property;
		}
	}

	public NameModel4(NameModel4 nameModel4)
		: base(nameModel4, null)
	{
		_name = nameModel4.Name;
	}

	internal NameModel4(NameModel4 nameModel4, CoreItem3 coreItem3)
		: base(nameModel4, coreItem3)
	{
		_name = nameModel4.Name;
	}

	internal NameModel4(string value)
	{
		ValidationUtils.ArgumentNotNull(value, "name");
		_name = value;
	}

	public NameModel4(string value, params object[] args)
		: this(value, (object)args)
	{
	}

	public NameModel4(string value, object target)
	{
		ValidationUtils.ArgumentNotNull(value, "name");
		_name = value;
		Value = (Validate3(target) ? new JArray(target) : HasValuesModel2.CreateParentModel8(target));
	}

	public override Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		Task task = topModel.UpdateAsync2(_name, cancellationToken);
		if (task.IsValidTask())
		{
			return ApplyTopModelAsyncTopModel(topModel, cancellationToken, jsonConverter3Array);
		}
		return ApplyTaskAsync(task, topModel, cancellationToken, jsonConverter3Array);
	}

	private async Task ApplyTaskAsync(Task task, TopModel topModel, CancellationToken cancellationToken, JsonConverter3[] jsonConverter3Array)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await ApplyTopModelAsyncTopModel(topModel, cancellationToken, jsonConverter3Array).ConfigureAwait(continueOnCapturedContext: false);
	}

	private Task ApplyTopModelAsyncTopModel(TopModel topModel, CancellationToken cancellationToken, JsonConverter3[] jsonConverter3Array)
	{
		ParentModel value = Value;
		if (value == null)
		{
			return topModel.ApplyCancellationTokenAsync7(cancellationToken);
		}
		return value.ApplyTopModelAsync(topModel, cancellationToken, jsonConverter3Array);
	}

	public static Task<NameModel4> ResolveNameModel4Async(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveNameModel4AsyncJsonTextReader(jsonTextReader, null, cancellationToken);
	}

	public static async Task<NameModel4> ResolveNameModel4AsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JProperty from JsonReader.");
		}
		await jsonTextReader.IsValidCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (jsonTextReader.GetJsonToken() != JsonToken.PropertyName)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		NameModel4 nameModel = new NameModel4((string)jsonTextReader.Value);
		nameModel.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		await nameModel.ApplyJsonTextReaderAsync(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return nameModel;
	}

	[SpecialName]
	protected internal override IList<ParentModel> GetParentModel()
	{
		return __value;
	}

	internal override ParentModel CreateParentModel2(int value)
	{
		if (value != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return Value;
	}

	internal override void RunAction3(int value, ParentModel parentModel)
	{
		if (value != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!HasValuesModel2.Matches(Value, parentModel))
		{
			((JObject)base.Parent)?.ApplyNameModel42(this);
			base.RunAction3(0, parentModel);
			((JObject)base.Parent)?.ApplyNameModel4(this);
		}
	}

	internal override bool IsValidParentModel2(ParentModel parentModel)
	{
		throw new BoosterXException3("Cannot add or remove items from {0}.".FormatText(CultureInfo.InvariantCulture, typeof(NameModel4)));
	}

	internal override void RunAction4(int value)
	{
		throw new BoosterXException3("Cannot add or remove items from {0}.".FormatText(CultureInfo.InvariantCulture, typeof(NameModel4)));
	}

	internal override int CalculateValue(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return -1;
		}
		return __value.IndexOf(parentModel);
	}

	internal override bool Validate(int value, ParentModel parentModel, bool flag2, bool flag3)
	{
		if (parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.Comment)
		{
			return false;
		}
		if (Value != null)
		{
			throw new BoosterXException3("{0} cannot have multiple values.".FormatText(CultureInfo.InvariantCulture, typeof(NameModel4)));
		}
		return base.Validate(0, parentModel, flag2: false, flag3);
	}

	internal override bool IsValidParentModel3(ParentModel parentModel)
	{
		return Value == parentModel;
	}

	internal override void AddEntry(object value, StringComparisonManager stringComparisonManager)
	{
		ParentModel parentModel = (value as NameModel4)?.Value;
		if (parentModel != null && parentModel.Type != BoosterX.UI.ObjectMode.Null)
		{
			Value = parentModel;
		}
	}

	internal override void ResetState()
	{
		throw new BoosterXException3("Cannot add or remove items from {0}.".FormatText(CultureInfo.InvariantCulture, typeof(NameModel4)));
	}

	internal override bool IsValidParentModel(ParentModel parentModel)
	{
		if (parentModel is NameModel4 nameModel && _name == nameModel.Name)
		{
			return IsValidHasValuesModel2(nameModel);
		}
		return false;
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3)
	{
		return new NameModel4(this, coreItem3);
	}

	public override void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array)
	{
		topModel.RemoveEntry(_name);
		ParentModel value = Value;
		if (value != null)
		{
			value.ApplyTopModel(topModel, jsonConverter3Array);
		}
		else
		{
			topModel.RunAction2();
		}
	}

	internal override int CalculateValue4()
	{
		return _name.GetHashCode() ^ (Value?.CalculateValue4() ?? 0);
	}

	public static NameModel4 Create(JsonTextReader jsonTextReader)
	{
		return CreateJsonTextReader(jsonTextReader, null);
	}

	public static NameModel4 CreateJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !jsonTextReader.Validate())
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JProperty from JsonReader.");
		}
		jsonTextReader.Validate4();
		if (jsonTextReader.GetJsonToken() != JsonToken.PropertyName)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		NameModel4 nameModel = new NameModel4((string)jsonTextReader.Value);
		nameModel.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		nameModel.ApplyJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		return nameModel;
	}
}
