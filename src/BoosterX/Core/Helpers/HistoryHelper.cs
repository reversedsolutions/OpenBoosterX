using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.GameFinder;
using BoosterX.UI;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class HistoryHelper
{
	internal sealed class VersionItem
	{
		private string _text = string.Empty;

		public string Version { get; set; } = string.Empty;


		public int Count { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}
	}

	internal sealed class SourceItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		public string Source { get; set; } = string.Empty;


		public string Name { get; set; } = string.Empty;


		public string Publisher { get; set; } = string.Empty;


		public string Version { get; set; } = string.Empty;


		public int Count { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}
	}

	internal sealed class NameItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		public string Name { get; set; } = string.Empty;


		public string Version { get; set; } = string.Empty;


		public string Date { get; set; } = string.Empty;


		public int Count { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}
	}

	private static readonly Regex _regex = new Regex("KB\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"DISPLAY", "SYSTEM", "PROCESSOR", "HDC", "SCSIADAPTER", "NET", "MEDIA", "USB", "HIDCLASS", "BLUETOOTH",
		"BATTERY"
	};

	public static async Task<SchemaVersionDto2> ResolveSchemaVersionDto2Async(IProgress<TotalRecord> progress, CancellationToken cancellationToken)
	{
		KindModel10[] array = new KindModel10[16];
		KindModel10 kindModel = new KindModel10();
		kindModel.Kind = WindowsMode.Windows;
		kindModel.Name = "Windows";
		kindModel.SetFunc(ReadRegistryValue);
		array[0] = kindModel;
		KindModel10 kindModel2 = new KindModel10();
		kindModel2.Kind = WindowsMode.WindowsUpdates;
		kindModel2.Name = "Windows Updates";
		kindModel2.SetFunc(QueryWmi);
		array[1] = kindModel2;
		KindModel10 kindModel3 = new KindModel10();
		kindModel3.Kind = WindowsMode.Hardware;
		kindModel3.Name = "Hardware";
		kindModel3.SetFunc(GetKindDto);
		array[2] = kindModel3;
		KindModel10 kindModel4 = new KindModel10();
		kindModel4.Kind = WindowsMode.Drivers;
		kindModel4.Name = "Drivers";
		kindModel4.SetFunc(QueryWmi2);
		array[3] = kindModel4;
		KindModel10 kindModel5 = new KindModel10();
		kindModel5.Kind = WindowsMode.DeviceManagerMsi;
		kindModel5.Name = "Device Manager (MSI)";
		kindModel5.SetFuncCancellationToken(ResolveKindDtoAsyncCancellationToken);
		array[4] = kindModel5;
		KindModel10 kindModel6 = new KindModel10();
		kindModel6.Kind = WindowsMode.Monitors;
		kindModel6.Name = "Monitors";
		kindModel6.SetFunc(GetKindDto2);
		array[5] = kindModel6;
		KindModel10 kindModel7 = new KindModel10();
		kindModel7.Kind = WindowsMode.InstalledPrograms;
		kindModel7.Name = "Installed Programs";
		kindModel7.SetFunc(ReadRegistryValue2);
		array[6] = kindModel7;
		KindModel10 kindModel8 = new KindModel10();
		kindModel8.Kind = WindowsMode.RunningProcesses;
		kindModel8.Name = "Running Processes";
		kindModel8.SetFunc(GetKindDto3);
		array[7] = kindModel8;
		KindModel10 kindModel9 = new KindModel10();
		kindModel9.Kind = WindowsMode.Memory;
		kindModel9.Name = "Memory";
		kindModel9.SetFunc(HistoryHelper2.QueryWmi);
		array[8] = kindModel9;
		KindModel10 kindModel10 = new KindModel10();
		kindModel10.Kind = WindowsMode.PageFile;
		kindModel10.Name = "Page File";
		kindModel10.SetFunc(HistoryHelper2.GetKindDto);
		array[9] = kindModel10;
		KindModel10 kindModel11 = new KindModel10();
		kindModel11.Kind = WindowsMode.RunningServices;
		kindModel11.Name = "Running Services";
		kindModel11.SetFunc(ConfigureWindowsService);
		array[10] = kindModel11;
		KindModel10 kindModel12 = new KindModel10();
		kindModel12.Kind = WindowsMode.Games;
		kindModel12.Name = "Games";
		kindModel12.SetFunc(GetKindDto5);
		array[11] = kindModel12;
		KindModel10 kindModel13 = new KindModel10();
		kindModel13.Kind = WindowsMode.Autoruns;
		kindModel13.Name = "Autoruns";
		kindModel13.SetFunc(GetKindDto4);
		array[12] = kindModel13;
		KindModel10 kindModel14 = new KindModel10();
		kindModel14.Kind = WindowsMode.MyTweaks;
		kindModel14.Name = "My Tweaks";
		kindModel14.SetFunc(HistoryHelper2.ReadFile);
		array[13] = kindModel14;
		KindModel10 kindModel15 = new KindModel10();
		kindModel15.Kind = WindowsMode.BackgroundActivity;
		kindModel15.Name = "Background Activity";
		kindModel15.SetFuncCancellationToken(HistoryHelper2.ResolveKindDtoAsync);
		kindModel15.SetNullable(TimeSpan.FromSeconds(60.0));
		array[14] = kindModel15;
		KindModel10 kindModel16 = new KindModel10();
		kindModel16.Kind = WindowsMode.BiosSettings;
		kindModel16.Name = "BIOS Settings";
		kindModel16.SetFuncCancellationToken(HistoryHelper2.ResolveKindDtoAsyncCancellationToken);
		kindModel16.SetNullable(TimeSpan.FromSeconds(60.0));
		array[15] = kindModel16;
		KindModel10[] array2 = array;
		KindModel10[] array3 = array2;
		foreach (KindModel10 kindModel17 in array3)
		{
			kindModel17.IsEnabled = HistoryCaptureWindowsHelper.IsValidWindowsMode(kindModel17.Kind);
		}
		return await ResolveSchemaVersionDto2AsyncKindModel10(array2, progress, cancellationToken, TimeSpan.FromSeconds(25.0));
	}

	internal static async Task<SchemaVersionDto2> ResolveSchemaVersionDto2AsyncKindModel10(IReadOnlyList<KindModel10> items, IProgress<TotalRecord> progress, CancellationToken cancellationToken, TimeSpan timeout)
	{
		if (items == null)
		{
			throw new ArgumentNullException("collectors");
		}
		ConcurrentDictionary<WindowsMode, KindDto> cache = new ConcurrentDictionary<WindowsMode, KindDto>();
		SemaphoreSlim semaphore = new SemaphoreSlim(4, 4);
		int count = 0;
		await Task.WhenAll(((IEnumerable<KindModel10>)items).Select((Func<KindModel10, Task>)async delegate(KindModel10 kindModel106)
		{
			await semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				ConcurrentDictionary<WindowsMode, KindDto> concurrentDictionary = cache;
				WindowsMode kind = kindModel106.Kind;
				concurrentDictionary[kind] = await ResolveKindDtoAsync(kindModel106, timeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				semaphore.Release();
				int count2 = Interlocked.Increment(ref count);
				progress?.Report(new TotalRecord(kindModel106.Name, count2, items.Count));
			}
		}).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		SchemaVersionDto2 obj = new SchemaVersionDto2
		{
			CapturedAtUtc = DateTime.UtcNow
		};
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		string text;
		if ((object)version != null)
		{
			text = version.ToString();
			if (text != null)
			{
				goto IL_0162;
			}
		}
		text = string.Empty;
		goto IL_0162;
		IL_0162:
		obj.BoosterXVersion = text;
		obj.Sections = items.Select((KindModel10 kindModel107) => (!cache.TryGetValue(kindModel107.Kind, out var value)) ? CreateKindDtoWindowsMode(kindModel107.Kind, "missing") : value).ToList();
		return obj;
	}

	private static async Task<KindDto> ResolveKindDtoAsync(KindModel10 kindModel10, TimeSpan timeout, CancellationToken cancellationToken)
	{
		if (kindModel10 == null)
		{
			return CreateKindDtoWindowsMode(WindowsMode.Windows, "missing-collector");
		}
		if (!kindModel10.IsEnabled)
		{
			return CreateKindDtoWindowsMode(kindModel10.Kind, "disabled-by-user");
		}
		if (kindModel10.GetFunc() != null || kindModel10.GetFunc2() != null)
		{
			TimeSpan valueOrDefault = kindModel10.GetNullable().GetValueOrDefault(timeout);
			try
			{
				return (await CancellationTokenHelper.LoadAsync((CancellationToken cancellationTo52) => (kindModel10.GetFunc2() == null) ? Task.Run(kindModel10.GetFunc(), cancellationTo52) : kindModel10.GetFunc2()(cancellationTo52), cancellationToken, valueOrDefault, delegate
				{
					AppLogger.Warn($"[History] {kindModel10.Kind} snapshot collector timed out");
					return CreateKindDtoWindowsMode(kindModel10.Kind, "timeout");
				}, delegate(Task<KindDto> task54)
				{
					ApplyWindowsMode(kindModel10.Kind, task54);
				}).ConfigureAwait(continueOnCapturedContext: false)) ?? CreateKindDtoWindowsMode(kindModel10.Kind, "empty");
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				AppLogger.WarnString($"[History] {kindModel10.Kind} snapshot collector failed", ex2);
				return CreateKindDtoWindowsMode(kindModel10.Kind, ex2.GetType().Name);
			}
		}
		return CreateKindDtoWindowsMode(kindModel10.Kind, "missing-collector");
	}

	private static void ApplyWindowsMode(WindowsMode windowsMode, Task<KindDto> task)
	{
		task.ContinueWith(delegate(Task<KindDto> task50)
		{
			if (task50.IsFaulted)
			{
				AppLogger.WarnString($"[History] {windowsMode} snapshot collector failed after timeout", task50.Exception);
			}
			else if (!task50.IsCanceled)
			{
				AppLogger.Debug($"[History] {windowsMode} snapshot collector completed after timeout");
			}
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
	}

	private static KindDto ReadRegistryValue()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Windows);
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", writable: false);
		AddEntry(kindDto, "windows:product", "Windows", FormatText7(new string[2]
		{
			ReadRegistryValue3(registryKey, "ProductName"),
			ReadRegistryValue3(registryKey, "DisplayVersion")
		}));
		AddEntry(kindDto, "windows:build", "Build", ReadRegistryValueRegistryKey(registryKey));
		AddEntry(kindDto, "windows:edition", "Edition", ReadRegistryValue3(registryKey, "EditionID"));
		AddEntry(kindDto, "windows:installation", "Installation type", ReadRegistryValue3(registryKey, "InstallationType"));
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT InstallDate, LastBootUpTime FROM Win32_OperatingSystem");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						AddEntry(kindDto, "windows:installed", "Installed", FormatText2(managementObject["InstallDate"]));
						AddEntry(kindDto, "windows:lastboot", "Last boot", FormatText2(managementObject["LastBootUpTime"]));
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
			AppLogger.WarnString("[History] Failed to read Windows boot metadata", exception);
			kindDto.State = (State13)1;
			kindDto.ErrorCode = "os-metadata";
		}
		return kindDto;
	}

	private static KindDto QueryWmi()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.WindowsUpdates);
		Dictionary<string, NameDto6> dictionary = new Dictionary<string, NameDto6>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT HotFixID, Description, InstalledOn FROM Win32_QuickFixEngineering");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					using (item)
					{
						string text = NormalizeText(item["HotFixID"]?.ToString());
						if (!string.IsNullOrWhiteSpace(text))
						{
							string text2 = FormatText3(item["InstalledOn"]?.ToString());
							dictionary[text] = ResolveNameDto62("update:" + text.ToUpperInvariant(), text, text2, new Dictionary<string, string>
							{
								["description"] = NormalizeText(item["Description"]?.ToString()),
								["installedOn"] = text2
							}, "history.update-installed");
						}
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
			AppLogger.WarnString("[History] QFE update inventory failed", exception);
			kindDto.State = (State13)1;
			kindDto.ErrorCode = "qfe";
		}
		MatchPattern(dictionary, kindDto);
		kindDto.Entries = dictionary.Values.OrderBy((NameDto6 nameDto612) => nameDto612.Name, StringComparer.OrdinalIgnoreCase).ToList();
		return kindDto;
	}

	private static void MatchPattern(Dictionary<string, NameDto6> map, KindDto kindDto)
	{
		object obj = null;
		object obj2 = null;
		object obj3 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Microsoft.Update.Session");
			if (typeFromProgID == null)
			{
				return;
			}
			obj = Activator.CreateInstance(typeFromProgID);
			dynamic val = obj;
			obj2 = val.CreateUpdateSearcher();
			dynamic val2 = obj2;
			int num = Math.Min((int)val2.GetTotalHistoryCount(), 500);
			obj3 = val2.QueryHistory(0, num);
			dynamic val3 = obj3;
			for (int i = 0; i < num; i++)
			{
				dynamic val4 = val3.Item(i);
				try
				{
					bool flag;
					if (!(flag = (int)val4.Operation != 1))
					{
						int num2 = (int)val4.ResultCode;
						bool flag2 = (uint)(num2 - 2) <= 1u;
						flag = !flag2;
					}
					if (!flag)
					{
						string text = NormalizeText((string)val4.Title);
						Match match = _regex.Match(text ?? string.Empty);
						string text2 = (match.Success ? match.Value.ToUpperInvariant() : ComputeHash(text));
						string text3 = ((DateTime)val4.Date).ToLocalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
						if (!map.ContainsKey(text2))
						{
							map[text2] = ResolveNameDto62("update:" + text2, match.Success ? text2 : text, text3, new Dictionary<string, string>
							{
								["title"] = text,
								["installedOn"] = text3
							}, "history.update-installed");
						}
					}
				}
				finally
				{
					HistoryHelper.RunAction(val4);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[History] Windows Update history inventory failed", exception);
			kindDto.State = (State13)1;
			if (kindDto.ErrorCode == null)
			{
				kindDto.ErrorCode = "wua";
			}
		}
		finally
		{
			RunAction(obj3);
			RunAction(obj2);
			RunAction(obj);
		}
	}

	private static KindDto GetKindDto()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Hardware);
		QueryWmiKindDto(kindDto, "SELECT Name, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor", delegate(ManagementObject managementObje13)
		{
			string text11 = NormalizeText(managementObje13["Name"]?.ToString());
			string text12 = NormalizeText(managementObje13["NumberOfCores"]?.ToString());
			string text13 = NormalizeText(managementObje13["NumberOfLogicalProcessors"]?.ToString());
			return ResolveNameDto62("hardware:cpu", "CPU", text11 + " · " + text12 + "C/" + text13 + "T", null, null);
		});
		QueryWmiKindDto(kindDto, "SELECT Name, AdapterRAM FROM Win32_VideoController", delegate(ManagementObject managementObje14)
		{
			string text10 = NormalizeText(managementObje14["Name"]?.ToString());
			return ResolveNameDto62("hardware:gpu:" + ComputeHash(text10), "GPU", text10, null, null);
		});
		QueryWmiKindDto(kindDto, "SELECT Manufacturer, Product FROM Win32_BaseBoard", delegate(ManagementObject managementObje15)
		{
			string text9 = FormatText7(new string[2]
			{
				NormalizeText(managementObje15["Manufacturer"]?.ToString()),
				NormalizeText(managementObje15["Product"]?.ToString())
			});
			return ResolveNameDto62("hardware:baseboard", "Motherboard", text9, null, null);
		});
		QueryWmiKindDto(kindDto, "SELECT Manufacturer, SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS", delegate(ManagementObject managementObje16)
		{
			string text7 = FormatText7(new string[2]
			{
				NormalizeText(managementObje16["Manufacturer"]?.ToString()),
				NormalizeText(managementObje16["SMBIOSBIOSVersion"]?.ToString())
			});
			string text8 = FormatText2(managementObje16["ReleaseDate"]);
			return ResolveNameDto62("hardware:bios", "BIOS", FormatText7(new string[2] { text7, text8 }), null, null);
		});
		QueryWmiKindDto(kindDto, "SELECT Index, Model, InterfaceType, Size FROM Win32_DiskDrive", delegate(ManagementObject managementObje17)
		{
			string text4 = NormalizeText(managementObje17["Model"]?.ToString());
			string text5 = FormatText4(managementObje17["Size"]);
			string text6 = NormalizeText(managementObje17["InterfaceType"]?.ToString());
			return ResolveNameDto62("hardware:disk:" + ComputeHash(text4 + "|" + managementObje17["Index"]), string.Format("Disk {0}", managementObje17["Index"]), FormatText7(new string[3] { text4, text6, text5 }), null, null);
		});
		QueryWmiKindDto(kindDto, "SELECT DeviceID, Size, FreeSpace, FileSystem FROM Win32_LogicalDisk WHERE DriveType=3", delegate(ManagementObject managementObje18)
		{
			string text = NormalizeText(managementObje18["DeviceID"]?.ToString());
			string text2 = FormatText4(managementObje18["Size"]);
			string text3 = FormatText4(managementObje18["FreeSpace"]);
			return ResolveNameDto62("hardware:volume:" + ComputeHash(text), "Volume " + text, text3 + " free of " + text2 + " · " + NormalizeText(managementObje18["FileSystem"]?.ToString()), null, null);
		});
		return kindDto;
	}

	private static KindDto QueryWmi2()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Drivers);
		Dictionary<string, NameItem> dictionary = new Dictionary<string, NameItem>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT DeviceName, DeviceClass, DriverProviderName, DriverVersion, DriverDate, InfName FROM Win32_PnPSignedDriver");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					using (item)
					{
						string text = NormalizeText(item["DeviceClass"]?.ToString());
						if (!__set.Contains(text))
						{
							continue;
						}
						string text2 = NormalizeText(item["DeviceName"]?.ToString());
						if (!string.IsNullOrWhiteSpace(text2))
						{
							string text3 = NormalizeText(item["DriverVersion"]?.ToString());
							string text4 = FormatText2(item["DriverDate"]);
							string text5 = NormalizeText(item["DriverProviderName"]?.ToString());
							string text6 = NormalizeText(item["InfName"]?.ToString());
							string key = string.Join("|", text2, text, text5, text3, text4, text6);
							if (!dictionary.TryGetValue(key, out var value))
							{
								NameItem nameItem = new NameItem();
								nameItem.Name = text2;
								nameItem.SetText(text);
								nameItem.SetTextString(text5);
								nameItem.Version = text3;
								nameItem.Date = text4;
								nameItem.SetText2(text6);
								value = (dictionary[key] = nameItem);
							}
							value.Count++;
						}
					}
				}
				kindDto.Entries = dictionary.Select((KeyValuePair<string, NameItem> keyValuePair19) => ResolveNameDto62("driver:" + ComputeHash(keyValuePair19.Key), keyValuePair19.Value.Name, FormatText6(FormatText7(new string[2]
				{
					keyValuePair19.Value.Version,
					keyValuePair19.Value.Date
				}), keyValuePair19.Value.Count), new Dictionary<string, string>
				{
					["class"] = keyValuePair19.Value.GetText(),
					["provider"] = keyValuePair19.Value.GetText2(),
					["version"] = keyValuePair19.Value.Version,
					["date"] = keyValuePair19.Value.Date,
					["inf"] = keyValuePair19.Value.GetText3(),
					["count"] = keyValuePair19.Value.Count.ToString(CultureInfo.InvariantCulture)
				}, null)).OrderBy((NameDto6 nameDto620) => nameDto620.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy((NameDto6 nameDto621) => nameDto621.Value, StringComparer.CurrentCultureIgnoreCase)
					.ToList();
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			ApplyKindDto2(kindDto, "drivers", exception);
		}
		return kindDto;
	}

	private static async Task<KindDto> ResolveKindDtoAsyncCancellationToken(CancellationToken cancellationToken)
	{
		KindDto kindDto = CreateKindDto(WindowsMode.DeviceManagerMsi);
		kindDto.Entries = (await new IReadOnlyListProviderManager(new ReadOnlyListHandler()).ResolveReadOnlyListAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Where((DeviceIdModel deviceIdModel22) => !string.IsNullOrWhiteSpace(deviceIdModel22.DeviceInstancePath)).GroupBy((DeviceIdModel deviceIdModel23) => deviceIdModel23.DeviceInstancePath, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, DeviceIdModel> grouping24) => grouping24.First())
			.Select((DeviceIdModel deviceIdModel25) => ResolveNameDto62("device-manager-msi:" + ComputeHash(deviceIdModel25.DeviceInstancePath), FormatText8(new string[2] { deviceIdModel25.Name, deviceIdModel25.DeviceInstancePath }), FormatText(deviceIdModel25.CurrentMode) + " | " + NormalizeText(deviceIdModel25.CurrentAffinityMask) + " | " + deviceIdModel25.CurrentPriority.ToString(CultureInfo.InvariantCulture), null, null))
			.OrderBy((NameDto6 nameDto626) => nameDto626.Name, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		return kindDto;
	}

	private static string FormatText(MsiXMode msiXMode)
	{
		return msiXMode switch
		{
			MsiXMode.Msi => "MSI", 
			MsiXMode.MsiX => "MSI-X", 
			_ => "Legacy", 
		};
	}

	private static KindDto GetKindDto2()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Monitors);
		try
		{
			int num = 0;
			foreach (PManagerX.MonitorModel monitor in PManagerX.GetMonitors())
			{
				num++;
				string value = NormalizeText(monitor.DeviceName);
				kindDto.Entries.Add(ResolveNameDto62("monitor:" + ComputeHash(value), $"Monitor {num}", $"{monitor.Width}×{monitor.Height} · {monitor.CurrentRefreshRate} Hz · {monitor.BitsPerPel} bpp", new Dictionary<string, string>
				{
					["resolution"] = $"{monitor.Width}x{monitor.Height}",
					["refreshRate"] = monitor.CurrentRefreshRate.ToString(CultureInfo.InvariantCulture),
					["bitsPerPixel"] = monitor.BitsPerPel.ToString(CultureInfo.InvariantCulture),
					["maximum"] = $"{monitor.MaxWidth}x{monitor.MaxHeight}@{monitor.MaxRefreshRate}"
				}, null));
			}
		}
		catch (Exception exception)
		{
			ApplyKindDto2(kindDto, "monitors", exception);
		}
		return kindDto;
	}

	private static KindDto ReadRegistryValue2()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.InstalledPrograms);
		Dictionary<string, SourceItem> dictionary = new Dictionary<string, SourceItem>(StringComparer.OrdinalIgnoreCase);
		RegistryHive[] array = new RegistryHive[2]
		{
			RegistryHive.LocalMachine,
			RegistryHive.CurrentUser
		};
		foreach (RegistryHive hKey in array)
		{
			RegistryView[] array2 = new RegistryView[2]
			{
				RegistryView.Registry64,
				RegistryView.Registry32
			};
			foreach (RegistryView view in array2)
			{
				try
				{
					using RegistryKey registryKey = RegistryKey.OpenBaseKey(hKey, view);
					using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall", writable: false);
					if (registryKey2 == null)
					{
						continue;
					}
					string[] subKeyNames = registryKey2.GetSubKeyNames();
					foreach (string name in subKeyNames)
					{
						using RegistryKey registryKey3 = registryKey2.OpenSubKey(name, writable: false);
						string text = NormalizeText(registryKey3?.GetValue("DisplayName")?.ToString());
						if (!string.IsNullOrWhiteSpace(text))
						{
							string text2 = NormalizeText(registryKey3.GetValue("Publisher")?.ToString());
							string text3 = NormalizeText(registryKey3.GetValue("DisplayVersion")?.ToString());
							ApplyDictionary(dictionary, "Win32", text, text2, text3, string.Empty, string.Empty, string.Empty);
						}
					}
				}
				catch (Exception exception)
				{
					ApplyKindDto2(kindDto, "program-registry", exception);
				}
			}
		}
		try
		{
			foreach (PowerShellUtilsHelper.NameItem item in PowerShellUtilsHelper.ResolveNameItem(enabled: false) ?? new List<PowerShellUtilsHelper.NameItem>())
			{
				if (item != null && !string.IsNullOrWhiteSpace(item.Name))
				{
					string text4 = NormalizeText(CoreUtility8.FormatText(item, item.Name));
					string text5 = NormalizeText(item.Version);
					ApplyDictionary(dictionary, "UWP", text4, NormalizeText(item.Publisher), text5, NormalizeText(item.Name), NormalizeText(item.GetText3()), NormalizeText(item.GetText4()));
				}
			}
		}
		catch (Exception exception2)
		{
			ApplyKindDto2(kindDto, "program-uwp", exception2);
		}
		kindDto.Entries = dictionary.Select((KeyValuePair<string, SourceItem> keyValuePair27) => ResolveNameDto62("program:" + ComputeHash((keyValuePair27.Value.Source == "UWP") ? FormatText8(new string[3]
		{
			keyValuePair27.Value.GetText3(),
			keyValuePair27.Value.GetText(),
			keyValuePair27.Key
		}) : keyValuePair27.Key), keyValuePair27.Value.Name, keyValuePair27.Value.Version, new Dictionary<string, string>
		{
			["publisher"] = keyValuePair27.Value.Publisher,
			["version"] = keyValuePair27.Value.Version,
			["source"] = keyValuePair27.Value.Source,
			["count"] = keyValuePair27.Value.Count.ToString(CultureInfo.InvariantCulture),
			["packageName"] = keyValuePair27.Value.GetText(),
			["packageFullName"] = keyValuePair27.Value.GetText2(),
			["packageFamilyName"] = keyValuePair27.Value.GetText3(),
			["iconKey"] = ((keyValuePair27.Value.Source == "UWP") ? string.Join("|", keyValuePair27.Value.GetText2(), keyValuePair27.Value.GetText3(), keyValuePair27.Value.GetText()) : string.Empty)
		}, "history.installed-program")).OrderBy((NameDto6 nameDto628) => nameDto628.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy((NameDto6 nameDto629) => nameDto629.Value, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		return kindDto;
	}

	private static void ApplyDictionary(IDictionary<string, SourceItem> map, string text, string text2, string text3, string text4, string text5, string text6, string text7)
	{
		string key = string.Join("|", text, text2, text3, text4, text6, text7);
		if (!map.TryGetValue(key, out var value))
		{
			SourceItem sourceItem = new SourceItem();
			sourceItem.Source = text;
			sourceItem.Name = text2;
			sourceItem.Publisher = text3;
			sourceItem.Version = text4;
			sourceItem.SetText(text5);
			sourceItem.SetTextString(text6);
			sourceItem.SetText2(text7);
			value = (map[key] = sourceItem);
		}
		value.Count++;
	}

	private static KindDto GetKindDto3()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.RunningProcesses);
		Dictionary<string, VersionItem> dictionary = new Dictionary<string, VersionItem>(StringComparer.OrdinalIgnoreCase);
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				string text;
				try
				{
					text = FormatText5(process.ProcessName);
				}
				catch (InvalidOperationException)
				{
					goto end_IL_0032;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					string text2;
					try
					{
						text2 = NormalizeText(process.MainModule?.FileVersionInfo?.FileVersion);
					}
					catch (Win32Exception)
					{
						text2 = string.Empty;
					}
					catch (InvalidOperationException)
					{
						text2 = string.Empty;
					}
					string key = ComputeHash(text + "|" + text2);
					if (!dictionary.TryGetValue(key, out var value))
					{
						VersionItem versionItem = new VersionItem();
						versionItem.SetText(text);
						versionItem.Version = text2;
						value = (dictionary[key] = versionItem);
					}
					value.Count++;
				}
				end_IL_0032:;
			}
		}
		kindDto.Entries = dictionary.Select((KeyValuePair<string, VersionItem> keyValuePair30) => ResolveNameDto62("process:" + keyValuePair30.Key, keyValuePair30.Value.GetText(), keyValuePair30.Value.Version, new Dictionary<string, string>
		{
			["fileName"] = keyValuePair30.Value.GetText(),
			["version"] = keyValuePair30.Value.Version,
			["count"] = keyValuePair30.Value.Count.ToString(CultureInfo.InvariantCulture)
		}, "history.running-process")).OrderBy((NameDto6 nameDto631) => nameDto631.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
		return kindDto;
	}

	private static KindDto ConfigureWindowsService()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.RunningServices);
		ServiceController[] services = ServiceController.GetServices();
		foreach (ServiceController serviceController in services)
		{
			using (serviceController)
			{
				try
				{
					if (serviceController.Status == ServiceControllerStatus.Running)
					{
						string text = SvchostService.MatchPattern(serviceController.ServiceName);
						string text2 = SvchostService.MatchPattern(NormalizeText(serviceController.DisplayName));
						string text3 = ReadRegistryValueString(serviceController.ServiceName);
						kindDto.Entries.Add(ResolveNameDto62("service:" + text.ToLowerInvariant(), text2, text3, new Dictionary<string, string>
						{
							["serviceName"] = text,
							["status"] = "running",
							["startType"] = text3
						}, "history.running-service"));
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[History] Failed to inspect service " + serviceController.ServiceName, exception);
					kindDto.State = (State13)1;
					KindDto kindDto2 = kindDto;
					if (kindDto2.ErrorCode == null)
					{
						kindDto2.ErrorCode = "service-item";
					}
				}
			}
		}
		kindDto.Entries = kindDto.Entries.GroupBy((NameDto6 nameDto632) => nameDto632.Id, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, NameDto6> grouping33) => grouping33.First()).OrderBy((NameDto6 nameDto634) => nameDto634.Name, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		return kindDto;
	}

	private static KindDto GetKindDto4()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Autoruns);
		foreach (var item in (AutoRunsControllerService.ResolveListAsync(enabled: false).GetAwaiter().GetResult() ?? new List<AutoRunsControllerService.TypeItem>()).Where((AutoRunsControllerService.TypeItem typeItem35) => typeItem35 != null && !string.IsNullOrWhiteSpace(typeItem35.Name)).Select(delegate(AutoRunsControllerService.TypeItem typeItem36)
		{
			string group = typeItem36.GetKind().ToString();
			string name = CoreUtility2.NormalizeText(typeItem36.Name);
			bool flag = ((typeItem36.GetKind() == AutoRunsControllerService.Kind.Task) ? (!typeItem36.Status.GetValueOrDefault()) : typeItem36.Status.GetValueOrDefault());
			return new
			{
				Group = group,
				Name = name,
				Value = (flag ? "DISABLED" : "ENABLED")
			};
		}).Where(input37 => !string.IsNullOrWhiteSpace(input37.Name))
			.GroupBy(input38 => CoreUtility2.FormatText(input38.Group, input38.Name), StringComparer.OrdinalIgnoreCase))
		{
			var list = item.ToList();
			string text = ((list.Select(input39 => input39.Value).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1) ? list[0].Value : "MIXED");
			kindDto.Entries.Add(ResolveNameDto62(item.Key, list[0].Name, text, new Dictionary<string, string>
			{
				["group"] = list[0].Group,
				["count"] = list.Count.ToString(CultureInfo.InvariantCulture)
			}, null));
		}
		kindDto.Entries = kindDto.Entries.OrderBy((NameDto6 nameDto640) => nameDto640.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
		return kindDto;
	}

	private static KindDto GetKindDto5()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Games);
		ICoreItem34Provider coreItem34Provider = CoreItem34Manager.GetInstance();
		IBoosterXService boosterXService = RegistryHiveHandler2.BoosterXService;
		ApplyKindDto(kindDto, "Steam", delegate
		{
			(PathModel5[], ErrorMessage[]) tuple6 = new IBoosterXServiceEntry(coreItem34Provider, boosterXService, NullLogger<IBoosterXServiceEntry>.Instance).GetOneOf().ResolveValueTuple();
			PathModel5[] item11 = tuple6.Item1;
			ErrorMessage[] item12 = tuple6.Item2;
			PathModel5[] array6 = item11;
			foreach (PathModel5 pathModel2 in array6)
			{
				uint value2 = pathModel2.GetNameModel21().GetDefaultValueRecord3().Value;
				kindDto.Entries.Add((value2 == 0) ? ResolveNameDto6("Steam", pathModel2.GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture), pathModel2.Name, FormatTextString(pathModel2.Path.GetText())) : ResolveNameDto6String("Steam", pathModel2.GetDefaultValueRecord4().Value.ToString(CultureInfo.InvariantCulture), pathModel2.Name, value2.ToString(CultureInfo.InvariantCulture), "history.game-build"));
			}
			return item12.Length;
		});
		ApplyKindDto(kindDto, "GOG", delegate
		{
			(PathModel2[], ErrorMessage[]) tuple5 = new IBoosterXServiceEqualityComparerHandler(boosterXService, coreItem34Provider).GetOneOf().ResolveValueTuple();
			PathModel2[] item9 = tuple5.Item1;
			ErrorMessage[] item10 = tuple5.Item2;
			PathModel2[] array5 = item9;
			foreach (PathModel2 pathModel in array5)
			{
				kindDto.Entries.Add(ResolveNameDto6String("GOG", pathModel.Id.Value.ToString(CultureInfo.InvariantCulture), pathModel.Name, Convert.ToString(pathModel.GetUInt64(), CultureInfo.InvariantCulture), "history.game-build"));
			}
			return item10.Length;
		});
		ApplyKindDto(kindDto, "Epic", delegate
		{
			(DisplayNameModel14[], ErrorMessage[]) tuple4 = new BoosterX.Modules.Common.Utils.GameFinder.SystemJsonService(boosterXService, coreItem34Provider).GetOneOf().ResolveValueTuple();
			DisplayNameModel14[] item7 = tuple4.Item1;
			ErrorMessage[] item8 = tuple4.Item2;
			DisplayNameModel14[] array4 = item7;
			foreach (DisplayNameModel14 displayNameModel2 in array4)
			{
				string value = ((displayNameModel2.GetReadOnlyList() == null) ? string.Empty : string.Join("-", displayNameModel2.GetReadOnlyList()));
				kindDto.Entries.Add(string.IsNullOrWhiteSpace(value) ? ResolveNameDto6("Epic", displayNameModel2.GetValueRecord5().Value, displayNameModel2.DisplayName, FormatTextString(displayNameModel2.InstallLocation.GetText())) : ResolveNameDto6String("Epic", displayNameModel2.GetValueRecord5().Value, displayNameModel2.DisplayName, FormatText9(value, 18), "history.game-manifest"));
			}
			return item8.Length;
		});
		ApplyKindDto(kindDto, "Origin", delegate
		{
			(IdModel4[], ErrorMessage[]) tuple3 = new LocalContentService(coreItem34Provider).GetOneOf().ResolveValueTuple();
			IdModel4[] item5 = tuple3.Item1;
			ErrorMessage[] item6 = tuple3.Item2;
			IdModel4[] array3 = item5;
			foreach (IdModel4 idModel in array3)
			{
				kindDto.Entries.Add(ResolveNameDto6("Origin", idModel.Id.Value, idModel.Id.Value, FormatTextString(idModel.GetAbsolutePath().GetText())));
			}
			return item6.Length;
		});
		ApplyKindDto(kindDto, "EA", delegate
		{
			(ValueRecordManager[], ErrorMessage[]) tuple2 = new SystemJsonService2(coreItem34Provider, new SystemManagerService2()).GetOneOf().ResolveValueTuple();
			ValueRecordManager[] item3 = tuple2.Item1;
			ErrorMessage[] item4 = tuple2.Item2;
			ValueRecordManager[] array2 = item3;
			foreach (ValueRecordManager valueRecordManager in array2)
			{
				kindDto.Entries.Add(ResolveNameDto6("EA", valueRecordManager.GetValueRecord2().Value, valueRecordManager.GetText(), FormatTextString(valueRecordManager.GetAbsolutePath().GetText())));
			}
			return item4.Length;
		});
		ApplyKindDto(kindDto, "Xbox", delegate
		{
			(DisplayNameModel4[], ErrorMessage[]) tuple = new XmlService5(coreItem34Provider).GetOneOf().ResolveValueTuple();
			DisplayNameModel4[] item = tuple.Item1;
			ErrorMessage[] item2 = tuple.Item2;
			DisplayNameModel4[] array = item;
			foreach (DisplayNameModel4 displayNameModel in array)
			{
				kindDto.Entries.Add(ResolveNameDto6("Xbox", displayNameModel.Id.Value, displayNameModel.DisplayName, FormatTextString(displayNameModel.Path.GetText())));
			}
			return item2.Length;
		});
		ReadFile(kindDto);
		kindDto.Entries = kindDto.Entries.GroupBy((NameDto6 nameDto641) => nameDto641.Id, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, NameDto6> grouping42) => grouping42.First()).OrderBy((NameDto6 nameDto643) => nameDto643.Name, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		return kindDto;
	}

	private static void ReadFile(KindDto kindDto)
	{
		try
		{
			if (!File.Exists("C:\\ProgramData\\Riot Games\\RiotClientInstalls.json"))
			{
				return;
			}
			ParentModel parentModel = JObject.CreateString(File.ReadAllText("C:\\ProgramData\\Riot Games\\RiotClientInstalls.json"))["associated_client"];
			IEnumerable<string> enumerable;
			if (parentModel != null)
			{
				enumerable = parentModel.CreateItemRecord2<NameModel4>().Select((NameModel4 nameModel444) => nameModel444.Value?.ToString()).Where((string value45) => !string.IsNullOrWhiteSpace(value45))
					.Distinct(StringComparer.OrdinalIgnoreCase);
				if (enumerable != null)
				{
					goto IL_0096;
				}
			}
			enumerable = Enumerable.Empty<string>();
			goto IL_0096;
			IL_0096:
			foreach (string item in enumerable)
			{
				if (File.Exists(item))
				{
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(item);
					string text = NormalizeText(versionInfo.ProductName);
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "Riot Games";
					}
					string text2 = NormalizeText(versionInfo.FileVersion);
					kindDto.Entries.Add(ResolveNameDto6("Riot", ComputeHash(text), text, text2));
				}
			}
		}
		catch (Exception exception)
		{
			ApplyKindDto2(kindDto, "riot", exception);
		}
	}

	private static void ApplyKindDto(KindDto kindDto, string text, Func<int> selector)
	{
		try
		{
			if (selector() > 0)
			{
				kindDto.State = (State13)1;
				if (kindDto.ErrorCode == null)
				{
					kindDto.ErrorCode = text.ToLowerInvariant();
				}
			}
		}
		catch (Exception exception)
		{
			ApplyKindDto2(kindDto, text.ToLowerInvariant(), exception);
		}
	}

	private static NameDto6 ResolveNameDto6(string value, string text, string text2, string text3)
	{
		return ResolveNameDto6String(value, text, text2, text3, "history.game-version");
	}

	private static NameDto6 ResolveNameDto6String(string value, string text, string text2, string text3, string text4)
	{
		string text5 = NormalizeText(text3);
		return ResolveNameDto62("game:" + value.ToLowerInvariant() + ":" + ComputeHash(text), NormalizeText(text2) + " · " + value, text5, new Dictionary<string, string>
		{
			["source"] = value,
			["version"] = text5
		}, text4);
	}

	private static string FormatTextString(string value)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(value) && Directory.Exists(value))
			{
				string text = Directory.EnumerateFiles(value, "*.exe", SearchOption.TopDirectoryOnly).FirstOrDefault();
				if (text == null)
				{
					text = Directory.EnumerateDirectories(value).Take(12).SelectMany(delegate(string value46)
					{
						try
						{
							return Directory.EnumerateFiles(value46, "*.exe", SearchOption.TopDirectoryOnly).Take(3);
						}
						catch
						{
							return Enumerable.Empty<string>();
						}
					})
						.FirstOrDefault();
				}
				return (text == null) ? string.Empty : NormalizeText(FileVersionInfo.GetVersionInfo(text).FileVersion);
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static void QueryWmiKindDto(KindDto kindDto, string text, Func<ManagementObject, NameDto6> selector)
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text);
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					using (item)
					{
						NameDto6 nameDto = selector(item);
						if (nameDto != null && !string.IsNullOrWhiteSpace(nameDto.Value))
						{
							kindDto.Entries.Add(nameDto);
						}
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
			ApplyKindDto2(kindDto, "wmi", exception);
		}
	}

	private static KindDto CreateKindDto(WindowsMode windowsMode)
	{
		return new KindDto
		{
			Kind = windowsMode,
			State = (State13)0
		};
	}

	private static KindDto CreateKindDtoWindowsMode(WindowsMode windowsMode, string text)
	{
		return new KindDto
		{
			Kind = windowsMode,
			State = (State13)2,
			ErrorCode = text
		};
	}

	private static NameDto6 ResolveNameDto62(string value, string text, string text2, Dictionary<string, string> map, string text4)
	{
		return new NameDto6
		{
			Id = value,
			Name = NormalizeText(text),
			Value = NormalizeText(text2),
			Format = NormalizeText(text4),
			Fields = map
		};
	}

	private static void AddEntry(KindDto kindDto, string text, string text2, string text3)
	{
		if (!string.IsNullOrWhiteSpace(text3))
		{
			kindDto.Entries.Add(ResolveNameDto62(text, text2, text3, null, null));
		}
	}

	private static void ApplyKindDto2(KindDto kindDto, string text, Exception exception)
	{
		kindDto.State = (State13)1;
		if (kindDto.ErrorCode == null)
		{
			kindDto.ErrorCode = text;
		}
		AppLogger.WarnString($"[History] {kindDto.Kind} collector was partially completed ({text})", exception);
	}

	private static string ReadRegistryValueRegistryKey(RegistryKey registryKey)
	{
		string text = ReadRegistryValue3(registryKey, "CurrentBuildNumber");
		string text2 = registryKey?.GetValue("UBR")?.ToString();
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text + "." + text2;
		}
		return text;
	}

	private static string ReadRegistryValue3(RegistryKey registryKey, string text)
	{
		return NormalizeText(registryKey?.GetValue(text)?.ToString());
	}

	private static string ReadRegistryValueString(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value, writable: false);
			int num = Convert.ToInt32(registryKey?.GetValue("Start", 3), CultureInfo.InvariantCulture);
			return (num < 0 || num > 4) ? "unknown" : num.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			return "unknown";
		}
	}

	private static string FormatText2(object value)
	{
		string text = value?.ToString();
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		try
		{
			return ManagementDateTimeConverter.ToDateTime(text).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
		}
		catch
		{
			return FormatText3(text);
		}
	}

	private static string FormatText3(string value)
	{
		if (!DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out var result) && !DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result))
		{
			return NormalizeText(value);
		}
		return result.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	private static string FormatText4(object value)
	{
		if (!ulong.TryParse(value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return string.Empty;
		}
		return FormatTextUInt64(result);
	}

	private static string FormatTextUInt64(ulong value)
	{
		double num = (double)value / 1024.0 / 1024.0 / 1024.0;
		if (!(num >= 1024.0))
		{
			return $"{num:0.##} GB";
		}
		return $"{num / 1024.0:0.##} TB";
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes((value ?? string.Empty).Trim().ToUpperInvariant())), 0, 12).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static string NormalizeText(string value)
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
		return Regex.Replace(stringBuilder.ToString(), "\\s+", " ").Trim();
	}

	private static string FormatText5(string value)
	{
		string text = NormalizeText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		if (!text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return text + ".exe";
		}
		return text;
	}

	private static string FormatText6(string value, int count)
	{
		if (count <= 1)
		{
			return value;
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			return $"{value} · ×{count}";
		}
		return $"×{count}";
	}

	private static string FormatText7(string[] values)
	{
		return string.Join(" · ", values.Where((string value47) => !string.IsNullOrWhiteSpace(value47)));
	}

	private static string FormatText8(string[] values)
	{
		return values.FirstOrDefault((string value48) => !string.IsNullOrWhiteSpace(value48)) ?? string.Empty;
	}

	private static string FormatText9(string value, int count)
	{
		string text;
		if (value != null && value.Length > count)
		{
			text = value.Substring(0, count);
		}
		else
		{
			text = value;
			if (text == null)
			{
				return string.Empty;
			}
		}
		return text;
	}

	private static void RunAction(object value)
	{
		if (value != null && Marshal.IsComObject(value))
		{
			try
			{
				Marshal.FinalReleaseComObject(value);
			}
			catch
			{
			}
		}
	}
}
