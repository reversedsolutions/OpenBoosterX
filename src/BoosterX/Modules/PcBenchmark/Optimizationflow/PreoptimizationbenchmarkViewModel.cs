using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BoosterX.Core;
using BoosterX.Modules.PcBenchmark.Domain;

namespace BoosterX.Modules.PcBenchmark.Optimizationflow;

internal sealed class PreoptimizationbenchmarkViewModel : ObservableViewModelBase
{
	private readonly BoosterX.Core.PcBenchmarkService _benchmark;

	private State14 _state;

	private bool _operationActive;

	public RelayCommand StartCommand { get; }

	public RelayCommand CancelCommand { get; }

	public RelayCommand RetryCommand { get; }

	public RelayCommand SkipCommand { get; }

	public RelayCommand ContinueCommand { get; }

	public RelayCommand BackCommand { get; }

	public BoosterX.Core.PcBenchmarkService Benchmark => _benchmark;

	public string ScoreValue => _benchmark.CurrentResult?.ScoreValue;

	public string ScoreLabel => _benchmark.CurrentResult?.ScoreLabel;

	public State14 State
	{
		get
		{
			return _state;
		}
		private set
		{
			SetProperty(ref _state, value, "State", null, new string[9] { "IsOfferVisible", "IsOperationVisible", "IsCompletedVisible", "ScoreValue", "ScoreLabel", "IsCanceledVisible", "IsErrorVisible", "CanCancel", "CanRetry" });
		}
	}

	public bool OperationActive
	{
		get
		{
			return _operationActive;
		}
		private set
		{
			SetProperty(ref _operationActive, value, "OperationActive", null, new string[3] { "CanCancel", "CanRetry", "CanNavigateBack" });
		}
	}

	public bool IsOfferVisible => State == (State14)0;

	public bool IsOperationVisible
	{
		get
		{
			State14 state = State;
			if ((uint)(state - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsCompletedVisible => State == (State14)3;

	public bool IsCanceledVisible => State == (State14)4;

	public bool IsErrorVisible => State == (State14)5;

	public bool CanCancel
	{
		get
		{
			if (OperationActive)
			{
				return State == (State14)2;
			}
			return false;
		}
	}

	public bool CanRetry
	{
		get
		{
			if (!OperationActive)
			{
				return _benchmark.CanStart;
			}
			return false;
		}
	}

	public bool CanNavigateBack => !OperationActive;

	public bool IsNavigationBlocked => OperationActive;

	public string OperationTitle
	{
		get
		{
			if (State != (State14)1)
			{
				return _benchmark.OperationTitle;
			}
			return LocalizationService.GetString("PreOptimizationBenchmarkPreparingTitle");
		}
	}

	public string OperationDescription
	{
		get
		{
			if (State != (State14)1)
			{
				return _benchmark.OperationSubtitle;
			}
			return LocalizationService.GetString("PreOptimizationBenchmarkPreparingDescription");
		}
	}

	public string ErrorTitle
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_benchmark.ErrorTitle))
			{
				return _benchmark.ErrorTitle;
			}
			return LocalizationService.GetString("PreOptimizationBenchmarkErrorTitle");
		}
	}

