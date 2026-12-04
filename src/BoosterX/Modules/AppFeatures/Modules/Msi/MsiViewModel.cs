using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Msi;

public sealed class MsiViewModel : ObservableViewModelBase, IDisposable
{
	private readonly IYyyyMMddHHmmss _yyyyMMddHHmmss;

	private readonly Func<string, string> _factory;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Dispatcher _dispatcher;

	private bool _isBusy;

	private bool _isPreviewVisible;

	private bool _isAdvancedViewExpanded;

	private string _statusMessage;

	private string _previewSummary;

	private string _lastBackupPath;

	private BoosterX.UI.DeviceIdModel _selectedDevice;

	public ObservableCollection<BoosterX.UI.DeviceIdModel> Devices { get; }

	public ObservableCollection<RequiresRebootModel2> PreviewChanges { get; }

	public RelayCommand LoadCommand { get; }

	public RelayCommand RefreshCommand { get; }

	public RelayCommand PreviewCommand { get; }

	public RelayCommand ApplyCommand { get; }

	public RelayCommand RevertCommand { get; }

	public RelayCommand ToggleAdvancedViewCommand { get; }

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
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool IsPreviewVisible
	{
		get
		{
			return _isPreviewVisible;
		}
		private set
		{
			SetProperty(ref _isPreviewVisible, value, "IsPreviewVisible", null, Array.Empty<string>());
		}
	}

