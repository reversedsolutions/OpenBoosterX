using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Common.Utils.Windows.Shell;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

public sealed partial class AmdPboTunerPage : Page
{
	private readonly AmdCurrentStateService _amdCurrentStateService;

	private readonly AmdCpuTopologySnapshot _product;

	private CancellationTokenSource _cts;

	private Task _task;

	private Task _task2;

	private bool _isEnabled;

	private bool _isEnabled2;

	private CancellationTokenSource _cts2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private int _count;

	private Task _task3;

	private CancellationTokenSource _cancellationTokenSource;

	private bool _isEnabled5;

	private bool _isEnabled6;

	private bool _isEnabled7;

	private readonly DispatcherTimer _timer = new DispatcherTimer
	{
		Interval = TimeSpan.FromSeconds(1.0)
	};

	private Window _window;

	private bool _isEnabled8;

	private bool _isEnabled9;




















	private bool _isEnabled10;

	public object Product => _product;

	public AmdPboTunerPage()
		: this(new AmdCpuTopologySnapshot(), new AmdCurrentStateService())
	{
		_product.RunActionString(RegistryStorageService.ReadString("AmdAutoCoPreferences", "BoosterX"), delegate(string value65)
		{
			RegistryStorageService.WriteString("AmdAutoCoPreferences", value65, "BoosterX");
		});
	}

	internal AmdPboTunerPage(AmdCpuTopologySnapshot amdCpuTopologySnapshot, AmdCurrentStateService amdCurrentStateService)
	{
		_product = amdCpuTopologySnapshot ?? throw new ArgumentNullException("product");
		_amdCurrentStateService = amdCurrentStateService ?? throw new ArgumentNullException("viewModel");
		InitializeComponent();
		base.DataContext = _amdCurrentStateService;
		_amdCurrentStateService.RunActionBoolean(enabled: true);
		_product.SetFuncBoolean(Validate2);
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
		_timer.Tick += OnTick;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (_cts != null)
		{
			return;
		}
		_cts = new CancellationTokenSource();
		_product.ApplyCancellationToken(ResolveCanRunSmokeModelAsyncCancellationToken, _amdCurrentStateService.CreateDateTimeManager4Async, _cts.Token, ApplyCancellationTokenAsync, ValidateAsync, _amdCurrentStateService.RunAction8);
		AmdOperationHelper.Subscribe(UpdateUi2);
		_amdCurrentStateService.Subscribe(UpdateUi2);
		_amdCurrentStateService.PropertyChanged += OnPropertyChanged;
		_product.PropertyChanged += OnPropertyChanged2;
		_amdCurrentStateService.Monitor.PropertyChanged += OnPropertyChanged3;
		try
		{
			await (_task = UpdateAsync(enabled: true));
		}
		finally
		{
			_amdCurrentStateService.RunActionBoolean(enabled: false);
		}
		_product.ResetState2();
		_timer.Start();
		_window = Window.GetWindow(this);
		if (_window != null)
		{
			_window.Closing += OnClosing;
		}
		UpdateUi2();
		if (_cts == null || _cts.IsCancellationRequested)
		{
			return;
		}
		_isEnabled5 = true;
		try
		{
			await _product.ValidateAsync(enabled: false);
		}
		finally
		{
			_isEnabled5 = false;
		}
	}

