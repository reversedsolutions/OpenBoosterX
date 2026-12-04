using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal sealed class JArray : HasValuesModel2, IEnumerable<ParentModel>, IEnumerable, IList<ParentModel>, ICollection<ParentModel>
{
	private readonly List<ParentModel> _parentModel = new List<ParentModel>();

	public override BoosterX.UI.ObjectMode Type => BoosterX.UI.ObjectMode.Array;

	public override ParentModel this[object key]
	{
		get
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is int value))
			{
				throw new ArgumentException("Accessed JArray values with invalid key value: {0}. Int32 array index expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			return CreateParentModel2(value);
		}
		set
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is int value2))
			{
				throw new ArgumentException("Set JArray values with invalid key value: {0}. Int32 array index expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			RunAction3(value2, value);
		}
	}

	public ParentModel this[int index]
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

	public bool IsReadOnly => false;

	public JArray()
	{
	}

	public JArray(JArray jArray)
		: base(jArray, null)
	{
	}

	internal JArray(JArray jArray, CoreItem3 coreItem3)
		: base(jArray, coreItem3)
	{
	}

	public JArray(params object[] args)
		: this((object)args)
	{
	}

	public JArray(object value)
	{
		RunAction5(value);
	}

	public override async Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		await topModel.ApplyCancellationTokenAsync8(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		for (int i = 0; i < _parentModel.Count; i++)
		{
			await _parentModel[i].ApplyTopModelAsync(topModel, cancellationToken, jsonConverter3Array).ConfigureAwait(continueOnCapturedContext: false);
		}
		await topModel.ApplyCancellationTokenAsync11(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static Task<JArray> ResolveJArrayAsync(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveJArrayAsyncJsonTextReader(jsonTextReader, null, cancellationToken);
	}

	public static async Task<JArray> ResolveJArrayAsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JArray from JsonReader.");
		}
		await jsonTextReader.IsValidCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (jsonTextReader.GetJsonToken() != JsonToken.StartArray)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		JArray jArray = new JArray();
		jArray.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		await jArray.ApplyJsonTextReaderAsync(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return jArray;
	}

	[SpecialName]
	protected internal override IList<ParentModel> GetParentModel()
	{
		return _parentModel;
	}

	internal override bool IsValidParentModel(ParentModel parentModel)
	{
		if (parentModel is JArray hasValuesModel)
		{
			return IsValidHasValuesModel2(hasValuesModel);
		}
		return false;
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3 = null)
	{
		return new JArray(this, coreItem3);
	}

	public static JArray Create9(JsonTextReader jsonTextReader)
	{
		return Create10(jsonTextReader, null);
	}

	public static JArray Create10(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !jsonTextReader.Validate())
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JArray from JsonReader.");
		}
		jsonTextReader.Validate4();
		if (jsonTextReader.GetJsonToken() != JsonToken.StartArray)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		JArray jArray = new JArray();
		jArray.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		jArray.ApplyJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		return jArray;
	}

	public static JArray Create11(string value)
	{
		return Create12(value, null);
	}

	public static JArray Create12(string value, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		JsonTextReader jsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			JArray result = Create10(jsonTextReader, boosterXOptionKindManager);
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

	public static JArray Create13(object value)
	{
		return Create14(value, JsonSerializer.GetInstance2());
	}

	public static JArray Create14(object value, JsonSerializer jsonSerializer)
	{
		ParentModel parentModel = ParentModel.Create(value, jsonSerializer);
		if (parentModel.Type != BoosterX.UI.ObjectMode.Array)
		{
			throw new ArgumentException("Object serialized to {0}. JArray instance expected.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		}
		return (JArray)parentModel;
	}

	public override void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array)
	{
		topModel.RunAction5();
		for (int i = 0; i < _parentModel.Count; i++)
		{
			_parentModel[i].ApplyTopModel(topModel, jsonConverter3Array);
		}
		topModel.RunAction6();
	}

	internal override int CalculateValue(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return -1;
		}
		return _parentModel.CalculateValue2(parentModel);
	}

	internal override void AddEntry(object value, StringComparisonManager stringComparisonManager)
	{
		IEnumerable enumerable = ((Validate3(value) || value is JArray) ? ((IEnumerable)value) : null);
		if (enumerable != null)
		{
			HasValuesModel2.AddEntryHasValuesModel2(this, enumerable, stringComparisonManager);
		}
	}

	public int IndexOf(ParentModel parentModel)
	{
		return CalculateValue(parentModel);
	}

	int IList<ParentModel>.IndexOf(ParentModel parentModel)
	{

		return this.IndexOf(parentModel);
	}

	public void Insert(int value, ParentModel parentModel)
	{
		Validate(value, parentModel, flag2: false, flag3: true);
	}

	void IList<ParentModel>.Insert(int value, ParentModel parentModel)
	{

		this.Insert(value, parentModel);
	}

	public void RemoveAt(int value)
	{
		RunAction4(value);
	}

	void IList<ParentModel>.RemoveAt(int value)
	{

		this.RemoveAt(value);
	}

	public IEnumerator<ParentModel> GetEnumerator()
	{
		return CreateItemRecord().GetEnumerator();
	}

	IEnumerator<ParentModel> IEnumerable<ParentModel>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	public void Add(ParentModel parentModel)
	{
		RunAction5(parentModel);
	}

	void ICollection<ParentModel>.Add(ParentModel parentModel)
	{

		this.Add(parentModel);
	}

	public void Clear()
	{
		ResetState();
	}

	void ICollection<ParentModel>.Clear()
	{

		this.Clear();
	}

	public bool Contains(ParentModel parentModel)
	{
		return IsValidParentModel3(parentModel);
	}

	bool ICollection<ParentModel>.Contains(ParentModel parentModel)
	{

		return this.Contains(parentModel);
	}

	public void CopyTo(ParentModel[] parentModelArray, int count)
	{
		CleanupResources(parentModelArray, count);
	}

	void ICollection<ParentModel>.CopyTo(ParentModel[] parentModelArray, int count)
	{

		this.CopyTo(parentModelArray, count);
	}

	public bool Remove(ParentModel parentModel)
	{
		return IsValidParentModel2(parentModel);
	}

	bool ICollection<ParentModel>.Remove(ParentModel parentModel)
	{

		return this.Remove(parentModel);
	}

	internal override int CalculateValue4()
	{
		return CalculateValue5();
	}
}
