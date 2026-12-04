using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BoosterX.Modules.AppFeatures;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Fixes;
using BoosterX.Modules.MainPage;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.Settings;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.Audio;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.Modules.Tweaking.Modules.Backgroundprocesses;
using BoosterX.Modules.Tweaking.Modules.CleanUp;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Devices;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Mytweaks;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using BoosterX.Modules.Tweax;

namespace BoosterX.Core;

internal static class AutoUpdateHelper
{
	internal static readonly IReadOnlyDictionary<string, Type> _readOnlyDictionary = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
	{
		["home"] = typeof(MainPage),
		["settings"] = typeof(SettingsPage),
		["fixes"] = typeof(FixesPage),
		["apps"] = typeof(AppfeaturesPage),
		["benchmark"] = typeof(PcBenchmarkPage),
		["backup"] = typeof(BackUpPage),
		["ai"] = typeof(TweaxPage),
		["tweaking"] = typeof(TweakingPage),
		["tweaking/basic-settings"] = typeof(BasicSettings),
		["tweaking/power"] = typeof(PowerSettings),
		["tweaking/security"] = typeof(SecurityPage),
		["tweaking/customization"] = typeof(CustomizationPage),
		["tweaking/nvidia"] = typeof(NvidiaPage),
		["tweaking/debloat"] = typeof(DebloatPage),
		["tweaking/services"] = typeof(WinServices),
		["tweaking/services-manager"] = typeof(WinservicesmanagerPage),
		["tweaking/cleanup"] = typeof(CleanupPage),
		["tweaking/telemetry"] = typeof(TelemetryPage),
		["tweaking/registry"] = typeof(RegistryTweaksPage),
		["tweaking/autoruns"] = typeof(AutorunsPage),
		["tweaking/background-processes"] = typeof(BackgroundprocessesPage),
		["tweaking/interrupts"] = typeof(InterruptsPage),
		["tweaking/devices"] = typeof(DevicesPage),
		["tweaking/network-adapters"] = typeof(NetworkAdapterPage),
		["tweaking/audio"] = typeof(AudioPage),
		["tweaking/tasks"] = typeof(TasksPage),
		["tweaking/features"] = typeof(FeaturesPage),
		["tweaking/placebo"] = typeof(PlaceboPage),
		["tweaking/my-tweaks"] = typeof(MyTweaksPage)
	};

