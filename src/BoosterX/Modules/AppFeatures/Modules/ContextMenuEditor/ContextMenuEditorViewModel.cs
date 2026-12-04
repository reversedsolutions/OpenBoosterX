using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Windows.Shell;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.ContextMenuEditor;

public sealed class ContextMenuEditorViewModel : ObservableViewModelBase
{
	private readonly LocalizedFileNamesService _isAdministrator;

	private readonly Func<string, string, bool> _factory;

	private readonly bool _isWindows11;

	private readonly bool _isEnabled;

	private readonly List<DescriptorModel> _previewNavigationTitle = new List<DescriptorModel>();

	private CancellationTokenSource _cts;

	private int _count;

	private string _searchText = string.Empty;

	private DisplayNameModel15 _selectedTarget;

	private DescriptorModel _selectedItem;

	private DescriptorModel _previewSelectedItem;

	private string _statusText = SettingsModel2.FormatTextString("StatusReady", "Ready");

	private string _editableTitle = string.Empty;

	private string _editableIconPath = string.Empty;

	private string _editableCommandPath = string.Empty;

	private string _editableCommandArguments = string.Empty;

	private bool _isBusy;

	private bool _applyToAllScopes;

	private ContextMenuEditorKind _isClassicMenuSelected;

	private ContextMenuEditorKind _selectedTarget2;

	public ObservableCollection<DisplayNameModel15> Targets { get; }

	public ObservableCollection<DisplayNameModel9> MenuSurfaceOptions { get; }

	public ObservableCollection<DescriptorModel> PreviewItems { get; }

	public ObservableCollection<DescriptorModel> CurrentPreviewItems { get; }

	public ICommand RefreshCommand { get; }

	public ICommand DisableCurrentCommand { get; }

	public ICommand EnableCurrentCommand { get; }

	public ICommand DisableAllCommand { get; }

	public ICommand EnableAllCommand { get; }

	public ICommand ToggleVisibilityCommand { get; }

	public ICommand ToggleCurrentVisibilityCommand { get; }

	public ICommand ToggleAllVisibilityCommand { get; }

	public ICommand DeleteCurrentCommand { get; }

	public ICommand DeleteAllCommand { get; }

	public ICommand RestoreCommand { get; }

	public ICommand SaveCommand { get; }

	public ICommand ShowInWindows11MenuCommand { get; }

	public ICommand RestartExplorerCommand { get; }

	public ICommand PreviewBackCommand { get; }

	public ICommand ClearSearchCommand { get; }

	public bool IsWindows11 => _isWindows11;

	public bool IsWindows11SurfaceSelectorVisible
	{
		get
		{
			if (_isWindows11)
			{
				return !_isEnabled;
			}
			return false;
		}
	}

	public DisplayNameModel9 SelectedMenuSurfaceOption
	{
		get
		{
			return MenuSurfaceOptions.FirstOrDefault(IsValidDisplayNameModel9);
		}
		set
		{
			if (value != null)
			{
				ApplyContextMenuEditorKind(value.GetContextMenuEditorKind());
			}
		}
	}

	public bool IsClassicMenuSelected
	{
		get
		{
			return _isClassicMenuSelected == (ContextMenuEditorKind)0;
		}
		set
		{
			if (value)
			{
				ApplyContextMenuEditorKind((ContextMenuEditorKind)0);
			}
		}
	}

	public bool IsWindows11MenuSelected
	{
		get
		{
			return _isClassicMenuSelected == (ContextMenuEditorKind)1;
		}
		set
		{
			if (value && IsWindows11)
			{
				ApplyContextMenuEditorKind((ContextMenuEditorKind)1);
			}
		}
	}

	public string SearchText
	{
		get
		{
			return _searchText;
		}
		set
		{
			string item = (Matches(value) ? string.Empty : (value ?? string.Empty));
			if (SetProperty(ref _searchText, item, "SearchText", null, Array.Empty<string>()))
			{
				ResetState(enabled: true);
			}
		}
	}

	public DisplayNameModel15 SelectedTarget
	{
		get
		{
			return _selectedTarget;
		}
		set
		{
			if (SetProperty(ref _selectedTarget, value, "SelectedTarget", null, Array.Empty<string>()))
			{
				_selectedTarget2 = _isClassicMenuSelected;
				OnPropertyChanged("CurrentTargetTitle");
				OnPropertyChanged("PreviewPathText");
				CommandManager.InvalidateRequerySuggested();
				RefreshAsync(null, null);
			}
		}
	}

	public DescriptorModel SelectedItem
	{
		get
		{
			return _selectedItem;
		}
		private set
		{
			if (SetProperty(ref _selectedItem, value, "SelectedItem", null, Array.Empty<string>()))
			{
				RunAction4();
				RunAction2();
				RunAction3();
			}
		}
	}

