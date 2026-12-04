using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using DiskDetector;
using DiskDetector.Models;
using Microsoft.Win32;

namespace BoosterX.Core;

public static class BackEndService
{
	public delegate void EventCallback();

	public delegate void EventCallback2();

	[CompilerGenerated]
	internal sealed class LocalClosure
	{
		public HashSet<IBoosterXService4> _set;

		public HashSet<IBoosterXService4> _set2;

		public HashSet<IBoosterXService4> _set3;

		public Page Page;

		internal void AddEntry(TweakQueueManager.RequiresProEntry requiresProEnt12)
		{
			if (WinFeaturesService2.Validate() && BackEndService.ContainsItem(requiresProEnt12.GetBoosterXService4(), requiresProEnt12.GetValue()))
			{
				lock (_set)
				{
					_set.Add(requiresProEnt12.GetBoosterXService4());
				}
				RunActionString("FeaturesServicingBusy", (ProcessOption)1);
			}
			else
			{
				if (IsValidRequiresProEntry(requiresProEnt12))
				{
					return;
				}
				IBoosterXService4 boosterXService = requiresProEnt12.GetBoosterXService4();
				if (!(boosterXService is ServiceNameModel2) && !(boosterXService is BackgroundServiceDeleteTweakService))
				{
					lock (_set2)
					{
						_set2.Add(requiresProEnt12.GetBoosterXService4());
					}
				}
			}
		}

		internal bool ContainsItem(TweakQueueManager.RequiresProEntry requiresProEnt13)
		{
			if (requiresProEnt13.GetFlag())
			{
				return !_set3.Contains(requiresProEnt13.GetBoosterXService4());
			}
			return false;
		}

		internal async Task CleanupResourcesAsync()
		{
			using (AppLogger.LogErrorString("ExpertApply.NvidiaApply"))
			{
				object dataContext = Page.DataContext;
				if (dataContext is NVIDIAPageVMService nVIDIAPageVMService)
				{
					await nVIDIAPageVMService.UpdateAsync5();
					nVIDIAPageVMService.EditCount = 0;
					TweakQueueManager.GetInstance().RemoveEntry2<CustomNameModel>();
				}
			}
		}

		internal bool ContainsItemRequiresProEntry(TweakQueueManager.RequiresProEntry requiresProEnt15)
		{
			if (!_set.Contains(requiresProEnt15.GetBoosterXService4()))
			{
				if (requiresProEnt15.GetBoosterXService4() is JsonTweakService jsonTweakService)
				{
					return jsonTweakService.GetText2() == null;
				}
				return true;
			}
			return false;
		}

		internal bool ContainsItem2(TweakQueueManager.RequiresProEntry requiresProEnt16)
		{
			return !_set.Contains(requiresProEnt16.GetBoosterXService4());
		}
	}

	internal readonly struct TotalEntry
	{
		private readonly int _number;

		public int Total { get; }

		public TotalEntry(int value, int count)
		{
			Total = value;
			_number = count;
		}

		public int GetNumber()
		{
			return _number;
		}
	}

	public delegate void EventCallback3();

	private static bool _isEnabled = false;

	public static bool IsEnabled = false;

	public static bool IsEnabled2 = false;

	public static string Text = string.Empty;

	public static bool IsEnabled3 = false;

	public static List<string> List = new List<string>();

	public static List<string> List2 = new List<string>();

	public static string Text2 = string.Empty;

	public static List<string> List3 = new List<string>();

	public static string Text3 = string.Empty;

	public static bool IsEnabled4 = false;

	public static bool IsEnabled5 = false;

	public static bool IsEnabled6 = false;

	public static bool IsEnabled7 = false;

	public static bool IsEnabled8 = true;

	public static bool IsEnabled9 = true;

	public static bool IsEnabled10 = false;

	public static bool IsEnabled11 = false;

	public static bool IsEnabled12 = false;

	public static bool IsEnabled13 = false;

	public static bool IsEnabled14 = false;

	public static bool IsEnabled15 = false;

	public static bool IsEnabled16 = false;

	public static bool IsEnabled17 = false;

	public static bool IsEnabled18 = false;

	public static string Text4 = string.Empty;

	public static string Text5 = string.Empty;

	public static bool IsEnabled19 = false;

	public static bool IsEnabled20 = false;

	public static bool IsEnabled21 = false;

	public static int Count = 0;

	private static EventCallback _eventCallback;

	private static readonly ConcurrentQueue<(string, ProcessOption)> _queue = new ConcurrentQueue<(string, ProcessOption)>();

	private static int _count;

	public static int Count2 = 0;

	public static int Count3 = 0;

	public static double Amount = 0.0;

	public static bool IsEnabled22 = false;

	public static bool IsEnabled23 = false;

	private static EventCallback3 _eventCallback3;

	private static EventCallback2 _eventCallback2;

	private static readonly object _syncRoot = new object();

	private static Task<double> _task;

	public static int Count4 = 0;

	private static bool _isEnabled2 = false;

	public static bool IsEnabled24 = false;

	private static bool _isEnabled3;

	public static ObservableCollection<OptCurrentModel> Items = new ObservableCollection<OptCurrentModel>();

	public static object State = new object();

	public static List<string> List4 = new List<string>();

	public static object State2 = new object();

	public static List<string> List5 = new List<string>();

	public static List<string> List6 = new List<string>();

	private static readonly DictionaryManager _dictionaryManager = new DictionaryManager(List6);

	public static bool Validate()
	{
		return Validate2();
	}

	public static void RunAction(bool enabled)
	{
		if (!_isEnabled)
		{
			RunAction2();
		}
		_isEnabled = enabled;
	}

	private static bool Validate2()
	{
		if (!_isEnabled)
		{
			return TweakQueueManager.GetInstance().Validate3();
		}
		return true;
	}

	private static void RunAction2()
	{
	}

	public static void RunAction3()
	{
		InitalDataAndThingsToDoAsync().ApplyTask(flag: false);
	}

