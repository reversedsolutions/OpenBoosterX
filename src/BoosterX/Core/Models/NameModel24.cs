using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class NameModel24 : HasValuesModel2
{
	private string _name;

	private readonly List<ParentModel> _parentModel = new List<ParentModel>();

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public override BoosterX.UI.ObjectMode Type => BoosterX.UI.ObjectMode.Constructor;

	public override ParentModel this[object key]
	{
		get
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is int value))
			{
				throw new ArgumentException("Accessed JConstructor values with invalid key value: {0}. Argument position index expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			return CreateParentModel2(value);
		}
		set
		{
			ValidationUtils.ArgumentNotNull(key, "key");
			if (!(key is int value2))
			{
				throw new ArgumentException("Set JConstructor values with invalid key value: {0}. Argument position index expected.".FormatText(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(key)));
			}
			RunAction3(value2, value);
		}
	}

	public NameModel24()
	{
	}

	public NameModel24(NameModel24 nameModel24)
		: base(nameModel24, null)
	{
		_name = nameModel24.Name;
	}

	internal NameModel24(NameModel24 nameModel24, CoreItem3 coreItem3)
		: base(nameModel24, coreItem3)
	{
		_name = nameModel24.Name;
	}

	public NameModel24(string value, params object[] args)
		: this(value, (object)args)
	{
	}

	public NameModel24(string value, object target)
		: this(value)
	{
		RunAction5(target);
	}

	public NameModel24(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value.Length == 0)
		{
			throw new ArgumentException("Constructor name cannot be empty.", "value");
		}
		_name = value;
	}

	public override async Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		await topModel.UpdateAsync4(_name ?? string.Empty, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		for (int i = 0; i < _parentModel.Count; i++)
		{
			await _parentModel[i].ApplyTopModelAsync(topModel, cancellationToken, jsonConverter3Array).ConfigureAwait(continueOnCapturedContext: false);
		}
		await topModel.ApplyCancellationTokenAsync12(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static Task<NameModel24> ResolveNameModel24Async(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveNameModel24AsyncJsonTextReader(jsonTextReader, null, cancellationToken);
	}

	public static async Task<NameModel24> ResolveNameModel24AsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JConstructor from JsonReader.");
		}
		await jsonTextReader.IsValidCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (jsonTextReader.GetJsonToken() != JsonToken.StartConstructor)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		NameModel24 nameModel = new NameModel24((string)jsonTextReader.Value);
		nameModel.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		await nameModel.ApplyJsonTextReaderAsync(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return nameModel;
	}

	[SpecialName]
	protected internal override IList<ParentModel> GetParentModel()
	{
		return _parentModel;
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
		if (value is NameModel24 nameModel)
		{
			if (nameModel.Name != null)
			{
				Name = nameModel.Name;
			}
			HasValuesModel2.AddEntryHasValuesModel2(this, nameModel, stringComparisonManager);
		}
	}

	internal override bool IsValidParentModel(ParentModel parentModel)
	{
		if (parentModel is NameModel24 nameModel && _name == nameModel.Name)
		{
			return IsValidHasValuesModel2(nameModel);
		}
		return false;
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3 = null)
	{
		return new NameModel24(this, coreItem3);
	}

	public override void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array)
	{
		topModel.RunAction7(_name);
		int count = _parentModel.Count;
		for (int i = 0; i < count; i++)
		{
			_parentModel[i].ApplyTopModel(topModel, jsonConverter3Array);
		}
		topModel.RunAction8();
	}

	internal override int CalculateValue4()
	{
		return (_name?.GetHashCode() ?? 0) ^ CalculateValue5();
	}

	public static NameModel24 Create9(JsonTextReader jsonTextReader)
	{
		return Create10(jsonTextReader, null);
	}

	public static NameModel24 Create10(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !jsonTextReader.Validate())
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JConstructor from JsonReader.");
		}
		jsonTextReader.Validate4();
		if (jsonTextReader.GetJsonToken() != JsonToken.StartConstructor)
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		NameModel24 nameModel = new NameModel24((string)jsonTextReader.Value);
		nameModel.ApplyIPathModel(jsonTextReader as IPathModel, boosterXOptionKindManager);
		nameModel.ApplyJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		return nameModel;
	}
}
