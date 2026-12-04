using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Common.Utils.GameFinder;
using BoosterX.UI;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessesModel : ObservableViewModelBase
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public ProcessesModel ProcessesModel;

		public HashSet<string> _set;

		public List<ProcessPathModel2> List;

		internal bool ContainsItem(ProcessPathModel2 processPathMod2)
		{
			return !_set.Contains(processPathMod2.ExeName);
		}

		internal void ResetState()
		{
			ProcessesModel.FoundGames.Clear();
			foreach (ProcessPathModel2 item in List)
			{
				ProcessesModel.FoundGames.Add(item);
			}
		}
	}

	private readonly ProcessXRegistryStorageService __value;

	private readonly IRegistry4 _registry4;

	private readonly CoreItem25 _coreItem25 = new CoreItem25();

	private List<ProfileModel2> _list;

	private readonly ICoreItem34Provider _coreItem34Provider = CoreItem34Manager.GetInstance();

	private readonly IBoosterXService _boosterXService = RegistryHiveHandler2.BoosterXService;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private DisplayNameModel2 _selectedProcess;

	private bool _isAddProcessVisible;

	private bool _isVisible;

	private FoundGamesMode _addMode;

	private string _manualExeNameOrPath = LocalizationService.GetString("ManualExePlaceholder");

	private bool _isEnabled;

	public ObservableCollection<DisplayNameModel2> Processes { get; }

	public ObservableCollection<ProcessPathModel2> RunningProcesses { get; }

	public ObservableCollection<ProcessPathModel2> FoundGames { get; }

	public DisplayNameModel2 SelectedProcess
	{
		get
		{
			return _selectedProcess;
		}
		set
		{
			SetProperty(ref _selectedProcess, value, "SelectedProcess", null, Array.Empty<string>());
		}
	}

	public bool HasProcesses => Processes.Count > 0;

	public bool IsAddProcessVisible
	{
		get
		{
			return _isAddProcessVisible;
		}
		set
		{
			SetProperty(ref _isAddProcessVisible, value, "IsAddProcessVisible", null, Array.Empty<string>());
		}
	}

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetProperty(ref _isVisible, value, "IsVisible", null, Array.Empty<string>());
		}
	}

	public FoundGamesMode AddMode
	{
		get
		{
			return _addMode;
		}
		set
		{
			SetProperty(ref _addMode, value, "AddMode", null, Array.Empty<string>());
		}
	}

	public string ManualExeNameOrPath
	{
		get
		{
			return _manualExeNameOrPath;
		}
		set
		{
			SetProperty(ref _manualExeNameOrPath, value, "ManualExeNameOrPath", delegate
			{
				CommandManager.InvalidateRequerySuggested();
			}, Array.Empty<string>());
		}
	}

	public RelayCommand ShowAddProcessCommand { get; }

	public RelayCommand CloseAddProcessCommand { get; }

	public RelayCommand RefreshRunningCommand { get; }

	public RelayCommand DeleteProcessCommand { get; }

	public RelayCommand SetAddModeCommand { get; }

	public RelayCommand AddManualCommand { get; }

	public RelayCommand ChooseManually { get; }

	public RelayCommand RefreshGamesCommand { get; }

	public RelayCommand RefreshAllCommand { get; }

	public ProcessesModel()
	{
		__value = AppSettings.ProcessX;
		_registry4 = new RegistryService5();
		Processes = new ObservableCollection<DisplayNameModel2>();
		Processes.CollectionChanged += OnNotifyCollectionChanged;
		RunningProcesses = new ObservableCollection<ProcessPathModel2>();
		FoundGames = new ObservableCollection<ProcessPathModel2>();
		ShowAddProcessCommand = new RelayCommand(ExecuteShowAddProcess);
		CloseAddProcessCommand = new RelayCommand(ExecuteCloseAddProcess);
		SetAddModeCommand = new RelayCommand(ExecuteSetAddMode);
		DeleteProcessCommand = new RelayCommand(RunAction5, (object value25) => value25 is DisplayNameModel2);
		AddManualCommand = new RelayCommand(ExecuteAddManual, CanExecuteAddManual);
		ChooseManually = new RelayCommand(ExecuteChooseManually);
		RefreshAllCommand = new RelayCommand(ExecuteRefreshAll);
		SetSelectedProcess2();
	}

	public void SetSelectedProcess(ProcessPathModel2 processPathModel2)
	{
		if (processPathModel2 == null)
		{
			return;
		}
		string text = FormatTextString(processPathModel2.ExeName);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		if (ContainsItem(text))
		{
			processPathModel2.IsAdded = true;
			return;
		}
		if (string.IsNullOrWhiteSpace(processPathModel2.Name))
		{
			processPathModel2.Name = FormatText(text);
		}
		processPathModel2.ExeName = text;
		if (Processes.Any((DisplayNameModel2 displayNameMod22) => displayNameMod22.DisplayName.Equals(text, StringComparison.OrdinalIgnoreCase)))
		{
			processPathModel2.IsAdded = true;
			return;
		}
		ExeNameModel exeNameModel = new ExeNameModel(processPathModel2.ExeName, processPathModel2.ProcessType);
		exeNameModel.ExeName = processPathModel2.ExeName;
		exeNameModel.ApplyAppMode(processPathModel2.ProcessType);
		exeNameModel.ExecutablePath = processPathModel2.ProcessPath;
		if (processPathModel2.ProcessType == AppMode.Game && !string.IsNullOrWhiteSpace(processPathModel2.Name))
		{
			exeNameModel.RunAction(processPathModel2.Name);
		}
		DisplayNameModel2 displayNameModel = new DisplayNameModel2(exeNameModel, _registry4);
		Processes.Add(displayNameModel);
		SelectedProcess = displayNameModel;
		processPathModel2.IsAdded = true;
		CloseAddProcess();
	}

	private void SetSelectedProcess2()
	{
		Processes.Clear();
		foreach (ExeNameModel item in __value.GetExeNameModel())
		{
			Processes.Add(new DisplayNameModel2(item, _registry4));
		}
		if (Processes.Count > 0)
		{
			SelectedProcess = Processes.First();
		}
		OnPropertyChanged("HasProcesses");
	}

	private void RunAction2()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		await Task.Run((Func<Task>)UpdateUiAsync2);
	}

	private void RunAction3()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync()
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.ProcessesModel = this;
		if (!(await _semaphore.WaitAsync(0)))
		{
			return;
		}
		try
		{
			closure0._set = new HashSet<string>(Processes.Select((DisplayNameModel2 displayNameMod30) => displayNameMod30.ExeName), StringComparer.OrdinalIgnoreCase);
			List<ProcessPathModel2> source = (await Task.Run((Func<List<ProcessPathModel2>>)ReadFile)).OrderBy((ProcessPathModel2 processPathMod31) => processPathMod31.Name, StringComparer.OrdinalIgnoreCase).ToList();
			closure0.List = source.Where((ProcessPathModel2 processPathMod2) => !closure0._set.Contains(processPathMod2.ExeName)).GroupBy((ProcessPathModel2 processPathMod32) => processPathMod32.ExeName, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, ProcessPathModel2> grouping33) => grouping33.First())
				.ToList();
			Dispatcher dispatcher = Application.Current?.Dispatcher;
			if (dispatcher != null && !dispatcher.CheckAccess())
			{
				dispatcher.Invoke(delegate
				{
					closure0.ProcessesModel.FoundGames.Clear();
					foreach (ProcessPathModel2 item in closure0.List)
					{
						closure0.ProcessesModel.FoundGames.Add(item);
					}
				});
			}
			else
			{
				closure0.ResetState();
			}
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private void RunAction4()
	{
		RunAction2();
		RunAction3();
	}

	private void AddManual()
	{
		if (TryGetValue(out var text, out var text2) && !ContainsItem(text) && !Processes.Any((DisplayNameModel2 displayNameMod37) => displayNameMod37.DisplayName.Equals(text, StringComparison.OrdinalIgnoreCase)))
		{
			ProcessPathModel2 selectedProcess = new ProcessPathModel2(SetSelectedProcess, AppMode.App)
			{
				Name = FormatText(text),
				ExeName = text,
				ProcessPath = text2,
				FoundIn = LocalizationService.GetString("ProcessX_SourceManual")
			};
			SetSelectedProcess(selectedProcess);
			SetManualExeNameOrPath();
		}
	}

	private void ChooseManually2()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Executable files (*.exe)|*.exe",
			DefaultExt = ".exe",
			CheckFileExists = true,
			CheckPathExists = true,
			Title = LocalizationService.GetString("ProcessX_ManualDialogTitle")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			ManualExeNameOrPath = openFileDialog.FileName;
			AddManual();
		}
	}

	private bool Validate2()
	{
		string value;
		string text;
		return TryGetValue(out value, out text);
	}

	private static string FormatText(string value)
	{
		value = FormatTextString(value);
		if (value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return value.Substring(0, value.Length - 4);
		}
		return value;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim().Trim('"');
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			value += ".exe";
		}
		return value;
	}

	private bool TryGetValue(out string value, out string text)
	{
		value = string.Empty;
		text = string.Empty;
		if (!string.IsNullOrWhiteSpace(ManualExeNameOrPath) && !string.Equals(ManualExeNameOrPath, LocalizationService.GetString("ManualExePlaceholder"), StringComparison.Ordinal))
		{
			string text2 = ManualExeNameOrPath.Trim().Trim('"');
			if (string.IsNullOrWhiteSpace(text2))
			{
				return false;
			}
			if (ValidateString(text2))
			{
				text = text2;
				value = Path.GetFileName(text2);
			}
			else
			{
				value = text2;
			}
			value = FormatTextString(value);
			return !string.IsNullOrWhiteSpace(value);
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		if (!Path.IsPathRooted(value))
		{
			return value.IndexOfAny(new char[2] { '\\', '/' }) >= 0;
		}
		return true;
	}

	private static bool ContainsItem(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim().Trim('"');
		string item = (text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? text.Substring(0, text.Length - 4) : text);
		if (BoosterXService._set2.Contains(text.ToLower()) || BoosterXService._set2.Contains(text.ToLower()))
		{
			return false;
		}
		if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault() && LicenseStateStore.IsProActive())
		{
			return false;
		}
		if (!BoosterXService._set.Contains(text))
		{
			return BoosterXService._set.Contains(item);
		}
		return true;
	}

	private void SetManualExeNameOrPath()
	{
		ManualExeNameOrPath = LocalizationService.GetString("ManualExePlaceholder");
	}

	private void SetSelectedProcessDisplayNameModel2(DisplayNameModel2 displayNameModel2)
	{
		if (displayNameModel2 != null)
		{
			displayNameModel2.RunAction3();
			Processes.Remove(displayNameModel2);
			SelectedProcess = Processes.FirstOrDefault();
		}
	}

	private void ShowAddProcess()
	{
		IsAddProcessVisible = true;
		SetManualExeNameOrPath();
		RunAction2();
		RunAction3();
	}

	private void CloseAddProcess()
	{
		IsAddProcessVisible = false;
	}

	private void SetAddMode(object value)
	{
		FoundGamesMode foundGamesMode = AddMode;
		FoundGamesMode result;
		if (value is FoundGamesMode foundGamesMode2)
		{
			foundGamesMode = foundGamesMode2;
		}
		else if (value is string value2 && Enum.TryParse<FoundGamesMode>(value2, out result))
		{
			foundGamesMode = result;
		}
		if (foundGamesMode != AddMode)
		{
			AddMode = foundGamesMode;
		}
	}

	private List<ProcessPathModel2> ReadFile()
	{
		List<ProcessPathModel2> list = new List<ProcessPathModel2>();
		IReadOnlyList<ProfileModel2> profileModel236 = GetProfileModel2();
		if (profileModel236.Count == 0)
		{
			return list;
		}
		try
		{
			PathModel5[] item = new IBoosterXServiceEntry(_coreItem34Provider, _boosterXService, NullLogger<IBoosterXServiceEntry>.Instance).GetOneOf().ResolveValueTuple().Item1;
			foreach (PathModel5 pathModel in item)
			{
				list.AddRange(ResolveProcessPathModel2(pathModel.Name, pathModel.Path.GetText(), "Steam", profileModel236));
			}
		}
		catch
		{
		}
		try
		{
			PathModel2[] item2 = new IBoosterXServiceEqualityComparerHandler(_boosterXService, _coreItem34Provider).GetOneOf().ResolveValueTuple().Item1;
			foreach (PathModel2 pathModel2 in item2)
			{
				list.AddRange(ResolveProcessPathModel2(pathModel2.Name, pathModel2.Path.GetText(), "GOG", profileModel236));
			}
		}
		catch
		{
		}
		try
		{
			DisplayNameModel14[] item3 = new BoosterX.Modules.Common.Utils.GameFinder.SystemJsonService(_boosterXService, _coreItem34Provider).GetOneOf().ResolveValueTuple().Item1;
			foreach (DisplayNameModel14 displayNameModel in item3)
			{
				list.AddRange(ResolveProcessPathModel2(displayNameModel.DisplayName, displayNameModel.InstallLocation.GetText(), "Epic Games", profileModel236));
			}
		}
		catch
		{
		}
		try
		{
			IdModel4[] item4 = new LocalContentService(_coreItem34Provider).GetOneOf().ResolveValueTuple().Item1;
			foreach (IdModel4 idModel in item4)
			{
				list.AddRange(ResolveProcessPathModel2(idModel.Id.Value, idModel.GetAbsolutePath().GetText(), "Origin", profileModel236));
			}
		}
		catch
		{
		}
		try
		{
			DisplayNameModel4[] item5 = new XmlService5(_coreItem34Provider).GetOneOf().ResolveValueTuple().Item1;
			foreach (DisplayNameModel4 displayNameModel2 in item5)
			{
				list.AddRange(ResolveProcessPathModel2(displayNameModel2.DisplayName, displayNameModel2.Path.GetText(), "Xbox", profileModel236));
			}
		}
		catch
		{
		}
		try
		{
			List<ProcessPathModel2> list2 = new List<ProcessPathModel2>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<ParentModel> list3;
			if (File.Exists("C:\\ProgramData\\Riot Games\\RiotClientInstalls.json"))
			{
				ParentModel parentModel = JObject.CreateString(File.ReadAllText("C:\\ProgramData\\Riot Games\\RiotClientInstalls.json"))["associated_client"];
				if (parentModel != null)
				{
					list3 = parentModel.CreateItemRecord().ToList();
					if (list3 != null)
					{
						goto IL_0281;
					}
				}
				list3 = new List<ParentModel>();
				goto IL_0281;
			}
			goto IL_03b2;
			IL_0281:
			foreach (ParentModel item6 in list3)
			{
				string text2 = item6.ToString().Split('"')[1].Replace('/', '\\');
				if (string.IsNullOrWhiteSpace(text2) || !Directory.Exists(text2))
				{
					continue;
				}
				string[] files;
				try
				{
					files = Directory.GetFiles(text2, "*.exe", SearchOption.AllDirectories);
				}
				catch
				{
					continue;
				}
				string[] array = files;
				foreach (string text3 in array)
				{
					string text = Path.GetFileName(text3);
					if (hashSet.Add(text))
					{
						ProfileModel2 profileModel237 = profileModel236.FirstOrDefault((ProfileModel2 profileModel235) => string.Equals(profileModel235.Exe, text, StringComparison.OrdinalIgnoreCase));
						if (profileModel237 != null)
						{
							list2.Add(new ProcessPathModel2(SetSelectedProcess, AppMode.Game)
							{
								ProcessPath = text3,
								Name = profileModel237.Profile,
								ExeName = FormatTextString(text),
								FoundIn = "Riot Games"
							});
						}
					}
				}
			}
			goto IL_03b2;
			IL_03b2:
			list.AddRange(list2);
		}
		catch
		{
		}
		return list;
	}

	private IEnumerable<ProcessPathModel2> ResolveProcessPathModel2(string value, string text, string text2, IReadOnlyList<ProfileModel2> items)
	{
		if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(text))
		{
			yield break;
		}
		IReadOnlyList<BoosterX.Core.ExeNameModel> readOnlyList = ExeNameModelHelper.ResolveExeNameModel(value, text, items);
		foreach (BoosterX.Core.ExeNameModel item in readOnlyList)
		{
			yield return new ProcessPathModel2(SetSelectedProcess, AppMode.Game)
			{
				ProcessPath = item.GetText(),
				Name = value,
				ExeName = FormatTextString(item.ExeName),
				FoundIn = text2
			};
		}
	}

	private IReadOnlyList<ProfileModel2> GetProfileModel2()
	{
		if (_list != null)
		{
			return _list;
		}
		try
		{
			List<ProfileModel2> list = _coreItem25.Compute<List<ProfileModel2>>("BoosterX.Resources.Data.Json.NameExeList.json");
			_list = list ?? new List<ProfileModel2>();
		}
		catch
		{
			_list = new List<ProfileModel2>();
		}
		return _list;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("HasProcesses");
		if (SelectedProcess == null && Processes.Count > 0)
		{
			SelectedProcess = Processes.First();
		}
		if (e != null && e.Action == NotifyCollectionChangedAction.Remove && !Processes.Contains(SelectedProcess))
		{
			SelectedProcess = Processes.FirstOrDefault();
		}
	}

	private void ExecuteShowAddProcess(object value)
	{
		ShowAddProcess();
	}

	private void ExecuteCloseAddProcess(object value)
	{
		CloseAddProcess();
	}

	private void ExecuteSetAddMode(object value)
	{
		SetAddMode(value);
	}

	private void RunAction5(object value)
	{
		SetSelectedProcessDisplayNameModel2(value as DisplayNameModel2);
	}

	private void ExecuteAddManual(object value)
	{
		AddManual();
	}

	private bool CanExecuteAddManual(object value)
	{
		return Validate2();
	}

	private void ExecuteChooseManually(object value)
	{
		ChooseManually2();
	}

	private void ExecuteRefreshAll(object value)
	{
		Task.Run((Action)RunAction6);
	}

	private void RunAction6()
	{
		RunAction4();
	}

	private async Task UpdateUiAsync2()
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		try
		{
			List<ProcessPathModel2> list = await Task.Run((Func<List<ProcessPathModel2>>)GetProcessPathModel2);
			Application.Current.Dispatcher.Invoke(delegate
			{
				RunningProcesses.Clear();
				foreach (ProcessPathModel2 item in list)
				{
					RunningProcesses.Add(item);
				}
			});
		}
		catch
		{
		}
		finally
		{
			_isEnabled = false;
		}
	}

	private List<ProcessPathModel2> GetProcessPathModel2()
	{
		List<ProcessPathModel2> list = new List<ProcessPathModel2>();
		foreach (Process item2 in Process.GetProcesses().OrderBy((Process process27) => process27.ProcessName, StringComparer.OrdinalIgnoreCase).GroupBy((Process process28) => process28.ProcessName, StringComparer.OrdinalIgnoreCase)
			.Select((IGrouping<string, Process> grouping29) => grouping29.First()))
		{
			string text = (item2.ProcessName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? item2.ProcessName : (item2.ProcessName + ".exe"));
			if (ContainsItem(text))
			{
				continue;
			}
			string empty = string.Empty;
			try
			{
				ProcessModule mainModule = item2.MainModule;
				string text2;
				if (mainModule != null)
				{
					text2 = mainModule.FileName;
					if (text2 != null)
					{
						goto IL_00ed;
					}
				}
				text2 = string.Empty;
				goto IL_00ed;
				IL_00ed:
				empty = text2;
			}
			catch
			{
				continue;
			}
			if (!empty.IsNullOrEmptyOrLiteralNull())
			{
				ProcessPathModel2 item = new ProcessPathModel2(SetSelectedProcess, AppMode.App)
				{
					ProcessPath = empty,
					Name = item2.ProcessName,
					ExeName = text,
					FoundIn = string.Empty
				};
				list.Add(item);
			}
		}
		return list;
	}
}
