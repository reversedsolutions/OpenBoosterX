using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class FeaturesModel
{
	private Dictionary<string, List<StateModel>> _dictionary = new Dictionary<string, List<StateModel>>(StringComparer.OrdinalIgnoreCase);

	private bool _flag;

	private double _amount;

	public List<StateModel> Features { get; set; } = new List<StateModel>();


	public Dictionary<string, List<StateModel>> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<string, List<StateModel>> map)
	{
		_dictionary = map;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public List<StateModel> ResolveStateModel(string value)
	{
		if (!GetDictionary().TryGetValue(value, out var value2))
		{
			return new List<StateModel>();
		}
		return value2.Select(CreateStateModel).ToList();
	}

	public FeaturesModel GetFeaturesModel()
	{
		FeaturesModel featuresModel = new FeaturesModel();
		featuresModel.Features = Features.Select(CreateStateModel).ToList();
		featuresModel.SetDictionary(GetDictionary().ToDictionary((KeyValuePair<string, List<StateModel>> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<string, List<StateModel>> keyValuePair4) => keyValuePair4.Value.Select(CreateStateModel).ToList(), StringComparer.OrdinalIgnoreCase));
		featuresModel.SetFlag(GetFlag());
		featuresModel.SetAmount(GetAmount());
		return featuresModel;
	}

	private static StateModel CreateStateModel(StateModel stateModel)
	{
		StateModel stateModel2 = new StateModel();
		stateModel2.SetText(stateModel.GetText());
		stateModel2.State = stateModel.State;
		return stateModel2;
	}
}
