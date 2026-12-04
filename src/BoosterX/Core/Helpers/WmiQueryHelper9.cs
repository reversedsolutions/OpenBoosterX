using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal static class WmiQueryHelper9
{
	internal sealed class SubEntry
	{
		private ulong _uInt64;

		private long _number;

		public ulong GetUInt64()
		{
			return _uInt64;
		}

		public void SetUInt64(ulong value)
		{
			_uInt64 = value;
		}

		public long GetNumber()
		{
			return _number;
		}

		public void SetNumber(long value)
		{
			_number = value;
		}
	}

	public static async Task<IReadOnlyDictionary<string, ServiceNameModel>> ResolveReadOnlyDictionaryAsync(IEnumerable<string> items)
	{
		HashSet<string> _set = new HashSet<string>((items ?? Enumerable.Empty<string>()).Where((string value5) => !string.IsNullOrWhiteSpace(value5)), StringComparer.OrdinalIgnoreCase);
		if (_set.Count == 0)
		{
			return new Dictionary<string, ServiceNameModel>(StringComparer.OrdinalIgnoreCase);
		}
		Task<Dictionary<string, string>> task = Task.Run(() => ResolveDictionary(_set));
		Dictionary<string, int> dictionary = (await Task.Run((Func<Dictionary<string, int>>)QueryWmi)).Where((KeyValuePair<string, int> keyValuePair13) => _set.Contains(keyValuePair13.Key) && keyValuePair13.Value > 0).ToDictionary((KeyValuePair<string, int> keyValuePair6) => keyValuePair6.Key, (KeyValuePair<string, int> keyValuePair7) => keyValuePair7.Value, StringComparer.OrdinalIgnoreCase);
		int[] values = dictionary.Values.Distinct().ToArray();
		Dictionary<int, SubEntry> dictionary2 = await Task.Run(() => ResolveDictionaryInt32(values));
		Dictionary<int, int> dictionary3 = dictionary.GroupBy((KeyValuePair<string, int> keyValuePair8) => keyValuePair8.Value).ToDictionary((IGrouping<int, KeyValuePair<string, int>> grouping9) => grouping9.Key, (IGrouping<int, KeyValuePair<string, int>> grouping10) => grouping10.Count());
		Dictionary<string, string> map = await task;
		Dictionary<string, ServiceNameModel> dictionary4 = new Dictionary<string, ServiceNameModel>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in _set)
		{
			if (!dictionary.TryGetValue(item, out var value6))
			{
				dictionary4[item] = new ServiceNameModel
				{
					ServiceName = item,
					ExecutablePath = FormatText(map, item)
				};
				continue;
			}
			dictionary2.TryGetValue(value6, out var value7);
			ServiceNameModel serviceNameModel = new ServiceNameModel();
			serviceNameModel.ServiceName = item;
			serviceNameModel.ExecutablePath = FormatText(map, item);
			serviceNameModel.ProcessId = value6;
			serviceNameModel.SetNumber(value7?.GetNumber() ?? 0L);
			serviceNameModel.SetUInt64(value7?.GetUInt64() ?? 0L);
			serviceNameModel.SetNumberInt32((!dictionary3.TryGetValue(value6, out var value8)) ? 1 : value8);
			dictionary4[item] = serviceNameModel;
		}
		return dictionary4;
	}

	private static Dictionary<string, string> ResolveDictionary(IEnumerable<string> items)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in items ?? Enumerable.Empty<string>())
		{
			try
			{
				dictionary[item] = BackgroundProcessesService.ReadRegistryValueString(item);
			}
			catch
			{
				dictionary[item] = string.Empty;
			}
		}
		return dictionary;
	}

	private static string FormatText(IReadOnlyDictionary<string, string> map, string text)
	{
		if (map != null && map.TryGetValue(text, out var value))
		{
			return value ?? string.Empty;
		}
		return string.Empty;
	}

	private static Dictionary<string, int> QueryWmi()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, ProcessId FROM Win32_Service WHERE ProcessId > 0");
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
			AppLogger.WarnString("[BackgroundServiceMetricsScanner] Failed to enumerate service process ids", exception);
		}
		return dictionary;
	}

	private static Dictionary<int, SubEntry> ResolveDictionaryInt32(IEnumerable<int> items)
	{
		Dictionary<int, SubEntry> dictionary = new Dictionary<int, SubEntry>();
		foreach (int item in items ?? Enumerable.Empty<int>())
		{
			try
			{
				using Process process = Process.GetProcessById(item);
				SubEntry subEntry = new SubEntry();
				subEntry.SetUInt64(CalculateValue(process));
				subEntry.SetNumber(process.WorkingSet64);
				dictionary[item] = subEntry;
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private static ulong CalculateValue(Process process)
	{
		try
		{
			ulong cycles;
			return PManagerX.QueryProcessCycleTime(process.Handle, out cycles) ? cycles : 0uL;
		}
		catch
		{
			return 0uL;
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
}
