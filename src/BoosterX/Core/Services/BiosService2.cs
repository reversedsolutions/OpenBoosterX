using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class BiosService2 : ObservableViewModelBase
{
	private enum Kind
	{

	}

	internal sealed class SubEntry
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public Dictionary<string, SubEntry> Cache;

		public HashSet<string> _set;
	}

	internal sealed class KeyItem
	{
		public string Key { get; set; } = string.Empty;


		public string FormSetTitle { get; set; } = string.Empty;


		public string FormTitle { get; set; } = string.Empty;

	}

	internal sealed class SettingsItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private int _number;

		private string _text3 = string.Empty;

		private string _text4 = string.Empty;

		private SettingsModel4 _settingsModel4 = new SettingsModel4();

		public List<KeyModel18> Settings { get; set; } = new List<KeyModel18>();


		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}

		public SettingsModel4 GetSettingsModel4()
		{
			return _settingsModel4;
		}

		public void SetSettingsModel4(SettingsModel4 settingsModel4)
		{
			_settingsModel4 = settingsModel4;
		}
	}

	private sealed class GeneratedAtUtcItem
	{
		public DateTime GeneratedAtUtc { get; set; }

		public List<KeyItem> Entries { get; set; } = new List<KeyItem>();

	}

	private readonly BiosService _biosService;

	private readonly BiosService7 _biosService7;

	private readonly BiosService9 _biosService9;

	private readonly BiosService3 _biosService3;

	private readonly UEFIExtractService _uEFIExtractService;

	private readonly IsActiveModel _hasFirmwareSchema;

	private readonly AnimationOpacityModel2 _animationOpacity;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Dictionary<string, string> _hasPendingChanges = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<KeyModel18> _list = new List<KeyModel18>();

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".txt", ".nvram", ".log" };

	private bool _isBusy;

	private bool _isSupported;

	private string _supportReason = string.Empty;

	private string _statusMessage = string.Empty;

	private string _lastBackupPath = string.Empty;

	private CurrentPcMode _selectedWorkMode;

	private BasicMode _selectedSettingsDisplayMode;

	private FirmwareMode _selectedNavigationMode;

	private ParentIdModel _selectedNode;

	private ParentIdModel _currentCategoryContext;

	private SettingsModel4 _settingsModel4;

	private long _selectedWorkMode2;

	private Dictionary<string, ParentIdModel> _cache = new Dictionary<string, ParentIdModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<string>> _cache2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<string>> _cache3 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> _canGoCategoryBack = new List<string>();

	private Kind _kind;

	private IsSupportedModel _motherboardSummary = new IsSupportedModel();

	private ErrorMessageModel _hasProfileLoadError;

	private SchemaVersionModel5 _schemaVersionModel5;

	private string _searchQuery = LocalizationService.GetString("Search");

	public ObservableCollection<KeyModel18> Settings { get; }

	public ObservableCollection<BackupPathModel> Backups { get; }

	public ObservableCollection<ParentIdModel> NavigationRoots { get; }

	public ObservableCollection<ParentIdModel> CurrentCategoryItems { get; }

	public ObservableCollection<NodeModel> SelectedNodeBreadcrumbs { get; }

	public RelayCommand DetectCommand { get; }

	public RelayCommand RefreshProfileCommand { get; }

	public RelayCommand ApplyChangesCommand { get; }

	public RelayCommand RestoreBackupCommand { get; }

	public RelayCommand RefreshBackupsCommand { get; }

	public RelayCommand CopyProfileDiagnosticsCommand { get; }

	public RelayCommand OpenCategoryCommand { get; }

	public RelayCommand GoCategoryBackCommand { get; }

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public double MainOpacity => _animationOpacity.MainOpacity;

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (SetProperty(ref _isBusy, value, "IsBusy", null, Array.Empty<string>()))
			{
				if (_isBusy)
				{
					_animationOpacity.RunAction();
				}
				else
				{
					_animationOpacity.RunAction2();
				}
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool IsSupported
	{
		get
		{
			return _isSupported;
		}
		private set
		{
			if (SetProperty(ref _isSupported, value, "IsSupported", null, Array.Empty<string>()))
			{
				RunActionString(new string[3] { "IsDetectStateVisible", "IsProfileFailureVisible", "IsWorkspaceVisible" });
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string SupportReason
	{
		get
		{
			return _supportReason;
		}
		private set
		{
			SetProperty(ref _supportReason, value, "SupportReason", null, Array.Empty<string>());
		}
	}

	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		private set
		{
			SetProperty(ref _statusMessage, value, "StatusMessage", null, Array.Empty<string>());
		}
	}

	public string LastBackupPath
	{
		get
		{
			return _lastBackupPath;
		}
		private set
		{
			SetProperty(ref _lastBackupPath, value, "LastBackupPath", null, Array.Empty<string>());
		}
	}

	public CurrentPcMode SelectedWorkMode
	{
		get
		{
			return _selectedWorkMode;
		}
		set
		{
			if (SetProperty(ref _selectedWorkMode, value, "SelectedWorkMode", null, Array.Empty<string>()))
			{
				RunActionString(new string[5] { "IsCurrentPcMode", "IsEditorMode", "IsDetectStateVisible", "IsProfileFailureVisible", "IsWorkspaceVisible" });
				CommandManager.InvalidateRequerySuggested();
				long value2 = Interlocked.Increment(ref _selectedWorkMode2);
				if (_selectedWorkMode == CurrentPcMode.CurrentPc)
				{
					ApplyInt64Async(value2);
				}
			}
		}
	}

	public bool IsCurrentPcMode => SelectedWorkMode == CurrentPcMode.CurrentPc;

	public bool IsEditorMode => SelectedWorkMode == CurrentPcMode.Editor;

	public BasicMode SelectedSettingsDisplayMode
	{
		get
		{
			return _selectedSettingsDisplayMode;
		}
		set
		{
			if (SetProperty(ref _selectedSettingsDisplayMode, value, "SelectedSettingsDisplayMode", null, Array.Empty<string>()))
			{
				SetSelectedNode2();
				ResetState3();
			}
		}
	}

	public bool IsDetectStateVisible
	{
		get
		{
			if (IsCurrentPcMode && !IsSupported)
			{
				return !HasFirmwareSchema;
			}
			return false;
		}
	}

	public bool HasProfileLoadError => _hasProfileLoadError != null;

	public bool IsProfileFailureVisible
	{
		get
		{
			if (!HasFirmwareSchema)
			{
				return IsValidCurrentPcMode2(SelectedWorkMode, IsSupported, HasProfileLoadError);
			}
			return false;
		}
	}

	public bool IsWorkspaceVisible
	{
		get
		{
			if (!HasFirmwareSchema)
			{
				return IsValidCurrentPcMode(SelectedWorkMode, IsSupported, HasProfileLoadError);
			}
			return true;
		}
	}

	public bool HasFirmwareSchema => _hasFirmwareSchema.IsActive;

	public bool IsFirmwareNavigation
	{
		get
		{
			if (HasFirmwareSchema)
			{
				return SelectedNavigationMode == FirmwareMode.Firmware;
			}
			return false;
		}
	}

	public FirmwareMode SelectedNavigationMode
	{
		get
		{
			return _selectedNavigationMode;
		}
		set
		{
			if (SetProperty(ref _selectedNavigationMode, value, "SelectedNavigationMode", null, Array.Empty<string>()))
			{
				RunActionString(new string[1] { "IsFirmwareNavigation" });
				SelectedNode = null;
				SetSelectedNode2();
				ResetState3();
			}
		}
	}

	public string MotherboardSummary => FormatText9("BiosFailureMotherboard", new object[1] { FormatText7(_motherboardSummary) });

	public string BiosVersionSummary => FormatText9("BiosFailureVersion", new object[1] { FormatText8(_motherboardSummary) });

	public string ProfileErrorMessage => FormatTextNotSupportedVendorMode(_hasProfileLoadError?.GetNotSupportedVendorMode() ?? NotSupportedVendorMode.Unknown, "BiosStatusExportFailed");

	public string ProfileErrorCode => FormatText9("BiosFailureErrorCode", new object[1] { _hasProfileLoadError?.GetNotSupportedVendorMode() ?? NotSupportedVendorMode.Unknown });

	public bool ShowAsusHiiFix
	{
		get
		{
			bool result;
			if (result = HasProfileLoadError && IsValidIsSupportedModel(_motherboardSummary))
			{
				NotSupportedVendorMode notSupportedVendorMode = _hasProfileLoadError.GetNotSupportedVendorMode();
				bool flag = ((notSupportedVendorMode == NotSupportedVendorMode.NotSupportedFirmware || notSupportedVendorMode == NotSupportedVendorMode.HiiUnavailable || notSupportedVendorMode == NotSupportedVendorMode.ExportFailed) ? true : false);
				result = flag;
			}
			return result;
		}
	}

	public bool ShowDriverFailureFix
	{
		get
		{
			if (HasProfileLoadError)
			{
				return _hasProfileLoadError.GetNotSupportedVendorMode() == NotSupportedVendorMode.DriverLoadFailed;
			}
			return false;
		}
	}

	public bool HasPendingChanges => _hasPendingChanges.Count > 0;

	public IReadOnlyDictionary<string, string> PendingChanges => _hasPendingChanges;

	public ParentIdModel CurrentCategoryContext
	{
		get
		{
			return _currentCategoryContext;
		}
		private set
		{
			if (SetProperty(ref _currentCategoryContext, value, "CurrentCategoryContext", null, Array.Empty<string>()))
			{
				RunActionString(new string[2] { "CurrentCategoryTitle", "CanGoCategoryBack" });
			}
		}
	}

	public string CurrentCategoryTitle
	{
		get
		{
			ParentIdModel currentCategoryContext = CurrentCategoryContext;
			string text;
			if (currentCategoryContext != null)
			{
				text = currentCategoryContext.Title;
				if (text != null)
				{
					goto IL_0027;
				}
			}
			text = FormatText10("BiosCategoriesRoot", "BIOS categories");
			goto IL_0027;
			IL_0027:
			return text;
		}
	}

	public bool CanGoCategoryBack => _canGoCategoryBack.Count > 0;

	public ParentIdModel SelectedNode
	{
		get
		{
			return _selectedNode;
		}
		private set
		{
			if (SetProperty(ref _selectedNode, value, "SelectedNode", null, Array.Empty<string>()))
			{
				ResetState3();
				ResetState2();
			}
		}
	}

	public string SearchQuery
	{
		get
		{
			return _searchQuery;
		}
		set
		{
			if (SetProperty(ref _searchQuery, value, "SearchQuery", null, Array.Empty<string>()))
			{
				ResetState3();
			}
		}
	}

	public BiosService2(BiosService biosService, BiosService7 biosService7 = null, BiosService9 biosService9 = null, BiosService3 biosService3 = null, UEFIExtractService uEFIExtractService = null, IsActiveModel isActiveModel = null)
	{
		_biosService = biosService ?? throw new ArgumentNullException("orchestrator");
		_biosService7 = biosService7 ?? new BiosService7();
		_biosService9 = biosService9 ?? new BiosService9();
		_biosService3 = biosService3 ?? new BiosService3();
		_uEFIExtractService = uEFIExtractService ?? new UEFIExtractService();
		_hasFirmwareSchema = isActiveModel ?? new IsActiveModel();
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
		_animationOpacity.RunAction3();
		Settings = new ObservableCollection<KeyModel18>();
		Backups = new ObservableCollection<BackupPathModel>();
		NavigationRoots = new ObservableCollection<ParentIdModel>();
		CurrentCategoryItems = new ObservableCollection<ParentIdModel>();
		SelectedNodeBreadcrumbs = new ObservableCollection<NodeModel>();
		DetectCommand = new RelayCommand(ExecuteDetect, CanExecuteDetect);
		RefreshProfileCommand = new RelayCommand(ExecuteRefreshProfile, CanExecuteRefreshProfile);
		ApplyChangesCommand = new RelayCommand(ExecuteApplyChanges, CanExecuteApplyChanges);
		RestoreBackupCommand = new RelayCommand(ExecuteRestoreBackup, CanExecuteRestoreBackup);
		RefreshBackupsCommand = new RelayCommand(ExecuteRefreshBackups, CanExecuteRefreshBackups);
		CopyProfileDiagnosticsCommand = new RelayCommand(ExecuteCopyProfileDiagnostics, CanExecuteCopyProfileDiagnostics);
		OpenCategoryCommand = new RelayCommand(ExecuteOpenCategory, CanExecuteOpenCategory);
		GoCategoryBackCommand = new RelayCommand(ExecuteGoCategoryBack, CanExecuteGoCategoryBack);
	}

	internal static bool IsValidCurrentPcMode(CurrentPcMode currentPcMode, bool flag, bool flag2)
	{
		if (currentPcMode != CurrentPcMode.Editor)
		{
			if (flag)
			{
				return !flag2;
			}
			return false;
		}
		return true;
	}

	internal static bool IsValidCurrentPcMode2(CurrentPcMode currentPcMode, bool flag, bool flag2)
	{
		return currentPcMode == CurrentPcMode.CurrentPc && flag && flag2;
	}

	public async Task UpdateAsync3()
	{
		if (IsBusy)
		{
			return;
		}
		AppLogger.Info("[BIOS] Module initialization requested.");
		RunAction3();
		SetStatusMessageString(LocalizationService.GetString("BiosStatusLoadingModule"));
		IsBusy = true;
		try
		{
			await UpdateAsync7();
			if (IsSupported)
			{
				try
				{
					await ValidateAsyncBoolean(null);
				}
				catch (Exception exception)
				{
					RunActionString("BiosStatusExportFailed", exception);
				}
			}
			await ResetStateAsyncBoolean(enabled: false);
		}
		catch (Exception exception2)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusInitializationFailed"), exception2);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public void RemoveEntry(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		List<KeyModel18> list = _list.Where((KeyModel18 keyModel1893) => string.Equals(keyModel1893.Key, value, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		KeyModel18 keyModel1895 = (_hasFirmwareSchema.IsActive ? list.FirstOrDefault((KeyModel18 keyModel1841) => keyModel1841.IsSchemaEditable && keyModel1841.IsSchemaVisible) : list[0]);
		if (keyModel1895 == null)
		{
			SetStatusMessage2(list[0].SchemaToolTip);
			return;
		}
		string text2 = FormatText12(keyModel1895, text);
		if (!string.IsNullOrWhiteSpace(text2) && list.All((KeyModel18 keyModel1894) => MatchesString(keyModel1894.CurrentValue, FormatText12(keyModel1894, text2))))
		{
			text2 = null;
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			_hasPendingChanges.Remove(value);
			CleanupResourcesString(value, flag: false, null);
			RunActionString(new string[1] { "HasPendingChanges" });
			CommandManager.InvalidateRequerySuggested();
			RemoveEntry2();
		}
		else
		{
			_hasPendingChanges[value] = FormatText11(keyModel1895, text2);
			CleanupResourcesString(value, flag: true, text2);
			RunActionString(new string[1] { "HasPendingChanges" });
			CommandManager.InvalidateRequerySuggested();
			RemoveEntry2();
		}
	}

	public async Task UpdateAsyncString(string value)
	{
		if (IsBusy)
		{
			return;
		}
		AppLogger.Info("[BIOS Schema] Firmware import requested: " + value);
		SetStatusMessageString(LocalizationService.GetString("BiosSchemaStatusAnalyzing"));
		IsBusy = true;
		try
		{
			ErrorMessageModel5 errorMessageModel = await _uEFIExtractService.ResolveErrorMessageModel5Async(value, _cts.Token);
			if (errorMessageModel.GetFlag() && errorMessageModel.GetSchemaVersionModel5() != null)
			{
				_schemaVersionModel5 = errorMessageModel.GetSchemaVersionModel5();
				CoreController8 coreController = _hasFirmwareSchema.ResolveCoreController8(_schemaVersionModel5, _list);
				_selectedNavigationMode = FirmwareMode.Firmware;
				_selectedSettingsDisplayMode = BasicMode.Full;
				SelectedNode = null;
				_biosService9.CleanupResources(_list);
				SetSelectedNode2();
				CleanupResources();
				ResetState3();
				RunActionString(new string[7] { "HasFirmwareSchema", "IsFirmwareNavigation", "SelectedNavigationMode", "SelectedSettingsDisplayMode", "IsDetectStateVisible", "IsWorkspaceVisible", "IsProfileFailureVisible" });
				SetStatusMessage(FormatText9("BiosSchemaStatusReadyV3", new object[2]
				{
					coreController.GetNumber3(),
					coreController.GetNumber4()
				}));
			}
			else
			{
				SetStatusMessage2(FormatText9("BiosSchemaStatusFailed", new object[1] { errorMessageModel.ErrorMessage }));
			}
		}
		catch (OperationCanceledException)
		{
			SetStatusMessage2(LocalizationService.GetString("BiosSchemaStatusCanceled"));
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosSchemaStatusFailedGeneric"), exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public void SetSelectedNode(ParentIdModel parentIdModel)
	{
		if (parentIdModel == null)
		{
			return;
		}
		foreach (ParentIdModel value in _cache.Values)
		{
			value.IsSelected = false;
		}
		parentIdModel.IsSelected = true;
		SelectedNode = parentIdModel;
		SetCurrentCategoryContext(parentIdModel);
	}

	public void OpenCategory(ParentIdModel parentIdModel)
	{
		if (parentIdModel != null)
		{
			SetSelectedNode(parentIdModel);
		}
	}

	public void GoCategoryBack()
	{
		if (CanGoCategoryBack)
		{
			ParentIdModel parentIdModel = GetParentIdModel();
			if (parentIdModel != null)
			{
				SetSelectedNode(parentIdModel);
			}
		}
	}

	public async Task DetectAsync()
	{
		if (IsBusy)
		{
			return;
		}
		AppLogger.Info("[BIOS] Detect support requested.");
		SetStatusMessageString(LocalizationService.GetString("BiosStatusDetectingSupport"));
		IsBusy = true;
		try
		{
			await UpdateAsync7();
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusDetectFailed"), exception);
			IsSupported = false;
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task RefreshProfileAsync()
	{
		if (IsBusy || !IsCurrentPcMode || !IsSupported)
		{
			return;
		}
		AppLogger.Info("[BIOS] Refresh profile requested.");
		SetStatusMessageString(LocalizationService.GetString("BiosStatusRefreshingProfile"));
		IsBusy = true;
		try
		{
			await ValidateAsyncBoolean(null);
		}
		catch (Exception exception)
		{
			RunActionString("BiosStatusRefreshFailed", exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task UpdateAsync4(string value)
	{
		if (IsBusy || !IsCurrentPcMode)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			SetStatusMessage2(LocalizationService.GetString("BiosStatusExportPathEmpty"));
			return;
		}
		SetStatusMessageString(LocalizationService.GetString("BiosStatusExportingProfile"));
		IsBusy = true;
		try
		{
			if (await ValidateAsync())
			{
				await Task.Run(delegate
				{
					EnsureDirectory(value);
					File.Copy(_settingsModel4.GetText(), value, overwrite: true);
				}, _cts.Token);
				SetStatusMessage(FormatText9("BiosStatusExportSaved", new object[1] { value }));
			}
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusExportFailed"), exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task UpdateAsync5(string value)
	{
		if (IsBusy)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
		{
			if (ContainsItemString(value))
			{
				SetStatusMessageString(LocalizationService.GetString("BiosStatusImportingFile"));
				IsBusy = true;
				try
				{
					SettingsModel4 settingsModel = await _biosService.ResolveSettingsModel4AsyncString(value, _cts.Token);
					if (settingsModel?.Settings != null && settingsModel.Settings.Count != 0)
					{
						ResetState(settingsModel, (Kind)2);
						SelectedWorkMode = CurrentPcMode.Editor;
						SetStatusMessage(FormatText9("BiosStatusEditorProfileLoaded", new object[1] { _list.Count }));
					}
					else
					{
						SetStatusMessage2(LocalizationService.GetString("BiosStatusImportEmptyProfile"));
					}
					return;
				}
				catch (Exception exception)
				{
					SetStatusMessage3(LocalizationService.GetString("BiosStatusEditorImportFailed"), exception);
					return;
				}
				finally
				{
					IsBusy = false;
				}
			}
			SetStatusMessage2(LocalizationService.GetString("BiosStatusImportUnsupportedFormat"));
		}
		else
		{
			SetStatusMessage2(LocalizationService.GetString("BiosStatusEditorFileNotFound"));
		}
	}

	public async Task UpdateAsync6(string value)
	{
		if (IsBusy || !IsEditorMode)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			SetStatusMessage2(LocalizationService.GetString("BiosStatusSavePathEmpty"));
			return;
		}
		if (_settingsModel4 != null && !string.IsNullOrWhiteSpace(_settingsModel4.GetText()) && File.Exists(_settingsModel4.GetText()))
		{
			SetStatusMessageString(LocalizationService.GetString("BiosStatusSavingFile"));
			IsBusy = true;
			try
			{
				EnsureDirectory(value);
				if (_hasPendingChanges.Count != 0)
				{
					DictionaryEntry5 dictionaryEntry = new DictionaryEntry5();
					dictionaryEntry.SetText(_settingsModel4.GetText());
					dictionaryEntry.SetDictionary(_hasPendingChanges.ToDictionary((KeyValuePair<string, string> keyValuePair42) => keyValuePair42.Key, (KeyValuePair<string, string> keyValuePair43) => keyValuePair43.Value, StringComparer.OrdinalIgnoreCase));
					DictionaryEntry5 dictionaryEntry2 = dictionaryEntry;
					await _biosService.DeletePathAsync(dictionaryEntry2, value, _cts.Token);
					SetStatusMessage(FormatText9("BiosStatusFileSavedWithChanges", new object[2] { _hasPendingChanges.Count, value }));
				}
				else
				{
					await Task.Run(delegate
					{
						File.Copy(_settingsModel4.GetText(), value, overwrite: true);
					}, _cts.Token);
					SetStatusMessage(FormatText9("BiosStatusFileSaved", new object[1] { value }));
				}
				return;
			}
			catch (Exception exception)
			{
				SetStatusMessage3(LocalizationService.GetString("BiosStatusFileSaveFailed"), exception);
				return;
			}
			finally
			{
				IsBusy = false;
			}
		}
		SetStatusMessage2(LocalizationService.GetString("BiosStatusEditorProfileNotLoaded"));
	}

	public async Task ResetStateAsync(string value)
	{
		if (IsBusy || !IsCurrentPcMode)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
		{
			if (ContainsItemString(value))
			{
				SetStatusMessageString(LocalizationService.GetString("BiosStatusApplyingImportOverlay"));
				IsBusy = true;
				try
				{
					if (!(await ValidateAsync()))
					{
						return;
					}
					SettingsModel4 settingsModel = await _biosService.ResolveSettingsModel4AsyncString(value, _cts.Token);
					if (settingsModel?.Settings != null && settingsModel.Settings.Count != 0)
					{
						List<KeyModel18> list = _list.Where((KeyModel18 keyModel1844) => !keyModel1844.IsSchemaSynthetic).ToList();
						if (!TryGetValueReadOnlyCollection(list, settingsModel.Settings, out var map, out var map2, out var text))
						{
							SetStatusMessage2(FormatText9("BiosStatusImportRejected", new object[1] { text }));
							return;
						}
						_hasPendingChanges.Clear();
						int num = 0;
						foreach (KeyModel18 item in list)
						{
							if (map.TryGetValue(item.StableId, out var value2) && map2.TryGetValue(item.StableId, out var value3))
							{
								string text2 = FormatText12(value2, value3.CurrentValue);
								if (!string.IsNullOrWhiteSpace(text2) && !MatchesString(value2.CurrentValue, text2))
								{
									_hasPendingChanges[item.Key] = FormatText11(value2, text2);
									num++;
								}
							}
						}
						CleanupResources();
						RunActionString(new string[1] { "HasPendingChanges" });
						CommandManager.InvalidateRequerySuggested();
						RemoveEntry2();
						SetStatusMessage((num > 0) ? FormatText9("BiosStatusImportOverlayReady", new object[1] { num }) : LocalizationService.GetString("BiosStatusImportOverlayNoDifferences"));
					}
					else
					{
						SetStatusMessage2(LocalizationService.GetString("BiosStatusImportEmptyProfile"));
					}
					return;
				}
				catch (Exception exception)
				{
					SetStatusMessage3(LocalizationService.GetString("BiosStatusImportOverlayFailed"), exception);
					return;
				}
				finally
				{
					IsBusy = false;
				}
			}
			SetStatusMessage2(LocalizationService.GetString("BiosStatusImportUnsupportedFormat"));
		}
		else
		{
			SetStatusMessage2(LocalizationService.GetString("BiosStatusImportFileNotFound"));
		}
	}

	public async Task Apply()
	{
		RemoveEntry2();
		if (IsBusy || !IsCurrentPcMode || _settingsModel4 == null || _hasPendingChanges.Count == 0)
		{
			return;
		}
		AppLogger.Info($"[BIOS] Apply requested for {_hasPendingChanges.Count} pending BIOS change(s).");
		SetStatusMessageString(LocalizationService.GetString("BiosStatusApplyingChanges"));
		IsBusy = true;
		try
		{
			DictionaryEntry5 dictionaryEntry = new DictionaryEntry5();
			dictionaryEntry.SetText(_settingsModel4.GetText());
			dictionaryEntry.SetDictionary(_hasPendingChanges.ToDictionary((KeyValuePair<string, string> keyValuePair45) => keyValuePair45.Key, (KeyValuePair<string, string> keyValuePair46) => keyValuePair46.Value, StringComparer.OrdinalIgnoreCase));
			DictionaryEntry5 dictionaryEntry2 = dictionaryEntry;
			ErrorMessageModel3 errorMessageModel = await _biosService.ResolveErrorMessageModel3Async(dictionaryEntry2, _cts.Token);
			if (!errorMessageModel.GetFlag())
			{
				AppLogger.Warn($"[BIOS] Apply failed ({errorMessageModel.GetNotSupportedVendorMode()}): {errorMessageModel.ErrorMessage}");
				SetStatusMessage2(FormatText6(errorMessageModel.GetNotSupportedVendorMode(), "BiosStatusApplyFailed"));
				return;
			}
			_hasPendingChanges.Clear();
			CleanupResources();
			try
			{
				await ResetStateAsyncBoolean(enabled: false);
			}
			catch (Exception ex)
			{
				AppLogger.Warn("[BIOS] Failed to refresh backups after apply: " + ex.Message);
			}
			SetStatusMessage(LocalizationService.GetString("BiosStatusApplySucceeded"));
			RunActionString(new string[1] { "HasPendingChanges" });
			CommandManager.InvalidateRequerySuggested();
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusApplyFailed"), exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task Restore(string value)
	{
		if (IsBusy)
		{
			return;
		}
		string text = (string.IsNullOrWhiteSpace(value) ? LastBackupPath : value);
		if (string.IsNullOrWhiteSpace(text))
		{
			SetStatusMessage2(LocalizationService.GetString("BiosStatusNoBackupSelected"));
			return;
		}
		AppLogger.Info("[BIOS] Restore requested from backup: " + text);
		SetStatusMessageString(LocalizationService.GetString("BiosStatusRestoringBackup"));
		IsBusy = true;
		try
		{
			ErrorMessageModel4 errorMessageModel = await _biosService.CopyFileAsync(text, _cts.Token);
			if (errorMessageModel.GetFlag())
			{
				SetStatusMessage(LocalizationService.GetString("BiosStatusBackupRestored"));
				return;
			}
			AppLogger.Warn($"[BIOS] Restore failed ({errorMessageModel.GetNotSupportedVendorMode()}): {errorMessageModel.ErrorMessage}");
			SetStatusMessage2(FormatText6(errorMessageModel.GetNotSupportedVendorMode(), "BiosStatusRestoreFailed"));
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusRestoreFailed"), exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task RefreshBackupsAsync()
	{
		if (IsBusy)
		{
			return;
		}
		AppLogger.Info("[BIOS] Refresh backups requested.");
		SetStatusMessageString(LocalizationService.GetString("BiosStatusLoadingBackups"));
		IsBusy = true;
		try
		{
			await ResetStateAsyncBoolean(enabled: true);
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusBackupsLoadFailed"), exception);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public async Task<IReadOnlyList<string>> WriteFileAsync(string value, string text)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(value) && Directory.Exists(value))
		{
			string text2 = (string.IsNullOrWhiteSpace(text) ? Path.Combine(ParsedProfileDebugHelper.GetString6(), "ImportedNvram") : text);
			Directory.CreateDirectory(text2);
			List<string> list2 = Directory.EnumerateFiles(value, "*", SearchOption.TopDirectoryOnly).Where(ContainsItem).OrderBy((string value47) => value47, StringComparer.OrdinalIgnoreCase)
				.ToList();
			if (list2.Count == 0)
			{
				AppLogger.Warn("[BIOS] External NVRAM import skipped: no candidate files in " + value + ".");
				return list;
			}
			AppLogger.Info($"[BIOS] External NVRAM import started for {list2.Count} file(s) from {value}.");
			List<object> list3 = new List<object>();
			List<SettingsItem> list4 = new List<SettingsItem>();
			for (int i = 0; i < list2.Count; i++)
			{
				_cts.Token.ThrowIfCancellationRequested();
				string text3 = list2[i];
				string text4 = BuildText(text3);
				int num = i + 1;
				string text5 = Path.Combine(text2, $"{num:D3}_{text4}.categorized-debug.json");
				string text6 = Path.Combine(text2, $"{num:D3}_{text4}.parse-debug.json");
				try
				{
					SettingsModel4 settingsModel = await _biosService.ResolveSettingsModel4Async(text3, _cts.Token);
					List<KeyModel18> list5 = settingsModel.Settings.OrderBy((KeyModel18 keyModel1848) => keyModel1848.OrderIndex).ToList();
					if (File.Exists(ParsedProfileDebugHelper.GetText5()))
					{
						File.Copy(ParsedProfileDebugHelper.GetText5(), text6, overwrite: true);
						list.Add(text6);
					}
					SettingsItem settingsItem50 = new SettingsItem();
					settingsItem50.SetText(text3);
					settingsItem50.SetTextString(text4);
					settingsItem50.SetNumber(num);
					settingsItem50.SetText2(text5);
					settingsItem50.SetText3(text6);
					settingsItem50.SetSettingsModel4(settingsModel);
					settingsItem50.Settings = list5;
					list4.Add(settingsItem50);
					list3.Add(new
					{
						SourceFile = text3,
						SettingsCount = list5.Count,
						Stage = "Parsed",
						MissingContextBeforeCategorization = CalculateValueKeyModel18(list5),
						CategorizedDebugPath = text5,
						ParseDebugSnapshotPath = (File.Exists(text6) ? text6 : string.Empty)
					});
					AppLogger.Info($"[BIOS] External NVRAM profile parsed from {text3}: settings={list5.Count}.");
				}
				catch (Exception ex)
				{
					string text7 = Path.Combine(text2, $"{num:D3}_{text4}.error.txt");
					File.WriteAllText(text7, ex.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					list.Add(text7);
					list3.Add(new
					{
						SourceFile = text3,
						Error = ex.Message,
						ErrorDetailsPath = text7
					});
					AppLogger.Error("[BIOS] External NVRAM import failed for " + text3 + ".", ex);
				}
			}
			if (list4.Count > 0)
			{
				Dictionary<string, SubEntry> dictionary = ResolveDictionary(list4.SelectMany((SettingsItem settingsItem49) => settingsItem49.Settings));
				Dictionary<string, SubEntry> dictionary2 = ResolveDictionaryReadOnlyDictionary(ReadFile(), dictionary);
				WriteFile(dictionary2);
				AppLogger.Info($"[BIOS] Built context hints for external NVRAM import: learned={dictionary.Count}, merged={dictionary2.Count}, persistedPath={ParsedProfileDebugHelper.GetText6()}.");
				foreach (SettingsItem item in list4)
				{
					_cts.Token.ThrowIfCancellationRequested();
					try
					{
						int num2 = CalculateValue(item.Settings, dictionary2);
						int missingContextBeforeFallback = CalculateValueKeyModel18(item.Settings);
						int num3 = CalculateValue2(item.Settings);
						int num4 = KeyModelHelper.CalculateValue(item.Settings);
						ParentIdModelManager parentIdModelManager = _biosService7.ResolveParentIdModelManager(item.Settings);
						int missingContextAfterFallback = CalculateValueKeyModel18(item.Settings);
						int uncategorizedSettingsCount = item.Settings.Count((KeyModel18 keyModel1850) => Validate2(keyModel1850.CategoryNodePath));
						Dictionary<string, int> source = item.Settings.Where((KeyModel18 keyModel1851) => Validate2(keyModel1851.CategoryNodePath)).GroupBy((KeyModel18 keyModel1852) => (!string.IsNullOrWhiteSpace(keyModel1852.FormTitle)) ? keyModel1852.FormTitle.Trim() : "Ungrouped", StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, KeyModel18> grouping53) => grouping53.Key, (IGrouping<string, KeyModel18> grouping54) => grouping54.Count(), StringComparer.OrdinalIgnoreCase);
						var value48 = new
						{
							GeneratedAtUtc = DateTime.UtcNow,
							SourceFile = item.GetText(),
							ProfileSourcePath = item.GetSettingsModel4().GetText(),
							SettingsCount = item.Settings.Count,
							ContextEnrichmentApplied = num2,
							MissingContextBeforeFallback = missingContextBeforeFallback,
							DisplayNameFallbackContextApplied = num3,
							DisambiguatedDisplayNames = num4,
							MissingContextAfterFallback = missingContextAfterFallback,
							NavigationRootsCount = parentIdModelManager.GetList().Count,
							Groups = parentIdModelManager.GetList().Select((ParentIdModel parentIdModel55) => new
							{
								Id = parentIdModel55.Id,
								Title = parentIdModel55.Title,
								NodeType = parentIdModel55.NodeType,
								SettingsCount = parentIdModel55.SettingsCount,
								ChildrenCount = parentIdModel55.Children.Count
							}).ToList(),
							MatchSummary = new
							{
								ExactCount = parentIdModelManager.GetNumber(),
								SimilarityCount = parentIdModelManager.GetNumber2(),
								UncategorizedCount = parentIdModelManager.GetNumber3(),
								UncategorizedTopForms = source.OrderByDescending((KeyValuePair<string, int> keyValuePair56) => keyValuePair56.Value).ThenBy((KeyValuePair<string, int> keyValuePair57) => keyValuePair57.Key, StringComparer.OrdinalIgnoreCase).Take(50)
									.Select((KeyValuePair<string, int> keyValuePair58) => new
									{
										FormTitle = keyValuePair58.Key,
										Count = keyValuePair58.Value
									})
									.ToList()
							},
							Settings = item.Settings.Select((KeyModel18 keyModel1859) => new
							{
								Key = keyModel1859.Key,
								Token = keyModel1859.Token,
								StableId = keyModel1859.StableId,
								DisplayName = keyModel1859.DisplayName,
								UiDisplayName = keyModel1859.UiDisplayName,
								ContextSuffix = keyModel1859.ContextSuffix,
								DuplicateGroupKey = keyModel1859.DuplicateGroupKey,
								Subtitle = keyModel1859.Subtitle,
								CurrentValue = keyModel1859.CurrentValue,
								FormSetTitle = keyModel1859.FormSetTitle,
								FormTitle = keyModel1859.FormTitle,
								CategoryPath = keyModel1859.CategoryPath,
								CategoryNodePath = keyModel1859.CategoryNodePath,
								MatchedCategoryNodePath = keyModel1859.MatchedCategoryNodePath,
								MatchStage = keyModel1859.MatchStage,
								MatchConfidence = keyModel1859.MatchConfidence,
								AllowedValuesCount = (keyModel1859.AllowedValues?.Count ?? 0)
							}).ToList()
						};
						File.WriteAllText(item.GetText3(), JsonConvert.FormatText13(value48, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						list.Add(item.GetText3());
						list3.Add(new
						{
							SourceFile = item.GetText(),
							SettingsCount = item.Settings.Count,
							ExactCount = parentIdModelManager.GetNumber(),
							SimilarityCount = parentIdModelManager.GetNumber2(),
							UncategorizedCount = parentIdModelManager.GetNumber3(),
							UncategorizedSettingsCount = uncategorizedSettingsCount,
							ContextEnrichmentApplied = num2,
							MissingContextBeforeFallback = missingContextBeforeFallback,
							DisplayNameFallbackContextApplied = num3,
							DisambiguatedDisplayNames = num4,
							MissingContextAfterFallback = missingContextAfterFallback,
							CategorizedDebugPath = item.GetText3(),
							ParseDebugSnapshotPath = (File.Exists(item.GetText4()) ? item.GetText4() : string.Empty)
						});
						AppLogger.Info($"[BIOS] External NVRAM categorization finished for {item.GetText()}: settings={item.Settings.Count}, exact={parentIdModelManager.GetNumber()}, similarity={parentIdModelManager.GetNumber2()}, uncategorized={parentIdModelManager.GetNumber3()}, enriched={num2}, fallbackContext={num3}, disambiguated={num4}.");
					}
					catch (Exception ex2)
					{
						string text8 = Path.Combine(text2, $"{item.GetNumber():D3}_{item.GetText2()}.categorization.error.txt");
						File.WriteAllText(text8, ex2.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						list.Add(text8);
						list3.Add(new
						{
							SourceFile = item.GetText(),
							Stage = "Categorization",
							Error = ex2.Message,
							ErrorDetailsPath = text8
						});
						AppLogger.Error("[BIOS] External NVRAM categorization failed for " + item.GetText() + ".", ex2);
					}
				}
			}
			string text9 = Path.Combine(text2, "summary.json");
			File.WriteAllText(text9, JsonConvert.FormatText13(new
			{
				GeneratedAtUtc = DateTime.UtcNow,
				SourceDirectory = value,
				FilesProcessed = list2.Count,
				Reports = list3
			}, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			list.Add(text9);
			AppLogger.Info($"[BIOS] External NVRAM import completed. Artifacts: {list.Count}. Summary: {text9}");
			return list;
		}
		AppLogger.Warn("[BIOS] External NVRAM import skipped: source directory not found (" + (value ?? "<null>") + ").");
		return list;
	}

	private static Dictionary<string, SubEntry> ResolveDictionary(IEnumerable<KeyModel18> items)
	{
		Dictionary<string, SubEntry> dictionary = new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (items == null)
		{
			return dictionary;
		}
		foreach (KeyModel18 item in items)
		{
			if (item == null || !IsValidKeyModel18(item))
			{
				continue;
			}
			SubEntry subEntry = new SubEntry();
			string formSetTitle = item.FormSetTitle;
			string text;
			if (formSetTitle != null)
			{
				text = formSetTitle.Trim();
				if (text != null)
				{
					goto IL_0063;
				}
			}
			text = string.Empty;
			goto IL_0063;
			IL_0063:
			subEntry.SetText(text);
			string formTitle = item.FormTitle;
			string text2;
			if (formTitle != null)
			{
				text2 = formTitle.Trim();
				if (text2 != null)
				{
					goto IL_0084;
				}
			}
			text2 = string.Empty;
			goto IL_0084;
			IL_0084:
			subEntry.SetTextString(text2);
			SubEntry subEntry2 = subEntry;
			AddEntry(dictionary, hashSet, FormatText(item), subEntry2);
			AddEntry(dictionary, hashSet, FormatTextKeyModel18(item), subEntry2);
			AddEntry(dictionary, hashSet, FormatText3(item), subEntry2);
			AddEntry(dictionary, hashSet, FormatText2(item), subEntry2);
			AddEntry(dictionary, hashSet, FormatText4(item), subEntry2);
		}
		foreach (string item2 in hashSet)
		{
			dictionary.Remove(item2);
		}
		return dictionary;
	}

	private Dictionary<string, SubEntry> ReadFile()
	{
		try
		{
			ParsedProfileDebugHelper.EnsureDirectory();
			if (!File.Exists(ParsedProfileDebugHelper.GetText6()))
			{
				return new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
			}
			string value = File.ReadAllText(ParsedProfileDebugHelper.GetText6(), Encoding.UTF8);
			if (string.IsNullOrWhiteSpace(value))
			{
				return new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
			}
			GeneratedAtUtcItem generatedAtUtcItem = JsonConvert.DeserializeObject<GeneratedAtUtcItem>(value);
			if (generatedAtUtcItem?.Entries != null && generatedAtUtcItem.Entries.Count != 0)
			{
				Dictionary<string, SubEntry> dictionary = new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (KeyItem entry in generatedAtUtcItem.Entries)
				{
					if (entry == null || !ValidateString(entry.Key))
					{
						continue;
					}
					string key = entry.Key;
					SubEntry subEntry = new SubEntry();
					string formSetTitle = entry.FormSetTitle;
					string text;
					if (formSetTitle != null)
					{
						text = formSetTitle.Trim();
						if (text != null)
						{
							goto IL_00dd;
						}
					}
					text = string.Empty;
					goto IL_00dd;
					IL_00dd:
					subEntry.SetText(text);
					string formTitle = entry.FormTitle;
					string text2;
					if (formTitle != null)
					{
						text2 = formTitle.Trim();
						if (text2 != null)
						{
							goto IL_00fe;
						}
					}
					text2 = string.Empty;
					goto IL_00fe;
					IL_00fe:
					subEntry.SetTextString(text2);
					AddEntry(dictionary, hashSet, key, subEntry);
				}
				foreach (string item in hashSet)
				{
					dictionary.Remove(item);
				}
				return dictionary;
			}
			return new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load persistent context hints cache: " + ex.Message);
			return new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private void WriteFile(IReadOnlyDictionary<string, SubEntry> map)
	{
		try
		{
			ParsedProfileDebugHelper.EnsureDirectory();
			string contents = JsonConvert.FormatText13(new GeneratedAtUtcItem
			{
				GeneratedAtUtc = DateTime.UtcNow,
				Entries = (map ?? new Dictionary<string, SubEntry>()).Where((KeyValuePair<string, SubEntry> keyValuePair60) => ValidateString(keyValuePair60.Key) && keyValuePair60.Value != null).OrderBy((KeyValuePair<string, SubEntry> keyValuePair61) => keyValuePair61.Key, StringComparer.OrdinalIgnoreCase).Select((KeyValuePair<string, SubEntry> keyValuePair62) => new KeyItem
				{
					Key = keyValuePair62.Key,
					FormSetTitle = keyValuePair62.Value.GetText(),
					FormTitle = keyValuePair62.Value.GetText2()
				})
					.ToList()
			}, (JsonSerializerResult3)0);
			File.WriteAllText(ParsedProfileDebugHelper.GetText6(), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to save persistent context hints cache: " + ex.Message);
		}
	}

	private static Dictionary<string, SubEntry> ResolveDictionaryReadOnlyDictionary(IReadOnlyDictionary<string, SubEntry> map, IReadOnlyDictionary<string, SubEntry> map2)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.Cache = new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		localClosure._set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		CleanupResourcesReadOnlyDictionary(map, ref localClosure);
		CleanupResourcesReadOnlyDictionary(map2, ref localClosure);
		foreach (string item in localClosure._set)
		{
			localClosure.Cache.Remove(item);
		}
		return localClosure.Cache;
	}

	private static SubEntry ResolveSubEntry(SubEntry subEntry)
	{
		if (subEntry == null)
		{
			return null;
		}
		SubEntry subEntry2 = new SubEntry();
		string text = subEntry.GetText();
		string text2;
		if (text != null)
		{
			text2 = text.Trim();
			if (text2 != null)
			{
				goto IL_0026;
			}
		}
		text2 = string.Empty;
		goto IL_0026;
		IL_0047:
		string text3;
		subEntry2.SetTextString((string)text3);
		return subEntry2;
		IL_0026:
		subEntry2.SetText(text2);
		string text4 = subEntry.GetText2();
		if (text4 != null)
		{
			text3 = text4.Trim();
			if (text3 != null)
			{
				goto IL_0047;
			}
		}
		text3 = string.Empty;
		goto IL_0047;
	}

	private static int CalculateValue(IEnumerable<KeyModel18> items, IReadOnlyDictionary<string, SubEntry> map)
	{
		if (items != null && map != null && map.Count != 0)
		{
			int num = 0;
			{
				foreach (KeyModel18 item in items)
				{
					if (item != null && !IsValidKeyModel18(item) && TryGetValue(map, item, out var subEntry))
					{
						if (!string.IsNullOrWhiteSpace(subEntry.GetText()))
						{
							item.FormSetTitle = subEntry.GetText();
						}
						if (!string.IsNullOrWhiteSpace(subEntry.GetText2()))
						{
							item.FormTitle = subEntry.GetText2();
						}
						num++;
					}
				}
				return num;
			}
		}
		return 0;
	}

	private static bool TryGetValue(IReadOnlyDictionary<string, SubEntry> map, KeyModel18 keyModel18, out SubEntry subEntry)
	{
		subEntry = null;
		if (map != null && keyModel18 != null && map.Count != 0)
		{
			string[] array = new string[5]
			{
				FormatText(keyModel18),
				FormatTextKeyModel18(keyModel18),
				FormatText3(keyModel18),
				FormatText2(keyModel18),
				FormatText4(keyModel18)
			};
			int num = 0;
			while (true)
			{
				if (num < array.Length)
				{
					string text = array[num];
					if (!string.IsNullOrWhiteSpace(text) && map.TryGetValue(text, out subEntry))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static void AddEntry(IDictionary<string, SubEntry> map, ISet<string> set, string text2, SubEntry subEntry)
	{
		if (!string.IsNullOrWhiteSpace(text2) && subEntry != null && !string.IsNullOrWhiteSpace(subEntry.GetText2()) && !set.Contains(text2))
		{
			if (!map.TryGetValue(text2, out var value))
			{
				map[text2] = subEntry;
			}
			else if (!string.Equals(value.GetText(), subEntry.GetText(), StringComparison.OrdinalIgnoreCase) || !string.Equals(value.GetText2(), subEntry.GetText2(), StringComparison.OrdinalIgnoreCase))
			{
				map.Remove(text2);
				set.Add(text2);
			}
		}
	}

	private static bool IsValidKeyModel18(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return false;
		}
		return !string.IsNullOrWhiteSpace(keyModel18.FormTitle);
	}

	private static int CalculateValueKeyModel18(IEnumerable<KeyModel18> items)
	{
		return items?.Count((KeyModel18 keyModel1863) => keyModel1863 != null && !IsValidKeyModel18(keyModel1863)) ?? 0;
	}

	private static int CalculateValue2(IEnumerable<KeyModel18> items)
	{
		if (items == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyModel18 item in items)
		{
			if (item != null && !IsValidKeyModel18(item))
			{
				string text = item.DisplayName?.Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					item.FormSetTitle = "Setup";
					item.FormTitle = text;
					num++;
				}
			}
		}
		return num;
	}

	private static string FormatText(KeyModel18 keyModel18)
	{
		if (keyModel18 != null && !string.IsNullOrWhiteSpace(keyModel18.StableId))
		{
			return "stable:" + keyModel18.StableId.Trim();
		}
		return string.Empty;
	}

	private static string FormatTextKeyModel18(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return string.Empty;
		}
		string text = FormatTextString(keyModel18.Token);
		string text2 = FormatTextString(keyModel18.OffsetRaw);
		string text3 = FormatTextString(keyModel18.WidthRaw);
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
		{
			return "tokoff:" + text + "|" + text2 + "|" + text3;
		}
		return string.Empty;
	}

	private static string FormatText2(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return string.Empty;
		}
		string text = FormatTextString(keyModel18.Token);
		string text2 = FormatTextString(keyModel18.DisplayName);
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			return "tokname:" + text + "|" + text2;
		}
		return string.Empty;
	}

	private static string FormatText3(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return string.Empty;
		}
		string text = FormatTextString(keyModel18.Token);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return "token:" + text;
		}
		return string.Empty;
	}

	private static string FormatText4(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return string.Empty;
		}
		string text = FormatTextString(keyModel18.DisplayName);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return "name:" + text;
		}
		return string.Empty;
	}

	private static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim().ToUpperInvariant();
		}
		return string.Empty;
	}

	private static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (!value.StartsWith("stable:", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("tokoff:", StringComparison.OrdinalIgnoreCase))
		{
			return value.StartsWith("token:", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void SetStatusMessage(string value)
	{
		StatusMessage = value;
		AppLogger.Info("[BIOS] " + value);
	}

	private void SetStatusMessageString(string value)
	{
		string text2 = (StatusMessage = (string.IsNullOrWhiteSpace(value) ? LocalizationService.GetString("BiosStatusLoading") : value));
		AppLogger.Info("[BIOS] " + text2);
	}

	private void SetStatusMessage2(string value)
	{
		StatusMessage = value;
		AppLogger.Warn("[BIOS] " + value);
	}

	private void SetStatusMessage3(string value, Exception exception)
	{
		StatusMessage = value;
		AppLogger.Error("[BIOS] " + value, exception);
	}

	private void RunActionString(string value, Exception exception)
	{
		ErrorMessageModel errorMessageModel = new ErrorMessageModel();
		errorMessageModel.SetFlag(enabled: false);
		errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.Unknown);
		errorMessageModel.ErrorMessage = exception.Message;
		ApplyErrorMessageModel(errorMessageModel);
		SetStatusMessage3(LocalizationService.GetString(value), exception);
	}

	private void ApplyErrorMessageModel(ErrorMessageModel errorMessageModel)
	{
		ErrorMessageModel errorMessageModel2 = errorMessageModel;
		if (errorMessageModel2 == null)
		{
			errorMessageModel2 = new ErrorMessageModel();
			errorMessageModel2.SetFlag(enabled: false);
			errorMessageModel2.SetNotSupportedVendorMode(NotSupportedVendorMode.Unknown);
		}
		_hasProfileLoadError = errorMessageModel2;
		ResetState(null, (Kind)0);
		RunActionString(new string[7] { "HasProfileLoadError", "IsProfileFailureVisible", "IsWorkspaceVisible", "ProfileErrorMessage", "ProfileErrorCode", "ShowAsusHiiFix", "ShowDriverFailureFix" });
		CommandManager.InvalidateRequerySuggested();
	}

	private void RunAction2()
	{
		if (_hasProfileLoadError != null)
		{
			_hasProfileLoadError = null;
			RunActionString(new string[7] { "HasProfileLoadError", "IsProfileFailureVisible", "IsWorkspaceVisible", "ProfileErrorMessage", "ProfileErrorCode", "ShowAsusHiiFix", "ShowDriverFailureFix" });
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private void CopyProfileDiagnostics()
	{
		if (_hasProfileLoadError == null)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder("BoosterX BIOS diagnostics").AppendLine().AppendLine("Motherboard: " + FormatText7(_motherboardSummary)).AppendLine("BIOS: " + FormatText8(_motherboardSummary))
				.AppendLine("BIOS vendor: " + _motherboardSummary.GetText())
				.AppendLine($"Error code: {_hasProfileLoadError.GetNotSupportedVendorMode()}");
			int? nullable = _hasProfileLoadError.GetNullable();
			object obj;
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_00bb;
				}
			}
			obj = "N/A";
			goto IL_00bb;
			IL_00bb:
			Clipboard.SetText(stringBuilder.AppendLine("Exit code: " + (string)obj).AppendLine("Error message: " + _hasProfileLoadError.ErrorMessage).AppendLine("SCEWIN output:")
				.Append(FormatText5(_hasProfileLoadError.GetText3()))
				.ToString());
			SetStatusMessage(LocalizationService.GetString("BiosStatusDiagnosticsCopied"));
		}
		catch (Exception exception)
		{
			SetStatusMessage3(LocalizationService.GetString("BiosStatusDiagnosticsCopyFailed"), exception);
		}
	}

	private static string FormatText5(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "N/A";
		}
		string text = value.Trim();
		string text2 = Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
		string text3 = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile).TrimEnd(Path.DirectorySeparatorChar);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			text = text.Replace(text2, "<TEMP>");
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			text = text.Replace(text3, "<USER_PROFILE>");
		}
		if (text.Length > 12000)
		{
			return text.Substring(0, 12000) + Environment.NewLine + "[truncated]";
		}
		return text;
	}

	internal static bool IsValidInt64(long value, long count, bool flag2)
	{
		if (flag2)
		{
			return value == count;
		}
		return false;
	}

	private async Task ApplyInt64Async(long value)
	{
		if (!IsCurrentPcMode || IsBusy || !IsSupported || (_kind == (Kind)1 && _settingsModel4 != null && _list.Count > 0 && !string.IsNullOrWhiteSpace(_settingsModel4.GetText()) && File.Exists(_settingsModel4.GetText())))
		{
			return;
		}
		SetStatusMessageString(LocalizationService.GetString("BiosStatusLoadingProfile"));
		IsBusy = true;
		try
		{
			await ValidateAsyncBoolean(() => IsValidInt64(value, Interlocked.Read(ref _selectedWorkMode2), IsCurrentPcMode));
		}
		catch (Exception exception)
		{
			RunActionString("BiosStatusRefreshFailed", exception);
		}
		finally
		{
			IsBusy = false;
			long num = Interlocked.Read(ref _selectedWorkMode2);
			if (IsCurrentPcMode && value != num)
			{
				ApplyInt64Async(num);
			}
		}
	}

	private async Task<bool> ValidateAsync()
	{
		if (!IsSupported)
		{
			SetStatusMessage2(LocalizationService.GetString("BiosSupportNotAvailable"));
			return false;
		}
		if (_kind == (Kind)1 && _settingsModel4 != null && _list.Count > 0 && !string.IsNullOrWhiteSpace(_settingsModel4.GetText()) && File.Exists(_settingsModel4.GetText()))
		{
			return true;
		}
		await ValidateAsyncBoolean(null);
		return _settingsModel4 != null && !string.IsNullOrWhiteSpace(_settingsModel4.GetText()) && File.Exists(_settingsModel4.GetText());
	}

	private void RunAction3()
	{
		if (_schemaVersionModel5 != null || _hasFirmwareSchema.IsActive)
		{
			_hasFirmwareSchema.ResetState(_list);
			_schemaVersionModel5 = null;
			SetSelectedNode2();
			CleanupResources();
			ResetState3();
			RunActionString(new string[4] { "HasFirmwareSchema", "IsDetectStateVisible", "IsWorkspaceVisible", "IsProfileFailureVisible" });
		}
	}

	private void ResetState(SettingsModel4 settingsModel4, Kind kind)
	{
		if (settingsModel4 == null)
		{
			_settingsModel4 = null;
			_kind = (Kind)0;
			_list.Clear();
			_hasPendingChanges.Clear();
			if (_schemaVersionModel5 != null)
			{
				_hasFirmwareSchema.ResolveCoreController8(_schemaVersionModel5, _list);
			}
			SetSelectedNode2();
			CleanupResources();
			ResetState3();
			RunActionString(new string[1] { "HasPendingChanges" });
			CommandManager.InvalidateRequerySuggested();
			return;
		}
		_settingsModel4 = settingsModel4;
		_kind = kind;
		_hasPendingChanges.Clear();
		_list.Clear();
		foreach (KeyModel18 item in settingsModel4.Settings.OrderBy((KeyModel18 keyModel1864) => keyModel1864.OrderIndex))
		{
			_list.Add(item);
		}
		Dictionary<string, SubEntry> map = ReadFile();
		int num = CalculateValue(_list, map);
		if (num > 0)
		{
			AppLogger.Info($"[BIOS] Applied persistent context hints to BIOS profile: {num} setting(s).");
		}
		int num2 = KeyModelHelper.CalculateValue(_list);
		if (num2 > 0)
		{
			AppLogger.Info($"[BIOS] Applied BIOS display name disambiguation: {num2} setting(s).");
		}
		if (_schemaVersionModel5 != null)
		{
			_hasFirmwareSchema.ResolveCoreController8(_schemaVersionModel5, _list);
		}
		SetSelectedNode2();
		_biosService9.CleanupResources(_list);
		CleanupResources();
		ResetState3();
		RunActionString(new string[1] { "HasPendingChanges" });
		CommandManager.InvalidateRequerySuggested();
	}

	private static bool TryGetValueReadOnlyCollection(IReadOnlyCollection<KeyModel18> items, IReadOnlyCollection<KeyModel18> items2, out Dictionary<string, KeyModel18> map, out Dictionary<string, KeyModel18> map2, out string text4)
	{
		map = new Dictionary<string, KeyModel18>(StringComparer.OrdinalIgnoreCase);
		map2 = new Dictionary<string, KeyModel18>(StringComparer.OrdinalIgnoreCase);
		text4 = string.Empty;
		if (items != null && items2 != null)
		{
			if (items.Count != items2.Count)
			{
				text4 = FormatText9("BiosValidationSettingsCountMismatch", new object[2] { items.Count, items2.Count });
				return false;
			}
			if (!TryGetValueKeyModel18(items, map, out var text5))
			{
				text4 = FormatText9("BiosValidationCurrentProfileNotIndexable", new object[1] { text5 });
				return false;
			}
			if (!TryGetValueKeyModel18(items2, map2, out var text6))
			{
				text4 = FormatText9("BiosValidationImportedProfileNotIndexable", new object[1] { text6 });
				return false;
			}
			List<string> list = map.Keys.Except(map2.Keys, StringComparer.OrdinalIgnoreCase).Take(5).ToList();
			if (list.Count > 0)
			{
				text4 = FormatText9("BiosValidationMissingSettings", new object[1] { list.Count });
				return false;
			}
			List<string> list2 = map2.Keys.Except(map.Keys, StringComparer.OrdinalIgnoreCase).Take(5).ToList();
			if (list2.Count > 0)
			{
				text4 = FormatText9("BiosValidationUnknownSettings", new object[1] { list2.Count });
				return false;
			}
			return true;
		}
		text4 = LocalizationService.GetString("BiosValidationEmptyProfile");
		return false;
	}

	private static bool TryGetValueKeyModel18(IEnumerable<KeyModel18> items, IDictionary<string, KeyModel18> map, out string text2)
	{
		text2 = string.Empty;
		if (items == null)
		{
			text2 = LocalizationService.GetString("BiosValidationSettingsNull");
			return false;
		}
		foreach (KeyModel18 item in items)
		{
			if (item != null)
			{
				string text3 = item.StableId?.Trim();
				if (!string.IsNullOrWhiteSpace(text3))
				{
					if (!map.ContainsKey(text3))
					{
						map[text3] = item;
						continue;
					}
					text2 = FormatText9("BiosValidationDuplicateStableId", new object[1] { text3 });
					return false;
				}
				text2 = FormatText9("BiosValidationEmptyStableId", new object[1] { item.DisplayName });
				return false;
			}
			text2 = LocalizationService.GetString("BiosValidationNullSetting");
			return false;
		}
		return true;
	}

	private static string FormatTextIsSupportedModel(IsSupportedModel isSupportedModel)
	{
		if (isSupportedModel == null)
		{
			return LocalizationService.GetString("BiosSupportUnknown");
		}
		if (isSupportedModel.IsSupported)
		{
			return LocalizationService.GetString("BiosSupportSupported");
		}
		if (isSupportedModel.GetNotSupportedVendorMode() == NotSupportedVendorMode.DriverPermissionDenied)
		{
			return LocalizationService.GetString("BiosSupportAdminRequired");
		}
		if (isSupportedModel.GetNotSupportedVendorMode() == NotSupportedVendorMode.NotSupportedVendor)
		{
			if (!Environment.Is64BitOperatingSystem)
			{
				return LocalizationService.GetString("BiosSupport64BitRequired");
			}
			string text = (string.IsNullOrWhiteSpace(isSupportedModel.GetText()) ? "UNKNOWN" : isSupportedModel.GetText());
			return FormatText9("BiosSupportUnsupportedVendor", new object[1] { text });
		}
		return FormatTextNotSupportedVendorMode(isSupportedModel.GetNotSupportedVendorMode(), "BiosSupportUnknown");
	}

	private static string FormatTextNotSupportedVendorMode(NotSupportedVendorMode notSupportedVendorMode, string text)
	{
		return LocalizationService.GetString(notSupportedVendorMode switch
		{
			NotSupportedVendorMode.NotSupportedVendor => "BiosErrorUnsupportedVendor", 
			NotSupportedVendorMode.NotSupportedFirmware => "BiosErrorUnsupportedFirmware", 
			NotSupportedVendorMode.MissingToolBinary => "BiosErrorMissingTool", 
			NotSupportedVendorMode.DriverLoadFailed => "BiosErrorDriverLoad", 
			NotSupportedVendorMode.DriverPermissionDenied => "BiosErrorAdminRequired", 
			NotSupportedVendorMode.HiiUnavailable => "BiosErrorHiiUnavailable", 
			NotSupportedVendorMode.PlatformIdentificationFailed => "BiosErrorPlatformIdentification", 
			NotSupportedVendorMode.ExportFailed => "BiosErrorExport", 
			NotSupportedVendorMode.ImportBuildFailed => "BiosErrorImport", 
			NotSupportedVendorMode.ApplyFailed => "BiosErrorApply", 
			NotSupportedVendorMode.VariableWriteProtected => "BiosErrorVariableWriteProtected", 
			NotSupportedVendorMode.ValidationMismatch => "BiosErrorValidation", 
			NotSupportedVendorMode.RestoreFailed => "BiosErrorRestore", 
			_ => text, 
		});
	}

	private string FormatText6(NotSupportedVendorMode notSupportedVendorMode, string text)
	{
		if (notSupportedVendorMode == NotSupportedVendorMode.VariableWriteProtected && IsValidIsSupportedModel(_motherboardSummary))
		{
			return LocalizationService.GetString("BiosErrorAsusVariableWriteProtected");
		}
		return FormatTextNotSupportedVendorMode(notSupportedVendorMode, text);
	}

	private static string FormatText7(IsSupportedModel isSupportedModel)
	{
		List<string> list = new string[3]
		{
			isSupportedModel?.GetText2(),
			isSupportedModel?.GetText3(),
			isSupportedModel?.GetText4()
		}.Where((string value65) => !string.IsNullOrWhiteSpace(value65)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		if (list.Count == 0)
		{
			list.AddRange(new string[2]
			{
				isSupportedModel?.GetText5(),
				isSupportedModel?.GetText6()
			}.Where((string value66) => !string.IsNullOrWhiteSpace(value66)).Distinct(StringComparer.OrdinalIgnoreCase));
		}
		if (list.Count != 0)
		{
			return string.Join(" ", list);
		}
		return LocalizationService.GetString("BiosFailureUnknownValue");
	}

	private static string FormatText8(IsSupportedModel isSupportedModel)
	{
		string text = string.Join(" ", new string[2]
		{
			isSupportedModel?.GetText7(),
			isSupportedModel?.GetText8()
		}.Where((string value67) => !string.IsNullOrWhiteSpace(value67)).Distinct(StringComparer.OrdinalIgnoreCase));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return LocalizationService.GetString("BiosFailureUnknownValue");
	}

	private static bool IsValidIsSupportedModel(IsSupportedModel isSupportedModel)
	{
		string text = isSupportedModel?.GetText2() + " " + isSupportedModel?.GetText5();
		if (text.IndexOf("ASUS", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("ASUSTEK", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static string FormatText9(string value, object[] args)
	{
		return string.Format(LocalizationService.GetString(value), args);
	}

	private static string FormatText10(string value, string text)
	{
		string @string = LocalizationService.GetString(value);
		if (!string.IsNullOrWhiteSpace(@string) && !string.Equals(@string, value, StringComparison.OrdinalIgnoreCase))
		{
			return @string;
		}
		return text;
	}

	private static void EnsureDirectory(string value)
	{
		string directoryName = Path.GetDirectoryName(value);
		if (!string.IsNullOrWhiteSpace(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
	}

	private async Task UpdateAsync7()
	{
		SetStatusMessageString(LocalizationService.GetString("BiosStatusDetectingSupport"));
		_motherboardSummary = (await _biosService.ResolveIsSupportedModelAsync(_cts.Token)) ?? new IsSupportedModel();
		RunActionString(new string[3] { "MotherboardSummary", "BiosVersionSummary", "ShowAsusHiiFix" });
		IsSupported = _motherboardSummary.IsSupported;
		SupportReason = FormatTextIsSupportedModel(_motherboardSummary);
		SetStatusMessage(SupportReason);
	}

	private async Task<bool> ValidateAsyncBoolean(Func<bool> selector)
	{
		SetStatusMessageString(LocalizationService.GetString("BiosStatusExportingProfile"));
		ErrorMessageModel errorMessageModel = await _biosService.ResolveErrorMessageModelAsync(_cts.Token);
		if (selector != null && !selector())
		{
			AppLogger.Info("[BIOS] Ignored stale profile refresh result.");
			return false;
		}
		if (!errorMessageModel.GetFlag())
		{
			AppLogger.Warn($"[BIOS] Profile export failed ({errorMessageModel.GetNotSupportedVendorMode()}): {errorMessageModel.ErrorMessage}");
			ApplyErrorMessageModel(errorMessageModel);
			SetStatusMessage2(ProfileErrorMessage);
			return false;
		}
		if (errorMessageModel.GetSettingsModel4()?.Settings != null && errorMessageModel.GetSettingsModel4().Settings.Count != 0)
		{
			RunAction2();
			ResetState(errorMessageModel.GetSettingsModel4(), (Kind)1);
			SetStatusMessage(FormatText9("BiosStatusProfileExported", new object[1] { _list.Count }));
			if (!string.IsNullOrWhiteSpace(errorMessageModel.GetText2()))
			{
				LastBackupPath = errorMessageModel.GetText2();
			}
			return true;
		}
		BiosService2 biosService = this;
		ErrorMessageModel errorMessageModel2 = new ErrorMessageModel();
		errorMessageModel2.SetFlag(enabled: false);
		errorMessageModel2.SetNotSupportedVendorMode(NotSupportedVendorMode.HiiUnavailable);
		errorMessageModel2.ErrorMessage = "SCEWIN export did not contain BIOS settings.";
		errorMessageModel2.SetText2(errorMessageModel.GetText3());
		errorMessageModel2.SetNullable(errorMessageModel.GetNullable());
		biosService.ApplyErrorMessageModel(errorMessageModel2);
		SetStatusMessage2(ProfileErrorMessage);
		return false;
	}

	private async Task ResetStateAsyncBoolean(bool enabled)
	{
		if (enabled)
		{
			SetStatusMessageString(LocalizationService.GetString("BiosStatusLoadingBackups"));
		}
		IReadOnlyList<BackupPathModel> obj = await _biosService.ResolveReadOnlyListAsync(_cts.Token);
		Backups.Clear();
		foreach (BackupPathModel item in obj)
		{
			Backups.Add(item);
		}
		string text = Backups.FirstOrDefault()?.BackupPath;
		if (!string.IsNullOrWhiteSpace(text))
		{
			LastBackupPath = text;
		}
		if (enabled)
		{
			SetStatusMessage(FormatText9("BiosStatusBackupsLoaded", new object[1] { Backups.Count }));
		}
	}

	private static string FormatText11(KeyModel18 keyModel18, string text)
	{
		string text2;
		if (text != null)
		{
			text2 = text.Trim();
			if (text2 != null)
			{
				goto IL_0015;
			}
		}
		text2 = string.Empty;
		goto IL_0015;
		IL_0015:
		string text3 = text2;
		if (!string.IsNullOrWhiteSpace(text3) && keyModel18?.ValueDisplayToRawMap != null && keyModel18.ValueDisplayToRawMap.Count != 0)
		{
			if (keyModel18.ValueDisplayToRawMap.TryGetValue(text3, out var value))
			{
				return value;
			}
			if (keyModel18.ValueRawToDisplayMap != null && keyModel18.ValueRawToDisplayMap.ContainsKey(text3))
			{
				return text3;
			}
			return text3;
		}
		return text3;
	}

	private static string FormatText12(KeyModel18 keyModel18, string text)
	{
		string text2;
		if (text != null)
		{
			text2 = text.Trim();
			if (text2 != null)
			{
				goto IL_0015;
			}
		}
		text2 = string.Empty;
		goto IL_0015;
		IL_0015:
		string text3 = text2;
		if (!string.IsNullOrWhiteSpace(text3) && keyModel18?.ValueRawToDisplayMap != null && keyModel18.ValueRawToDisplayMap.Count != 0)
		{
			if (keyModel18.ValueRawToDisplayMap.TryGetValue(text3, out var value))
			{
				return value;
			}
			if (keyModel18.ValueDisplayToRawMap != null && keyModel18.ValueDisplayToRawMap.ContainsKey(text3))
			{
				return text3;
			}
			return text3;
		}
		return text3;
	}

	private void CleanupResources()
	{
		foreach (KeyModel18 item in _list)
		{
			string value;
			bool flag2 = (item.IsPendingChange = _hasPendingChanges.TryGetValue(item.Key, out value));
			item.PendingValue = (flag2 ? FormatText12(item, value) : string.Empty);
			item.ChangeStatusText = FormatText14(item, flag2);
		}
		CleanupResources2();
	}

	private void CleanupResourcesString(string value, bool flag, string text2)
	{
		IEnumerable<KeyModel18> enumerable = _list.Where((KeyModel18 keyModel1820) => string.Equals(keyModel1820.Key, value, StringComparison.OrdinalIgnoreCase));
		bool flag2 = false;
		foreach (KeyModel18 item in enumerable)
		{
			item.IsPendingChange = flag;
			item.PendingValue = (flag ? FormatText12(item, text2) : string.Empty);
			item.ChangeStatusText = FormatText14(item, flag);
			flag2 = true;
		}
		if (flag2)
		{
			CleanupResources2();
		}
	}

	private void SetSelectedNode2()
	{
		List<string> list = new List<string>();
		ParentIdModel parentIdModel = SelectedNode;
		while (parentIdModel != null && !list.Contains(parentIdModel.FullPath))
		{
			list.Add(parentIdModel.FullPath);
			parentIdModel = ResolveParentIdModelString(parentIdModel.ParentId);
		}
		List<KeyModel18> items = GetKeyModel18().Where(IsValidKeyModel182).ToList();
		_hasFirmwareSchema.CleanupResources();
		ParentIdModelManager parentIdModelManager = (IsFirmwareNavigation ? _hasFirmwareSchema.ResolveParentIdModelManager(items) : _biosService7.ResolveParentIdModelManager(items));
		NavigationRoots.Clear();
		foreach (ParentIdModel item in parentIdModelManager.GetList())
		{
			NavigationRoots.Add(item);
		}
		_cache = parentIdModelManager.GetDictionary() ?? new Dictionary<string, ParentIdModel>(StringComparer.OrdinalIgnoreCase);
		_cache2 = parentIdModelManager.GetDictionary4() ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		_cache3 = parentIdModelManager.GetDictionary2() ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		CleanupResources2();
		foreach (string item2 in list)
		{
			if (_cache.TryGetValue(item2, out var value))
			{
				SetSelectedNode(value);
				return;
			}
		}
		ParentIdModel parentIdModel2 = GetParentIdModel2();
		if (parentIdModel2 != null)
		{
			SetSelectedNode(parentIdModel2);
			return;
		}
		SelectedNode = null;
		SetCurrentCategoryContext(null);
	}

	private void SetCurrentCategoryContext(ParentIdModel parentIdModel)
	{
		List<string> collection = ResolveString(parentIdModel);
		_canGoCategoryBack.Clear();
		_canGoCategoryBack.AddRange(collection);
		ParentIdModel parentIdModel3 = (CurrentCategoryContext = ResolveParentIdModel(parentIdModel));
		IReadOnlyList<ParentIdModel> readOnlyList = ResolveParentIdModel3(parentIdModel3);
		CurrentCategoryItems.Clear();
		foreach (ParentIdModel item in readOnlyList)
		{
			CurrentCategoryItems.Add(item);
		}
		RunActionString(new string[2] { "CanGoCategoryBack", "CurrentCategoryTitle" });
		CommandManager.InvalidateRequerySuggested();
	}

	private List<string> ResolveString(ParentIdModel parentIdModel)
	{
		ParentIdModel parentIdModel2 = ResolveParentIdModel(parentIdModel);
		if (parentIdModel2 == null)
		{
			return new List<string>();
		}
		List<string> list = new List<string>();
		for (ParentIdModel parentIdModel3 = parentIdModel2; parentIdModel3 != null; parentIdModel3 = ResolveParentIdModelString(parentIdModel3.ParentId))
		{
			if (string.Equals(parentIdModel3.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(parentIdModel3.FullPath);
			}
		}
		list.Reverse();
		return list;
	}

	private ParentIdModel ResolveParentIdModel(ParentIdModel parentIdModel)
	{
		if (parentIdModel == null)
		{
			return null;
		}
		if (string.Equals(parentIdModel.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase))
		{
			return parentIdModel;
		}
		if (string.Equals(parentIdModel.NodeType, "Form", StringComparison.OrdinalIgnoreCase))
		{
			return ResolveParentIdModel2(parentIdModel);
		}
		return null;
	}

	private ParentIdModel ResolveParentIdModel2(ParentIdModel parentIdModel)
	{
		ParentIdModel parentIdModel2 = parentIdModel;
		while (true)
		{
			if (parentIdModel2 != null)
			{
				if (string.Equals(parentIdModel2.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				parentIdModel2 = ResolveParentIdModelString(parentIdModel2.ParentId);
				continue;
			}
			return null;
		}
		return parentIdModel2;
	}

	private IReadOnlyList<ParentIdModel> ResolveParentIdModel3(ParentIdModel parentIdModel)
	{
		IEnumerable<ParentIdModel> source = ((parentIdModel != null) ? parentIdModel.Children.Where((ParentIdModel parentIdModel69) => string.Equals(parentIdModel69.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase) || string.Equals(parentIdModel69.NodeType, "Form", StringComparison.OrdinalIgnoreCase)) : NavigationRoots.Where((ParentIdModel parentIdModel68) => string.Equals(parentIdModel68.NodeType, "All", StringComparison.OrdinalIgnoreCase) || string.Equals(parentIdModel68.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase) || string.Equals(parentIdModel68.NodeType, "Form", StringComparison.OrdinalIgnoreCase)));
		return source.ToList();
	}

	private ParentIdModel ResolveParentIdModelString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (!_cache.TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2;
	}

	private ParentIdModel GetParentIdModel()
	{
		if (!CanGoCategoryBack)
		{
			return null;
		}
		if (_canGoCategoryBack.Count > 1)
		{
			string value = _canGoCategoryBack[_canGoCategoryBack.Count - 2];
			return ResolveParentIdModelString(value);
		}
		return ResolveParentIdModelString("__all__") ?? GetParentIdModel2();
	}

	private ParentIdModel GetParentIdModel2()
	{
		if (IsFirmwareNavigation)
		{
			ParentIdModel parentIdModel72 = NavigationRoots.FirstOrDefault((ParentIdModel parentIdModel70) => parentIdModel70.NodeType != "All");
			if (parentIdModel72 != null)
			{
				return parentIdModel72;
			}
		}
		ParentIdModel parentIdModel73 = NavigationRoots.FirstOrDefault((ParentIdModel parentIdModel71) => string.Equals(parentIdModel71.NodeType, "All", StringComparison.OrdinalIgnoreCase));
		if (parentIdModel73 != null)
		{
			return parentIdModel73;
		}
		return NavigationRoots.FirstOrDefault();
	}

	private void ResetState2()
	{
		SelectedNodeBreadcrumbs.Clear();
		if (SelectedNode == null)
		{
			return;
		}
		List<ParentIdModel> list = new List<ParentIdModel>();
		for (ParentIdModel parentIdModel = SelectedNode; parentIdModel != null; parentIdModel = ResolveParentIdModelString(parentIdModel.ParentId))
		{
			list.Add(parentIdModel);
			if (string.IsNullOrWhiteSpace(parentIdModel.ParentId))
			{
				break;
			}
		}
		list.Reverse();
		if (list.Count > 0 && !string.Equals(list[0].FullPath, "__all__", StringComparison.OrdinalIgnoreCase) && _cache.TryGetValue("__all__", out var value) && value != null)
		{
			list.Insert(0, value);
		}
		ParentIdModel parentIdModel2;
		bool flag;
		ObservableCollection<NodeModel> selectedNodeBreadcrumbs;
		NodeModel obj;
		string text;
		for (int i = 0; i < list.Count; obj.Title = text, obj.IsCurrent = flag, obj.IsClickable = !flag && Matches(parentIdModel2), obj.ShowSeparator = i < list.Count - 1, selectedNodeBreadcrumbs.Add(obj), i++)
		{
			parentIdModel2 = list[i];
			flag = i == list.Count - 1;
			selectedNodeBreadcrumbs = SelectedNodeBreadcrumbs;
			obj = new NodeModel
			{
				Node = parentIdModel2
			};
			if (parentIdModel2 != null)
			{
				text = parentIdModel2.Title;
				if (text != null)
				{
					continue;
				}
			}
			text = string.Empty;
		}
	}

	private static bool Matches(ParentIdModel parentIdModel)
	{
		if (parentIdModel == null)
		{
			return false;
		}
		if (!string.Equals(parentIdModel.NodeType, "All", StringComparison.OrdinalIgnoreCase) && !string.Equals(parentIdModel.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(parentIdModel.NodeType, "Form", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void ResetState3()
	{
		List<KeyModel18> list2 = GetKeyModel18().Where(IsValidKeyModel183).ToList();
		IEnumerable<KeyModel18> source = list2;
		if (SelectedNode != null)
		{
			if (string.Equals(SelectedNode.NodeType, "All", StringComparison.OrdinalIgnoreCase))
			{
				source = list2;
			}
			else if (IsFirmwareNavigation)
			{
				source = ((string.IsNullOrWhiteSpace(FormatText13(SearchQuery)) ? _cache3 : _cache2).TryGetValue(SelectedNode.FullPath, out var list) ? source.Where((KeyModel18 keyModel1824) => list.Contains(keyModel1824.CategoryPath, StringComparer.OrdinalIgnoreCase)) : Enumerable.Empty<KeyModel18>());
			}
			else if (string.Equals(SelectedNode.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase))
			{
				if (_cache2.TryGetValue(SelectedNode.FullPath, out var value) && value.Count > 0)
				{
					HashSet<string> _set = new HashSet<string>(value, StringComparer.OrdinalIgnoreCase);
					source = source.Where((KeyModel18 keyModel1834) => !string.IsNullOrWhiteSpace(keyModel1834.CategoryPath) && _set.Contains(keyModel1834.CategoryPath));
				}
				else
				{
					source = Enumerable.Empty<KeyModel18>();
				}
			}
			else
			{
				source = source.Where(MatchesKeyModel18);
			}
		}
		string text2 = FormatText13(SearchQuery);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			string text = text2;
			source = source.Where(delegate(KeyModel18 keyModel1879)
			{
				if ((!string.IsNullOrWhiteSpace(keyModel1879.DisplayName) && keyModel1879.DisplayName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrWhiteSpace(keyModel1879.UiDisplayName) && keyModel1879.UiDisplayName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
				{
					return true;
				}
				return !string.IsNullOrWhiteSpace(keyModel1879.Token) && keyModel1879.Token.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
			});
		}
		List<KeyModel18> list3 = source.OrderBy((KeyModel18 keyModel1872) => keyModel1872.OrderIndex).ThenBy((KeyModel18 keyModel1873) => (!string.IsNullOrWhiteSpace(keyModel1873.UiDisplayName)) ? keyModel1873.UiDisplayName : keyModel1873.DisplayName, StringComparer.OrdinalIgnoreCase).ToList();
		Settings.Clear();
		foreach (KeyModel18 item in list3)
		{
			Settings.Add(item);
		}
	}

	private void RemoveEntry2()
	{
		if (!_hasFirmwareSchema.IsActive)
		{
			return;
		}
		while (true)
		{
			_hasFirmwareSchema.AddEntry();
			List<string> list = _hasPendingChanges.Keys.Where(Validate3).ToList();
			if (list.Count == 0)
			{
				break;
			}
			foreach (string item in list)
			{
				_hasPendingChanges.Remove(item);
				CleanupResourcesString(item, flag: false, null);
			}
		}
		SetSelectedNode2();
		ResetState3();
		RunActionString(new string[1] { "HasPendingChanges" });
		CommandManager.InvalidateRequerySuggested();
	}

	private void CleanupResources2()
	{
		int num = 0;
		foreach (ParentIdModel value4 in _cache.Values)
		{
			value4.ChangedCount = 0;
		}
		foreach (KeyModel18 item in GetKeyModel18())
		{
			if (item != null && !string.IsNullOrWhiteSpace(item.Key) && _hasPendingChanges.ContainsKey(item.Key))
			{
				num++;
				if (!string.IsNullOrWhiteSpace(item.CategoryPath) && _cache.TryGetValue(item.CategoryPath, out var value))
				{
					value.ChangedCount++;
				}
				string text = item.CategoryNodePath;
				ParentIdModel value2;
				while (!string.IsNullOrWhiteSpace(text) && _cache.TryGetValue(text, out value2))
				{
					value2.ChangedCount++;
					text = value2.ParentId;
				}
			}
		}
		if (_cache.TryGetValue("__all__", out var value3))
		{
			value3.ChangedCount = num;
		}
	}

	private IEnumerable<KeyModel18> GetKeyModel18()
	{
		if (_hasFirmwareSchema.IsActive)
		{
			if (SelectedSettingsDisplayMode != BasicMode.Full)
			{
				return _hasFirmwareSchema.ResolveKeyModel18(_list);
			}
			return _hasFirmwareSchema.ResolveKeyModel182(_list);
		}
		if (SelectedSettingsDisplayMode == BasicMode.Full)
		{
			return _list;
		}
		return _list.Where(IsValidKeyModel184);
	}

	private static bool ContainsItem(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
		{
			string extension = Path.GetExtension(value);
			return __set.Contains(extension);
		}
		return false;
	}

	private static bool ContainsItemString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return __set.Contains(Path.GetExtension(value));
		}
		return false;
	}

	private static string FormatText13(string value)
	{
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0015;
			}
		}
		text = string.Empty;
		goto IL_0015;
		IL_0044:
		string text2;
		string text3 = (string)text2;
		string text4;
		if (!string.IsNullOrWhiteSpace(text3) && string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		return text4;
		IL_0015:
		text4 = text;
		if (string.IsNullOrWhiteSpace(text4))
		{
			return string.Empty;
		}
		string @string = LocalizationService.GetString("Search");
		if (@string != null)
		{
			text2 = @string.Trim();
			if (text2 != null)
			{
				goto IL_0044;
			}
		}
		text2 = string.Empty;
		goto IL_0044;
	}

	private static bool Validate2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return value.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries).Any((string value75) => string.Equals(value75, "uncategorized", StringComparison.OrdinalIgnoreCase));
	}

	private static string FormatText14(KeyModel18 keyModel18, bool flag)
	{
		if (flag)
		{
			return LocalizationService.GetString("BiosSettingPending");
		}
		if (keyModel18 != null && keyModel18.HasKnownBiosDefault)
		{
			if (!MatchesString(keyModel18.CurrentValue, keyModel18.BiosDefaultValue))
			{
				return LocalizationService.GetString("BiosSettingModified");
			}
			return LocalizationService.GetString("BiosSettingDefault");
		}
		return LocalizationService.GetString("BiosSettingNoChanges");
	}

	private static bool MatchesString(string value, string text)
	{
		string a = FormatText15(value);
		string b = FormatText15(text);
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	private static string FormatText15(string value)
	{
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0015;
			}
		}
		text = string.Empty;
		goto IL_0015;
		IL_0015:
		string text2 = text;
		if (text2.Length >= 3 && text2.StartsWith("<", StringComparison.Ordinal) && text2.EndsWith(">", StringComparison.Ordinal))
		{
			text2 = text2.Substring(1, text2.Length - 2).Trim();
		}
		return text2;
	}

	private static string BuildText(string value)
	{
		string text = Path.GetFileNameWithoutExtension(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "nvram";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			stringBuilder.Append(invalidFileNameChars.Contains(c) ? '_' : c);
		}
		return stringBuilder.ToString();
	}

	private async void ExecuteDetect(object value)
	{
		await DetectAsync();
	}

	private bool CanExecuteDetect(object value)
	{
		return !IsBusy;
	}

	private async void ExecuteRefreshProfile(object value)
	{
		await RefreshProfileAsync();
	}

	private bool CanExecuteRefreshProfile(object value)
	{
		if (!IsBusy && IsCurrentPcMode)
		{
			return IsSupported;
		}
		return false;
	}

	private async void ExecuteApplyChanges(object value)
	{
		await Apply();
	}

	private bool CanExecuteApplyChanges(object value)
	{
		if (!IsBusy && IsCurrentPcMode)
		{
			return HasPendingChanges;
		}
		return false;
	}

	private async void ExecuteRestoreBackup(object value)
	{
		await Restore(value as string);
	}

	private bool CanExecuteRestoreBackup(object value)
	{
		return !IsBusy;
	}

	private async void ExecuteRefreshBackups(object value)
	{
		await RefreshBackupsAsync();
	}

	private bool CanExecuteRefreshBackups(object value)
	{
		return !IsBusy;
	}

	private void ExecuteCopyProfileDiagnostics(object value)
	{
		CopyProfileDiagnostics();
	}

	private bool CanExecuteCopyProfileDiagnostics(object value)
	{
		return HasProfileLoadError;
	}

	private void ExecuteOpenCategory(object value)
	{
		OpenCategory(value as ParentIdModel);
	}

	private bool CanExecuteOpenCategory(object value)
	{
		if (!IsBusy)
		{
			return value is ParentIdModel;
		}
		return false;
	}

	private void ExecuteGoCategoryBack(object value)
	{
		GoCategoryBack();
	}

	private bool CanExecuteGoCategoryBack(object value)
	{
		if (!IsBusy)
		{
			return CanGoCategoryBack;
		}
		return false;
	}

	internal static void CleanupResourcesReadOnlyDictionary(IReadOnlyDictionary<string, SubEntry> map, ref LocalClosure localClosure)
	{
		if (map == null)
		{
			return;
		}
		foreach (KeyValuePair<string, SubEntry> item in map)
		{
			AddEntry(localClosure.Cache, localClosure._set, item.Key, ResolveSubEntry(item.Value));
		}
	}

	private bool IsValidKeyModel182(KeyModel18 keyModel18)
	{
		if (_hasFirmwareSchema.IsActive)
		{
			return keyModel18.IsSchemaVisible;
		}
		return true;
	}

	private bool IsValidKeyModel183(KeyModel18 keyModel18)
	{
		if (_hasFirmwareSchema.IsActive)
		{
			return keyModel18.IsSchemaVisible;
		}
		return true;
	}

	private bool MatchesKeyModel18(KeyModel18 keyModel18)
	{
		return string.Equals(keyModel18.CategoryPath, SelectedNode.FullPath, StringComparison.OrdinalIgnoreCase);
	}

	private bool Validate3(string value)
	{
		return _list.Where((KeyModel18 keyModel1898) => string.Equals(keyModel1898.Key, value, StringComparison.OrdinalIgnoreCase)).All((KeyModel18 keyModel1874) => !keyModel1874.IsSchemaVisible || !keyModel1874.IsSchemaEditable);
	}

	private bool IsValidKeyModel184(KeyModel18 keyModel18)
	{
		return _biosService3.IsValidKeyModel18(keyModel18);
	}
}
