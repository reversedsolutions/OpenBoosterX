using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class BackgroundProcessesService
{
	internal sealed class ProcessIdItem
	{
		private int _number;

		private long _number2;

		private TimeSpan _timeSpan;

		public int ProcessId { get; set; }

		public string Name { get; set; } = string.Empty;


		public string ExecutablePath { get; set; } = string.Empty;


		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public long GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt64(long value)
		{
			_number2 = value;
		}

		public TimeSpan GetTimeSpan()
		{
			return _timeSpan;
		}

		public void SetTimeSpan(TimeSpan timeout)
		{
			_timeSpan = timeout;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public Dictionary<int, int> Cache;

		public int Count;

		public HashSet<int> _set;
	}

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"Idle", "System", "Registry", "smss", "csrss", "wininit", "services", "lsass", "winlogon", "svchost",
		"fontdrvhost", "dllhost", "dasHost", "conhost", "audiodg", "WUDFHost", "WmiPrvSE", "sihost", "RuntimeBroker"
	};

	private readonly object _syncRoot = new object();

	private CancellationTokenSource _cts;

	private long _length;

	public async Task<List<StableIdModelManager>> CancelOperationAsync(Func<IReadOnlyList<StableIdModelManager>, string, Task> selector, CancellationToken cancellationToken)
	{
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		CancellationTokenSource cts;
		long count;
		lock (_syncRoot)
		{
			cts = _cts;
			_cts = cancellationTokenSource;
			count = ++_length;
		}
		cts?.Cancel();
		try
		{
			return await ResolveListAsync(selector, cancellationTokenSource.Token, count).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			lock (_syncRoot)
			{
				if (_cts == cancellationTokenSource)
				{
					_cts = null;
				}
			}
			cancellationTokenSource.Dispose();
		}
	}

	private async Task<List<StableIdModelManager>> ResolveListAsync(Func<IReadOnlyList<StableIdModelManager>, string, Task> selector, CancellationToken cancellationToken, long count2)
	{
		Task<List<StableIdModel>> task = LoadAsync("InstalledApps", Registry, TimeSpan.FromSeconds(25.0), new List<StableIdModel>(), cancellationToken);
		Task<List<KindModel>> task2 = LoadAsync("Processes", GetKindModel, TimeSpan.FromSeconds(12.0), new List<KindModel>(), cancellationToken);
		Task<List<KindModel>> task3 = LoadAsync("Services", ReadRegistryValue2, TimeSpan.FromSeconds(15.0), new List<KindModel>(), cancellationToken);
		Task<List<ProcessIdModel2>> task4 = LoadAsync("OpenPorts", SystemManagerHelper7.CreateProcessIdModel2, TimeSpan.FromSeconds(8.0), new List<ProcessIdModel2>(), cancellationToken);
		Task<List<AutoRunsControllerService.TypeItem>> task5 = LoadAsyncString("Autoruns", () => AutoRunsControllerService.ResolveListAsync(enabled: false), TimeSpan.FromSeconds(25.0), new List<AutoRunsControllerService.TypeItem>(), cancellationToken);
		await Task.WhenAll(task, task2, task3, task4, task5).ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		lock (_syncRoot)
		{
			if (count2 != _length)
			{
				throw new OperationCanceledException(cancellationToken);
			}
		}
		List<StableIdModel> list = task.Result ?? new List<StableIdModel>();
		List<KindModel> list2 = new List<KindModel>();
		list2.AddRange(task2.Result ?? new List<KindModel>());
		list2.AddRange(task3.Result ?? new List<KindModel>());
		List<AutoRunsControllerService.TypeItem> list4 = task5.Result ?? new List<AutoRunsControllerService.TypeItem>();
		list2.AddRange(CreateKindModel(list4));
		List<ProcessIdModel2> list3 = task4.Result ?? new List<ProcessIdModel2>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		List<StableIdModelManager> list5 = await Task.Run(() => Msedgewebview2Helper.ResolveStableIdModelManager(list, list2, list3)).ConfigureAwait(continueOnCapturedContext: false);
		stopwatch.Stop();
		AppLogger.Info($"[BackgroundProcesses] Final match completed in {stopwatch.ElapsedMilliseconds}ms; rows={list5.Count}");
		RunAction("Final", list5);
		ApplyStableIdModel(list, list2, list3, list4, list5);
		if (selector != null)
		{
			cancellationToken.ThrowIfCancellationRequested();
			await selector(list5, "Final").ConfigureAwait(continueOnCapturedContext: false);
		}
		return list5;
	}

	internal static List<StableIdModel> ResolveStableIdModel(IEnumerable<StableIdModel> items)
	{
		Dictionary<string, StableIdModel> dictionary = new Dictionary<string, StableIdModel>(StringComparer.OrdinalIgnoreCase);
		foreach (StableIdModel item in items ?? Enumerable.Empty<StableIdModel>())
		{
			if (item == null || string.IsNullOrWhiteSpace(item.DisplayName))
			{
				continue;
			}
			string key = (item.StableId = FormatTextStableIdModel(item));
			if (!dictionary.TryGetValue(key, out var value))
			{
				dictionary[key] = item;
				continue;
			}
			ApplyStableIdModel2(value, item);
			foreach (KeyValuePair<string, string> registryValue in item.RegistryValues)
			{
				value.RegistryValues[registryValue.Key] = registryValue.Value;
			}
		}
		return dictionary.Values.ToList();
	}

	private static void RunAction(string value, IReadOnlyList<StableIdModelManager> items)
	{
		IReadOnlyList<StableIdModelManager> readOnlyList = items ?? Array.Empty<StableIdModelManager>();
		int num = readOnlyList.Count((StableIdModelManager stableIdModelM10) => stableIdModelM10.CreateUInt64() > 0L);
		int num2 = readOnlyList.SelectMany((StableIdModelManager stableIdModelM11) => stableIdModelM11.GetList()).Count((KindModel kindModel12) => kindModel12.Kind == ProcessMode.Process && kindModel12.GetUInt64() > 0L);
		string text = string.Join("; ", readOnlyList.Where((StableIdModelManager stableIdModelM13) => stableIdModelM13.CreateUInt64() > 0L).OrderByDescending((StableIdModelManager stableIdModelM14) => stableIdModelM14.CreateUInt64()).Take(5)
			.Select((StableIdModelManager stableIdModelM15) => $"{stableIdModelM15.GetStableIdModel().DisplayName}={stableIdModelM15.CreateUInt64():N0}"));
		AppLogger.Info("[BackgroundProcesses] Match CPU cycles after " + value + "; " + $"rows={readOnlyList.Count}; rowsWithCycles={num}; processActivitiesWithCycles={num2}; top={text}");
	}

	private static void ApplyStableIdModel(IReadOnlyList<StableIdModel> items, IReadOnlyList<KindModel> items2, IReadOnlyList<ProcessIdModel2> items3, IReadOnlyList<AutoRunsControllerService.TypeItem> items4, IReadOnlyList<StableIdModelManager> items5)
	{
		try
		{
			IReadOnlyList<StableIdModel> readOnlyList = items ?? Array.Empty<StableIdModel>();
			IReadOnlyList<KindModel> readOnlyList2 = items2 ?? Array.Empty<KindModel>();
			IReadOnlyList<AutoRunsControllerService.TypeItem> readOnlyList3 = items4 ?? Array.Empty<AutoRunsControllerService.TypeItem>();
			IReadOnlyList<StableIdModelManager> readOnlyList4 = items5 ?? Array.Empty<StableIdModelManager>();
			HashSet<string> set = new HashSet<string>(readOnlyList4.SelectMany((StableIdModelManager stableIdModelM16) => stableIdModelM16.GetList3()).Where((KeyModel4 keyModel417) => keyModel417 != null && !string.IsNullOrWhiteSpace(keyModel417.Key)).Select((KeyModel4 keyModel418) => keyModel418.Key), StringComparer.OrdinalIgnoreCase);
			AppLogger.Info("[BackgroundProcesses][Diag] Summary " + $"apps={readOnlyList.Count}; activities={readOnlyList2.Count}; processes={readOnlyList2.Count((KindModel kindModel19) => kindModel19.Kind == ProcessMode.Process)}; " + $"services={readOnlyList2.Count((KindModel kindModel20) => kindModel20.Kind == ProcessMode.Service)}; autorunActivities={readOnlyList2.Count((KindModel kindModel21) => kindModel21.Kind == ProcessMode.Autorun)}; " + $"taskActivities={readOnlyList2.Count((KindModel kindModel22) => kindModel22.Kind == ProcessMode.Task)}; rawAutoruns={readOnlyList3.Count}; ports={items3?.Count ?? 0}; rows={readOnlyList4.Count}");
			if (Matches())
			{
				CleanupResources(readOnlyList);
				CleanupResourcesString("Processes", readOnlyList2.Where((KindModel kindModel23) => kindModel23.Kind == ProcessMode.Process));
				CleanupResourcesString("Services", readOnlyList2.Where((KindModel kindModel24) => kindModel24.Kind == ProcessMode.Service));
				CleanupResourcesTypeItem(readOnlyList3);
				CleanupResourcesStableIdModel(readOnlyList, readOnlyList2.Where(delegate(KindModel kindModel25)
				{
					ProcessMode kind = kindModel25.Kind;
					return (uint)(kind - 3) <= 1u;
				}), set);
				CleanupResourcesStableIdModelManager(readOnlyList4);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcesses][Diag] Failed to write detailed diagnostics", exception);
		}
	}

	private static bool Matches()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("BOOSTERX_BACKGROUND_PROCESSES_DETAILED_LOGS");
		if (!string.Equals(environmentVariable, "1", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(environmentVariable, "true", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static void CleanupResources(IEnumerable<StableIdModel> items)
	{
		foreach (StableIdModel item in items.OrderBy((StableIdModel stableIdModel26) => stableIdModel26.DisplayName, StringComparer.CurrentCultureIgnoreCase))
		{
			AppLogger.Info("[BackgroundProcesses][Diag][App] " + $"id={BuildText(item.StableId)}; source={item.Source}; name={BuildText(item.DisplayName)}; publisher={BuildText(item.Publisher)}; " + "version=" + BuildText(item.DisplayVersion) + "; install=" + BuildText(item.InstallLocation) + "; icon=" + BuildText(item.DisplayIcon) + "; uninstall=" + BuildText(item.PreferredUninstallString) + "; registry=" + BuildText(item.RegistryPath) + "; package=" + BuildText(item.PackageName));
		}
	}

	private static void CleanupResourcesString(string value, IEnumerable<KindModel> items)
	{
		foreach (KindModel item in items.OrderBy((KindModel kindModel27) => kindModel27.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			AppLogger.Info("[BackgroundProcesses][Diag][" + value + "] " + $"name={BuildText(item.Name)}; path={BuildText(item.Path)}; pid={item.ProcessId}; " + $"parentPid={item.GetNullable()}; parentName={BuildText(item.GetText3())}; parentPath={BuildText(item.GetText4())}; " + $"memory={item.GetNumber()}; cycles={item.GetUInt64()}; sourceKey={BuildText(item.GetKeyModel4()?.Key)}; " + "sourceRuns=" + BuildText(item.GetKeyModel4()?.Runs) + "; sourceClean=" + BuildText(item.GetKeyModel4()?.CleanLaunchPath));
		}
	}

	private static void CleanupResourcesTypeItem(IEnumerable<AutoRunsControllerService.TypeItem> items)
	{
		foreach (AutoRunsControllerService.TypeItem item in items.OrderBy((AutoRunsControllerService.TypeItem typeItem28) => typeItem28.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			AppLogger.Info("[BackgroundProcesses][Diag][RawAutorun] " + $"group={item.GetKind()}; type={item.Type}; name={BuildText(item.Name)}; status={item.Status}; " + "arPath=" + BuildText(item.ARPath) + "; runs=" + BuildText(item.Runs) + "; cleanLaunch=" + BuildText(FormatText3(item?.Runs)) + "; description=" + BuildText(item.Description));
		}
	}

	private static void CleanupResourcesStableIdModel(IReadOnlyList<StableIdModel> items, IEnumerable<KindModel> items2, ISet<string> set)
	{
		foreach (KindModel item in items2.OrderBy((KindModel kindModel29) => kindModel29.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			StableIdModel stableIdModel = Msedgewebview2Helper.ResolveStableIdModel(items, item);
			bool flag = item.GetKeyModel4() != null && set.Contains(item.GetKeyModel4().Key);
			AppLogger.Info("[BackgroundProcesses][Diag][StartupActivity] " + $"kind={item.Kind}; name={BuildText(item.Name)}; path={BuildText(item.Path)}; cleanLaunch={BuildText(item.GetKeyModel4()?.CleanLaunchPath)}; " + "sourceKey=" + BuildText(item.GetKeyModel4()?.Key) + "; " + $"sourceEnabled={item.GetKeyModel4()?.IsEnabled}; attached={flag}; candidate={BuildText(stableIdModel?.DisplayName)}; candidateId={BuildText(stableIdModel?.StableId)}; " + "candidateInstall=" + BuildText(stableIdModel?.InstallLocation));
		}
	}

	private static void CleanupResourcesStableIdModelManager(IEnumerable<StableIdModelManager> items)
	{
		foreach (StableIdModelManager item in items.OrderBy((StableIdModelManager stableIdModelM30) => stableIdModelM30.GetStableIdModel().DisplayName, StringComparer.CurrentCultureIgnoreCase))
		{
			string text = string.Join(" || ", item.GetList().Select((KindModel kindModel31) => $"{kindModel31.Kind}:{BuildText(kindModel31.Name)}=>{BuildText(kindModel31.Path)} parent={BuildText(kindModel31.GetText3())}:{BuildText(kindModel31.GetText4())}"));
			string text2 = string.Join(" || ", item.GetList3().Select((KeyModel4 keyModel432) => $"{keyModel432.Type}:{BuildText(keyModel432.Name)} enabled={keyModel432.IsEnabled} path={BuildText(keyModel432.Path)} runs={BuildText(keyModel432.Runs)} clean={BuildText(keyModel432.CleanLaunchPath)}"));
			AppLogger.Info("[BackgroundProcesses][Diag][Row] app=" + BuildText(item.GetStableIdModel().DisplayName) + "; id=" + BuildText(item.GetStableIdModel().StableId) + "; install=" + BuildText(item.GetStableIdModel().InstallLocation) + "; " + $"tasks={item.CreateInt32()}; sources={item.GetList3().Count}; ports={item.CalculateValue()}; memory={item.CreateInt64()}; cycles={item.CreateUInt64()}; " + "activities=[" + text + "]; startupSources=[" + text2 + "]");
		}
	}

	private static string BuildText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			stringBuilder.Append(char.IsControl(c) ? ' ' : c);
		}
		return stringBuilder.ToString().Replace(Environment.NewLine, " ").Trim();
	}

	internal static List<StableIdModel> GetStableIdModel()
	{
		return Registry();
	}

	private static List<StableIdModel> Registry()
	{
		List<StableIdModel> list = new List<StableIdModel>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		List<StableIdModel> list2 = CreateStableIdModel().ToList();
		AppLogger.Info($"[BackgroundProcesses] InstalledApps.Registry completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list2.Count}");
		list.AddRange(list2);
		stopwatch.Restart();
		List<StableIdModel> list3 = CreateStableIdModel2().ToList();
		AppLogger.Info($"[BackgroundProcesses] InstalledApps.Uwp completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={list3.Count}");
		list.AddRange(list3);
		List<StableIdModel> list4 = ResolveStableIdModel(list);
		AppLogger.Info($"[BackgroundProcesses] InstalledApps.Merge completed; count={list4.Count}");
		return list4;
	}

	private static IEnumerable<StableIdModel> CreateStableIdModel()
	{
		RegistryHive[] array = new RegistryHive[2]
		{
			RegistryHive.LocalMachine,
			RegistryHive.CurrentUser
		};
		foreach (RegistryHive registryHive in array)
		{
			RegistryView[] array2 = new RegistryView[2]
			{
				RegistryView.Registry64,
				RegistryView.Registry32
			};
			foreach (RegistryView registryView in array2)
			{
				RegistryKey registryKey = null;
				try
				{
					registryKey = RegistryKey.OpenBaseKey(registryHive, registryView);
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall"))
					{
						if (registryKey2 == null)
						{
							continue;
						}
						string[] subKeyNames = registryKey2.GetSubKeyNames();
						int num = 0;
						while (true)
						{
							if (num < subKeyNames.Length)
							{
								string text = subKeyNames[num];
								StableIdModel stableIdModel = ReadRegistryValue(registryKey2, text, registryHive, registryView);
								if (stableIdModel != null)
								{
									yield return stableIdModel;
								}
								num++;
								continue;
							}
							goto end_IL_00a9;
						}
					}
					end_IL_00a9:;
				}
				finally
				{
					registryKey?.Dispose();
				}
			}
		}
	}

	private static StableIdModel ReadRegistryValue(RegistryKey registryKey, string text, RegistryHive hive, RegistryView registryView)
	{
		try
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
			if (registryKey2 == null)
			{
				return null;
			}
			object value = registryKey2.GetValue("DisplayIcon");
			string text2;
			if (value != null)
			{
				text2 = value.ToString();
				if (text2 != null)
				{
					goto IL_0032;
				}
			}
			text2 = string.Empty;
			goto IL_0032;
			IL_0076:
			string text3;
			string text4 = (string)text3;
			string text5;
			string text6;
			StableIdModel obj = new StableIdModel
			{
				Source = RegistryMode.Registry,
				RegistryPath = $"{hive}\\{registryView}\\Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\{text}",
				DisplayName = FormatText(registryKey2.GetValue("DisplayName")?.ToString(), text, text5, text6, text4)
			};
			object value2 = registryKey2.GetValue("Publisher");
			string text7;
			if (value2 != null)
			{
				text7 = value2.ToString();
				if (text7 != null)
				{
					goto IL_00eb;
				}
			}
			text7 = string.Empty;
			goto IL_00eb;
			IL_0054:
			string text8;
			text6 = (string)text8;
			object value3 = registryKey2.GetValue("QuietUninstallString");
			if (value3 != null)
			{
				text3 = value3.ToString();
				if (text3 != null)
				{
					goto IL_0076;
				}
			}
			text3 = string.Empty;
			goto IL_0076;
			IL_00eb:
			obj.Publisher = text7;
			object value4 = registryKey2.GetValue("DisplayVersion");
			string text9;
			if (value4 != null)
			{
				text9 = value4.ToString();
				if (text9 != null)
				{
					goto IL_0111;
				}
			}
			text9 = string.Empty;
			goto IL_0111;
			IL_0111:
			obj.DisplayVersion = text9;
			object value5 = registryKey2.GetValue("InstallLocation");
			string text10;
			if (value5 != null)
			{
				text10 = value5.ToString();
				if (text10 != null)
				{
					goto IL_0137;
				}
			}
			text10 = string.Empty;
			goto IL_0137;
			IL_0032:
			text5 = text2;
			object value6 = registryKey2.GetValue("UninstallString");
			if (value6 != null)
			{
				text8 = value6.ToString();
				if (text8 != null)
				{
					goto IL_0054;
				}
			}
			text8 = string.Empty;
			goto IL_0054;
			IL_0137:
			obj.InstallLocation = text10;
			obj.DisplayIcon = text5;
			obj.UninstallString = text6;
			obj.QuietUninstallString = text4;
			StableIdModel stableIdModel = obj;
			if (long.TryParse(registryKey2.GetValue("EstimatedSize")?.ToString(), out var result))
			{
				stableIdModel.EstimatedSizeKb = result;
			}
			string[] valueNames = registryKey2.GetValueNames();
			string text11;
			Dictionary<string, string> registryValues;
			string text12;
			for (int i = 0; i < valueNames.Length; registryValues[text11] = text12, i++)
			{
				text11 = valueNames[i];
				registryValues = stableIdModel.RegistryValues;
				object value7 = registryKey2.GetValue(text11);
				if (value7 != null)
				{
					text12 = value7.ToString();
					if (text12 != null)
					{
						continue;
					}
				}
				text12 = string.Empty;
			}
			if (string.IsNullOrWhiteSpace(stableIdModel.InstallLocation))
			{
				stableIdModel.InstallLocation = FormatText4(stableIdModel.DisplayIcon, stableIdModel.UninstallString);
			}
			return stableIdModel;
		}
		catch
		{
			return null;
		}
	}

	internal static string FormatText(string value, string text, string text2, string text3, string text4)
	{
		string text5 = FormatText2(value);
		if (!string.IsNullOrWhiteSpace(text5) && !Validate(text5))
		{
			return text5;
		}
		string[] array = new string[2] { text4, text3 };
		int num = 0;
		string text6;
		while (true)
		{
			if (num < array.Length)
			{
				text6 = FormatText2(IsWhitespace(array[num], "productName"));
				if (!string.IsNullOrWhiteSpace(text6) && !Validate(text6))
				{
					break;
				}
				num++;
				continue;
			}
			array = new string[3] { text2, text4, text3 };
			num = 0;
			string text7;
			while (true)
			{
				if (num < array.Length)
				{
					string value2 = array[num];
					if (!WindowsPathHelper.Validate2(value2))
					{
						text7 = FormatText2(WindowsPathHelper.FormatText4(value2));
						if (!string.IsNullOrWhiteSpace(text7) && !Validate(text7) && !ValidateString(text7))
						{
							break;
						}
					}
					num++;
					continue;
				}
				array = new string[3] { text2, text4, text3 };
				num = 0;
				string text8;
				while (true)
				{
					if (num < array.Length)
					{
						string value3 = array[num];
						if (!WindowsPathHelper.Validate2(value3))
						{
							text8 = FormatTextString(value3);
							if (!string.IsNullOrWhiteSpace(text8) && !Validate(text8) && !ValidateString(text8))
							{
								break;
							}
						}
						num++;
						continue;
					}
					return FormatText2(text);
				}
				return text8;
			}
			return text7;
		}
		return text6;
	}

	private static string IsWhitespace(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			string text2 = "--" + text;
			int num = 0;
			int i;
			while (true)
			{
				if (num < value.Length)
				{
					int num2 = value.IndexOf(text2, num, StringComparison.OrdinalIgnoreCase);
					if (num2 >= 0)
					{
						i = num2 + text2.Length;
						if (i >= value.Length || value[i] == '=' || char.IsWhiteSpace(value[i]))
						{
							break;
						}
						num = i;
						continue;
					}
					return string.Empty;
				}
				return string.Empty;
			}
			for (; i < value.Length && char.IsWhiteSpace(value[i]); i++)
			{
			}
			if (i < value.Length && value[i] == '=')
			{
				i++;
			}
			for (; i < value.Length && char.IsWhiteSpace(value[i]); i++)
			{
			}
			if (i >= value.Length)
			{
				return string.Empty;
			}
			if (value[i] == '"')
			{
				int num3 = value.IndexOf('"', i + 1);
				if (num3 <= i)
				{
					return value.Substring(i + 1);
				}
				return value.Substring(i + 1, num3 - i - 1);
			}
			int j;
			for (j = i; j < value.Length && !char.IsWhiteSpace(value[j]); j++)
			{
			}
			return value.Substring(i, j - i);
		}
		return string.Empty;
	}

	private static string FormatTextString(string value)
	{
		string text = WindowsPathHelper.FormatText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		try
		{
			return Path.GetFileNameWithoutExtension(text) ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string FormatText2(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim().Trim('"').Trim();
		}
		return string.Empty;
	}

	private static bool Validate(string value)
	{
		value = FormatText2(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (Guid.TryParse(value.Trim('{', '}'), out var _))
		{
			return true;
		}
		if (value.StartsWith("{", StringComparison.Ordinal) && value.IndexOf('}') > 0)
		{
			return true;
		}
		string[] array = value.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length >= 3 && array[0].Length >= 2 && array[0].Length <= 8 && array[0].All((char ch33) => char.IsUpper(ch33) || char.IsDigit(ch33)) && array.Skip(1).All((string value34) => value34.All(char.IsDigit)))
		{
			return true;
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		value = FormatText2(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = new string(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		switch (text)
		{
		default:
			if (!text.StartsWith("unins", StringComparison.Ordinal) && !(text == "update"))
			{
				return text == "updater";
			}
			break;
		case "setup":
		case "install":
		case "installer":
		case "uninstall":
		case "uninstaller":
			break;
		}
		return true;
	}

	private static IEnumerable<StableIdModel> CreateStableIdModel2()
	{
		List<PowerShellUtilsHelper.NameItem> list;
		try
		{
			list = PowerShellUtilsHelper.ResolveNameItem(enabled: false);
		}
		catch
		{
			yield break;
		}
		foreach (PowerShellUtilsHelper.NameItem item in list ?? new List<PowerShellUtilsHelper.NameItem>())
		{
			if (item != null && !string.IsNullOrWhiteSpace(item.Name))
			{
				yield return new StableIdModel
				{
					Source = RegistryMode.Uwp,
					StableId = "uwp:" + item.Name,
					DisplayName = (string.IsNullOrWhiteSpace(item.DisplayName) ? item.Name : item.DisplayName),
					InstallLocation = (item.InstallLocation ?? string.Empty),
					DisplayIcon = (item.InstallLocation ?? string.Empty),
					PackageName = item.Name
				};
			}
		}
	}

	private static List<KindModel> GetKindModel()
	{
		List<KindModel> list = new List<KindModel>();
		Dictionary<int, ProcessIdItem> dictionary = WmiSnapshot();
		LocalClosure localClosure = default(LocalClosure);
		localClosure.Cache = dictionary.ToDictionary((KeyValuePair<int, ProcessIdItem> keyValuePair35) => keyValuePair35.Key, (KeyValuePair<int, ProcessIdItem> keyValuePair36) => keyValuePair36.Value.GetNumber());
		localClosure._set = GuiPids();
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		localClosure.Count = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		foreach (ProcessIdItem value2 in dictionary.Values)
		{
			try
			{
				num++;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(value2.Name);
				if (__set.Contains(fileNameWithoutExtension))
				{
					num2++;
					continue;
				}
				if (localClosure._set.Contains(value2.ProcessId))
				{
					num3++;
					continue;
				}
				if (ContainsItem(value2.ProcessId, ref localClosure))
				{
					num4++;
					continue;
				}
				if (string.IsNullOrWhiteSpace(value2.ExecutablePath))
				{
					num5++;
					continue;
				}
				dictionary.TryGetValue(value2.GetNumber(), out var value);
				KindModel kindModel = new KindModel();
				kindModel.Kind = ProcessMode.Process;
				kindModel.Name = fileNameWithoutExtension;
				kindModel.Path = value2.ExecutablePath;
				kindModel.SetFlag(enabled: true);
				kindModel.ProcessId = value2.ProcessId;
				kindModel.SetNullable((value2.GetNumber() > 0) ? new int?(value2.GetNumber()) : null);
				string text;
				if (value != null)
				{
					text = value.Name;
					if (text != null)
					{
						goto IL_01a4;
					}
				}
				text = string.Empty;
				goto IL_01a4;
				IL_01c1:
				string text2;
				kindModel.SetText3((string)text2);
				kindModel.SetNumber(value2.GetNumber2());
				kindModel.SetNullableTimeSpan(value2.GetTimeSpan());
				kindModel.SetUInt64(TryResolve(value2.ProcessId, out var flag));
				KindModel kindModel2 = kindModel;
				ApplyKindModel(kindModel2);
				list.Add(kindModel2);
				if (list[list.Count - 1].GetUInt64() > 0L)
				{
					num6++;
				}
				else if (flag)
				{
					num7++;
				}
				else
				{
					num8++;
				}
				if (num % 50 == 0)
				{
					AppLogger.Info($"[BackgroundProcesses] Processes scan progress scanned={num}; result={list.Count}; elapsed={stopwatch.Elapsed.TotalMilliseconds:0}ms");
				}
				goto end_IL_00a4;
				IL_01a4:
				kindModel.SetText2(text);
				if (value != null)
				{
					text2 = value.ExecutablePath;
					if (text2 != null)
					{
						goto IL_01c1;
					}
				}
				text2 = string.Empty;
				goto IL_01c1;
				end_IL_00a4:;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString($"[BackgroundProcesses] Failed to read process activity for pid={value2?.ProcessId}; name={value2?.Name}", exception);
			}
		}
		AppLogger.Info("[BackgroundProcesses] Processes scan core completed " + $"in {stopwatch.Elapsed.TotalMilliseconds:0}ms; scanned={num}; result={list.Count}; " + $"skippedCritical={num2}; skippedGui={num3}; skippedGuiDescendant={num4}; " + $"skippedNoPath={num5}; parentCycles={localClosure.Count}");
		AppLogger.Info("[BackgroundProcesses] CpuCycles nativeLimited " + $"success={num6}; zero={num7}; fail={num8}");
		return list;
	}

	private static List<KindModel> ReadRegistryValue2()
	{
		List<KindModel> list = new List<KindModel>();
		Dictionary<string, int> dictionary = QueryWmi();
		foreach (ServiceController item in SvchostService.ConfigureWindowsService3())
		{
			try
			{
				if (item.Status == ServiceControllerStatus.Running && !ConfigureWindowsService(item))
				{
					string text = ReadRegistryValueString(item.ServiceName);
					using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + item.ServiceName);
					string text2 = (registryKey?.GetValue("ImagePath") as string) ?? text;
					string text3 = BackgroundProcessSafetyHelper.MatchPattern(item.ServiceName, text2);
					dictionary.TryGetValue(item.ServiceName, out var value);
					KindModel kindModel = new KindModel();
					kindModel.Kind = ProcessMode.Service;
					kindModel.Name = item.DisplayName ?? item.ServiceName;
					kindModel.Path = text;
					kindModel.Description = item.ServiceName;
					kindModel.SetFlag(enabled: true);
					kindModel.ProcessId = ((value > 0) ? new int?(value) : null);
					kindModel.SetKeyModel4((item.StartType == ServiceStartMode.Automatic) ? new KeyModel4
					{
						Key = "service:" + item.ServiceName,
						Name = item.ServiceName,
						Path = "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + item.ServiceName,
						Runs = text2,
						CleanLaunchPath = (string.IsNullOrEmpty(text3) ? FormatText3(text) : text3),
						IsEnabled = true,
						Type = BoosterX.UI.FileMode.Service
					} : null);
					KindModel kindModel2 = kindModel;
					ApplyKindModel(kindModel2);
					list.Add(kindModel2);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[BackgroundProcesses] Failed to read service activity for " + item?.ServiceName, exception);
			}
		}
		return list;
	}

	private static Dictionary<string, int> QueryWmi()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, ProcessId FROM Win32_Service WHERE State='Running'");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					object obj2 = item["Name"];
					string text;
					if (obj2 != null)
					{
						text = obj2.ToString();
						if (text != null)
						{
							goto IL_0050;
						}
					}
					text = string.Empty;
					goto IL_0050;
					IL_0050:
					string text2 = text;
					int num = CalculateValue2(item["ProcessId"]);
					if (!string.IsNullOrWhiteSpace(text2) && num > 0)
					{
						dictionary[text2] = num;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcesses] Failed to read running service process ids", exception);
		}
		return dictionary;
	}

	private static IEnumerable<KindModel> CreateKindModel(IEnumerable<AutoRunsControllerService.TypeItem> items)
	{
		foreach (AutoRunsControllerService.TypeItem item in items ?? Enumerable.Empty<AutoRunsControllerService.TypeItem>())
		{
			KindModel kindModel = new KindModel();
			kindModel.Kind = ((item.Type == BoosterX.UI.FileMode.Task) ? ProcessMode.Task : ProcessMode.Autorun);
			kindModel.Name = item.Name;
			kindModel.Path = FormatText3(item.Runs);
			kindModel.Description = item.Description;
			kindModel.SetKeyModel4(ResolveKeyModel4(item));
			KindModel kindModel2 = kindModel;
			ApplyKindModel(kindModel2);
			yield return kindModel2;
		}
	}

	private static void ApplyKindModel(KindModel kindModel)
	{
		string text = WindowsPathHelper.FormatText(kindModel?.Path);
		if (kindModel != null && !string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			try
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
				kindModel.SetText(versionInfo.CompanyName ?? string.Empty);
				kindModel.SetTextString(versionInfo.ProductName ?? string.Empty);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[BackgroundProcesses] Failed to read file metadata for " + text, exception);
			}
		}
	}

	internal static bool IsValidTypeItem(AutoRunsControllerService.TypeItem typeItem)
	{
		if (typeItem == null)
		{
			return false;
		}
		return !typeItem.Status.GetValueOrDefault();
	}

	private static KeyModel4 ResolveKeyModel4(AutoRunsControllerService.TypeItem typeItem)
	{
		if (typeItem == null)
		{
			return null;
		}
		return new KeyModel4
		{
			Key = $"{typeItem.Type}:{typeItem.ARPath}:{typeItem.Name}",
			Name = typeItem.Name,
			Path = typeItem.ARPath,
			Runs = typeItem.Runs,
			CleanLaunchPath = FormatText3(typeItem.Runs),
			IsEnabled = IsValidTypeItem(typeItem),
			Type = typeItem.Type
		};
	}

	private static string FormatText3(string value)
	{
		return WindowsPathHelper.FormatText(value);
	}

	internal static string ReadRegistryValueString(string value)
	{
		using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
		string text;
		if (registryKey != null)
		{
			object value2 = registryKey.GetValue("ImagePath");
			if (value2 != null)
			{
				text = value2.ToString();
				if (text != null)
				{
					goto IL_003c;
				}
			}
		}
		text = string.Empty;
		goto IL_003c;
		IL_003c:
		string text2 = WindowsPathHelper.FormatText(text);
		if (text2.EndsWith("svchost.exe", StringComparison.OrdinalIgnoreCase))
		{
			using (RegistryKey registryKey2 = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value + "\\Parameters"))
			{
				string text3;
				if (registryKey2 != null)
				{
					object value3 = registryKey2.GetValue("ServiceDll");
					if (value3 != null)
					{
						text3 = value3.ToString();
						if (text3 != null)
						{
							goto IL_0091;
						}
					}
				}
				text3 = string.Empty;
				goto IL_0091;
				IL_0091:
				return WindowsPathHelper.FormatText(text3);
			}
		}
		return text2;
	}

	private static Dictionary<int, ProcessIdItem> WmiSnapshot()
	{
		Dictionary<int, ProcessIdItem> dictionary = new Dictionary<int, ProcessIdItem>();
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT ProcessId, ParentProcessId, Name, ExecutablePath, WorkingSetSize, KernelModeTime, UserModeTime FROM Win32_Process");
			try
			{
				using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator())
				{
					ManagementObject managementObject;
					int num;
					ulong num2;
					ulong num3;
					ProcessIdItem processIdItem;
					string text2;
					for (; managementObjectEnumerator.MoveNext(); processIdItem.ExecutablePath = text2, processIdItem.SetNumberInt64(CalculateValue(managementObject["WorkingSetSize"])), processIdItem.SetTimeSpan(TimeSpan.FromTicks(CalculateValueUInt64(num2 + num3))), dictionary[num] = processIdItem)
					{
						managementObject = (ManagementObject)managementObjectEnumerator.Current;
						num = (int)(uint)managementObject["ProcessId"];
						num2 = CalculateValue3(managementObject["KernelModeTime"]);
						num3 = CalculateValue3(managementObject["UserModeTime"]);
						processIdItem = new ProcessIdItem();
						processIdItem.ProcessId = num;
						processIdItem.SetNumber((int)(uint)managementObject["ParentProcessId"]);
						object obj = managementObject["Name"];
						string text;
						if (obj != null)
						{
							text = obj.ToString();
							if (text != null)
							{
								goto IL_00b3;
							}
						}
						text = string.Empty;
						goto IL_00b3;
						IL_00b3:
						processIdItem.Name = text;
						object obj2 = managementObject["ExecutablePath"];
						if (obj2 != null)
						{
							text2 = obj2.ToString();
							if (text2 != null)
							{
								continue;
							}
						}
						text2 = string.Empty;
					}
				}
				AppLogger.Info($"[BackgroundProcesses] Processes.WmiSnapshot completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={dictionary.Count}");
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcesses] Processes.WmiSnapshot failed", exception);
		}
		return dictionary;
	}

	private static HashSet<int> GuiPids()
	{
		HashSet<int> hashSet = new HashSet<int>();
		Process[] array = Array.Empty<Process>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			array = Process.GetProcesses();
			Process[] array2 = array;
			foreach (Process process in array2)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero)
					{
						hashSet.Add(process.Id);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcesses] Processes.GuiPids failed", exception);
		}
		finally
		{
			Process[] array2 = array;
			foreach (Process process2 in array2)
			{
				try
				{
					process2.Dispose();
				}
				catch
				{
				}
			}
		}
		AppLogger.Info($"[BackgroundProcesses] Processes.GuiPids completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={hashSet.Count}");
		return hashSet;
	}

	private static ulong TryResolve(int value, out bool flag)
	{
		flag = false;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = PManagerX.OpenProcess(4096u, inheritHandle: false, value);
			if (!(intPtr == IntPtr.Zero) && PManagerX.QueryProcessCycleTime(intPtr, out var cycles))
			{
				flag = true;
				return cycles;
			}
			return 0uL;
		}
		catch
		{
			return 0uL;
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				PManagerX.CloseHandle(intPtr);
			}
		}
	}

	private static long CalculateValue(object value)
	{
		try
		{
			return (value == null) ? 0L : Convert.ToInt64(value);
		}
		catch
		{
			return 0L;
		}
	}

	private static int CalculateValue2(object value)
	{
		try
		{
			return (value != null) ? Convert.ToInt32(value) : 0;
		}
		catch
		{
			return 0;
		}
	}

	private static ulong CalculateValue3(object value)
	{
		try
		{
			return (value == null) ? 0uL : Convert.ToUInt64(value);
		}
		catch
		{
			return 0uL;
		}
	}

	private static long CalculateValueUInt64(ulong value)
	{
		if (value <= long.MaxValue)
		{
			return (long)value;
		}
		return long.MaxValue;
	}

	private static Task<T> LoadAsync<T>(string value, Func<T> selector, TimeSpan timeout, T item4, CancellationToken cancellationToken)
	{
		return LoadAsyncString(value, () => Task.Run(selector, cancellationToken), timeout, item4, cancellationToken);
	}

	internal static async Task<T> LoadAsyncString<T>(string value, Func<Task<T>> selector, TimeSpan timeout, T item4, CancellationToken cancellationToken)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AppLogger.Info("[BackgroundProcesses] " + value + " scan started");
		bool isEnabled = false;
		try
		{
			T val = await CancellationTokenHelper.LoadAsync((CancellationToken cancellationTo59) => selector(), cancellationToken, timeout, delegate
			{
				isEnabled = true;
				AppLogger.Warn($"[BackgroundProcesses] {value} scan timed out after {timeout.TotalSeconds:0.#}s");
				return item4;
			}, delegate(Task<T> task61)
			{
				RunActionString(value, task61, stopwatch);
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (!isEnabled)
			{
				AppLogger.Info($"[BackgroundProcesses] {value} scan completed in {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={CalculateValue4(val)}");
			}
			T val2 = val;
			return (val2 != null) ? val2 : item4;
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"[BackgroundProcesses] {value} scan failed after {stopwatch.Elapsed.TotalMilliseconds:0}ms", exception);
			return item4;
		}
	}

	private static void RunActionString<T>(string value, Task<T> task, Stopwatch stopwatch)
	{
		task.ContinueWith(delegate(Task<T> task63)
		{
			if (task63.IsFaulted)
			{
				AppLogger.WarnString($"[BackgroundProcesses] {value} scan failed after timeout at {stopwatch.Elapsed.TotalMilliseconds:0}ms", task63.Exception);
			}
			else if (task63.IsCanceled)
			{
				AppLogger.Warn($"[BackgroundProcesses] {value} scan was canceled after timeout at {stopwatch.Elapsed.TotalMilliseconds:0}ms");
			}
			else
			{
				AppLogger.Warn($"[BackgroundProcesses] {value} scan completed after timeout at {stopwatch.Elapsed.TotalMilliseconds:0}ms; count={CalculateValue4(task63.Result)}");
			}
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
	}

	private static int CalculateValue4<T>(T item)
	{
		if (!((object)item is ICollection collection))
		{
			return -1;
		}
		return collection.Count;
	}

	private static bool ConfigureWindowsService(ServiceController serviceController)
	{
		return (serviceController.ServiceType & (ServiceType.Adapter | ServiceType.FileSystemDriver | ServiceType.KernelDriver | ServiceType.RecognizerDriver)) != 0;
	}

	internal static string FormatText4(string value, string text)
	{
		string text2 = WindowsPathHelper.FormatText(value);
		if (string.IsNullOrWhiteSpace(text2) || WindowsPathHelper.Validate2(text2))
		{
			text2 = WindowsPathHelper.FormatText(text);
		}
		if (!string.IsNullOrWhiteSpace(text2) && !WindowsPathHelper.Validate2(text2))
		{
			try
			{
				return File.Exists(text2) ? (Path.GetDirectoryName(text2) ?? string.Empty) : (Path.GetDirectoryName(text2) ?? string.Empty);
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	private static string FormatTextStableIdModel(StableIdModel stableIdModel)
	{
		if (stableIdModel.Source == RegistryMode.Uwp && !string.IsNullOrWhiteSpace(stableIdModel.PackageName))
		{
			return "uwp:" + stableIdModel.PackageName.ToLowerInvariant();
		}
		string text = WindowsPathHelper.FormatTextString(stableIdModel.InstallLocation);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return "path:" + text.ToLowerInvariant();
		}
		return "name:" + stableIdModel.DisplayName.ToLowerInvariant() + ":" + stableIdModel.Publisher.ToLowerInvariant();
	}

	private static void ApplyStableIdModel2(StableIdModel stableIdModel, StableIdModel stableIdModel2)
	{
		if (string.IsNullOrWhiteSpace(stableIdModel.Publisher))
		{
			stableIdModel.Publisher = stableIdModel2.Publisher;
		}
		if (string.IsNullOrWhiteSpace(stableIdModel.DisplayVersion))
		{
			stableIdModel.DisplayVersion = stableIdModel2.DisplayVersion;
		}
		if (string.IsNullOrWhiteSpace(stableIdModel.InstallLocation))
		{
			stableIdModel.InstallLocation = stableIdModel2.InstallLocation;
		}
		if (string.IsNullOrWhiteSpace(stableIdModel.DisplayIcon))
		{
			stableIdModel.DisplayIcon = stableIdModel2.DisplayIcon;
		}
		if (string.IsNullOrWhiteSpace(stableIdModel.UninstallString))
		{
			stableIdModel.UninstallString = stableIdModel2.UninstallString;
		}
		if (string.IsNullOrWhiteSpace(stableIdModel.QuietUninstallString))
		{
			stableIdModel.QuietUninstallString = stableIdModel2.QuietUninstallString;
		}
		if (stableIdModel.EstimatedSizeKb == 0L)
		{
			stableIdModel.EstimatedSizeKb = stableIdModel2.EstimatedSizeKb;
		}
	}

	private static T Compute<T>(Func<T> selector)
	{
		try
		{
			return selector();
		}
		catch
		{
			return default(T);
		}
	}

	internal static bool ContainsItem(int value, ref LocalClosure localClosure)
	{
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		int value2;
		while (localClosure.Cache.TryGetValue(value, out value2) && value2 != 0 && num < 128)
		{
			if (value2 != value && hashSet.Add(value2))
			{
				if (!localClosure._set.Contains(value2))
				{
					value = value2;
					num++;
					continue;
				}
				return true;
			}
			localClosure.Count++;
			return false;
		}
		return false;
	}
}