	public DescriptorModel PreviewSelectedItem
	{
		get
		{
			return _previewSelectedItem;
		}
		set
		{
			if (value == null)
			{
				SetProperty(ref _previewSelectedItem, null, "PreviewSelectedItem", null, Array.Empty<string>());
			}
			else if (value.HasChildren && !value.IsCommandBar)
			{
				AddEntry(value);
			}
			else if (_isClassicMenuSelected == (ContextMenuEditorKind)1 && _selectedTarget2 == (ContextMenuEditorKind)1 && string.Equals(value.Descriptor.GetText4(), "windows11-system:show-more-options", StringComparison.OrdinalIgnoreCase))
			{
				UpdateAsync4();
			}
			else if (SetProperty(ref _previewSelectedItem, value, "PreviewSelectedItem", null, Array.Empty<string>()))
			{
				SelectedItem = value;
			}
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		private set
		{
			SetProperty(ref _statusText, value, "StatusText", null, Array.Empty<string>());
		}
	}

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
				RunAction3();
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string CurrentTargetTitle
	{
		get
		{
			DisplayNameModel15 selectedTarget = SelectedTarget;
			string text;
			if (selectedTarget != null)
			{
				text = selectedTarget.GetDisplayNameModel5().DisplayName;
				if (text != null)
				{
					goto IL_002c;
				}
			}
			text = SettingsModel2.FormatTextString("NoTarget", "No target");
			goto IL_002c;
			IL_002c:
			return text;
		}
	}

	public string PreviewNavigationTitle
	{
		get
		{
			if (_previewNavigationTitle.Count != 0)
			{
				return _previewNavigationTitle.Last().DisplayTitle;
			}
			if (!Validate2())
			{
				return SettingsModel2.GetText67();
			}
			return SettingsModel2.GetText4();
		}
	}

	public string PreviewPathText
	{
		get
		{
			if (_previewNavigationTitle.Count == 0)
			{
				if (!Validate2())
				{
					return CurrentTargetTitle;
				}
				return CurrentTargetTitle + " / " + SettingsModel2.GetText4();
			}
			return (Validate2() ? (CurrentTargetTitle + " / " + SettingsModel2.GetText4()) : CurrentTargetTitle) + " / " + string.Join(" / ", _previewNavigationTitle.Select((DescriptorModel descriptorMode58) => descriptorMode58.DisplayTitle));
		}
	}

	public bool CanNavigatePreviewBack
	{
		get
		{
			if (_previewNavigationTitle.Count <= 0)
			{
				return Validate2();
			}
			return true;
		}
	}

	public bool IsAdministrator => _isAdministrator.Validate();

	public bool DangerousActionsAllowed => _isAdministrator.Validate2();

	public string SafetyText
	{
		get
		{
			if (!DangerousActionsAllowed)
			{
				return SettingsModel2.FormatTextBoolean(IsAdministrator, flag: false);
			}
			return SettingsModel2.FormatTextBoolean(IsAdministrator, flag: true);
		}
	}

	public bool ApplyToCurrentScope
	{
		get
		{
			return !ApplyToAllScopes;
		}
		set
		{
			if (value)
			{
				ApplyToAllScopes = false;
			}
		}
	}

	public bool ApplyToAllScopes
	{
		get
		{
			return _applyToAllScopes;
		}
		set
		{
			bool item = value && Validate3();
			if (SetProperty(ref _applyToAllScopes, item, "ApplyToAllScopes", null, Array.Empty<string>()))
			{
				RunActionString(new string[3] { "ApplyToCurrentScope", "CanToggleVisibility", "VisibilityActionText" });
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string EditableTitle
	{
		get
		{
			return _editableTitle;
		}
		set
		{
			if (SetProperty(ref _editableTitle, value ?? string.Empty, "EditableTitle", null, Array.Empty<string>()))
			{
				RunAction3();
			}
		}
	}

	public string EditableIconPath
	{
		get
		{
			return _editableIconPath;
		}
		set
		{
			if (SetProperty(ref _editableIconPath, value ?? string.Empty, "EditableIconPath", null, Array.Empty<string>()))
			{
				OnPropertyChanged("SelectedIconSource");
				RunAction3();
			}
		}
	}

	public string EditableCommandPath
	{
		get
		{
			return _editableCommandPath;
		}
		set
		{
			if (SetProperty(ref _editableCommandPath, value ?? string.Empty, "EditableCommandPath", null, Array.Empty<string>()))
			{
				RunAction3();
			}
		}
	}

	public string EditableCommandArguments
	{
		get
		{
			return _editableCommandArguments;
		}
		set
		{
			if (SetProperty(ref _editableCommandArguments, value ?? string.Empty, "EditableCommandArguments", null, Array.Empty<string>()))
			{
				RunAction3();
			}
		}
	}

	public bool HasSelectedItem => SelectedItem != null;

	public bool HasEditableShellVerb
	{
		get
		{
			DescriptorModel selectedItem = SelectedItem;
			if (selectedItem != null && selectedItem.Descriptor.Kind == ShellVerbMode.ShellVerb)
			{
				return !SelectedItem.Descriptor.GetFlag();
			}
			return false;
		}
	}

	public bool CanSave
	{
		get
		{
			if (!IsBusy && HasEditableShellVerb)
			{
				KindModel11 descriptor = SelectedItem.Descriptor;
				if (Validate5())
				{
					if (string.Equals(EditableTitle, SettingsModel2.BuildText(descriptor.Title), StringComparison.Ordinal) && string.Equals(EditableIconPath, descriptor.GetText5(), StringComparison.Ordinal) && string.Equals(EditableCommandPath, descriptor.GetText8(), StringComparison.Ordinal))
					{
						return !string.Equals(EditableCommandArguments, descriptor.GetText9(), StringComparison.Ordinal);
					}
					return true;
				}
				return false;
			}
			return false;
		}
	}

	public bool CanDisableCurrent
	{
		get
		{
			if (!IsBusy && SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag())
			{
				if (SelectedItem.Descriptor.Kind == ShellVerbMode.SendToEntry)
				{
					if (SelectedItem.Descriptor.CanToggle)
					{
						return SelectedItem.Descriptor.IsEnabled;
					}
					return false;
				}
				IsDisabledModel isDisabledModel = SelectedItem.Descriptor.GetList().FirstOrDefault((IsDisabledModel isDisabledMode59) => isDisabledMode59.GetFlag()) ?? ByteHelper.Compute(SelectedItem.Descriptor.GetList());
				if (isDisabledModel != null && (!isDisabledModel.Validate() || DangerousActionsAllowed) && SelectedItem.Descriptor.CanToggle)
				{
					return SelectedItem.Descriptor.IsEnabled;
				}
				return false;
			}
			return false;
		}
	}

	public bool CanEnableCurrent
	{
		get
		{
			if (!IsBusy && SelectedItem?.Descriptor != null)
			{
				if (SelectedItem.Descriptor.Kind == ShellVerbMode.SendToEntry)
				{
					if (SelectedItem.Descriptor.GetFlag())
					{
						return SelectedItem.Descriptor.CanRestore;
					}
					return false;
				}
				if (SelectedItem.Descriptor.GetFlag())
				{
					return false;
				}
				IsDisabledModel isDisabledModel = SelectedItem.Descriptor.GetList().FirstOrDefault((IsDisabledModel isDisabledMode60) => isDisabledMode60.GetFlag()) ?? ByteHelper.Compute(SelectedItem.Descriptor.GetList());
				if (isDisabledModel != null && (!isDisabledModel.Validate() || DangerousActionsAllowed) && SelectedItem.Descriptor.CanToggle)
				{
					return !SelectedItem.Descriptor.IsEnabled;
				}
				return false;
			}
			return false;
		}
	}

	public bool CanDisableAll => ValidateBoolean(enabled: true);

	public bool CanEnableAll => ValidateBoolean(enabled: false);

	public bool CanUseAllScopes
	{
		get
		{
			if (!IsBusy)
			{
				return Validate3();
			}
			return false;
		}
	}

	public bool CanUseCurrentScope
	{
		get
		{
			if (!IsBusy)
			{
				if (!CanDisableCurrent)
				{
					return CanEnableCurrent;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanDeleteCurrent
	{
		get
		{
			if (!IsBusy && SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag() && SelectedItem.Descriptor.GetFlag5() && SelectedItem.Descriptor.Kind != ShellVerbMode.NewMenuGroup && SelectedItem.Descriptor.Kind != ShellVerbMode.SendToGroup)
			{
				if (SelectedItem.Descriptor.Kind != ShellVerbMode.SendToEntry)
				{
					return Validate5();
				}
				return true;
			}
			return false;
		}
	}

	public bool CanDeleteAll
	{
		get
		{
			if (!IsBusy && SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag() && SelectedItem.Descriptor.GetFlag6() && SelectedItem.Descriptor.Kind != ShellVerbMode.NewMenuGroup && SelectedItem.Descriptor.Kind != ShellVerbMode.SendToGroup)
			{
				return Validate6();
			}
			return false;
		}
	}

	public bool CanRestore
	{
		get
		{
			if (!IsBusy)
			{
				DescriptorModel selectedItem = SelectedItem;
				if (selectedItem == null)
				{
					return false;
				}
				return (selectedItem.Descriptor?.CanRestore).GetValueOrDefault();
			}
			return false;
		}
	}

	public bool IsWindows11MenuActionVisible
	{
		get
		{
			KindModel11 kindModel = SelectedItem?.Descriptor;
			if (IsWindows11 && !_isEnabled && _selectedTarget2 == (ContextMenuEditorKind)0 && kindModel != null && !kindModel.GetFlag() && kindModel.Kind != ShellVerbMode.Separator && kindModel.Kind != ShellVerbMode.Windows11SystemCommand)
			{
				return !kindModel.IsCommandBar;
			}
			return false;
		}
	}

	public bool CanShowInWindows11Menu
	{
		get
		{
			if (IsWindows11MenuActionVisible && !IsBusy && SelectedItem.Descriptor.GetFlag7())
			{
				return !SelectedItem.Descriptor.GetFlag8();
			}
			return false;
		}
	}

	public string Windows11MenuActionHint
	{
		get
		{
			KindModel11 kindModel = SelectedItem?.Descriptor;
			if (kindModel != null && kindModel.GetFlag8())
			{
				return SettingsModel2.FormatTextString("Windows11MenuAlreadyShown", "The command is already shown in the Windows 11 menu.");
			}
			if (kindModel != null && kindModel.GetFlag7())
			{
				return SettingsModel2.FormatTextString("Windows11MenuCompatibleHint", "A compatible Windows 11 command registration was found.");
			}
			return SettingsModel2.FormatTextString("Windows11MenuUnsupportedHint", "The program does not provide a compatible IExplorerCommand registration.");
		}
	}

	public bool CanToggleCurrentVisibility
	{
		get
		{
			if (!Validate4())
			{
				return CanDisableCurrent;
			}
			return CanEnableCurrent;
		}
	}

	public bool CanToggleAllVisibility
	{
		get
		{
			if (!IsBusy && SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag() && SelectedItem.Descriptor.CanToggle && Validate6())
			{
				if (!Validate4())
				{
					return SelectedItem.Descriptor.GetList().Any((IsDisabledModel isDisabledMode64) => !isDisabledMode64.IsDisabled);
				}
				return SelectedItem.Descriptor.GetList().Any((IsDisabledModel isDisabledMode63) => isDisabledMode63.IsDisabled);
			}
			return false;
		}
	}

	public bool CanToggleVisibility => CanToggleCurrentVisibility;

	public string CurrentVisibilityActionText
	{
		get
		{
			if (!Validate4())
			{
				return SettingsModel2.GetText33();
			}
			return SettingsModel2.GetText35();
		}
	}

	public string AllVisibilityActionText
	{
		get
		{
			if (!Validate4())
			{
				return SettingsModel2.GetText34();
			}
			return SettingsModel2.GetText36();
		}
	}

	public string VisibilityActionText => CurrentVisibilityActionText;

	public bool HasActionUnavailableHint => !string.IsNullOrWhiteSpace(ActionUnavailableHint);

	public string ActionUnavailableHint
	{
		get
		{
			if (SelectedItem?.Descriptor != null && !IsBusy)
			{
				if (Validate7() && !IsAdministrator)
				{
					return SettingsModel2.FormatTextString("SystemRegistryRequiresAdministrator", "This entry is stored in the system registry. Restart BoosterX as administrator to change or remove it.");
				}
				if (!SelectedItem.Descriptor.CanToggle && !SelectedItem.Descriptor.GetFlag5())
				{
					return SettingsModel2.FormatTextString("ChangesUnavailable", "Changes are not available for this entry type.");
				}
				return string.Empty;
			}
			return string.Empty;
		}
	}

	public string SelectedDisplayTitle
	{
		get
		{
			DescriptorModel selectedItem = SelectedItem;
			string text;
			if (selectedItem != null)
			{
				text = selectedItem.DisplayTitle;
				if (text != null)
				{
					goto IL_001b;
				}
			}
			text = SettingsModel2.GetText37();
			goto IL_001b;
			IL_001b:
			return text;
		}
	}

	public string SelectedPreviewHint
	{
		get
		{
			if (SelectedItem != null)
			{
				return SelectedItem.MenuMetaText;
			}
			return SettingsModel2.GetText38();
		}
	}

	public string SelectedKindText => FormatText(SelectedItem?.Descriptor.Kind);

	public string SelectedScopeText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SelectedItem?.Descriptor?.GetText15()))
			{
				return SelectedItem.Descriptor.GetText15();
			}
			return "-";
		}
	}

	public string SelectedSourceText
	{
		get
		{
			KindModel11 kindModel = SelectedItem?.Descriptor;
			if (kindModel == null)
			{
				return "-";
			}
			return (string.IsNullOrWhiteSpace(kindModel.GetText13()) ? "-" : kindModel.GetText13()) + " (" + SettingsModel2.FormatTextSettingsOption(kindModel.GetSettingsOption()) + ")";
		}
	}

	public string SelectedClsidText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SelectedItem?.Descriptor?.GetText10()))
			{
				return SelectedItem.Descriptor.GetText10();
			}
			return "-";
		}
	}

