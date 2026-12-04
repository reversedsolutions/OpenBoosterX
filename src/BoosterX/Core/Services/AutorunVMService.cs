using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.UI;
using Microsoft.Win32.TaskScheduler;

namespace BoosterX.Core;

internal sealed class AutorunVMService : ObservableViewModelBase
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(3, 3);

	private static readonly ConcurrentDictionary<string, Lazy<Task<BitmapSource>>> _cache = new ConcurrentDictionary<string, Lazy<Task<BitmapSource>>>(StringComparer.OrdinalIgnoreCase);

	private Visibility _searchVisibility;

	private AutorunsTweakService _autorunsTweakService;

	private string _categoryHeader = string.Empty;

	public BitmapSource Icon2;

	private string _iconSource;

	private int _count;

	private bool? _newStatus;

	private bool _toDelete;

	private RelayCommand _changeToTaskCmd;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusForeground = VisualUtils.mainColor;

	private double _statusOpacity;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	public BoosterX.UI.FileMode Type { get; set; }

	public string CategoryTitle => Type switch
	{
		BoosterX.UI.FileMode.File => LocalizationService.GetString("Files"), 
		BoosterX.UI.FileMode.Task => LocalizationService.GetString("Tasks"), 
		BoosterX.UI.FileMode.Service => LocalizationService.GetString("Services"), 
		_ => LocalizationService.GetString("Registrys"), 
	};

	public string CategoryHeader
	{
		get
		{
			return _categoryHeader;
		}
		set
		{
			if (!(_categoryHeader == value))
			{
				_categoryHeader = value;
				OnPropertyChanged("CategoryHeader");
				OnPropertyChanged("CategoryHeaderVisibility");
			}
		}
	}

	public Visibility CategoryHeaderVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(CategoryHeader))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string NameClean => Name.StripGuidSuffix();

	public string Name { get; set; }

	public string ARPath { get; set; }

	public string Description { get; set; }

	public string Runs { get; set; }

	public Visibility SearchVisibility
	{
		get
		{
			return _searchVisibility;
		}
		set
		{
			if (_searchVisibility != value)
			{
				_searchVisibility = value;
				OnPropertyChanged("SearchVisibility");
			}
		}
	}

	public bool StartupApprovedDisabled { get; set; }

	public BitmapSource Icon
	{
		get
		{
			RunAction2();
			return Icon2;
		}
	}

	public string IconSource
	{
		set
		{
			_iconSource = value;
			Interlocked.Exchange(ref _count, 0);
		}
	}

	public bool? Status { get; set; }

	public Style StatusCheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: false, Status));

	public bool? NewStatus
	{
		get
		{
			return _newStatus;
		}
		set
		{
			bool num = !Status.HasValue;
			if (!Status.HasValue)
			{
				Status = value;
			}
			_newStatus = value;
			if (_newStatus.HasValue)
			{
				ToDelete = false;
			}
			OnPropertyChanged("NewStatus");
			OnPropertyChanged("HasChanges");
			OnPropertyChanged("Status");
			if (num)
			{
				OnPropertyChanged("StatusCheckBoxStyle");
			}
			RunAction3();
		}
	}

	public bool ToDelete
	{
		get
		{
			return _toDelete;
		}
		set
		{
			_toDelete = value;
			if (value)
			{
				NewStatus = null;
			}
			if (!_newStatus.HasValue && !value)
			{
				NewStatus = Status;
			}
			OnPropertyChanged("ToDelete");
		}
	}

	public bool HasChanges => NewStatus != Status;

	internal bool IsEnabled
	{
		get
		{
			if (!NewStatus.HasValue)
			{
				return LicenseStateStore.IsProActive();
			}
			return true;
		}
	}

	public Visibility ChangeToTaskVisibility
	{
		get
		{
			if (Type == BoosterX.UI.FileMode.Task)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public RelayCommand ChangeToTaskCmd => _changeToTaskCmd ?? (_changeToTaskCmd = new RelayCommand(ExecuteChangeToTaskCmd));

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

	public SolidColorBrush StatusForeground
	{
		get
		{
			return _statusForeground;
		}
		set
		{
			_statusForeground = value;
			OnPropertyChanged("StatusForeground");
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

	public AutorunVMService()
	{
		SetAutorunsTweakService(new AutorunsTweakService(this));
	}

	private AutorunsTweakService GetAutorunsTweakService()
	{
		return _autorunsTweakService;
	}

	private void SetAutorunsTweakService(AutorunsTweakService autorunsTweakService)
	{
		_autorunsTweakService = autorunsTweakService;
	}

	private void RunAction2()
	{
		if (Icon2 == null)
		{
			Icon2 = FileUtilsService.UpdateUi2();
		}
		if (Interlocked.CompareExchange(ref _count, 1, 0) == 0)
		{
			LoadIconAsync(_iconSource).ApplyTask(flag: false);
		}
	}

	private async System.Threading.Tasks.Task LoadIconAsync(string value)
	{
		string text = FormatText(value);
		if (string.IsNullOrWhiteSpace(text) || string.Equals(text, "%1", StringComparison.OrdinalIgnoreCase) || !File.Exists(text))
		{
			return;
		}
		try
		{
			Icon2 = (await _cache.GetOrAdd(text, (string value11) => new Lazy<Task<BitmapSource>>(async delegate
			{
				await _semaphore.WaitAsync();
				try
				{
					return Matches(value11) ? (await FileUtilsService.UpdateUiAsyncString(value11)) : (await FileUtilsService.UpdateUiAsync(value11));
				}
				finally
				{
					_semaphore.Release();
				}
			}, LazyThreadSafetyMode.ExecutionAndPublication)).Value) ?? FileUtilsService.UpdateUi2();
			OnPropertyChanged("Icon");
		}
		catch (Exception exception)
		{
			Icon2 = FileUtilsService.UpdateUi2();
			OnPropertyChanged("Icon");
			AppLogger.Error("[AutorunVM] LoadIconAsync failed to load autorun item icon", exception);
		}
	}

	private static string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			try
			{
				string path = Environment.ExpandEnvironmentVariables(value.Trim().Trim('"'));
				if (File.Exists(path))
				{
					return Path.GetFullPath(path);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AutorunVM] Failed to normalize autorun icon file path", exception);
			}
		}
		return WindowsPathHelper.FormatText(value);
	}

	private static bool Matches(string value)
	{
		string extension = Path.GetExtension(value);
		if (!string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".bmp", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(extension, ".gif", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void RunAction3()
	{
		if (!HasChanges)
		{
			RunAction6();
		}
		else
		{
			RunAction5();
		}
		RunAction4();
	}

	private void RunAction4()
	{
		UpdateStatusTextAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task UpdateStatusTextAsync()
	{
		try
		{
			await System.Threading.Tasks.Task.Run((Func<System.Threading.Tasks.Task>)UpdateAsync4);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AutorunVM] UpdateStatusTextAsync failed to update status display", exception);
		}
	}

	private void RunAction5()
	{
		AddTweakAsync().ApplyTask(flag: false);
	}

	private async System.Threading.Tasks.Task AddTweakAsync()
	{
		try
		{
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				bool flag = !NewStatus.HasValue;
				await UpdateAsync3();
				if (flag)
				{
					AutoRunsControllerService.RemoveEntry(this);
				}
				else
				{
					CleanupResources();
				}
			}
			else
			{
				TweakQueueManager.GetInstance().ComputeString(ARPath + Name, GetAutorunsTweakService2, GetText(), !NewStatus.HasValue, IsEnabled);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AutorunVM] AddTweakAsync failed to add autorun tweak to config", exception);
		}
	}

	public async System.Threading.Tasks.Task UpdateAsync3()
	{
		await System.Threading.Tasks.Task.Run((System.Action)RunAction7);
	}

	private void RunAction6()
	{
		TweakQueueManager.GetInstance().ValidateString<AutorunsTweakService>(ARPath + Name);
	}

	public string GetText()
	{
		string empty = string.Empty;
		if (!NewStatus.HasValue)
		{
			return "Delete";
		}
		return NewStatus.Value ? "Disable" : "Enable";
	}

	private void CleanupResources()
	{
		if (Name.IsNullOrEmptyOrLiteralNull() || ARPath.IsNullOrEmptyOrLiteralNull())
		{
			NewStatus = true;
		}
		if (Type == BoosterX.UI.FileMode.Registry)
		{
			Status = null;
			if (StartupApprovedDisabled)
			{
				StartupApprovedDisabled = false;
				NewStatus = false;
			}
			else if (ARPath.EndsWith("\\AutorunsDisabled"))
			{
				ARPath = ARPath.Replace("\\AutorunsDisabled", string.Empty);
				NewStatus = false;
			}
			else
			{
				if (!ARPath.EndsWith("\\"))
				{
					ARPath += "\\";
				}
				ARPath += "AutorunsDisabled";
				NewStatus = true;
			}
		}
		if (Type == BoosterX.UI.FileMode.File)
		{
			Status = null;
			if (StartupApprovedDisabled)
			{
				StartupApprovedDisabled = false;
				NewStatus = false;
			}
			else if (ARPath.EndsWith("\\AutorunsDisabled"))
			{
				ARPath = ARPath.Replace("\\AutorunsDisabled", string.Empty);
				NewStatus = false;
			}
			else
			{
				ARPath = Path.Combine(ARPath, "AutorunsDisabled");
				NewStatus = true;
			}
		}
		if (Type == BoosterX.UI.FileMode.Task)
		{
			Status = null;
			TaskService taskService = new TaskService();
			try
			{
				Microsoft.Win32.TaskScheduler.Task task = taskService.GetTask(ARPath);
				NewStatus = !task.Enabled;
				taskService.Dispose();
			}
			finally
			{
				((IDisposable)taskService).Dispose();
			}
		}
		if (Type == BoosterX.UI.FileMode.Service)
		{
			Status = null;
			NewStatus = SvchostService.CreateBooleanString(Name);
		}
		OnPropertyChanged("ARPath");
	}

	private void ChangeToTaskCmd2()
	{
		if (Type == BoosterX.UI.FileMode.Registry)
		{
			ProcessUtilsHelper.LaunchProcess3("reg delete \"" + ARPath + "\" /v \"" + Name + "\" /f");
		}
		else if (Type == BoosterX.UI.FileMode.File)
		{
			ProcessUtilsHelper.LaunchProcess3("del /f /Q \"" + ARPath + "\\" + Name + "\"");
		}
		else if (Type == BoosterX.UI.FileMode.Service)
		{
			ProcessUtilsHelper.LaunchProcess3("net stop " + Name + " & sc delete " + Name);
		}
	}

	public async System.Threading.Tasks.Task CancelOperationAsync(string value, SolidColorBrush brush)
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		if (!NavigationService.GetInstance().CreateBoolean(typeof(AutorunsPage)))
		{
			StatusForeground = brush;
			StatusText = value;
			StatusOpacity = 1.0;
			return;
		}
		try
		{
			while (!(StatusOpacity <= 0.0))
			{
				StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
				await System.Threading.Tasks.Task.Delay(10, token);
			}
			StatusForeground = brush;
			StatusText = value;
			while (StatusOpacity < 1.0)
			{
				StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
				await System.Threading.Tasks.Task.Delay(10, token);
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async System.Threading.Tasks.Task UpdateAsync4()
	{
		if (HasChanges)
		{
			if (NewStatus.HasValue)
			{
				if (!NewStatus.Value)
				{
					await CancelOperationAsync(LocalizationService.GetString("willbeenabled"), VisualUtils.redColor);
				}
				else
				{
					await CancelOperationAsync(LocalizationService.GetString("willbedisabled"), VisualUtils.mainColor);
				}
			}
			else if (!IsEnabled)
			{
				await CancelOperationAsync(LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
			}
			else
			{
				await CancelOperationAsync(LocalizationService.GetString("WillBeDeleted"), VisualUtils.mainColor);
			}
		}
		else if (Status.Value)
		{
			await CancelOperationAsync(LocalizationService.GetString("disabled"), VisualUtils.mainColor);
		}
		else
		{
			await CancelOperationAsync(LocalizationService.GetString("enabled"), VisualUtils.redColor);
		}
	}

	private AutorunsTweakService GetAutorunsTweakService2()
	{
		return GetAutorunsTweakService();
	}

	private void RunAction7()
	{
		GetAutorunsTweakService()?.RunAction(GetText());
	}

	private void ExecuteChangeToTaskCmd(object value)
	{
		TaskService taskService = new TaskService();
		try
		{
			TaskDefinition taskDefinition = taskService.NewTask();
			taskDefinition.RegistrationInfo.Description = " ";
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.Triggers.Add(new LogonTrigger());
			Dictionary<string, string> source = BoosterXStringExtensions.ParseExecutableCommandLine(Runs);
			taskDefinition.Actions.Add(new ExecAction(source.First().Key, source.First().Value));
			taskService.RootFolder.RegisterTaskDefinition(Name, taskDefinition);
		}
		finally
		{
			((IDisposable)taskService).Dispose();
		}
		ChangeToTaskCmd2();
		AutoRunsControllerService.ResolveAllAutorunsItem(enabled: true);
	}
}
