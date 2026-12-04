using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Threading;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class MemoryTimingsHelper
{
	private sealed class SubEntry : IUInt32Provider
	{
		private readonly PawnIo _pawnIo;

		private readonly bool _isEnabled;

		internal SubEntry(PawnIo pawnIo, bool flag)
		{
			_pawnIo = pawnIo;
			_isEnabled = flag;
		}

		public uint? ResolveUInt32(uint value)
		{
			ulong? num = ResolveUInt64String(_isEnabled ? "ioctl_read_smn" : "ioctl_read_dword", value);
			if (!num.HasValue)
			{
				return null;
			}
			return (uint)num.Value;
		}

		uint? IUInt32Provider.ResolveUInt32(uint value)
		{

			return this.ResolveUInt32(value);
		}

		public ulong? ResolveUInt64(uint value)
		{
			return ResolveUInt64String("ioctl_read_qword", value);
		}

		ulong? IUInt32Provider.ResolveUInt64(uint value)
		{

			return this.ResolveUInt64(value);
		}

		private ulong? ResolveUInt64String(string value, uint count)
		{
			long[] array = new long[1];
			if (_pawnIo.ExecuteHr(value, new long[1] { count }, 1u, array, 1u, out var returnSize) >= 0 && returnSize == 1)
			{
				return (ulong)array[0];
			}
			return null;
		}
	}

	private static readonly object _syncRoot = new object();

	internal static ActiveMemorySnapshot GetActiveMemorySnapshot()
	{
		if (!Monitor.TryEnter(_syncRoot))
		{
			return ActiveMemorySnapshot.Unavailable("busy");
		}
		try
		{
			ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
			if (errorModel.GetNullable().HasValue && errorModel.GetNullable2().HasValue && IsIntelCpu(errorModel.GetText(), errorModel.GetNullable().Value, errorModel.GetNullable2().Value))
			{
				string text = QueryWmi();
				if (text == null)
				{
					return ActiveMemorySnapshot.Unavailable("unsupported-memory");
				}
				if (!PawnIo.IsOpen)
				{
					LibreHardwareService.Open();
				}
				if (!PawnIo.IsOpen)
				{
					return ActiveMemorySnapshot.Unavailable("driver-unavailable");
				}
				bool flag;
				string text2 = ((flag = errorModel.GetText() == "AuthenticAMD") ? "AMDFamily17" : "IntelMCHBAR");
				PawnIo pawnIo = PawnIo.LoadModuleFromResource(typeof(MemoryTimingsHelper).Assembly, "BoosterX.Resources.Embedded.PawnIo." + text2 + ".bin");
				try
				{
					if (pawnIo.IsLoaded)
					{
						Mutex mutex = new Mutex(initiallyOwned: false, "Global\\Access_PCI");
						try
						{
							bool flag2;
							try
							{
								flag2 = mutex.WaitOne(1000);
							}
							catch (AbandonedMutexException)
							{
								flag2 = true;
							}
							if (flag2)
							{
								try
								{
									return ResolveActiveMemorySnapshot(errorModel.GetText(), errorModel.GetNullable().Value, errorModel.GetNullable2().Value, text, new SubEntry(pawnIo, flag));
								}
								finally
								{
									mutex.ReleaseMutex();
								}
							}
							return ActiveMemorySnapshot.Unavailable("busy");
						}
						finally
						{
							((IDisposable)mutex).Dispose();
						}
					}
					return ActiveMemorySnapshot.Unavailable("module-unavailable");
				}
				finally
				{
					pawnIo.Close();
				}
			}
			return ActiveMemorySnapshot.Unavailable("unsupported-cpu");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[MemoryTimings] Active controller snapshot unavailable.", exception);
			return ActiveMemorySnapshot.Unavailable("read-failed");
		}
		finally
		{
			Monitor.Exit(_syncRoot);
		}
	}

	internal static bool IsIntelCpu(string value, int count, int count2)
	{
		if (value == "GenuineIntel")
		{
			bool result;
			if (result = count == 6)
			{
				bool flag;
				switch (count2)
				{
				default:
					flag = false;
					break;
				case 151:
				case 154:
				case 183:
				case 186:
				case 191:
					flag = true;
					break;
				}
				result = flag;
			}
			return result;
		}
		if (value != "AuthenticAMD")
		{
			return false;
		}
		switch (count)
		{
		case 23:
		{
			bool flag;
			switch (count2)
			{
			default:
				flag = false;
				break;
			case 1:
			case 8:
			case 17:
			case 24:
			case 49:
			case 96:
			case 104:
			case 113:
				flag = true;
				break;
			}
			return flag;
		}
		default:
			return false;
		case 25:
		{
			bool flag;
			switch (count2)
			{
			default:
				flag = false;
				break;
			case 1:
			case 8:
			case 33:
			case 68:
			case 80:
			case 97:
			case 116:
			case 117:
				flag = true;
				break;
			}
			return flag;
		}
		case 26:
			return (count2 == 2 || count2 == 32 || count2 == 68) ? true : false;
		}
	}

	private static string QueryWmi()
	{
		HashSet<int> hashSet = new HashSet<int>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT SMBIOSMemoryType FROM Win32_PhysicalMemory", new EnumerationOptions
		{
			Timeout = TimeSpan.FromSeconds(2.0)
		});
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				using (item)
				{
					hashSet.Add(Convert.ToInt32(item["SMBIOSMemoryType"]));
				}
			}
			if (hashSet.Count == 1)
			{
				return hashSet.Single() switch
				{
					34 => "DDR5",
					26 => "DDR4",
					_ => null,
				};
			}
			return null;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	internal static ActiveMemorySnapshot ResolveActiveMemorySnapshot(string value, int count, int count2, string text3, IUInt32Provider uInt32Provider)
	{
		if (!IsIntelCpu(value, count, count2))
		{
			return ActiveMemorySnapshot.Unavailable("unsupported-cpu");
		}
		if ((!(text3 == "DDR4") && !(text3 == "DDR5")) || 1 == 0)
		{
			return ActiveMemorySnapshot.Unavailable("unsupported-memory");
		}
		bool flag = value == "AuthenticAMD";
		ActiveMemorySnapshot activeMemorySnapshot = new ActiveMemorySnapshot
		{
			Source = (flag ? "AMD UMC / PawnIO 0.2.11" : "Intel IMC / PawnIO 0.2.11")
		};
		bool flag2 = false;
		for (int i = 0; i < (flag ? 12 : 4); i++)
		{
			uint num = (uint)(flag ? (i << 20) : (i / 2 * 65536));
			ControllerDto controllerDto4 = new ControllerDto
			{
				Controller = ((!flag) ? (i / 2) : 0),
				Channel = (flag ? i : (i % 2))
			};
			bool flag4;
			if (flag)
			{
				uint? num2 = uInt32Provider.ResolveUInt32(num | 0x50DF0u);
				if (!num2.HasValue || num2.GetValueOrDefault() == uint.MaxValue)
				{
					flag2 = true;
					continue;
				}
				if ((num2.Value & 0x80000u) != 0)
				{
					continue;
				}
				uint? num3 = uInt32Provider.ResolveUInt32(num | 0x50000u);
				uint? num4 = uInt32Provider.ResolveUInt32(num | 0x50008u);
				if (!num3.HasValue || !num4.HasValue || num3.GetValueOrDefault() == uint.MaxValue || num4.GetValueOrDefault() == uint.MaxValue)
				{
					flag2 = true;
					continue;
				}
				if (((num3.Value | num4.Value) & 1) == 0)
				{
					continue;
				}
				bool flag3 = text3 == "DDR5";
				List<uint?> list = new List<uint?>();
				for (uint num5 = 0u; num5 < (uint)(flag3 ? 4 : 2); num5++)
				{
					list.Add(uInt32Provider.ResolveUInt32(num | (328288 + num5 * 4)));
				}
				flag4 = ControllerDtoHelper.IsValidControllerDto(controllerDto4, uInt32Provider.ResolveUInt32(num | 0x50204u), uInt32Provider.ResolveUInt32(num | 0x50208u), uInt32Provider.ResolveUInt32(num | 0x50200u), list, flag3);
			}
			else
			{
				uint? num6 = uInt32Provider.ResolveUInt32(num + 55296);
				int num7 = (num6.HasValue ? ((int)(num6.Value & 7)) : (-1));
				if ((uint)num7 > 1u)
				{
					flag2 = true;
					continue;
				}
				uint? num8 = uInt32Provider.ResolveUInt32(num + 55308 + (uint)(i % 2 * 4));
				if (!num8.HasValue || num8.GetValueOrDefault() == uint.MaxValue)
				{
					flag2 = true;
					continue;
				}
				if ((num8.Value & 0x7F007F) == 0)
				{
					continue;
				}
				if (num7 == 1 != (text3 == "DDR5"))
				{
					flag2 = true;
					continue;
				}
				uint num9 = num + 57344 + (uint)(i % 2 * 2048);
				flag4 = ControllerDtoHelper.IsValidControllerDto2(controllerDto4, uInt32Provider.ResolveUInt64(num9), uInt32Provider.ResolveUInt64(num9 + 112), uInt32Provider.ResolveUInt32(num9 + 1084), uInt32Provider.ResolveUInt64(num9 + 136));
			}
			if (!flag4)
			{
				controllerDto4.Error = "invalid-or-unreadable";
				flag2 = true;
			}
			activeMemorySnapshot.Channels.Add(controllerDto4);
		}
		activeMemorySnapshot.Status = ((!activeMemorySnapshot.Channels.Any((ControllerDto controllerDto3) => controllerDto3.Validate())) ? "unavailable" : (flag2 ? "partial" : "available"));
		activeMemorySnapshot.Reason = ((activeMemorySnapshot.Status == "available") ? null : "read-failed");
		return new ActiveMemorySnapshot
		{
			CapturedUtc = activeMemorySnapshot.CapturedUtc,
			Source = activeMemorySnapshot.Source,
			Status = activeMemorySnapshot.Status,
			Reason = activeMemorySnapshot.Reason,
			Channels = activeMemorySnapshot.Channels,
			DdrGeneration = text3
		};
	}
}