	private static async Task InitalDataAndThingsToDoAsync()
	{
		try
		{
			await Task.Run(delegate
			{
				ConfigureStoredSets();
				Text4 = Environment.UserName;
				IsEnabled4 = WmiQueryHelper7.ContainsItem();
				IsEnabled5 = WmiQueryHelper7.ContainsItem2();
				IsEnabled7 = WmiQueryHelper7.Validate6();
				IsEnabled6 = WmiQueryHelper7.Validate3();
				IsEnabled8 = WmiQueryHelper7.Validate4();
				IsEnabled10 = WmiQueryHelper7.Validate5();
				IsEnabled11 = GetIsDriveSSD();
				IsEnabled19 = WmiQueryService.QueryWmi();
				IsEnabled12 = WmiQueryHelper7.Validate2();
				IsEnabled13 = SvchostService.CreateBoolean("ucpd");
				IsEnabled9 = !IsEnabled8 && !IsEnabled19;
				BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.RunAction();
				SystemManagerHelper11.RunAction();
				IsEnabled18 = true;
				LicenseManager.StartCheckAsync();
				if (AppSettings.Stored.GetShowDiscordRPC().GetValueOrDefault())
				{
					BoostingFPSService.CleanupResources();
				}
				RuntimeIntegrityGuard.Start();
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("BackEnd.InitalDataAndThingsToDoAsync failed", exception);
		}
	}

	private static bool GetIsDriveSSD()
	{
		try
		{
			return Detector.DetectFixedDrive("C").HardwareType == HardwareType.Ssd;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("GetIsDriveSSD failed, defaulting to true", exception);
			return true;
		}
	}

	public static void RunAction4()
	{
		SecurityChecksAsync().ApplyTask(flag: false);
	}

	private static async Task SecurityChecksAsync()
	{
		try
		{
			await Task.Run(delegate
			{
				if (!SignatureService.VerifyExecutableSignature(Process.GetCurrentProcess().MainModule.FileName))
				{
					AppLogger.Error("System.InvalidOperationException\r\n   SkiaSharp.SkiaSharpVersion.CheckNativeLibraryCompatible(System.Version, System.Version, Boolean)\r\n   SkiaSharp.SKObject..cctor()\r\n");
					Environment.Exit(0);
				}
				else
				{
					CheckForDeobfuscator();
				}
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackEnd] SecurityChecksAsync failed during security validation", exception);
		}
	}

	public static async Task UpdateAsync()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!IsEnabled18)
		{
			if (stopwatch.Elapsed >= TimeSpan.FromSeconds(30.0))
			{
				throw new System.TimeoutException("Hardware initialization did not complete within 30 seconds.");
			}
			await Task.Delay(20).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static void ConfigureStoredSets()
	{
		try
		{
			if (!AppSettings.Stored.GetShowMetrics().GetValueOrDefault())
			{
				AppSettings.Stored.SetShowMetrics(false);
			}
			if (AppSettings.Stored.GetShowServicesPage() == false)
			{
				AppSettings.Stored.SetShowMetrics(true);
			}
			if (!AppSettings.Stored.GetHideManualServices().HasValue)
			{
				AppSettings.Stored.SetHideManualServices(true);
			}
			if (!AppSettings.Stored.GetShowOptimizationProfiles().HasValue)
			{
				AppSettings.Stored.SetShowOptimizationProfiles(false);
			}
			RunAction5();
			if (AppSettings.Stored.GetShowAffinityPage() != false && !AppSettings.Stored.GetShowAffinityPage().GetValueOrDefault())
			{
				AppSettings.Stored.SetShowAffinityPage(WmiQueryHelper7.Validate4());
			}
			if (!AppSettings.Stored.GetILTCount().HasValue || AppSettings.Stored.GetILTCount() <= 10)
			{
				AppSettings.Stored.SetILTCount(10);
			}
			if (!AppSettings.Stored.GetILTChoosenArea().HasValue || AppSettings.Stored.GetILTChoosenArea() == 0 || AppSettings.Stored.GetILTChoosenArea() > 2)
			{
				AppSettings.Stored.SetILTChoosenArea(0);
			}
			if (AppSettings.Stored.GetShowDiscordRPC() != false)
			{
				AppSettings.Stored.SetShowDiscordRPC(true);
			}
			if (!AppSettings.Stored.GetSlowPCMode().HasValue && Environment.ProcessorCount <= 2)
			{
				AppSettings.Stored.SetSlowPCMode(true);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackEnd] ConfigureStoredSets failed to load stored settings configuration", exception);
		}
	}

	private static void RunAction5()
	{
		if (!AppSettings.Stored.GetHistoryCaptureWindows().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureWindows(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureWindowsUpdates().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureWindowsUpdates(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureHardware().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureHardware(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureDrivers().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureDrivers(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureDeviceManagerMsi().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureDeviceManagerMsi(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureMonitors().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureMonitors(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureInstalledPrograms().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureInstalledPrograms(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureRunningProcesses().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureRunningProcesses(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureMemory().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureMemory(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureRunningServices().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureRunningServices(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureGames().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureGames(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureAutoruns().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureAutoruns(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureMyTweaks().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureMyTweaks(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureBackgroundActivity().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureBackgroundActivity(true);
		}
		if (!AppSettings.Stored.GetHistoryCaptureBiosSettings().HasValue)
		{
			AppSettings.Stored.SetHistoryCaptureBiosSettings(false);
		}
	}

	public static void CheckForDeobfuscator()
	{
		try
		{
			if (Process.GetProcesses().ToList().Any((Process process47) => process47.ProcessName.ToLower().StartsWith("dnspy") || process47.ProcessName.ToLower().StartsWith("ilspy") || process47.ProcessName.ToLower().StartsWith("dotpeek") || process47.ProcessName.ToLower().StartsWith("ida")))
			{
				Environment.Exit(0);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackEnd] CheckForDeobfuscator failed - anti-debug security check", exception);
		}
	}

	public static void Expertsetsadd(string value)
	{
		try
		{
			if (!List6.Contains(value))
			{
				List6.Add(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackEnd] Expertsetsadd failed to add tweak to manual tweaks list", exception);
		}
	}

	public static void Expertsetsdelete(string value)
	{
		try
		{
			List6.Remove(value);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackEnd] Expertsetsdelete failed to remove tweak from manual tweaks list", exception);
		}
	}

	public static void Subscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void Unsubscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void RunActionString(string value, ProcessOption processOption)
	{
		_queue.Enqueue((value, processOption));
		UpdateUi();
	}

	private static void UpdateUi()
	{
		if (Interlocked.Exchange(ref _count, 1) == 0)
		{
			Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(AddEntry));
		}
	}

	private static void AddEntry()
	{
		bool flag = false;
		(string, ProcessOption) result;
		while (_queue.TryDequeue(out result))
		{
			ObservableCollection<OptCurrentModel> items = Items;
			OptCurrentModel optCurrentModel = new OptCurrentModel();
			string optCurrent;
			if (result.Item2 != (ProcessOption)1)
			{
				(optCurrent, _) = result;
			}
			else
			{
				optCurrent = LocalizationService.GetString(result.Item1);
			}
			optCurrentModel.OptCurrent = optCurrent;
			optCurrentModel.IsFinished = false;
			items.Add(optCurrentModel);
			flag = true;
		}
		if (flag)
		{
			_eventCallback?.Invoke();
		}
		Interlocked.Exchange(ref _count, 0);
		if (!_queue.IsEmpty)
		{
			UpdateUi();
		}
	}

	private static async Task UpdateUiAsync()
	{
		await Application.Current.Dispatcher.InvokeAsync(AddEntry, DispatcherPriority.Background);
	}

	public static void SubscribeEventCallback3(EventCallback3 eventCallback3)
	{
		EventCallback3 eventCallback4 = _eventCallback3;
		EventCallback3 eventCallback5;
		do
		{
			eventCallback5 = eventCallback4;
			EventCallback3 value = (EventCallback3)Delegate.Combine(eventCallback5, eventCallback3);
			eventCallback4 = Interlocked.CompareExchange(ref _eventCallback3, value, eventCallback5);
		}
		while ((object)eventCallback4 != eventCallback5);
	}

	public static void UnsubscribeEventCallback3(EventCallback3 eventCallback3)
	{
		EventCallback3 eventCallback4 = _eventCallback3;
		EventCallback3 eventCallback5;
		do
		{
			eventCallback5 = eventCallback4;
			EventCallback3 value = (EventCallback3)Delegate.Remove(eventCallback5, eventCallback3);
			eventCallback4 = Interlocked.CompareExchange(ref _eventCallback3, value, eventCallback5);
		}
		while ((object)eventCallback4 != eventCallback5);
	}

	public static void SubscribeEventCallback2(EventCallback2 eventCallback2)
	{
		EventCallback2 eventCallback3 = _eventCallback2;
		EventCallback2 eventCallback4;
		do
		{
			eventCallback4 = eventCallback3;
			EventCallback2 value = (EventCallback2)Delegate.Combine(eventCallback4, eventCallback2);
			eventCallback3 = Interlocked.CompareExchange(ref _eventCallback2, value, eventCallback4);
		}
		while ((object)eventCallback3 != eventCallback4);
	}

	public static void UnsubscribeEventCallback2(EventCallback2 eventCallback2)
	{
		EventCallback2 eventCallback3 = _eventCallback2;
		EventCallback2 eventCallback4;
		do
		{
			eventCallback4 = eventCallback3;
			EventCallback2 value = (EventCallback2)Delegate.Remove(eventCallback4, eventCallback2);
			eventCallback3 = Interlocked.CompareExchange(ref _eventCallback2, value, eventCallback4);
		}
		while ((object)eventCallback3 != eventCallback4);
	}

	public static void RunAction6()
	{
		GetDoubleAsync().RunAction(flag: false);
	}

	internal static Task<double> GetDoubleAsync()
	{
		lock (_syncRoot)
		{
			if (_task != null && !_task.IsCompleted)
			{
				return _task;
			}
			IsEnabled22 = true;
			_task = Task.Run(async delegate
			{
				await CleanupResourcesAsync().ConfigureAwait(continueOnCapturedContext: false);
				return Amount;
			});
			return _task;
		}
	}

	private static async Task CleanupResourcesAsync()
	{
		using (AppLogger.LogErrorString("Analysis.OptimizationLevel"))
		{
			try
			{
				await UpdateAsync().ConfigureAwait(continueOnCapturedContext: false);
				await UpdateUiAsyncAction(delegate
				{
					_eventCallback2?.Invoke();
				});
				Amount = 0.0;
				Count2 = 0;
				Count3 = 0;
				Task<TotalEntry> task = Task.Run((Func<Task<TotalEntry>>)GetTotalEntryAsync);
				Task<TotalEntry> task2 = Task.Run((Func<Task<TotalEntry>>)GetTotalEntryAsync2);
				Task<TotalEntry> task3 = Task.Run((Func<TotalEntry>)ReadRegistryValue);
				TotalEntry totalEntry = GetTotalEntry();
				TotalEntry totalEntry2 = GetTotalEntry2();
				TotalEntry totalEntry3 = ConfigureWindowsService();
				await Task.WhenAll<TotalEntry>(task, task2, task3).ConfigureAwait(continueOnCapturedContext: false);
				TotalEntry[] obj = new TotalEntry[6] { task.Result, totalEntry, totalEntry2, totalEntry3, task2.Result, task3.Result };
				int num = 0;
				int num2 = 0;
				TotalEntry[] array = obj;
				for (int i = 0; i < array.Length; i++)
				{
					TotalEntry totalEntry4 = array[i];
					num += totalEntry4.Total;
					num2 += totalEntry4.GetNumber();
				}
				Amount = ((num > 0) ? ((double)num2 / (double)num * 100.0) : 0.0);
				Count2 = num;
				Count3 = num2;
			}
			finally
			{
				IsEnabled22 = false;
				await UpdateUiAsyncAction(delegate
				{
					_eventCallback3?.Invoke();
				});
			}
		}
	}

	private static async Task UpdateUiAsyncAction(Action callback)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || dispatcher.CheckAccess())
		{
			callback();
		}
		else
		{
			await dispatcher.InvokeAsync(callback);
		}
	}

	private static async Task<TotalEntry> GetTotalEntryAsync()
	{
		using (AppLogger.LogErrorString("Analysis.JsonTweaks"))
		{
			try
			{
				List<JsonTweakModel> obj = await TweaksResourceLoader.RunSynchronizedAsync2().ConfigureAwait(continueOnCapturedContext: false);
				int num = 0;
				int num2 = 0;
				foreach (JsonTweakModel item in obj)
				{
					if (item.ContainsItem())
					{
						num += item.CalculateValue();
						if (item.FormatText(enabled: false) == "BEST")
						{
							num2 += item.CalculateValue();
						}
					}
				}
				return new TotalEntry(num, num2);
			}
			catch (Exception exception)
			{
				AppLogger.LogError(exception);
				return new TotalEntry(0, 0);
			}
		}
	}

	private static TotalEntry GetTotalEntry()
	{
		using (AppLogger.LogErrorString("Analysis.Power"))
		{
			int count = (RegistryHelper2.ReadRegistryValue3() ? 5 : 0);
			return new TotalEntry(5, count);
		}
	}

	private static TotalEntry GetTotalEntry2()
	{
		using (AppLogger.LogErrorString("Analysis.Apps"))
		{
			try
			{
				string[] directories = Directory.GetDirectories("C:\\Program Files\\WindowsApps");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				foreach (string text in BoosterXService.List11)
				{
					num3++;
					num += 2;
					if (!directories.Any((string value24) => value24.ToString().ToLower().StartsWith(text.ToLower())))
					{
						num4++;
						num2 += 2;
					}
				}
				return new TotalEntry(num, num2);
			}
			catch
			{
				return new TotalEntry(0, 0);
			}
		}
	}

	private static TotalEntry ConfigureWindowsService()
	{
		using (AppLogger.LogErrorString("Analysis.Services"))
		{
			try
			{
				Dictionary<string, int> dictionary = (IsEnabled4 ? CoreItem17.Cache2 : CoreItem17.Cache);
				List<ServiceController> list = SvchostService.ConfigureWindowsService3();
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				foreach (ServiceController item in list)
				{
					num++;
					foreach (KeyValuePair<string, int> item2 in dictionary)
					{
						if (item.ServiceName.Equals(item2.Key, StringComparison.OrdinalIgnoreCase))
						{
							num3 += item2.Value;
							if (item.StartType == ServiceStartMode.Disabled)
							{
								num2++;
								num4 += item2.Value;
							}
						}
					}
				}
				return new TotalEntry(num3, num4);
			}
			catch
			{
				return new TotalEntry(0, 0);
			}
		}
	}

	private static async Task<TotalEntry> GetTotalEntryAsync2()
	{
		using (AppLogger.LogErrorString("Analysis.Devices"))
		{
			try
			{
				IReadOnlyList<ManufacturerModel2> items = await ReadOnlyListHelper.ResolveReadOnlyListAsync((BoosterXOptionKind12)0, flag: false).ConfigureAwait(continueOnCapturedContext: false);
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				ManufacturerModel2[] array = ManufacturerModelHelper.ResolveManufacturerModel2(items);
				foreach (ManufacturerModel2 manufacturerModel in array)
				{
					num++;
					if (!ManufacturerModelHelper.Matches(manufacturerModel))
					{
						num3++;
					}
				}
				KindModel6[] array2 = ManufacturerModelHelper.ResolveKindModel6(items);
				foreach (KindModel6 kindModel in array2)
				{
					num2++;
					if (kindModel.Devices.Length != 0 && kindModel.Devices.All((ManufacturerModel2 manufacturerMo51) => !ManufacturerModelHelper.Matches(manufacturerMo51)))
					{
						num3++;
					}
				}
				int value = num + num2;
				int count = num3;
				return new TotalEntry(value, count);
			}
			catch
			{
				return new TotalEntry(0, 0);
			}
		}
	}

	private static TotalEntry ReadRegistryValue()
	{
		using (AppLogger.LogErrorString("Analysis.Autoruns"))
		{
			int num = 0;
			int num2 = 0;
			foreach (RegistryKey item in DisabledDevicesService.List)
			{
				try
				{
					if (item == null)
					{
						continue;
					}
					bool flag = item.ToString().EndsWith("AutorunsDisabled", StringComparison.OrdinalIgnoreCase);
					string[] valueNames = item.GetValueNames();
					foreach (string text2 in valueNames)
					{
						if (!text2.IsNullOrEmptyOrLiteralNull() && text2.IndexOf("update", StringComparison.OrdinalIgnoreCase) >= 0 && item.GetValue(text2)?.ToString() != null)
						{
							num++;
							if (flag)
							{
								num2++;
							}
						}
					}
				}
				catch
				{
				}
			}
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\SystemAppData");
				if (registryKey != null)
				{
					string[] valueNames = registryKey.GetSubKeyNames();
					foreach (string text3 in valueNames)
					{
						try
						{
							using RegistryKey registryKey2 = registryKey.OpenSubKey(text3);
							if (registryKey2 == null)
							{
								continue;
							}
							string text4 = (registryKey2.GetValue("PackageFullName") as string) ?? text3;
							if (text4.IsNullOrEmptyOrLiteralNull() || text4.IndexOf("update", StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
							int? num3 = null;
							string[] subKeyNames = registryKey2.GetSubKeyNames();
							foreach (string text5 in subKeyNames)
							{
								if (text5 == null)
								{
									continue;
								}
								using RegistryKey registryKey3 = registryKey2.OpenSubKey(text5);
								object obj2 = registryKey3?.GetValue("State");
								if (obj2 == null)
								{
									continue;
								}
								try
								{
									num3 = Convert.ToInt32(obj2);
								}
								catch
								{
									goto end_IL_0178;
								}
								break;
								end_IL_0178:;
							}
							if (num3.HasValue)
							{
								num++;
								if (num3.Value == 1)
								{
									num2++;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				foreach (string item2 in CoreItem11.List)
				{
					if (!Directory.Exists(item2))
					{
						continue;
					}
					bool flag2 = Path.GetFullPath(item2).EndsWith("AutorunsDisabled", StringComparison.OrdinalIgnoreCase);
					string[] valueNames = Directory.GetFiles(item2);
					foreach (string text6 in valueNames)
					{
						try
						{
							if (text6.Contains("desktop.ini"))
							{
								continue;
							}
							string fileName = Path.GetFileName(text6);
							if (!fileName.IsNullOrEmptyOrLiteralNull() && fileName.IndexOf("update", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								num++;
								if (flag2)
								{
									num2++;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				List<TaskManagerService.PathItem> list = TaskManagerService.ResolvePathItem("update");
				num += list.Count;
				num2 += list.Count((TaskManagerService.PathItem pathItem52) => pathItem52.IsDisabled);
			}
			catch
			{
			}
			try
			{
				using RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
				string[] array;
				if (registryKey4 != null)
				{
					array = registryKey4.GetSubKeyNames();
					if (array != null)
					{
						goto IL_0332;
					}
				}
				array = Array.Empty<string>();
				goto IL_0332;
				IL_0332:
				string[] valueNames = array;
				foreach (string text in valueNames)
				{
					try
					{
						if (text.IsNullOrEmptyOrLiteralNull() || text.IndexOf("update", StringComparison.OrdinalIgnoreCase) < 0 || BoosterXService.List5.Any((string value28) => value28.Contains(text)))
						{
							continue;
						}
						using RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
						if (registryKey5 == null || !registryKey5.GetValueNames().Any((string value53) => value53.ToString() == "ImagePath"))
						{
							continue;
						}
						string text7 = registryKey5.GetValue("ImagePath")?.ToString();
						if (text7 == null)
						{
							continue;
						}
						string text8 = text7.ToLower();
						if (!text8.Contains("system32") && !text8.Contains("c:\\windows"))
						{
							num++;
							if (registryKey5.GetValue("Start")?.ToString() == "4")
							{
								num2++;
							}
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			int value54 = num * 2;
			int count = num2 * 2;
			return new TotalEntry(value54, count);
		}
	}

	internal static bool GetBoolean()
	{
		return _isEnabled3;
	}

	private static void SetBoolean(bool enabled)
	{
		_isEnabled3 = enabled;
	}

	public static void RunAction7()
	{
		UpdateAsync2().ApplyTask(flag: false);
	}

	internal static async Task UpdateAsync2()
	{
		await Task.Run(async delegate
		{
			LocalClosure closure0 = new LocalClosure();
			using (AppLogger.LogErrorString("ExpertApply.Total"))
			{
				if (!_isEnabled2)
				{
					Application.Current.Dispatcher.Invoke(delegate
					{
						_isEnabled2 = true;
						Items.CollectionChanged += RunAction9;
					});
				}
				ProcessUtilsHelper.LaunchProcess3("taskkill /F /FI \"IMAGENAME eq SystemSettings.exe\"");
				if (!AppSettings.Stored.GetRestoreCreated().GetValueOrDefault())
				{
					RunActionString("CreatingBackUp", (ProcessOption)1);
					try
					{
						using (AppLogger.LogErrorString("ExpertApply.CreateRestoreProfile"))
						{
							if (await BackupService2.EnsureDirectoryAsync(LocalizationService.GetString("BeforeOptimization")))
							{
								AppSettings.Stored.SetRestoreCreated(true);
							}
							else
							{
								AppLogger.Warn("[BackEndExpertApplier] Restore profile was not created before optimization");
							}
						}
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[BackEndExpertApplier] Failed to create restore profile before optimization", exception);
					}
					try
					{
						using (AppLogger.LogErrorString("ExpertApply.CreateWindowsRestorePoint"))
						{
							BackupService2.WriteRegistryValue("BoosterX - Before optimization");
						}
					}
					catch (Exception exception2)
					{
						AppLogger.WarnString("[BackEndExpertApplier] Failed to create Windows restore point before optimization", exception2);
					}
				}
				List<JsonTweakModel> source;
				using (AppLogger.LogErrorString("ExpertApply.GetAllJsonModels"))
				{
					source = await TweaksResourceLoader.ResolveListAsync(enabled: false);
				}
				if (!source.All((JsonTweakModel jsonTweakModel56) => jsonTweakModel56.ContainsItem2()))
				{
					if (true)
					{
						if (true)
						{
							RunActionString("StartOptim", (ProcessOption)1);
							Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = TweakQueueManager.GetInstance().GetDictionary();
							Dictionary<string, TweakQueueManager.RequiresProEntry> value = new Dictionary<string, TweakQueueManager.RequiresProEntry>();
							bool flag = dictionary.TryGetValue(typeof(JsonTweakService), out value) && CreateBoolean(value);
							_dictionaryManager.RunAction();
							_dictionaryManager.GetText();
							using (AppLogger.LogErrorString("ExpertApply.TweakManagerRun"))
							{
								RunAction8();
							}
							WinFeaturesService2.RunAction6();
							SetBoolean(enabled: false);
							closure0._set2 = new HashSet<IBoosterXService4>();
							closure0._set = new HashSet<IBoosterXService4>();
							closure0._set3 = ResolveIBoosterXService4(dictionary, null);
							List<TweakQueueManager.RequiresProEntry> source2 = dictionary.Values.SelectMany((Dictionary<string, TweakQueueManager.RequiresProEntry> map57) => map57.Values).Where((TweakQueueManager.RequiresProEntry requiresProEnt13) => requiresProEnt13.GetFlag() && !closure0._set3.Contains(requiresProEnt13.GetBoosterXService4())).ToList();
							foreach (TweakQueueManager.RequiresProEntry item in source2.Where((TweakQueueManager.RequiresProEntry requiresProEnt58) => IsValidIBoosterXService42(requiresProEnt58.GetBoosterXService4(), requiresProEnt58.GetValue())))
							{
								closure0.AddEntry(item);
							}
							await TweakApplySchedulerHelper.UpdateAsync(source2.Where((TweakQueueManager.RequiresProEntry requiresProEnt59) => !IsValidIBoosterXService42(requiresProEnt59.GetBoosterXService4(), requiresProEnt59.GetValue())), (TweakQueueManager.RequiresProEntry requiresProEnt60) => ResolveReadOnlyCollection(requiresProEnt60.GetBoosterXService4(), requiresProEnt60.GetValue()), delegate(TweakQueueManager.RequiresProEntry requiresProEnt12)
							{
								if (WinFeaturesService2.Validate() && ContainsItem(requiresProEnt12.GetBoosterXService4(), requiresProEnt12.GetValue()))
								{
									lock (closure0._set)
									{
										closure0._set.Add(requiresProEnt12.GetBoosterXService4());
									}
									RunActionString("FeaturesServicingBusy", (ProcessOption)1);
								}
								else if (!IsValidRequiresProEntry(requiresProEnt12))
								{
									IBoosterXService4 boosterXService = requiresProEnt12.GetBoosterXService4();
									if (!(boosterXService is ServiceNameModel2) && !(boosterXService is BackgroundServiceDeleteTweakService))
									{
										lock (closure0._set2)
										{
											closure0._set2.Add(requiresProEnt12.GetBoosterXService4());
										}
									}
								}
							}, 4);
							closure0.Page = NavigationService.GetInstance().GetList().FirstOrDefault((Page page61) => page61.GetType() == typeof(NvidiaPage));
							bool flag2 = false;
							if (IsEnabled19 && closure0.Page != null)
							{
								try
								{
									await Application.Current.Dispatcher.InvokeAsync((Func<Task>)async delegate
									{
										using (AppLogger.LogErrorString("ExpertApply.NvidiaApply"))
										{
											object dataContext = closure0.Page.DataContext;
											if (dataContext is NVIDIAPageVMService nVIDIAPageVMService)
											{
												await nVIDIAPageVMService.UpdateAsync5();
												nVIDIAPageVMService.EditCount = 0;
												TweakQueueManager.GetInstance().RemoveEntry2<CustomNameModel>();
											}
										}
									}).Task.Unwrap();
								}
								catch (Exception exception3)
								{
									AppLogger.Error("[BackEndExpertApplier] Failed to apply NVIDIA settings", exception3);
									flag2 = true;
									foreach (TweakQueueManager.RequiresProEntry item2 in source2.Where((TweakQueueManager.RequiresProEntry requiresProEnt62) => requiresProEnt62.GetBoosterXService4() is CustomNameModel))
									{
										closure0._set2.Add(item2.GetBoosterXService4());
									}
								}
							}
							Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary2 = ResolveDictionaryReadOnlyDictionary(dictionary, new HashSet<IBoosterXService4>(closure0._set2.Concat(closure0._set)));
							SetBoolean(flag2 || dictionary2.Values.SelectMany((Dictionary<string, TweakQueueManager.RequiresProEntry> map63) => map63.Values).Any((TweakQueueManager.RequiresProEntry requiresProEnt15) => !closure0._set.Contains(requiresProEnt15.GetBoosterXService4()) && (!(requiresProEnt15.GetBoosterXService4() is JsonTweakService jsonTweakService) || jsonTweakService.GetText2() == null)));
							if (ResolveDictionary2(dictionary).Values.Any((TweakQueueManager.RequiresProEntry requiresProEnt16) => !closure0._set.Contains(requiresProEnt16.GetBoosterXService4())))
							{
								WinFeaturesService2.RunAction5();
							}
							TweakQueueManager.GetInstance().ResetState(dictionary2);
							using (AppLogger.LogErrorString("ExpertApply.ServicesChanger"))
							{
								await UpdateAsync3();
							}
							_dictionaryManager.ResetState();
							if (CoreItem20.Cache != null && CoreItem20.Cache.Count > 0)
							{
								try
								{
									foreach (KeyValuePair<string, Action> item3 in CoreItem20.Cache)
									{
										RunActionString(item3.Key, (ProcessOption)1);
										using (AppLogger.LogErrorString("ExpertApply.PostAction; key=" + item3.Key))
										{
											item3.Value();
										}
									}
									CoreItem20.Cache.Clear();
								}
								catch (Exception exception4)
								{
									AppLogger.WarnString("[BackEndExpertApplier] Failed to execute post-apply actions during expert apply", exception4);
								}
							}
							using (AppLogger.LogErrorString("ExpertApply.RestartNetworkAdapters"))
							{
								await NetAdapterHelper.UpdateAsync();
							}
							try
							{
								if (flag)
								{
									using (AppLogger.LogErrorString("ExpertApply.RestartExplorer"))
									{
										RunActionString("ExplorerReset", (ProcessOption)1);
										ProcessUtilsHelper.LaunchProcess3("taskkill /f /im explorer.exe");
										await Task.Delay(1000);
										ProcessUtilsHelper.LaunchProcess3("start explorer.exe");
									}
								}
							}
							catch (Exception exception5)
							{
								AppLogger.WarnString("[BackEndExpertApplier] Failed to restart Windows Explorer process after applying tweaks", exception5);
							}
							await UpdateUiAsync();
							Text = "FINISHED";
						}
						else
						{
							await UpdateUiAsync();
							Text = "FINISHED";
						}
					}
					else
					{
						await UpdateUiAsync();
						Text = "FINISHED";
					}
				}
				else
				{
					await UpdateUiAsync();
					Text = "FINISHED";
				}
			}
		});
	}

	internal static async Task UpdateAsync3()
	{
		if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
		{
			await Task.Delay(500);
		}
		await Task.Run(delegate
		{
			lock (State2)
			{
				if (List5.Count > 0)
				{
					foreach (string item in List5)
					{
						FileUtilsService.RunSynchronized(DisabledDevicesService.Text11 + "\\services.bat", item, null);
					}
					try
					{
						ProcessHelper3.Validate("cmd.exe /c \"" + DisabledDevicesService.Text11 + "\\services.bat\"", flag: false);
					}
					catch
					{
						ProcessUtilsHelper.LaunchProcess3("\"" + DisabledDevicesService.Text11 + "\\services.bat\"");
					}
					finally
					{
						ProcessUtilsHelper.LaunchProcess3("del /f /Q \"" + DisabledDevicesService.Text11 + "\\services.bat\"");
					}
				}
				List5.Clear();
			}
		});
	}

	public static void RunAction8()
	{
		_dictionaryManager.RunAction();
		GetTypeService getTypeService = _dictionaryManager.Compute<GetTypeService>();
		getTypeService.SetString(RunActionString);
		if (_dictionaryManager.Validate<GetTypeService>(GetTypeService.Name3))
		{
			getTypeService.RunAction(GetTypeService.Name3);
		}
	}

	private static bool IsValidIBoosterXService4(IBoosterXService4 boosterXService4)
	{
		if (boosterXService4 is JsonTweakService jsonTweakService)
		{
			return jsonTweakService.GetIsEditableDto().Tweaks?.Any((TweakTypeDto tweakTypeDto65) => tweakTypeDto65.TweakType == "EMBEDDEDTWEAK" && JsonTweakCustomRunService.Validate(tweakTypeDto65.Path)) ?? false;
		}
		return false;
	}

	internal static bool CreateBoolean(IReadOnlyDictionary<string, TweakQueueManager.RequiresProEntry> map)
	{
		return map.Values.Any(delegate(TweakQueueManager.RequiresProEntry requiresProEnt66)
		{
			JsonTweakService jsonTweakService = requiresProEnt66.GetBoosterXService4() as JsonTweakService;
			bool result;
			if (result = jsonTweakService != null)
			{
				bool flag;
				switch (jsonTweakService.GetIsEditableDto().Name)
				{
				case "W11Widgets":
				case "ShowChatW11":
				case "setsvisuals":
				case "OldContextMenu":
				case "ContextMenuDelay":
				case "NewsAndInterests":
				case "OldBatteryFlyout":
				case "ShowTaskViewButton":
				case "ShowAllIconsInTaskBar":
				case "SuggestedAppsStartMenu":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				result = flag;
			}
			return result;
		});
	}

	internal static Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> ResolveDictionary(IReadOnlyDictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = new Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>>();
		if (!map.TryGetValue(typeof(AudioService), out var value))
		{
			return dictionary;
		}
		Dictionary<string, TweakQueueManager.RequiresProEntry> dictionary2 = value.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair67) => keyValuePair67.Value.GetBoosterXService4() is AudioService audioService && audioService.GetNullable() == false).ToDictionary((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair68) => keyValuePair68.Key, (KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair69) => keyValuePair69.Value);
		if (dictionary2.Count > 0)
		{
			dictionary[typeof(AudioService)] = dictionary2;
		}
		return dictionary;
	}

	internal static bool IsValidIBoosterXService42(IBoosterXService4 boosterXService4, object target)
	{
		if (!(boosterXService4 is CleanUpService2) || !(target is NameDto2 nameDto) || !(nameDto.Operation == "WindowsComponentCleanup"))
		{
			if (boosterXService4 is JsonTweakService jsonTweakService)
			{
				return jsonTweakService.GetIsEditableDto().Tweaks?.Any((TweakTypeDto tweakTypeDto70) => tweakTypeDto70.TweakType == "DISM") ?? false;
			}
			return false;
		}
		return true;
	}

	internal static bool ContainsItem(IBoosterXService4 boosterXService4, object target)
	{
		if (ResolveReadOnlyCollection(boosterXService4, target).Contains("servicing"))
		{
			return true;
		}
		if (boosterXService4 is ServiceNameModel2 serviceNameModel)
		{
			return ContainsItemString(serviceNameModel.ServiceName);
		}
		if (boosterXService4 is BackgroundServiceDeleteTweakService)
		{
			return ContainsItemString(target as string);
		}
		if (boosterXService4 is JsonTweakService jsonTweakService)
		{
			List<string> controlledServices = jsonTweakService.GetIsEditableDto().ControlledServices;
			if (controlledServices == null || !controlledServices.Any(ContainsItemString))
			{
				return jsonTweakService.GetIsEditableDto().Tweaks?.Any(delegate(TweakTypeDto tweakTypeDto71)
				{
					if (tweakTypeDto71.TweakType == "EMBEDDED_FILE" && string.Equals(tweakTypeDto71.Path, "Resources.Embedded.Tweaks.Updates", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					string tweakType = tweakTypeDto71.TweakType;
					return tweakType != null && tweakType.StartsWith("REG", StringComparison.Ordinal) && RegistryService3.Validate(tweakTypeDto71.Path);
				}) ?? false;
			}
			return true;
		}
		return false;
	}

	private static bool ContainsItemString(string value)
	{
		return new string[12]
		{
			"wuauserv", "BITS", "TrustedInstaller", "Winmgmt", "UsoSvc", "WaaSMedicSvc", "cryptsvc", "DcomLaunch", "uhssvc", "DoSvc",
			"AppReadiness", "msiserver"
		}.Contains(value, StringComparer.OrdinalIgnoreCase);
	}

	internal static bool IsValidRequiresProEntry(TweakQueueManager.RequiresProEntry requiresProEntry)
	{
		requiresProEntry.GetBoosterXService4().SetString(RunActionString);
		bool flag;
		try
		{
			IBoosterXService4 boosterXService = requiresProEntry.GetBoosterXService4();
			if (!(boosterXService is BoosterX.Core.BoosterXService3Manager<object> boosterXService3Manager))
			{
				if (!(boosterXService is BoosterX.Core.BoosterXService3Manager<string> boosterXService3Manager2))
				{
					if (!(boosterXService is BoosterX.Core.BoosterXService3Manager<bool> boosterXService3Manager3))
					{
						throw new InvalidOperationException("Unsupported tweak runner: " + requiresProEntry.GetBoosterXService4().GetType().FullName);
					}
					flag = boosterXService3Manager3.Validate((bool)requiresProEntry.GetValue());
				}
				else
				{
					flag = boosterXService3Manager2.Validate((string)requiresProEntry.GetValue());
				}
			}
			else
			{
				flag = boosterXService3Manager.Validate(requiresProEntry.GetValue());
			}
			bool num = flag;
			if (!num)
			{
				RunActionString("OptimizationApplyFailed", (ProcessOption)1);
			}
			flag = num;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackEnd] Failed to dispatch tweak: " + requiresProEntry.GetBoosterXService4().GetType().FullName, exception);
			flag = false;
		}
		finally
		{
			requiresProEntry.GetBoosterXService4().SetString(null);
		}
		return flag;
	}

	internal static IReadOnlyCollection<string> ResolveReadOnlyCollection(IBoosterXService4 boosterXService4, object target)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if ((boosterXService4 is ServiceNameModel2 || boosterXService4 is BackgroundServiceDeleteTweakService) ? true : false)
		{
			return hashSet;
		}
		if (boosterXService4 is AppxService)
		{
			hashSet.Add("appx");
			hashSet.Add("servicing");
		}
		if (boosterXService4 is ProcessService2)
		{
			hashSet.Add("exclusive");
		}
		if (boosterXService4 is GetTypeService)
		{
			hashSet.Add("power");
		}
		if (boosterXService4 is ChangingMsiService changingMsiService)
		{
			hashSet.Add("device:" + changingMsiService.GetDeviceVMService().Id);
			hashSet.Add("registry:HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Enum\\" + changingMsiService.GetDeviceVMService().Id);
			if (changingMsiService.GetDeviceVMService().HasChangesEnabled)
			{
				hashSet.Add("pnp");
			}
		}
		if (boosterXService4 is ChangingAffinityService changingAffinityService)
		{
			hashSet.Add("device:" + changingAffinityService.GetText2());
			hashSet.Add("registry:HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Enum\\" + changingAffinityService.GetText2());
		}
		if (boosterXService4 is WmiQueryService3 wmiQueryService)
		{
			hashSet.Add("device:" + wmiQueryService.GetText2());
			if (!string.IsNullOrEmpty(wmiQueryService.GetText3()))
			{
				hashSet.Add("registry:HKEY_LOCAL_MACHINE\\" + wmiQueryService.GetText3());
			}
		}
		if (boosterXService4 is AudioService)
		{
			hashSet.Add("audio");
		}
		if (boosterXService4 is CleanUpService2)
		{
			hashSet.Add("cleanup");
			hashSet.Add("appx");
			if (target is IconModel4)
			{
				hashSet.Add("pnp");
			}
			if (target is SizeModel)
			{
				hashSet.Add("appx");
			}
			if (target is NameDto2 nameDto && nameDto.Operation == "WindowsComponentCleanup")
			{
				hashSet.Add("servicing");
			}
			if (target is string text && text == "RegistryClean")
			{
				string[] entries = CoreItem15.Entries;
				foreach (string text2 in entries)
				{
					hashSet.Add("registry:HKEY_CURRENT_USER\\" + text2);
				}
				entries = CoreItem15.Entries2;
				foreach (string text3 in entries)
				{
					hashSet.Add("registry:HKEY_LOCAL_MACHINE\\" + text3);
				}
			}
		}
		if (boosterXService4 is JsonTweakService jsonTweakService)
		{
			foreach (TweakTypeDto tweak in jsonTweakService.GetIsEditableDto().Tweaks)
			{
				string tweakType = tweak.TweakType;
				if (tweakType != null && tweakType.StartsWith("REG", StringComparison.Ordinal))
				{
					if (!RegistryService3.Validate(tweak.Path))
					{
						hashSet.Add("registry:" + RegistryService3.FormatText(tweak.Path));
					}
					string path = tweak.Path;
					if (path != null && path.IndexOf("\\Control\\Power", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						hashSet.Add("power");
					}
					continue;
				}
				if (tweak.TweakType == "DEVICE")
				{
					hashSet.Add("pnp");
					continue;
				}
				if (tweak.TweakType == "POWER")
				{
					hashSet.Add("power");
					continue;
				}
				if (tweak.TweakType == "DISM")
				{
					hashSet.Add("servicing");
					continue;
				}
				if (tweak.TweakType == "BCDEDIT")
				{
					hashSet.Add("bcd");
					continue;
				}
				if (tweak.TweakType == "EMBEDDEDTWEAK" && JsonTweakCustomRunService.Validate(tweak.Path))
				{
					hashSet.Add("context-menu");
					continue;
				}
				bool flag;
				switch (tweak.TweakType)
				{
				default:
					flag = false;
					break;
				case "SCRIPT":
				case "BAT":
				case "EMBEDDED_FILE":
				case "EMBEDDEDTWEAK":
					flag = true;
					break;
				}
				if (!flag && tweak.TweakType != "CHECK")
				{
					hashSet.Add(tweak.TweakType + ":" + tweak.Path);
				}
			}
		}
		return hashSet;
	}

	internal static Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> ResolveDictionaryReadOnlyDictionary(IReadOnlyDictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map, ISet<IBoosterXService4> set)
	{
		Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> dictionary = new Dictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>>();
		foreach (KeyValuePair<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> item in map)
		{
			Dictionary<string, TweakQueueManager.RequiresProEntry> dictionary2 = item.Value.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair38) => keyValuePair38.Value.GetFlag() && (IsValidIBoosterXService43(keyValuePair38.Value.GetBoosterXService4()) || (set?.Contains(keyValuePair38.Value.GetBoosterXService4()) ?? false))).ToDictionary((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair72) => keyValuePair72.Key, (KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair73) => keyValuePair73.Value);
			if (dictionary2.Count > 0)
			{
				dictionary[item.Key] = dictionary2;
			}
		}
		return dictionary;
	}

	private static bool IsValidIBoosterXService43(IBoosterXService4 boosterXService4)
	{
		if ((boosterXService4 is ServiceNameModel2 || boosterXService4 is BackgroundServiceDeleteTweakService) ? true : false)
		{
			return false;
		}
		if (boosterXService4 is JsonTweakService jsonTweakService && jsonTweakService.Validate() && jsonTweakService.GetNullable().HasValue)
		{
			return jsonTweakService.GetNullable() == false;
		}
		if ((!(boosterXService4 is JsonTweakService jsonTweakService2) || jsonTweakService2.GetNullable() != false) && (!(boosterXService4 is AudioService audioService) || audioService.GetNullable() != false) && (!(boosterXService4 is BoosterX.Core.BoosterXService3Manager<object> boosterXService3Manager) || boosterXService3Manager.GetBoolean() != false) && (!(boosterXService4 is BoosterX.Core.BoosterXService3Manager<string> boosterXService3Manager2) || boosterXService3Manager2.GetBoolean() != false))
		{
			if (boosterXService4 is BoosterX.Core.BoosterXService3Manager<bool> boosterXService3Manager3)
			{
				return boosterXService3Manager3.GetBoolean() == false;
			}
			return false;
		}
		return true;
	}

	internal static HashSet<IBoosterXService4> ResolveIBoosterXService4(IReadOnlyDictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map, Func<IEnumerable<EnableModel>, List<ChangeModel>> selector)
	{
		HashSet<IBoosterXService4> hashSet = new HashSet<IBoosterXService4>();
		Dictionary<JsonTweakService, List<EnableModel>> dictionary = new Dictionary<JsonTweakService, List<EnableModel>>();
		bool flag = map.Values.SelectMany((Dictionary<string, TweakQueueManager.RequiresProEntry> map74) => map74.Values).Any((TweakQueueManager.RequiresProEntry requiresProEnt75) => requiresProEnt75.GetFlag() && requiresProEnt75.GetBoosterXService4() is JsonTweakService jsonTweakService2 && jsonTweakService2.Matches(requiresProEnt75.GetValue() as CustomValueModel2));
		foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in map.Values.SelectMany((Dictionary<string, TweakQueueManager.RequiresProEntry> map76) => map76))
		{
			TweakQueueManager.RequiresProEntry value = item.Value;
			if (!value.GetFlag() || !(value.GetBoosterXService4() is JsonTweakService jsonTweakService))
			{
				continue;
			}
			List<TweakTypeDto> tweaks = jsonTweakService.GetIsEditableDto().Tweaks;
			if (tweaks == null || !tweaks.Any((TweakTypeDto tweakTypeDto77) => tweakTypeDto77.TweakType == "DISM"))
			{
				continue;
			}
			jsonTweakService.SetText(null);
			if (flag)
			{
				hashSet.Add(jsonTweakService);
				jsonTweakService.SetNullable(false);
				jsonTweakService.SetText("FeaturesSkippedUpdateDisable");
			}
			else
			{
				if (!jsonTweakService.Validate())
				{
					continue;
				}
				hashSet.Add(jsonTweakService);
				jsonTweakService.SetNullable(false);
				try
				{
					dictionary[jsonTweakService] = jsonTweakService.ResolveEnableModel((CustomValueModel2)value.GetValue());
					foreach (EnableModel item2 in dictionary[jsonTweakService])
					{
						item2.ConfigKey = item.Key;
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[WinFeatures] Invalid request: " + jsonTweakService.GetIsEditableDto().Name, exception);
				}
			}
		}
		if (flag && hashSet.Count > 0 && selector == null)
		{
			AppLogger.Info("[WinFeatures] Skipped all feature changes: Updates/disable.bat is selected in this apply queue.");
			RunActionString("FeaturesSkippedUpdateDisable", (ProcessOption)1);
		}
		if (dictionary.Count == 0)
		{
			return hashSet;
		}
		try
		{
			List<ChangeModel> list2 = (selector ?? ((Func<IEnumerable<EnableModel>, List<ChangeModel>>)((IEnumerable<EnableModel> items78) => WinFeaturesService2.ResolveChangeModel(items78, delegate(IReadOnlyList<EnableModel> items79)
			{
				RunActionString(LocalizationService.GetString("FeaturesApplyingBatch") + " " + string.Join(", ", items79.Select((EnableModel enableModel80) => enableModel80.Name)), (ProcessOption)0);
			}, delegate
			{
				RunActionString("FeaturesCancelingTimeout", (ProcessOption)1);
			}))))(dictionary.Values.SelectMany((List<EnableModel> items82) => items82));
			foreach (KeyValuePair<JsonTweakService, List<EnableModel>> item3 in dictionary)
			{
				item3.Key.SetNullable(item3.Value.All((EnableModel enableModel20) => list2.Any((ChangeModel changeModel26) => changeModel26.Change.Name.Equals(enableModel20.Name, StringComparison.OrdinalIgnoreCase) && changeModel26.Change.Enable == enableModel20.Enable && changeModel26.Accepted)));
				List<EnableModel> list = item3.Value.Where((EnableModel enableModel21) => !list2.Any((ChangeModel changeModel4) => changeModel4.Change.Name.Equals(enableModel21.Name, StringComparison.OrdinalIgnoreCase) && changeModel4.Change.Enable == enableModel21.Enable && changeModel4.Accepted)).ToList();
				if (list.Count <= 0 || !list.All((EnableModel enableModel22) => list2.Any((ChangeModel changeModel36) => changeModel36.Change.Name.Equals(enableModel22.Name, StringComparison.OrdinalIgnoreCase) && changeModel36.Change.Enable == enableModel22.Enable && changeModel36.Outcome == FailedMode.Skipped)))
				{
					continue;
				}
				item3.Key.SetText(list2.First((ChangeModel changeModel40) => changeModel40.Outcome == FailedMode.Skipped && list.Any((EnableModel enableModel6) => enableModel6.Name.Equals(changeModel40.Change.Name, StringComparison.OrdinalIgnoreCase) && enableModel6.Enable == changeModel40.Change.Enable)).Error ?? "FeaturesSkippedTimeout");
			}
			if (selector == null)
			{
				foreach (ChangeModel item4 in list2)
				{
					RunActionString(LocalizationService.GetString(item4.Outcome switch
					{
						FailedMode.Applied => "FeaturesResultApplied", 
						FailedMode.Pending => "FeaturesResultPending", 
						FailedMode.Skipped => item4.Error ?? "FeaturesSkippedTimeout", 
						_ => "FeaturesResultFailed", 
					}) + " " + item4.Change.Name, (ProcessOption)0);
				}
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[WinFeatures] Batch apply failed", exception2);
		}
		return hashSet;
	}

	internal static Dictionary<string, TweakQueueManager.RequiresProEntry> ResolveDictionary2(IReadOnlyDictionary<Type, Dictionary<string, TweakQueueManager.RequiresProEntry>> map)
	{
		if (!map.TryGetValue(typeof(JsonTweakService), out var value))
		{
			return new Dictionary<string, TweakQueueManager.RequiresProEntry>();
		}
		return value.Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair83) => keyValuePair83.Value.GetBoosterXService4() is JsonTweakService jsonTweakService && jsonTweakService.GetNullable() == false && jsonTweakService.GetText2() == null).ToDictionary((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair84) => keyValuePair84.Key, (KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair85) => keyValuePair85.Value);
	}

	private static void RunAction9(object value, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add && Items.Count > 1)
		{
			Items[Items.Count - 2].IsFinished = true;
		}
	}
}
