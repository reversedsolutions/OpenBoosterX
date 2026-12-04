using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Domain.Tweaks;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class NameBModel : ObservableViewModelBase
{
	private string _nameB;

	private string _descB;

	private int _iconPage;

	private MaterialIconKind _iconB = MaterialIconKind.EmoticonCool;

	private bool _choosingIcon;

	private bool? _isScript;

	private RelayCommand _changeIcon;

	private RelayCommand _previousIconPageCommand;

	private RelayCommand _nextIconPageCommand;

	private RelayCommand _iconChangeRequest;

	private RelayCommand _cancelEditCommand;

	private ObservableCollection<OnEditModel> _tweakStepsScript = new ObservableCollection<OnEditModel>();

	private ObservableCollection<OnEditModel> _tweakStepsDouble = new ObservableCollection<OnEditModel>();

	public RelayCommand AddRegistry2;

	public RelayCommand AddTask2;

	public RelayCommand AddBcdedit2;

	public RelayCommand AddDevice2;

	private bool _isEnabled;

	private readonly IsEditableDto _wikiArticlePath;

	private readonly List<TweakTypeDto> _list;

	private readonly bool _isEnabled2;

	internal JsonTweakService _jsonTweakService;

	internal Type _targetType;

	private readonly string _text;

	internal bool _isEnabled3;

	private Task _task = Task.CompletedTask;

	private Task _task2 = Task.CompletedTask;

	private byte[] _hasChanges;

	private string _text2;

	private bool _isEnabled4;

	private bool _isEnabled5;

	public List<NameBModel> List = new List<NameBModel>();

	private ObservableCollection<NameBModel> _childs = new ObservableCollection<NameBModel>();

	private string _quickDesk;

	private string _name;

	private bool _hasQuickDesk;

	private bool _hasSimpleDesk;

	private string _descriptionShort;

	private string _descriptionLong;

	private string _noSupportText;

	private string _categoryHeader = string.Empty;

	private MaterialIconKind _materialIconKind;

	public List<CurrentValueTextModel> TweakInfoVMs2;

	private bool _isEnabled6;

	public Visibility AlertVisibility2 = Visibility.Collapsed;

	public string AlertText2 = string.Empty;

	public MaterialIconKind AlertIcon2 = MaterialIconKind.Alert;

	public bool? ShowFullDescription2;

	public Visibility ConsiderVisibility2 = Visibility.Collapsed;

	public string WarnText2;

	private bool? _valueOrDefault;

	private bool _showDescription;

	private CancellationTokenSource _cts;

	private string _currentRamUsageText = string.Empty;

	private string _currentRamUsageToolTip = "При отключении освободится примерно такое количество памяти в ОЗУ";

	private Visibility _currentRamUsageVisibility = Visibility.Collapsed;

	private bool _isCurrentRamUsageApproximate = true;

	private bool _showTweaks;

	private bool _onEdit;

	private Visibility _addVisibility = Visibility.Collapsed;

	private Visibility _applyVisibility = Visibility.Collapsed;

	private Visibility _doubleCBVisibility = Visibility.Collapsed;

	private Style _doubleCheckBoxStyle;

	private Visibility _multiVisibility = Visibility.Collapsed;

	private Visibility _customVisibility = Visibility.Collapsed;

	private Visibility _importVisibility = Visibility.Collapsed;

	private Visibility _scriptVisibility = Visibility.Collapsed;

	private Visibility _debloatVisibility = Visibility.Collapsed;

	private bool _showChildList;

	private bool _isEnabled8;

	private bool _isChecked;

	private bool? _isChecked2;

	private ObservableCollection<NameRawModel> _multiValues;

	private ObservableCollection<RawNameModel> _customValues;

	private RawNameModel _customSelectedValue;

	private int? _selectedIndex;

	public bool CustomValueChangerVisible2;

	public string CustomValue2;

	private RelayCommand _customOkCmd;

	private RelayCommand _editCommand;

	private string _status = string.Empty;

	private SolidColorBrush _statusForeground = VisualUtils.mainColor;

	private double _statusOpacity;

	private CancellationTokenSource _cts2 = new CancellationTokenSource();

	public string NameB
	{
		get
		{
			if (!IsEditable)
			{
				return null;
			}
			if (_nameB.IsNullOrEmptyOrLiteralNull())
			{
				_nameB = GetText2() ?? LocalizationService.GetString("EnterName");
			}
			return _nameB;
		}
		set
		{
			_nameB = value;
			OnPropertyChanged("NameB");
		}
	}

	public string DescB
	{
		get
		{
			if (!IsEditable)
			{
				return null;
			}
			if (_descB.IsNullOrEmptyOrLiteralNull())
			{
				_descB = Description ?? LocalizationService.GetString("EnterDesc");
			}
			return _descB;
		}
		set
		{
			_descB = value;
			OnPropertyChanged("DescB");
		}
	}

	public ObservableCollection<MaterialIconKind> AllIcons
	{
		get
		{
			if (!OnEdit)
			{
				return null;
			}
			return MicrosoftXboxService.CreateMaterialIconKind(IconPage, 150);
		}
	}

	public int IconPage
	{
		get
		{
			return _iconPage;
		}
		private set
		{
			if (_iconPage != value)
			{
				_iconPage = value;
				OnPropertyChanged("IconPage");
				OnPropertyChanged("AllIcons");
				OnPropertyChanged("IconPageDisplay");
				OnPropertyChanged("HasPreviousIconPage");
				OnPropertyChanged("HasNextIconPage");
			}
		}
	}

	public string IconPageDisplay => $"{IconPage + 1} / {MicrosoftXboxService.CalculateValue(150)}";

	public bool HasPreviousIconPage => IconPage > 0;

	public bool HasNextIconPage => IconPage + 1 < MicrosoftXboxService.CalculateValue(150);

	public MaterialIconKind IconB
	{
		get
		{
			return _iconB;
		}
		set
		{
			_iconB = value;
			OnPropertyChanged("IconB");
		}
	}

	public bool ChoosingIcon
	{
		get
		{
			return _choosingIcon;
		}
		set
		{
			_choosingIcon = value;
			OnPropertyChanged("ChoosingIcon");
			OnPropertyChanged("AllIcons");
		}
	}

	public bool? IsScript
	{
		get
		{
			bool valueOrDefault = _isScript.GetValueOrDefault();
			if (!_isScript.HasValue)
			{
				valueOrDefault = _wikiArticlePath.Type == "SCRIPT";
				_isScript = valueOrDefault;
			}
			return _isScript;
		}
		set
		{
			_isScript = value;
			OnPropertyChanged("IsScript");
		}
	}

	public RelayCommand ChangeIcon => _changeIcon ?? (_changeIcon = new RelayCommand(ExecuteChangeIcon));

	public RelayCommand PreviousIconPageCommand => _previousIconPageCommand ?? (_previousIconPageCommand = new RelayCommand(ExecutePreviousIconPage));

	public RelayCommand NextIconPageCommand => _nextIconPageCommand ?? (_nextIconPageCommand = new RelayCommand(ExecuteNextIconPage));

	public RelayCommand IconChangeRequest => _iconChangeRequest ?? (_iconChangeRequest = new RelayCommand(ExecuteIconChangeRequest));

	public RelayCommand CancelEditCommand => _cancelEditCommand ?? (_cancelEditCommand = new RelayCommand(ExecuteCancelEdit));

	public ObservableCollection<OnEditModel> TweakStepsScript
	{
		get
		{
			if (!IsEditable)
			{
				return _tweakStepsScript;
			}
			if (_tweakStepsScript.Count() == 0 && _wikiArticlePath.Type == "SCRIPT" && GetTweakTypeDto().Count() > 0)
			{
				_tweakStepsScript.Add(new OnEditModel(GetTweakTypeDto().First((TweakTypeDto tweakTypeDto33) => tweakTypeDto33.TweakType == "SCRIPT"), this));
			}
			else if (_tweakStepsScript.Count() == 0)
			{
				_tweakStepsScript.Add(new OnEditModel(new TweakTypeDto
				{
					TweakType = "SCRIPT",
					Values = new List<ValueTypesDto>
					{
						new ValueTypesDto
						{
							ValueTypes = new List<string> { "BEST" },
							Value = LocalizationService.GetString("EnterScriptHere")
						}
					}
				}, this));
			}
			return _tweakStepsScript;
		}
		set
		{
			_tweakStepsScript = value;
			OnPropertyChanged("TweakStepsScript");
		}
	}

	public ObservableCollection<OnEditModel> TweakStepsDouble
	{
		get
		{
			if (!IsEditable)
			{
				return _tweakStepsScript;
			}
			if (_tweakStepsDouble.Count() == 0 && GetTweakTypeDto().Count() > 0 && _wikiArticlePath.Type == "DOUBLE")
			{
				foreach (TweakTypeDto item in GetTweakTypeDto())
				{
					_tweakStepsDouble.Add(new OnEditModel(item, this));
				}
			}
			return _tweakStepsDouble;
		}
		set
		{
			_tweakStepsDouble = value;
			OnPropertyChanged("TweakStepsDouble");
		}
	}

	public RelayCommand AddRegistry => AddRegistry2 ?? (AddRegistry2 = new RelayCommand(ExecuteAddRegistry));

	public RelayCommand AddTask => AddTask2 ?? (AddTask2 = new RelayCommand(ExecuteAddTask));

	public RelayCommand AddBcdedit => AddBcdedit2 ?? (AddBcdedit2 = new RelayCommand(ExecuteAddBcdedit));

	public RelayCommand AddDevice => AddDevice2 ?? (AddDevice2 = new RelayCommand(ExecuteAddDevice));

	public string WikiArticlePath
	{
		get
		{
			if (!_wikiArticlePath.IsEditable)
			{
				return WikiDocumentationHelper.FormatText(_wikiArticlePath.Name);
			}
			return null;
		}
	}

	public ObservableCollection<NameBModel> Childs
	{
		get
		{
			return _childs;
		}
		set
		{
			_childs = value;
			OnPropertyChanged("Childs");
		}
	}

	public string Name => _name;

	public string QuickDesk => _quickDesk;

	public bool HasQuickDesk => _hasQuickDesk;

	public bool HasSimpleDesk => _hasSimpleDesk;

	public string DescriptionShort => _descriptionShort;

	public string DescriptionLong => _descriptionLong;

	public string Recommendation => LocalizationService.GetString(_wikiArticlePath.Name + "Recommendation");

	public string Consider => LocalizationService.GetString(_wikiArticlePath.Name + "Nuances");

	public string GroupName => LocalizationService.GetString(_wikiArticlePath.Group);

	public string CategoryGroupKey
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_wikiArticlePath.Category))
			{
				return _wikiArticlePath.Category;
			}
			return string.Empty;
		}
	}

	public Visibility ModeVisibility
	{
		get
		{
			if (!Validate2())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string CategoryHeader
	{
		get
		{
			return _categoryHeader;
		}
		set
		{
			_categoryHeader = value;
			OnPropertyChanged("CategoryHeader");
			OnPropertyChanged("CategoryHeaderVisibility");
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

	public bool ShowIncluded => _wikiArticlePath.Arguments.Contains("VISIBLETWEAKS");

	public MaterialIconKind Icon
	{
		get
		{
			return GetMaterialIconKind();
		}
		set
		{
			SetMaterialIconKind(value);
			OnPropertyChanged("Icon");
		}
	}

	public Brush ModeIconBrush => TweakingModeControllerService.ResolveTweakingMode(_wikiArticlePath) switch
	{
		TweakingMode.Expert => VisualUtils.redColor, 
		TweakingMode.Advanced => VisualUtils.yellowColor, 
		_ => Brushes.White, 
	};

	public string ModeIconToolTip => TweakingModeControllerService.ResolveTweakingMode(_wikiArticlePath) switch
	{
		TweakingMode.Expert => LocalizationService.GetString("TweakingExpertOnly"), 
		TweakingMode.Advanced => LocalizationService.GetString("TweakingAdvancedOrExpertOnly"), 
		_ => null, 
	};

	public List<CurrentValueTextModel> TweakInfoVMs => TweakInfoVMs2;

	public string CurrentValueType { get; set; }

	internal bool IsEnabled
	{
		get
		{
			if (IsEditable && !LicenseStateStore.IsProActive())
			{
				bool flag = IsEnabled2 && Matches(null);
				return ValidateBoolean(IsEditable, IsEnabled2, LicenseStateStore.IsProActive(), flag);
			}
			return true;
		}
	}

	internal bool IsEnabled2 => _wikiArticlePath.Arguments.Contains("PRO");

	internal bool IsEnabled3
	{
		get
		{
			if (!_wikiArticlePath.IsBlocked && !_isEnabled6 && !_isEnabled2)
			{
				return !ClientConfigManifestService.GetInstance().ValidateString("json-tweak", _wikiArticlePath.Id.ToString());
			}
			return true;
		}
	}

	public bool IsInteractionEnabled => !IsEnabled3;

	public Visibility AlertVisibility
	{
		get
		{
			return AlertVisibility2;
		}
		set
		{
			AlertVisibility2 = value;
			OnPropertyChanged("AlertVisibility");
		}
	}

	public string AlertText
	{
		get
		{
			return AlertText2;
		}
		set
		{
			AlertText2 = value;
			OnPropertyChanged("AlertText");
		}
	}

	public string NoSupportText
	{
		get
		{
			return _noSupportText;
		}
		set
		{
			_noSupportText = value;
			OnPropertyChanged("NoSupportText");
		}
	}

	public MaterialIconKind AlertIcon
	{
		get
		{
			return AlertIcon2;
		}
		set
		{
			AlertIcon2 = value;
			OnPropertyChanged("AlertIcon");
		}
	}

	public bool ShowFullDescription
	{
		get
		{
			if (!ShowFullDescription2.HasValue)
			{
				return AppSettings.Stored.GetAlwaysShowFullDescription().GetValueOrDefault();
			}
			return ShowFullDescription2.Value;
		}
		set
		{
			ShowFullDescription2 = value;
			OnPropertyChanged("ShowFullDescription");
		}
	}

	public Visibility ConsiderVisibility => ConsiderVisibility2;

	public List<string> WillBrake => _wikiArticlePath.WillBrake;

	public Visibility WarnTextVisibility { get; set; } = Visibility.Collapsed;


	public Visibility DescriptionVisibility { get; set; } = Visibility.Collapsed;


	public Visibility DescriptionVisibilityReverted
	{
		get
		{
			if (DescriptionVisibility != 0)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string WarnText => WarnText2;

	public string Description
	{
		get
		{
			if (!_wikiArticlePath.Description.IsNullOrEmptyOrLiteralNull())
			{
				return LocalizationService.GetString(_wikiArticlePath.Description);
			}
			return LocalizationService.GetString(_wikiArticlePath.Name + "Desc");
		}
	}

	public string TmType => _wikiArticlePath.Type;

	public bool IsCheckReversed
	{
		get
		{
			bool valueOrDefault = _valueOrDefault.GetValueOrDefault();
			if (!_valueOrDefault.HasValue)
			{
				valueOrDefault = _wikiArticlePath.Type == "DOUBLE" && _wikiArticlePath.CreateBoolean();
				_valueOrDefault = valueOrDefault;
			}
			return _valueOrDefault.Value;
		}
	}

	public bool ShowDescription
	{
		get
		{
			return _showDescription;
		}
		set
		{
			if (_showDescription != value)
			{
				_showDescription = value;
				if (!_showDescription)
				{
					CancelOperation();
				}
				OnPropertyChanged("ShowDescription");
			}
		}
	}

	public string CurrentRamUsageText
	{
		get
		{
			return _currentRamUsageText;
		}
		private set
		{
			_currentRamUsageText = value;
			OnPropertyChanged("CurrentRamUsageText");
		}
	}

	public Visibility CurrentRamUsageVisibility
	{
		get
		{
			return _currentRamUsageVisibility;
		}
		private set
		{
			_currentRamUsageVisibility = value;
			OnPropertyChanged("CurrentRamUsageVisibility");
		}
	}

	public string CurrentRamUsageToolTip
	{
		get
		{
			return _currentRamUsageToolTip;
		}
		private set
		{
			_currentRamUsageToolTip = value;
			OnPropertyChanged("CurrentRamUsageToolTip");
		}
	}

	public bool IsCurrentRamUsageApproximate
	{
		get
		{
			return _isCurrentRamUsageApproximate;
		}
		private set
		{
			_isCurrentRamUsageApproximate = value;
			OnPropertyChanged("IsCurrentRamUsageApproximate");
		}
	}

	public bool ShowTweaks
	{
		get
		{
			return _showTweaks;
		}
		set
		{
			_showTweaks = value;
			OnPropertyChanged("ShowTweaks");
		}
	}

	public bool OnEdit
	{
		get
		{
			return _onEdit;
		}
		set
		{
			if (IsEditable)
			{
				_onEdit = value;
				OnPropertyChanged("OnEdit");
				OnPropertyChanged("IsScript");
			}
		}
	}

	public Visibility AddVisibility
	{
		get
		{
			return _addVisibility;
		}
		set
		{
			_addVisibility = value;
			OnPropertyChanged("AddVisibility");
		}
	}

	public Visibility ApplyVisibility
	{
		get
		{
			return _applyVisibility;
		}
		set
		{
			_applyVisibility = value;
			OnPropertyChanged("ApplyVisibility");
		}
	}

	public Visibility DoubleCBVisibility
	{
		get
		{
			return _doubleCBVisibility;
		}
		set
		{
			_doubleCBVisibility = value;
			OnPropertyChanged("DoubleCBVisibility");
		}
	}

	public Style DoubleCheckBoxStyle
	{
		get
		{
			return _doubleCheckBoxStyle;
		}
		private set
		{
			_doubleCheckBoxStyle = value;
			OnPropertyChanged("DoubleCheckBoxStyle");
		}
	}

	public Visibility MultiVisibility
	{
		get
		{
			return _multiVisibility;
		}
		set
		{
			_multiVisibility = value;
			OnPropertyChanged("MultiVisibility");
		}
	}

	public Visibility CustomVisibility
	{
		get
		{
			return _customVisibility;
		}
		set
		{
			_customVisibility = value;
			OnPropertyChanged("CustomVisibility");
		}
	}

	public Visibility ImportVisibility
	{
		get
		{
			return _importVisibility;
		}
		set
		{
			_importVisibility = value;
			OnPropertyChanged("ImportVisibility");
		}
	}

	public Visibility ScriptVisibility
	{
		get
		{
			return _scriptVisibility;
		}
		set
		{
			_scriptVisibility = value;
			OnPropertyChanged("ScriptVisibility");
		}
	}

	public Visibility DebloatVisibility
	{
		get
		{
			return _debloatVisibility;
		}
		set
		{
			_debloatVisibility = value;
			OnPropertyChanged("DebloatVisibility");
		}
	}

	public Visibility NoSupportVisibility
	{
		get
		{
			if (!TweakCheckerService.ContainsItemString(_wikiArticlePath.NoSupport))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ProVisibility
	{
		get
		{
			if (!IsEnabled2)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ExpVisibility
	{
		get
		{
			if (!Validate5())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string ExpToolTip => LocalizationService.GetString(FormatTextString(_wikiArticlePath.ExpDesc));

	public Visibility ForceOnOffVisibility
	{
		get
		{
			if (!(TmType == "DOUBLE"))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool SignVisibility => Childs.Count() > 0;

	public bool ShowChildList
	{
		get
		{
			return _showChildList;
		}
		set
		{
			_showChildList = value;
			OnPropertyChanged("ShowChildList");
		}
	}

	public bool? CurrentStatusDouble { get; set; }

	public bool? DoubleSwitchIsChecked
	{
		get
		{
			if (!IsCheckReversed)
			{
				return IsChecked;
			}
			return !IsChecked;
		}
		set
		{
			IsChecked = ((!IsCheckReversed) ? value : (!value));
		}
	}

	public bool? IsChecked
	{
		get
		{
			return _isChecked2;
		}
		set
		{
			if (IsEnabled3)
			{
				RunAction17();
			}
			else
			{
				if (_isEnabled8)
				{
					return;
				}
				RunAction16();
				if (!CurrentStatusDouble.HasValue)
				{
					CurrentStatusDouble = value;
				}
				_isChecked2 = value;
				OnPropertyChanged("IsChecked");
				OnPropertyChanged("DoubleSwitchIsChecked");
				OnPropertyChanged("HasChanges");
				if (!_isEnabled5)
				{
					if (_isChecked)
					{
						RunAction17();
						_isChecked = false;
					}
					else
					{
						CustomOkCmd2();
					}
				}
			}
		}
	}

	public ObservableCollection<NameRawModel> MultiValues
	{
		get
		{
			return _multiValues;
		}
		set
		{
			_multiValues = value;
			OnPropertyChanged("MultiValues");
		}
	}

	public ObservableCollection<RawNameModel> CustomValues
	{
		get
		{
			return _customValues;
		}
		set
		{
			_customValues = value;
			OnPropertyChanged("CustomValues");
		}
	}

	public RawNameModel CurrentCustomSelectedValue { get; set; }

	public RawNameModel CustomSelectedValue
	{
		get
		{
			return _customSelectedValue;
		}
		set
		{
			if (!_isEnabled8)
			{
				RunAction16();
				if (CurrentCustomSelectedValue == null)
				{
					CurrentCustomSelectedValue = value;
				}
				_customSelectedValue = value;
				CustomValue = _wikiArticlePath.GetText();
				CustomValueChangerVisible = value.RawName == "OWNVALUE";
				OnPropertyChanged("CustomSelectedValue");
				OnPropertyChanged("HasChanges");
				if (_isChecked)
				{
					RunAction17();
					_isChecked = false;
				}
				else if (!CustomValueChangerVisible)
				{
					CustomOkCmd2();
				}
			}
		}
	}

	public int? CurrentSelectedIndex { get; set; }

	public int? SelectedIndex
	{
		get
		{
			return _selectedIndex;
		}
		set
		{
			if (_isEnabled8)
			{
				return;
			}
			RunAction16();
			if (!CurrentSelectedIndex.HasValue)
			{
				CurrentSelectedIndex = value;
			}
			_selectedIndex = value;
			OnPropertyChanged("SelectedIndex");
			OnPropertyChanged("HasChanges");
			if (!_isEnabled5)
			{
				if (_isChecked)
				{
					RunAction17();
					_isChecked = false;
				}
				else
				{
					CustomOkCmd2();
				}
			}
		}
	}

	public bool HasChanges
	{
		get
		{
			if (_hasChanges == null && IsChecked == CurrentStatusDouble && SelectedIndex == CurrentSelectedIndex && !(CurrentCustomValue != CustomValue))
			{
				return _customSelectedValue != CurrentCustomSelectedValue;
			}
			return true;
		}
	}

	public bool CustomValueChangerVisible
	{
		get
		{
			return CustomValueChangerVisible2;
		}
		set
		{
			CustomValueChangerVisible2 = value;
			OnPropertyChanged("CustomValueChangerVisible");
		}
	}

	public string CurrentCustomValue { get; set; }

	public string CustomValue
	{
		get
		{
			return CustomValue2;
		}
		set
		{
			RunAction16();
			if (CurrentCustomValue == null)
			{
				CurrentCustomValue = value;
			}
			CustomValue2 = value;
			OnPropertyChanged("HasChanges");
			OnPropertyChanged("CustomValue");
		}
	}

	public RelayCommand CustomOkCmd => _customOkCmd ?? (_customOkCmd = new RelayCommand(ExecuteCustomOkCmd));

	public bool IsEditable
	{
		get
		{
			return _wikiArticlePath.IsEditable;
		}
		set
		{
			_wikiArticlePath.IsEditable = value;
			OnPropertyChanged("IsEditable");
		}
	}

	public RelayCommand ForceOn => new RelayCommand(ExecuteForceOn);

	public RelayCommand ForceOff => new RelayCommand(ExecuteForceOff);

	public RelayCommand EditCommand => _editCommand ?? (_editCommand = new RelayCommand(ExecuteEdit));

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

	internal NameBModel(IsEditableDto isEditableDto, Type type, bool flag2 = false, string text3 = null)
	{
		_targetType = type;
		_jsonTweakService = new JsonTweakService(isEditableDto);
		_wikiArticlePath = isEditableDto;
		_list = _wikiArticlePath.Tweaks.Where((TweakTypeDto tweakTypeDto34) => !TweakCheckerService.IsValidTweakTypeDto(tweakTypeDto34)).ToList();
		_isEnabled2 = _wikiArticlePath.Tweaks.Count > 0 && _wikiArticlePath.Tweaks.All((TweakTypeDto tweakTypeDto35) => tweakTypeDto35?.TweakType == "TASK") && _list.Count == 0;
		string text4;
		if (!string.IsNullOrWhiteSpace(text3))
		{
			text4 = text3;
			goto IL_0207;
		}
		object obj;
		if ((object)type != null)
		{
			obj = type.FullName;
			if (obj != null)
			{
				goto IL_01e7;
			}
		}
		obj = "CUSTOM";
		goto IL_01e7;
		IL_0207:
		_text = text4;
		RunAction3();
		RunActionBoolean(flag2);
		_childs.CollectionChanged += OnNotifyCollectionChanged;
		return;
		IL_01e7:
		text4 = $"{obj}|{_wikiArticlePath.Name}|{_wikiArticlePath.Id}";
		goto IL_0207;
	}

	public void RemoveEntry(OnEditModel onEditModel)
	{
		TweakStepsScript.Remove(onEditModel);
		TweakStepsDouble.Remove(onEditModel);
		OnPropertyChanged("TweakStepsScript");
		OnPropertyChanged("TweakStepsDouble");
	}

	public void ResetState()
	{
		_wikiArticlePath.Name = NameB;
		_wikiArticlePath.Description = DescB;
		_wikiArticlePath.Tweaks.Clear();
		if (_iconB != MaterialIconKind.EmoticonCool)
		{
			_wikiArticlePath.IconPath = _iconB.ToString();
		}
		if (IsScript.GetValueOrDefault())
		{
			foreach (OnEditModel item in TweakStepsScript)
			{
				_wikiArticlePath.Tweaks.Add(item._tweakTypeD);
			}
		}
		if (IsScript == false)
		{
			foreach (OnEditModel item2 in TweakStepsDouble)
			{
				_wikiArticlePath.Tweaks.Add(item2._tweakTypeD);
			}
		}
		OnPropertyChanged("Name");
		OnPropertyChanged("Description");
		OnPropertyChanged("jsonTweakStepDtos");
		foreach (TweakTypeDto item3 in GetTweakTypeDto())
		{
			OnPropertyChanged("Key");
			OnPropertyChanged("Path");
			foreach (ValueTypesDto value in item3.Values)
			{
				_ = value;
				OnPropertyChanged("Value");
			}
		}
	}

	internal void RunAction2()
	{
		OnPropertyChanged("OnPropertyChangedForce");
	}

	internal string GetText()
	{
		return _text;
	}

	internal Task GetTask()
	{
		return _task;
	}

	private void SetTask(Task task)
	{
		_task = task;
	}

	internal Task GetTask2()
	{
		return _task2;
	}

	private void SetTask2(Task task)
	{
		_task2 = task;
	}

	private void RunAction3()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		await Task.Run((Action)RunAction18);
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
	}

	public string GetText2()
	{
		return LocalizationService.GetString(_wikiArticlePath.Name);
	}

	internal IsEditableDto GetIsEditableDto()
	{
		return _wikiArticlePath;
	}

	internal int CalculateValue()
	{
		return _wikiArticlePath.Level;
	}

	internal Guid GetGuid()
	{
		return _wikiArticlePath.Id;
	}

	internal string GetText3()
	{
		return _wikiArticlePath.Group;
	}

	internal bool Validate2()
	{
		if (ClientConfigManifestService.GetInstance().Validate("json-tweak", _wikiArticlePath.Id.ToString()))
		{
			if (!(_targetType == null))
			{
				return TweakingModeControllerService.GetInstance().IsValidIsEditableDto(_wikiArticlePath);
			}
			return true;
		}
		return false;
	}

	internal bool IsValidTweakingMode(TweakingMode tweakingMode)
	{
		if (!(_targetType == null))
		{
			return TweakingModeControllerService.ContainsItem(_wikiArticlePath, tweakingMode, null);
		}
		return true;
	}

	internal void RunAction4()
	{
		OnPropertyChanged("ModeVisibility");
		OnPropertyChanged("IsInteractionEnabled");
		OnPropertyChanged("IsBlocked");
	}

	internal List<TweakTypeDto> GetTweakTypeDto()
	{
		return _wikiArticlePath.Tweaks;
	}

	internal bool ContainsItem()
	{
		return _wikiArticlePath.Arguments.Contains("LEVEL");
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		return _materialIconKind;
	}

	private void SetMaterialIconKind(MaterialIconKind materialIconKind)
	{
		_materialIconKind = materialIconKind;
	}

	internal static bool ValidateBoolean(bool enabled, bool flag, bool flag2, bool flag3)
	{
		if (!enabled || flag2)
		{
			return true;
		}
		return flag && flag3;
	}

	internal static bool Validate3(bool enabled, bool flag, bool flag2)
	{
		return !enabled || flag || flag2;
	}

	private bool Matches(string value)
	{
		if (_hasChanges != null)
		{
			return CryptoHelper.IsValidByte(_hasChanges, "DEFAULT");
		}
		if (value == null)
		{
			value = GetText7();
		}
		if (string.Equals(value, "DEFAULT", StringComparison.Ordinal))
		{
			return true;
		}
		if (_wikiArticlePath.Type == "CUSTOM_VALUE")
		{
			return CustomSelectedValue?.Validate2() ?? false;
		}
		return false;
	}

	internal bool Validate4()
	{
		return CurrentValueType == "DEFAULT";
	}

	internal bool Validate5()
	{
		return _wikiArticlePath.ContainsItem();
	}

	internal bool Validate6()
	{
		if (!_isEnabled2 && !_isEnabled6)
		{
			return TweakCheckerService.ContainsItemString(_wikiArticlePath.NoSupport);
		}
		return false;
	}

	internal bool Validate7()
	{
		return CryptoHelper.IsValidIsEditableDto(_wikiArticlePath);
	}

	internal string GetText4()
	{
		return _wikiArticlePath.Name;
	}

	private string GetText5()
	{
		List<string> list2 = new List<string>();
		if (_isEnabled2)
		{
			list2.Add(LocalizationService.GetString("ScheduledTasksMissingWarn"));
		}
		if (WillBrake.Count > 0)
		{
			List<string> list = new List<string>();
			WillBrake.ForEach(delegate(string value48)
			{
				list.Add(LocalizationService.GetString(value48));
			});
			string text = ((TmType == "DOUBLE" && _wikiArticlePath.CreateBoolean()) ? LocalizationService.GetString("WillBrakeIfOn") : ((!(TmType == "DOUBLE") || _wikiArticlePath.CreateBoolean()) ? LocalizationService.GetString("WillBrakeIfBest") : LocalizationService.GetString("WillBrakeIfOff")));
			list2.Add(text + ": " + string.Join(", ", list));
		}
		if (list2.Count == 0)
		{
			return string.Empty;
		}
		WarnTextVisibility = Visibility.Visible;
		OnPropertyChanged("WarnTextVisibility");
		return string.Join(Environment.NewLine, list2);
	}

	private void RunAction5()
	{
		CancelOperation();
		if (WmiQueryHelper13.IsValidServicesDto(_wikiArticlePath.RamUsageSources))
		{
			_cts = new CancellationTokenSource();
			CleanupResourcesAsync(_cts).ApplyTask(flag: false);
		}
	}

	private void CancelOperation()
	{
		CancellationTokenSource cts = _cts;
		_cts = null;
		cts?.Cancel();
		CurrentRamUsageVisibility = Visibility.Collapsed;
		CurrentRamUsageToolTip = "При отключении освободится примерно такое количество памяти в ОЗУ";
	}

	private async Task CleanupResourcesAsync(CancellationTokenSource cancellationTokenSource)
	{
		CancellationToken token = cancellationTokenSource.Token;
		try
		{
			while (!token.IsCancellationRequested && ShowDescription)
			{
				Int64Handler6 int64Handler = await WmiQueryHelper13.CreateInt64Handler6Async(_wikiArticlePath.RamUsageSources, token);
				if (!token.IsCancellationRequested)
				{
					CurrentRamUsageText = WmiQueryHelper13.FormatTextInt64(int64Handler.GetNumber());
					CurrentRamUsageToolTip = FormatText(int64Handler);
					IsCurrentRamUsageApproximate = int64Handler.GetFlag();
					CurrentRamUsageVisibility = Visibility.Visible;
					await Task.Delay(TimeSpan.FromSeconds(3.0), token);
					continue;
				}
				break;
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			cancellationTokenSource.Dispose();
		}
	}

	private static string FormatText(Int64Handler6 int64Handler6)
	{
		List<string> list = new List<string>
		{
			"При отключении освободится примерно такое количество памяти в ОЗУ",
			string.Empty,
			"RAM now: " + WmiQueryHelper13.FormatTextInt64(int64Handler6.GetNumber()),
			"RAM peak: " + WmiQueryHelper13.FormatTextInt64(int64Handler6.GetNumber2()),
			string.Empty
		};
		List<string> list2 = int64Handler6.GetReadOnlyList().Select((ProcessEntry processEntry37) => $"{processEntry37.GetText()} (PID {processEntry37.GetNumber()}): RAM {WmiQueryHelper13.FormatText(processEntry37.GetNumber2())} (peak {WmiQueryHelper13.FormatText(processEntry37.GetNumber3())})").ToList();
		if (list2.Count == 0)
		{
			list2.Add("Процессы не найдены");
		}
		list.Add("Processes:");
		list.AddRange(list2);
		return string.Join(Environment.NewLine, list);
	}

	internal static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return "ExperimentalTweakDefaultToolTip";
	}

	private void RunAction6()
	{
		UpdateAsync4().ApplyTask(flag: false);
	}

	private async Task UpdateAsync4()
	{
		await Task.Run((Action)UpdateUi);
	}

	private void RunAction7()
	{
		UpdateAsync5().ApplyTask(flag: false);
	}

	private async Task UpdateAsync5()
	{
		await Task.Run((Action)RunAction19);
	}

	public void RunActionBoolean(bool enabled)
	{
		SetTask(UpdateAsyncBoolean(enabled));
		GetTask().ApplyTask(flag: false);
	}

	public async Task UpdateAsyncBoolean(bool enabled)
	{
		await Task.Run(delegate
		{
			CurrentCustomSelectedValue = null;
			CurrentStatusDouble = null;
			CurrentSelectedIndex = null;
			CurrentCustomValue = null;
			CurrentValueType = _wikiArticlePath.FormatText(enabled);
			_isEnabled6 = CurrentValueType == "UNAVAILABLE";
			OnPropertyChanged("IsInteractionEnabled");
			if (_isEnabled6)
			{
				_isChecked2 = null;
				DoubleCBVisibility = Visibility.Visible;
				OnPropertyChanged("IsChecked");
				OnPropertyChanged("DoubleSwitchIsChecked");
				_isEnabled3 = true;
				RunAction17();
			}
			else
			{
				if (_wikiArticlePath.Type == "DOUBLE")
				{
					bool? flag = (IsCheckReversed ? (CurrentValueType != "BEST") : (CurrentValueType != "DEFAULT"));
					bool? flag2 = ((!IsCheckReversed) ? flag : (!flag));
					DoubleCheckBoxStyle = LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(IsCheckReversed, flag2));
					IsChecked = flag;
					DoubleCBVisibility = Visibility.Visible;
				}
				else if (_wikiArticlePath.Type == "DEBLOAT")
				{
					IsChecked = CurrentValueType != "DEFAULT";
					DebloatVisibility = Visibility.Visible;
				}
				else if (_wikiArticlePath.Type == "CUSTOM_VALUE")
				{
					CustomVisibility = Visibility.Visible;
					if (_customValues == null)
					{
						RunAction6();
					}
					else
					{
						RunAction7();
					}
				}
				else if (_wikiArticlePath.Type == "MULTI")
				{
					MultiVisibility = Visibility.Visible;
					if (MultiValues == null)
					{
						MultiValues = NotRecommendedForYourPCService.GetInstance().ResolveNameRawModel(_wikiArticlePath.Tweaks.First().Values);
					}
					SelectedIndex = ((!(CurrentValueType == "DEFAULT")) ? ((CurrentValueType == "OPTIMAL") ? 1 : 2) : 0);
				}
				else if (_wikiArticlePath.Type == "IMPORT" || _wikiArticlePath.Type == "SCRIPT")
				{
					if (_wikiArticlePath.Type == "IMPORT")
					{
						ImportVisibility = Visibility.Visible;
					}
					if (_wikiArticlePath.Type == "SCRIPT")
					{
						ScriptVisibility = Visibility.Visible;
					}
					IsChecked = false;
				}
				OnPropertyChanged("IsChecked");
				OnPropertyChanged("HasChanges");
				_isEnabled3 = true;
			}
		});
	}

	private void CustomOkCmd2()
	{
		SetTask2(CleanupResourcesAsync2());
		GetTask2().ApplyTask(flag: false);
	}

	private async Task CleanupResourcesAsync2()
	{
		if (_hasChanges == null && (Childs.Count > 0 || List.Count > 0) && _isEnabled3)
		{
			if (IsChecked.Value)
			{
				foreach (NameBModel item in Childs.ToList())
				{
					item.IsChecked = true;
				}
			}
			else
			{
				foreach (NameBModel item2 in List.ToList())
				{
					item2.IsChecked = false;
				}
			}
		}
		if (!HasChanges)
		{
			RunAction9();
		}
		else
		{
			RunAction8();
		}
		await Task.CompletedTask;
	}

	private void RunAction8()
	{
		CleanupResourcesAsync3().ApplyTask(flag: false);
	}

	private async Task CleanupResourcesAsync3()
	{
		bool flag = _hasChanges != null && CryptoHelper.IsValidByte(_hasChanges, "DEFAULT");
		if (!Validate2() && !flag)
		{
			RunAction17();
			return;
		}
		if (IsEnabled)
		{
			if (_hasChanges == null && _wikiArticlePath.OnWith != null && _wikiArticlePath.OnWith.Count > 0 && !IsChecked.Value)
			{
				foreach (string item in _wikiArticlePath.OnWith)
				{
					NameBModel nameBModel = await TweaksResourceLoader.ResolveNameBModelAsync(item);
					if (nameBModel != null && nameBModel.Validate2())
					{
						nameBModel.ForceOn.Execute(null);
					}
				}
			}
			if (_hasChanges == null && _wikiArticlePath.OffWith != null && _wikiArticlePath.OffWith.Count > 0 && IsChecked.Value)
			{
				foreach (string item2 in _wikiArticlePath.OffWith)
				{
					NameBModel nameBModel2 = await TweaksResourceLoader.ResolveNameBModelAsync(item2);
					if (nameBModel2 != null && nameBModel2.Validate2())
					{
						nameBModel2.ForceOff.Execute(null);
					}
				}
			}
			if (_hasChanges == null && AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive() && !_wikiArticlePath.Arguments.Contains("NOINSTANTAPPLY"))
			{
				_isEnabled8 = true;
				await UpdateAsync7(LocalizationService.GetString("Applying"), VisualUtils.yellowColor);
				await ApplyCustomValueModel2Async(GetCustomValueModel2());
				_isEnabled8 = false;
				_isChecked = true;
				RunActionBoolean(enabled: false);
				return;
			}
			_isEnabled = true;
			TweakQueueManager.GetInstance().ComputeString(GetText(), GetJsonTweakService, GetCustomValueModel2(), IsEnabled2, Validate3(IsEnabled2, LicenseStateStore.IsProActive(), Matches(null)));
		}
		RunAction17();
	}

	private void RunAction9()
	{
		if (_isEnabled && IsEnabled)
		{
			TweakQueueManager.GetInstance().ContainsItemType(typeof(JsonTweakService), GetText());
		}
		RunAction17();
	}

	private CustomValueModel2 GetCustomValueModel2()
	{
		CustomValueModel2 customValueModel = new CustomValueModel2();
		customValueModel.SetText((_hasChanges == null) ? GetText7() : CryptoHelper.FormatTextByte(_hasChanges));
		customValueModel.CustomValue = ((_hasChanges == null) ? GetText6() : _text2);
		customValueModel.SetByte(_hasChanges?.ToArray());
		return customValueModel;
	}

	private string GetText6()
	{
		if (_wikiArticlePath.Type != "CUSTOM_VALUE")
		{
			return null;
		}
		if (CustomSelectedValue.RawName == "OWNVALUE")
		{
			return CustomValue;
		}
		return TweakCheckerService.FormatText3(_wikiArticlePath, CustomSelectedValue.RawName);
	}

	public string GetText7()
	{
		if (!(_wikiArticlePath.Type == "DOUBLE") && !(_wikiArticlePath.Type == "DEBLOAT"))
		{
			if (_wikiArticlePath.Type == "MULTI")
			{
				switch (SelectedIndex)
				{
				case 0:
					return "DEFAULT";
				case 1:
					return "OPTIMAL";
				case 2:
					return "BEST";
				}
			}
			if (_wikiArticlePath.Type == "CUSTOM_VALUE")
			{
				return "CUSTOM";
			}
			if (_wikiArticlePath.Type == "IMPORT")
			{
				if (IsChecked.HasValue && IsChecked.Value)
				{
					return "BEST";
				}
				return "DEFAULT";
			}
			if (_wikiArticlePath.Type == "SCRIPT")
			{
				return "BEST";
			}
			throw new Exception("Неопределённый ValueType");
		}
		if (_wikiArticlePath.CreateBoolean4())
		{
			if (!IsCheckReversed)
			{
				if (IsChecked.HasValue && IsChecked.Value)
				{
					return "BEST";
				}
				return "ON";
			}
			if (IsChecked.HasValue && IsChecked.Value)
			{
				return "ON";
			}
			return "BEST";
		}
		if (_wikiArticlePath.CreateBoolean5())
		{
			if (!IsCheckReversed)
			{
				if (IsChecked.HasValue && IsChecked.Value)
				{
					return "BEST";
				}
				return "OFF";
			}
			if (IsChecked.HasValue && IsChecked.Value)
			{
				return "OFF";
			}
			return "BEST";
		}
		if (!IsCheckReversed)
		{
			if (IsChecked.HasValue && IsChecked.Value)
			{
				return "BEST";
			}
			return "DEFAULT";
		}
		if (IsChecked.HasValue && IsChecked.Value)
		{
			return "DEFAULT";
		}
		return "BEST";
	}

	public async Task UpdateAsyncString(string value)
	{
		if (_isEnabled2 || (!Validate2() && !string.Equals(value, "DEFAULT", StringComparison.Ordinal)) || !Validate3(IsEnabled2, LicenseStateStore.IsProActive(), IsEnabled2 && Matches(value)))
		{
			return;
		}
		await Task.Run(delegate
		{
			JsonTweakService jsonTweakService = _jsonTweakService;
			if (jsonTweakService != null)
			{
				CustomValueModel2 customValueModel = new CustomValueModel2();
				customValueModel.SetText(value);
				jsonTweakService.RunAction(customValueModel);
			}
		});
	}

	public async Task ApplyCustomValueModel2Async(CustomValueModel2 customValueModel2)
	{
		if (!_isEnabled2 && Validate2() && Validate3(IsEnabled2, LicenseStateStore.IsProActive(), IsEnabled2 && Matches(customValueModel2?.GetText())))
		{
			await Task.Run(delegate
			{
				_jsonTweakService?.RunAction(customValueModel2);
			});
		}
	}

	public void RunAction10()
	{
		if (!Validate6() || !Validate2())
		{
			return;
		}
		if (_wikiArticlePath.Type == "DOUBLE")
		{
			IsChecked = !IsCheckReversed;
		}
		else if (_wikiArticlePath.Type == "CUSTOM_VALUE")
		{
			if (CustomValues.Any((RawNameModel rawNameModel39) => rawNameModel39.Validate3()))
			{
				CustomSelectedValue = CustomValues.FirstOrDefault((RawNameModel rawNameModel40) => rawNameModel40.Validate3());
			}
		}
		else if (_wikiArticlePath.Type == "MULTI")
		{
			SelectedIndex = 2;
		}
		else if (_wikiArticlePath.Type == "IMPORT" && _wikiArticlePath.CreateBoolean6())
		{
			IsChecked = true;
		}
	}

	public void RunAction11()
	{
		if (!Validate6() || !Validate2() || !_wikiArticlePath.CreateBoolean2())
		{
			return;
		}
		if (_wikiArticlePath.Type == "DOUBLE")
		{
			IsChecked = !IsCheckReversed;
		}
		else if (_wikiArticlePath.Type == "CUSTOM_VALUE")
		{
			if (CustomValues.Any((RawNameModel rawNameModel41) => rawNameModel41.Validate4()))
			{
				CustomSelectedValue = CustomValues.FirstOrDefault((RawNameModel rawNameModel42) => rawNameModel42.Validate4());
			}
		}
		else if (_wikiArticlePath.Type == "MULTI")
		{
			SelectedIndex = 1;
		}
		else if (_wikiArticlePath.Type == "IMPORT")
		{
			IsChecked = true;
		}
	}

	public void RunAction12()
	{
		if (!Validate6() || !Validate2())
		{
			return;
		}
		if (_wikiArticlePath.Type == "DOUBLE")
		{
			IsChecked = IsValidIsEditableDto(_wikiArticlePath);
		}
		else if (_wikiArticlePath.Type == "CUSTOM_VALUE")
		{
			if (CustomValues.Any((RawNameModel rawNameModel43) => rawNameModel43.Validate2()))
			{
				CustomSelectedValue = CustomValues.FirstOrDefault((RawNameModel rawNameModel44) => rawNameModel44.Validate2());
			}
		}
		else if (_wikiArticlePath.Type == "MULTI")
		{
			SelectedIndex = 0;
		}
	}

	internal static bool IsValidIsEditableDto(IsEditableDto isEditableDto)
	{
		return !isEditableDto.CreateBoolean7();
	}

	public void SetCustomSelectedValue(string value)
	{
		if (Validate6() && Validate2() && !(TmType != "CUSTOM_VALUE") && CustomValues.Any((RawNameModel rawNameModel52) => rawNameModel52.RawName == value))
		{
			CustomSelectedValue = CustomValues.FirstOrDefault((RawNameModel rawNameModel53) => rawNameModel53.RawName == value);
		}
	}

	public void RunAction13()
	{
		RunAction16();
		bool flag;
		switch (_wikiArticlePath.Type)
		{
		default:
			flag = false;
			break;
		case "DOUBLE":
		case "DEBLOAT":
		case "IMPORT":
		case "SCRIPT":
			flag = true;
			break;
		}
		if (flag)
		{
			IsChecked = CurrentStatusDouble;
		}
		else if (_wikiArticlePath.Type == "MULTI")
		{
			SelectedIndex = CurrentSelectedIndex;
		}
		else if (_wikiArticlePath.Type == "CUSTOM_VALUE")
		{
			CustomSelectedValue = CurrentCustomSelectedValue;
			CustomValue = CurrentCustomValue;
		}
	}

	internal void RunAction14()
	{
		RunAction13();
		_isEnabled = false;
		TweakQueueManager.GetInstance().ContainsItemType(typeof(JsonTweakService), GetText());
		RunAction17();
	}

	internal bool TryGetValue(BoosterXOptionKind14Manager input, out string text)
	{
		text = input?.GetText3();
		if (input != null && input.GetBoosterXOptionKind14() != (BoosterXOptionKind14)2)
		{
			if (input.GetBoosterXOptionKind14() == (BoosterXOptionKind14)0)
			{
				RunAction15();
				return true;
			}
			return TryGetValueByte(input.GetByte(), input.GetText(), out text);
		}
		return false;
	}

	internal BoosterXOptionKind14Manager ResolveBoosterXOptionKind14Manager(byte[] bytes, byte[] bytes2, string text2)
	{
		return CryptoHelper.ResolveBoosterXOptionKind14Manager(_wikiArticlePath, CurrentValueType, bytes, bytes2, text2);
	}

	internal bool TryGetValueString(string value, out string text)
	{
		if (MatchesString(value, CurrentValueType))
		{
			text = null;
			RunAction15();
			return true;
		}
		bool flag;
		if (!(flag = CryptoHelper.TryGetValue(_wikiArticlePath, value, out var bytes, out text)))
		{
			flag = CryptoHelper.TryGetValueIsEditableDto(_wikiArticlePath, value, out bytes, out text);
		}
		if (flag)
		{
			return TryGetValueByte(bytes, null, out text);
		}
		return false;
	}

	internal static bool MatchesString(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void RunAction15()
	{
		RunAction16();
		_isEnabled = false;
		TweakQueueManager.GetInstance().ContainsItemType(typeof(JsonTweakService), GetText());
		RunAction17();
	}

	private bool TryGetValueByte(byte[] bytes, string text, out string text2)
	{
		text2 = null;
		if (!Validate6())
		{
			text2 = "tweak is not supported on this system";
			return false;
		}
		if (!CryptoHelper.TryGetValue2(_wikiArticlePath, bytes, text, out text2))
		{
			return false;
		}
		bool flag = CryptoHelper.IsValidByte(bytes, "DEFAULT");
		if (!Validate2() && !flag)
		{
			text2 = "tweak is unavailable in the current mode";
			return false;
		}
		if (!Validate3(IsEnabled2, LicenseStateStore.IsProActive(), flag))
		{
			text2 = "PRO value requires an active license";
			return false;
		}
		_isEnabled4 = IsValidByte(bytes);
		_hasChanges = bytes.ToArray();
		_text2 = text;
		OnPropertyChanged("HasChanges");
		RunAction8();
		RunAction17();
		return true;
	}

	private bool IsValidByte(byte[] bytes)
	{
		Action action = FormatText2(_wikiArticlePath.Type, bytes) switch
		{
			"BEST" => RunAction10, 
			"OPTIMAL" => RunAction11, 
			"DEFAULT" => RunAction12, 
			_ => null, 
		};
		if (action == null)
		{
			return false;
		}
		_isEnabled5 = true;
		try
		{
			action();
			int num;
			if (CryptoHelper.TryGetValue(_wikiArticlePath, GetText7(), out var bytes2, out var _))
			{
				num = (ByteHelper.IsValidByte(bytes2, bytes) ? 1 : 0);
				if (num != 0)
				{
					goto IL_00aa;
				}
			}
			else
			{
				num = 0;
			}
			RunAction13();
			goto IL_00aa;
			IL_00aa:
			return (byte)num != 0;
		}
		finally
		{
			_isEnabled5 = false;
		}
	}

	internal static string FormatText2(string value, byte[] bytes)
	{
		if ((!(value == "DOUBLE") && !(value == "MULTI")) || 1 == 0)
		{
			return null;
		}
		string text = CryptoHelper.FormatTextByte(bytes);
		bool flag;
		switch (text)
		{
		default:
			flag = false;
			break;
		case "DEFAULT":
		case "OPTIMAL":
		case "BEST":
			flag = true;
			break;
		}
		if (!flag)
		{
			return null;
		}
		return text;
	}

	private void RunAction16()
	{
		if (_hasChanges != null)
		{
			_hasChanges = null;
			_text2 = null;
			_isEnabled4 = false;
			if (_isEnabled)
			{
				_isEnabled = false;
				TweakQueueManager.GetInstance().ContainsItemType(typeof(JsonTweakService), GetText());
			}
			OnPropertyChanged("HasChanges");
		}
	}

	public void RunAction17()
	{
		UpdateAsync6().ApplyTask(flag: false);
	}

	public async Task UpdateAsync6()
	{
		await Task.Run((Func<Task>)UpdateAsync8);
	}

	public bool ContainsItem2()
	{
		return _wikiArticlePath.Arguments.Contains("FUTUREPROOF");
	}

	public int CalculateValue2()
	{
		if (Validate6() && !Validate5() && !(CurrentValueType == "BEST"))
		{
			return _wikiArticlePath.RamInMB;
		}
		return 0;
	}

	public async Task UpdateAsync7(string value, SolidColorBrush brush)
	{
		await Task.Run(async delegate
		{
			if ((object)_targetType != null && !NavigationService.GetInstance().CreateBoolean(_targetType))
			{
				_statusOpacity = 1.0;
				_statusForeground = brush;
				_status = value;
				return;
			}
			_cts2.Cancel();
			_cts2 = new CancellationTokenSource();
			CancellationToken token = _cts2.Token;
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

	private void ExecuteChangeIcon(object value)
	{
		IconPage = MicrosoftXboxService.CalculateValueMaterialIconKind(MaterialIconKind.EmoticonCool, 150);
		ChoosingIcon = true;
	}

	private void ExecutePreviousIconPage(object value)
	{
		if (HasPreviousIconPage)
		{
			IconPage--;
		}
	}

	private void ExecuteNextIconPage(object value)
	{
		if (HasNextIconPage)
		{
			IconPage++;
		}
	}

	private void ExecuteIconChangeRequest(object value)
	{
		if (value is MaterialIconKind)
		{
			IconB = (MaterialIconKind)value;
			ChoosingIcon = false;
		}
	}

	private void ExecuteCancelEdit(object value)
	{
		OnEdit = false;
		_nameB = null;
		_descB = null;
		_isScript = null;
		_tweakStepsScript = null;
		_tweakStepsScript = new ObservableCollection<OnEditModel>();
		_tweakStepsDouble = null;
		_tweakStepsDouble = new ObservableCollection<OnEditModel>();
	}

	private void ExecuteAddRegistry(object value)
	{
		TweakStepsDouble.Add(new OnEditModel(new TweakTypeDto
		{
			TweakType = "REG",
			Path = LocalizationService.GetString("EnterRegPath"),
			Key = LocalizationService.GetString("EnterRegKey"),
			Values = new List<ValueTypesDto>
			{
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "DEFAULT" },
					Value = LocalizationService.GetString("EnterDefaultRegValue")
				},
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "BEST" },
					Value = LocalizationService.GetString("EnterBestRegValue")
				}
			}
		}, this));
		OnPropertyChanged("TweakStepsDouble");
	}

	private void ExecuteAddTask(object value)
	{
		TweakStepsDouble.Add(new OnEditModel(new TweakTypeDto
		{
			TweakType = "TASK",
			Path = LocalizationService.GetString("EnterTaskPath"),
			Values = new List<ValueTypesDto>
			{
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "DEFAULT" },
					Value = "Enable"
				},
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "BEST" },
					Value = "Disable"
				}
			}
		}, this));
		OnPropertyChanged("TweakStepsDouble");
	}

	private void ExecuteAddBcdedit(object value)
	{
		TweakStepsDouble.Add(new OnEditModel(new TweakTypeDto
		{
			TweakType = "BCDEDIT",
			Path = LocalizationService.GetString("EnterBcdeditPath"),
			Values = new List<ValueTypesDto>
			{
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "DEFAULT" },
					Value = LocalizationService.GetString("EnterDefaultRegValue")
				},
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "BEST" },
					Value = LocalizationService.GetString("EnterBestRegValue")
				}
			}
		}, this));
		OnPropertyChanged("TweakStepsDouble");
	}

	private void ExecuteAddDevice(object value)
	{
		TweakStepsDouble.Add(new OnEditModel(new TweakTypeDto
		{
			TweakType = "DEVICE",
			Path = LocalizationService.GetString("EnterDevicePath"),
			Values = new List<ValueTypesDto>
			{
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "DEFAULT" },
					Value = "Enable"
				},
				new ValueTypesDto
				{
					ValueTypes = new List<string> { "BEST" },
					Value = "Disable"
				}
			}
		}, this));
		OnPropertyChanged("TweakStepsDouble");
	}

	private void RunAction18()
	{
		_name = GetText2();
		_quickDesk = LocalizationService.GetString(_wikiArticlePath.Name + "QuickDesk");
		_hasQuickDesk = _quickDesk != _wikiArticlePath.Name + "QuickDesk";
		_descriptionShort = LocalizationService.GetString(_wikiArticlePath.Name + "SimpleDesc");
		_hasSimpleDesk = _descriptionShort != _wikiArticlePath.Name + "SimpleDesc";
		_descriptionLong = LocalizationService.GetString(_wikiArticlePath.Name + "DeepDesc");
		DescriptionVisibility = (_hasSimpleDesk ? Visibility.Collapsed : Visibility.Visible);
		List<CurrentValueTextModel> list = new List<CurrentValueTextModel>();
		_list.ForEach(delegate(TweakTypeDto tweakTypeDto14)
		{
			list.Add(new CurrentValueTextModel(tweakTypeDto14));
		});
		TweakInfoVMs2 = list;
		ConsiderVisibility2 = ((!(LocalizationService.GetString(_wikiArticlePath.Name + "Nuances") != _wikiArticlePath.Name + "Nuances")) ? Visibility.Collapsed : Visibility.Visible);
		WarnText2 = GetText5();
		if (ByteHelper.CreateBoolean(_wikiArticlePath.NoSupport))
		{
			_noSupportText = NotRecommendedForYourPCService.GetInstance().FormatText(_wikiArticlePath.NoSupport);
			OnPropertyChanged("NoSupportText");
		}
		if (ByteHelper.CreateBoolean(_wikiArticlePath.Alert))
		{
			AlertVisibility = Visibility.Visible;
			List<string> values = _wikiArticlePath.Alert.Select((string value36) => LocalizationService.GetString(value36)).ToList();
			AlertText = string.Join(", ", values);
			AlertIcon = NotRecommendedForYourPCService.GetInstance().ResolveMaterialIconKindString(_wikiArticlePath.Alert.First());
		}
		Icon = NotRecommendedForYourPCService.GetInstance().ResolveMaterialIconKind(_wikiArticlePath.IconPath);
		OnPropertyChanged("RunHelperAsync");
		OnPropertyChanged("Name");
		OnPropertyChanged("QuickDesk");
		OnPropertyChanged("HasQuickDesk");
		OnPropertyChanged("HasSimpleDesk");
		OnPropertyChanged("DescriptionShort");
		OnPropertyChanged("DescriptionLong");
		OnPropertyChanged("Recommendation");
		OnPropertyChanged("Consider");
		OnPropertyChanged("WarnText");
		OnPropertyChanged("WarnTextVisibility");
	}

	private void UpdateUi()
	{
		if (_customValues != null)
		{
			return;
		}
		List<RawNameModel> list = new List<RawNameModel>();
		foreach (ValueTypesDto valueTypesDto in GetTweakTypeDto().First().Values)
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				list.Add(new RawNameModel(valueTypesDto));
			});
		}
		Application.Current.Dispatcher.Invoke(delegate
		{
			list.Add(new RawNameModel(new ValueTypesDto
			{
				ValueTypes = new List<string> { "OWNVALUE" }
			}));
			CustomValues = new ObservableCollection<RawNameModel>(list);
			RunAction7();
		});
	}

	private void RunAction19()
	{
		try
		{
			string text = _wikiArticlePath.FormatText(enabled: false);
			if (text == "DEFAULT")
			{
				CustomSelectedValue = CustomValues.First((RawNameModel rawNameModel38) => rawNameModel38.Validate2());
			}
			else
			{
				CustomSelectedValue = CustomValues.First((RawNameModel rawNameModel24) => rawNameModel24.RawName == text);
			}
		}
		catch
		{
			AppLogger.LogError("error while loading tweak");
		}
	}

	private void ExecuteCustomOkCmd(object value)
	{
		if (!_isEnabled8)
		{
			CustomOkCmd2();
		}
	}

	private JsonTweakService GetJsonTweakService()
	{
		return _jsonTweakService;
	}

	private void ExecuteForceOn(object value)
	{
		if (!IsEnabled3 && !(_wikiArticlePath.Type != "DOUBLE"))
		{
			CurrentStatusDouble = true;
			IsChecked = false;
		}
	}

	private void ExecuteForceOff(object value)
	{
		if (!IsEnabled3 && !(_wikiArticlePath.Type != "DOUBLE"))
		{
			CurrentStatusDouble = false;
			IsChecked = true;
		}
	}

	private void ExecuteEdit(object value)
	{
		if (IsEditable && LicenseStateStore.IsProActive())
		{
			OnEdit = true;
			OnPropertyChanged("EditCommand");
		}
	}

	private async Task UpdateAsync8()
	{
		if (_isEnabled6)
		{
			await UpdateAsync7(LocalizationService.GetString("MdmPolicyStateUnavailable"), VisualUtils.grayColor);
		}
		else if (IsEnabled3)
		{
			await UpdateAsync7(LocalizationService.GetString("Blocked"), VisualUtils.grayColor);
		}
		else if (_hasChanges == null || _isEnabled4)
		{
			if (TmType == "MULTI")
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
				MultiValues.RunAction(delegate(NameRawModel nameRawModel45)
				{
					nameRawModel45.RunAction2();
				});
			}
			if (TmType == "CUSTOM_VALUE")
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
				CustomValues?.RunAction(delegate(RawNameModel rawNameModel46)
				{
					rawNameModel46.RunAction2();
				});
			}
			if (TmType != "IMPORT" && TmType != "DEBLOAT" && TmType != "SCRIPT")
			{
				if (HasChanges && IsCheckReversed && IsChecked == false)
				{
					await UpdateAsync7(LocalizationService.GetString("willbeenabled"), VisualUtils.mainColor);
				}
				if (HasChanges && IsCheckReversed && IsChecked.GetValueOrDefault())
				{
					await UpdateAsync7(LocalizationService.GetString("willbedisabled"), VisualUtils.redColor);
				}
				if (!HasChanges && IsCheckReversed && IsChecked == false)
				{
					await UpdateAsync7(LocalizationService.GetString("enabled"), VisualUtils.mainColor);
				}
				if (!HasChanges && IsCheckReversed && IsChecked.GetValueOrDefault())
				{
					await UpdateAsync7(LocalizationService.GetString("disabled"), VisualUtils.redColor);
				}
				if (HasChanges && !IsCheckReversed && IsChecked == false)
				{
					await UpdateAsync7(LocalizationService.GetString("willbeenabled"), VisualUtils.redColor);
				}
				if (HasChanges && !IsCheckReversed && IsChecked.GetValueOrDefault())
				{
					await UpdateAsync7(LocalizationService.GetString("willbedisabled"), VisualUtils.mainColor);
				}
				if (!HasChanges && !IsCheckReversed && IsChecked == false)
				{
					await UpdateAsync7(LocalizationService.GetString("enabled"), VisualUtils.redColor);
				}
				if (!HasChanges && !IsCheckReversed && IsChecked.GetValueOrDefault())
				{
					await UpdateAsync7(LocalizationService.GetString("disabled"), VisualUtils.mainColor);
				}
				if (!HasChanges && !IsChecked.HasValue)
				{
					await UpdateAsync7(" ", VisualUtils.mainColor);
				}
				if (HasChanges && !IsChecked.HasValue)
				{
					await UpdateAsync7(LocalizationService.GetString("willbechanged"), VisualUtils.mainColor);
				}
			}
			if (TmType == "DEBLOAT" && !HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "DEBLOAT" && !HasChanges && IsChecked == false)
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "DEBLOAT" && HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(LocalizationService.GetString("willbedeleted"), VisualUtils.mainColor);
			}
			if (TmType == "IMPORT" && !HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "IMPORT" && !HasChanges && IsChecked == false)
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "IMPORT" && HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(LocalizationService.GetString("ProfileWillBeImported"), VisualUtils.mainColor);
			}
			if (TmType == "SCRIPT" && !HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "SCRIPT" && !HasChanges && IsChecked == false)
			{
				await UpdateAsync7(" ", VisualUtils.mainColor);
			}
			if (TmType == "SCRIPT" && HasChanges && IsChecked.GetValueOrDefault())
			{
				await UpdateAsync7(LocalizationService.GetString("WillBeExecuted"), VisualUtils.mainColor);
			}
		}
		else
		{
			await UpdateAsync7(LocalizationService.GetString("willbechanged"), VisualUtils.mainColor);
		}
	}
}