	private static readonly IReadOnlyDictionary<string, string> _readOnlyDictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["auto-update"] = "AutoUpdate",
		["slow-pc-mode"] = "SlowPCMode",
		["optimization-profiles"] = "ShowOptimizationProfiles",
		["full-descriptions"] = "AlwaysShowFullDescription",
		["group-services"] = "ShowGroupServices",
		["services-manager"] = "ShowServicesManagerPage",
		["affinity"] = "ShowAffinityPage",
		["nvidia-hard-mode"] = "NvidiaHardmode",
		["hidden-tweaks"] = "ShowHiddenTweaks2",
		["experimental-tweaks"] = "ShowExperimentalTweaks",
		["tweaker-mode"] = "TweakerMode4",
		["ifeo"] = "ShowIFEOPage",
		["metrics"] = "ShowMetrics",
		["ram-metrics"] = "ShowRAMMetrics",
		["disk-metrics"] = "ShowDISKMetrics",
		["drivers"] = "ForceEnableDrivers2",
		["welcome-todo"] = "ShowWelcomeTodoFirstSteps",
		["discord-rpc"] = "ShowDiscordRPC",
		["errors"] = "ShowErrors",
		["instant-apply"] = "InstantTweaksApply",
		["parental-control"] = "ParentalControlPin",
		["remove-boosterx"] = "RemoveBoosterX"
	};

	private static readonly IReadOnlyDictionary<string, string> _readOnlyDictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["store"] = "StoreX",
		["game-mode"] = "GMX",
		["processes"] = "ProcessX",
		["trusted-run"] = "Trusted Run",
		["internet-test"] = "InternetTest",
		["game-ready"] = "GameReadyX",
		["steam"] = "Steam",
		["bottleneck-checker"] = "BottleneckChecker",
		["cpu-performance"] = "CPU Performance Stack",
		["amd-pbo"] = "AMD PBO Tuner",
		["hardware-monitor"] = "Hardware Monitor",
		["context-menu"] = "Context Menu Editor",
		["msi-mode"] = "MSI Mode Tool",
		["ifeo"] = "IFEO Manager",
		["bios"] = "BIOS",
		["events"] = "EventX"
	};

	internal static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5Async(MainWindow mainWindow, BoosterXOptionKind2Entry boosterXOptionKind2Entry, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (boosterXOptionKind2Entry.GetBoosterXOptionKind2() == (BoosterXOptionKind2)0)
		{
			return (BoosterXOptionKind5)0;
		}
		if (!mainWindow.Validate2())
		{
			return (BoosterXOptionKind5)2;
		}
		switch (boosterXOptionKind2Entry.GetBoosterXOptionKind2())
		{
		default:
			return (BoosterXOptionKind5)1;
		case (BoosterXOptionKind2)1:
			if (!boosterXOptionKind2Entry.GetText().StartsWith("apps/", StringComparison.OrdinalIgnoreCase))
			{
				if (!_readOnlyDictionary.TryGetValue(boosterXOptionKind2Entry.GetText(), out var value))
				{
					return (BoosterXOptionKind5)1;
				}
				Page page = ((!boosterXOptionKind2Entry.GetText().StartsWith("tweaking/", StringComparison.OrdinalIgnoreCase)) ? (await ResolvePageAsync(mainWindow, value, NavigationService.GetInstance().GetFrame(), cancellationToken, null)) : (await ResolvePageAsyncMainWindow(mainWindow, value, cancellationToken)));
				return (page == null) ? ((BoosterXOptionKind5)2) : ((BoosterXOptionKind5)0);
			}
			return await ResolveBoosterXOptionKind5Async4(mainWindow, boosterXOptionKind2Entry.GetText().Substring(5), cancellationToken);
		case (BoosterXOptionKind2)3:
			return await ResolveBoosterXOptionKind5AsyncMainWindow(mainWindow, boosterXOptionKind2Entry.GetText(), cancellationToken);
		case (BoosterXOptionKind2)2:
			return await ResolveBoosterXOptionKind5Async2(mainWindow, Guid.Parse(boosterXOptionKind2Entry.GetText()), cancellationToken);
		case (BoosterXOptionKind2)4:
			return await ResolveBoosterXOptionKind5Async3(mainWindow, boosterXOptionKind2Entry.GetText(), cancellationToken);
		}
	}

	private static async Task<Page> ResolvePageAsync(MainWindow mainWindow, Type type, Frame frame, CancellationToken cancellationToken, Func<bool> selector)
	{
		if (!ClientConfigManifestService.GetInstance().IsValidType(type))
		{
			return null;
		}
		object state = frame.Content;
		await NavigationService.GetInstance().NavigateToViewAsync(type, frame, flag2: false, cancellationToken, () => mainWindow.Validate2() && frame.Content == state && (selector?.Invoke() ?? true));
		cancellationToken.ThrowIfCancellationRequested();
		if (frame.Content?.GetType() != type)
		{
			return null;
		}
		Page page = (Page)frame.Content;
		if (!(await CancellationTokenHelper2.ValidateAsync(() => page.IsLoaded, cancellationToken, 20000)))
		{
			return null;
		}
		TweakingPage tweakingPage = page as TweakingPage;
		if (tweakingPage != null)
		{
			if (BackEndService.IsEnabled20)
			{
				return page;
			}
			if (!(await CancellationTokenHelper2.ValidateAsync(() => tweakingPage.IsEnabled, cancellationToken, 20000)))
			{
				return null;
			}
		}
		ApplyPage(page, cancellationToken);
		return page;
	}

	private static async Task<Page> ResolvePageAsyncMainWindow(MainWindow mainWindow, Type type, CancellationToken cancellationToken)
	{
		TweakingPage tweakingPage = (await ResolvePageAsync(mainWindow, typeof(TweakingPage), NavigationService.GetInstance().GetFrame(), cancellationToken, null)) as TweakingPage;
		if (tweakingPage == null || BackEndService.IsEnabled20)
		{
			return null;
		}
		if (!(await CancellationTokenHelper2.ValidateAsync(() => tweakingPage.IsEnabled && NavigationService.GetInstance().GetFrame3().Content != null, cancellationToken, 20000)))
		{
			return null;
		}
		ApplyPage(tweakingPage, cancellationToken);
		if (!tweakingPage.IsValidType(type))
		{
			return null;
		}
		return await ResolvePageAsync(mainWindow, type, NavigationService.GetInstance().GetFrame3(), cancellationToken, () => tweakingPage.IsValidType(type));
	}

	private static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5AsyncMainWindow(MainWindow mainWindow, string text, CancellationToken cancellationToken)
	{
		Page page = await ResolvePageAsync(mainWindow, typeof(SettingsPage), NavigationService.GetInstance().GetFrame(), cancellationToken, null);
		if (!(page?.DataContext is SettingsViewModel settingsViewModel))
		{
			return (BoosterXOptionKind5)2;
		}
		string value;
		string text2 = (_readOnlyDictionary2.TryGetValue(text, out value) ? value : text);
		NameRawModel2[] array = settingsViewModel.SettingsVMs.Where((NameRawModel2 nameRawModel225) => string.Equals(nameRawModel225.NameRaw, text2, StringComparison.OrdinalIgnoreCase) || string.Equals(nameRawModel225.Identifier, text2, StringComparison.OrdinalIgnoreCase)).ToArray();
		if (array.Length != 1)
		{
			return (BoosterXOptionKind5)1;
		}
		NameRawModel2 nameRawModel226 = array[0];
		if (!ClientConfigManifestService.GetInstance().Validate("setting", nameRawModel226.NameRaw))
		{
			return (BoosterXOptionKind5)2;
		}
		settingsViewModel.SelectedCategoryKey = nameRawModel226.GroupKey;
		return await ResolveBoosterXOptionKind5AsyncPage(page, nameRawModel226, cancellationToken);
	}

	private static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5Async2(MainWindow mainWindow, Guid id, CancellationToken cancellationToken)
	{
		List<(Type, IsEditableDto)> list = new List<(Type, IsEditableDto)>();
		foreach (TweaksResourceLoader.DataContextItem dataContextItem in TweaksResourceLoader.List2)
		{
			List<IsEditableDto> list2 = ClientConfigManifestService.GetInstance().Compute<List<IsEditableDto>>(dataContextItem.JsonPath);
			if (list2 != null)
			{
				list.AddRange(list2.Where((IsEditableDto isEditableDto21) => isEditableDto21.Id == id).Select((IsEditableDto isEditableDto8) => (dataContextItem.Type, isEditableDto8)));
			}
		}
		if (list.Count != 1)
		{
			return (BoosterXOptionKind5)1;
		}
		(Type, IsEditableDto) tuple = list[0];
		if (!ClientConfigManifestService.GetInstance().Validate("json-tweak", id.ToString("D")) || !TweakingModeControllerService.GetInstance().IsValidIsEditableDto(tuple.Item2))
		{
			return (BoosterXOptionKind5)2;
		}
		Page page = await ResolvePageAsyncMainWindow(mainWindow, tuple.Item1, cancellationToken);
		if (page == null)
		{
			return (BoosterXOptionKind5)2;
		}
		Task<ObservableCollection<NameBModel>> task = TweaksResourceLoader.UpdateUiAsync(tuple.Item1, flag: false);
		if (!(await CancellationTokenHelper2.ValidateAsync(() => task.IsCompleted, cancellationToken, 20000)))
		{
			return (BoosterXOptionKind5)2;
		}
		ObservableCollection<NameBModel> obj = await task;
		ApplyPage(page, cancellationToken);
		NameBModel[] array = obj?.Where((NameBModel nameBModel23) => nameBModel23.GetGuid() == id).ToArray();
		if (array == null || array.Length != 1)
		{
			return (BoosterXOptionKind5)2;
		}
		NameBModel nameBModel24 = array[0];
		if (nameBModel24.ModeVisibility != 0 || nameBModel24.IsEnabled3)
		{
			return (BoosterXOptionKind5)2;
		}
		return await ResolveBoosterXOptionKind5AsyncPage(page, nameBModel24, cancellationToken);
	}

	private static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5Async3(MainWindow mainWindow, string text, CancellationToken cancellationToken)
	{
		Page page = await ResolvePageAsync(mainWindow, typeof(FixesPage), NavigationService.GetInstance().GetFrame(), cancellationToken, null);
		if (page == null)
		{
			return (BoosterXOptionKind5)2;
		}
		if (!(await CancellationTokenHelper2.ValidateAsync(() => page.DataContext is FixesViewModel, cancellationToken, 20000)))
		{
			return (BoosterXOptionKind5)2;
		}
		FixesViewModel fixesViewModel = (FixesViewModel)page.DataContext;
		Task task = fixesViewModel.RunSynchronizedAsync();
		if (!(await CancellationTokenHelper2.ValidateAsync(() => task.IsCompleted, cancellationToken, 20000)))
		{
			return (BoosterXOptionKind5)2;
		}
		await task;
		ApplyPage(page, cancellationToken);
		NameEngModel[] array = fixesViewModel.ProblemsAll.Where((NameEngModel nameEngModel17) => string.Equals(nameEngModel17.LinkId, text, StringComparison.OrdinalIgnoreCase)).ToArray();
		if (array.Length != 1)
		{
			return (BoosterXOptionKind5)1;
		}
		fixesViewModel.RunAction2();
		return await ResolveBoosterXOptionKind5AsyncPage(page, array[0], cancellationToken);
	}

	private static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5Async4(MainWindow mainWindow, string text, CancellationToken cancellationToken)
	{
		if (!_readOnlyDictionary3.TryGetValue(text, out var text2))
		{
			return (BoosterXOptionKind5)1;
		}
		Page page = await ResolvePageAsync(mainWindow, typeof(AppfeaturesPage), NavigationService.GetInstance().GetFrame(), cancellationToken, null);
		if (!(page?.DataContext is InternetTestService.AppFeatureVMsItem appFeatureVMsItem))
		{
			return (BoosterXOptionKind5)2;
		}
		IsPolicyEnabledModel isPolicyEnabledModel = appFeatureVMsItem.AppFeatureVMs.FirstOrDefault((IsPolicyEnabledModel isPolicyEnable27) => isPolicyEnable27.Text == text2);
		if (isPolicyEnabledModel != null && isPolicyEnabledModel.IsPolicyEnabled)
		{
			RelayCommand navigateTo = isPolicyEnabledModel.NavigateTo;
			if (navigateTo != null && navigateTo.CanExecute(null))
			{
				ApplyPage(page, cancellationToken);
				isPolicyEnabledModel.NavigateTo.Execute(null);
				return (BoosterXOptionKind5)0;
			}
		}
		return (BoosterXOptionKind5)2;
	}

	private static async Task<BoosterXOptionKind5> ResolveBoosterXOptionKind5AsyncPage(Page page, object target, CancellationToken cancellationToken)
	{
		ApplyPage(page, cancellationToken);
		return (!(await CancellationTokenHelper2.UpdateUiAsync(page, target, cancellationToken))) ? ((BoosterXOptionKind5)2) : ((BoosterXOptionKind5)0);
	}

	private static void ApplyPage(Page page, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!page.IsLoaded || !(Window.GetWindow(page) is MainWindow mainWindow) || !mainWindow.Validate2())
		{
			throw new OperationCanceledException("The navigation context is no longer available.");
		}
	}
}
