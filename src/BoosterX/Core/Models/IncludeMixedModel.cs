using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;

namespace BoosterX.Core;

internal sealed class IncludeMixedModel : ObservableViewModelBase
{
	private readonly Action _callback;

	private readonly Func<MinimumModel2> _selector;

	private readonly int _count;

	private bool _includeMixed;

	private bool _includeHeavy;

	public bool IncludeMixed
	{
		get
		{
			return _includeMixed;
		}
		set
		{
			SetProperty(ref _includeMixed, value, "IncludeMixed", _callback, Array.Empty<string>());
		}
	}

	public bool IncludeHeavy
	{
		get
		{
			return _includeHeavy;
		}
		set
		{
			SetProperty(ref _includeHeavy, value, "IncludeHeavy", _callback, Array.Empty<string>());
		}
	}

	public IReadOnlyList<KeyModel10> Search { get; }

	public IReadOnlyList<KeyModel10> Stress { get; }

	public IReadOnlyList<KeyModel10> Final { get; }

	public string ConfirmationSummary
	{
		get
		{
			if (int.TryParse(Stress.Single((KeyModel10 keyModel103) => keyModel103.Key == "ConfirmationRounds").Value, out var result) && result >= 1 && result <= 4)
			{
				return string.Format(LocalizationService.GetString("AmdAutoCustomConfirmationSummary"), Math.Max(2, result), result);
			}
			return null;
		}
	}

	internal IncludeMixedModel(Action callback, AlgorithmVersionModel algorithmVersionModel = null, Func<MinimumModel2> selector = null)
	{
		_callback = callback;
		_selector = selector;
		if (algorithmVersionModel == null)
		{
			algorithmVersionModel = AlgorithmVersionModelHelper.ResolveAlgorithmVersionModel(AmdAutoCoPreset.Recommended);
		}
		_count = algorithmVersionModel.InitialCo;
		_includeMixed = algorithmVersionModel.IncludeMixed;
		_includeHeavy = algorithmVersionModel.IncludeHeavy;
		Search = new KeyModel10[5]
		{
			ResolveKeyModel10("MinimumCo", algorithmVersionModel.MinimumCo),
			ResolveKeyModel10("MaximumCo", algorithmVersionModel.MaximumCo),
			ResolveKeyModel10("InitialStep", algorithmVersionModel.InitialStep),
			ResolveKeyModel10("RefinementStep", algorithmVersionModel.RefinementStep),
			ResolveKeyModel10("SafetyMargin", algorithmVersionModel.SafetyMargin)
		};
		Stress = new KeyModel10[3]
		{
			ResolveKeyModel10("CandidateSeconds", algorithmVersionModel.CandidateSeconds),
			ResolveKeyModel10("ConfirmationRounds", algorithmVersionModel.ConfirmationRounds),
			ResolveKeyModel10("MaximumTemperature", algorithmVersionModel.MaximumTemperatureCelsius.GetValueOrDefault())
		};
		Final = new KeyModel10[3]
		{
			ResolveKeyModel10("FinalPerCoreSeconds", algorithmVersionModel.FinalPerCoreSeconds),
			ResolveKeyModel10("CombinedSeconds", algorithmVersionModel.CombinedSeconds),
			ResolveKeyModel10("CombinedRounds", algorithmVersionModel.CombinedRounds)
		};
	}

	private KeyModel10 ResolveKeyModel10(string value, int count)
	{
		return new KeyModel10(value, count, RunAction2, _selector, (value == "RefinementStep") ? new Func<int>(CalculateValue) : null);
	}

	private void RunAction2()
	{
		CleanupResources();
		OnPropertyChanged("ConfirmationSummary");
		_callback?.Invoke();
	}

	internal void CleanupResources()
	{
		foreach (KeyModel10 item in Search)
		{
			item.RunAction2();
		}
	}

	internal AlgorithmVersionModel GetAlgorithmVersionModel()
	{
		Dictionary<string, int> dictionary = Search.Concat(Stress).Concat(Final).ToDictionary((KeyModel10 keyModel105) => keyModel105.Key, (KeyModel10 keyModel106) => int.Parse(keyModel106.Value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		int num = Math.Max(dictionary["MinimumCo"], Math.Min(Math.Min(-1, dictionary["MaximumCo"]), _count));
		int num2 = Math.Max(1, (int)(_selector?.Invoke()?.Step).GetValueOrDefault(1L));
		num = dictionary["MinimumCo"] + (num - dictionary["MinimumCo"]) / num2 * num2;
		return new AlgorithmVersionModel
		{
			Mode = AmdAutoCoPreset.Custom,
			MinimumCo = dictionary["MinimumCo"],
			MaximumCo = dictionary["MaximumCo"],
			InitialCo = num,
			InitialStep = dictionary["InitialStep"],
			RefinementStep = dictionary["RefinementStep"],
			SafetyMargin = dictionary["SafetyMargin"],
			CandidateSeconds = dictionary["CandidateSeconds"],
			ConfirmationRounds = dictionary["ConfirmationRounds"],
			FinalPerCoreSeconds = dictionary["FinalPerCoreSeconds"],
			CombinedSeconds = dictionary["CombinedSeconds"],
			CombinedRounds = dictionary["CombinedRounds"],
			IncludeMixed = IncludeMixed,
			IncludeHeavy = IncludeHeavy,
			MaximumTemperatureCelsius = ((dictionary["MaximumTemperature"] == 0) ? null : new int?(dictionary["MaximumTemperature"]))
		};
	}

	private int CalculateValue()
	{
		if (!int.TryParse(Search.Single((KeyModel10 keyModel104) => keyModel104.Key == "InitialStep").Value, out var result))
		{
			return 10;
		}
		return Math.Max(1, Math.Min(10, result));
	}
}