	public string ErrorMessage
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_benchmark.ErrorMessage))
			{
				return _benchmark.ErrorMessage;
			}
			if (!string.IsNullOrWhiteSpace(_benchmark.EngineDetail))
			{
				return _benchmark.EngineDetail;
			}
			return LocalizationService.GetString("PreOptimizationBenchmarkErrorDescription");
		}
	}

	public PreoptimizationbenchmarkViewModel()
	{
		_benchmark = new BoosterX.Core.PcBenchmarkService(null, (BoosterXOptionKind10 boosterXOption9, CapturePolicyRevisionModel capturePolicyR9P1) => true);
		_benchmark.PropertyChanged += OnPropertyChanged;
		StartCommand = new RelayCommand(RunAction2, CanExecuteStart);
		CancelCommand = new RelayCommand(ExecuteCancel, CanExecuteCancel);
		RetryCommand = new RelayCommand(ExecuteRetry, CanExecuteRetry);
		SkipCommand = new RelayCommand(delegate
		{
			OptimizationStartHelper.RunAction2();
		}, CanExecuteSkip);
		ContinueCommand = new RelayCommand(ExecuteContinue, CanExecuteContinue);
		BackCommand = new RelayCommand(delegate
		{
			NavigationService.GetInstance().RunAction();
		}, CanExecuteBack);
	}

	private async Task RetryAsync()
	{
		if (OperationActive)
		{
			return;
		}
		OperationActive = true;
		State = (State14)1;
		Start();
		try
		{
			await _benchmark.UpdateAsync3();
			if (_benchmark.State != (State18)9 && _benchmark.CanStart)
			{
				DescriptionModel3 descriptionModel = _benchmark.Profiles.FirstOrDefault((DescriptionModel3 descriptionMod12) => descriptionMod12.Kind == PcBenchmarkExecutionProfileKind.Quick);
				if (descriptionModel != null)
				{
					_benchmark.SelectedProfile = descriptionModel;
				}
				State = (State14)2;
				Start();
				await _benchmark.UpdateAsync4();
				if (_benchmark.State == (State18)5 && !string.IsNullOrWhiteSpace(_benchmark.CurrentResult?.RunId))
				{
					StateModel3.RunAction(_benchmark.CurrentResult.RunId);
					State = (State14)3;
				}
				else if (_benchmark.State == (State18)1)
				{
					State = (State14)4;
				}
				else
				{
					State = (State14)5;
				}
			}
			else
			{
				State = (State14)5;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[OptimizationStart] Baseline benchmark flow failed.", exception);
			State = (State14)5;
		}
		finally
		{
			OperationActive = false;
			CommandManager.InvalidateRequerySuggested();
			Start();
		}
	}

	private void Continue()
	{
		BaselineLatencyPathModel currentResult = _benchmark.CurrentResult;
		string text;
		if (currentResult != null)
		{
			text = currentResult.RunId;
			if (text != null)
			{
				goto IL_0020;
			}
		}
		text = StateModel3.GetText();
		goto IL_0020;
		IL_0020:
		OptimizationStartHelper.RunActionString(text);
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		default:
			flag = false;
			break;
		case "State":
		case "OperationStatus":
		case "CanStart":
			flag = true;
			break;
		}
		if (flag)
		{
			Start();
			RunActionString(new string[1] { "CanRetry" });
		}
		switch (e.PropertyName)
		{
		default:
			flag = false;
			break;
		case "ErrorTitle":
		case "ErrorMessage":
		case "EngineDetail":
			flag = true;
			break;
		}
		if (flag)
		{
			RunActionString(new string[2] { "ErrorTitle", "ErrorMessage" });
		}
	}

	private void Start()
	{
		RunActionString(new string[3] { "OperationTitle", "OperationDescription", "CanCancel" });
	}

	private async void RunAction2(object value)
	{
		await RetryAsync();
	}

	private bool CanExecuteStart(object value)
	{
		return !OperationActive;
	}

	private void ExecuteCancel(object value)
	{
		_benchmark.Cancel();
	}

	private bool CanExecuteCancel(object value)
	{
		return CanCancel;
	}

	private async void ExecuteRetry(object value)
	{
		await RetryAsync();
	}

	private bool CanExecuteRetry(object value)
	{
		return !OperationActive;
	}

	private bool CanExecuteSkip(object value)
	{
		return !OperationActive;
	}

	private void ExecuteContinue(object value)
	{
		Continue();
	}

	private bool CanExecuteContinue(object value)
	{
		return State == (State14)3;
	}

	private bool CanExecuteBack(object value)
	{
		return !OperationActive;
	}
}
