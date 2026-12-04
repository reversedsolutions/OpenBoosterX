using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using Microsoft.Win32;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Core;

public sealed class NVIDIAPageVMService : ObservableViewModelBase
{
	private readonly AnimationOpacityModel2 _animationOpacity;

	public bool IsEnabled = true;

	private bool _isScannedForPredefined;

	private BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel _baseProfile;

	private BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel _currentProfile;

	private Dictionary<string, string> _applications = new Dictionary<string, string>();

	private ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> _profiles = new ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel>();

	private ObservableCollection<IsEditedModel> _settingModels = new ObservableCollection<IsEditedModel>();

	public bool IsEnabled2;

	private bool _isEnabled;

	private readonly object _syncRoot = new object();

	private Task _task;

	private RelayCommand _refreshCommand;

	private RelayCommand _onProfileChangedCommand;

	private RelayCommand _onSettingValueChangedCommand;

	private RelayCommand _onSettingNumericCommitCommand;

	private RelayCommand _onSettingNumericEnterCommand;

	private bool _isProfileExport;

	private RelayCommand _exportClickCommand;

	private bool _isProfileImport;

	private string _text;

	private RelayCommand _importClickCommand;

	private RelayCommand _optimalClickCommand;

	private RelayCommand _resetProfileClickCommand;

	private ResetType _resetType = (ResetType)2;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public double MainOpacity => _animationOpacity.MainOpacity;

	public bool IsHardMode => AppSettings.Stored.GetIsNvidiaHardMode().GetValueOrDefault();

