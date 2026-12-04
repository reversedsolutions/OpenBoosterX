using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.PcBenchmark;

namespace BoosterX.Modules.MainPage.UserControls.Todo;

internal sealed class TodoViewModel : ObservableViewModelBase
{
	private readonly DispatcherTimer _timer;

	private bool _comparisonReady;

	public RelayCommand GoToBackUpCommand { get; }

	public RelayCommand GoToAppsCommand { get; }

	public RelayCommand RunComparisonBenchmarkCommand { get; }

	public RelayCommand FinishCommand { get; }

	public RelayCommand SkipCommand { get; }

	public bool StartedOptimization => StartedOptimizationModel.StartedOptimization;

	public bool AppliedOptimization => StartedOptimizationModel.AppliedOptimization;

	public bool VisitedBackUp => StartedOptimizationModel.VisitedBackUp;

	public bool VisitedApps => StartedOptimizationModel.VisitedApps;

	public bool ComparisonStepVisible => StartedOptimizationModel.Validate5();

	public bool ComparisonCompleted => StartedOptimizationModel.ComparisonCompleted;

	public bool ComparisonRebooted => StartedOptimizationModel.ComparisonRebooted;

	public bool ComparisonDelayElapsed => StartedOptimizationModel.ComparisonDelayElapsed;

	public bool ComparisonReady
	{
		get
		{
			if (StartedOptimizationModel.Validate6())
			{
				return !_comparisonReady;
			}
			return false;
		}
	}

	public string ComparisonRebootStatus => LocalizationService.GetString(ComparisonRebooted ? "WelcomeTodoComparisonRebootDone" : "WelcomeTodoComparisonRebootPending");

	public string ComparisonDelayStatus
	{
		get
		{
			if (!ComparisonRebooted)
			{
				return LocalizationService.GetString("WelcomeTodoComparisonDelayPending");
			}
			if (ComparisonDelayElapsed)
			{
				return LocalizationService.GetString("WelcomeTodoComparisonDelayDone");
			}
			return string.Format(LocalizationService.GetString("WelcomeTodoComparisonDelayRemaining"), StartedOptimizationModel.GetTimeSpan().ToString("mm\\:ss"));
		}
	}

	public string ComparisonResultStatus => LocalizationService.GetString("WelcomeTodoComparisonCompleted");

	public bool CanFinish
	{
		get
		{
			if (StartedOptimizationModel.Validate7())
			{
				return !StartedOptimizationModel.Validate();
			}
			return false;
		}
	}

	public int CompletedSteps => StartedOptimizationModel.CalculateValue();

	public Visibility FinishButtonVisibility
	{
		get
		{
			if (!CanFinish)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility SkipButtonVisibility
	{
		get
		{
			if (!CanFinish)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ComparisonStepVisibility
	{
		get
		{
			if (!ComparisonStepVisible)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonRunButtonVisibility
	{
		get
		{
			if (!ComparisonReady)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonResultVisibility
	{
		get
		{
			if (!ComparisonCompleted)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public TodoViewModel()
	{
		GoToBackUpCommand = new RelayCommand(ExecuteGoToBackUp);
		GoToAppsCommand = new RelayCommand(ExecuteGoToApps);
		RunComparisonBenchmarkCommand = new RelayCommand(ExecuteRunComparisonBenchmark, CanExecuteRunComparisonBenchmark);
		FinishCommand = new RelayCommand(ExecuteFinish, CanExecuteFinish);
		SkipCommand = new RelayCommand(ExecuteSkip, CanExecuteSkip);
		StartedOptimizationModel.Subscribe(RunAction2);
		_timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		_timer.Tick += OnTick;
		_timer.Start();
	}

	private void GoToBackUp()
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = NavigationService.GetInstance().UpdateUi2();
		if (mainWindow != null)
		{
			mainWindow.BackUpButton.IsChecked = true;
		}
		else
		{
			NavigationService.GetInstance().Navigate<BackUpPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private void GoToApps()
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = NavigationService.GetInstance().UpdateUi2();
		if (mainWindow != null)
		{
			mainWindow.AppsButton.IsChecked = true;
		}
		else
		{
			NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private void Finish()
	{
		StartedOptimizationModel.RunAction5();
	}

	private void Skip()
	{
		StartedOptimizationModel.RunAction6();
	}

	private void RunComparisonBenchmark()
	{
		if (ComparisonReady)
		{
			_comparisonReady = true;
			RunAction3();
			PcBenchmarkPage.NavigateToPcBenchmarkPage(StartedOptimizationModel.GetText());
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		RunAction3();
	}

	private void RunAction2(object sender, EventArgs e)
	{
		RunAction3();
	}

	private void RunAction3()
	{
		RunActionString(new string[19]
		{
			"StartedOptimization", "AppliedOptimization", "VisitedBackUp", "VisitedApps", "ComparisonStepVisible", "ComparisonCompleted", "ComparisonRebooted", "ComparisonDelayElapsed", "ComparisonReady", "ComparisonRebootStatus",
			"ComparisonDelayStatus", "ComparisonResultStatus", "CanFinish", "CompletedSteps", "FinishButtonVisibility", "SkipButtonVisibility", "ComparisonStepVisibility", "ComparisonRunButtonVisibility", "ComparisonResultVisibility"
		});
		CommandManager.InvalidateRequerySuggested();
	}

	private void ExecuteGoToBackUp(object value)
	{
		GoToBackUp();
	}

	private void ExecuteGoToApps(object value)
	{
		GoToApps();
	}

	private void ExecuteRunComparisonBenchmark(object value)
	{
		RunComparisonBenchmark();
	}

	private bool CanExecuteRunComparisonBenchmark(object value)
	{
		return ComparisonReady;
	}

	private void ExecuteFinish(object value)
	{
		Finish();
	}

	private bool CanExecuteFinish(object value)
	{
		return CanFinish;
	}

	private void ExecuteSkip(object value)
	{
		Skip();
	}

	private bool CanExecuteSkip(object value)
	{
		return !CanFinish;
	}
}
