using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;
using BoosterX.Modules.Tweaking;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class HistoryHelper2
{
	private enum Kind
	{

	}

	private sealed class SubEntry
	{
		private long _number;

		private long _number2;

		private int _number3;

		public long GetNumber()
		{
			return _number;
		}

		public void SetNumber(long value)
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

		public int GetNumber3()
		{
			return _number3;
		}

		public void SetNumberInt32(int value)
		{
			_number3 = value;
		}
	}

	private static readonly Regex _regex = new Regex("(?:password|passwd|passphrase|secret|private\\s*key|license\\s*key|serial(?:\\s*number)?|service\\s*tag|uuid|asset\\s*tag|mac\\s*address|unique\\s*(?:id|identifier))", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public static KindDto QueryWmi()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.Memory);
		long num = SystemManagerService6.CalculateValue2();
		long num2 = SystemManagerService6.CalculateValue();
		if (num >= 0L && num2 >= 0L)
		{
			long num3 = num * 1048576L;
			long num4 = num2 * 1048576L;
			long count = Math.Max(0L, num3 - num4);
			AddEntryKindDto(kindDto, "memory:total", "HistoryMemoryTotal", num3, null);
			AddEntryKindDto(kindDto, "memory:used", "HistoryMemoryUsed", count, null);
			AddEntryKindDto(kindDto, "memory:available", "HistoryMemoryAvailable", num4, null);
			SubEntry subEntry = GetSubEntry();
			AddEntryKindDto(kindDto, "memory:windows-processes", "HistoryMemoryWindowsProcesses", subEntry.GetNumber(), new Dictionary<string, string> { ["unclassifiedCount"] = subEntry.GetNumber3().ToString(CultureInfo.InvariantCulture) });
			AddEntryKindDto(kindDto, "memory:third-party-processes", "HistoryMemoryThirdPartyProcesses", subEntry.GetNumber2(), new Dictionary<string, string> { ["unclassifiedCount"] = subEntry.GetNumber3().ToString(CultureInfo.InvariantCulture) });
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Capacity, ConfiguredClockSpeed, Speed, DeviceLocator, BankLabel, Manufacturer, PartNumber FROM Win32_PhysicalMemory");
				try
				{
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					int num5 = 0;
					foreach (ManagementObject item in managementObjectSearcher.Get())
					{
						using (item)
						{
							num5++;
							string value6 = FormatText5(new string[3]
							{
								Convert.ToString(item["DeviceLocator"], CultureInfo.InvariantCulture),
								Convert.ToString(item["BankLabel"], CultureInfo.InvariantCulture),
								"Slot " + num5.ToString(CultureInfo.InvariantCulture)
							});
							string value7 = Convert.ToString(item["Capacity"], CultureInfo.InvariantCulture);
							string text = Convert.ToString(item["ConfiguredClockSpeed"], CultureInfo.InvariantCulture);
							if (string.IsNullOrWhiteSpace(text) || text == "0")
							{
								text = Convert.ToString(item["Speed"], CultureInfo.InvariantCulture);
							}
							if (!string.IsNullOrWhiteSpace(text) && text != "0")
							{
								list.Add(text);
							}
							list2.Add(string.Join("|", FormatText6(value6), FormatText6(value7), FormatText6(text), FormatText6(Convert.ToString(item["Manufacturer"], CultureInfo.InvariantCulture)), FormatText6(Convert.ToString(item["PartNumber"], CultureInfo.InvariantCulture))));
						}
					}
					kindDto.Entries.Add(ResolveNameDto6("memory:modules", "HistoryMemoryModules", num5.ToString(CultureInfo.InvariantCulture), null, null));
					kindDto.Entries.Add(ResolveNameDto6("memory:speeds", "HistoryMemorySpeeds", string.Join(", ", list.Distinct()) + ((list.Count > 0) ? " MHz" : string.Empty), null, null));
					if (list2.Count > 0)
					{
						kindDto.Entries.Add(ResolveNameDto6("memory:slots", "HistoryMemorySlots", string.Join(";", list2.OrderBy((string value5) => value5, StringComparer.OrdinalIgnoreCase)), "history.memory-slots", null));
					}
				}
				finally
				{
					((IDisposable)managementObjectSearcher).Dispose();
				}
			}
			catch (Exception ex)
			{
				kindDto.State = (State13)1;
				kindDto.ErrorCode = ex.GetType().Name;
			}
			AddEntry(kindDto, MemoryTimingsHelper.GetActiveMemorySnapshot());
			return kindDto;
		}
		return CreateKindDtoWindowsMode(WindowsMode.Memory, "performance-info-unavailable");
	}

	internal static void AddEntry(KindDto kindDto, ActiveMemorySnapshot activeMemorySnapshot)
	{
		kindDto.Entries.Add(ResolveNameDto6("memory:timings:status", "MemoryTimingsTitle", MemoryTimingsUnavailableHelper.FormatText(activeMemorySnapshot), "history.memory-timing-status", null));
		foreach (ControllerDto channel in activeMemorySnapshot.Channels)
		{
			kindDto.Entries.Add(ResolveNameDto6($"memory:timings:{channel.Controller}:{channel.Channel}", "MemoryTimingsTitle", channel.Validate() ? channel.GetText() : string.Empty, "history.memory-timing-channel", new Dictionary<string, string>
			{
				["controller"] = channel.Controller.ToString(CultureInfo.InvariantCulture),
				["channel"] = channel.Channel.ToString(CultureInfo.InvariantCulture),
				["source"] = activeMemorySnapshot.Source ?? string.Empty,
				["capturedUtc"] = activeMemorySnapshot.CapturedUtc.ToString("O", CultureInfo.InvariantCulture)
			}));
		}
	}

	public static async Task<KindDto> ResolveKindDtoAsync(CancellationToken cancellationToken)
	{
		List<StableIdModelManager> source = await new BackgroundProcessesService().CancelOperationAsync(null, default(CancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		Dictionary<string, StableIdModelManager> dictionary = source.Where((StableIdModelManager stableIdModelM6) => stableIdModelM6?.GetStableIdModel() != null && !string.IsNullOrWhiteSpace(stableIdModelM6.GetStableIdModel().StableId)).ToDictionary((StableIdModelManager stableIdModelM7) => stableIdModelM7.GetStableIdModel().StableId, StringComparer.OrdinalIgnoreCase);
		foreach (StableIdModelManager item in CryptoHelper5.ReadFile())
		{
			if (item?.GetStableIdModel() != null && !string.IsNullOrWhiteSpace(item.GetStableIdModel().StableId))
			{
				if (dictionary.TryGetValue(item.GetStableIdModel().StableId, out var value))
				{
					value.SetFlag(enabled: true);
				}
				else
				{
					dictionary[item.GetStableIdModel().StableId] = item;
				}
			}
		}
		KindDto kindDto = CreateKindDto(WindowsMode.BackgroundActivity);
		foreach (StableIdModelManager item2 in dictionary.Values.OrderBy((StableIdModelManager stableIdModelM8) => stableIdModelM8.GetStableIdModel().DisplayName, StringComparer.CurrentCultureIgnoreCase))
		{
			bool flag = !item2.GetFlag() && item2.Validate3();
			kindDto.Entries.Add(ResolveNameDto6("background:" + item2.GetStableIdModel().StableId, item2.GetStableIdModel().DisplayName, flag ? "ENABLED" : "DISABLED", "history.background-activity", null));
		}
		return kindDto;
	}

	public static KindDto GetKindDto()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.PageFile);
		List<WmiQueryHelper8.ExistsItem> existsItem11 = WmiQueryHelper8.GetExistsItem2();
		string text = FormatTextBoolean(WmiQueryHelper8.ReadRegistryValue().GetValueOrDefault() || existsItem11.Any((WmiQueryHelper8.ExistsItem existsItem9) => existsItem9.GetFlag()), existsItem11.Count);
		kindDto.Entries.Add(ResolveNameDto6("pagefile:mode", "HistoryPageFileMode", text, "history.pagefile-mode", null));
		foreach (WmiQueryHelper8.ExistsItem item in existsItem11)
		{
			string text2 = FormatText2(item.GetText());
			if (!string.IsNullOrWhiteSpace(text2))
			{
				Dictionary<string, string> map = new Dictionary<string, string>
				{
					["drive"] = text2,
					["minimumMiB"] = item.GetText2() ?? "0",
					["maximumMiB"] = item.GetText3() ?? "0",
					["automatic"] = item.GetFlag().ToString(CultureInfo.InvariantCulture),
					["exists"] = item.Exists.ToString(CultureInfo.InvariantCulture)
				};
				kindDto.Entries.Add(ResolveNameDto6("pagefile:file:" + text2.ToLowerInvariant(), text2 + " pagefile.sys", item.GetFlag() ? "AUTO" : string.Format("{0}|{1}|{2}", item.GetText2() ?? "0", item.GetText3() ?? "0", item.Exists), "history.pagefile", map));
			}
		}
		HashSet<string> _set = existsItem11.Select((WmiQueryHelper8.ExistsItem existsItem10) => FormatText2(existsItem10.GetText())).Where((string value11) => !string.IsNullOrWhiteSpace(value11)).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (WmiQueryHelper8.NameItem item2 in WmiQueryHelper8.GetNameItem().Where((WmiQueryHelper8.NameItem nameItem17) => _set.Contains(FormatText2(nameItem17.Path))))
		{
			string text3 = FormatText2(item2.Path);
			kindDto.Entries.Add(ResolveNameDto6("pagefile:disk:" + text3.ToLowerInvariant(), string.Format(CultureInfo.InvariantCulture, "HistoryDiskFreeSpace|{0}", text3), item2.GetNumber().ToString(CultureInfo.InvariantCulture), "history.disk-space", new Dictionary<string, string>
			{
				["drive"] = text3,
				["totalBytes"] = item2.GetNumber2().ToString(CultureInfo.InvariantCulture)
			}));
		}
		return kindDto;
	}

	public static KindDto ReadFile()
	{
		KindDto kindDto = CreateKindDto(WindowsMode.MyTweaks);
		if (!Directory.Exists(DisabledDevicesService.Text14))
		{
			return kindDto;
		}
		string[] files = Directory.GetFiles(DisabledDevicesService.Text14);
		foreach (string path in files)
		{
			try
			{
				IsEditableDto isEditableDto = JsonConvert.DeserializeObject<IsEditableDto>(PinCryptoService.Decrypt(File.ReadAllText(path)));
				if (isEditableDto != null && !string.IsNullOrWhiteSpace(isEditableDto.Name))
				{
					string text = ((isEditableDto.Id == Guid.Empty) ? ("mytweak:" + ComputeHash(isEditableDto.Name + "|" + isEditableDto.IconPath)) : ("mytweak:" + isEditableDto.Id.ToString("N")));
					JsonTweakModel jsonTweakModel = new JsonTweakModel(isEditableDto, null, text);
					kindDto.Entries.Add(ResolveNameDto6(text, isEditableDto.Name.Trim(), jsonTweakModel.FormatText(enabled: false) ?? string.Empty, null, new Dictionary<string, string> { ["iconKey"] = isEditableDto.IconPath ?? string.Empty }));
				}
				else
				{
					kindDto.State = (State13)1;
					kindDto.ErrorCode = "invalid-custom-tweak";
				}
			}
			catch (Exception ex)
			{
				kindDto.State = (State13)1;
				KindDto kindDto2 = kindDto;
				if (kindDto2.ErrorCode == null)
				{
					kindDto2.ErrorCode = ex.GetType().Name;
				}
				AppLogger.WarnString("[History] Failed to read a local custom tweak", ex);
			}
		}
		return kindDto;
	}

	public static async Task<KindDto> ResolveKindDtoAsyncCancellationToken(CancellationToken cancellationToken)
	{
		ErrorMessageModel errorMessageModel = await BiosServiceHelper.CreateBiosService().ResolveErrorMessageModelAsyncCancellationToken(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (errorMessageModel?.GetSettingsModel4()?.Settings == null)
		{
			return CreateKindDtoWindowsMode(WindowsMode.BiosSettings, "profile-unavailable");
		}
		new BiosService7().ResolveParentIdModelManager(errorMessageModel.GetSettingsModel4().Settings);
		KeyModelHelper.CalculateValue(errorMessageModel.GetSettingsModel4().Settings);
		KindDto kindDto = CreateKindDto(WindowsMode.BiosSettings);
		foreach (KeyModel18 setting in errorMessageModel.GetSettingsModel4().Settings)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = FormatText5(new string[4] { setting.UiDisplayName, setting.DisplayName, setting.Key, "BIOS setting" });
			bool flag;
			string text2 = ((flag = MatchPattern(string.Join(" ", text, setting.DisplayName, setting.Description, setting.Subtitle, setting.Token, setting.Key, setting.FormSetTitle, setting.FormTitle, setting.CategoryNodePath))) ? "HIDDEN" : (setting.HasKnownCurrentValue ? FormatText4(setting.CurrentValue) : "UNAVAILABLE"));
			string value = FormatText3(setting.CategoryNodePath);
			kindDto.Entries.Add(ResolveNameDto6("bios:" + FormatText5(new string[2]
			{
				setting.StableId,
				ComputeHash(FormatText(setting))
			}), text, text2, flag ? "history.hidden" : null, new Dictionary<string, string>
			{
				["categoryRoot"] = value,
				["categoryPath"] = setting.CategoryNodePath ?? string.Empty,
				["formSet"] = setting.FormSetTitle ?? string.Empty,
				["form"] = setting.FormTitle ?? string.Empty,
				["fallbackKey"] = FormatText(setting),
				["iconKey"] = setting.Icon ?? string.Empty,
				["sensitive"] = flag.ToString(CultureInfo.InvariantCulture)
			}));
		}
		return kindDto;
	}

	internal static string FormatText(KeyModel18 keyModel18)
	{
		return string.Join("|", IsAlphanumeric(keyModel18.CategoryNodePath), IsAlphanumeric(keyModel18.FormSetTitle), IsAlphanumeric(keyModel18.FormTitle), IsAlphanumeric(FormatText5(new string[3] { keyModel18.DisplayName, keyModel18.UiDisplayName, keyModel18.Key })));
	}

	internal static bool MatchPattern(string value)
	{
		return _regex.IsMatch(value ?? string.Empty);
	}

	internal static string FormatTextBoolean(bool enabled, int count)
	{
		if (!enabled)
		{
			if (count > 0)
			{
				return "MANUAL";
			}
			return "DISABLED";
		}
		return "AUTO";
	}

	internal static string FormatTextString(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "UNKNOWN";
		}
		if (text == null)
		{
			text = string.Empty;
		}
		if (text.IndexOf("Microsoft", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Windows", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "WINDOWS";
		}
		if (!WindowsPathHelper.Validate2(value))
		{
			return "THIRD_PARTY";
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return "THIRD_PARTY";
		}
		return "WINDOWS";
	}

	private static SubEntry GetSubEntry()
	{
		SubEntry subEntry = new SubEntry();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				long num;
				try
				{
					num = Math.Max(0L, process.WorkingSet64);
				}
				catch
				{
					int number = subEntry.GetNumber3();
					subEntry.SetNumberInt32(number + 1);
					goto end_IL_0025;
				}
				switch (ResolveKind(process))
				{
				case (Kind)1:
					subEntry.SetNumber(subEntry.GetNumber() + num);
					break;
				case (Kind)2:
					subEntry.SetNumberInt64(subEntry.GetNumber2() + num);
					break;
				default:
				{
					int number = subEntry.GetNumber3();
					subEntry.SetNumberInt32(number + 1);
					break;
				}
				}
				end_IL_0025:;
			}
		}
		return subEntry;
	}

	private static Kind ResolveKind(Process process)
	{
		try
		{
			string text = process.MainModule?.FileName;
			if (string.IsNullOrWhiteSpace(text))
			{
				return (Kind)0;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
			string text2 = FormatTextString(text, versionInfo.CompanyName);
			return (text2 == "WINDOWS") ? ((Kind)1) : ((text2 == "THIRD_PARTY") ? ((Kind)2) : ((Kind)0));
		}
		catch
		{
			return (Kind)0;
		}
	}

	private static void AddEntryKindDto(KindDto kindDto, string text, string text2, long count3, Dictionary<string, string> map)
	{
		kindDto.Entries.Add(ResolveNameDto6(text, text2, count3.ToString(CultureInfo.InvariantCulture), "history.memory-bytes", map));
	}

	private static NameDto6 ResolveNameDto6(string value, string text, string text2, string text3, Dictionary<string, string> map)
	{
		return new NameDto6
		{
			Id = (value ?? string.Empty),
			Name = (text ?? string.Empty),
			Value = (text2 ?? string.Empty),
			Format = text3,
			Fields = map
		};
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

	private static string FormatText2(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !value.StartsWith("?:", StringComparison.Ordinal))
		{
			try
			{
				string pathRoot = Path.GetPathRoot(value);
				string text;
				if (pathRoot != null)
				{
					text = pathRoot.TrimEnd('\\');
					if (text != null)
					{
						goto IL_003e;
					}
				}
				text = string.Empty;
				goto IL_003e;
				IL_003e:
				return text;
			}
			catch
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	private static string FormatText3(string value)
	{
		string text = (value ?? string.Empty).Replace('\\', '/').Trim('/');
		if (text.StartsWith("__category__/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(13);
		}
		int num = text.IndexOf('/');
		if (num >= 0)
		{
			return text.Substring(0, num);
		}
		return text;
	}

	private static string FormatText4(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim().Replace('\r', ' ').Replace('\n', ' ');
		}
		return string.Empty;
	}

	private static string IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		string text = value.Trim().ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static string FormatText5(string[] values)
	{
		return values.FirstOrDefault((string value12) => !string.IsNullOrWhiteSpace(value12)) ?? string.Empty;
	}

	private static string FormatText6(string value)
	{
		return (value ?? string.Empty).Replace("|", " ").Replace(';', ' ').Replace('\r', ' ')
			.Replace('\n', ' ')
			.Trim();
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return string.Concat(sHA.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty)).Take(12).Select((byte data13) => data13.ToString("x2", CultureInfo.InvariantCulture)));
	}
}