	public Visibility IsHardModeVisibility
	{
		get
		{
			if (!IsHardMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsScannedForPredefined
	{
		get
		{
			return _isScannedForPredefined;
		}
		private set
		{
			_isScannedForPredefined = value;
			OnPropertyChanged("IsScannedForPredefined");
		}
	}

	public BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel BaseProfile
	{
		get
		{
			return _baseProfile;
		}
		private set
		{
			_baseProfile = value;
			OnPropertyChanged("BaseProfile");
		}
	}

	public BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel CurrentProfile
	{
		get
		{
			return _currentProfile;
		}
		private set
		{
			_currentProfile = value;
			ResetProfileClick(LocalizationService.GetString(value.ProfileName), VisualUtils.mainColor);
			OnPropertyChanged("CurrentProfile");
		}
	}

	public Dictionary<string, string> Applications
	{
		get
		{
			return _applications;
		}
		private set
		{
			if (value != _applications)
			{
				_applications = value;
				OnPropertyChanged("Applications");
				OnPropertyChanged("ApplicationsFormatted");
			}
		}
	}

	public int EditCount
	{
		get
		{
			return BackEndService.Count;
		}
		set
		{
			if (value != BackEndService.Count)
			{
				BackEndService.Count = value;
				TweakQueueManager.GetInstance().RunAction2();
				OnPropertyChanged("EditCount");
			}
		}
	}

	public string ApplicationsFormatted => string.Join(" ; ", _applications.Values);

	public ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> Profiles
	{
		get
		{
			return _profiles;
		}
		private set
		{
			if (value != _profiles)
			{
				_profiles = value;
				OnPropertyChanged("Profiles");
			}
		}
	}

	public ObservableCollection<IsEditedModel> SettingModels
	{
		get
		{
			return _settingModels;
		}
		private set
		{
			if (value != _settingModels)
			{
				_settingModels = value;
				OnPropertyChanged("SettingModels");
			}
		}
	}

	public ICollectionView SettingItemsCollectionView { get; private set; }

	public RelayCommand RefreshCommand => _refreshCommand ?? (_refreshCommand = new RelayCommand(ExecuteRefresh));

	public RelayCommand OnProfileChangedCommand => _onProfileChangedCommand ?? (_onProfileChangedCommand = new RelayCommand(ExecuteOnProfileChanged));

	public RelayCommand OnSettingValueChangedCommand => _onSettingValueChangedCommand ?? (_onSettingValueChangedCommand = new RelayCommand(ExecuteOnSettingValueChanged));

	public RelayCommand OnSettingNumericCommitCommand => _onSettingNumericCommitCommand ?? (_onSettingNumericCommitCommand = new RelayCommand(ExecuteOnSettingNumericCommit));

	public RelayCommand OnSettingNumericEnterCommand => _onSettingNumericEnterCommand ?? (_onSettingNumericEnterCommand = new RelayCommand(ExecuteOnSettingNumericEnter));

	public bool IsProfileExport
	{
		get
		{
			return _isProfileExport;
		}
		set
		{
			_isProfileExport = value;
			OnPropertyChanged("IsProfileExport");
		}
	}

	public RelayCommand ExportClickCommand => _exportClickCommand ?? (_exportClickCommand = new RelayCommand(ExecuteExportClick));

	public bool IsProfileImport
	{
		get
		{
			return _isProfileImport;
		}
		set
		{
			_isProfileImport = value;
			OnPropertyChanged("IsProfileImport");
		}
	}

	public RelayCommand ImportClickCommand => _importClickCommand ?? (_importClickCommand = new RelayCommand(ExecuteImportClick));

	public RelayCommand OptimalClickCommand => _optimalClickCommand ?? (_optimalClickCommand = new RelayCommand(ExecuteOptimalClick));

	public RelayCommand ResetProfileClickCommand => _resetProfileClickCommand ?? (_resetProfileClickCommand = new RelayCommand(ExecuteResetProfileClick, CanExecuteResetProfileClick));

	public ResetType ResetType
	{
		get
		{
			return _resetType;
		}
		private set
		{
			_resetType = value;
			OnPropertyChanged("ResetType");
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
			_statusText = value;
			OnPropertyChanged("StatusText");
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
			_statusColor = value;
			OnPropertyChanged("StatusColor");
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

	public NVIDIAPageVMService()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
		IsEnabled = true;
		SetSettingItemsCollectionView();
	}

	private void SetSettingItemsCollectionView()
	{
		SettingItemsCollectionView = CollectionViewSource.GetDefaultView(SettingModels);
		SettingItemsCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
		SettingItemsCollectionView.SortDescriptions.Add(new SortDescription("GroupName", ListSortDirection.Ascending));
		OnPropertyChanged("SettingItemsCollectionView");
	}

	private void RunAction2()
	{
		_animationOpacity.RunAction();
	}

	private void RunAction3()
	{
		_animationOpacity.RunAction2();
	}

	internal Task RefreshAsync()
	{
		return UpdateAsyncBoolean(enabled: true);
	}

	public Task UpdateAsync3()
	{
		return UpdateAsyncBoolean(enabled: false);
	}

	private Task UpdateAsyncBoolean(bool enabled)
	{
		lock (_syncRoot)
		{
			if (_task != null && !_task.IsCompleted)
			{
				return _task;
			}
			if (!enabled && _isEnabled)
			{
				return Task.CompletedTask;
			}
			_task = UpdateAsync4();
			return _task;
		}
	}

	private async Task UpdateAsync4()
	{
		if (IsEnabled2)
		{
			return;
		}
		IsEnabled2 = true;
		IsEnabled = true;
		RunAction2();
		try
		{
			if (await ValidateAsync())
			{
				EditCount = 0;
				TweakQueueManager.GetInstance().RemoveEntry2<CustomNameModel>();
				await Task.Run((Action)VersionModelExtensions.RunAction2);
				if (_isEnabled)
				{
					await ApplyCancellationTokenAsyncCancellationToken(default(CancellationToken));
				}
				await ApplyCancellationTokenAsync(default(CancellationToken));
				TweakQueueManager.GetInstance().RunAction2();
				_isEnabled = true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[NVIDIAPageVM] Failed to refresh NVIDIA profiles", exception);
		}
		finally
		{
			IsEnabled = false;
			RunAction3();
			IsEnabled2 = false;
		}
	}

	private void OnSettingValueChanged(IsEditedModel isEditedModel, IValueModel2 valueModel2)
	{
		if (isEditedModel == null || valueModel2 == null)
		{
			return;
		}
		bool num = Matches(valueModel2, isEditedModel.CurrentValue2);
		bool isEdited = isEditedModel.IsEdited;
		string text = FormatText(isEditedModel);
		if (num)
		{
			TweakQueueManager.GetInstance().ContainsItemType(typeof(CustomNameModel), text);
			if (isEdited)
			{
				EditCount = Math.Max(0, EditCount - 1);
			}
			isEditedModel.IsEdited = false;
			isEditedModel.CurrentValue = valueModel2;
			isEditedModel.SettingItem.SetTextString(valueModel2.Compute()?.ToString());
			return;
		}
		if (!isEdited)
		{
			EditCount++;
		}
		TweakQueueManager.GetInstance().ComputeString(text, () => new CustomNameModel(), isEditedModel.SettingItem.GetText2(), flag3: false, flag4: true);
		ResetType = (ResetType)2;
		isEditedModel.IsEdited = true;
		isEditedModel.CurrentValue = valueModel2;
		isEditedModel.SettingItem.SetTextString(valueModel2.Compute()?.ToString());
	}

	private void OnSettingNumericCommit(IsEditedModel isEditedModel)
	{
		if (isEditedModel.AllowedNumericValues.Count == 0)
		{
			isEditedModel.RunAction2();
			return;
		}
		if (!uint.TryParse(isEditedModel.NumericInputText, out var result))
		{
			isEditedModel.RunAction2();
			return;
		}
		if (isEditedModel.NumericMin.HasValue && result < isEditedModel.NumericMin.Value)
		{
			result = isEditedModel.NumericMin.Value;
		}
		if (isEditedModel.NumericMax.HasValue && result > isEditedModel.NumericMax.Value)
		{
			result = isEditedModel.NumericMax.Value;
		}
		uint count = CalculateValue(isEditedModel.AllowedNumericValues, result);
		IValueModel2 valueModel252 = isEditedModel.Values.FirstOrDefault((IValueModel2 valueModel251) => valueModel251.Compute() is uint num && num == count);
		if (valueModel252 == null)
		{
			isEditedModel.RunAction2();
			return;
		}
		OnSettingValueChanged(isEditedModel, valueModel252);
		isEditedModel.NumericInputText = count.ToString();
	}

	private static uint CalculateValue(IReadOnlyList<uint> items, uint count)
	{
		if (items != null && items.Count != 0)
		{
			uint num = items[0];
			long num2 = Math.Abs((long)count - (long)num);
			for (int i = 1; i < items.Count; i++)
			{
				uint num3 = items[i];
				long num4 = Math.Abs((long)count - (long)num3);
				if (num4 < num2 || (num4 == num2 && num3 < num))
				{
					num2 = num4;
					num = num3;
				}
			}
			return num;
		}
		return count;
	}

	private static bool Matches(IValueModel2 valueModel2, IValueModel2 valueModel22)
	{
		if (valueModel2 == valueModel22)
		{
			return true;
		}
		if (valueModel2 != null && valueModel22 != null)
		{
			object obj = valueModel2.Compute();
			object obj2 = valueModel22.Compute();
			if (obj is byte[] bytes && obj2 is byte[] bytes2)
			{
				return ByteHelper.IsValidByte(bytes, bytes2);
			}
			return object.Equals(obj, obj2);
		}
		return false;
	}

	private static string FormatText(IsEditedModel isEditedModel)
	{
		if (!string.IsNullOrWhiteSpace(isEditedModel?.SettingMeta?.GetText3()))
		{
			return isEditedModel.SettingMeta.GetText3();
		}
		object obj;
		if (isEditedModel != null)
		{
			SettingTextLocModel settingItem = isEditedModel.SettingItem;
			if (settingItem != null)
			{
				obj = settingItem.GetText();
				if (obj != null)
				{
					goto IL_004d;
				}
			}
		}
		obj = "unknown_nvidia_setting";
		goto IL_004d;
		IL_004d:
		return (string)obj;
	}

	public void RunAction4()
	{
		UpdateAsync5().ApplyTask(flag: false);
	}

	internal async Task UpdateAsync5()
	{
		if (await ValidateAsync())
		{
			await Task.Run((Func<Task>)UpdateAsync6);
		}
	}

	private string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public void SetEditCount(string value)
	{
		EditCount = 1;
		SetText(value);
		TweakQueueManager.GetInstance().ComputeString("import", () => new CustomNameModel(), this, flag3: false, flag4: true);
		ResetProfileClick(LocalizationService.GetString("ProfileWillBeImported"), VisualUtils.redColor);
	}

	private static bool TryGetValue(IsEditedModel isEditedModel, string text, out IValueModel2 valueModel2)
	{
		valueModel2 = null;
		if (isEditedModel != null && !string.IsNullOrWhiteSpace(text))
		{
			NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE = isEditedModel.SettingMeta?.GetNullable();
			NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE2 = nVDRS_SETTING_TYPE;
			if ((nVDRS_SETTING_TYPE2.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nVDRS_SETTING_TYPE2.HasValue)
			{
				BoosterX.Core.ValueModel2<uint> valueModel244 = isEditedModel.SettingMeta.GetList2()?.FirstOrDefault((BoosterX.Core.ValueModel2<uint> valueModel28) => string.Equals(valueModel28.GetText(), text, StringComparison.Ordinal));
				if (valueModel244 != null)
				{
					valueModel2 = valueModel244;
					return true;
				}
				uint count = UInt32Handler4.ParseDwordByInputSafe(text);
				valueModel2 = isEditedModel.Values.FirstOrDefault((IValueModel2 valueModel22) => valueModel22.Compute() is uint num && num == count);
				return valueModel2 != null;
			}
			if (nVDRS_SETTING_TYPE.GetValueOrDefault() != NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE && nVDRS_SETTING_TYPE.GetValueOrDefault() != NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
			{
				if (nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE)
				{
					BoosterX.Core.ValueModel2<byte[]> valueModel245 = isEditedModel.SettingMeta.GetList4()?.FirstOrDefault((BoosterX.Core.ValueModel2<byte[]> valueModel211) => string.Equals(valueModel211.GetText(), text, StringComparison.Ordinal));
					if (valueModel245 != null)
					{
						valueModel2 = valueModel245;
						return true;
					}
					byte[] buffer = UInt32Handler4.ResolveByteString(text);
					if (buffer == null)
					{
						return false;
					}
					valueModel2 = isEditedModel.Values.FirstOrDefault((IValueModel2 valueModel243) => valueModel243.Compute() is byte[] bytes && ByteHelper.IsValidByte(bytes, buffer));
					return valueModel2 != null;
				}
				valueModel2 = isEditedModel.Values.FirstOrDefault((IValueModel2 valueModel212) => string.Equals(valueModel212.ToString(), text, StringComparison.Ordinal));
				return valueModel2 != null;
			}
			BoosterX.Core.ValueModel2<string> valueModel246 = isEditedModel.SettingMeta.GetList()?.FirstOrDefault((BoosterX.Core.ValueModel2<string> valueModel29) => string.Equals(valueModel29.GetText(), text, StringComparison.Ordinal));
			if (valueModel246 != null)
			{
				valueModel2 = valueModel246;
				return true;
			}
			valueModel2 = isEditedModel.Values.FirstOrDefault((IValueModel2 valueModel210) => string.Equals(valueModel210.Compute()?.ToString(), text, StringComparison.Ordinal));
			return valueModel2 != null;
		}
		return false;
	}

	private static Task<bool> ValidateAsync()
	{
		if (!BackEndService.IsEnabled18)
		{
			return Task.Run((Func<bool>)WmiQueryService.QueryWmi);
		}
		return Task.FromResult(BackEndService.IsEnabled19);
	}

	public async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (!(await ValidateAsync()))
		{
			return;
		}
		ProfilesRecord profilesRecord = await VersionModelExtensions.ResolveProfilesRecordAsyncCancellationToken(cancellationToken, flag: true);
		NVIDIAPageVMService nVIDIAPageVMService = this;
		BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel currentProfile = (BaseProfile = profilesRecord.GetVersionModel());
		nVIDIAPageVMService.CurrentProfile = currentProfile;
		if (!IsHardMode)
		{
			Profiles = new ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel>(profilesRecord.Profiles);
		}
		else
		{
			Profiles = new ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel>(profilesRecord.Profiles.Where((BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel32) => !versionModel32.ProfileName.StartsWith("0x", StringComparison.OrdinalIgnoreCase)));
		}
		await UpdateUiAsync(_baseProfile, (NVIDIAPageVMOption)0, default(CancellationToken));
		OnPropertyChanged("LoadProfilesAsync");
	}

	public async Task UpdateUiAsync(BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, NVIDIAPageVMOption nVIDIAPageVMOption, CancellationToken cancellationToken)
	{
		if (!(await ValidateAsync()))
		{
			return;
		}
		(List<SettingItemRecord>, Dictionary<string, string>) valueTuple = await versionModel.ResolveValueTupleAsync3(nVIDIAPageVMOption, flag2: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<SettingItemRecord> source = valueTuple.Item1.Where((SettingItemRecord settingItemRec33) => settingItemRec33.GetDescriptionModel().Values.Count() > 1);
		if (!IsHardMode)
		{
			source = source.Where(delegate(SettingItemRecord settingItemRec34)
			{
				bool flag;
				if (!(flag = CoreItem41.List.Contains(settingItemRec34.SettingItem.GetText())) && !string.IsNullOrWhiteSpace(settingItemRec34.SettingItem.GetText5()))
				{
					flag = settingItemRec34.SettingItem.GetText5().Split(new char[3] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries).Select((string value35) => value35.Trim())
						.Any(CoreItem41.List.Contains);
				}
				return flag && settingItemRec34.GetDescriptionModel().Values.Count((IValueModel2 valueModel236) => !valueModel236.GetText().StartsWith("0x")) > 0;
			});
		}
		List<IsEditedModel> list = source.Select((SettingItemRecord settingItemRec40) => new IsEditedModel(settingItemRec40, IsHardMode)).ToList();
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			SettingModels = new ObservableCollection<IsEditedModel>(list);
			SetSettingItemsCollectionView();
			Applications = valueTuple.Item2;
		});
	}

	public async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		if (await ValidateAsync())
		{
			await VersionModelExtensions.ApplyCancellationTokenAsync(cancellationToken);
			IsScannedForPredefined = true;
		}
	}

	private void ResetProfileClick(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush).ApplyTask(flag: false);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		while (StatusOpacity != 0.0)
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
		while (StatusOpacity != 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	private async void ExecuteRefresh(object value)
	{
		await RefreshAsync();
	}

	private async void ExecuteOnProfileChanged(object value)
	{
		bool flag;
		if (!(flag = value == null))
		{
			flag = !(await ValidateAsync());
		}
		if (flag)
		{
			return;
		}
		IsProfileImport = false;
		IsProfileExport = false;
		BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel2 = (CurrentProfile = (BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel)value);
		if (!VersionModelExtensions.GetBoolean())
		{
			RunAction2();
			try
			{
				await ApplyCancellationTokenAsyncCancellationToken(default(CancellationToken));
			}
			finally
			{
				RunAction3();
			}
		}
		await UpdateUiAsync(versionModel2, (NVIDIAPageVMOption)1, default(CancellationToken));
	}

	private void ExecuteOnSettingValueChanged(object value)
	{
		if (value != null)
		{
			IsProfileImport = false;
			IsProfileExport = false;
			ComboBox comboBox = (ComboBox)value;
			if (comboBox.Items.Count >= 1)
			{
				IsEditedModel isEditedModel = (IsEditedModel)comboBox.DataContext;
				IValueModel2 valueModel = (IValueModel2)comboBox.SelectedItem;
				OnSettingValueChanged(isEditedModel, valueModel);
			}
		}
	}

	private void ExecuteOnSettingNumericCommit(object value)
	{
		if (value is TextBox textBox && textBox.DataContext is IsEditedModel isEditedModel && isEditedModel.IsNumericInputSetting)
		{
			IsProfileImport = false;
			IsProfileExport = false;
			OnSettingNumericCommit(isEditedModel);
		}
	}

	private void ExecuteOnSettingNumericEnter(object value)
	{
		if (Keyboard.IsKeyDown(Key.Return) && value is TextBox textBox && textBox.DataContext is IsEditedModel isEditedModel && isEditedModel.IsNumericInputSetting)
		{
			IsProfileImport = false;
			IsProfileExport = false;
			OnSettingNumericCommit(isEditedModel);
			Keyboard.ClearFocus();
		}
	}

	private async Task UpdateAsync6()
	{
		if (GetText() != null)
		{
			VersionModelExtensions.RunAction3(GetText());
			return;
		}
		IEnumerable<SettingTextLocModel> items = SettingModels.Where((IsEditedModel isEditedModel24) => isEditedModel24.IsEdited).Select((IsEditedModel isEditedModel25) => isEditedModel25.SettingItem);
		await CurrentProfile.ApplyVersionModelAsync(items, default(CancellationToken));
		if (ResetType == (ResetType)0)
		{
			await CurrentProfile.IsValidVersionModelAsync();
		}
		if (ResetType == (ResetType)1)
		{
			await VersionModelExtensions.ValidateAsync();
		}
		await UpdateUiAsync(CurrentProfile, (NVIDIAPageVMOption)0, default(CancellationToken));
	}

	private void ExecuteExportClick(object value)
	{
		if (CurrentProfile != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "NVIDIA Profiles (*.nvx) | *.nvx",
				CheckPathExists = true
			};
			if (saveFileDialog.ShowDialog().Value)
			{
				IsProfileExport = true;
				CurrentProfile.ApplyVersionModel2(saveFileDialog.FileName, flag2: true);
			}
		}
	}

	private void ExecuteImportClick(object value)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "NVIDIA Profiles (*.nvx; *.nip) | *.nvx; *.nip",
			CheckFileExists = true,
			CheckPathExists = true
		};
		if (openFileDialog.ShowDialog().Value)
		{
			EditCount = 1;
			IsProfileImport = true;
			IsProfileExport = false;
			SetText(openFileDialog.FileName);
			TweakQueueManager.GetInstance().ComputeString("import", () => new CustomNameModel(), this, flag3: false, flag4: true);
			ResetProfileClick(LocalizationService.GetString("ProfileWillBeImported"), VisualUtils.redColor);
		}
	}

	private async void ExecuteOptimalClick(object value)
	{
		int num = 0;
		while (IsEnabled2)
		{
			await Task.Delay(20);
			if (num > 500)
			{
				break;
			}
			num++;
		}
		if (CurrentProfile == null)
		{
			return;
		}
		IReadOnlyList<SettingsModel3.SettingIdItem> settings = SettingsModel3.Settings;
		if (settings.Count == 0)
		{
			ResetProfileClick(LocalizationService.GetString("AllSettingsAreAlreadyOptimal"), VisualUtils.mainColor);
			await Task.Delay(1500);
			ResetProfileClick(LocalizationService.GetString(CurrentProfile.ProfileName), VisualUtils.mainColor);
			return;
		}
		Dictionary<uint, SettingsModel3.SettingIdItem> dictionary = settings.GroupBy((SettingsModel3.SettingIdItem settingIdItem28) => settingIdItem28.SettingId).ToDictionary((IGrouping<uint, SettingsModel3.SettingIdItem> grouping29) => grouping29.Key, (IGrouping<uint, SettingsModel3.SettingIdItem> grouping30) => grouping30.First());
		bool flag = false;
		bool flag2 = false;
		foreach (IsEditedModel settingModel in SettingModels)
		{
			if (dictionary.TryGetValue(settingModel.SettingItem.GetUInt32(), out var value2))
			{
				if (!TryGetValue(settingModel, value2.ValueText, out var valueModel))
				{
					flag = true;
				}
				else if (!Matches(settingModel.CurrentValue, valueModel))
				{
					flag2 = true;
					OnSettingValueChanged(settingModel, valueModel);
				}
			}
		}
		if (!flag2)
		{
			ResetProfileClick(LocalizationService.GetString("AllSettingsAreAlreadyOptimal"), VisualUtils.mainColor);
			await Task.Delay(1500);
			ResetProfileClick(LocalizationService.GetString(CurrentProfile.ProfileName), VisualUtils.mainColor);
		}
		else
		{
			ResetProfileClick(flag ? LocalizationService.GetString("OldDriverSkippedSome") : LocalizationService.GetString("willbeoptimal"), VisualUtils.mainColor);
		}
	}

	private void ExecuteResetProfileClick(object value)
	{
		if (Keyboard.IsKeyDown(Key.LeftShift))
		{
			foreach (IsEditedModel settingModel in SettingModels)
			{
				if (settingModel.CurrentValue != settingModel.SettingMeta.DefaultValue)
				{
					settingModel.IsEdited = true;
					settingModel.CurrentValue = settingModel.SettingMeta.DefaultValue;
				}
			}
			ResetType = (ResetType)0;
			ResetProfileClick(LocalizationService.GetString("CurrentProfileWillBeDefault"), VisualUtils.redColor);
		}
		else
		{
			ResetType = (ResetType)1;
			ResetProfileClick(LocalizationService.GetString("AllProfilesWillBeDefault"), VisualUtils.redColor);
		}
		EditCount = 1;
		IsProfileImport = false;
		IsProfileExport = false;
		TweakQueueManager.GetInstance().ComputeString("reset", () => new CustomNameModel(), this, flag3: false, flag4: true);
	}

	private bool CanExecuteResetProfileClick(object value)
	{
		return CurrentProfile != null;
	}
}
