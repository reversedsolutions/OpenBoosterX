using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BoosterX.Core;
using Microsoft.Win32;
using PIManagerX;
using WinCopies.Util;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class WmiQueryService
{
	internal sealed class IsECoreItem
	{
		private int _number;

		private bool _flag;

		private int _number2;

		private byte __byte;

		private List<ulong> _list = new List<ulong>();

		public bool IsECore { get; set; }

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt32(int value)
		{
			_number2 = value;
		}

		public byte GetByte()
		{
			return __byte;
		}

		public void SetByte(byte data)
		{
			__byte = data;
		}

		public List<ulong> GetList()
		{
			return _list;
		}

		public void SetList(List<ulong> items)
		{
			_list = items;
		}
	}

	private static readonly object _syncRoot = new object();

	public static int Count = 0;

	public static int Count2 = 0;

	public static int Count3 = 0;

	public static int Count4 = 0;

	public static bool IsEnabled = false;

	public static string Text = "UNKNOWN";

	public static bool IsEnabled2 = false;

	public static List<CoreModel4> List = new List<CoreModel4>();

	public static async void RunAction()
	{
		await Task.Run(delegate
		{
			lock (_syncRoot)
			{
				if (!Validate())
				{
					RunAction3();
				}
			}
		});
	}

	public static async void RunAction2()
	{
		await Task.Run((Action)RunAction3);
	}

	private static void AddEntry(CoreItem43.SubEntry subEntry)
	{
		Count3 = subEntry.GetNumber();
		Count4 = subEntry.GetNumber2();
		int num = 0;
		for (int i = 0; i < Count3; i++)
		{
			List.Add(new CoreModel4
			{
				Core = i,
				Thread = num++,
				IsECore = false
			});
			if (IsEnabled)
			{
				List.Add(new CoreModel4
				{
					Core = i,
					Thread = num++,
					IsECore = false
				});
			}
		}
		AppSettings.Stored.SetPCoresThreads(num.ToString());
		for (int j = Count3; j < Count4 + Count3; j++)
		{
			List.Add(new CoreModel4
			{
				Core = j,
				Thread = num++,
				IsECore = true
			});
		}
	}

	private static void AddEntry2()
	{
		int num = 0;
		for (int i = 0; i < Count; i++)
		{
			List.Add(new CoreModel4
			{
				Core = i,
				Thread = num++,
				IsECore = false
			});
			if (IsEnabled)
			{
				List.Add(new CoreModel4
				{
					Core = i,
					Thread = num++,
					IsECore = false
				});
			}
		}
	}

	private static bool IsValidSubEntry(CoreItem43.SubEntry subEntry)
	{
		if (Count2 == subEntry.GetNumber() + subEntry.GetNumber2() && !IsEnabled)
		{
			return true;
		}
		if (Count2 == subEntry.GetNumber() * 2 + subEntry.GetNumber2() && IsEnabled)
		{
			return true;
		}
		return false;
	}

	private static bool ContainsItem()
	{
		if (!Text.Contains("AMD", StringComparison.OrdinalIgnoreCase))
		{
			return Text.Contains("Ryzen", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool Validate()
	{
		List<IsECoreItem> isECoreItem19 = GetIsECoreItem();
		if (isECoreItem19 != null && isECoreItem19.Count != 0)
		{
			ResetState();
			Text = ReadRegistryValue();
			Dictionary<ulong, int> dictionary = (ContainsItem() ? ResolveDictionary(GetList(), isECoreItem19.SelectMany((IsECoreItem isECoreItem8) => isECoreItem8.GetList())) : new Dictionary<ulong, int>());
			Count = isECoreItem19.Count;
			Count2 = isECoreItem19.Sum((IsECoreItem isECoreItem9) => isECoreItem9.GetNumber2());
			AppSettings.Stored.SetTotalThreads(Count2.ToString());
			IsEnabled = isECoreItem19.Any((IsECoreItem isECoreItem10) => isECoreItem10.GetFlag() || isECoreItem10.GetNumber2() > 1);
			bool num = isECoreItem19.Any((IsECoreItem isECoreItem11) => isECoreItem11.IsECore);
			Count3 = (num ? isECoreItem19.Count((IsECoreItem isECoreItem12) => !isECoreItem12.IsECore) : Count);
			Count4 = (num ? isECoreItem19.Count((IsECoreItem isECoreItem13) => isECoreItem13.IsECore) : 0);
			List.Clear();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (IsECoreItem item in num ? isECoreItem19.OrderBy((IsECoreItem isECoreItem14) => isECoreItem14.IsECore ? 1 : 0).ThenBy((IsECoreItem isECoreItem15) => isECoreItem15.GetNumber()) : isECoreItem19.OrderBy((IsECoreItem isECoreItem16) => isECoreItem16.GetNumber()))
			{
				int core = (item.IsECore ? (Count3 + num3++) : num2++);
				for (int i = 0; i < item.GetNumber2(); i++)
				{
					ulong? num5 = ((i < item.GetList().Count) ? new ulong?(item.GetList()[i]) : null);
					int value;
					int? nullable = ((!num5.HasValue || !dictionary.TryGetValue(num5.Value, out value)) ? null : new int?(value));
					List<CoreModel4> list = List;
					CoreModel4 coreModel = new CoreModel4();
					coreModel.Core = core;
					coreModel.Thread = (num5.HasValue ? CalculateValue(num5.Value) : num4);
					coreModel.IsECore = item.IsECore;
					coreModel.SetNullable(nullable);
					list.Add(coreModel);
					num4++;
				}
			}
			if (Count4 > 0)
			{
				int num6 = isECoreItem19.Where((IsECoreItem isECoreItem17) => !isECoreItem17.IsECore).Sum((IsECoreItem isECoreItem18) => isECoreItem18.GetNumber2());
				AppSettings.Stored.SetPCoresThreads(num6.ToString());
			}
			CleanupResources2();
			IsEnabled2 = true;
			return true;
		}
		return false;
	}

	private static List<List<ulong>> GetList()
	{
		List<List<ulong>> list = new List<List<ulong>>();
		if (!IsValidLOGICAL_PROCESSOR_RELATIONSHIP(LLCpuHelpers.LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorDie, delegate(IntPtr handle30)
		{
			list.Add(ResolveUInt64(handle30));
		}))
		{
			return new List<List<ulong>>();
		}
		return list;
	}

	internal static Dictionary<ulong, int> ResolveDictionary(IEnumerable<IEnumerable<ulong>> items, IEnumerable<ulong> items2)
	{
		List<List<ulong>> list = (items ?? Enumerable.Empty<IEnumerable<ulong>>()).Select((IEnumerable<ulong> items19) => (items19 ?? Enumerable.Empty<ulong>()).Distinct().OrderBy((ulong value20) => value20).ToList()).Where((List<ulong> items21) => items21.Count > 0).OrderBy((List<ulong> items22) => items22[0])
			.ToList();
		if (list.Count <= 1)
		{
			return new Dictionary<ulong, int>();
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		for (int i = 0; i < list.Count; i++)
		{
			foreach (ulong item in list[i])
			{
				if (!dictionary.ContainsKey(item))
				{
					dictionary.Add(item, i);
					continue;
				}
				return new Dictionary<ulong, int>();
			}
		}
		HashSet<ulong> hashSet = new HashSet<ulong>(items2 ?? Enumerable.Empty<ulong>());
		if (hashSet.Count > 0 && hashSet.SetEquals(dictionary.Keys))
		{
			return dictionary;
		}
		return new Dictionary<ulong, int>();
	}

	private static List<IsECoreItem> GetIsECoreItem()
	{
		int count = 0;
		List<IsECoreItem> list = new List<IsECoreItem>();
		if (!IsValidLOGICAL_PROCESSOR_RELATIONSHIP(LLCpuHelpers.LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore, delegate(IntPtr handle4)
		{
			IsECoreItem isECoreItem = ResolveIsECoreItem(handle4);
			if (isECoreItem != null)
			{
				isECoreItem.SetNumber(count++);
				list.Add(isECoreItem);
			}
		}))
		{
			return null;
		}
		CleanupResources(list);
		return list;
	}

	private static bool IsValidLOGICAL_PROCESSOR_RELATIONSHIP(LLCpuHelpers.LOGICAL_PROCESSOR_RELATIONSHIP input, Action<IntPtr> callback)
	{
		int returnedLength = 0;
		if (!LLCpuHelpers.GetLogicalProcessorInformationEx(input, IntPtr.Zero, ref returnedLength) && Marshal.GetLastWin32Error() == 122 && returnedLength > 0)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(returnedLength);
			try
			{
				if (!LLCpuHelpers.GetLogicalProcessorInformationEx(input, intPtr, ref returnedLength))
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					if (num < returnedLength)
					{
						IntPtr intPtr2 = IntPtr.Add(intPtr, num);
						int num2 = Marshal.ReadInt32(intPtr2, 4);
						if (num2 <= 0 || num + num2 > returnedLength)
						{
							break;
						}
						callback(intPtr2);
						num += num2;
						continue;
					}
					return num == returnedLength;
				}
				return false;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return false;
	}

	private static void CleanupResources(List<IsECoreItem> items)
	{
		if (items == null || items.Count == 0)
		{
			return;
		}
		List<byte> list = items.Select((IsECoreItem isECoreItem23) => isECoreItem23.GetByte()).Distinct().ToList();
		if (list.Count <= 1)
		{
			foreach (IsECoreItem item in items)
			{
				item.IsECore = false;
			}
			return;
		}
		byte b = list.Min();
		foreach (IsECoreItem item2 in items)
		{
			item2.IsECore = item2.GetByte() == b;
		}
	}

	private static IsECoreItem ResolveIsECoreItem(IntPtr handle)
	{
		byte b = Marshal.ReadByte(handle, 8);
		byte @byte = Marshal.ReadByte(handle, 9);
		List<ulong> list = ResolveUInt64(handle);
		int num = list.Count;
		if (num == 0)
		{
			num = 1;
		}
		IsECoreItem isECoreItem = new IsECoreItem();
		isECoreItem.SetFlag(((uint)b & (true ? 1u : 0u)) != 0 && num > 1);
		isECoreItem.SetNumberInt32(num);
		isECoreItem.SetByte(@byte);
		isECoreItem.SetList(list);
		return isECoreItem;
	}

	private static List<ulong> ResolveUInt64(IntPtr handle)
	{
		ushort num = (ushort)Marshal.ReadInt16(handle, 30);
		int num2 = 32;
		int num3 = ((IntPtr.Size == 8) ? 16 : 12);
		int num4 = IntPtr.Size * 8;
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < num; i++)
		{
			IntPtr intPtr = IntPtr.Add(handle, num2 + i * num3);
			ulong num5 = CalculateValueIntPtr(intPtr);
			ushort num6 = (ushort)Marshal.ReadInt16(intPtr, IntPtr.Size);
			for (int j = 0; j < num4; j++)
			{
				if ((num5 & (ulong)(1L << j)) != 0L)
				{
					list.Add(((ulong)num6 << 32) | (uint)j);
				}
			}
		}
		return list;
	}

	private static int CalculateValue(ulong value)
	{
		int num = (int)(value >> 32);
		int num2 = (int)(value & 0xFFFFFFFFL);
		return num * (IntPtr.Size * 8) + num2;
	}

	private static void RunAction3()
	{
		ResetState();
		Count = WmiQueryService5.QueryWmi3();
		Count2 = WmiQueryService5.QueryWmi2();
		AppSettings.Stored.SetTotalThreads(Count2.ToString());
		IsEnabled = Count != Count2;
		Text = ReadRegistryValue();
		CoreItem43.SubEntry subEntry = ResolveSubEntry(Text);
		if (subEntry == null)
		{
			AddEntry2();
			CleanupResources2();
			IsEnabled2 = true;
			return;
		}
		IsEnabled = Count != Count2;
		if (!IsValidSubEntry(subEntry))
		{
			AddEntry2();
			CleanupResources2();
			IsEnabled2 = true;
		}
		else
		{
			AddEntry(subEntry);
			CleanupResources2();
			IsEnabled2 = true;
		}
	}

	private static void CleanupResources2()
	{
		bool flag = List.Select((CoreModel4 coreModel424) => coreModel424.GetNullable()).Distinct().Count((int? value25) => value25.HasValue) > 1;
		bool flag2 = List.Any((CoreModel4 coreModel426) => coreModel426.IsECore);
		foreach (CoreModel4 item in List)
		{
			item.TopologyLabel = ((flag && item.GetNullable().HasValue) ? $"CCD {item.GetNullable().Value + 1}" : (flag2 ? (item.IsECore ? "E-Core" : "P-Core") : null));
		}
	}

	private static CoreItem43.SubEntry ResolveSubEntry(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = (value.Contains("Ultra", StringComparison.OrdinalIgnoreCase) ? value.Split(' ').LastOrDefault() : value.Split('-').LastOrDefault());
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return CoreItem43.List.FirstOrDefault((CoreItem43.SubEntry subEntry32) => subEntry32.GetText().Equals(text, StringComparison.OrdinalIgnoreCase));
	}

	private static string ReadRegistryValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
			string text = registryKey?.GetValue("ProcessorNameString") as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Trim();
			}
		}
		catch
		{
		}
		try
		{
			foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT Name FROM Win32_Processor").Get())
			{
				string text2 = item["Name"]?.ToString();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return text2.Trim();
				}
			}
		}
		catch
		{
		}
		return Text;
	}

	private static void ResetState()
	{
		Count = 0;
		Count2 = 0;
		Count3 = 0;
		Count4 = 0;
		IsEnabled = false;
		Text = "UNKNOWN";
		List.Clear();
	}

	private static ulong CalculateValueIntPtr(IntPtr handle)
	{
		if (IntPtr.Size != 8)
		{
			return (uint)Marshal.ReadInt32(handle);
		}
		return (ulong)Marshal.ReadInt64(handle);
	}
}
