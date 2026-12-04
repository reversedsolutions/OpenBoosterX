using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class WmiQueryHelper13
{
	internal readonly struct Entry
	{
		private readonly int _number;

		private readonly int _number2;

		private readonly string _text;

		internal Entry(int value, int count, string text2)
		{
			_number = value;
			_number2 = count;
			_text = text2;
		}

		internal int GetNumber()
		{
			return _number;
		}

		internal int GetNumber2()
		{
			return _number2;
		}

		internal string GetText()
		{
			return _text;
		}
	}

	internal static bool IsValidServicesDto(ServicesDto servicesDto)
	{
		return servicesDto?.Validate() ?? false;
	}

	internal static Task<Int64Handler6> CreateInt64Handler6Async(ServicesDto servicesDto, CancellationToken cancellationToken)
	{
		return Task.Run(() => ResolveInt64Handler6(servicesDto, cancellationToken), cancellationToken);
	}

	internal static Int64Handler6 ResolveInt64Handler6(ServicesDto servicesDto, CancellationToken cancellationToken)
	{
		if (!IsValidServicesDto(servicesDto))
		{
			return new Int64Handler6(0L, flag: true);
		}
		List<ProcessEntry> list = new List<ProcessEntry>();
		IEnumerable<string> services = servicesDto.Services;
		foreach (string item in services ?? Enumerable.Empty<string>())
		{
			cancellationToken.ThrowIfCancellationRequested();
			int num = QueryWmiString(item);
			if (num > 0 && TryGetValueInt32(num, out var processEntry9))
			{
				list.Add(processEntry9);
			}
		}
		services = servicesDto.Processes;
		foreach (string item2 in services ?? Enumerable.Empty<string>())
		{
			cancellationToken.ThrowIfCancellationRequested();
			list.AddRange(ResolveProcessEntryString(item2));
		}
		IEnumerable<ParentProcessesDto> childProcesses = servicesDto.ChildProcesses;
		foreach (ParentProcessesDto item3 in childProcesses ?? Enumerable.Empty<ParentProcessesDto>())
		{
			cancellationToken.ThrowIfCancellationRequested();
			list.AddRange(ResolveProcessEntryParentProcessesDto(item3));
		}
		IReadOnlyList<ProcessEntry> readOnlyList = ResolveProcessEntry(list);
		return new Int64Handler6(readOnlyList.Sum((ProcessEntry processEntry7) => processEntry7.GetNumber2()), flag: true, readOnlyList, readOnlyList.Sum((ProcessEntry processEntry8) => processEntry8.GetNumber3()));
	}

	internal static long CreateInt64(IEnumerable<ProcessEntry> items)
	{
		return ResolveProcessEntry(items).Sum((ProcessEntry processEntry9) => processEntry9.GetNumber2());
	}

	internal static IReadOnlyList<ProcessEntry> ResolveProcessEntry(IEnumerable<ProcessEntry> items)
	{
		if (items == null)
		{
			return Array.Empty<ProcessEntry>();
		}
		return items.Where((ProcessEntry processEntry10) => processEntry10.GetNumber() > 0 && processEntry10.GetNumber2() > 0L).GroupBy((ProcessEntry processEntry11) => processEntry11.GetNumber()).Select((IGrouping<int, ProcessEntry> grouping12) => grouping12.First())
			.OrderByDescending((ProcessEntry processEntry13) => processEntry13.GetNumber2())
			.ToList();
	}

	internal static string FormatText(long value)
	{
		return ((value <= 0L) ? 0L : Math.Max(1L, (long)Math.Round((double)value / 1048576.0))).ToString(CultureInfo.InvariantCulture) + " MB";
	}

	internal static string FormatTextInt64(long value)
	{
		if (value <= 0L)
		{
			return "~0 MB";
		}
		if (value >= 1073741824L)
		{
			return "~" + ((double)value / 1073741824.0).ToString("0.0", CultureInfo.InvariantCulture) + " GB";
		}
		return "~" + FormatText(value);
	}

	private static IEnumerable<ProcessEntry> ResolveProcessEntryString(string value)
	{
		string text = FormatTextString(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return Enumerable.Empty<ProcessEntry>();
		}
		try
		{
			return Process.GetProcessesByName(text).Select(delegate(Process process14)
			{
				using (process14)
				{
					ProcessEntry processEntry17;
					return TryGetValueProcess(process14, out processEntry17) ? new ProcessEntry?(processEntry17) : null;
				}
			}).Where((ProcessEntry? processEntry15) => processEntry15.HasValue)
				.Select((ProcessEntry? processEntry16) => processEntry16.Value)
				.ToList();
		}
		catch
		{
			return Enumerable.Empty<ProcessEntry>();
		}
	}

	private static IEnumerable<ProcessEntry> ResolveProcessEntryParentProcessesDto(ParentProcessesDto parentProcessesDto)
	{
		if (parentProcessesDto == null || !parentProcessesDto.Validate())
		{
			return Enumerable.Empty<ProcessEntry>();
		}
		HashSet<string> _set = new HashSet<string>(parentProcessesDto.ParentProcesses.Select(FormatTextString).Where((string value17) => !string.IsNullOrWhiteSpace(value17)), StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = new HashSet<string>(parentProcessesDto.Processes.Select(FormatTextString).Where((string value18) => !string.IsNullOrWhiteSpace(value18)), StringComparer.OrdinalIgnoreCase);
		if (_set.Count != 0 && hashSet.Count != 0)
		{
			try
			{
				IReadOnlyDictionary<int, Entry> readOnlyDictionary = QueryWmi();
				if (readOnlyDictionary.Count == 0)
				{
					return Enumerable.Empty<ProcessEntry>();
				}
				List<int> list = readOnlyDictionary.Values.Where((Entry entry4) => _set.Contains(entry4.GetText())).Select((Entry entry19) => entry19.GetNumber()).ToList();
				if (list.Count == 0)
				{
					return Enumerable.Empty<ProcessEntry>();
				}
				HashSet<int> hashSet2 = ResolveInt32(readOnlyDictionary, list);
				List<ProcessEntry> list2 = new List<ProcessEntry>();
				foreach (Entry value in readOnlyDictionary.Values)
				{
					if (hashSet2.Contains(value.GetNumber()) && hashSet.Contains(value.GetText()) && TryGetValueInt32(value.GetNumber(), out var processEntry))
					{
						list2.Add(processEntry);
					}
				}
				return list2;
			}
			catch
			{
				return Enumerable.Empty<ProcessEntry>();
			}
		}
		return Enumerable.Empty<ProcessEntry>();
	}

	private static IReadOnlyDictionary<int, Entry> QueryWmi()
	{
		Dictionary<int, Entry> dictionary = new Dictionary<int, Entry>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT ProcessId, ParentProcessId, Name FROM Win32_Process");
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					if (TryGetValue(item["ProcessId"], out var count) && count > 0)
					{
						TryGetValue(item["ParentProcessId"], out var count2);
						string text = FormatTextString(item["Name"]?.ToString());
						if (!string.IsNullOrWhiteSpace(text))
						{
							dictionary[count] = new Entry(count, count2, text);
						}
					}
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static HashSet<int> ResolveInt32(IReadOnlyDictionary<int, Entry> map, IEnumerable<int> items)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Queue<int> queue = new Queue<int>(items);
		while (queue.Count > 0)
		{
			int num = queue.Dequeue();
			foreach (Entry value in map.Values)
			{
				if (value.GetNumber2() == num && hashSet.Add(value.GetNumber()))
				{
					queue.Enqueue(value.GetNumber());
				}
			}
		}
		return hashSet;
	}

	private static bool TryGetValue(object value, out int count)
	{
		if (value == null)
		{
			count = 0;
			return false;
		}
		return int.TryParse(value.ToString(), out count);
	}

	private static bool TryGetValueInt32(int value, out ProcessEntry processEntry)
	{
		try
		{
			using Process process = Process.GetProcessById(value);
			return TryGetValueProcess(process, out processEntry);
		}
		catch
		{
			processEntry = default(ProcessEntry);
			return false;
		}
	}

	private static bool TryGetValueProcess(Process process, out ProcessEntry processEntry)
	{
		try
		{
			processEntry = new ProcessEntry(process.Id, process.WorkingSet64, process.ProcessName, process.PeakWorkingSet64);
			return true;
		}
		catch
		{
			processEntry = default(ProcessEntry);
			return false;
		}
	}

	private static int QueryWmiString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return 0;
		}
		try
		{
			string text = value.Replace("'", "''");
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT ProcessId FROM Win32_Service WHERE Name = '" + text + "'");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					object obj = item["ProcessId"];
					if (obj != null && int.TryParse(obj.ToString(), out var result))
					{
						return result;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
		}
		return 0;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (!text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return text.Substring(0, text.Length - 4);
	}
}
