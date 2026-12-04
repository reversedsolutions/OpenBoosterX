using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;
using Microsoft.Extensions.Logging.Abstractions;
using WinCopies.Util;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class GMXAddGameVMsModel : ObservableViewModelBase
{
	public GameModeX GameModeX;

	private readonly OnOffShortcutModel _gMXStoredSettingsGamesVMs;

	private readonly CoreItem25 _coreItem25 = new CoreItem25();

	private List<ProfileModel2> _list;

	private readonly ICoreItem34Provider _coreItem34Provider = CoreItem34Manager.GetInstance();

	private readonly IBoosterXService _boosterXService = RegistryHiveHandler2.BoosterXService;

	private bool _isEnabled;

	private bool _isEnabled2;

	private ObservableCollection<IsAddedModel2> _gMXAddGameVMs = new ObservableCollection<IsAddedModel2>();

	private ObservableCollection<IsAddedModel> _gMXAddAppsVMs = new ObservableCollection<IsAddedModel>();

	private ObservableCollection<KeysModel3> _sTPairs = new ObservableCollection<KeysModel3>();

	public ObservableCollection<IsAddedModel2> GMXAddGameVMs
	{
		get
		{
			if (_gMXAddGameVMs.Count == 0 && !_isEnabled2)
			{
				RunAction3();
			}
			return _gMXAddGameVMs;
		}
	}

	public ObservableCollection<IsAddedModel> GMXAddAppsVMs
	{
		get
		{
			if (_gMXAddAppsVMs.Count == 0 && !_isEnabled)
			{
				RunAction2();
			}
			return _gMXAddAppsVMs;
		}
	}

	public ObservableCollection<KeysModel3> STPairs
	{
		get
		{
			return _sTPairs;
		}
		set
		{
			_sTPairs = value;
			OnPropertyChanged("STPairs");
		}
	}

	public ObservableCollection<DisableCore0Model> GMXStoredSettingsGamesVMs => _gMXStoredSettingsGamesVMs.GetDisableCore0Model();

	public ObservableCollection<DeleteCommandModel> GMXStoredSettingsAppsVMs => _gMXStoredSettingsGamesVMs.GetDeleteCommandModel();

	public string OnOffShortcut
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.OnOffShortcut;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.OnOffShortcut = value;
			OnPropertyChanged("OnOffShortcut");
		}
	}

	public bool? DisableDWM
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.DisableDWM;
		}
		set
		{
			if (value.GetValueOrDefault())
			{
				DisableExplorer = true;
			}
			_gMXStoredSettingsGamesVMs.DisableDWM = value;
			OnPropertyChanged("DisableDWM");
		}
	}

	public bool? DisableExplorer
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.DisableExplorer;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.DisableExplorer = value;
			OnPropertyChanged("DisableExplorer");
		}
	}

	public bool? DisableMouseHooks
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.DisableMouseHooks;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.DisableMouseHooks = value;
			OnPropertyChanged("DisableMouseHooks");
		}
	}

	public string CleanCacheShortcut
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.CleanCacheShortcut;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.CleanCacheShortcut = value;
			OnPropertyChanged("CleanCacheShortcut");
		}
	}

	public bool? CleanCacheAtStart
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.CleanCacheAtStart;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.CleanCacheAtStart = value;
			OnPropertyChanged("CleanCacheAtStart");
		}
	}

	public bool? SnapTap
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.SnapTap;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.SnapTap = value;
			OnPropertyChanged("SnapTap");
		}
	}

	public List<OnOffShortcutModel.NameItem> PowerSchemes => _gMXStoredSettingsGamesVMs.PowerSchemes;

	public OnOffShortcutModel.NameItem PSGaming
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.PSGaming;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.PSGaming = value;
			OnPropertyChanged("PSGaming");
		}
	}

	public OnOffShortcutModel.NameItem PSGameOff
	{
		get
		{
			return _gMXStoredSettingsGamesVMs.PSGameOff;
		}
		set
		{
			_gMXStoredSettingsGamesVMs.PSGameOff = value;
			OnPropertyChanged("PSGameOff");
		}
	}

	public GMXAddGameVMsModel(GameModeX gameModeX)
	{
		GameModeX = gameModeX;
		_gMXStoredSettingsGamesVMs = AppSettings.GameModeX;
		GMXAddGameVMs.CollectionChanged += OnNotifyCollectionChanged;
		GMXStoredSettingsGamesVMs.CollectionChanged += OnNotifyCollectionChanged2;
		ResetState();
	}

	public void ResetState()
	{
		if (!AppSettings.GameModeX.GetText().IsNullOrEmptyOrLiteralNull())
		{
			_sTPairs.Clear();
			ObservableCollection<KeysModel3> sTPairs = _sTPairs;
			IEnumerable<KeysModel3> array = GetKeysModel3();
			sTPairs.AddRange(in array);
		}
	}

	private void RunActionString(string value)
	{
		OnPropertyChanged(value);
	}

	public void RemoveEntry(KeysModel3 keysModel3)
	{
		List<string> list = AppSettings.GameModeX.GetText().Split(';').ToList();
		list.Remove(keysModel3.Keys);
		AppSettings.GameModeX.RunAction(string.Join(";", list));
		ResetState();
	}

	public List<KeysModel3> GetKeysModel3()
	{
		List<KeysModel3> list = new List<KeysModel3>();
		if (string.IsNullOrEmpty(AppSettings.GameModeX.GetText()))
		{
			KeysModel3 item = new KeysModel3(this)
			{
				IsEnabled = true,
				Keys = "A+D"
			};
			list.Add(item);
			return list;
		}
		if (AppSettings.GameModeX.GetText().Split(';').Count() >= 1)
		{
			List<string> list2 = new List<string>();
			foreach (string item2 in AppSettings.GameModeX.GetText().Split(';').Distinct()
				.ToList())
			{
				if (!item2.IsNullOrEmptyOrLiteralNull() && item2.Split('+').Count() == 2)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count >= 5)
			{
				list2.RemoveRange(5, list2.Count - 5);
			}
			AppSettings.GameModeX.RunAction(string.Join(";", list2));
		}
		string[] array = AppSettings.GameModeX.GetText().Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string keys in array)
		{
			list.Add(new KeysModel3(this)
			{
				Keys = keys
			});
		}
		return list;
	}

	private void RunAction2()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync()
	{
		_isEnabled = true;
		try
		{
			List<IsAddedModel> list = await Task.Run((Func<List<IsAddedModel>>)GetIsAddedModel);
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				_gMXAddAppsVMs = new ObservableCollection<IsAddedModel>(list);
				OnPropertyChanged("GMXAddAppsVMs");
			});
		}
		finally
		{
			_isEnabled = false;
		}
	}

	public void RunAction3()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		_isEnabled2 = true;
		await Task.Run((Action)UpdateUi);
		_isEnabled2 = false;
	}

	private List<IsAddedModel2> ReadFile()
	{
		List<IsAddedModel2> list = new List<IsAddedModel2>();
		IReadOnlyList<ProfileModel2> profileModel214 = GetProfileModel2();
		if (profileModel214.Count == 0)
		{
			return list;
		}
		try
		{
			PathModel5[] item = new IBoosterXServiceEntry(_coreItem34Provider, _boosterXService, NullLogger<IBoosterXServiceEntry>.Instance).GetOneOf().ResolveValueTuple().Item1;
			foreach (PathModel5 pathModel in item)
			{
				list.AddRange(CreateIsAddedModel2(pathModel.Name, pathModel.Path.GetText(), "Steam", profileModel214));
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
				list.AddRange(CreateIsAddedModel2(pathModel2.Name, pathModel2.Path.GetText(), "GOG", profileModel214));
			}
		}
		catch
		{
		}
		try
		{
			DisplayNameModel14[] item3 = new SystemJsonService(_boosterXService, _coreItem34Provider).GetOneOf().ResolveValueTuple().Item1;
			foreach (DisplayNameModel14 displayNameModel in item3)
			{
				list.AddRange(CreateIsAddedModel2(displayNameModel.DisplayName, displayNameModel.InstallLocation.GetText(), "Epic Games", profileModel214));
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
				list.AddRange(CreateIsAddedModel2(idModel.Id.Value, idModel.GetAbsolutePath().GetText(), "Origin", profileModel214));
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
				list.AddRange(CreateIsAddedModel2(displayNameModel2.DisplayName, displayNameModel2.Path.GetText(), "Xbox", profileModel214));
			}
		}
		catch
		{
		}
		try
		{
			List<IsAddedModel2> list2 = new List<IsAddedModel2>();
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
			goto IL_03b4;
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
						ProfileModel2 profileModel215 = profileModel214.FirstOrDefault((ProfileModel2 profileModel213) => string.Equals(profileModel213.Exe, text, StringComparison.OrdinalIgnoreCase));
						if (profileModel215 != null)
						{
							list2.Add(new IsAddedModel2
							{
								Name = profileModel215.Profile,
								ExeDir = text3,
								ExeName = FormatText(text).Replace(".exe", string.Empty),
								FoundIn = "Riot Games"
							});
						}
					}
				}
			}
			goto IL_03b4;
			IL_03b4:
			list.AddRange(list2);
		}
		catch
		{
		}
		return list;
	}

	private IEnumerable<IsAddedModel2> CreateIsAddedModel2(string value, string text, string text2, IReadOnlyList<ProfileModel2> items)
	{
		if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(text))
		{
			yield break;
		}
		IReadOnlyList<BoosterX.Core.ExeNameModel> readOnlyList = ExeNameModelHelper.ResolveExeNameModel(value, text, items);
		foreach (BoosterX.Core.ExeNameModel item in readOnlyList)
		{
			yield return new IsAddedModel2
			{
				ExeDir = item.GetText(),
				Name = value,
				ExeName = FormatText(item.ExeName).Replace(".exe", string.Empty),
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

	private static string FormatText(string value)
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

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		RunActionString("GMXAddGameVMs");
	}

	private void OnNotifyCollectionChanged2(object sender, NotifyCollectionChangedEventArgs e)
	{
		RunActionString("GMXStoredSettingsGamesVMs");
	}

	private List<IsAddedModel> GetIsAddedModel()
	{
		List<IsAddedModel> list = new List<IsAddedModel>();
		List<string> list2 = new List<string>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			bool flag = false;
			foreach (string item in BoosterXService.List3)
			{
				if (item.Equals(process.ProcessName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			foreach (string item2 in list2)
			{
				if (process.ProcessName == item2)
				{
					flag = true;
				}
			}
			foreach (DeleteCommandModel gMXStoredSettingsAppsVM in GMXStoredSettingsAppsVMs)
			{
				if (process.ProcessName.Equals(gMXStoredSettingsAppsVM.ExeName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			if (flag)
			{
				continue;
			}
			try
			{
				ProcessModule mainModule = process.MainModule;
				string text;
				if (mainModule != null)
				{
					text = mainModule.FileName;
					if (text != null)
					{
						goto IL_010a;
					}
				}
				text = string.Empty;
				goto IL_010a;
				IL_010a:
				string exeDir = text;
				list.Add(new IsAddedModel
				{
					Name = process.ProcessName,
					ExeName = process.ProcessName,
					ExeDir = exeDir,
					FoundIn = string.Empty
				});
				list2.Add(process.ProcessName);
			}
			catch
			{
			}
		}
		return list;
	}

	private void UpdateUi()
	{
		List<IsAddedModel2> list = ReadFile();
		Application.Current.Dispatcher.Invoke(delegate
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (DisableCore0Model gMXStoredSettingsGamesVM in GMXStoredSettingsGamesVMs)
			{
				hashSet.Add(gMXStoredSettingsGamesVM.ExeName);
			}
			foreach (IsAddedModel2 gMXAddGameVM in _gMXAddGameVMs)
			{
				hashSet.Add(gMXAddGameVM.ExeName);
			}
			foreach (IsAddedModel2 item in list)
			{
				if (hashSet.Add(item.ExeName))
				{
					_gMXAddGameVMs.Add(item);
				}
			}
		});
	}
}
