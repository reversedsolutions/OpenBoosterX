using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.CleanUp;

namespace BoosterX.Core;

internal abstract class CleanUpService : ObservableViewModelBase
{
	protected internal CleanUpService2 _cleanUpService2;

	protected internal bool _isEnabled;

	protected internal bool _toDelete;

	protected internal CancellationTokenSource _cts = new CancellationTokenSource();

	private SolidColorBrush _statusForeground;

	private double _statusOpacity;

	private string _status;

	public abstract string Name { get; set; }

	public abstract string Description { get; }

	public abstract bool IsPRO { get; }

	public bool ToDelete
	{
		get
		{
			return _toDelete;
		}
		set
		{
			if (!_isEnabled && _toDelete != value)
			{
				_toDelete = value;
				RunAction();
				OnPropertyChanged("ToDelete");
			}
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

	public string Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
			OnPropertyChanged("Status");
		}
	}

	public Visibility ProVisibility
	{
		get
		{
			if (!IsPRO)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	protected internal CleanUpService()
	{
		StatusOpacity = 0.0;
		_toDelete = false;
		_cleanUpService2 = new CleanUpService2();
	}

	protected internal abstract bool Validate();

	protected internal abstract object Compute();

	protected internal abstract Task UpdateAsync();

	protected virtual async void RunAction()
	{
		await Task.Run((Func<Task>)UpdateAsync5);
	}

	protected internal virtual Task UpdateAsync2()
	{
		return Task.CompletedTask;
	}

	public Task UpdateAsync3()
	{
		return UpdateAsync2();
	}

	public async Task UpdateAsync4()
	{
		AppLogger.Info($"[CleanUp][Apply] start; name={Name}; argument={Compute()}");
		await Task.Run((Action)RunAction2);
		await UpdateAsync();
		AppLogger.Info("[CleanUp][Apply] completed; name=" + Name);
	}

	public async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		await Task.Run(async delegate
		{
			if (!NavigationService.GetInstance().CreateBoolean(typeof(CleanupPage)))
			{
				StatusOpacity = 1.0;
				StatusForeground = brush;
				Status = value;
				return;
			}
			_cts.Cancel();
			_cts.Dispose();
			_cts = new CancellationTokenSource();
			CancellationToken token = _cts.Token;
			try
			{
				while (!(StatusOpacity <= 0.0))
				{
					StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
					await Task.Delay(10, token);
				}
				StatusForeground = brush;
				Status = value;
				while (StatusOpacity < 1.0)
				{
					StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
					await Task.Delay(10, token);
				}
			}
			catch
			{
			}
		});
	}

	private async Task UpdateAsync5()
	{
		string text = $"[CleanUp][Selection] start; name={Name}; to_delete={_toDelete}; ";
		object obj = Compute();
		object obj2;
		if (obj != null)
		{
			obj2 = obj.GetType().Name;
			if (obj2 != null)
			{
				goto IL_0068;
			}
		}
		obj2 = "null";
		goto IL_0068;
		IL_0068:
		AppLogger.Info(text + "type=" + (string)obj2);
		if (_toDelete)
		{
			if (Validate())
			{
				if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
				{
					_isEnabled = true;
					await UpdateAsyncString(LocalizationService.GetString("Cleaning"), VisualUtils.mainColor);
					await UpdateAsync4();
					_isEnabled = false;
					ToDelete = false;
					AppLogger.Info("[CleanUp][Selection] instant finished; name=" + Name);
					return;
				}
				await UpdateAsyncString(LocalizationService.GetString("willbecleaned"), VisualUtils.mainColor);
			}
			else if (IsPRO)
			{
				await UpdateAsyncString(LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
			}
			if (Validate() || IsPRO)
			{
				TweakQueueManager.GetInstance().ComputeString(Name, GetCleanUpService2, Compute(), IsPRO, Validate());
				AppLogger.Info($"[CleanUp][Selection] queued; name={Name}; is_pro={IsPRO}; add_to_config={Validate()}");
			}
		}
		else
		{
			await UpdateAsync2();
			TweakQueueManager.GetInstance().ContainsItemType(typeof(CleanUpService2), Name);
			AppLogger.Info("[CleanUp][Selection] deselected; name=" + Name);
		}
	}

	private CleanUpService2 GetCleanUpService2()
	{
		return _cleanUpService2;
	}

	private void RunAction2()
	{
		_cleanUpService2?.RunAction(Compute());
	}
}
