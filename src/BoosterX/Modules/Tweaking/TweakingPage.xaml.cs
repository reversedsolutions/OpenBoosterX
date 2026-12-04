using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Navigation;
using BoosterX.Core;
using BoosterX.Domain.Tweaks;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Audio;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.Modules.Tweaking.Modules.Backgroundprocesses;
using BoosterX.Modules.Tweaking.Modules.Bios;
using BoosterX.Modules.Tweaking.Modules.CleanUp;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Devices;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Mytweaks;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using BoosterX.UI.Controls;
using Material.Icons.WPF;
using PIManagerX;

namespace BoosterX.Modules.Tweaking;

public sealed partial class TweakingPage : Page
{
	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private bool _isEnabled5;

	private bool _isEnabled6;

	private int _count;

	private object _state;

	private bool _isEnabled7 = true;

	private bool _isEnabled8;

	private bool _isEnabled9;

	private readonly HistoryService2 _historyService2 = new HistoryService2();

	private readonly ObservableCollection<SecondaryTextModel2> _items = new ObservableCollection<SecondaryTextModel2>();

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private bool _isEnabled10;

	private bool _isEnabled11;

	public TweakingPage()
	{
		InitializeComponent();
		base.IsEnabled = false;
		OptimizationProfilesList.ItemsSource = _items;
		BoosterX.Core.NavigationService.GetInstance().SetFrame3(TweakingFrame);
		TweakingFrame.Navigated += OnNavigated;
		RunAction2();
		RunAction3();
		RunAction5();
		if (BackEndService.IsEnabled20)
		{
			LearnGrid.Visibility = Visibility.Visible;
			Tip1.Visibility = Visibility.Collapsed;
			RunAction8();
		}
		else
		{
			TweakingFrame.Opacity = 0.0;
			LearnGrid.Visibility = Visibility.Collapsed;
			BasicSettingsButton.IsChecked = true;
		}
		base.DataContext = TweakingStateViewModel3.EverythingModel;
		TweakQueueManager.GetInstance().SubscribeEventCallback2(TweakingStateViewModel3.RunAction);
		TweakQueueManager.GetInstance().SubscribeEventCallback2(UpdateUi3);
		base.Dispatcher.Invoke((Func<bool>)Validate3);
		TweakQueueManager.GetInstance().SubscribeEventCallback2(UpdateUi2);
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
		ClientConfigManifestService.GetInstance().Subscribe(UpdateUi);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool VerifyOptimizationEntrySignature(string value)
	{

		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool VerifyOptimizationApplySignature(string value)
	{

		return true;
	}

	internal bool Validate()
	{
		if (!_isEnabled3)
		{
			return _isEnabled10;
		}
		return true;
	}

	internal bool IsValidType(Type type)
	{
		RadioButton radioButton = ResolveRadioButton(type);
		if (base.IsEnabled && !Validate() && !BackEndService.IsEnabled20 && radioButton != null && radioButton.IsVisible)
		{
			return radioButton.IsEnabled;
		}
		return false;
	}

	private void OnNavigated(object sender, NavigationEventArgs e)
	{
		ArticlePathButton sectionWikiLink = SectionWikiLink;
		object content = e.Content;
		string articlePath = ((content is MyTweaksPage || content is AddTweakPage) ? "settings/my-tweaks" : ((content is BasicSettings) ? "settings/basic" : ((content is SecurityPage) ? "settings/security" : ((content is CustomizationPage) ? "settings/customization" : ((content is NvidiaPage) ? "settings/nvidia" : ((content is PowerSettings) ? "settings/power" : ((content is DebloatPage) ? "settings/debloat" : ((content is WinServices || content is WinservicesmanagerPage) ? "settings/services" : ((content is CleanupPage) ? "settings/cleanup" : ((content is TelemetryPage) ? "settings/privacy" : ((content is RegistryTweaksPage) ? "settings/tweaks" : ((content is AutorunsPage) ? "settings/startup" : ((content is BackgroundprocessesPage) ? "settings/background" : ((content is InterruptsPage) ? "settings/interrupts/interrupt-routing-lock" : ((content is DevicesPage) ? "settings/devices" : ((content is NetworkAdapterPage) ? "settings/network-adapters" : ((content is AudioPage) ? "settings/audio" : ((content is TasksPage) ? "settings/tasks" : ((content is FeaturesPage) ? "settings/features" : ((content is BiosTweakingPage) ? "settings/bios" : ((content is PlaceboPage) ? "settings/deprecated" : null)))))))))))))))))))));
		sectionWikiLink.ArticlePath = articlePath;
		RadioButton radioButton = ResolveRadioButton(e.Content?.GetType());
		if (radioButton != null && !radioButton.IsChecked.GetValueOrDefault())
		{
			radioButton.IsChecked = true;
		}
		AnimateLayout();
	}

	private RadioButton ResolveRadioButton(Type type)
	{
		if (type == typeof(MyTweaksPage) || type == typeof(AddTweakPage))
		{
			return MyTweaks;
		}
		if (type == typeof(BasicSettings))
		{
			return BasicSettingsButton;
		}
		if (type == typeof(SecurityPage))
		{
			return SecurityButton;
		}
		if (type == typeof(CustomizationPage))
		{
			return CustomizationButton;
		}
		if (type == typeof(NvidiaPage))
		{
			return NvidiaSettingButton;
		}
		if (type == typeof(PowerSettings))
		{
			return PowerButton;
		}
		if (type == typeof(DebloatPage))
		{
			return AppsButton;
		}
		if (type == typeof(WinServices))
		{
			return ServicesButton;
		}
		if (type == typeof(WinservicesmanagerPage))
		{
			return ServicesPROButton;
		}
		if (type == typeof(CleanupPage))
		{
			return CleanUpButton;
		}
		if (type == typeof(TelemetryPage))
		{
			return TelemetryButton;
		}
		if (type == typeof(RegistryTweaksPage))
		{
			return RegistryTweaksButton;
		}
		if (type == typeof(AutorunsPage))
		{
			return AutorunsButton;
		}
		if (type == typeof(BackgroundprocessesPage))
		{
			return BackgroundProcessesButton;
		}
		if (type == typeof(InterruptsPage))
		{
			return AffinityButton;
		}
		if (type == typeof(DevicesPage))
		{
			return DevicesButton;
		}
		if (type == typeof(NetworkAdapterPage))
		{
			return NetworkAdapterButton;
		}
		if (type == typeof(AudioPage))
		{
			return AudioButton;
		}
		if (type == typeof(TasksPage))
		{
			return TasksButton;
		}
		if (type == typeof(FeaturesPage))
		{
			return FeaturesButton;
		}
		if (type == typeof(BiosTweakingPage))
		{
			return BiosButton;
		}
		if (type == typeof(PlaceboPage))
		{
			return PlaceboButton;
		}
		return null;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		object obj = (_state = new object());
		_isEnabled7 = true;
		_isEnabled8 = false;
		base.IsEnabled = false;
		UpdateUi2();
		bool flag;
		try
		{
			flag = await Task.Run(() => VerifyOptimizationEntrySignature(null));
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Optimization entry signature check failed", exception);
			flag = false;
		}
		if (_state != obj || !base.IsLoaded)
		{
			return;
		}
		if (!flag)
		{
			_isEnabled9 = true;
			AppLogger.Error("[TweakingPage] Optimization entry rejected: executable signature is invalid.");
			LicenseStateStore.SetProActive(enabled: false);
			Environment.Exit(0);
			return;
		}
		_isEnabled7 = false;
		base.IsEnabled = !_isEnabled9;
		UpdateUi2();
		RunAction2();
		RunAction3();
		RunAction5();
		_isEnabled6 = false;
		await RunSynchronizedAsync();
		if (_state == obj && base.IsLoaded)
		{
			_isEnabled6 = true;
			if (CoreItem42.IsEnabled)
			{
				CoreItem42.IsEnabled = false;
				BackButton.Visibility = Visibility.Visible;
				TweakQueueManager.GetInstance().RunAction2();
			}
			else
			{
				BackButton.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		_state = null;
		_isEnabled7 = true;
		_isEnabled8 = false;
		base.IsEnabled = false;
		UpdateUi2();
	}

	private async Task RunSynchronizedAsync()
	{
		await _semaphore.WaitAsync();
		try
		{
			await _historyService2.UpdateUiAsync();
			ResetState();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Failed to refresh optimization profiles", exception);
			_items.Clear();
		}
		finally
		{
			_semaphore.Release();
			AnimateLayout();
		}
	}

	private void ResetState()
	{
		Dictionary<string, SecondaryTextModel2> cache = _items.Where((SecondaryTextModel2 secondaryTextM42) => !string.IsNullOrEmpty(secondaryTextM42.GetHistoryService().GetText())).ToDictionary((SecondaryTextModel2 secondaryTextM43) => secondaryTextM43.GetHistoryService().GetText(), StringComparer.OrdinalIgnoreCase);
		SecondaryTextModel2 value;
		List<SecondaryTextModel2> list = _historyService2.LocalProfiles.Where((BoosterX.Core.HistoryService historyService44) => historyService44.GetFlag()).OrderByDescending((BoosterX.Core.HistoryService historyService45) => historyService45.GetDateTime()).Select((BoosterX.Core.HistoryService historyService59) => (!cache.TryGetValue(historyService59.GetText(), out value)) ? new SecondaryTextModel2(historyService59) : value)
			.ToList();
		_items.Clear();
		foreach (SecondaryTextModel2 item in list)
		{
			_items.Add(item);
		}
	}

	private void MainPage_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		AnimateLayout();
	}

	private void AnimateLayout()
	{
		double num = Window.GetWindow(this)?.ActualWidth ?? base.ActualWidth;
		object content = TweakingFrame.Content;
		bool flag = !(content is MyTweaksPage) && !(content is AddTweakPage) && num > 1500.0 && AppSettings.Stored.GetShowOptimizationProfiles().GetValueOrDefault();
		bool flag2 = AppSettings.Stored.GetOptimizationProfilesExpanded() != false;
		bool flag3 = flag && flag2;
		OptimizationProfilesToggle.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		OptimizationProfilesToggle.SetResourceReference(ToolTipService.ToolTipProperty, flag2 ? "HideOptimizationProfiles" : "ExpandOptimizationProfiles");
		OptimizationProfilesEmptyState.Visibility = ((_items.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		if (_isEnabled5 == flag3)
		{
			if (!_isEnabled6)
			{
				OptimizationProfilesToggleIcon.BeginAnimation(UIElement.OpacityProperty, null);
				OptimizationProfilesToggleIcon.Opacity = 1.0;
				RunAction(flag3);
			}
			return;
		}
		_isEnabled5 = flag3;
		int num2 = ++_count;
		bool num3 = _isEnabled6 && !AppSettings.Stored.GetSlowPCMode().GetValueOrDefault();
		if (flag3)
		{
			OptimizationProfilesHost.Visibility = Visibility.Visible;
			OptimizationProfilesHost.IsHitTestVisible = true;
		}
		else
		{
			OptimizationProfilesHost.IsHitTestVisible = false;
		}
		if (!num3)
		{
			OptimizationProfilesHost.BeginAnimation(FrameworkElement.WidthProperty, null);
			OptimizationProfilesHost.BeginAnimation(UIElement.OpacityProperty, null);
			OptimizationLayoutRoot.BeginAnimation(FrameworkElement.MaxWidthProperty, null);
			OptimizationProfilesHost.Width = (flag3 ? 270.0 : 0.0);
			OptimizationProfilesHost.Opacity = (flag3 ? 1 : 0);
			OptimizationLayoutRoot.MaxWidth = (flag3 ? 1425.0 : 1155.0);
			OptimizationProfilesHost.Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
			OptimizationProfilesToggleIcon.BeginAnimation(UIElement.OpacityProperty, null);
			OptimizationProfilesToggleIcon.Opacity = 1.0;
			RunAction(flag3);
		}
		else
		{
			VisualUtils.ChangeValueAnim(OptimizationProfilesHost, TimeSpan.FromSeconds(0.15), FrameworkElement.WidthProperty, flag3 ? 270.0 : 0.0);
			VisualUtils.ChangeValueAnim(OptimizationProfilesHost, TimeSpan.FromSeconds(0.15), UIElement.OpacityProperty, flag3 ? 1 : 0);
			VisualUtils.ChangeValueAnim(OptimizationLayoutRoot, TimeSpan.FromSeconds(0.15), FrameworkElement.MaxWidthProperty, flag3 ? 1425.0 : 1155.0);
			UpdateAsync(flag3, num2).ApplyTask(flag: false);
			if (!flag3)
			{
				UpdateAsyncInt32(num2).ApplyTask(flag: false);
			}
		}
	}

	private void RunAction(bool enabled)
	{
		OptimizationProfilesToggleIcon.SetResourceReference(Image.SourceProperty, enabled ? "LeftPanelCloseSvg" : "LeftPanelOpenSvg");
	}

	private async Task UpdateAsync(bool enabled, int count)
	{
		await VisualUtils.GoDark(OptimizationProfilesToggleIcon, 75);
		if (count == _count)
		{
			RunAction(enabled);
			await VisualUtils.GoVisible(OptimizationProfilesToggleIcon, 75);
		}
	}

	private void OptimizationProfilesToggle_Click(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetOptimizationProfilesExpanded(AppSettings.Stored.GetOptimizationProfilesExpanded() == false);
		AnimateLayout();
	}

	private async void TakeOptimizationSnapshotButton_Click(object sender, RoutedEventArgs e)
	{
		if (!(await ValidateAsync("CreatingProfile")))
		{
			return;
		}
		TakeOptimizationSnapshotButton.IsEnabled = false;
		TakeOptimizationSnapshotButtonText.SetResourceReference(TextBlock.TextProperty, "CreatingProfile");
		bool flag = false;
		try
		{
			flag = await _historyService2.ValidateAsync();
			if (flag)
			{
				ResetState();
				AnimateLayout();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Failed to create optimization snapshot", exception);
		}
		finally
		{
			try
			{
				await UpdateAsync2();
			}
			catch (Exception exception2)
			{
				AppLogger.Error("[TweakingPage] Failed to hide snapshot overlay", exception2);
			}
		}
		TakeOptimizationSnapshotButtonText.SetResourceReference(TextBlock.TextProperty, flag ? "storexins7" : "unknownerror");
		try
		{
			await Task.Delay(1500);
		}
		finally
		{
			TakeOptimizationSnapshotButtonText.SetResourceReference(TextBlock.TextProperty, "TakeSnapshot");
			TakeOptimizationSnapshotButton.IsEnabled = true;
		}
	}

	private async Task UpdateAsyncInt32(int value)
	{
		await Task.Delay(160);
		if (!_isEnabled5 && value == _count)
		{
			OptimizationProfilesHost.Visibility = Visibility.Collapsed;
		}
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button button))
		{
			return;
		}
		object dataContext = button.DataContext;
		if (!(dataContext is SecondaryTextModel2 secondaryTextModel) || !(await ValidateAsync("TweakingPageApplyingProfiles")))
		{
			return;
		}
		bool flag = false;
		try
		{
			flag = await BackupchooseViewModel.CreateBooleanAsync(secondaryTextModel.GetHistoryService());
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Failed to load optimization profile " + secondaryTextModel.Name, exception);
		}
		finally
		{
			RunAction2();
			RunAction3();
			TweakQueueManager.GetInstance().RunAction2();
			await UpdateAsync2();
		}
		BoosterX.Core.HistoryService historyService = secondaryTextModel.GetHistoryService();
		string value = ((historyService == null || !(historyService.DateTimeManager3?.IsEnabled).GetValueOrDefault()) ? "OptimizationProfileModeMissing" : (flag ? "OptimizationProfileLoaded" : "OptimizationProfilePartiallyLoaded"));
		SolidColorBrush brush = (flag ? VisualUtils.mainColor : VisualUtils.yellowColor);
		await secondaryTextModel.UpdateAsyncString(LocalizationService.GetString(value), brush);
	}

	private void RunAction2()
	{
		_isEnabled = true;
		try
		{
			ComboBox tweakingModeComboBox = TweakingModeComboBox;
			tweakingModeComboBox.SelectedItem = TweakingModeControllerService.GetInstance().GetTweakingMode() switch
			{
				TweakingMode.Advanced => AdvancedModeComboBoxItem,
				TweakingMode.Expert => ExpertModeComboBoxItem,
				_ => SafeModeComboBoxItem,
			};
		}
		finally
		{
			_isEnabled = false;
		}
	}

	private void RunAction3()
	{
		bool num = TweakingModeControllerService.GetInstance().Validate();
		Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
		bool flag = BackEndService.IsEnabled19 || dictionary.Any((KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> keyValuePair46) => keyValuePair46.Key == typeof(CustomNameModel));
		MyTweaks.Visibility = Visibility.Visible;
		BasicSettingsButton.Visibility = Visibility.Visible;
		CustomizationButton.Visibility = Visibility.Visible;
		TelemetryButton.Visibility = Visibility.Visible;
		NvidiaSettingButton.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		PowerButton.Visibility = Visibility.Visible;
		AppsButton.Visibility = Visibility.Visible;
		CleanUpButton.Visibility = Visibility.Visible;
		RegistryTweaksButton.Visibility = Visibility.Visible;
		PlaceboButton.Visibility = Visibility.Visible;
		TasksButton.Visibility = Visibility.Visible;
		DevicesButton.Visibility = Visibility.Visible;
		AudioButton.Visibility = Visibility.Visible;
		BackgroundProcessesButton.Visibility = Visibility.Visible;
		AutorunsButton.Visibility = Visibility.Visible;
		if (!num)
		{
			SecurityButton.Visibility = Visibility.Visible;
			ServicesButton.Visibility = Visibility.Collapsed;
			ServicesPROButton.Visibility = Visibility.Collapsed;
			AffinityButton.Visibility = Visibility.Collapsed;
			NetworkAdapterButton.Visibility = Visibility.Collapsed;
			FeaturesButton.Visibility = Visibility.Collapsed;
			BiosButton.Visibility = Visibility.Collapsed;
			HardcoreFastButton.Visibility = Visibility.Collapsed;
			HundredStackPanel.Visibility = Visibility.Collapsed;
			BackMyTweaksButton.Visibility = Visibility.Collapsed;
			RunAction4();
		}
		else
		{
			SecurityButton.Visibility = Visibility.Visible;
			NetworkAdapterButton.Visibility = Visibility.Visible;
			FeaturesButton.Visibility = Visibility.Visible;
			bool valueOrDefault = AppSettings.Stored.GetShowServicesManagerPage().GetValueOrDefault();
			ServicesPROButton.Visibility = ((!valueOrDefault) ? Visibility.Collapsed : Visibility.Visible);
			bool valueOrDefault2 = AppSettings.Stored.GetShowServicesPage().GetValueOrDefault();
			ServicesButton.Visibility = ((!valueOrDefault2) ? Visibility.Collapsed : Visibility.Visible);
			bool valueOrDefault3 = AppSettings.Stored.GetShowAffinityPage().GetValueOrDefault();
			AffinityButton.Visibility = ((!valueOrDefault3) ? Visibility.Collapsed : Visibility.Visible);
			bool valueOrDefault4 = AppSettings.Stored.GetTweakerMode().GetValueOrDefault();
			HardcoreFastButton.Visibility = ((!valueOrDefault4) ? Visibility.Collapsed : Visibility.Visible);
			BiosButton.Visibility = Visibility.Collapsed;
			HundredStackPanel.Visibility = Visibility.Collapsed;
			RunAction4();
		}
	}

	private void UpdateUi()
	{
		if (base.Dispatcher.CheckAccess())
		{
			RunAction3();
		}
		else
		{
			base.Dispatcher.BeginInvoke(new Action(RunAction3));
		}
	}

	private void RunAction4()
	{
		ApplyRadioButton(MyTweaks, "my-tweaks");
		ApplyRadioButton(BasicSettingsButton, "basic-settings");
		ApplyRadioButton(CustomizationButton, "customization");
		ApplyRadioButton(TelemetryButton, "telemetry");
		ApplyRadioButton(NvidiaSettingButton, "nvidia");
		ApplyRadioButton(PowerButton, "power");
		ApplyRadioButton(AppsButton, "apps");
		ApplyRadioButton(CleanUpButton, "cleanup");
		ApplyRadioButton(RegistryTweaksButton, "registry");
		ApplyRadioButton(PlaceboButton, "placebo");
		ApplyRadioButton(TasksButton, "tasks");
		ApplyRadioButton(DevicesButton, "devices");
		ApplyRadioButton(AudioButton, "audio");
		ApplyRadioButton(BackgroundProcessesButton, "background-processes");
		ApplyRadioButton(AutorunsButton, "autoruns");
		ApplyRadioButton(SecurityButton, "security");
		ApplyRadioButton(ServicesButton, "services");
		ApplyRadioButton(ServicesPROButton, "services-manager");
		ApplyRadioButton(AffinityButton, "affinity");
		ApplyRadioButton(NetworkAdapterButton, "network-adapter");
		ApplyRadioButton(FeaturesButton, "features");
		ApplyRadioButton(BiosButton, "bios");
	}

	private static void ApplyRadioButton(RadioButton radioButton, string text)
	{
		EnabledMode enabledMode = ClientConfigManifestService.GetInstance().ResolveEnabledMode("tweaking-page", text);
		if (enabledMode == EnabledMode.Hidden)
		{
			radioButton.Visibility = Visibility.Collapsed;
		}
		radioButton.IsEnabled = radioButton.Visibility == Visibility.Visible && enabledMode == EnabledMode.Enabled;
		radioButton.ToolTip = ClientConfigManifestService.GetInstance().FormatText("tweaking-page", text);
	}

	private static bool Validate2()
	{
		if (!TweakQueueManager.GetInstance().Validate3() && BackEndService.List6.Count <= 0 && BackEndService.Count == 0 && string.IsNullOrEmpty(BackEndService.Text2))
		{
			return BackEndService.List3.Count > 0;
		}
		return true;
	}

	private void RunAction5()
	{
		bool valueOrDefault = AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault();
		bool isEnabled = !_isEnabled10 && LicenseStateStore.IsProActive();
		FastMethodsButtons.IsEnabled = !valueOrDefault;
		FastMethodsButtons.ToolTip = (valueOrDefault ? LocalizationService.GetString("FastMethodsDisabledByInstantApply") : null);
		OptimalFastButton.IsEnabled = !_isEnabled10;
		AdvancedFastButton.IsEnabled = isEnabled;
		HardcoreFastButton.IsEnabled = isEnabled;
		HundredFastButton.IsEnabled = false;
		TweakingModeComboBox.IsEnabled = !_isEnabled10;
	}

	private void TweakingModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isEnabled)
		{
			return;
		}
		if (_isEnabled2 || _isEnabled10)
		{
			RunAction2();
			return;
		}
		TweakingMode tweakingMode = ((TweakingModeComboBox.SelectedItem == ExpertModeComboBoxItem) ? TweakingMode.Expert : ((TweakingModeComboBox.SelectedItem == AdvancedModeComboBoxItem) ? TweakingMode.Advanced : TweakingMode.Safe));
		if (tweakingMode == TweakingModeControllerService.GetInstance().GetTweakingMode())
		{
			RunAction3();
			return;
		}
		_isEnabled2 = true;
		RunAction6();
		try
		{
			TweakingMode tweakingMode2 = TweakingModeControllerService.GetInstance().GetTweakingMode();
			if (tweakingMode < tweakingMode2)
			{
				TweakingStateViewModel2.CalculateValue(tweakingMode);
			}
			TweakingModeControllerService.GetInstance().ApplyTweakingMode(tweakingMode);
			TweaksResourceLoader.UpdateUi();
			RunAction3();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Failed to change tweaking mode", exception);
		}
		finally
		{
			RunAction2();
			_isEnabled2 = false;
			RunAction7();
		}
	}

	private void UpdateUi2()
	{
		if (base.Dispatcher.CheckAccess())
		{
			RunAction10();
		}
		else
		{
			base.Dispatcher.BeginInvoke(new Action(RunAction10));
		}
	}

	private void ServicesButton_Checked(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<WinServices>(TweakingFrame, flag: false);
		VisualUtils.TextChange(PageTitle, LocalizationService.GetString("GroupServices"));
		VisualUtils.GoDarkNoWait(ProImage);
	}

	private void BasicSettingsButton_Checked(object sender, RoutedEventArgs e)
	{
		if (BackEndService.IsEnabled20)
		{
			RunAction9();
		}
		BoosterX.Core.NavigationService.GetInstance().Navigate<BasicSettings>(TweakingFrame, flag: false);
		VisualUtils.TextChange(PageTitle, LocalizationService.GetString("settingsexp"));
		VisualUtils.GoDarkNoWait(ProImage);
	}

	private void PowerButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<PowerSettings>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("powermgmtexp"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void AppsButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<DebloatPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("uwpappsexp"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private async void ServicesPROButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<WinservicesmanagerPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("SevicesManager"));
				await Task.Delay(200);
				VisualUtils.GoVisibleNoWait(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Error in ServicesPROButton_Checked", exception);
		}
	}

	private async void AutorunsButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<AutorunsPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("autorunsexp"));
				await Task.Delay(200);
				VisualUtils.GoDarkNoWait(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] AutorunsButton_Checked event handler failed", exception);
		}
	}

	private async void BackgroundProcessesButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<BackgroundprocessesPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("BackgroundProcesses"));
				await Task.Delay(200);
				VisualUtils.GoDarkNoWait(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] BackgroundProcessesButton_Checked event handler failed", exception);
		}
	}

	private async void ApplyButton_Click(object sender, RoutedEventArgs e)
	{
		if (!base.IsLoaded || _state == null || _isEnabled7 || _isEnabled8 || _isEnabled9 || _isEnabled3 || _isEnabled10 || !Validate2())
		{
			return;
		}
		object state = _state;
		_isEnabled8 = true;
		base.IsEnabled = false;
		UpdateUi2();
		try
		{
			bool flag;
			try
			{
				flag = await Task.Run(() => VerifyOptimizationApplySignature(null));
			}
			catch (Exception exception)
			{
				AppLogger.Error("[TweakingPage] Optimization apply signature check failed", exception);
				flag = false;
			}
			if (_state == state && base.IsLoaded)
			{
				if (!flag)
				{
					_isEnabled9 = true;
					AppLogger.Error("[TweakingPage] Optimization apply rejected: executable signature is invalid.");
					LicenseStateStore.SetProActive(enabled: false);
					Environment.Exit(0);
				}
				else
				{
					await OptimizationStartHelper.NavigateToPreoptimizationbenchmarkPageAsync();
				}
			}
		}
		catch (Exception exception2)
		{
			AppLogger.Error("[TweakingPage] Failed to begin optimization", exception2);
		}
		finally
		{
			if (_state == state)
			{
				_isEnabled8 = false;
				base.IsEnabled = !_isEnabled7 && !_isEnabled9;
				UpdateUi2();
			}
		}
	}

	private async void AffinityButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<InterruptsPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("affinityexp"));
				await Task.Delay(200);
				VisualUtils.GoVisibleNoWait(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] AffinityButton_Checked event handler failed", exception);
		}
	}

	private void DevicesButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<DevicesPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Devices"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void RegistryTweaksButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<RegistryTweaksPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("registrytweaksexp"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void CleanUpButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<CleanupPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("cleanupexp"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void TelemetryButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<TelemetryPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Telemetry"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void TasksButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<TasksPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Tasks"));
			VisualUtils.GoVisibleNoWait(ProImage);
		}
	}

	private async Task<bool> ValidateAsync(string value)
	{
		if (_isEnabled3 || _isEnabled10)
		{
			return false;
		}
		_isEnabled3 = true;
		RunAction6();
		PageBusyOverlayText.SetResourceReference(TextBlock.TextProperty, value);
		PageBusyOverlay.BeginAnimation(UIElement.OpacityProperty, null);
		PageBusyOverlay.Visibility = Visibility.Visible;
		PageBusyOverlay.IsHitTestVisible = true;
		await VisualUtils.GoVisible(PageBusyOverlay, 150);
		return true;
	}

	private async Task UpdateAsync2()
	{
		try
		{
			await VisualUtils.GoDark(PageBusyOverlay, 150);
		}
		finally
		{
			PageBusyOverlay.Visibility = Visibility.Collapsed;
			PageBusyOverlay.IsHitTestVisible = false;
			_isEnabled3 = false;
			RunAction7();
		}
	}

	private void RunAction6()
	{
		if (!_isEnabled10)
		{
			_isEnabled10 = true;
			RunAction5();
			UpdateUi2();
		}
	}

	private void RunAction7()
	{
		if (_isEnabled10)
		{
			_isEnabled10 = false;
			RunAction5();
			UpdateUi2();
		}
	}

	public async void OnClick_2(object sender, RoutedEventArgs e)
	{
		await UpdateAsyncString("[TweakingPage] RevertAllButton_Click failed during tweaks revert operation");
	}

	private async void OnClick_3(object sender, RoutedEventArgs e)
	{
		await UpdateAsyncString("[TweakingPage] RevertFastMethods_Click event handler failed");
	}

	private async Task UpdateAsyncString(string value)
	{
		bool flag = BackEndService.IsEnabled20;
		if (!flag)
		{
			flag = !(await ValidateAsync("TweakingPageApplyingProfiles"));
		}
		if (flag)
		{
			return;
		}
		try
		{
			OptimalFastButton.IsChecked = false;
			AdvancedFastButton.IsChecked = false;
			HardcoreFastButton.IsChecked = false;
			BasicSettingsButton.IsChecked = true;
			await TweakingStateViewModel2.UpdateAsync(enabled: false);
		}
		catch (Exception exception)
		{
			AppLogger.Error(value, exception);
		}
		finally
		{
			await UpdateAsync2();
		}
	}

	private async void OptimalFastButton_Checked(object sender, RoutedEventArgs e)
	{
		AdvancedFastButton.IsChecked = false;
		HardcoreFastButton.IsChecked = false;
		if (!BackEndService.IsEnabled20)
		{
			await ApplyTaskAsync(TweakingStateViewModel2.UpdateAsync4, flag: true, "[TweakingPage] Optimal fast method failed");
		}
	}

	private async void AdvancedFastButton_Checked(object sender, RoutedEventArgs e)
	{
		OptimalFastButton.IsChecked = false;
		HardcoreFastButton.IsChecked = false;
		if (BackEndService.IsEnabled20 || !LicenseStateStore.IsProActive())
		{
			AdvancedFastButton.IsChecked = false;
		}
		else
		{
			await ApplyTaskAsync(TweakingStateViewModel2.UpdateAsync5, flag: true, "[TweakingPage] Advanced fast method failed");
		}
	}

	private async void HardcoreFastButton_Checked(object sender, RoutedEventArgs e)
	{
		OptimalFastButton.IsChecked = false;
		AdvancedFastButton.IsChecked = false;
		if (BackEndService.IsEnabled20)
		{
			HardcoreFastButton.IsChecked = false;
		}
		else if (!LicenseStateStore.IsProActive())
		{
			HardcoreFastButton.IsChecked = false;
		}
		else
		{
			await ApplyTaskAsync(TweakingStateViewModel2.UpdateAsync6, flag: false, "[TweakingPage] Hardcore fast method failed");
		}
	}

	private async void HundredFastButton_Checked(object sender, RoutedEventArgs e)
	{
		OptimalFastButton.IsChecked = false;
		AdvancedFastButton.IsChecked = false;
		HardcoreFastButton.IsChecked = false;
		if (BackEndService.IsEnabled20 || !LicenseStateStore.IsProActive())
		{
			HundredFastButton.IsChecked = false;
		}
		else
		{
			await ApplyTaskAsync(TweakingStateViewModel2.UpdateAsync7, flag: false, "[TweakingPage] Hundred fast method failed");
		}
	}

	private async Task ApplyTaskAsync(Func<Task> selector, bool flag, string text2)
	{
		if (!(await ValidateAsync("TweakingPageApplyingProfiles")))
		{
			return;
		}
		try
		{
			_isEnabled4 = true;
			if (flag)
			{
				BasicSettingsButton.IsChecked = true;
			}
			await Task.Run(selector);
		}
		catch (Exception exception)
		{
			AppLogger.Error(text2, exception);
		}
		finally
		{
			_isEnabled4 = false;
			await UpdateAsync2();
		}
	}

	private void NvidiaSettingButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<NvidiaPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("NvidiaPage"));
			VisualUtils.GoDarkNoWait(ProImage);
		}
	}

	private void RunAction8()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		await Task.Delay(300);
		VisualUtils.MakeVisible(Tip1);
		await VisualUtils.GoVisible(Tip1, TimeSpan.FromSeconds(0.4));
		VisualUtils.MakeVisible(BorderForSections);
		await VisualUtils.GoVisible(BorderForSections, TimeSpan.FromSeconds(0.4));
	}

	private async void OnClick_4(object sender, RoutedEventArgs e)
	{
		try
		{
			BackEndService.IsEnabled20 = false;
			VisualUtils.GoDarkNoWait(LearnGrid);
			VisualUtils.MakeCollapsed(LearnGrid);
			BasicSettingsButton.IsChecked = true;
			VisualUtils.GoDarkNoWait(Tip1, TimeSpan.FromSeconds(0.2));
			VisualUtils.MakeCollapsed(Tip1);
			VisualUtils.GoDarkNoWait(Tip2, TimeSpan.FromSeconds(0.2));
			VisualUtils.MakeCollapsed(Tip2);
			VisualUtils.GoDarkNoWait(BorderForSections, TimeSpan.FromSeconds(0.2));
			VisualUtils.MakeCollapsed(BorderForSections);
			VisualUtils.GoDarkNoWait(BaseBtnBorder, TimeSpan.FromSeconds(0.2));
			VisualUtils.MakeCollapsed(BaseBtnBorder);
			await VisualUtils.GoDark(BorderForSections);
			VisualUtils.MakeCollapsed(BorderForSections);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] StopLearn_Click event handler failed during learn mode stop", exception);
		}
	}

	private async void Tip1ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDark(BorderForSections);
			VisualUtils.MakeCollapsed(BorderForSections);
			await VisualUtils.GoDark(Tip1);
			VisualUtils.MakeCollapsed(Tip1);
			VisualUtils.MakeVisible(Tip2);
			await VisualUtils.GoVisible(Tip2, TimeSpan.FromSeconds(0.4));
			VisualUtils.MakeVisible(BaseBtnBorder);
			await VisualUtils.GoVisible(BaseBtnBorder, TimeSpan.FromSeconds(0.4));
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] Tip1ContinueButton_Click event handler failed", exception);
		}
	}

	private void RunAction9()
	{
		UpdateAsync4().ApplyTask(flag: false);
	}

	private async Task UpdateAsync4()
	{
		await VisualUtils.GoDark(Tip2);
		VisualUtils.MakeCollapsed(Tip2);
		await VisualUtils.GoDark(BaseBtnBorder);
		VisualUtils.MakeCollapsed(BaseBtnBorder);
		await VisualUtils.GoDark(LearnGrid);
		VisualUtils.MakeCollapsed(LearnGrid);
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		CoreItem42.IsEnabled2 = true;
		BoosterX.Core.NavigationService.GetInstance().Navigate<BackupchoosePage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private async void MyTweaks_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<MyTweaksPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("MyTweaks"));
				VisualUtils.GoVisibleNoWait(ProImage);
				await VisualUtils.GoDarkCollapsed(BackMyTweaksButton);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] MyTweaks_Checked event handler failed during tab navigation", exception);
		}
	}

	private async void BackMyTweaksButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			object obj = await BoosterX.Core.NavigationService.GetInstance().UpdateUiAsyncType(typeof(AddTweakPage));
			if (obj == null)
			{
				await VisualUtils.GoDarkCollapsed(BackMyTweaksButton);
				return;
			}
			AddTweakPage addTweakPage = obj as AddTweakPage;
			if (addTweakPage.FinalTweak.Visibility == Visibility.Visible)
			{
				addTweakPage.UpdateUi(addTweakPage.FirstPage);
				return;
			}
			BoosterX.Core.NavigationService.GetInstance().Navigate<MyTweaksPage>(TweakingFrame, flag: false);
			await VisualUtils.GoDarkCollapsed(BackMyTweaksButton);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] BackMyTweaksButton_Click event handler failed", exception);
		}
	}

	private void FeaturesButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<FeaturesPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Features"));
			VisualUtils.GoVisibleNoWait(ProImage);
		}
	}

	private void BiosButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!BackEndService.IsEnabled20)
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<BiosTweakingPage>(TweakingFrame, flag: false);
			VisualUtils.TextChange(PageTitle, "BIOS");
			VisualUtils.GoVisibleNoWait(ProImage);
		}
	}

	private async void CustomizationButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<CustomizationPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Customization"));
				await VisualUtils.GoDarkCollapsed(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Error in CustomizationButton_Checked", exception);
		}
	}

	private async void SecurityButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<SecurityPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Security"));
				await VisualUtils.GoDarkCollapsed(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] SecurityButton_Checked event handler failed", exception);
		}
	}

	private async void PlaceboButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<PlaceboPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Depreciated"));
				await VisualUtils.GoDarkCollapsed(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] PlaceboButton_Checked failed during placebo page navigation", exception);
		}
	}

	private async void NetworkAdapterButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<NetworkAdapterPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("NetworkAdapters"));
				await VisualUtils.GoDarkCollapsed(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Error in NetworkAdapterButton_Checked", exception);
		}
	}

	private async void AudioButton_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!BackEndService.IsEnabled20)
			{
				BoosterX.Core.NavigationService.GetInstance().Navigate<AudioPage>(TweakingFrame, flag: false);
				VisualUtils.TextChange(PageTitle, LocalizationService.GetString("Audio"));
				await VisualUtils.GoDarkCollapsed(ProImage);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TweakingPage] AudioButton_Checked failed", exception);
		}
	}

	internal void UpdateUi3()
	{
		if (!_isEnabled4)
		{
			if (base.Dispatcher.CheckAccess())
			{
				RunAction11();
			}
			else
			{
				base.Dispatcher.BeginInvoke(new Action(RunAction11));
			}
		}
	}

	private void GoToProfilesButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = BoosterX.Core.NavigationService.GetInstance().UpdateUi2();
		if (mainWindow != null)
		{
			mainWindow.BackUpButton.IsChecked = true;
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<BackUpPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private bool Validate3()
	{
		return ApplyButton.IsEnabled = false;
	}

	private void RunAction10()
	{
		ApplyButton.IsEnabled = base.IsLoaded && _state != null && !_isEnabled7 && !_isEnabled8 && !_isEnabled9 && !_isEnabled3 && !_isEnabled10 && Validate2();
	}

	private void RunAction11()
	{
		OptimalFastButton.IsChecked = false;
		AdvancedFastButton.IsChecked = false;
		HardcoreFastButton.IsChecked = false;
		HundredFastButton.IsChecked = false;
	}
}
