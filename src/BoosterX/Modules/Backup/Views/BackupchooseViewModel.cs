using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Domain.Tweaks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.ExpApplying;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Audio;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.Modules.Tweaking.Modules.Devices;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using BoosterX.UI;
using Material.Icons;
using PIManagerX.Audio;

namespace BoosterX.Modules.Backup.Views;

internal sealed class BackupchooseViewModel : ObservableViewModelBase
{
	[CompilerGenerated]
	internal sealed class LocalClosure
	{
		public NameBModel NameBModel;

		public LocalClosure2 LocalClosure2;

		public Func<TypeDto2, BoosterXOptionKind14Manager> Factory;

		internal (TypeDto2, BoosterXOptionKind14Manager) GetValueTuple()
		{
			return ResolveValueTuple(LocalClosure2.List, NameBModel.GetText4(), (TypeDto2 typeDto223) => NameBModel.ResolveBoosterXOptionKind14Manager(typeDto223.Byte, typeDto223.Byte2, typeDto223.Name2));
		}

		internal BoosterXOptionKind14Manager ResolveBoosterXOptionKind14Manager(TypeDto2 typeDto223)
		{
			return NameBModel.ResolveBoosterXOptionKind14Manager(typeDto223.Byte, typeDto223.Byte2, typeDto223.Name2);
		}
	}

	internal sealed class SubEntry
	{
		public TypeDto2 TypeDto2;

		public LocalClosure LocalClosure;
	}

	[CompilerGenerated]
	internal sealed class ClosureScope_14_0
	{
		public AutorunVMService autorunVMService;

		internal bool IsValidTypeDto2(TypeDto2 typeDto286)
		{
			return typeDto286.Name.StripGuidSuffix() == autorunVMService.NameClean;
		}
	}

	[CompilerGenerated]
	internal sealed class LocalClosure2
	{
		public List<TypeDto2> List;

		public ObservableCollection<NameBModel> Items;

		internal List<NameBModel> CreateNameBModel()
		{
			return Items.Where((NameBModel nameBModel79) => nameBModel79.Validate7() && nameBModel79.Validate6() && nameBModel79.Validate2()).ToList();
		}
	}

	[CompilerGenerated]
	private sealed class ClosureScope_24_0
	{
		public bool isEnabled;

		public ClosureScope_14_0 _value;

		internal void RunAction()
		{
			if (_value.autorunVMService.Status != isEnabled)
			{
				_value.autorunVMService.NewStatus = isEnabled;
			}
		}
	}

	[CompilerGenerated]
	private sealed class LocalClosure3
	{
		public List<TypeDto2> List;

		public HashSet<string> _set;

		internal void UpdateUi(ObservableCollection<AutorunVMService> observableColl136)
		{
			using IEnumerator<AutorunVMService> enumerator = observableColl136.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ClosureScope_14_0 closure0 = new ClosureScope_14_0
				{
					autorunVMService = enumerator.Current
				};
				TypeDto2 typeDto287 = List.FirstOrDefault((TypeDto2 typeDto286) => typeDto286.Name.StripGuidSuffix() == closure0.autorunVMService.NameClean);
				if (typeDto287 == null)
				{
					continue;
				}
				ClosureScope_24_0 closure1 = new ClosureScope_24_0
				{
					_value = closure0
				};
				_set.Add(typeDto287.Name.StripGuidSuffix());
				closure1.isEnabled = Convert.ToBoolean(typeDto287.State);
				Application.Current.Dispatcher.Invoke(delegate
				{
					if (closure1._value.autorunVMService.Status != closure1.isEnabled)
					{
						closure1._value.autorunVMService.NewStatus = closure1.isEnabled;
					}
				});
			}
		}

