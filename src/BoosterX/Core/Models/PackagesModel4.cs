using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;

namespace BoosterX.Core;

public sealed class PackagesModel4 : ObservableViewModelBase
{
	private bool _hasProblem;

	private bool _isBusy;

	private double _downloadProgress;

	private string _statusText = string.Empty;

	private string _progressText = string.Empty;

	public ObservableCollection<ArchitectureIdModel2> Packages { get; } = new ObservableCollection<ArchitectureIdModel2>();

	public bool HasProblem
	{
		get
		{
			return _hasProblem;
		}
		set
		{
			SetProperty(ref _hasProblem, value, "HasProblem", delegate
			{
				CommandManager.InvalidateRequerySuggested();
			}, new string[1] { "UpdateButtonVisibility" });
		}
	}

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			SetProperty(ref _isBusy, value, "IsBusy", delegate
			{
				CommandManager.InvalidateRequerySuggested();
			}, new string[2] { "ProgressVisibility", "UpdateButtonVisibility" });
		}
	}

	public double DownloadProgress
	{
		get
		{
			return _downloadProgress;
		}
		set
		{
			SetProperty(ref _downloadProgress, value, "DownloadProgress", null, Array.Empty<string>());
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
			SetProperty(ref _statusText, value, "StatusText", null, Array.Empty<string>());
		}
	}

	public string ProgressText
	{
		get
		{
			return _progressText;
		}
		set
		{
			SetProperty(ref _progressText, value, "ProgressText", null, Array.Empty<string>());
		}
	}

	public Visibility ProgressVisibility
	{
		get
		{
			if (!IsBusy)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility UpdateButtonVisibility
	{
		get
		{
			if (!IsBusy && HasProblem)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string MinimumVersionText => string.Format(LocalizationService.GetString("DirectXMinimumRequired"), GameReadyXHelper._version2.ToString(4));

	public RelayCommand UpdateCommand { get; }

	public PackagesModel4()
	{
		Packages.CollectionChanged += OnNotifyCollectionChanged;
		UpdateCommand = new RelayCommand(RunAction2, CanExecuteUpdate);
	}

	public Task UpdateAsync3()
	{
		return ResetStateAsync();
	}

	public async Task ResetStateAsync()
	{
		StatusText = LocalizationService.GetString("DirectXStatusChecking");
		ProgressText = string.Empty;
		DownloadProgress = 0.0;
		Dictionary<string, Version> dictionary = await Task.Run(() => GameReadyXHelper.GetDictionary());
		List<CoreController3> coreController = GameReadyXHelper.GetCoreController3();
		Packages.Clear();
		foreach (CoreController3 item2 in coreController)
		{
			Version value;
			Version installedVersion = (dictionary.TryGetValue(item2.GetText(), out value) ? value : null);
			ArchitectureIdModel2 item = new ArchitectureIdModel2(item2, GameReadyXHelper._version2)
			{
				InstalledVersion = installedVersion
			};
			Packages.Add(item);
		}
		Update();
		StatusText = (HasProblem ? LocalizationService.GetString("DirectXStatusNeedsUpdate") : LocalizationService.GetString("DirectXStatusAllGood"));
	}

	private async Task LaunchProcessAsync()
	{
		if (!ByteHelper.CreateBoolean(Packages.Where((ArchitectureIdModel2 architectureId10) => architectureId10.NeedsUpdate && !string.IsNullOrEmpty(architectureId10.DownloadUrl)).ToList()))
		{
			return;
		}
		IsBusy = true;
		DownloadProgress = 0.0;
		ProgressText = string.Empty;
		StatusText = LocalizationService.GetString("DirectXStatusPreparing");
		string text = string.Empty;
		bool flag = true;
		string text2 = Path.Combine(Path.GetTempPath(), $"BoosterX_DX_{Guid.NewGuid():N}.exe");
		string text3 = Path.Combine(Path.GetTempPath(), $"BoosterX_DX_{Guid.NewGuid():N}");
		try
		{
			StatusText = string.Format(LocalizationService.GetString("DirectXStatusDownloading"), LocalizationService.GetString("DirectXTitle"));
			using (HttpService4 httpService = new HttpService4("https://download.microsoft.com/download/8/4/a/84a35bf1-dafe-4ae8-82af-ad2ae20b6b14/directx_Jun2010_redist.exe", text2))
			{
				httpService.Subscribe(IsValidInt64);
				await httpService.UpdateAsync();
			}
			StatusText = string.Format(LocalizationService.GetString("DirectXStatusInstalling"), LocalizationService.GetString("DirectXTitle"));
			Directory.CreateDirectory(text3);
			using (Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text2,
				Arguments = "/Q /T:\"" + text3 + "\"",
				UseShellExecute = false,
				CreateNoWindow = true
			}))
			{
				process?.WaitForExit();
				if (process != null && process.ExitCode != 0)
				{
					flag = false;
					text = string.Format(LocalizationService.GetString("DirectXStatusFailedWithCode"), LocalizationService.GetString("DirectXTitle"), process.ExitCode);
				}
			}
			if (flag)
			{
				string text4 = Path.Combine(text3, "DXSETUP.exe");
				if (!File.Exists(text4))
				{
					flag = false;
					text = string.Format(LocalizationService.GetString("DirectXStatusFailed"), LocalizationService.GetString("DirectXTitle"), "DXSETUP.exe not found");
				}
				else
				{
					using Process process2 = Process.Start(new ProcessStartInfo
					{
						FileName = text4,
						Arguments = "/silent",
						UseShellExecute = false,
						CreateNoWindow = true
					});
					process2?.WaitForExit();
					if (process2 != null && process2.ExitCode != 0)
					{
						flag = false;
						text = string.Format(LocalizationService.GetString("DirectXStatusFailedWithCode"), LocalizationService.GetString("DirectXTitle"), process2.ExitCode);
					}
				}
			}
			if (flag)
			{
				DownloadProgress = 100.0;
				ProgressText = string.Format(LocalizationService.GetString("DirectXProgressFormat"), DownloadProgress, LocalizationService.GetString("DirectXTitle"));
				StatusText = LocalizationService.GetString("DirectXStatusCompleted");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			text = string.Format(LocalizationService.GetString("DirectXStatusFailed"), LocalizationService.GetString("DirectXTitle"), ex.Message);
		}
		finally
		{
			IsBusy = false;
			ProgressText = string.Empty;
			StatusText = LocalizationService.GetString("DirectXStatusRechecking");
			await ResetStateAsync();
			if (!flag && !string.IsNullOrEmpty(text))
			{
				StatusText = text;
			}
			try
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
			}
			catch
			{
			}
			try
			{
				if (Directory.Exists(text3))
				{
					Directory.Delete(text3, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (ArchitectureIdModel2 newItem in e.NewItems)
			{
				newItem.PropertyChanged += OnPropertyChanged;
			}
		}
		if (e.OldItems != null)
		{
			foreach (ArchitectureIdModel2 oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= OnPropertyChanged;
			}
		}
		Update();
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "InstalledVersion")
		{
			Update();
		}
	}

	private void Update()
	{
		HasProblem = Packages.Any((ArchitectureIdModel2 architectureId11) => architectureId11.NeedsUpdate);
	}

	private async void RunAction2(object value)
	{
		await LaunchProcessAsync();
	}

	private bool CanExecuteUpdate(object value)
	{
		if (!IsBusy)
		{
			return HasProblem;
		}
		return false;
	}

	private bool IsValidInt64(long? value, long count)
	{
		double num = 0.0;
		if (value.HasValue && value.Value > 0L)
		{
			num = (double)count / (double)value.Value;
		}
		else if (count > 0L)
		{
			num = 0.01;
		}
		DownloadProgress = Math.Min(100.0, num * 100.0);
		ProgressText = string.Format(LocalizationService.GetString("DirectXProgressFormat"), DownloadProgress, LocalizationService.GetString("DirectXTitle"));
		return false;
	}
}