	internal static AlgorithmVersionModel ResolveAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel, IEnumerable<string> items)
	{
		string[] array = (items ?? Array.Empty<string>()).Where((string value66) => value66.StartsWith("-amd-autoco-min-co=", StringComparison.OrdinalIgnoreCase)).ToArray();
		if (array.Length == 0)
		{
			return algorithmVersionModel;
		}
		if (array.Length != 1 || !int.TryParse(array[0].Substring(19), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result < algorithmVersionModel.MinimumCo || result >= algorithmVersionModel.MaximumCo)
		{
			throw new ArgumentException("AmdAutoHardwareMinimumInvalid");
		}
		JObject jObject = JObject.Create3(algorithmVersionModel);
		jObject["MinimumCo"] = result;
		AlgorithmVersionModel algorithmVersionModel2 = jObject.Compute3<AlgorithmVersionModel>();
		algorithmVersionModel2.RunAction();
		return algorithmVersionModel2;
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		if (_isEnabled4 || _amdCurrentStateService.Monitor.IsRunning || _amdCurrentStateService.IsBusy || _amdCurrentStateService.IsApplying || _product.IsRefreshing || _product.IsCoPreparing || _product.IsAutoRunning || _task2 != null)
		{
			return;
		}
		await (_task = UpdateAsync(enabled: false));
		UpdateUi2();
		_isEnabled5 = true;
		try
		{
			await _product.ValidateAsync(enabled: false);
		}
		finally
		{
			_isEnabled5 = false;
			UpdateUi2();
		}
	}

	private async Task UpdateAsync(bool enabled)
	{
		if (!enabled)
		{
			await _amdCurrentStateService.RefreshAsync(enabled: true);
		}
		else
		{
			await _amdCurrentStateService.UpdateAsync3();
		}
		if (_cts != null && !_cts.IsCancellationRequested)
		{
			await _product.CleanupResourcesAsyncBoolean(enabled: false, !enabled, default(CancellationToken));
			if (enabled && _cts != null && !_cts.IsCancellationRequested)
			{
				_amdCurrentStateService.RunAction5();
				_product.RunAction15();
			}
		}
	}

	private void OnValueChanged(object value, RoutedPropertyChangedEventArgs<double> input1)
	{
		if (_amdCurrentStateService == null || !(value is Slider slider) || (!slider.IsMouseCaptureWithin && !slider.IsKeyboardFocusWithin) || _amdCurrentStateService.IsBusy || _amdCurrentStateService.IsApplying || _product.IsRefreshing || !(slider.Tag is string text))
		{
			return;
		}
		switch (text.Length)
		{
		case 6:
			if (text == "Scalar")
			{
				_amdCurrentStateService.Scalar = (int)Math.Round(input1.NewValue);
			}
			break;
		case 7:
			switch (text[0])
			{
			case 'T':
				if (text == "TdcAmps")
				{
					_amdCurrentStateService.TdcAmps = input1.NewValue;
				}
				break;
			case 'E':
				if (text == "EdcAmps")
				{
					_amdCurrentStateService.EdcAmps = input1.NewValue;
				}
				break;
			}
			break;
		case 8:
			if (text == "PptWatts")
			{
				_amdCurrentStateService.PptWatts = input1.NewValue;
			}
			break;
		case 11:
			if (text == "EditorValue" && _product.CanEditCurveOptimizer && _product.SelectedCoMode == 1 && slider.DataContext is IsAutoTestingModel isAutoTestingModel)
			{
				isAutoTestingModel.EditorValue = (int)Math.Round(input1.NewValue);
			}
			break;
		case 12:
			if (text == "AllCoreValue" && _product.CanEditCurveOptimizer && _product.SelectedCoMode == 0)
			{
				_product.AllCoreValue = (int)Math.Round(input1.NewValue);
			}
			break;
		case 13:
			if (text == "CustomSetting" && !_product.IsAutoRunning && slider.DataContext is KeyModel10 keyModel)
			{
				keyModel.Value = ((int)Math.Round(input1.NewValue)).ToString(CultureInfo.InvariantCulture);
			}
			break;
		case 14:
			if (text == "ThermalCelsius")
			{
				_amdCurrentStateService.ThermalCelsius = input1.NewValue;
			}
			break;
		case 16:
			if (text == "BoostOverrideMhz")
			{
				_amdCurrentStateService.BoostOverrideMhz = (int)Math.Round(input1.NewValue);
			}
			break;
		case 9:
		case 10:
		case 15:
			break;
		}
	}

	private async void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		_timer.Stop();
		await _product.CleanupResourcesAsync5();
		if (_window != null)
		{
			_window.Closing -= OnClosing;
		}
		_window = null;
		_amdCurrentStateService.CancelOperation();
		AmdOperationHelper.Unsubscribe(UpdateUi2);
		_amdCurrentStateService.Unsubscribe(UpdateUi2);
		_amdCurrentStateService.PropertyChanged -= OnPropertyChanged;
		_product.PropertyChanged -= OnPropertyChanged2;
		_amdCurrentStateService.Monitor.PropertyChanged -= OnPropertyChanged3;
		_cts?.Cancel();
		_cts2?.Cancel();
		await _amdCurrentStateService.Monitor.UpdateAsync3();
		if (_task3 != null)
		{
			await _task3;
		}
		if (_task != null)
		{
			await _task;
		}
		_task = null;
		await _product.CancelOperationAsync();
		if (_task2 != null)
		{
			try
			{
				await _task2;
			}
			catch (OperationCanceledException)
			{
				AppLogger.Info("[AmdCoSession] Page action stopped on unload");
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdCoSession] Page action failed on unload", exception);
			}
		}
		_product.RunAction5("PageUnloaded");
		await _product.UpdateAsync3();
		await _amdCurrentStateService.StabilityDiagnostics.CancelOperationAsync();
		await _amdCurrentStateService.RemoveEntryAsync();
		_cts?.Dispose();
		_cts = null;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		default:
			flag = false;
			break;
		case "ObservedPpt":
		case "ObservedTdc":
		case "ObservedEdc":
		case "CpuTemperature":
		case "EffectiveClock":
			flag = true;
			break;
		}
		if (flag)
		{
			return;
		}
		UpdateUi();
		string propertyName = e.PropertyName;
		if ((propertyName == "IsBusy" || propertyName == "IsApplying") ? true : false)
		{
			UpdateUi2();
		}
		if (flag = !_isEnabled2 && !_amdCurrentStateService.GetFlag())
		{
			bool flag2;
			switch (e.PropertyName)
			{
			default:
				flag2 = false;
				break;
			case "PptWatts":
			case "TdcAmps":
			case "EdcAmps":
			case "ThermalCelsius":
			case "Scalar":
			case "BoostOverrideMhz":
				flag2 = true;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			_product.SetAutoResultText(enabled: false);
			_product.RunAction18();
		}
	}

	private void OnPropertyChanged2(object sender, PropertyChangedEventArgs e)
	{
		UpdateUi();
		if (e.PropertyName == "IsPersisting")
		{
			PboSettingsScroll.IsEnabled = !_product.IsPersisting && !_isEnabled4 && !_amdCurrentStateService.Monitor.IsRunning;
			UpdateUi2();
		}
		bool flag;
		if (flag = !_isEnabled2)
		{
			bool flag2;
			switch (e.PropertyName)
			{
			default:
				flag2 = false;
				break;
			case "AllCoreValue":
			case "HasPendingCoEdits":
			case "SelectedCoMode":
			case "SelectedAutoMode":
			case "SelectedAutoStartStrategy":
				flag2 = true;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			_product.RunAction18();
		}
	}

	private void UpdateUi()
	{
		if (!_isEnabled7 && !_isEnabled6 && !base.Dispatcher.HasShutdownStarted)
		{
			_isEnabled7 = true;
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(RunAction3));
		}
	}

	private void RunAction()
	{
		if (!_isEnabled6)
		{
			TemporaryApplyButton.IsEnabled = _cts != null && !_cts.IsCancellationRequested && !_isEnabled4 && !_amdCurrentStateService.Monitor.IsRunning && !_product.IsPersisting && (_amdCurrentStateService.CanApplyPpt || _product.HasPendingCoEdits) && _product.IsValidReadOnlyDictionary(_product.GetReadOnlyDictionary2());
			RestoreInitialButton.IsEnabled = _cts != null && !_cts.IsCancellationRequested && !_isEnabled4 && !_amdCurrentStateService.Monitor.IsRunning && !_product.IsPersisting && _task2 == null && !_isEnabled && AmdOperationHelper.GetText() == null && (_amdCurrentStateService.Validate5() || _product.Validate6()) && _amdCurrentStateService.ContainsItem2() && _product.Validate7();
		}
	}

	private void UpdateUi2()
	{
		if (!base.Dispatcher.CheckAccess())
		{
			if (!base.Dispatcher.HasShutdownStarted)
			{
				base.Dispatcher.BeginInvoke(new Action(UpdateUi2));
			}
		}
		else if (_cts != null && !_cts.IsCancellationRequested && !_isEnabled6)
		{
			_isEnabled6 = true;
			try
			{
				_amdCurrentStateService.StabilityDiagnostics.RunActionString(_product.GetText5(), _product.GetCpuNameModel());
				_amdCurrentStateService.StabilityDiagnostics.RunAction2();
				_amdCurrentStateService.RunAction2();
				_product.RunAction6();
				_product.RunAction17();
				_amdCurrentStateService.Monitor.RunActionBoolean(!_isEnabled4 && !_amdCurrentStateService.IsBusy && !_amdCurrentStateService.IsApplying && !_product.IsRefreshing && !_product.IsCoPreparing && !_product.IsAutoRunning && !_product.IsPersisting && _task2 == null && AmdOperationHelper.GetText() == null && _amdCurrentStateService.IsContentVisible && !_amdCurrentStateService.IsProcessorUnsupported);
			}
			finally
			{
				_isEnabled6 = false;
				RunAction();
			}
		}
	}

	private void OnPropertyChanged3(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsRunning")
		{
			PboSettingsScroll.IsEnabled = !_amdCurrentStateService.Monitor.IsRunning && !_isEnabled4;
			UpdateUi2();
		}
	}

	private async void MonitorToggleButton_Click(object sender, RoutedEventArgs e)
	{
		_isEnabled3 = !_isEnabled3;
		int num = ++_count;
		MonitorHost.Visibility = Visibility.Visible;
		MonitorHost.IsHitTestVisible = _isEnabled3;
		MonitorToggleIcon.SetResourceReference(Image.SourceProperty, _isEnabled3 ? "LeftPanelCloseSvg" : "LeftPanelOpenSvg");
		if (_isEnabled3)
		{
			MonitorHost.Width = Math.Min(340.0, Math.Max(280.0, base.ActualWidth * 0.32));
		}
		RunAction2();
		VisualUtils.ChangeValueAnim(MonitorHost, TimeSpan.FromSeconds(0.15), UIElement.OpacityProperty, _isEnabled3 ? 1 : 0);
		await Task.Delay(160);
		if (num == _count && !_isEnabled3)
		{
			MonitorHost.Visibility = Visibility.Collapsed;
			MonitorHost.Width = 0.0;
		}
	}

	private void CoreTemperaturesExpander_Checked(object sender, RoutedEventArgs e)
	{
		RunAction2();
	}

	private void RunAction2()
	{
		if (_isEnabled3 && CoreTemperaturesExpander.IsChecked.GetValueOrDefault())
		{
			_product.ApplyDateTime2(DateTime.UtcNow, LibreHardwareService.GetDateTimeManager4(), LibreHardwareService.GetSensorTypeManager());
		}
	}

	private async void OnClick_2(object sender, RoutedEventArgs e)
	{
		if (_amdCurrentStateService.Monitor.IsActive)
		{
			_cancellationTokenSource?.Cancel();
			await _amdCurrentStateService.Monitor.UpdateAsync3();
		}
		else
		{
			if (_isEnabled4 || !_amdCurrentStateService.Monitor.CanStart || _cts == null)
			{
				return;
			}
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
			_cancellationTokenSource = cancellationTokenSource;
			try
			{
				_task3 = Preparation(cancellationTokenSource.Token);
				await _task3;
			}
			finally
			{
				_cancellationTokenSource = null;
				_task3 = null;
			}
		}
	}

	private async Task Preparation(CancellationToken cancellationToken)
	{
		_isEnabled4 = true;
		_amdCurrentStateService.Monitor.RunAction3();
		PboSettingsScroll.IsEnabled = false;
		UpdateUi2();
		try
		{
			CanRunSmokeModel canRunSmokeModel = await _amdCurrentStateService.StabilityDiagnostics.ResolveCanRunSmokeModelAsyncCancellationToken(cancellationToken, flag: true);
			cancellationToken.ThrowIfCancellationRequested();
			if (canRunSmokeModel.GetNormalizedCoreIndexModelManager() != null)
			{
				_amdCurrentStateService.Monitor.SetSelectedCore(canRunSmokeModel.GetNormalizedCoreIndexModelManager());
			}
			_isEnabled4 = false;
			_amdCurrentStateService.Monitor.IsPreparing = false;
			UpdateUi2();
			await _amdCurrentStateService.Monitor.ApplyCanRunSmokeModelAsync(canRunSmokeModel, ValidateAsync2, ApplyCancellationTokenAsyncCancellationToken, _amdCurrentStateService.RunAction8, _amdCurrentStateService.ApplySingleManager5, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			AppLogger.Info("[AmdManualStress] Preparation cancelled");
			_amdCurrentStateService.Monitor.RunAction5();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdManualStress] Preparation failed", exception);
			_amdCurrentStateService.Monitor.RunAction4();
		}
		finally
		{
			_isEnabled4 = false;
			_amdCurrentStateService.Monitor.IsPreparing = false;
			PboSettingsScroll.IsEnabled = true;
			UpdateUi2();
		}
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		_amdCurrentStateService.Monitor.RunAction6();
	}

	private async Task<CanRunSmokeModel> ResolveCanRunSmokeModelAsync(CancellationToken cancellationToken)
	{
		CanRunSmokeModel canRunSmokeModel = await _amdCurrentStateService.StabilityDiagnostics.ResolveCanRunSmokeModelAsyncCancellationToken(cancellationToken, flag: true);
		if (canRunSmokeModel.GetNormalizedCoreIndexModelManager() != null)
		{
			_amdCurrentStateService.Monitor.SetSelectedCore(canRunSmokeModel.GetNormalizedCoreIndexModelManager());
		}
		return canRunSmokeModel;
	}

	private async void OnClick_4(object sender, RoutedEventArgs e)
	{
		if (_product.CanRetryCoPreparation)
		{
			await _product.ValidateAsync(enabled: true);
		}
	}

	private async void OnClick_5(object sender, RoutedEventArgs e)
	{
		await _amdCurrentStateService.StabilityDiagnostics.CleanupResourcesAsync4();
	}

	private async void OnClick_6(object sender, RoutedEventArgs e)
	{
		if (_product.AutoConfigurationError != null || !(await _product.ValidateAsync(enabled: false)))
		{
			return;
		}
		AlgorithmVersionModel algorithmVersionModel = _product.GetAlgorithmVersionModel2();
		if (_cts == null || _cts.IsCancellationRequested)
		{
			return;
		}
		await CleanupResourcesAsync(async delegate(CancellationToken cancellationTo79)
		{
			bool flag = (sender as FrameworkElement)?.Tag?.ToString() == "Smoke";
			if (await _product.Open(enabled: true, flag, null, cancellationTo79, algorithmVersionModel, null))
			{
				await _product.CleanupResourcesAsyncAlgorithmVersionModel(algorithmVersionModel, cancellationTo79);
			}
		}, flag: true);
	}

	private void OnClick_7(object sender, RoutedEventArgs e)
	{
		_product.RunAction3();
	}

	private bool Validate(string value)
	{
		return ContextMenuSelectionWindow.Validate(value, LocalizationService.GetString("AmdCoSessionTitle"));
	}

	private async Task CleanupResourcesAsync(Func<CancellationToken, Task> selector, bool flag)
	{
		if (_task2 != null || _isEnabled || _cts == null)
		{
			return;
		}
		_isEnabled = true;
		try
		{
			if (!(await _amdCurrentStateService.ValidateAsync(flag)))
			{
				return;
			}
		}
		finally
		{
			_isEnabled = false;
		}
		if (_cts == null || _cts.IsCancellationRequested)
		{
			return;
		}
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
		_cts2 = cancellationTokenSource;
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		_task2 = taskCompletionSource.Task;
		try
		{
			await selector(cancellationTokenSource.Token);
		}
		catch (OperationCanceledException)
		{
			AppLogger.Info("[AmdCoSession] UI action cancelled; applied values are not rolled back");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCoSession] UI action failed; inspect recovery evidence", exception);
		}
		finally
		{
			_task2 = null;
			_cts2 = null;
			taskCompletionSource.TrySetResult(result: true);
			_amdCurrentStateService.RunAction8();
			UpdateUi2();
		}
	}

	private async void OnClick_8(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync2, flag: true);
	}

	private async void OnClick_9(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync((CancellationToken cancellationTo18) => _product.AddEntryAsync((sender as FrameworkElement)?.Tag?.ToString() == "Vector", cancellationTo18), flag: true);
	}

	private void OnClick_10(object sender, RoutedEventArgs e)
	{
		_product.RunAction5("OwnerClosed");
	}

	private void OnClick_11(object sender, RoutedEventArgs e)
	{
		_product.RunAction4();
	}

	private async void OnRoutedEvent3(object sender, RoutedEventArgs e)
	{
		await _product.CleanupResourcesAsync4();
	}

	private async void AutoCancelButton_Click(object sender, RoutedEventArgs e)
	{
		_cts2?.Cancel();
		await _product.CancelOperationAsync();
	}

	private async void OnClosing(object sender, CancelEventArgs e)
	{
		if (_isEnabled8 || !_product.IsAutoRunning)
		{
			return;
		}
		e.Cancel = true;
		if (_isEnabled9)
		{
			return;
		}
		_isEnabled9 = true;
		try
		{
			await _product.CancelOperationAsync();
			CoresModel coresModel = _product.GetCoresModel();
			if (coresModel != null && coresModel.GetRestoreStatus() == (RestoreStatus)2)
			{
				_isEnabled8 = true;
				((Window)sender).Close();
			}
			else
			{
				AppLogger.Warn("[AutoCoClose] Window kept open until exact D5 restoration is verified");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AutoCoClose] AutoCO cancellation failed; window kept open", exception);
		}
		finally
		{
			_isEnabled9 = false;
		}
	}

	private void AutoPauseButton_Click(object sender, RoutedEventArgs e)
	{
		_product.SetAutoProgressText();
	}

	private void AutoResumePausedButton_Click(object sender, RoutedEventArgs e)
	{
		_product.SetAutoProgressText2();
	}

	private void RootPage_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		AmdCpuTopologySnapshot product = _product;
		if (product != null && product.IsAutoRunning && !IsValidDependencyObject(e.OriginalSource as DependencyObject))
		{
			e.Handled = true;
		}
	}

	private void RootPage_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		AmdCpuTopologySnapshot product = _product;
		if (product == null || !product.IsAutoRunning)
		{
			return;
		}
		DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
		while (true)
		{
			if (dependencyObject != null)
			{
				if ((dependencyObject is ComboBox || dependencyObject is Slider) ? true : false)
				{
					break;
				}
				dependencyObject = ((dependencyObject is Visual) ? VisualTreeHelper.GetParent(dependencyObject) : LogicalTreeHelper.GetParent(dependencyObject));
				continue;
			}
			return;
		}
		e.Handled = true;
	}

	private void RootPage_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		AmdCpuTopologySnapshot product = _product;
		if (product != null && product.IsAutoRunning && !IsValidDependencyObject(Keyboard.FocusedElement as DependencyObject))
		{
			e.Handled = true;
		}
	}

	private bool IsValidDependencyObject(DependencyObject dependencyObject)
	{
		while (true)
		{
			if (dependencyObject != null)
			{
				if (dependencyObject == AutoPauseButton || dependencyObject == AutoResumePausedButton || dependencyObject == AutoCancelButton || dependencyObject == MonitorToggleButton)
				{
					break;
				}
				dependencyObject = ((dependencyObject is Visual) ? VisualTreeHelper.GetParent(dependencyObject) : LogicalTreeHelper.GetParent(dependencyObject));
				continue;
			}
			return false;
		}
		return true;
	}

	private async void OnClick_12(object sender, RoutedEventArgs e)
	{
		bool flag;
		if (!(flag = !ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboProductResumeConfirmation"), LocalizationService.GetString("AmdPboProductResume"))))
		{
			flag = !(await _amdCurrentStateService.ValidateAsync(enabled: true));
		}
		if (flag)
		{
			return;
		}
		try
		{
			await _product.ValidateAsyncBoolean(enabled: true, default(CancellationToken));
		}
		finally
		{
			_amdCurrentStateService.RunAction8();
		}
	}

	private async void OnClick_13(object sender, RoutedEventArgs e)
	{
		if (_product.CanRunCoQualification)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync3, flag: true);
		}
	}

	private async void OnClick_14(object sender, RoutedEventArgs e)
	{
		if (_product.CanRunCoDiagnostic)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync4, flag: true);
		}
	}

	private async void OnRoutedEvent4(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync5, flag: false);
	}

	private async void OnClick_15(object sender, RoutedEventArgs e)
	{
		if (_product.CanPersistSettings)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync6, flag: false);
		}
	}

	private async void OnClick_16(object sender, RoutedEventArgs e)
	{
		if (_product.CanRestoreSettings)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync7, flag: false);
		}
	}

	private void SavedSettingsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isEnabled2 || !((sender as ComboBox)?.SelectedItem is PathModel10 pathModel))
		{
			return;
		}
		_isEnabled2 = true;
		try
		{
			VersionModel17 versionModel = _product.ResolveVersionModel17PathModel10(pathModel);
			if (versionModel != null)
			{
				_amdCurrentStateService.CleanupResources(versionModel.Controls);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPersistence] History selection failed", exception);
		}
		finally
		{
			_isEnabled2 = false;
		}
	}

	private void OnRoutedEvent5(object sender, RoutedEventArgs e)
	{
		_amdCurrentStateService.ResetState();
		_product.CleanupResources2();
	}

	private void OnRoutedEvent6(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = LocalizationService.GetString("AmdPboProductSaveProfile"),
			Filter = LocalizationService.GetString("AmdPboProductProfileFileFilter"),
			DefaultExt = ".json",
			AddExtension = true,
			FileName = "AMD-profile.json"
		};
		if (!saveFileDialog.ShowDialog().GetValueOrDefault())
		{
			return;
		}
		try
		{
			if ((sender as FrameworkElement)?.Tag?.ToString() == "AutoCoResult")
			{
				_product.RunAction9(saveFileDialog.FileName);
			}
			else
			{
				_product.ResetState(saveFileDialog.FileName, _amdCurrentStateService.GetReadOnlyDictionary());
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Failed to save profile", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboProductProfileSaveFailed"), LocalizationService.GetString("AmdPboProductProfilesTitle"));
		}
	}

	private async void OnRoutedEvent7(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = LocalizationService.GetString("AmdPboExportDiagnostics"),
			Filter = LocalizationService.GetString("AmdPboDiagnosticsFileFilter"),
			DefaultExt = ".zip",
			AddExtension = true,
			FileName = "BoosterX-AMD-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".zip"
		};
		if (!saveFileDialog.ShowDialog().GetValueOrDefault())
		{
			return;
		}
		Button button = sender as Button;
		if (button != null)
		{
			button.IsEnabled = false;
		}
		try
		{
			string text = _product.GetText10();
			await Task.Run(delegate
			{
				Assembly assembly = typeof(AmdPboTunerPage).Assembly;
				DevelopmentUnsignedService developmentUnsignedService = new StresserXService2(null, null, null, flag3: false).GetDevelopmentUnsignedService();
				string s = JsonConvert.FormatText13(new
				{
					ClientVersion = assembly.GetName().Version.ToString(),
					ClientSha256 = CryptoHelper9.FormatText(assembly.Location),
					Worker = new
					{
						Status = developmentUnsignedService.GetAvailableMode2(),
						Reason = developmentUnsignedService.GetReason(),
						WorkerVersion = developmentUnsignedService.GetText3(),
						KernelSet = developmentUnsignedService.GetKernelSet(),
						PackageSource = developmentUnsignedService.GetText4(),
						EmbeddedSha256 = developmentUnsignedService.GetText5(),
						ExtractedSha256 = developmentUnsignedService.GetText6()
					},
					Protocol = 1
				}, (JsonSerializerResult3)1);
				ZipArchiveEntry zipArchiveEntry = new ZipArchiveEntry(saveFileDialog.FileName);
				try
				{
					zipArchiveEntry.ApplyValueTuple(new(string, byte[])[3]
					{
						("snapshot.json", Encoding.UTF8.GetBytes(text)),
						("versions.json", Encoding.UTF8.GetBytes(s)),
						("BoosterX-AMD.log", Encoding.UTF8.GetBytes(AppLogger.BuildText(null)))
					});
				}
				finally
				{
					((IDisposable)zipArchiveEntry).Dispose();
				}
			});
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboDiagnosticsSaved"), LocalizationService.GetString("AmdPboExportDiagnostics"));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdSupport] Diagnostic export failed", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboDiagnosticsFailed"), LocalizationService.GetString("AmdPboExportDiagnostics"));
		}
		finally
		{
			if (button != null)
			{
				button.IsEnabled = true;
			}
		}
	}

	private void OnRoutedEvent8(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = LocalizationService.GetString("AmdPboProductLoadProfile"),
			Filter = LocalizationService.GetString("AmdPboProductProfileFileFilter"),
			Multiselect = false
		};
		if (!openFileDialog.ShowDialog().GetValueOrDefault())
		{
			return;
		}
		VersionModel17 versionModel;
		try
		{
			versionModel = _product.ResolveVersionModel17(openFileDialog.FileName);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Failed to load profile", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboProductProfileLoadFailed"), LocalizationService.GetString("AmdPboProductProfilesTitle"));
			return;
		}
		if (versionModel == null)
		{
			return;
		}
		_isEnabled2 = true;
		try
		{
			_amdCurrentStateService.CleanupResources(versionModel.Controls);
		}
		finally
		{
			_isEnabled2 = false;
		}
	}

	private async void OnRoutedEvent9(object sender, RoutedEventArgs e)
	{
		string text = _product.GetText9();
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboProductProfileApplyConfirmation") + "\n\n" + text, LocalizationService.GetString("AmdPboProductProfilesTitle")))
		{
			try
			{
				await _product.IsValidCancellationTokenAsync(CancellationToken.None);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdPboProduct] Failed to apply profile", exception);
				ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboProductProfileApplyBlocked"), LocalizationService.GetString("AmdPboProductProfilesTitle"));
			}
		}
	}

	private async void OnClick_17(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync8, flag: false);
	}

	private void OnRoutedEvent10(object sender, RoutedEventArgs e)
	{
		_product.RunAction8();
	}

	private async void OnClick_18(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync9, flag: true);
	}

	private async void OnRoutedEvent11(object sender, RoutedEventArgs e)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboProductStartupEmergencyConfirmation"), LocalizationService.GetString("AmdPboProductProfilesTitle")))
		{
			await _product.CreateStateModel8Async2();
		}
	}

	private async void OnRoutedEvent12(object sender, RoutedEventArgs e)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboProductStartupReArmConfirmation"), LocalizationService.GetString("AmdPboProductProfilesTitle")))
		{
			await _product.CreateStateModel8Async3();
		}
	}

	private async void OnClick_19(object sender, RoutedEventArgs e)
	{
		await _amdCurrentStateService.CleanupResourcesAsync2();
	}

	private async void OnClick_20(object sender, RoutedEventArgs e)
	{
		await _amdCurrentStateService.CleanupResourcesAsync3();
	}

	private async void OnClick_21(object sender, RoutedEventArgs e)
	{
		await _amdCurrentStateService.CleanupResourcesAsync4();
	}

	private async void OnClick_22(object sender, RoutedEventArgs e)
	{
		await _amdCurrentStateService.StabilityDiagnostics.CleanupResourcesAsync();
	}

	private async void OnClick_23(object sender, RoutedEventArgs e)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdCpuStabilitySmokeConfirmation"), LocalizationService.GetString("AmdCpuStabilityDiagnosticsTitle")))
		{
			await _amdCurrentStateService.StabilityDiagnostics.CleanupResourcesAsync2();
		}
	}

	private async void OnClick_24(object sender, RoutedEventArgs e)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdCpuStabilityAllCoreConfirmation"), LocalizationService.GetString("AmdCpuStabilityDiagnosticsTitle")))
		{
			await _amdCurrentStateService.StabilityDiagnostics.CleanupResourcesAsync3();
		}
	}

	private void OnClick_25(object sender, RoutedEventArgs e)
	{
		_amdCurrentStateService.StabilityDiagnostics.CancelOperation();
	}

	private void OnClick_26(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private async void TemporaryApplyButton_Click(object sender, RoutedEventArgs e)
	{
		await CleanupResourcesAsync(ApplyCancellationTokenAsync10, flag: true);
	}

	private async void RestoreInitialButton_Click(object sender, RoutedEventArgs e)
	{
		if (RestoreInitialButton.IsEnabled)
		{
			await CleanupResourcesAsync(ApplyCancellationTokenAsync11, flag: true);
		}
	}

	internal static async Task ApplyAmdCurrentStateServiceAsync(AmdCurrentStateService amdCurrentStateService, AmdCpuTopologySnapshot amdCpuTopologySnapshot, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!amdCurrentStateService.Validate5() && !amdCpuTopologySnapshot.Validate6())
		{
			return;
		}
		AmdPboApplyNothingSelectedService _value = amdCurrentStateService.GetAmdPboApplyNothingSelectedService();
		IReadOnlyDictionary<string, int> readOnlyDictionary = amdCpuTopologySnapshot.GetReadOnlyDictionary3();
		if (_value == null || readOnlyDictionary == null)
		{
			return;
		}
		ExceptionHandler._exceptionHandler.RunAction("[AmdApplyConfirm] tx_id=" + _value.GetTxId() + "; shown=false; " + $"user_result=Accepted; source=RestoreInitialButton; plan_hash={_value.GetText()}; co_count={readOnlyDictionary.Count};");
		await amdCpuTopologySnapshot.ApplyReadOnlyDictionaryAsync(readOnlyDictionary, async delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (_value.GetReadOnlyDictionary().Count == 0)
			{
				return true;
			}
			await amdCurrentStateService.CleanupResourcesAsync(_value, flag: true);
			return amdCurrentStateService.GetFlag3();
		}, cancellationToken, _value.GetReadOnlyDictionary().Count > 0, _value.GetTxId(), flag5: true);
	}

	internal static async Task ApplyAmdCurrentStateServiceAsyncAmdCurrentStateService(AmdCurrentStateService amdCurrentStateService, AmdCpuTopologySnapshot amdCpuTopologySnapshot, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		IReadOnlyDictionary<string, int> readOnlyDictionary = amdCpuTopologySnapshot.GetReadOnlyDictionary2();
		if (!amdCpuTopologySnapshot.IsValidReadOnlyDictionary(readOnlyDictionary))
		{
			return;
		}
		AmdPboApplyNothingSelectedService _value = amdCurrentStateService.ResolveAmdPboApplyNothingSelectedService(null);
		if (_value.GetReadOnlyDictionary().Count == 0 && readOnlyDictionary.Count == 0)
		{
			return;
		}
		ExceptionHandler._exceptionHandler.RunAction("[AmdApplyConfirm] tx_id=" + _value.GetTxId() + "; shown=false; user_result=Accepted; source=ApplyButton; plan_hash=" + _value.GetText() + "; co=" + string.Join(",", readOnlyDictionary.Select((KeyValuePair<string, int> keyValuePair72) => $"{keyValuePair72.Key}={keyValuePair72.Value}")) + ";");
		cancellationToken.ThrowIfCancellationRequested();
		await amdCpuTopologySnapshot.ApplyReadOnlyDictionaryAsync(readOnlyDictionary, async delegate
		{
			if (_value.GetReadOnlyDictionary().Count == 0)
			{
				return true;
			}
			await amdCurrentStateService.CleanupResourcesAsync(_value, flag: false);
			return amdCurrentStateService.GetFlag3();
		}, cancellationToken, _value.GetReadOnlyDictionary().Count > 0, _value.GetTxId(), flag5: false);
	}

	internal static async Task ApplyAmdCurrentStateServiceAsync2(AmdCurrentStateService amdCurrentStateService, Func<AmdPboApplyNothingSelectedService, bool> selector, ExceptionHandler exceptionHandler, Action<string> callback)
	{
		if (exceptionHandler == null)
		{
			exceptionHandler = ExceptionHandler._exceptionHandler;
		}
		string text = Guid.NewGuid().ToString("N");
		bool flag = false;
		try
		{
			AmdPboApplyNothingSelectedService amdPboApplyNothingSelectedService = amdCurrentStateService.ResolveAmdPboApplyNothingSelectedService(text);
			bool flag2 = selector(amdPboApplyNothingSelectedService);
			exceptionHandler.RunAction("[AmdApplyConfirm] tx_id=" + text + "; shown=true; controls=" + string.Join(",", amdPboApplyNothingSelectedService.GetReadOnlyDictionary().Keys) + "; user_result=" + (flag2 ? "Accepted" : "Cancelled") + "; plan_hash=" + amdPboApplyNothingSelectedService.GetText() + ";");
			callback?.Invoke("ApplyConfirm");
			if (!flag2)
			{
				exceptionHandler.RunAction("[AmdApplyResult] tx_id=" + text + "; result=Cancelled; reason=UserDeclined; command_attempted=false; write_count_upper_bound=0;");
				return;
			}
			flag = true;
			await amdCurrentStateService.CleanupResourcesAsync(amdPboApplyNothingSelectedService, flag: false);
		}
		catch (Exception ex)
		{
			exceptionHandler.RunActionString("[AmdApplyException] tx_id=" + text + "; stage=ui-event; type=" + ex.GetType().Name + ";", ex);
			if (!flag)
			{
				exceptionHandler.RunAction("[AmdApplyResult] tx_id=" + text + "; result=" + ((ex is OperationCanceledException) ? "Cancelled" : "Failed") + "; reason=UnhandledUiException; command_attempted=false; write_count_upper_bound=0;");
			}
		}
	}

	private async void OnClick_27(object sender, RoutedEventArgs e)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboQualificationConfirmation"), LocalizationService.GetString("AmdPboQualificationTitle")))
		{
			await _amdCurrentStateService.CleanupResourcesAsyncCpuNameModel4((CpuNameModel4 cpuNameModel473) => ContextMenuSelectionWindow.Validate(string.Format(LocalizationService.GetString("AmdPboQualificationFinalConfirmation"), cpuNameModel473.CpuName, cpuNameModel473.GetAm4V2Mode(), cpuNameModel473.GetSingle(), cpuNameModel473.GetUInt32()), LocalizationService.GetString("AmdPboQualificationTitle")));
		}
	}

	private async void OnClick_28(object sender, RoutedEventArgs e)
	{
		if (sender is Button button && Enum.TryParse<AmdPboControl>(button.Tag?.ToString(), out var amdPboControl) && ContextMenuSelectionWindow.Validate(string.Format(LocalizationService.GetString("AmdPboControlQualificationConfirmation"), amdPboControl), LocalizationService.GetString("AmdPboQualificationTitle")))
		{
			await _amdCurrentStateService.CleanupResourcesAsyncAmdPboControl(amdPboControl, delegate(BoosterX.Core.CpuNameModel cpuNameModel75)
			{
				AmdPboControl amdPboControl2 = amdPboControl;
				bool flag = (uint)(amdPboControl2 - 2) <= 1u;
				return ContextMenuSelectionWindow.Validate(string.Format(LocalizationService.GetString(flag ? "AmdPboDirectLimitConfirmation" : "AmdPboControlQualificationFinalConfirmation"), cpuNameModel75.CpuName, cpuNameModel75.GetAm4V2Mode(), cpuNameModel75.GetAmdPboControl(), cpuNameModel75.GetSingle(), cpuNameModel75.GetUInt32(), cpuNameModel75.GetText(), cpuNameModel75.GetRsmuMode(), cpuNameModel75.GetUInt322()), LocalizationService.GetString("AmdPboQualificationTitle"));
			});
		}
	}

	private bool Validate2()
	{
		if (!_amdCurrentStateService.IsBusy && !_amdCurrentStateService.IsApplying && !_amdCurrentStateService.StabilityDiagnostics.IsBusy && !_isEnabled4 && !_amdCurrentStateService.Monitor.IsRunning)
		{
			return _product.IsPersisting;
		}
		return true;
	}

	private async void OnTick(object sender, EventArgs e)
	{
		RunAction2();
		await _product.UpdateAsync4();
	}

	private Task<CanRunSmokeModel> ResolveCanRunSmokeModelAsyncCancellationToken(CancellationToken cancellationToken)
	{
		_amdCurrentStateService.StabilityDiagnostics.RunActionString(_product.GetText5(), _product.GetCpuNameModel());
		return ResolveCanRunSmokeModelAsync(cancellationToken);
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		bool isEnabled = _isEnabled5;
		_isEnabled5 = false;
		if (!isEnabled)
		{
			await _product.CleanupResourcesAsyncBoolean(enabled: false, flag: false, cancellationToken);
		}
	}

	private Task<bool> ValidateAsync()
	{
		return _amdCurrentStateService.ValidateAsync(enabled: true);
	}

	private void RunAction3()
	{
		_isEnabled7 = false;
		RunAction();
	}

	private Task<bool> ValidateAsync2()
	{
		return _amdCurrentStateService.ValidateAsync(enabled: true);
	}

	private async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		await _amdCurrentStateService.CreateDateTimeManager4Async(cancellationToken);
	}

	private async Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		await _product.Open(enabled: false, flag: false, Validate, cancellationToken, null, null);
	}

	private Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken)
	{
		return _product.CleanupResourcesAsyncCpuNameModel3((CpuNameModel3 cpuNameModel367) => ContextMenuSelectionWindow.Validate(string.Format(LocalizationService.GetString("AmdCoDifferentialConsent"), cpuNameModel367.GetNumber5(), cpuNameModel367.GetCpuIdentityModel()?.Cores.FirstOrDefault((PhysicalCoreIndexModel physicalCoreIn83) => physicalCoreIn83.PhysicalCoreIndex == cpuNameModel367.GetNumber5())?.SignedInt16Interpretation, cpuNameModel367.GetNumber9(), cpuNameModel367.GetUInt323(), (cpuNameModel367.GetCpuIdentityModel() == null) ? "Unknown" : string.Join("; ", cpuNameModel367.GetCpuIdentityModel().Cores.Select((PhysicalCoreIndexModel physicalCoreIn68) => $"{physicalCoreIn68.PhysicalCoreIndex}={physicalCoreIn68.SignedInt16Interpretation}"))), LocalizationService.GetString("AmdPboQualificationTitle")), cancellationToken);
	}

	private Task ApplyCancellationTokenAsync4(CancellationToken cancellationToken)
	{
		return _product.CleanupResourcesAsync2(cancellationToken);
	}

	private Task ApplyCancellationTokenAsync5(CancellationToken cancellationToken)
	{
		return _product.CleanupResourcesAsync3(cancellationToken, flag: false);
	}

	private Task ApplyCancellationTokenAsync6(CancellationToken cancellationToken)
	{
		return _product.ApplyReadOnlyDictionaryAsync2(_amdCurrentStateService.GetReadOnlyDictionary(), (string value69) => ContextMenuSelectionWindow.Validate(LocalizationService.GetString("AmdPboPersistBiosConfirm") + Environment.NewLine + value69, LocalizationService.GetString("AmdPboPersistTitle")), cancellationToken);
	}

	private Task ApplyCancellationTokenAsync7(CancellationToken cancellationToken)
	{
		return _product.Restore((string value70) => ContextMenuSelectionWindow.Validate(value70, LocalizationService.GetString("AmdPboPersistRestore")), cancellationToken);
	}

	private Task ApplyCancellationTokenAsync8(CancellationToken cancellationToken)
	{
		return _product.ApplyReadOnlyDictionaryAsyncReadOnlyDictionary(_amdCurrentStateService.GetReadOnlyDictionary());
	}

	private Task ApplyCancellationTokenAsync9(CancellationToken cancellationToken)
	{
		return _product.ApplyCpuNameModel2Async(UpdateUiCpuNameModel2, cancellationToken);
	}

	private bool UpdateUiCpuNameModel2(CpuNameModel2 cpuNameModel2)
	{
		return base.Dispatcher.Invoke(() => ContextMenuSelectionWindow.Validate(string.Format(LocalizationService.GetString("AmdPboAllCoreQualificationConsent"), cpuNameModel2.CpuName, cpuNameModel2.CalculateValue(), cpuNameModel2.GetNumber5(), cpuNameModel2.GetUInt323(), string.Join("; ", cpuNameModel2.GetReadOnlyDictionary().Select((KeyValuePair<string, int> keyValuePair71) => $"{keyValuePair71.Key}={keyValuePair71.Value}"))), LocalizationService.GetString("AmdPboOwnerQualificationTitle")));
	}

	private Task ApplyCancellationTokenAsync10(CancellationToken cancellationToken)
	{
		return ApplyAmdCurrentStateServiceAsyncAmdCurrentStateService(_amdCurrentStateService, _product, cancellationToken);
	}

	private Task ApplyCancellationTokenAsync11(CancellationToken cancellationToken)
	{
		return ApplyAmdCurrentStateServiceAsync(_amdCurrentStateService, _product, cancellationToken);
	}
}