		internal bool ContainsItem(TypeDto2 typeDto2137)
		{
			return !_set.Contains(typeDto2137.Name.StripGuidSuffix());
		}
	}

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly HashSet<Type> __set = new HashSet<Type>
	{
		typeof(BasicSettings),
		typeof(TelemetryPage),
		typeof(RegistryTweaksPage),
		typeof(TasksPage),
		typeof(CustomizationPage),
		typeof(SecurityPage),
		typeof(PlaceboPage),
		typeof(PowerSettings)
	};

	private readonly BoosterX.Core.HistoryService _historyService;

	private readonly AnimationOpacityModel2 _animationOpacity;

	private readonly bool _isEnabled;

	private readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, TypeDto2> _cache2 = new Dictionary<string, TypeDto2>(StringComparer.OrdinalIgnoreCase);

	private int _count;

	private bool _partialWarningText;

	private bool _canApply;

	private ObservableCollection<MarginModel3> _pages = new ObservableCollection<MarginModel3>();

	private string _profileName;

	private Visibility _buttonsVisibility = Visibility.Collapsed;

	private RelayCommand _applyCommand;

	private RelayCommand _moveToOptimizationPage;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public ObservableCollection<MarginModel3> Pages
	{
		get
		{
			return _pages;
		}
		set
		{
			SetProperty(ref _pages, value, "Pages", null, Array.Empty<string>());
		}
	}

	public ObservableCollection<HeaderModel> PreviewGroups { get; } = new ObservableCollection<HeaderModel>();


	public bool CanApply
	{
		get
		{
			if (!_canApply)
			{
				return PreviewGroups.Any((HeaderModel headerModel49) => headerModel49.ToApply && headerModel49.CanApply);
			}
			return false;
		}
	}

	public Visibility PreviewVisibility
	{
		get
		{
			if (PreviewGroups.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility EmptyVisibility
	{
		get
		{
			if (PreviewGroups.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PartialWarningVisibility
	{
		get
		{
			if (Volatile.Read(ref _count) <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string PartialWarningText => LocalizationService.GetString(_partialWarningText ? "BackUpProfileModeMissingWarning" : "BackUpPreviewUnavailableWarning");

	public string ProfileName
	{
		get
		{
			return _profileName;
		}
		set
		{
			SetProperty(ref _profileName, value, "ProfileName", null, Array.Empty<string>());
		}
	}

	public Visibility ButtonsVisibility
	{
		get
		{
			return _buttonsVisibility;
		}
		set
		{
			SetProperty(ref _buttonsVisibility, value, "ButtonsVisibility", null, Array.Empty<string>());
		}
	}

	public RelayCommand ApplyCommand => _applyCommand ?? (_applyCommand = new RelayCommand(ExecuteApply));

	public RelayCommand MoveToOptimizationPage => _moveToOptimizationPage ?? (_moveToOptimizationPage = new RelayCommand(ExecuteMoveToOptimizationPage));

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

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			SetProperty(ref _statusColor, value, "StatusColor", null, Array.Empty<string>());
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
			SetProperty(ref _statusOpacity, value, "StatusOpacity", null, Array.Empty<string>());
		}
	}

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public Visibility MainVisibility => _animationOpacity.MainVisibility;

	public BackupchooseViewModel()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged, flag: false, flag2: true);
		_historyService = (NavigationService.GetInstance().GetList().FirstOrDefault((Page page48) => page48.GetType() == typeof(BackUpPage))?.DataContext as HistoryService2)?.ChoosenForImport;
		BoosterX.Core.HistoryService historyService = _historyService;
		object obj;
		if (historyService != null)
		{
			obj = historyService.Name;
			if (obj != null)
			{
				goto IL_00fe;
			}
		}
		obj = "Unknown";
		goto IL_00fe;
		IL_00fe:
		ProfileName = (string)obj;
		RunAction5();
		RunSynchronizedAsync();
	}

	private BackupchooseViewModel(BoosterX.Core.HistoryService historyService)
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged, flag: false, flag2: true);
		_isEnabled = true;
		_historyService = historyService;
		BoosterX.Core.HistoryService historyService2 = _historyService;
		object obj;
		if (historyService2 != null)
		{
			obj = historyService2.Name;
			if (obj != null)
			{
				goto IL_00ba;
			}
		}
		obj = "Unknown";
		goto IL_00ba;
		IL_00ba:
		ProfileName = (string)obj;
	}

	internal static Task<bool> CreateBooleanAsync(BoosterX.Core.HistoryService historyService)
	{
		return new BackupchooseViewModel(historyService).RunSynchronizedAsync();
	}

	private async Task<bool> ApplyAsync()
	{
		if (!_canApply)
		{
			_canApply = true;
			RunAction2();
			try
			{
				foreach (MarginModel3 page in Pages)
				{
					if (page.TargetType != null && !page.ToApply)
					{
						await page.NameItem.GetFunc()();
					}
					if (page.Name == LocalizationService.GetString("import") && !page.ToApply)
					{
						CoreItem20.Cache.Remove(LocalizationService.GetString("import") + " " + page.Desc);
					}
					if (page.IsEnabled && !page.ToApply)
					{
						CoreItem20.Cache.Remove(LocalizationService.GetString("storexins5") + " " + page.Name);
					}
				}
				return true;
			}
			catch (Exception exception)
			{
				RunActionString("deselected categories", exception);
				return false;
			}
			finally
			{
				_canApply = false;
				RunAction2();
			}
		}
		return false;
	}

	private async Task<bool> RunSynchronizedAsync()
	{
		await _semaphore.WaitAsync();
		CapturedAtModel capturedAtModel = null;
		try
		{
			if (!_isEnabled)
			{
				ButtonsVisibility = Visibility.Collapsed;
				RunAction4(LocalizationService.GetString("ReadingProfile"), Brushes.White);
			}
			await TweakingStateViewModel2.UpdateAsync(enabled: false);
			_cache2.Clear();
			TweakingMode tweakingMode = GetTweakingMode();
			if (!_isEnabled && _historyService?.DateTimeManager3 != null)
			{
				capturedAtModel = await BackupService2.ResolveCapturedAtModelAsyncCancellationToken(CancellationToken.None);
			}
			byte[] buffer = capturedAtModel?.NvidiaProfile;
			if (_isEnabled)
			{
				BoosterX.Core.HistoryService historyService = _historyService;
				if (historyService != null && historyService.Buffer?.Length > 0 && BackEndService.IsEnabled19)
				{
					buffer = await BackupService2.LoadAsync();
				}
			}
			await Task.Run(async delegate
			{
				if (_historyService?.DateTimeManager3 != null)
				{
					List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Json) ?? new List<TypeDto2>();
					if (list.Count > 0)
					{
						Type[] array = new Type[7]
						{
							typeof(BasicSettings),
							typeof(TelemetryPage),
							typeof(RegistryTweaksPage),
							typeof(TasksPage),
							typeof(CustomizationPage),
							typeof(SecurityPage),
							typeof(PlaceboPage)
						};
						Type[] array2 = array;
						foreach (Type type in array2)
						{
							if (tweakingMode != 0 || !(type == typeof(SecurityPage)))
							{
								await UpdateUiAsyncType(type, list);
							}
						}
					}
					List<Task> list2 = new List<Task>
					{
						UpdateAsync3(),
						UpdateUiAsyncTweakingMode(tweakingMode),
						CleanupResourcesAsync2()
					};
					if (tweakingMode != 0)
					{
						list2.Add(UpdateUiAsync3());
						list2.Add(UpdateUiAsync());
						list2.Add(CleanupResourcesAsync());
					}
					await Task.WhenAll(list2);
					if (list.Count > 0)
					{
						await UpdateUiAsyncType(typeof(PowerSettings), list);
					}
					if (tweakingMode != 0)
					{
						await UpdateUiAsync4();
					}
					if (!_isEnabled)
					{
						try
						{
							string value = _historyService.DateTimeManager3.ResolveTypeDto2(AutorunsMode.Power, "CurrentProfile")?.State;
							if (!string.IsNullOrEmpty(value))
							{
								AddEntry(value);
							}
						}
						catch (Exception exception2)
						{
							RunActionString("power plan", exception2);
						}
					}
					WriteFile(buffer);
				}
			});
			if (!_isEnabled && capturedAtModel != null)
			{
				await ResetStateAsync(capturedAtModel);
			}
		}
		catch (Exception exception)
		{
			RunActionString("profile", exception);
		}
		finally
		{
			if (!_isEnabled)
			{
				RunAction4(LocalizationService.GetString("BUChoose"), Brushes.White);
				ButtonsVisibility = Visibility.Visible;
				RunAction6();
				RunAction2();
			}
			_semaphore.Release();
		}
		return _historyService?.DateTimeManager3 != null && Volatile.Read(ref _count) == 0;
	}

	private TweakingMode GetTweakingMode()
	{
		DateTimeManager3 dateTimeManager = _historyService?.DateTimeManager3;
		if (dateTimeManager == null || !dateTimeManager.IsEnabled)
		{
			_partialWarningText = dateTimeManager != null;
			if (_partialWarningText)
			{
				RunAction3("tweaking mode metadata");
			}
			return TweakingModeControllerService.GetInstance().GetTweakingMode();
		}
		TweakingMode value = dateTimeManager.TweakingMode.Value;
		TweakingModeControllerService.GetInstance().ApplyTweakingMode(value);
		TweaksResourceLoader.UpdateUi();
		return value;
	}

	private async Task ResetStateAsync(CapturedAtModel capturedAtModel)
	{
		CapturedAtModel capturedAtModel2 = _historyService?.GetCapturedAtModel();
		if (capturedAtModel2 == null)
		{
			return;
		}
		capturedAtModel2.ProfileMeta = ResolveDateTimeManager3(capturedAtModel2.ProfileMeta, _cache2.Values);
		capturedAtModel.IsBaseline = true;
		RowsModel2 rowsModel = BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryHelper.ResolveRowsModel2(new BoosterX.Core.ArrayReadOnlyList<CapturedAtModel>(new CapturedAtModel[2] { capturedAtModel2, capturedAtModel }));
		int count2 = rowsModel.GetList().IndexOf(capturedAtModel2);
		int count = rowsModel.GetList().IndexOf(capturedAtModel);
		if (count2 < 0 || count < 0)
		{
			return;
		}
		IReadOnlyDictionary<string, MaterialIconKind> readOnlyDictionary = await GetReadOnlyDictionaryAsync();
		Dictionary<string, List<SectionKeyModel>> dictionary = new Dictionary<string, List<SectionKeyModel>>(StringComparer.Ordinal);
		List<string> list = new List<string>();
		foreach (SectionKeyModel item in BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryHelper.ResolveSectionKeyModel2(rowsModel.Rows, count2))
		{
			string text = FormatText(item.SectionKey);
			if (text != null)
			{
				if (!dictionary.TryGetValue(text, out var value))
				{
					value = new List<SectionKeyModel>();
					dictionary.Add(text, value);
					list.Add(text);
				}
				value.Add(item);
			}
		}
		bool flag = false;
		PreviewGroups.Clear();
		foreach (string item2 in list)
		{
			List<IconModel5> list2 = dictionary[item2].Select((SectionKeyModel sectionKeyMode117) => new IconModel5(sectionKeyMode117, count, count2, readOnlyDictionary, _cache)).ToList();
			List<MarginModel3> list3 = ResolveMarginModel3(item2).ToList();
			if (list3.Count == 0 && list2.All((IconModel5 iconModel551) => iconModel551.CanApply))
			{
				flag = true;
				continue;
			}
			if (list3.Count == 0 && list2.Any((IconModel5 iconModel552) => iconModel552.CanApply))
			{
				flag = true;
			}
			PreviewGroups.Add(new HeaderModel(FormatTextString(item2), ResolveMaterialIconKind(item2), list2, list3, RunAction2));
		}
		if (flag)
		{
			RunAction3("restore preview");
		}
		RunAction2();
	}

	internal static DateTimeManager3 ResolveDateTimeManager3(DateTimeManager3 dateTimeManager3, IEnumerable<TypeDto2> items)
	{
		if (dateTimeManager3 == null)
		{
			return null;
		}
		return new DateTimeManager3
		{
			Timestamp = dateTimeManager3.Timestamp,
			Name = dateTimeManager3.Name,
			TweakingMode = dateTimeManager3.TweakingMode,
			Items = (dateTimeManager3.Items ?? new List<TypeDto2>()).Where((TypeDto2 typeDto253) => typeDto253 != null && typeDto253.Type != AutorunsMode.Json).Concat((items ?? Enumerable.Empty<TypeDto2>()).Where((TypeDto2 typeDto254) => typeDto254 != null)).ToList()
		};
	}

	private static async Task<IReadOnlyDictionary<string, MaterialIconKind>> GetReadOnlyDictionaryAsync()
	{
		try
		{
			return (await TweaksResourceLoader.ResolveListAsync(enabled: false)).Where((JsonTweakModel jsonTweakModel55) => !string.IsNullOrWhiteSpace(jsonTweakModel55.GetText2())).GroupBy((JsonTweakModel jsonTweakModel56) => jsonTweakModel56.GetText2(), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, JsonTweakModel> grouping57) => grouping57.Key, (IGrouping<string, JsonTweakModel> grouping58) => NotRecommendedForYourPCService.GetInstance().ResolveMaterialIconKind(grouping58.First().GetText3()), StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to load restore preview icons", exception);
			return new Dictionary<string, MaterialIconKind>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private IEnumerable<MarginModel3> ResolveMarginModel3(string value)
	{
		return value switch
		{
			"Json" => Pages.Where((MarginModel3 marginModel359) => marginModel359.TargetType != null && __set.Contains(marginModel359.TargetType)), 
			"Power" => Pages.Where((MarginModel3 marginModel360) => marginModel360.TargetType == null), 
			"Audio" => Pages.Where((MarginModel3 marginModel367) => marginModel367.TargetType == typeof(AudioPage)), 
			"Nvidia" => Pages.Where((MarginModel3 marginModel368) => marginModel368.TargetType == typeof(NvidiaPage)), 
			"Network" => Pages.Where((MarginModel3 marginModel366) => marginModel366.TargetType == typeof(NetworkAdapterPage)), 
			"Devices" => Pages.Where((MarginModel3 marginModel365) => marginModel365.TargetType == typeof(DevicesPage)), 
			"Services" => Pages.Where((MarginModel3 marginModel361) => marginModel361.TargetType == typeof(WinservicesmanagerPage)), 
			"Features" => Pages.Where((MarginModel3 marginModel363) => marginModel363.TargetType == typeof(FeaturesPage)), 
			"Autoruns" => Pages.Where((MarginModel3 marginModel362) => marginModel362.TargetType == typeof(AutorunsPage)), 
			"Interrupts" => Pages.Where((MarginModel3 marginModel364) => marginModel364.TargetType == typeof(InterruptsPage)), 
			_ => Enumerable.Empty<MarginModel3>(), 
		};
	}

	private static string FormatText(string value)
	{
		if (value != null && value.StartsWith("BoosterX.Network:", StringComparison.Ordinal))
		{
			return "Network";
		}
		if (value != null && value.StartsWith("BoosterX.Nvidia:", StringComparison.Ordinal))
		{
			return "Nvidia";
		}
		return value switch
		{
			"BoosterX.Json" => "Json", 
			"BoosterX.Power" => "Power", 
			"BoosterX.Audio" => "Audio", 
			"BoosterX.Devices" => "Devices", 
			"BoosterX.Services" => "Services", 
			"BoosterX.Features" => "Features", 
			"BoosterX.Autoruns" => "Autoruns", 
			"BoosterX.Interrupts" => "Interrupts", 
			_ => null, 
		};
	}

	private static string FormatTextString(string value)
	{
		return LocalizationService.GetString(value switch
		{
			"Json" => "HistoryGroupBoosterXOptimization", 
			"Power" => "powermgmtexp", 
			"Audio" => "Audio", 
			"Nvidia" => "NvidiaPage", 
			"Network" => "NetworkAdapters", 
			"Devices" => "Devices", 
			"Services" => "servicesexp", 
			"Features" => "Features", 
			"Autoruns" => "autorunsexp", 
			"Interrupts" => "affinityexp", 
			_ => value, 
		});
	}

	private static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		return value switch
		{
			"Json" => MaterialIconKind.Tune, 
			"Power" => MaterialIconKind.Power, 
			"Audio" => MaterialIconKind.VolumeHigh, 
			"Nvidia" => MaterialIconKind.ExpansionCard, 
			"Network" => MaterialIconKind.Lan, 
			"Devices" => MaterialIconKind.Devices, 
			"Services" => MaterialIconKind.Cogs, 
			"Features" => MaterialIconKind.Apps, 
			"Autoruns" => MaterialIconKind.RocketLaunch, 
			"Interrupts" => MaterialIconKind.Cpu64Bit, 
			_ => MaterialIconKind.Cog, 
		};
	}

	private void RunAction2()
	{
		OnPropertyChanged("CanApply");
		OnPropertyChanged("PreviewVisibility");
		OnPropertyChanged("EmptyVisibility");
		OnPropertyChanged("PartialWarningVisibility");
		OnPropertyChanged("PartialWarningText");
		CommandManager.InvalidateRequerySuggested();
	}

	private async Task CleanupResourcesAsync()
	{
		try
		{
			List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.NetworkAdapter);
			if (list == null || list.Count == 0)
			{
				return;
			}
			NetworkAdaptersVMService networkAdaptersVMService = NetworkAdapterControllerService.ResolveNetworkAdaptersVMService(enabled: false);
			await NetworkAdapterControllerService.UpdateAsync2();
			bool flag = false;
			foreach (TypeDto2 item in list)
			{
				string[] array = item.Name.Split(new char[1] { '|' }, 2);
				if (array.Length != 2)
				{
					flag = true;
					continue;
				}
				string text = array[0];
				string text2 = array[1];
				if (!networkAdaptersVMService.NetworkAdapters.Any((ModelModel modelModel100) => modelModel100.Name == text))
				{
					flag = true;
					continue;
				}
				ModelModel modelModel102 = networkAdaptersVMService.NetworkAdapters.First((ModelModel modelModel101) => modelModel101.Name == text);
				if (!modelModel102.Settings.Any((IsSelectedDefaultModel isSelectedDefa102) => isSelectedDefa102.NameClean == text2))
				{
					flag = true;
					continue;
				}
				IsSelectedDefaultModel isSelectedDefaultModel = modelModel102.Settings.First((IsSelectedDefaultModel isSelectedDefa103) => isSelectedDefa103.NameClean == text2);
				if (isSelectedDefaultModel.Values != null)
				{
					if (isSelectedDefaultModel.Min2.GetDictionary().TryGetValue(item.State, out var value))
					{
						isSelectedDefaultModel.SelectedLabel = value;
					}
				}
				else
				{
					isSelectedDefaultModel.CustomValue = item.State;
				}
			}
			if (flag)
			{
				RunAction3("network adapters");
			}
			UpdateUi(typeof(NetworkAdapterPage), null, string.Empty, string.Empty);
		}
		catch (Exception exception)
		{
			RunActionString("network adapters", exception);
		}
	}

	private async Task CleanupResourcesAsync2()
	{
		try
		{
			List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Audio);
			if (list == null || list.Count == 0)
			{
				return;
			}
			Dictionary<string, AudioEndpointInfo> dictionary = (await AudioService3.GetInstance().ResolveReadOnlyListAsync(enabled: false)).Where((AudioEndpointInfo audioEndpointI69) => !string.IsNullOrWhiteSpace(audioEndpointI69.Id)).GroupBy((AudioEndpointInfo audioEndpointI70) => audioEndpointI70.Id, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, AudioEndpointInfo> grouping71) => grouping71.Key, (IGrouping<string, AudioEndpointInfo> grouping72) => grouping72.First(), StringComparer.OrdinalIgnoreCase);
			bool flag = false;
			int num = 0;
			foreach (TypeDto2 item in list)
			{
				EndpointIdModel endpointIdModel;
				try
				{
					endpointIdModel = JsonConvert.DeserializeObject<EndpointIdModel>(item.State ?? string.Empty);
				}
				catch (BoosterXException3)
				{
					flag = true;
					continue;
				}
				string text = ((!string.IsNullOrWhiteSpace(endpointIdModel?.EndpointId)) ? endpointIdModel.EndpointId : item.Name);
				if (endpointIdModel != null && !string.IsNullOrWhiteSpace(text) && dictionary.TryGetValue(text, out var value))
				{
					AudioEndpointChangeSet audioEndpointChangeSet = ResolveAudioEndpointChangeSet(endpointIdModel, value);
					if (!audioEndpointChangeSet.IsEmpty)
					{
						TweakQueueManager.GetInstance().ComputeString(text, () => new AudioService(), audioEndpointChangeSet, flag3: false, flag4: true);
						num++;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				RunAction3("audio endpoints");
			}
			if (num > 0)
			{
				UpdateUi(typeof(AudioPage), null, string.Empty, string.Empty);
			}
		}
		catch (Exception exception)
		{
			RunActionString("audio endpoints", exception);
		}
	}

	private static AudioEndpointChangeSet ResolveAudioEndpointChangeSet(EndpointIdModel endpointIdModel, AudioEndpointInfo audioEndpointInfo)
	{
		bool? flag = (((endpointIdModel.State & AudioEndpointState.Active) != 0) ? new bool?(true) : (((endpointIdModel.State & AudioEndpointState.Disabled) != 0) ? new bool?(false) : null));
		bool flag2 = (audioEndpointInfo.State & AudioEndpointState.Disabled) == 0;
		AudioDefaultRole audioDefaultRole = endpointIdModel.DefaultRoles & ~audioEndpointInfo.DefaultRoles;
		return new AudioEndpointChangeSet
		{
			EndpointId = audioEndpointInfo.Id,
			EndpointVisible = ((!audioEndpointInfo.Capabilities.CanChangeVisibility || !flag.HasValue || flag.Value == flag2) ? null : new bool?(flag.Value)),
			VolumeScalar = ((!audioEndpointInfo.Capabilities.CanChangeVolume || !endpointIdModel.VolumeScalar.HasValue || (audioEndpointInfo.VolumeScalar.HasValue && Math.Abs(endpointIdModel.VolumeScalar.Value - audioEndpointInfo.VolumeScalar.Value) <= 0.001f)) ? null : endpointIdModel.VolumeScalar),
			Muted = ((!audioEndpointInfo.Capabilities.CanMute || !endpointIdModel.Muted.HasValue || endpointIdModel.Muted == audioEndpointInfo.Muted) ? null : endpointIdModel.Muted),
			DeviceFormat = ((!audioEndpointInfo.Capabilities.CanChangeFormat || endpointIdModel.DeviceFormat == null || endpointIdModel.DeviceFormat.Equals(audioEndpointInfo.DeviceFormat) || !audioEndpointInfo.SupportedFormats.Any((AudioFormatInfo audioFormatInf139) => audioFormatInf139.Equals(endpointIdModel.DeviceFormat))) ? null : endpointIdModel.DeviceFormat.Clone()),
			SystemEffectsEnabled = ((!audioEndpointInfo.Capabilities.CanChangeSystemEffects || !endpointIdModel.SystemEffectsEnabled.HasValue || endpointIdModel.SystemEffectsEnabled == audioEndpointInfo.SystemEffectsEnabled) ? null : endpointIdModel.SystemEffectsEnabled),
			DefaultRolesToSet = ((!audioEndpointInfo.Capabilities.CanSetDefault || audioDefaultRole == AudioDefaultRole.None) ? null : new AudioDefaultRole?(audioDefaultRole))
		};
	}

	private void WriteFile(byte[] bytes)
	{
		try
		{
			if (_historyService.Buffer == null || !ByteHelper.CreateBoolean2(_historyService.Buffer))
			{
				return;
			}
			if (!BackEndService.IsEnabled19)
			{
				RunAction3("NVIDIA");
				return;
			}
			if (bytes != null && bytes.Length != 0)
			{
				try
				{
					if (BoosterX.Core.NvidiaDrsService2.IsValidByte(_historyService.Buffer, bytes))
					{
						return;
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[BackUp] Failed to compare NVIDIA profiles; restore remains staged", exception);
				}
			}
			NVIDIAPageVMService nVIDIAPageVMService = NVIDIAPageVMServiceHandler.UpdateUi(enabled: false);
			string text = Path.Combine(DisabledDevicesService.Text11, "NvidiaBackUp.nvx");
			File.WriteAllBytes(text, _historyService.Buffer);
			Application.Current.Dispatcher.Invoke(delegate
			{
				nVIDIAPageVMService.SetEditCount(text);
			});
			UpdateUi(typeof(NvidiaPage), null, string.Empty, string.Empty);
		}
		catch (Exception exception2)
		{
			RunActionString("NVIDIA", exception2);
		}
	}

	private async Task UpdateUiAsync()
	{
		try
		{
			if (_historyService.DateTimeManager3.ResolveTypeDto2(AutorunsMode.Affinity, "ThreadsCount")?.State != AppSettings.Stored.GetTotalThreads()?.ToString())
			{
				List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Service);
				if (list != null && list.Count > 0)
				{
					RunAction3("services");
				}
				return;
			}
			GroupServicesModel groupServicesModel = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: false);
			await WinServicesTotalControllerService.UpdateAsync();
			List<TypeDto2> list2 = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Service);
			if (list2 == null)
			{
				return;
			}
			List<TypeDto2> source = list2.Select((TypeDto2 typeDto274) => new TypeDto2
			{
				Name = SvchostService.MatchPattern(typeDto274.Name).ToLower(),
				State = typeDto274.State,
				Type = typeDto274.Type
			}).ToList();
			HashSet<string> _set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<string>> dictionary = await UpdateUiAsync2();
			foreach (KeyValuePair<string, List<string>> item in dictionary)
			{
				_cache[item.Key] = FormatTextBoolean(enabled: false, item.Value, LocalizationService.GetString("BackUpDriverRestoreBlocked"));
			}
			bool flag = false;
			foreach (WinServiceWrapperViewModelService _value in groupServicesModel.AllServices)
			{
				string text = SvchostService.MatchPattern(_value.ServiceName).ToLower();
				TypeDto2 typeDto2128 = source.FirstOrDefault((TypeDto2 typeDto218) => typeDto218.Name == text);
				if (typeDto2128 == null)
				{
					continue;
				}
				_set.Add(typeDto2128.Name);
				dictionary.TryGetValue(text, out var value);
				string text2 = FormatTextBoolean(_value.Service?.Validate3() ?? false, value, LocalizationService.GetString("BackUpDriverRestoreBlocked"));
				if (text2 != null)
				{
					_cache[text] = text2;
					continue;
				}
				ServiceStartMode serviceStartMode = WindowsServiceHelper.ResolveServiceStartMode(typeDto2128.State);
				Application.Current.Dispatcher.Invoke(delegate
				{
					_value.WinServiceViewModel.NewStartMode = serviceStartMode;
				});
				flag = true;
			}
			if (source.Any((TypeDto2 typeDto2127) => !_set.Contains(typeDto2127.Name)))
			{
				RunAction3("services");
			}
			if (flag)
			{
				UpdateUi(typeof(WinservicesmanagerPage), null, string.Empty, string.Empty);
			}
		}
		catch (Exception exception)
		{
			RunActionString("services", exception);
		}
	}

	private static async Task<Dictionary<string, List<string>>> UpdateUiAsync2()
	{
		List<JsonTweakModel> list = await TweaksResourceLoader.ResolveListAsync(enabled: false);
		return Application.Current.Dispatcher.Invoke(delegate
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			foreach (JsonTweakModel jsonTweakModel in list)
			{
				if (jsonTweakModel.GetIsEditableDto().ControlledServices == null || jsonTweakModel.GetIsEditableDto().ControlledServices.Count == 0)
				{
					continue;
				}
				string @string = LocalizationService.GetString(jsonTweakModel.GetText2());
				BasicSettingsSvgService.NameItem nameItem144 = BasicSettingsSvgService.GetNameItem().FirstOrDefault((BasicSettingsSvgService.NameItem nameItem143) => nameItem143.GetType() == jsonTweakModel.GetType());
				string name;
				if (nameItem144 != null)
				{
					name = nameItem144.Name;
					if (name != null)
					{
						goto IL_00a8;
					}
				}
				name = jsonTweakModel.GetType().Name;
				goto IL_00a8;
				IL_00a8:
				string arg = name;
				string text = string.Format(LocalizationService.GetString("BackUpControlledServiceRestoreHint"), @string, arg);
				foreach (string item in jsonTweakModel.GetIsEditableDto().ControlledServices.Where((string value75) => !string.IsNullOrWhiteSpace(value75)))
				{
					string key = SvchostService.MatchPattern(item).ToLower();
					if (!dictionary.TryGetValue(key, out var value76))
					{
						value76 = new List<string>();
						dictionary.Add(key, value76);
					}
					if (!value76.Contains(text, StringComparer.Ordinal))
					{
						value76.Add(text);
					}
				}
			}
			return dictionary;
		});
	}

	internal static string FormatTextBoolean(bool enabled, IEnumerable<string> items, string text2)
	{
		List<string> list = items?.Where((string value76) => !string.IsNullOrWhiteSpace(value76)).Distinct(StringComparer.Ordinal).ToList();
		if (list != null && list.Count > 0)
		{
			return string.Join(Environment.NewLine, list);
		}
		if (!enabled)
		{
			return null;
		}
		return text2;
	}

	private async Task UpdateUiAsyncTweakingMode(TweakingMode tweakingMode)
	{
		try
		{
			MsiSupportedDevicesModel msiSupportedDevicesModel = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: false);
			await MsiSupportedDevicesModelHandler.UpdateAsync();
			List<TypeDto2> source = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.DevicesMSI) ?? new List<TypeDto2>();
			bool num = tweakingMode != TweakingMode.Safe;
			List<TypeDto2> source2 = (num ? (_historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.DevicesDisabled) ?? new List<TypeDto2>()) : new List<TypeDto2>());
			List<TypeDto2> source3 = (num ? (_historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.DevicesGroupDisabled) ?? new List<TypeDto2>()) : new List<TypeDto2>());
			foreach (DeviceVMService deviceVMService2 in msiSupportedDevicesModel.MsiSupportedDevices)
			{
				TypeDto2 typeDto2132 = source.FirstOrDefault((TypeDto2 typeDto284) => typeDto284.Name == deviceVMService2.Name);
				if (typeDto2132 != null)
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						deviceVMService2.MsiStatus = Convert.ToBoolean(typeDto2132.State);
					});
				}
			}
			foreach (DeviceVMService deviceVMService in msiSupportedDevicesModel.CanBeDisabled)
			{
				TypeDto2 typeDto2131 = source2.FirstOrDefault((TypeDto2 typeDto227) => typeDto227.Name == deviceVMService.Name);
				if (typeDto2131 != null)
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						deviceVMService.IsEnabled = Convert.ToBoolean(typeDto2131.State);
					});
				}
			}
			foreach (IconModel3 iconModel3126 in msiSupportedDevicesModel.CustomDisableDevices)
			{
				TypeDto2 typeDto2130 = source3.FirstOrDefault((TypeDto2 typeDto2129) => typeDto2129.Name == iconModel3126.Name);
				if (typeDto2130 != null)
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						iconModel3126.IsDisabled = Convert.ToBoolean(typeDto2130.State);
					});
				}
			}
			if (source.Any((TypeDto2 typeDto288) => msiSupportedDevicesModel.MsiSupportedDevices.All((DeviceVMService deviceVMServic10) => deviceVMServic10.Name != typeDto288.Name)) || source2.Any((TypeDto2 typeDto289) => msiSupportedDevicesModel.CanBeDisabled.All((DeviceVMService deviceVMServic141) => deviceVMServic141.Name != typeDto289.Name)) || source3.Any((TypeDto2 typeDto290) => msiSupportedDevicesModel.CustomDisableDevices.All((IconModel3 iconModel3125) => iconModel3125.Name != typeDto290.Name)))
			{
				RunAction3("devices");
			}
			UpdateUi(typeof(DevicesPage), null, string.Empty, string.Empty);
		}
		catch (Exception exception)
		{
			RunActionString("devices", exception);
		}
	}

	private async Task UpdateUiAsync3()
	{
		try
		{
			List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Affinity);
			if (list == null || !ByteHelper.CreateBoolean(list))
			{
				return;
			}
			if (_historyService.DateTimeManager3.ResolveTypeDto2(AutorunsMode.Affinity, "ThreadsCount")?.State != AppSettings.Stored.GetTotalThreads()?.ToString())
			{
				if (list.Any((TypeDto2 typeDto277) => typeDto277.Name != "ThreadsCount"))
				{
					RunAction3("interrupt affinities");
				}
				return;
			}
			DeviceViewModelsModel deviceViewModelsModel = DeviceViewModelsModelHandler.ResolveDeviceViewModelsModel(enabled: false);
			await DeviceViewModelsModelHandler.UpdateAsync2();
			HashSet<string> _set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (AffinityModelModel affinityModelModel in deviceViewModelsModel.DeviceViewModels)
			{
				TypeDto2 typeDto2112 = list.FirstOrDefault((TypeDto2 typeDto2111) => typeDto2111.Name == affinityModelModel.Name);
				if (typeDto2112 != null)
				{
					_set.Add(typeDto2112.Name);
					Application.Current.Dispatcher.Invoke(delegate
					{
						affinityModelModel.NewAffinity = typeDto2112.State;
					});
				}
			}
			if (list.Any((TypeDto2 typeDto26) => typeDto26.Name != "ThreadsCount" && !_set.Contains(typeDto26.Name)))
			{
				RunAction3("interrupt affinities");
			}
			UpdateUi(typeof(InterruptsPage), null, string.Empty, string.Empty);
		}
		catch (Exception exception)
		{
			RunActionString("interrupt affinities", exception);
		}
	}

	private async Task UpdateAsync3()
	{
		try
		{
			LocalClosure3 closure0 = new LocalClosure3();
			AutoRunsControllerService.AllAutorunsItem allAutorunsItem = AutoRunsControllerService.ResolveAllAutorunsItem(enabled: false);
			await AutoRunsControllerService.UpdateAsync();
			closure0.List = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Autoruns);
			if (closure0.List != null)
			{
				closure0._set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				closure0.UpdateUi(allAutorunsItem.AllAutoruns);
				if (closure0.List.Any((TypeDto2 typeDto2137) => !closure0._set.Contains(typeDto2137.Name.StripGuidSuffix())))
				{
					RunAction3("autoruns");
				}
				UpdateUi(typeof(AutorunsPage), null, string.Empty, string.Empty);
			}
		}
		catch (Exception exception)
		{
			RunActionString("autoruns", exception);
		}
	}

	private async Task UpdateUiAsync4()
	{
		try
		{
			List<TypeDto2> list = _historyService.DateTimeManager3.ResolveTypeDto2AutorunsMode(AutorunsMode.Features);
			if (list == null || list.Count == 0)
			{
				return;
			}
			ObservableCollection<NameBModel> items = (await BackupService3.RunSynchronizedAsync(enabled: false)).Tweaks;
			List<NameBModel> list2 = Application.Current.Dispatcher.Invoke(() => items.ToList());
			await Task.WhenAll(list2.Select((NameBModel nameBModel78) => nameBModel78.GetTask()));
			HashSet<string> _set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (NameBModel nameBModel79 in list2)
			{
				TypeDto2 typeDto2135 = list.FirstOrDefault((TypeDto2 typeDto298) => typeDto298.Name == nameBModel79.GetText4());
				if (typeDto2135 != null)
				{
					_set.Add(typeDto2135.Name);
					bool isEnabled = false;
					string text = null;
					Application.Current.Dispatcher.Invoke(() => isEnabled = nameBModel79.TryGetValueString(typeDto2135.State, out text));
					if (!isEnabled)
					{
						RunAction3("Windows features");
						AppLogger.Warn("[BackUp][Features] name=" + typeDto2135.Name + "; skipped=" + (text ?? "unknown reason"));
					}
				}
			}
			if (list.Any((TypeDto2 typeDto2134) => !_set.Contains(typeDto2134.Name)))
			{
				RunAction3("Windows features");
			}
			UpdateUi(typeof(FeaturesPage), null, string.Empty, string.Empty);
		}
		catch (Exception exception)
		{
			RunActionString("Windows features", exception);
		}
	}

	private async Task UpdateUiAsyncType(Type type, List<TypeDto2> items)
	{
		LocalClosure2 closure0 = new LocalClosure2();
		closure0.List = items;
		try
		{
			if (closure0.List == null)
			{
				closure0.List = new List<TypeDto2>();
			}
			closure0.Items = await TweaksResourceLoader.UpdateUiAsync(type, flag: false);
			if (closure0.Items == null)
			{
				return;
			}
			List<NameBModel> list = Application.Current.Dispatcher.Invoke(() => closure0.Items.Where((NameBModel nameBModel79) => nameBModel79.Validate7() && nameBModel79.Validate6() && nameBModel79.Validate2()).ToList());
			await Task.WhenAll(list.Select((NameBModel nameBModel80) => nameBModel80.GetTask()));
			using (List<NameBModel>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					LocalClosure localClosure = new LocalClosure();
					localClosure.LocalClosure2 = closure0;
					localClosure.NameBModel = enumerator.Current;
					SubEntry subEntry3 = new SubEntry
					{
						LocalClosure = localClosure
					};
					(TypeDto2, BoosterXOptionKind14Manager) tuple = await Task.Run(() => ResolveValueTuple(subEntry3.LocalClosure.LocalClosure2.List, subEntry3.LocalClosure.NameBModel.GetText4(), (TypeDto2 typeDto223) => subEntry3.LocalClosure.NameBModel.ResolveBoosterXOptionKind14Manager(typeDto223.Byte, typeDto223.Byte2, typeDto223.Name2)));
					(subEntry3.TypeDto2, _) = tuple;
					if (subEntry3.TypeDto2 == null)
					{
						continue;
					}
					if (subEntry3.TypeDto2.Byte != null && subEntry3.TypeDto2.Byte2 != null)
					{
						SubEntry subEntry2 = subEntry3;
						BoosterXOptionKind14Manager _value = tuple.Item2;
						if (_value == null)
						{
							RunAction3(type.Name);
							AppLogger.Warn("[BackUp][JsonV2] name=" + subEntry2.TypeDto2.Name + "; page=" + type.Name + "; resolver returned no result");
							continue;
						}
						if (_value.GetFlag())
						{
							RunAction3(type.Name);
							AppLogger.Warn("[BackUp][JsonV2] name=" + subEntry2.TypeDto2.Name + "; page=" + type.Name + "; JSON changed, fallback=" + _value.GetText2());
						}
						bool isEnabled2 = false;
						string text2 = null;
						Application.Current.Dispatcher.Invoke(() => isEnabled2 = subEntry2.LocalClosure.NameBModel.TryGetValue(_value, out text2));
						if (!isEnabled2)
						{
							RunAction3(type.Name);
							AppLogger.Warn("[BackUp][JsonV2] name=" + subEntry2.TypeDto2.Name + "; page=" + type.Name + "; skipped=" + (text2 ?? "unknown reason"));
						}
						else
						{
							_cache2[subEntry2.LocalClosure.NameBModel.GetText4()] = (_value.GetFlag() ? new TypeDto2
							{
								Type = AutorunsMode.Json,
								Name = subEntry2.LocalClosure.NameBModel.GetText4(),
								State = _value.GetText2()
							} : subEntry2.TypeDto2);
						}
					}
					else if (string.Equals(subEntry3.TypeDto2.State, "UNAVAILABLE", StringComparison.OrdinalIgnoreCase))
					{
						RunAction3(type.Name);
						AppLogger.Warn("[BackUp][JsonV2] name=" + subEntry3.TypeDto2.Name + "; page=" + type.Name + "; saved state is unavailable");
					}
					else
					{
						SubEntry subEntry = subEntry3;
						bool isEnabled = false;
						string text = null;
						Application.Current.Dispatcher.Invoke(() => isEnabled = subEntry.LocalClosure.NameBModel.TryGetValueString(subEntry.TypeDto2.State, out text));
						if (!isEnabled)
						{
							RunAction3(type.Name);
							AppLogger.Warn("[BackUp][LegacyJson] name=" + subEntry.TypeDto2.Name + "; page=" + type.Name + "; skipped=" + (text ?? "unknown reason"));
						}
						else
						{
							_cache2[subEntry.LocalClosure.NameBModel.GetText4()] = subEntry.TypeDto2;
						}
					}
				}
			}
			UpdateUi(type, null, string.Empty, string.Empty);
		}
		catch (Exception exception)
		{
			RunActionString(type.Name, exception);
		}
	}

	internal static (TypeDto2, BoosterXOptionKind14Manager) ResolveValueTuple(IEnumerable<TypeDto2> items, string text, Func<TypeDto2, BoosterXOptionKind14Manager> selector)
	{
		TypeDto2 typeDto234 = null;
		(TypeDto2, BoosterXOptionKind14Manager) result = default((TypeDto2, BoosterXOptionKind14Manager));
		(TypeDto2, BoosterXOptionKind14Manager) result2 = default((TypeDto2, BoosterXOptionKind14Manager));
		foreach (TypeDto2 item in (items ?? Enumerable.Empty<TypeDto2>()).Where((TypeDto2 typeDto233) => typeDto233 != null && string.Equals(typeDto233.Name, text, StringComparison.OrdinalIgnoreCase)))
		{
			if (item.Byte != null && item.Byte2 != null)
			{
				BoosterXOptionKind14Manager boosterXOptionKind14Manager = selector(item);
				if (boosterXOptionKind14Manager != null && boosterXOptionKind14Manager.GetBoosterXOptionKind14() != (BoosterXOptionKind14)2)
				{
					if (boosterXOptionKind14Manager != null && !boosterXOptionKind14Manager.GetFlag())
					{
						return (item, boosterXOptionKind14Manager);
					}
					if (result.Item1 == null)
					{
						result = (item, boosterXOptionKind14Manager);
					}
				}
				else if (result2.Item1 == null)
				{
					result2 = (item, boosterXOptionKind14Manager);
				}
			}
			else if (typeDto234 == null)
			{
				typeDto234 = item;
			}
		}
		if (result.Item1 != null)
		{
			return result;
		}
		if (typeDto234 != null)
		{
			return (typeDto234, null);
		}
		return result2;
	}

	private void AddEntry(string value)
	{
		try
		{
			GuidModel2 guidModel2 = JsonConvert.DeserializeObject<GuidModel2>(value);
			if (guidModel2.Name == RegistryHelper2.ReadRegistryValue2() || guidModel2.Guid == RegistryHelper2.ReadRegistryValue())
			{
				return;
			}
			string key = LocalizationService.GetString("import") + " " + guidModel2.Name;
			if (CoreItem20.Cache.ContainsKey(key))
			{
				CoreItem20.Cache.Remove(key);
			}
			CoreItem20.Cache.Add(key, delegate
			{
				List<Guid> source = RegistryHelper2.CreateGuid().ToList();
				Guid guid = source.FirstOrDefault((Guid id95) => string.Equals(id95.ToString(), guidModel2.Guid, StringComparison.OrdinalIgnoreCase));
				if (guid == Guid.Empty && !string.IsNullOrWhiteSpace(guidModel2.Name))
				{
					guid = source.FirstOrDefault((Guid id96) => string.Equals(RegistryHelper2.FormatText(id96), guidModel2.Name, StringComparison.OrdinalIgnoreCase));
				}
				if (guid == Guid.Empty)
				{
					guid = Guid.Parse(guidModel2.Guid);
					string text = Path.Combine(DisabledDevicesService.Text11, $"PowerPlan-{Guid.NewGuid():N}.pow");
					try
					{
						File.WriteAllBytes(text, guidModel2.Data.ResolveByte2());
						ProcessUtilsHelper.LaunchProcess3($"powercfg -import \"{text}\" {guid}");
						if (!RegistryHelper2.CreateGuid().Contains(guid))
						{
							throw new InvalidOperationException($"Failed to import power scheme {guid}.");
						}
					}
					finally
					{
						File.Delete(text);
					}
				}
				ProcessUtilsHelper.LaunchProcess3($"powercfg -setactive {guid}");
				if (!string.Equals(RegistryHelper2.ReadRegistryValue(), guid.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException($"Failed to activate power scheme {guid}.");
				}
			});
			UpdateUi(null, LocalizationService.GetDrawingImage("PowerSvg"), LocalizationService.GetString("import"), guidModel2.Name);
		}
		catch (Exception exception)
		{
			RunActionString("power plan", exception);
		}
	}

	private void UpdateUi(Type type, DrawingImage drawingImage, string text2, string text3)
	{
		if (!_isEnabled)
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				Pages.Add(new MarginModel3(type, drawingImage, text2, text3));
			});
		}
	}

	private void RunActionString(string value, Exception exception)
	{
		RunAction3(value);
		AppLogger.WarnString("[BackUp] Failed to load profile section " + value, exception);
	}

	private void RunAction3(string value)
	{
		if (Interlocked.Exchange(ref _count, 1) == 0)
		{
			AppLogger.Warn("[BackUp] Optimization profile was loaded partially; section=" + value);
		}
	}

	private async void RunAction4(string value, SolidColorBrush brush)
	{
		while (!(StatusOpacity <= 0.0))
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity < 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	private void RunAction5()
	{
		_animationOpacity.RunAction();
	}

	private void RunAction6()
	{
		_animationOpacity.RunAction2();
	}

	private async void ExecuteApply(object value)
	{
		if (await ApplyAsync())
		{
			BackEndService.IsEnabled = true;
			NavigationService.GetInstance().Navigate<ExpApplyingPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private async void ExecuteMoveToOptimizationPage(object value)
	{
		if (await ApplyAsync())
		{
			CoreItem42.IsEnabled = true;
			((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(NavigationService.GetInstance().GetList().First((Page page50) => page50.GetType() == typeof(BackupchoosePage)))).TweakingButton.IsChecked = true;
		}
	}
}