	public string SelectedProgIdText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SelectedItem?.Descriptor?.GetText11()))
			{
				return SelectedItem.Descriptor.GetText11();
			}
			return "-";
		}
	}

	public string SelectedShellNewModeText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SelectedItem?.Descriptor?.GetText12()))
			{
				return SelectedItem.Descriptor.GetText12();
			}
			return "-";
		}
	}

	public BitmapSource SelectedIconSource
	{
		get
		{
			if (SelectedItem?.Descriptor == null)
			{
				return SystemManagerHelper5.ResolveBitmapSource(string.Empty, ShellVerbMode.ShellVerb);
			}
			return SystemManagerHelper5.ResolveBitmapSourceString((!HasEditableShellVerb || string.IsNullOrWhiteSpace(EditableIconPath)) ? SelectedItem.Descriptor.GetText6() : EditableIconPath, SelectedItem.Descriptor.GetText7(), SelectedItem.Descriptor.Kind);
		}
	}

	public bool SelectedHasIcon
	{
		get
		{
			if (SelectedItem?.Descriptor == null)
			{
				return false;
			}
			if ((!HasEditableShellVerb || string.IsNullOrWhiteSpace(EditableIconPath)) && string.IsNullOrWhiteSpace(SelectedItem.Descriptor.GetText6()))
			{
				return !string.IsNullOrWhiteSpace(SelectedItem.Descriptor.GetText7());
			}
			return true;
		}
	}

	public string SelectedCommandText
	{
		get
		{
			if (SelectedItem?.Descriptor == null)
			{
				return "-";
			}
			if (!string.IsNullOrWhiteSpace(SelectedItem.Descriptor.GetText9()))
			{
				return SelectedItem.Descriptor.GetText8() + " " + SelectedItem.Descriptor.GetText9();
			}
			if (!string.IsNullOrWhiteSpace(SelectedItem.Descriptor.GetText8()))
			{
				return SelectedItem.Descriptor.GetText8();
			}
			return "-";
		}
	}

	public ContextMenuEditorViewModel(LocalizedFileNamesService localizedFileNamesService = null, Func<string, string, bool> selector = null)
	{
		_isAdministrator = localizedFileNamesService ?? new LocalizedFileNamesService();
		_factory = selector ?? new Func<string, string, bool>(ContextMenuSelectionWindow.Validate);
		_isWindows11 = _isAdministrator.Validate3();
		_isEnabled = _isAdministrator.Validate4();
		_isClassicMenuSelected = ((_isWindows11 && !_isEnabled) ? ((ContextMenuEditorKind)1) : ((ContextMenuEditorKind)0));
		_selectedTarget2 = _isClassicMenuSelected;
		MenuSurfaceOptions = new ObservableCollection<DisplayNameModel9>
		{
			new DisplayNameModel9((ContextMenuEditorKind)0, SettingsModel2.GetText4())
		};
		if (_isWindows11 && !_isEnabled)
		{
			MenuSurfaceOptions.Add(new DisplayNameModel9((ContextMenuEditorKind)1, SettingsModel2.GetText5()));
		}
		Targets = new ObservableCollection<DisplayNameModel15>();
		PreviewItems = new ObservableCollection<DescriptorModel>();
		CurrentPreviewItems = new ObservableCollection<DescriptorModel>();
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
		DisableCurrentCommand = new RelayCommand(ExecuteDisableCurrent, CanExecuteDisableCurrent);
		EnableCurrentCommand = new RelayCommand(ExecuteEnableCurrent, CanExecuteEnableCurrent);
		DisableAllCommand = new RelayCommand(ExecuteDisableAll, CanExecuteDisableAll);
		EnableAllCommand = new RelayCommand(ExecuteEnableAll, CanExecuteEnableAll);
		ToggleCurrentVisibilityCommand = new RelayCommand(ExecuteToggleCurrentVisibility, CanExecuteToggleCurrentVisibility);
		ToggleAllVisibilityCommand = new RelayCommand(ExecuteToggleAllVisibility, CanExecuteToggleAllVisibility);
		ToggleVisibilityCommand = ToggleCurrentVisibilityCommand;
		DeleteCurrentCommand = new RelayCommand(ExecuteDeleteCurrent, CanExecuteDeleteCurrent);
		DeleteAllCommand = new RelayCommand(ExecuteDeleteAll, CanExecuteDeleteAll);
		RestoreCommand = new RelayCommand(ExecuteRestore, CanExecuteRestore);
		SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
		ShowInWindows11MenuCommand = new RelayCommand(ExecuteShowInWindows11Menu, CanExecuteShowInWindows11Menu);
		RestartExplorerCommand = new RelayCommand(ExecuteRestartExplorer, CanExecuteRestartExplorer);
		PreviewBackCommand = new RelayCommand(ExecutePreviewBack, CanExecutePreviewBack);
		ClearSearchCommand = new RelayCommand(ExecuteClearSearch);
		ResetState(enabled: false);
		SelectedTarget = Targets.FirstOrDefault((DisplayNameModel15 displayNameMod57) => displayNameMod57.GetDisplayNameModel5().Kind == DesktopBackgroundMode.DesktopBackground) ?? Targets.FirstOrDefault();
	}

	private static bool Matches(string value)
	{
		return string.Equals(value?.Trim(), SettingsModel2.GetText8(), StringComparison.CurrentCulture);
	}

	private bool Validate2()
	{
		if (_isClassicMenuSelected == (ContextMenuEditorKind)1)
		{
			return _selectedTarget2 == (ContextMenuEditorKind)0;
		}
		return false;
	}

	private bool Validate3()
	{
		if (SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag() && SelectedItem.Descriptor.CanToggle)
		{
			List<IsDisabledModel> list = SelectedItem.Descriptor.GetList();
			if (list.Count > 1)
			{
				if (list.Any((IsDisabledModel isDisabledMode61) => isDisabledMode61.Validate()))
				{
					return DangerousActionsAllowed;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private bool ValidateBoolean(bool enabled)
	{
		if (!IsBusy && SelectedItem?.Descriptor != null && !SelectedItem.Descriptor.GetFlag() && SelectedItem.Descriptor.CanToggle)
		{
			List<IsDisabledModel> list = SelectedItem.Descriptor.GetList();
			if (list.Count <= 1)
			{
				return false;
			}
			if (list.Any((IsDisabledModel isDisabledMode62) => isDisabledMode62.Validate()) && !DangerousActionsAllowed)
			{
				return false;
			}
			return list.Any((IsDisabledModel isDisabledMode32) => (!enabled) ? isDisabledMode32.IsDisabled : (!isDisabledMode32.IsDisabled));
		}
		return false;
	}

	public async Task UpdateAsync3()
	{
		if (SelectedTarget == null)
		{
			ResetState(enabled: true);
		}
		await RefreshAsync(null, null);
	}

	public void SetSelectedItem(DescriptorModel descriptorModel)
	{
		SelectedItem = descriptorModel;
	}

	private async Task RefreshAsync(IReadOnlyList<string> items, ContextMenuEditorKind? contextMenuEditorKind)
	{
		DisplayNameModel15 selectedTarget = SelectedTarget;
		if (selectedTarget == null)
		{
			return;
		}
		int value = Interlocked.Increment(ref _count);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationTokenSource cancellationTokenSource2 = Interlocked.Exchange(ref _cts, cancellationTokenSource);
		if (cancellationTokenSource2 == null)
		{
			if (cancellationTokenSource2 != null)
			{
				goto IL_0062;
			}
		}
		else
		{
			cancellationTokenSource2.Cancel();
			if (cancellationTokenSource2 != null)
			{
				goto IL_0062;
			}
		}
		goto IL_0068;
		IL_0068:
		try
		{
			IsBusy = true;
			StatusText = SettingsModel2.FormatText2(selectedTarget.GetDisplayNameModel5().DisplayName);
			ContextMenuEditorKind contextMenuEditorKind2 = contextMenuEditorKind ?? _selectedTarget2;
			IReadOnlyList<KindModel11> readOnlyList = await _isAdministrator.ResolveReadOnlyListAsyncDisplayNameModel5(selectedTarget.GetDisplayNameModel5(), contextMenuEditorKind2, cancellationTokenSource.Token);
			if (ValidateInt32(value, cancellationTokenSource))
			{
				_selectedTarget2 = contextMenuEditorKind2;
				SetPreviewSelectedItem(readOnlyList, items);
				StatusText = SettingsModel2.FormatTextInt32(readOnlyList.Count);
			}
			return;
		}
		catch (OperationCanceledException) when (!ValidateInt32(value, cancellationTokenSource))
		{
			return;
		}
		catch (OperationCanceledException)
		{
			if (ValidateInt32(value, cancellationTokenSource))
			{
				StatusText = SettingsModel2.FormatTextString("LoadingCanceled", "Loading canceled");
			}
			return;
		}
		catch (Exception ex3)
		{
			if (ValidateInt32(value, cancellationTokenSource))
			{
				PreviewItems.Clear();
				SelectedItem = null;
				StatusText = SettingsModel2.FormatTextString("LoadFailedPrefix", "Failed to load menu: ") + ex3.Message;
			}
			return;
		}
		finally
		{
			if (ValidateInt32(value, cancellationTokenSource))
			{
				_cts = null;
				IsBusy = false;
			}
			cancellationTokenSource.Dispose();
		}
		IL_0062:
		cancellationTokenSource2.Dispose();
		goto IL_0068;
	}

	private async Task DisableCurrentAsync(bool enabled)
	{
		if (Validate8(SettingsModel2.FormatText4(SelectedDisplayTitle, enabled)))
		{
			await CleanupResourcesAsync(async delegate(CancellationToken cancellationTo88)
			{
				await _isAdministrator.ApplyKindModel11AsyncKindModel11(SelectedItem.Descriptor, enabled, cancellationTo88);
			}, enabled ? SettingsModel2.FormatTextString("EntryHiddenEverywhere", "Entry hidden everywhere") : SettingsModel2.FormatTextString("EntryHidden", "Entry hidden"));
		}
	}

	private async Task EnableCurrentAsync(bool enabled)
	{
		if (Validate8(SettingsModel2.FormatText5(SelectedDisplayTitle, enabled)))
		{
			await CleanupResourcesAsync(async delegate(CancellationToken cancellationTo38)
			{
				await _isAdministrator.ApplyKindModel11Async3(SelectedItem.Descriptor, enabled, cancellationTo38);
			}, enabled ? SettingsModel2.FormatTextString("EntryShownEverywhere", "Entry shown everywhere") : SettingsModel2.FormatTextString("EntryShown", "Entry shown"));
		}
	}

	private async Task ToggleCurrentVisibilityAsync(bool enabled)
	{
		if (SelectedItem?.Descriptor != null)
		{
			if (!Validate4())
			{
				await DisableCurrentAsync(enabled);
			}
			else
			{
				await EnableCurrentAsync(enabled);
			}
		}
	}

	private bool Validate4()
	{
		List<IsDisabledModel> list = SelectedItem?.Descriptor?.GetList();
		if (list != null && list.Count != 0)
		{
			IsDisabledModel isDisabledModel = list.FirstOrDefault((IsDisabledModel isDisabledMode65) => isDisabledMode65.GetFlag());
			if (isDisabledModel == null)
			{
				isDisabledModel = ByteHelper.Compute(list);
				if (isDisabledModel == null)
				{
					goto IL_0061;
				}
			}
			else if (isDisabledModel == null)
			{
				goto IL_0061;
			}
			return isDisabledModel.IsDisabled;
		}
		return false;
		IL_0061:
		return false;
	}

	private async Task DeleteCurrentAsync(bool enabled)
	{
		if (Validate8(SettingsModel2.FormatText6(SelectedDisplayTitle, enabled)))
		{
			await CleanupResourcesAsync(async delegate(CancellationToken cancellationTo80)
			{
				await _isAdministrator.ApplyKindModel11Async5(SelectedItem.Descriptor, enabled, cancellationTo80);
			}, enabled ? SettingsModel2.FormatTextString("EntryRemovedEverywhere", "Entry removed from all scopes") : SettingsModel2.FormatTextString("EntryRemovedCurrent", "Entry removed from current scope"));
		}
	}

	private async Task RestoreAsync()
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync, SettingsModel2.FormatTextString("EntryRestored", "Entry restored"));
	}

	private async Task SaveAsync()
	{
		if (SelectedItem?.Descriptor != null)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsyncCancellationToken, SettingsModel2.FormatTextString("ShellVerbUpdated", "Shell verb updated"));
		}
	}

	private async Task ShowInWindows11MenuAsync()
	{
		if (CanShowInWindows11Menu)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync2, SettingsModel2.FormatTextString("Windows11MenuShown", "The command is now shown in the Windows 11 menu."));
		}
	}

	private async Task RestartExplorerAsync()
	{
		try
		{
			IsBusy = true;
			await _isAdministrator.ApplyCancellationTokenAsync(default(CancellationToken));
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM explorer.exe");
			ProcessUtilsHelper.LaunchProcess6("explorer.exe");
			StatusText = SettingsModel2.FormatTextString("ExplorerRestarted", "Explorer restarted");
		}
		catch (Exception ex)
		{
			StatusText = SettingsModel2.FormatTextString("ExplorerRestartFailedPrefix", "Failed to restart Explorer: ") + ex.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task CleanupResourcesAsync(Func<CancellationToken, Task> selector, string text)
	{
		if (SelectedItem?.Descriptor == null)
		{
			return;
		}
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		List<string> items = _previewNavigationTitle.Select((DescriptorModel descriptorMode66) => descriptorMode66.Descriptor.GetText4()).ToList();
		try
		{
			IsBusy = true;
			await selector(cancellationTokenSource.Token);
			await _isAdministrator.ApplyCancellationTokenAsync(cancellationTokenSource.Token);
			StatusText = text;
			await RefreshAsync(items, null);
		}
		catch (Exception ex)
		{
			StatusText = ex.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}

	private void ResetState(bool enabled)
	{
		IReadOnlyList<DisplayNameModel5> readOnlyList = _isAdministrator.ResolveDisplayNameModel5String(SearchText, _isClassicMenuSelected);
		string text = SelectedTarget?.GetDisplayNameModel5().Id;
		Targets.Clear();
		foreach (DisplayNameModel5 item in readOnlyList)
		{
			Targets.Add(new DisplayNameModel15(item));
		}
		DisplayNameModel15 displayNameModel = null;
		if (!string.IsNullOrWhiteSpace(text))
		{
			displayNameModel = Targets.FirstOrDefault((DisplayNameModel15 displayNameMod96) => string.Equals(displayNameMod96.GetDisplayNameModel5().Id, text, StringComparison.OrdinalIgnoreCase));
		}
		if (enabled && displayNameModel == null && !string.IsNullOrWhiteSpace(SearchText))
		{
			displayNameModel = Targets.FirstOrDefault((DisplayNameModel15 displayNameMod67) => displayNameMod67.GetDisplayNameModel5().GetFlag()) ?? Targets.FirstOrDefault((DisplayNameModel15 displayNameMod97) => displayNameMod97.GetDisplayNameModel5().DisplayName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (displayNameModel == null)
		{
			displayNameModel = Targets.FirstOrDefault((DisplayNameModel15 displayNameMod68) => displayNameMod68.GetDisplayNameModel5().Kind == DesktopBackgroundMode.DesktopBackground) ?? Targets.FirstOrDefault();
		}
		if (SelectedTarget != displayNameModel)
		{
			_selectedTarget = displayNameModel;
			RunActionString(new string[3] { "SelectedTarget", "CurrentTargetTitle", "PreviewPathText" });
			CommandManager.InvalidateRequerySuggested();
		}
		if (enabled)
		{
			RefreshAsync(null, null);
		}
	}

	private void ApplyContextMenuEditorKind(ContextMenuEditorKind contextMenuEditorKind)
	{
		if (_isClassicMenuSelected != contextMenuEditorKind && (contextMenuEditorKind != (ContextMenuEditorKind)1 || IsWindows11))
		{
			_isClassicMenuSelected = contextMenuEditorKind;
			_selectedTarget2 = contextMenuEditorKind;
			RunActionString(new string[3] { "IsClassicMenuSelected", "IsWindows11MenuSelected", "SelectedMenuSurfaceOption" });
			ResetState(enabled: true);
		}
	}

	private Task UpdateAsync4()
	{
		return RefreshAsync(null, (ContextMenuEditorKind)0);
	}

	private void SetPreviewSelectedItem(IReadOnlyList<KindModel11> items, IReadOnlyList<string> items2)
	{
		PreviewItems.Clear();
		CurrentPreviewItems.Clear();
		_previewNavigationTitle.Clear();
		PreviewSelectedItem = null;
		Dictionary<string, DescriptorModel> dictionary = items.ToDictionary((KindModel11 kindModel1169) => kindModel1169.GetText(), (KindModel11 kindModel1170) => new DescriptorModel(kindModel1170), StringComparer.OrdinalIgnoreCase);
		foreach (KindModel11 item in items)
		{
			DescriptorModel descriptorModel = dictionary[item.GetText()];
			if (!string.IsNullOrWhiteSpace(item.GetText2()) && dictionary.TryGetValue(item.GetText2(), out var value))
			{
				descriptorModel.Parent = value;
				value.Children.Add(descriptorModel);
			}
			else
			{
				PreviewItems.Add(descriptorModel);
			}
		}
		foreach (DescriptorModel previewItem in PreviewItems)
		{
			ResetStateDescriptorModel(previewItem);
		}
		List<DescriptorModel> list = PreviewItems.OrderBy((DescriptorModel descriptorMode71) => descriptorMode71.Descriptor.GetNumber()).ThenBy((DescriptorModel descriptorMode72) => descriptorMode72.DisplayTitle, StringComparer.CurrentCultureIgnoreCase).ToList();
		PreviewItems.Clear();
		foreach (DescriptorModel item2 in list)
		{
			PreviewItems.Add(item2);
		}
		if (!ValidateString(items2))
		{
			ResetState2();
			ApplyDescriptorModel(PreviewItems.FirstOrDefault((DescriptorModel descriptorMode73) => !descriptorMode73.IsSeparator && !descriptorMode73.IsCommandBar), flag: true);
		}
		RunAction5();
	}

	private void RunAction2()
	{
		if (SelectedItem?.Descriptor == null)
		{
			EditableTitle = string.Empty;
			EditableIconPath = string.Empty;
			EditableCommandPath = string.Empty;
			EditableCommandArguments = string.Empty;
		}
		else
		{
			EditableTitle = SettingsModel2.BuildText(SelectedItem.Descriptor.Title.Replace(SettingsModel2.GetText70(), string.Empty));
			EditableIconPath = SelectedItem.Descriptor.GetText5();
			EditableCommandPath = SelectedItem.Descriptor.GetText8();
			EditableCommandArguments = SelectedItem.Descriptor.GetText9();
		}
	}

	private void RunAction3()
	{
		RunAction4();
		RunActionString(new string[44]
		{
			"HasSelectedItem", "HasEditableShellVerb", "CanSave", "CanDisableCurrent", "CanEnableCurrent", "CanDisableAll", "CanEnableAll", "CanUseAllScopes", "CanUseCurrentScope", "CanToggleCurrentVisibility",
			"CanToggleAllVisibility", "CanToggleVisibility", "CurrentVisibilityActionText", "AllVisibilityActionText", "VisibilityActionText", "ApplyToCurrentScope", "ApplyToAllScopes", "CanDeleteCurrent", "CanDeleteAll", "CanRestore",
			"IsWindows11MenuActionVisible", "CanShowInWindows11Menu", "Windows11MenuActionHint", "SelectedDisplayTitle", "SelectedPreviewHint", "SelectedKindText", "SelectedScopeText", "SelectedSourceText", "SelectedClsidText", "SelectedProgIdText",
			"SelectedShellNewModeText", "PreviewSelectedItem", "CurrentPreviewItems", "PreviewNavigationTitle", "PreviewPathText", "CanNavigatePreviewBack", "SelectedIconSource", "SelectedHasIcon", "SelectedCommandText", "IsAdministrator",
			"DangerousActionsAllowed", "SafetyText", "ActionUnavailableHint", "HasActionUnavailableHint"
		});
		CommandManager.InvalidateRequerySuggested();
	}

	private bool Validate5()
	{
		IsDisabledModel isDisabledModel = GetIsDisabledModel();
		if (isDisabledModel != null)
		{
			if (isDisabledModel.Validate())
			{
				return DangerousActionsAllowed;
			}
			return true;
		}
		return false;
	}

	private bool Validate6()
	{
		List<IsDisabledModel> list = SelectedItem?.Descriptor?.GetList();
		if (list != null && list.Count > 0)
		{
			if (list.Any((IsDisabledModel isDisabledMode74) => isDisabledMode74.Validate()))
			{
				return DangerousActionsAllowed;
			}
			return true;
		}
		return false;
	}

	private bool Validate7()
	{
		DescriptorModel selectedItem = SelectedItem;
		if (selectedItem == null)
		{
			return false;
		}
		return (selectedItem.Descriptor?.GetList().Any((IsDisabledModel isDisabledMode75) => isDisabledMode75.Validate())).GetValueOrDefault();
	}

	private IsDisabledModel GetIsDisabledModel()
	{
		DescriptorModel selectedItem = SelectedItem;
		IsDisabledModel isDisabledModel;
		if (selectedItem != null)
		{
			KindModel11 descriptor = selectedItem.Descriptor;
			if (descriptor != null)
			{
				isDisabledModel = descriptor.GetList().FirstOrDefault((IsDisabledModel isDisabledMode76) => isDisabledMode76.GetFlag());
				if (isDisabledModel != null)
				{
					goto IL_0067;
				}
			}
		}
		DescriptorModel selectedItem2 = SelectedItem;
		if (selectedItem2 == null)
		{
			return null;
		}
		KindModel11 descriptor2 = selectedItem2.Descriptor;
		if (descriptor2 == null)
		{
			return null;
		}
		isDisabledModel = ByteHelper.Compute(descriptor2.GetList());
		goto IL_0067;
		IL_0067:
		return isDisabledModel;
	}

	private void RunAction4()
	{
		if (_applyToAllScopes && !Validate3())
		{
			_applyToAllScopes = false;
			RunActionString(new string[2] { "ApplyToAllScopes", "ApplyToCurrentScope" });
		}
	}

	private void AddEntry(DescriptorModel descriptorModel)
	{
		if (descriptorModel != null && descriptorModel.Children.Count != 0)
		{
			_previewNavigationTitle.Add(descriptorModel);
			ResetState2();
			ApplyDescriptorModel(CurrentPreviewItems.FirstOrDefault(), flag: true);
			RunAction5();
		}
	}

	private bool ValidateString(IReadOnlyList<string> items)
	{
		if (items != null && items.Count != 0)
		{
			foreach (string text in items)
			{
				DescriptorModel descriptorModel = ((_previewNavigationTitle.Count == 0) ? PreviewItems : _previewNavigationTitle.Last().Children).FirstOrDefault((DescriptorModel descriptorMode84) => string.Equals(descriptorMode84.Descriptor.GetText4(), text, StringComparison.OrdinalIgnoreCase));
				if (descriptorModel != null && descriptorModel.HasChildren)
				{
					_previewNavigationTitle.Add(descriptorModel);
					continue;
				}
				_previewNavigationTitle.Clear();
				return false;
			}
			ResetState2();
			ApplyDescriptorModel(CurrentPreviewItems.FirstOrDefault(), flag: true);
			return true;
		}
		return false;
	}

	private void PreviewBack()
	{
		if (_previewNavigationTitle.Count == 0)
		{
			if (Validate2())
			{
				RefreshAsync(null, (ContextMenuEditorKind)1);
			}
		}
		else
		{
			DescriptorModel descriptorModel = _previewNavigationTitle.Last();
			_previewNavigationTitle.RemoveAt(_previewNavigationTitle.Count - 1);
			ResetState2();
			ApplyDescriptorModel(descriptorModel, flag: true);
			RunAction5();
		}
	}

	private void ResetState2()
	{
		CurrentPreviewItems.Clear();
		foreach (DescriptorModel item in (_previewNavigationTitle.Count == 0) ? PreviewItems : _previewNavigationTitle.Last().Children)
		{
			CurrentPreviewItems.Add(item);
		}
	}

	private void ApplyDescriptorModel(DescriptorModel descriptorModel, bool flag)
	{
		if (SetProperty(ref _previewSelectedItem, descriptorModel, "PreviewSelectedItem", null, Array.Empty<string>()) && flag)
		{
			SelectedItem = descriptorModel;
		}
		else if (flag)
		{
			SelectedItem = descriptorModel;
		}
	}

	private void RunAction5()
	{
		RunActionString(new string[5] { "CurrentPreviewItems", "PreviewSelectedItem", "PreviewNavigationTitle", "PreviewPathText", "CanNavigatePreviewBack" });
		CommandManager.InvalidateRequerySuggested();
	}

	private bool ValidateInt32(int value, CancellationTokenSource cancellationTokenSource)
	{
		if (value == _count)
		{
			return _cts == cancellationTokenSource;
		}
		return false;
	}

	private bool Validate8(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		return _factory(value, SettingsModel2.GetText71());
	}

	private static void ResetStateDescriptorModel(DescriptorModel descriptorModel)
	{
		if (descriptorModel.Children.Count == 0)
		{
			return;
		}
		List<DescriptorModel> list = descriptorModel.Children.OrderBy((DescriptorModel descriptorMode77) => descriptorMode77.Descriptor.GetNumber()).ThenBy((DescriptorModel descriptorMode78) => descriptorMode78.DisplayTitle, StringComparer.CurrentCultureIgnoreCase).ToList();
		descriptorModel.Children.Clear();
		foreach (DescriptorModel item in list)
		{
			descriptorModel.Children.Add(item);
			ResetStateDescriptorModel(item);
		}
	}

	private static string FormatText(ShellVerbMode? shellVerbMode)
	{
		return shellVerbMode switch
		{
			ShellVerbMode.ShellVerb => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.ShellVerb), 
			ShellVerbMode.ShellExtensionHandler => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.ShellExtensionHandler), 
			ShellVerbMode.Windows11ExplorerCommand => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.Windows11ExplorerCommand), 
			ShellVerbMode.Windows11SystemCommand => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.Windows11SystemCommand), 
			ShellVerbMode.NativeShellCommand => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.NativeShellCommand), 
			ShellVerbMode.NewMenuGroup => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.NewMenuGroup), 
			ShellVerbMode.NewMenuEntry => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.NewMenuEntry), 
			ShellVerbMode.SendToGroup => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.SendToGroup), 
			ShellVerbMode.SendToEntry => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.SendToEntry), 
			ShellVerbMode.Separator => SettingsModel2.FormatTextShellVerbMode(ShellVerbMode.Separator), 
			_ => "-", 
		};
	}

	private async void ExecuteRefresh(object value)
	{
		await RefreshAsync(null, null);
	}

	private bool CanExecuteRefresh(object value)
	{
		if (SelectedTarget != null)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteDisableCurrent(object value)
	{
		await DisableCurrentAsync(enabled: false);
	}

	private bool CanExecuteDisableCurrent(object value)
	{
		return CanDisableCurrent;
	}

	private async void ExecuteEnableCurrent(object value)
	{
		await EnableCurrentAsync(enabled: false);
	}

	private bool CanExecuteEnableCurrent(object value)
	{
		return CanEnableCurrent;
	}

	private async void ExecuteDisableAll(object value)
	{
		await DisableCurrentAsync(enabled: true);
	}

	private bool CanExecuteDisableAll(object value)
	{
		return CanDisableAll;
	}

	private async void ExecuteEnableAll(object value)
	{
		await EnableCurrentAsync(enabled: true);
	}

	private bool CanExecuteEnableAll(object value)
	{
		return CanEnableAll;
	}

	private async void ExecuteToggleCurrentVisibility(object value)
	{
		await ToggleCurrentVisibilityAsync(enabled: false);
	}

	private bool CanExecuteToggleCurrentVisibility(object value)
	{
		return CanToggleCurrentVisibility;
	}

	private async void ExecuteToggleAllVisibility(object value)
	{
		await ToggleCurrentVisibilityAsync(enabled: true);
	}

	private bool CanExecuteToggleAllVisibility(object value)
	{
		return CanToggleAllVisibility;
	}

	private async void ExecuteDeleteCurrent(object value)
	{
		await DeleteCurrentAsync(enabled: false);
	}

	private bool CanExecuteDeleteCurrent(object value)
	{
		return CanDeleteCurrent;
	}

	private async void ExecuteDeleteAll(object value)
	{
		await DeleteCurrentAsync(enabled: true);
	}

	private bool CanExecuteDeleteAll(object value)
	{
		return CanDeleteAll;
	}

	private async void ExecuteRestore(object value)
	{
		await RestoreAsync();
	}

	private bool CanExecuteRestore(object value)
	{
		return CanRestore;
	}

	private async void ExecuteSave(object value)
	{
		await SaveAsync();
	}

	private bool CanExecuteSave(object value)
	{
		return CanSave;
	}

	private async void ExecuteShowInWindows11Menu(object value)
	{
		await ShowInWindows11MenuAsync();
	}

	private bool CanExecuteShowInWindows11Menu(object value)
	{
		return CanShowInWindows11Menu;
	}

	private async void ExecuteRestartExplorer(object value)
	{
		await RestartExplorerAsync();
	}

	private bool CanExecuteRestartExplorer(object value)
	{
		return !IsBusy;
	}

	private void ExecutePreviewBack(object value)
	{
		PreviewBack();
	}

	private bool CanExecutePreviewBack(object value)
	{
		return CanNavigatePreviewBack;
	}

	private void ExecuteClearSearch(object value)
	{
		SearchText = string.Empty;
	}

	private bool IsValidDisplayNameModel9(DisplayNameModel9 displayNameModel9)
	{
		return displayNameModel9.GetContextMenuEditorKind() == _isClassicMenuSelected;
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		await _isAdministrator.ApplyKindModel11Async6(SelectedItem.Descriptor, cancellationToken);
	}

	private async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		await _isAdministrator.ApplyKindModel11Async7(SelectedItem.Descriptor, EditableTitle, EditableIconPath, EditableCommandPath, EditableCommandArguments, cancellationToken);
	}

	private async Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		await _isAdministrator.ApplyKindModel11Async4(SelectedItem.Descriptor, cancellationToken);
	}
}
