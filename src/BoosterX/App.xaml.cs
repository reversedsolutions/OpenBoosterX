using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.Windows.Shell;
using BoosterX.Modules.ExpApplying;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.Tweaking;
using PIManagerX;

namespace BoosterX;

public sealed partial class App : Application
{
	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private ProtocolService _protocolService;

	private bool _isEnabled4;

	private Window _window;

	private bool _isEnabled5;

	static App()
	{
		BoosterXAssemblyResolver.Register(typeof(App).Assembly);
		FrameworkElement.FocusVisualStyleProperty.OverrideMetadata(typeof(Control), new FrameworkPropertyMetadata(null));
		ApplyDependencyProperty(ToolTipService.InitialShowDelayProperty);
		ApplyDependencyProperty(ToolTipService.BetweenShowDelayProperty);
		EventManager.RegisterClassHandler(typeof(FrameworkElement), ToolTipService.ToolTipOpeningEvent, new ToolTipEventHandler(RunAction));
		EventManager.RegisterClassHandler(typeof(FrameworkContentElement), ToolTipService.ToolTipOpeningEvent, new ToolTipEventHandler(RunAction));
	}

	public App()
	{
		AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
	}

	internal bool Validate()
	{
		return _protocolService?.Validate() ?? false;
	}

	private static void ApplyDependencyProperty(DependencyProperty dependencyProperty)
	{
		dependencyProperty.AddOwner(typeof(FrameworkElement), new FrameworkPropertyMetadata(50, null, Compute));
		dependencyProperty.AddOwner(typeof(FrameworkContentElement), new FrameworkPropertyMetadata(50, null, Compute));
	}

	private static object Compute(DependencyObject dependencyObject, object target)
	{
		return 50;
	}

	private static void RunAction(object value, ToolTipEventArgs e)
	{
		object toolTip = ToolTipService.GetToolTip((DependencyObject)value);
		object obj = ((toolTip is ToolTip toolTip2) ? toolTip2.Content : toolTip);
		if (obj == null || (obj is string value2 && string.IsNullOrWhiteSpace(value2)))
		{
			e.Handled = true;
		}
	}

