using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class PossibleModel : ObservableViewModelBase, NameEngModel
{
	private readonly NameModel13 _name;

	private readonly object _syncRoot = new object();

	private Task _task;

	private bool? _isEnabled;

	public bool Possible2;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private Visibility _visibility;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private CoreItem19.KeyItem _category;

	private readonly CoreItem38 _runFixOnRun = new CoreItem38();

	private Task _task2 = Task.CompletedTask;

	private RelayCommand _runFix;

	public bool Possible
	{
		get
		{
			if (!_isEnabled.HasValue && !Possible2)
			{
				UpdateAsync3();
			}
			return _isEnabled.GetValueOrDefault();
		}
	}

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

	public Visibility Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
		}
	}

	public string Name => LocalizationService.GetString(_name.Name);

	public CoreItem19.KeyItem Category => _category ?? (_category = CoreItem19.CategoriesItem2.ResolveKeyItemString(NameEng, null));

	public string CategoryKey => Category.Key;

	public MaterialIconKind CategoryIcon => Category.Icon;

	public MaterialIconKind Icon => GetMaterialIconKind();

	public string Description
	{
		get
		{
			if (_name.GetText2() != null)
			{
				return LocalizationService.GetString(_name.GetText2());
			}
			string @string = LocalizationService.GetString(_name.Name + "Desc");
			if (!(@string == _name.Name + "Desc"))
			{
				return @string;
			}
			return LocalizationService.GetString("ThisFuncWillFix") + " " + LocalizationService.GetString(_name.Name);
		}
	}

	public Action FixTask => _name.GetAction();

	public bool RunFixOnRun => _runFixOnRun.Validate();

	public RelayCommand RunFix => _runFix ?? (_runFix = new RelayCommand(ExecuteRunFix, CanExecuteRunFix));

	public string NameEng => _name.Name;

	public string LinkId => _name.GetText() ?? GuidHelper.FormatText(_name.Name);

	public string SearchInfo => string.Empty;

	public PossibleModel(NameModel13 nameModel13)
	{
		_name = nameModel13;
		UpdateAsync3();
		if (nameModel13.GetText3() != null)
		{
			_statusText = LocalizationService.GetString(nameModel13.GetText3());
			_statusOpacity = 1.0;
		}
	}

	public Task UpdateAsync3()
	{
		lock (_syncRoot)
		{
			return _task ?? (_task = UpdateAsync4());
		}
	}

	private async Task UpdateAsync4()
	{
		try
		{
			_isEnabled = await _name.ValidateAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			_isEnabled = false;
		}
		Possible2 = true;
		OnPropertyChanged("Possible");
	}

	public async Task CancelOperationAsync(string value, SolidColorBrush brush)
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			await DoubleHelper3.ApplyDoubleAsync(CalculateValue, SetStatusOpacity, SetStatusColor, SetStatusText, value, brush, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		MaterialIconKind materialIconKind = MicrosoftXboxService.ResolveMaterialIconKind(_name.Name);
		if (materialIconKind == MaterialIconKind.Abacus)
		{
			return MaterialIconKind.Cogs;
		}
		return materialIconKind;
	}

	internal bool Validate2()
	{
		return _name.GetFunc() != null;
	}

	internal Task GetTask()
	{
		return _task2;
	}

	private void SetTask(Task task)
	{
		_task2 = task;
	}

	internal Task RunFixAsync()
	{
		if (_runFixOnRun.Validate())
		{
			return GetTask();
		}
		Task result;
		SetTask(result = _runFixOnRun.ApplyTaskAsync(UpdateAsync5));
		return result;
	}

	private async Task UpdateAsync5()
	{
		try
		{
			await CancelOperationAsync(LocalizationService.GetString("Fixing"), VisualUtils.mainColor3);
			if (_name.GetFunc() == null)
			{
				if (_name.GetFunc2() == null)
				{
					await Task.Run((Action)RunAction2);
				}
				else
				{
					await _name.GetFunc2()();
				}
				await CancelOperationAsync(LocalizationService.GetString("FixedRestartPlease"), VisualUtils.mainColor);
				return;
			}
			string value = await _name.GetFunc()();
			_isEnabled = false;
			OnPropertyChanged("Possible");
			CommandManager.InvalidateRequerySuggested();
			await CancelOperationAsync(LocalizationService.GetString(value), VisualUtils.mainColor);
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception, flag: false);
			await CancelOperationAsync(LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
		}
	}

	private double CalculateValue()
	{
		return StatusOpacity;
	}

	private void SetStatusOpacity(double value)
	{
		StatusOpacity = value;
	}

	private void SetStatusColor(SolidColorBrush brush)
	{
		StatusColor = brush;
	}

	private void SetStatusText(string value)
	{
		StatusText = value;
	}

	private void ExecuteRunFix(object value)
	{
		RunFixAsync();
	}

	private bool CanExecuteRunFix(object value)
	{
		if (_name.GetFunc() != null)
		{
			return Possible;
		}
		return true;
	}

	private void RunAction2()
	{
		FixTask();
	}
}
