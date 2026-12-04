using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Xml.Linq;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Debloat;

namespace BoosterX.Modules.Tweaking;

internal sealed class DebloatService : ObservableViewModelBase
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(3, 3);

	private static readonly ConcurrentDictionary<string, Lazy<Task<BitmapSource>>> _cache = new ConcurrentDictionary<string, Lazy<Task<BitmapSource>>>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, Lazy<Task<double>>> _cache2 = new ConcurrentDictionary<string, Lazy<Task<double>>>(StringComparer.OrdinalIgnoreCase);

	private readonly SemaphoreSlim _semaphore2 = new SemaphoreSlim(1, 1);

	private int _appxLocation;

	private int _count;

	private string _appxLocation2;

	private BitmapSource _appxIcon;

	private bool _isEnabled;

	private bool _flag;

	private SolidColorBrush _statusForeground = Brushes.Gray;

	private double _statusOpacity = 1.0;

	private string _status = "0 MB";

	private CancellationTokenSource _cts = new CancellationTokenSource();

	public AppxService _appxDebloatTweak { get; set; }

	public string AppxFriendlyName { get; set; }

	public string AppxPackageName { get; set; }

	public bool IsNonRemovable { get; set; }

	public string AppxLocation
	{
		get
		{
			return _appxLocation2;
		}
		set
		{
			_appxLocation2 = value;
			Interlocked.Exchange(ref _appxLocation, 0);
			AppxIcon = null;
			OnPropertyChanged("AppxLocation");
		}
	}

	public string AppxFullName { get; set; }

	public BitmapSource AppxIcon
	{
		get
		{
			RunAction4();
			return _appxIcon;
		}
		set
		{
			_appxIcon = value;
			OnPropertyChanged("AppxIcon");
		}
	}

	public bool ToDelete
	{
		get
		{
			return GetFlag();
		}
		set
		{
			if (!_isEnabled)
			{
				SetFlag(value);
				OnPropertyChanged("ToDelete");
				RunAction3();
			}
		}
	}

	public SolidColorBrush StatusForeground
	{
		get
		{
			RunAction5();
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
			RunAction5();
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
			RunAction5();
			return _status;
		}
		set
		{
			_status = value;
			OnPropertyChanged("Status");
		}
	}

	private void RunAction2()
	{
		RunAction4();
	}

	private async Task UpdateAsync3()
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(AppxLocation) && Directory.Exists(AppxLocation))
			{
				string key = AppxLocation.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
				BitmapSource bitmapSource = await _cache.GetOrAdd(key, CreateLazy).Value;
				await UpdateUiAsync(delegate
				{
					AppxIcon = bitmapSource;
				});
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Debloat] Failed to load icon for " + AppxPackageName, exception);
		}
	}

	private async Task<BitmapSource> RunSynchronizedAsync(string value)
	{
		await _semaphore.WaitAsync();
		try
		{
			string text = ProcessUtilsHelper.FormatText4(value);
			if (!string.IsNullOrWhiteSpace(text) && !File.Exists(text))
			{
				string text2 = text.Split('\\').Last().Split('.')
					.First();
				text = ByteHelper.Compute2(Directory.GetFiles(value, text2 + "*.png", SearchOption.AllDirectories));
			}
			if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
			{
				return await FileUtilsService.UpdateUiAsyncString(text);
			}
			string value2 = FormatText(value);
			if (string.IsNullOrWhiteSpace(value2))
			{
				return null;
			}
			return await FileUtilsService.UpdateUiAsync(value2);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private string FormatText(string value)
	{
		try
		{
			string text = Path.Combine(value, "AppxManifest.xml");
			if (!File.Exists(text))
			{
				return null;
			}
			string text2 = XDocument.Load(text).Descendants().Where((XElement xElement9) => string.Equals(xElement9.Name.LocalName, "Application", StringComparison.OrdinalIgnoreCase))
				.Select((XElement xElement10) => (string)xElement10.Attribute("Executable"))
				.FirstOrDefault((string value11) => !string.IsNullOrWhiteSpace(value11));
			if (string.IsNullOrWhiteSpace(text2))
			{
				return null;
			}
			string text3 = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string fullPath = Path.GetFullPath(Path.Combine(text3, text2));
			return (fullPath.StartsWith(text3 + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath)) ? fullPath : null;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Debloat] Failed to resolve executable icon fallback for " + AppxPackageName, exception);
			return null;
		}
	}

	private bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private void RunAction3()
	{
		RunSynchronizedAsync2();
	}

	private async Task RunSynchronizedAsync2()
	{
		await _semaphore2.WaitAsync();
		try
		{
			if (!ToDelete)
			{
				await UpdateAsync5();
				TweakQueueManager.GetInstance().ContainsItemType(typeof(AppxService), AppxFullName);
				return;
			}
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				try
				{
					_isEnabled = true;
					await CancelOperationAsync(LocalizationService.GetString("Cleaning"), VisualUtils.mainColor);
					await UpdateAsync4();
					WinUwpAppsModelsModelHandler.UpdateUi(this);
					return;
				}
				finally
				{
					_isEnabled = false;
				}
			}
			await CancelOperationAsync(LocalizationService.GetString("willbedeleted"), VisualUtils.mainColor);
			TweakQueueManager.GetInstance().ComputeString(AppxFullName, CreateAppxService, string.Empty, flag3: false, flag4: true);
		}
		catch
		{
		}
		finally
		{
			_semaphore2.Release();
		}
	}

	public async Task UpdateAsync4()
	{
		await Task.Run((Action)RunAction6);
	}

	public async Task CancelOperationAsync(string value, SolidColorBrush brush)
	{
		if (!NavigationService.GetInstance().CreateBoolean(typeof(DebloatPage)))
		{
			await UpdateUiAsync(delegate
			{
				_statusOpacity = 1.0;
				_statusForeground = brush;
				_status = value;
			});
			return;
		}
		_cts.Cancel();
		_cts.Dispose();
		_cts = new CancellationTokenSource();
		CancellationToken cancellationToken = _cts.Token;
		try
		{
			await UpdateUiAsyncTask(async delegate
			{
				while (!(StatusOpacity <= 0.0))
				{
					StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
					await Task.Delay(10, cancellationToken);
				}
				StatusForeground = brush;
				Status = value;
				while (StatusOpacity < 1.0)
				{
					StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
					await Task.Delay(10, cancellationToken);
				}
			});
		}
		catch
		{
		}
	}

	private static Task UpdateUiAsync(Action callback)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || dispatcher.CheckAccess())
		{
			callback();
			return Task.CompletedTask;
		}
		return dispatcher.InvokeAsync(callback).Task;
	}

	private static Task UpdateUiAsyncTask(Func<Task> selector)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || dispatcher.CheckAccess())
		{
			return selector();
		}
		return dispatcher.InvokeAsync(selector).Task.Unwrap();
	}

	private void RunAction4()
	{
		if (Interlocked.CompareExchange(ref _appxLocation, 1, 0) == 0)
		{
			UpdateAsync3();
		}
	}

	private void RunAction5()
	{
		if (Interlocked.CompareExchange(ref _count, 1, 0) == 0)
		{
			UpdateAsync5();
		}
	}

	private AppxService CreateAppxService()
	{
		return _appxDebloatTweak ?? (_appxDebloatTweak = new AppxService(this));
	}

	private async Task UpdateAsync5()
	{
		try
		{
			if (ToDelete)
			{
				return;
			}
			await CancelOperationAsync(LocalizationService.GetString("Calculating"), VisualUtils.mainColor);
			string key = AppxLocation?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) ?? string.Empty;
			double value13 = await _cache2.GetOrAdd(key, (string value12) => new Lazy<Task<double>>(() => Task.Run(() => (!string.IsNullOrWhiteSpace(value12) && Directory.Exists(value12)) ? ProcessUtilsHelper.CalculateValueString(value12) : 0.0), LazyThreadSafetyMode.ExecutionAndPublication)).Value;
			if (!ToDelete)
			{
				await CancelOperationAsync(Math.Round(Convert.ToDouble(value13), 2) + " MB", Brushes.Gray);
			}
		}
		catch
		{
		}
	}

	private Lazy<Task<BitmapSource>> CreateLazy(string value)
	{
		return new Lazy<Task<BitmapSource>>(() => RunSynchronizedAsync(value), LazyThreadSafetyMode.ExecutionAndPublication);
	}

	private void RunAction6()
	{
		CreateAppxService()?.RunAction(string.Empty);
	}
}