	private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		if (!e.IsTerminating)
		{
			AppLogger.LogError(e.ExceptionObject.ToString());
		}
	}

	private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		AppLogger.LogError(e.Exception);
		e.Handled = true;
	}

	private async void Application_Startup(object sender, StartupEventArgs e)
	{
		try
		{
			bool flag = ProtocolHelper.Validate(e.Args);
			if (flag)
			{
				_isEnabled3 = true;
				if (!ProtocolHelper.TryGetValue(e.Args, out var _))
				{
					AppLogger.Warn("[Protocol] Rejected an invalid URI invocation.");
					Application.Current.Shutdown(2);
					return;
				}
			}
			if (e.Args.Any((string value7) => string.Equals(value7, "-AmdStartupApply", StringComparison.OrdinalIgnoreCase)))
			{
				_isEnabled4 = true;
				if (AmdStartupHelper.Matches(e.Args))
				{
					await AmdStartupHelper.ResolveDisabledModeManagerAsync(CancellationToken.None);
				}
				Application.Current.Shutdown();
			}
			else if (UpdaterService.Matches(e.Args))
			{
				_isEnabled2 = true;
				await UpdaterService.UpdateAsync(e.Args[1]);
				Application.Current.Shutdown();
			}
			else
			{
				if (MatchesString(e.Args))
				{
					return;
				}
				bool flag2;
				if (flag2 = Matches(e.Args, flag))
				{
					flag2 = !(await ShowDialogAsync(flag ? e.Args[1] : null));
				}
				if (flag2)
				{
					return;
				}
				AddEntry();
				LocalizationManager.GetInstance().RunAction();
				DisabledDevicesService.RunAction();
				ClientConfigManifestService.GetInstance().RunAction2();
				ClientConfigManifestService.GetInstance().Subscribe(UpdateUi);
				LocalizationManager.GetInstance().Subscribe(ApplyCultureInfo);
				CpuPerformanceStackService4.RunAction();
				if (AmdPboRecoveryHelper.ResolveAmdPboRecoveryResult(null, null, null) == (AmdPboRecoveryResult)1)
				{
					ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("AmdPboQualificationInterrupted"), LocalizationService.GetString("AmdPboQualificationTitle"));
				}
				AmdPboRuntimeRecoveryHelper.ResolveAmdPboRuntimeRecoveryResult(null, null, null, null, SuspendResumeMode.Unknown, null);
				await AmdCoFirstWriteService.FormatTextAsync(null, null, null);
				await AmdCoAllCoreQualificationService.FormatTextAsync(MarkerHelper.CreateMarkerService2(), null, null);
				AmdCoSessionService.ApplyCoRuntimeSessionService(null, null);
				AppLogger.Info($"[AmdRuntime] build={typeof(App).Assembly.GetName().Version}; mvid={typeof(App).Assembly.ManifestModule.ModuleVersionId}; developer_build={AmdPboHardwareQualificationService.Validate()}; exe={Process.GetCurrentProcess().MainModule?.FileName}; process={Process.GetCurrentProcess().Id}; boot={AmdPboRecoveryHelper.QueryWmi()}; parameter_writes=0");
				AmdCpuStabilityHelper.ResolveAmdCpuStabilityResult(null, null, null);
				AmdAutoCoHelper.ResolveNotStartedMode(null, null, null);
				RunAction4();
				if (!AppSettings.Stored.GetEULAAccepted().GetValueOrDefault())
				{
					if (flag2 = _protocolService == null)
					{
						flag2 = !(await ShowDialogAsync(null));
					}
					if (!flag2)
					{
						AppLogger.Info("EULA not accepted");
						_window = new MainWindow();
						_window.Show();
					}
					return;
				}
				BackEndService.RunAction3();
				BackEndService.RunAction4();
				Task.Run(() => BoosterX.Modules.PcBenchmark.PcBenchmarkService.GetInstance().UpdateAsync());
				if (e.Args.Length != 0 && !flag)
				{
					if (string.Equals(e.Args[0], "-gamemodex", StringComparison.OrdinalIgnoreCase))
					{
						_window = new MainWindow(typeof(GameModeX));
						_window.Show();
						return;
					}
					if (!string.Equals(e.Args[0], "-disableav", StringComparison.OrdinalIgnoreCase))
					{
						SystemManagerService4.RunAction(e.Args[0]);
						Application.Current.Shutdown();
						return;
					}
					await Task.Delay(2000);
					ProcessUtilsHelper.LaunchProcess3("schtasks /Delete /TN \"BoosterXStartupTask\" /F");
					JsonTweakCustomRunService.RunAction15();
					AppSettings.Stored.SetDisableAV2(true);
					BackEndService.IsEnabled = true;
					if (await ShowDialogAsync(null))
					{
						_window = new MainWindow(typeof(ExpApplyingPage));
						_window.Show();
					}
				}
				else
				{
					_window = new MainWindow();
					_window.Show();
					ClientConfigManifestService.GetInstance().RunSynchronizedAsync();
					ClientConfigManifestService.GetInstance().RunAction();
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[App] Application_Startup failed during main window initialization", exception);
			Application.Current.Shutdown();
		}
	}

	private static bool Matches(string[] values, bool flag)
	{
		if (!flag && values.Length != 0)
		{
			if (string.Equals(values[0], "-gamemodex", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private async Task<bool> ShowDialogAsync(string value)
	{
		if (_protocolService != null)
		{
			return Validate();
		}
		_isEnabled3 = true;
		_protocolService = new ProtocolService(base.Dispatcher);
		if (_protocolService.Validate())
		{
			_isEnabled3 = false;
			if (value != null)
			{
				_protocolService.CancelOperation(value);
			}
			return true;
		}
		RunAction3();
		bool flag = await ProtocolService2.ValidateAsync(ProtocolService2.GetText(), value ?? "boosterx://", 5000, delegate(int value9)
		{
			BoosterXWin32.AllowSetForegroundWindow((uint)value9);
		});
		_protocolService.Dispose();
		_protocolService = null;
		if (!flag)
		{
			AddEntry();
			LocalizationManager.GetInstance().RunAction();
			MessageBox.Show(LocalizationService.GetString("ProtocolLinkDeliveryFailed"), "BoosterX", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		Application.Current.Shutdown((!flag) ? 2 : 0);
		return false;
	}

	private void UpdateUi()
	{
		base.Dispatcher.BeginInvoke((Action)async delegate
		{
			await TweaksResourceLoader.CleanupResourcesAsync2();
			InternetTestService.RunAction2();
			await SuggestedFixesHelper.UpdateAsync();
		});
	}

	private void ApplyCultureInfo(CultureInfo formatProvider)
	{
		ClientConfigManifestService.GetInstance().RunSynchronizedAsync();
	}

	private void OnExit(object sender, ExitEventArgs e)
	{
		_protocolService?.Dispose();
		_protocolService = null;
		if (!_isEnabled3)
		{
			ClientConfigManifestService.GetInstance().CleanupResources();
			AudioService3.CleanupResources();
			AmdRuntimeSessionSummaryHelper.RunAction();
			if (!_isEnabled4 && !_isEnabled && !_isEnabled2)
			{
				ApplicationShutdownService.RunAction();
			}
		}
	}

	private bool MatchesString(string[] values)
	{
		if (values.Length != 1)
		{
			return false;
		}
		bool flag = string.Equals(values[0], "-powerscheme", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(values[0], "-dualboot", StringComparison.OrdinalIgnoreCase);
		if (!flag && !flag2)
		{
			return false;
		}
		_isEnabled = true;
		RunAction2();
		Window window2 = (base.MainWindow = (_window = (flag ? ((ContextMenuSelectionWindow)new PowerSchemeScriptTitleService()) : ((ContextMenuSelectionWindow)new DualBootScriptTitleService()))));
		window2.Show();
		return true;
	}

	private void AddEntry()
	{
		base.Resources.MergedDictionaries.Add(new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/BoosterX;component/Resources/Dictionaries/ApplicationResources.xaml")
		});
		AddEntryString("ru-RU");
	}

	private void RunAction2()
	{
		string text = AppSettings.Stored.GetLanguage();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = CultureInfo.CurrentUICulture.Name;
		}
		try
		{
			AddEntryString(text);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to load lightweight localization " + text + ".", exception);
			AddEntryString("ru-RU");
		}
	}

	private void AddEntryString(string value)
	{
		string name = CultureInfo.GetCultureInfo(value).Name;
		base.Resources.MergedDictionaries.Add(new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/BoosterX;component/Resources/Dictionaries/Localization/" + name + ".xaml")
		});
	}

	private static void RunAction3()
	{
		string fileName = Process.GetCurrentProcess().MainModule.FileName;
		if (!string.Equals(AppSettings.Stored.GetLastLaunchLocation(), fileName, StringComparison.OrdinalIgnoreCase))
		{
			AppSettings.Stored.SetLastLaunchLocation(fileName);
		}
		ProtocolHelper.RunAction(fileName);
	}

	private static void RunAction4()
	{
		RunAction3();
		string fileName = Process.GetCurrentProcess().MainModule.FileName;
		try
		{
			ProcessHelper.RunActionString(fileName);
			MsconfigHelper.RunActionString(fileName);
			TaskmgrHelper.RunAction2();
			CleanmgrHelper.RunAction2();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to synchronize BoosterX context-menu launch paths.", exception);
		}
		LicenseManager.LicenseChecked += delegate
		{
			if (LicenseStateStore.IsProActive())
			{
				Task.Run((Action)PowershellHelper.RunAction2);
			}
		};
		Task.Run((Action)PowershellHelper.RunAction2);
	}

	private void OnProcessExit(object sender, EventArgs e)
	{
		if (!_isEnabled3)
		{
			AmdRuntimeSessionSummaryHelper.RunAction();
			if (!_isEnabled4 && !_isEnabled && !_isEnabled2)
			{
				ApplicationShutdownService.RunAction();
			}
		}
	}

	private void OnSessionEnding(object sender, SessionEndingCancelEventArgs e)
	{
		if (!_isEnabled3 && !_isEnabled4 && !_isEnabled && !_isEnabled2)
		{
			ApplicationShutdownService.RunAction();
		}
	}

}
