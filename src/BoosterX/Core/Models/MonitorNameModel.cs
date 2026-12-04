using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.MonitorChecker;
using BoosterX.Modules.Common.Utils.UI;
using PIManagerX;

namespace BoosterX.Core;

public sealed class MonitorNameModel : ObservableViewModelBase
{
	private PManagerX.MonitorModel _currentResColor;

	private readonly int _monitorName;

	private MonitorCheckerUc _monitorCheckerUc;

	private int _count;

	private int _count2;

	private int _count3;

	private int _count4;

	private bool _hasProblem;

	private CancellationTokenSource _cts;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private RelayCommand _fixCmd;

	private RelayCommand _iSeeCmd;

	public string MonitorName => string.Format("{0} {1} ({2})", LocalizationService.GetString("Monitor"), _monitorName, _currentResColor.DeviceName);

	public Visibility PrimaryVisibility
	{
		get
		{
			if (_monitorName != 1)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool HasProblem
	{
		get
		{
			if (!_hasProblem)
			{
				return Validate2();
			}
			return false;
		}
	}

	public Visibility FixButtonVisibility
	{
		get
		{
			if (!_hasProblem && HasProblem)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ISeeButtonVisibility
	{
		get
		{
			if (!_hasProblem)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ResWarnVisibility
	{
		get
		{
			if (!_hasProblem && _currentResColor.Width < _currentResColor.MaxWidth)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility FreqWarnVisibility
	{
		get
		{
			if (!_hasProblem && _currentResColor.CurrentRefreshRate < _currentResColor.MaxRefreshRate)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Brush CurrentResColor
	{
		get
		{
			if (_currentResColor.Width >= _currentResColor.MaxWidth)
			{
				return VisualUtils.greenColor2;
			}
			return VisualUtils.redColor;
		}
	}

	public Brush CurrentFreqColor
	{
		get
		{
			if (_currentResColor.CurrentRefreshRate >= _currentResColor.MaxRefreshRate)
			{
				return VisualUtils.greenColor2;
			}
			return VisualUtils.redColor;
		}
	}

	public string CurrentResolution => $"{_currentResColor.Width} x {_currentResColor.Height}";

	public string MaxResolution => $"({_currentResColor.MaxWidth} x {_currentResColor.MaxHeight})";

	public string CurrentFrequency => $"{_currentResColor.CurrentRefreshRate}";

	public string MaxFrequency => $"({_currentResColor.MaxRefreshRate})";

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public RelayCommand FixCmd => _fixCmd ?? (_fixCmd = new RelayCommand(ExecuteFixCmd));

	public RelayCommand ISeeCmd => _iSeeCmd ?? (_iSeeCmd = new RelayCommand(ExecuteISeeCmd));

	public MonitorNameModel(PManagerX.MonitorModel monitorModel, int count, MonitorCheckerUc monitorCheckerUc)
	{
		_currentResColor = monitorModel;
		_monitorName = count;
		_monitorCheckerUc = monitorCheckerUc;
	}

	private bool Validate2()
	{
		return GameReadyXHelper.IsValidMonitorModel(_currentResColor);
	}

	private void RunActionString(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush).ApplyTask(flag: false);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		while (!(StatusOpacity <= 0.0))
		{
			StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity < 1.0)
		{
			StatusOpacity = Math.Min(1.0, StatusOpacity + 0.1333);
			await Task.Delay(10);
		}
	}

	private async void ExecuteFixCmd(object value)
	{
		_count = _currentResColor.Width;
		_count2 = _currentResColor.Height;
		_count3 = _currentResColor.CurrentRefreshRate;
		_count4 = _currentResColor.BitsPerPel;
		PManagerX.SetMonitorToMax(_currentResColor.DeviceName);
		PManagerX.MonitorModel monitorModel = PManagerX.GetMonitors().FirstOrDefault(IsValidMonitorModel);
		if (monitorModel != null)
		{
			_currentResColor = monitorModel;
		}
		_hasProblem = true;
		OnPropertyChanged("FixButtonVisibility");
		OnPropertyChanged("ISeeButtonVisibility");
		OnPropertyChanged("ResWarnVisibility");
		OnPropertyChanged("FreqWarnVisibility");
		OnPropertyChanged("CurrentResColor");
		OnPropertyChanged("CurrentFreqColor");
		OnPropertyChanged("CurrentResolution");
		OnPropertyChanged("CurrentFrequency");
		OnPropertyChanged("HasProblem");
		_cts?.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken cancellationToken = _cts.Token;
		Task task = Task.Run(async delegate
		{
			int num = 15;
			while (true)
			{
				if (num < 0)
				{
					if (!cancellationToken.IsCancellationRequested)
					{
						PManagerX.ChangeDisplayMode(_currentResColor.DeviceName, _count, _count2, _count4, _count3);
						PManagerX.MonitorModel monitorModel2 = PManagerX.GetMonitors().FirstOrDefault(IsValidMonitorModel2);
						if (monitorModel2 != null)
						{
							_currentResColor = monitorModel2;
						}
						_hasProblem = false;
						StatusOpacity = 0.0;
						OnPropertyChanged("StatusOpacity");
						OnPropertyChanged(string.Empty);
					}
					break;
				}
				if (cancellationToken.IsCancellationRequested)
				{
					break;
				}
				RunActionString(LocalizationService.GetString("ClickISeeIn") + " " + num, VisualUtils.yellowColor);
				await Task.Delay(1000, cancellationToken);
				num--;
			}
		}, cancellationToken);
		try
		{
			await task;
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
	}

	private bool IsValidMonitorModel(PManagerX.MonitorModel monitorModel)
	{
		return monitorModel.DeviceName == _currentResColor.DeviceName;
	}

	private bool IsValidMonitorModel2(PManagerX.MonitorModel monitorModel)
	{
		return monitorModel.DeviceName == _currentResColor.DeviceName;
	}

	private void ExecuteISeeCmd(object value)
	{
		_cts?.Cancel();
		_hasProblem = false;
		StatusOpacity = 0.0;
		_monitorCheckerUc.RunAction();
	}
}
