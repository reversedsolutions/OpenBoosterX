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

public sealed class PackagesModel : ObservableViewModelBase
{
	internal sealed class SubEntry
	{
		public PackagesModel PackagesModel;

		public List<ArchitectureIdModel> List;

		public int Count;
	}

	private bool _hasProblem;

	private bool _isBusy;

	private double _downloadProgress;

	private string _statusText = string.Empty;

	private string _progressText = string.Empty;

	public ObservableCollection<ArchitectureIdModel> Packages { get; } = new ObservableCollection<ArchitectureIdModel>();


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

	public string MinimumVersionText => string.Format(LocalizationService.GetString("VisualCppMinimumRequired"), GameReadyXHelper._version.ToString(2));

	public RelayCommand UpdateCommand { get; }

	public PackagesModel()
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
		StatusText = LocalizationService.GetString("VisualCppStatusChecking");
		ProgressText = string.Empty;
		DownloadProgress = 0.0;
		Dictionary<string, Version> dictionary = await Task.Run(() => GameReadyXHelper.GetDictionary2());
		List<CoreItem29> list = GameReadyXHelper.CreateCoreItem29();
		Packages.Clear();
		foreach (CoreItem29 item2 in list)
		{
			Version value;
			Version installedVersion = (dictionary.TryGetValue(item2.GetText(), out value) ? value : null);
			ArchitectureIdModel item = new ArchitectureIdModel(item2, GameReadyXHelper._version)
			{
				InstalledVersion = installedVersion
			};
			Packages.Add(item);
		}
		Update();
		StatusText = (HasProblem ? LocalizationService.GetString("VisualCppStatusNeedsUpdate") : LocalizationService.GetString("VisualCppStatusAllGood"));
	}

	private async Task LaunchProcessAsync()
	{
		SubEntry subEntry2 = new SubEntry
		{
			PackagesModel = this,
			List = Packages.Where((ArchitectureIdModel architectureId8) => architectureId8.NeedsUpdate && !string.IsNullOrEmpty(architectureId8.DownloadUrl)).ToList()
		};
		if (!ByteHelper.CreateBoolean(subEntry2.List))
		{
			return;
		}
		IsBusy = true;
		DownloadProgress = 0.0;
		ProgressText = string.Empty;
		StatusText = LocalizationService.GetString("VisualCppStatusPreparing");
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag = true;
		try
		{
			subEntry2.Count = 0;
			while (subEntry2.Count < subEntry2.List.Count)
			{
				SubEntry subEntry = subEntry2;
				ArchitectureIdModel architectureIdModel = subEntry.List[subEntry.Count];
				string text3 = Path.Combine(Path.GetTempPath(), $"BoosterX_VC_{architectureIdModel.ArchitectureId}_{Guid.NewGuid():N}.exe");
				text2 = architectureIdModel.ArchitectureDisplayName;
				try
				{
					StatusText = string.Format(LocalizationService.GetString("VisualCppStatusDownloading"), architectureIdModel.ArchitectureDisplayName);
					using (HttpService4 httpService = new HttpService4(architectureIdModel.DownloadUrl, text3))
					{
						httpService.Subscribe(delegate(long? value15, long count15P1)
						{
							double num = 0.0;
							if (value15.HasValue && value15.Value > 0L)
							{
								num = (double)count15P1 / (double)value15.Value;
							}
							else if (count15P1 > 0L)
							{
								num = 0.01;
							}
							subEntry.PackagesModel.DownloadProgress = Math.Min(100.0, ((double)subEntry.Count + num) / (double)subEntry.List.Count * 100.0);
							subEntry.PackagesModel.ProgressText = string.Format(LocalizationService.GetString("VisualCppProgressFormat"), subEntry.PackagesModel.DownloadProgress, architectureIdModel.ArchitectureDisplayName);
							return false;
						});
						await httpService.UpdateAsync();
					}
					StatusText = string.Format(LocalizationService.GetString("VisualCppStatusInstalling"), architectureIdModel.ArchitectureDisplayName);
					using (Process process = Process.Start(new ProcessStartInfo
					{
						FileName = text3,
						Arguments = "/install /quiet /norestart",
						UseShellExecute = false,
						CreateNoWindow = true
					}))
					{
						process?.WaitForExit();
						if (process != null && process.ExitCode != 0)
						{
							flag = false;
							text = string.Format(LocalizationService.GetString("VisualCppStatusFailedWithCode"), architectureIdModel.ArchitectureDisplayName, process.ExitCode);
							break;
						}
					}
					DownloadProgress = Math.Min(100.0, ((double)subEntry.Count + 1.0) / (double)subEntry.List.Count * 100.0);
					ProgressText = string.Format(LocalizationService.GetString("VisualCppProgressFormat"), DownloadProgress, architectureIdModel.ArchitectureDisplayName);
					goto IL_0362;
				}
				finally
				{
					try
					{
						if (File.Exists(text3))
						{
							File.Delete(text3);
						}
					}
					catch
					{
					}
				}
				IL_0362:
				if (!flag)
				{
					break;
				}
				subEntry2.Count++;
			}
			if (flag)
			{
				StatusText = LocalizationService.GetString("VisualCppStatusCompleted");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			string arg = (string.IsNullOrWhiteSpace(text2) ? LocalizationService.GetString("VisualCppTitle") : text2);
			text = string.Format(LocalizationService.GetString("VisualCppStatusFailed"), arg, ex.Message);
		}
		finally
		{
			IsBusy = false;
			ProgressText = string.Empty;
			StatusText = LocalizationService.GetString("VisualCppStatusRechecking");
			await ResetStateAsync();
			if (!flag && !string.IsNullOrEmpty(text))
			{
				StatusText = text;
			}
		}
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (ArchitectureIdModel newItem in e.NewItems)
			{
				newItem.PropertyChanged += OnPropertyChanged;
			}
		}
		if (e.OldItems != null)
		{
			foreach (ArchitectureIdModel oldItem in e.OldItems)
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
		HasProblem = Packages.Any((ArchitectureIdModel architectureId9) => architectureId9.NeedsUpdate);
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
}
