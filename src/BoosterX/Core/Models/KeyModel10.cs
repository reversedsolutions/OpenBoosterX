using System;
using System.Globalization;

namespace BoosterX.Core;

internal sealed class KeyModel10 : ObservableViewModelBase
{
	private string __value;

	private readonly Action _callback;

	private readonly Func<MinimumModel2> _selector;

	private readonly Func<int> _maximum;

	public string Key { get; }

	public string Label => LocalizationService.GetString((Key == "InitialStep") ? "AmdAutoFinalBackoffStep" : ("AmdAuto" + Key));

	public string Description => LocalizationService.GetString("AmdAutoHint" + Key);

	public int Step
	{
		get
		{
			string key = Key;
			if ((!(key == "MinimumCo") && !(key == "MaximumCo")) || 1 == 0)
			{
				return 1;
			}
			return Math.Max(1, (int)(_selector?.Invoke()?.Step).GetValueOrDefault(1L));
		}
	}

	public int Minimum
	{
		get
		{
			switch (Key)
			{
			case "MinimumCo":
			case "InitialCo":
				return (int)(_selector?.Invoke()?.Minimum).GetValueOrDefault();
			case "MaximumCo":
				return (int)((_selector?.Invoke()?.Minimum).GetValueOrDefault() + (_selector?.Invoke()?.Step).GetValueOrDefault(1L));
			case "CombinedSeconds":
				return 30;
			case "CandidateSeconds":
				return 4;
			case "InitialStep":
			case "CombinedRounds":
			case "RefinementStep":
			case "ConfirmationRounds":
				return 1;
			case "FinalPerCoreSeconds":
				return 15;
			default:
				return 0;
			}
		}
	}

	public int Maximum
	{
		get
		{
			Func<int> maximum = _maximum;
			if (maximum != null)
			{
				return maximum();
			}
			int result;
			switch (Key)
			{
			case "InitialCo":
				result = -1;
				break;
			case "MinimumCo":
				result = -Step;
				break;
			case "MaximumCo":
				result = 0;
				break;
			case "InitialStep":
			case "SafetyMargin":
			case "RefinementStep":
				result = 10;
				break;
			case "CombinedSeconds":
				result = 300;
				break;
			case "CandidateSeconds":
				result = 60;
				break;
			case "MaximumTemperature":
				result = 95;
				break;
			case "CombinedRounds":
			case "ConfirmationRounds":
				result = 4;
				break;
			case "FinalPerCoreSeconds":
				result = 120;
				break;
			default:
				result = 0;
				break;
			}
			return result;
		}
	}

	public string Value
	{
		get
		{
			return __value;
		}
		set
		{
			SetProperty(ref __value, value, "Value", _callback, Array.Empty<string>());
		}
	}

	internal KeyModel10(string value, int count, Action callback, Func<MinimumModel2> selector = null, Func<int> selector2 = null)
	{
		Key = value;
		__value = count.ToString(CultureInfo.InvariantCulture);
		_callback = callback;
		_selector = selector;
		_maximum = selector2;
	}

	internal void RunAction2()
	{
		OnPropertyChanged("Minimum");
		OnPropertyChanged("Maximum");
		OnPropertyChanged("Step");
	}
}