	public bool IsAdvancedViewExpanded
	{
		get
		{
			return _isAdvancedViewExpanded;
		}
		set
		{
			SetProperty(ref _isAdvancedViewExpanded, value, "IsAdvancedViewExpanded", null, Array.Empty<string>());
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

	public string PreviewSummary
	{
		get
		{
			return _previewSummary;
		}
		private set
		{
			SetProperty(ref _previewSummary, value, "PreviewSummary", null, Array.Empty<string>());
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

	public BoosterX.UI.DeviceIdModel SelectedDevice
	{
		get
		{
			return _selectedDevice;
		}
		set
		{
			SetProperty(ref _selectedDevice, value, "SelectedDevice", null, Array.Empty<string>());
		}
	}

	public bool HasPendingChanges => Devices.Any((BoosterX.UI.DeviceIdModel deviceIdModel30) => deviceIdModel30.IsModified);

	public MsiViewModel(IYyyyMMddHHmmss yyyyMMddHHmmss, Func<string, string> selector = null)
	{
		_yyyyMMddHHmmss = yyyyMMddHHmmss ?? throw new ArgumentNullException("service");
		_factory = selector ?? new Func<string, string>(LocalizationService.GetString);
		Application current = Application.Current;
		Dispatcher dispatcher;
		if (current != null)
		{
			dispatcher = current.Dispatcher;
			if (dispatcher != null)
			{
				goto IL_0069;
			}
		}
		dispatcher = Dispatcher.CurrentDispatcher;
		goto IL_0069;
		IL_0069:
		_dispatcher = dispatcher;
		_dispatcher.VerifyAccess();
		Devices = new ObservableCollection<BoosterX.UI.DeviceIdModel>();
		PreviewChanges = new ObservableCollection<RequiresRebootModel2>();
		LoadCommand = new RelayCommand(ExecuteLoad, CanExecuteLoad);
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
		PreviewCommand = new RelayCommand(ExecutePreview, CanExecutePreview);
		ApplyCommand = new RelayCommand(ExecuteApply, CanExecuteApply);
		RevertCommand = new RelayCommand(ExecuteRevert, CanExecuteRevert);
		ToggleAdvancedViewCommand = new RelayCommand(ExecuteToggleAdvancedView);
	}

	public async Task LoadAsync()
	{
		if (IsBusy)
		{
			return;
		}
		await UpdateUiAsync(SetIsBusy);
		try
		{
			List<BoosterX.Core.DeviceIdModel> list = (await _yyyyMMddHHmmss.ResolveReadOnlyListAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false)).Where((BoosterX.Core.DeviceIdModel deviceIdModel31) => deviceIdModel31 != null).OrderBy(ResolveValueTuple).ToList();
			await UpdateUiAsync(delegate
			{
				foreach (BoosterX.UI.DeviceIdModel device in Devices)
				{
					device.PropertyChanged -= OnPropertyChanged;
				}
				Devices.Clear();
				SelectedDevice = null;
				foreach (BoosterX.Core.DeviceIdModel item in list)
				{
					BoosterX.UI.DeviceIdModel deviceIdModel32 = new BoosterX.UI.DeviceIdModel(_factory);
					deviceIdModel32.ResetState(item);
					deviceIdModel32.PropertyChanged += OnPropertyChanged;
					Devices.Add(deviceIdModel32);
				}
				StatusMessage = string.Format(_factory("MSI_StatusLoaded"), Devices.Count);
				RunActionString(new string[1] { "HasPendingChanges" });
				CommandManager.InvalidateRequerySuggested();
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync(delegate
			{
				StatusMessage = string.Format(_factory("MSI_StatusLoadError"), exception.Message);
			});
		}
		finally
		{
			await UpdateUiAsync(SetIsBusy2);
		}
	}

	public void Dispose()
	{
		_cts.Cancel();
		foreach (BoosterX.UI.DeviceIdModel device in Devices)
		{
			device.PropertyChanged -= OnPropertyChanged;
		}
		_cts.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private async Task PreviewAsync()
	{
		if (!HasPendingChanges)
		{
			StatusMessage = _factory("MSI_NoChanges");
			return;
		}
		try
		{
			IEnumerable<DesiredModeModel> items = CreateDesiredModeModel(Devices.Where((BoosterX.UI.DeviceIdModel deviceIdModel32) => deviceIdModel32.IsModified));
			RequiresRebootModel requiresRebootModel = await _yyyyMMddHHmmss.ResolveRequiresRebootModelAsync(items, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await UpdateUiAsync(delegate
			{
				PreviewChanges.Clear();
				foreach (RequiresRebootModel2 readOnly in requiresRebootModel.GetReadOnlyList())
				{
					PreviewChanges.Add(readOnly);
				}
				PreviewSummary = ((requiresRebootModel.GetReadOnlyList().Count > 0) ? string.Format(_factory("MSI_PreviewSummary"), requiresRebootModel.GetReadOnlyList().Count) : string.Empty);
				IsPreviewVisible = PreviewChanges.Count > 0;
				StatusMessage = (requiresRebootModel.RequiresReboot ? _factory("MSI_PreviewNeedsReboot") : _factory("MSI_PreviewReady"));
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync(delegate
			{
				StatusMessage = string.Format(_factory("MSI_PreviewError"), exception.Message);
			});
		}
	}

	private async Task ApplyAsync(BoosterX.UI.DeviceIdModel deviceIdModel)
	{
		if (!AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
		{
			return;
		}
		BoosterX.UI.DeviceIdModel[] array = ((deviceIdModel == null) ? Devices.Where((BoosterX.UI.DeviceIdModel deviceIdModel33) => deviceIdModel33.IsModified).ToArray() : new BoosterX.UI.DeviceIdModel[1] { deviceIdModel });
		if (array.Length == 0)
		{
			StatusMessage = _factory("MSI_NoChanges");
			return;
		}
		try
		{
			await UpdateUiAsync(SetIsBusy3);
			IEnumerable<DesiredModeModel> items = CreateDesiredModeModel(array);
			RequiresRebootModel3 requiresRebootModel3 = await _yyyyMMddHHmmss.ResolveRequiresRebootModel3Async(items, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await UpdateUiAsync(delegate
			{
				StatusMessage = FormatTextRequiresRebootModel3(requiresRebootModel3);
				LastBackupPath = requiresRebootModel3.GetText();
				if (requiresRebootModel3.GetFlag())
				{
					foreach (BoosterX.Core.DeviceIdModel deviceIdModel50 in requiresRebootModel3.GetReadOnlyList2())
					{
						Devices.FirstOrDefault((BoosterX.UI.DeviceIdModel deviceIdModel49) => string.Equals(deviceIdModel49.DeviceInstancePath, deviceIdModel50.DeviceInstancePath, StringComparison.OrdinalIgnoreCase))?.ResetState(deviceIdModel50);
					}
					PreviewChanges.Clear();
					IsPreviewVisible = false;
					RunActionString(new string[1] { "HasPendingChanges" });
					CommandManager.InvalidateRequerySuggested();
				}
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync(delegate
			{
				StatusMessage = string.Format(_factory("MSI_ApplyError"), exception.Message);
			});
		}
		finally
		{
			await UpdateUiAsync(SetIsBusy4);
		}
	}

	private async Task RevertAsync()
	{
		try
		{
			await UpdateUiAsync(SetIsBusy5);
			RequiresRebootModel3 requiresRebootModel3 = await _yyyyMMddHHmmss.ResolveRequiresRebootModel3Async2(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await UpdateUiAsync(delegate
			{
				StatusMessage = FormatText2(requiresRebootModel3);
				if (requiresRebootModel3.GetFlag())
				{
					foreach (BoosterX.Core.DeviceIdModel deviceIdModel13 in requiresRebootModel3.GetReadOnlyList2())
					{
						BoosterX.UI.DeviceIdModel deviceIdModel14 = Devices.FirstOrDefault((BoosterX.UI.DeviceIdModel deviceIdModel12) => string.Equals(deviceIdModel12.DeviceInstancePath, deviceIdModel13.DeviceInstancePath, StringComparison.OrdinalIgnoreCase));
						if (deviceIdModel14 == null)
						{
							deviceIdModel14 = new BoosterX.UI.DeviceIdModel(_factory);
							deviceIdModel14.ResetState(deviceIdModel13);
							deviceIdModel14.PropertyChanged += OnPropertyChanged;
							Devices.Add(deviceIdModel14);
						}
						else
						{
							deviceIdModel14.ResetState(deviceIdModel13);
						}
					}
					PreviewChanges.Clear();
					IsPreviewVisible = false;
					RunActionString(new string[1] { "HasPendingChanges" });
					StatusMessage = _factory("MSI_RollbackCompleted");
				}
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync(delegate
			{
				StatusMessage = string.Format(_factory("MSI_RollbackError"), exception.Message);
			});
		}
		finally
		{
			await UpdateUiAsync(SetIsBusy6);
		}
	}

	private IEnumerable<DesiredModeModel> CreateDesiredModeModel(IEnumerable<BoosterX.UI.DeviceIdModel> items)
	{
		foreach (BoosterX.UI.DeviceIdModel item in items)
		{
			DesiredModeModel desiredModeModel = new DesiredModeModel();
			desiredModeModel.SetDeviceIdModel(new BoosterX.Core.DeviceIdModel
			{
				DeviceId = item.DeviceId,
				DeviceInstancePath = item.DeviceInstancePath,
				Name = item.Name,
				Vendor = item.Vendor,
				DeviceClass = item.DeviceClass,
				IconKey = item.IconKey,
				CurrentMode = item.CurrentMode,
				CurrentAffinityMask = item.CurrentAffinityMask,
				CurrentPriority = item.CurrentPriority,
				SupportsMsi = item.SupportsMsi,
				SupportsMsiX = item.SupportsMsiX,
				SupportsLegacy = item.SupportsLegacy,
				RequiresReboot = item.RequiresReboot,
				RegistryPaths = item.RegistryPaths.ToList(),
				RegistryValues = new Dictionary<string, string>(item.RegistryValues),
				LogicalProcessorCount = item.Cores.Count
			});
			desiredModeModel.DesiredMode = item.DesiredMode;
			desiredModeModel.SetText(item.DesiredAffinityMask);
			desiredModeModel.DesiredPriority = item.DesiredPriority;
			desiredModeModel.SetReadOnlyDictionary(new Dictionary<string, string>(item.RegistryValues));
			desiredModeModel.SetFlag(item.IsModified);
			yield return desiredModeModel;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsModified")
		{
			RunActionString(new string[1] { "HasPendingChanges" });
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private Task UpdateUiAsync(Action callback)
	{
		return _dispatcher.InvokeAsync(callback, DispatcherPriority.Send).Task;
	}

	private (int, string) ResolveValueTuple(BoosterX.Core.DeviceIdModel deviceIdModel)
	{
		if (deviceIdModel == null)
		{
			return (int.MaxValue, string.Empty);
		}
		string value = FormatText(deviceIdModel.IconKey);
		string text = (deviceIdModel.DeviceClass ?? string.Empty).ToLowerInvariant();
		string text2 = (deviceIdModel.DeviceInstancePath ?? string.Empty).ToUpperInvariant();
		string text3 = deviceIdModel.Name ?? string.Empty;
		if (ValidateString(value, text, text2))
		{
			return (0, text3);
		}
		if (Validate2(value, text, text2, text3))
		{
			return (1, text3);
		}
		if (Validate3(value, text, text2))
		{
			return (2, text3);
		}
		if (Validate4(value, text))
		{
			return (3, text3);
		}
		return (4, text3);
	}

	private static bool ValidateString(string value, string text, string text2)
	{
		if (!(value == "4D36E968-E325-11CE-BFC1-08002BE10318") && !Validate5(text, "display") && !Validate5(text2, "PCI\\VEN_10DE") && !Validate5(text2, "PCI\\VEN_1002") && !Validate5(text2, "PCI\\VEN_8086&DEV_56"))
		{
			return Validate5(text2, "VEN_8086&DEV_46");
		}
		return true;
	}

	private static bool Validate2(string value, string text, string text2, string text3)
	{
		if (value == "36FC9E60-C465-11CF-8056-444553540000")
		{
			return true;
		}
		string text4;
		if (text3 != null)
		{
			text4 = text3.ToLowerInvariant();
			if (text4 != null)
			{
				goto IL_0024;
			}
		}
		text4 = string.Empty;
		goto IL_0024;
		IL_0024:
		string value2 = text4;
		if ((!Validate5(text, "usb") || (!Validate5(text, "controller") && !Validate5(text, "host"))) && !Validate5(value2, "host controller") && !Validate5(text2, "XHCI") && !Validate5(text2, "EHCI") && !Validate5(text2, "OHCI"))
		{
			return Validate5(text2, "UHCI");
		}
		return true;
	}

	private static bool Validate3(string value, string text, string text2)
	{
		if (!(value == "4D36E972-E325-11CE-BFC1-08002BE10318") && !Validate5(text, "network") && !Validate5(text, "ethernet") && !Validate5(text, "wifi") && !Validate5(text, "wlan") && !Validate5(text, "lan") && (!Validate5(text2, "PCI\\VEN_8086") || !Validate5(text, "net")) && !Validate5(text2, "PCI\\VEN_14E4") && !Validate5(text2, "PCI\\VEN_168C"))
		{
			return Validate5(text2, "PCI\\VEN_10EC");
		}
		return true;
	}

	private static bool Validate4(string value, string text)
	{
		if (!(value == "4D36E96C-E325-11CE-BFC1-08002BE10318") && !Validate5(text, "audio"))
		{
			return Validate5(text, "sound");
		}
		return true;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return value.Trim().Trim('{', '}').ToUpperInvariant();
	}

	private static bool Validate5(string value, string text)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private string FormatTextRequiresRebootModel3(RequiresRebootModel3 requiresRebootModel3)
	{
		if (requiresRebootModel3 == null)
		{
			return string.Empty;
		}
		if (requiresRebootModel3.GetFlag())
		{
			if (requiresRebootModel3.RequiresReboot)
			{
				return _factory("MSI_RebootRequired");
			}
			if (!string.IsNullOrWhiteSpace(requiresRebootModel3.Message))
			{
				return _factory(requiresRebootModel3.Message);
			}
			return _factory("MSI_ApplySuccess");
		}
		if (!string.IsNullOrWhiteSpace(requiresRebootModel3.GetText2()))
		{
			return string.Format(_factory("MSI_StatusApplyFailedWithReason"), requiresRebootModel3.GetText2());
		}
		if (!string.IsNullOrWhiteSpace(requiresRebootModel3.Message))
		{
			return _factory(requiresRebootModel3.Message);
		}
		return _factory("MSI_StatusApplyFailed");
	}

	private string FormatText2(RequiresRebootModel3 requiresRebootModel3)
	{
		if (requiresRebootModel3 == null)
		{
			return string.Empty;
		}
		if (requiresRebootModel3.GetFlag())
		{
			if (!string.IsNullOrWhiteSpace(requiresRebootModel3.Message))
			{
				return _factory(requiresRebootModel3.Message);
			}
			return _factory("MSI_RollbackCompleted");
		}
		if (!string.IsNullOrWhiteSpace(requiresRebootModel3.GetText2()))
		{
			return string.Format(_factory("MSI_StatusRollbackFailedWithReason"), requiresRebootModel3.GetText2());
		}
		if (!string.IsNullOrWhiteSpace(requiresRebootModel3.Message))
		{
			return _factory(requiresRebootModel3.Message);
		}
		return _factory("MSI_StatusRollbackFailed");
	}

	private async void ExecuteLoad(object value)
	{
		await LoadAsync();
	}

	private bool CanExecuteLoad(object value)
	{
		return !IsBusy;
	}

	private async void ExecuteRefresh(object value)
	{
		await LoadAsync();
	}

	private bool CanExecuteRefresh(object value)
	{
		return !IsBusy;
	}

	private async void ExecutePreview(object value)
	{
		await PreviewAsync();
	}

	private bool CanExecutePreview(object value)
	{
		if (HasPendingChanges)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteApply(object value)
	{
		await ApplyAsync(value as BoosterX.UI.DeviceIdModel);
	}

	private bool CanExecuteApply(object value)
	{
		if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
		{
			if (!HasPendingChanges)
			{
				BoosterX.UI.DeviceIdModel selectedDevice = SelectedDevice;
				if (selectedDevice == null || !selectedDevice.IsModified)
				{
					goto IL_003a;
				}
			}
			return !IsBusy;
		}
		goto IL_003a;
		IL_003a:
		return false;
	}

	private async void ExecuteRevert(object value)
	{
		await RevertAsync();
	}

	private bool CanExecuteRevert(object value)
	{
		return !IsBusy;
	}

	private void ExecuteToggleAdvancedView(object value)
	{
		IsAdvancedViewExpanded = !IsAdvancedViewExpanded;
	}

	private void SetIsBusy()
	{
		IsBusy = true;
	}

	private void SetIsBusy2()
	{
		IsBusy = false;
	}

	private void SetIsBusy3()
	{
		IsBusy = true;
	}

	private void SetIsBusy4()
	{
		IsBusy = false;
	}

	private void SetIsBusy5()
	{
		IsBusy = true;
	}

	private void SetIsBusy6()
	{
		IsBusy = false;
	}
}
