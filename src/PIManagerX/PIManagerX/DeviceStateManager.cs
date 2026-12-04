using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PIManagerX;

public static class DeviceStateManager
{
	private struct DeviceInfoData
	{
		public uint Size;

		public Guid ClassGuid;

		public uint DevInst;

		public IntPtr Reserved;
	}

	private const uint CrSuccess = 0u;

	private const uint CrNoSuchDevNode = 13u;

	private const uint CrInvalidDeviceId = 30u;

	private const uint CrNeedRestart = 34u;

	private const uint DnStarted = 8u;

	private const uint DnNeedRestart = 256u;

	private const uint DnHasProblem = 1024u;

	private const uint CmProblemNeedRestart = 14u;

	private const uint CmProblemDisabled = 22u;

	private const uint CmDisableUiNotOk = 4u;

	private const uint CmDisablePersist = 8u;

	private static readonly object StateLock = new object();

	public static DeviceStateResult ChangeState(string instanceId, bool enable)
	{
		ValidateId(instanceId);
		lock (StateLock)
		{
			uint num = CM_Locate_DevNodeW(out var node, instanceId, 0u);
			if (num != 0)
			{
				return MakeResult(instanceId, enable, num, num, 0u, 0u);
			}
			num = (enable ? CM_Enable_DevNode(node, 0u) : CM_Disable_DevNode(node, 12u));
			int num2 = 0;
			DeviceStateResult deviceStateResult;
			while (true)
			{
				uint status;
				uint problem;
				uint readCode = ReadStatus(instanceId, out status, out problem);
				deviceStateResult = MakeResult(instanceId, enable, num, readCode, status, problem);
				if (num != 0 || deviceStateResult.Outcome == DeviceStateOutcome.Applied || deviceStateResult.Outcome == DeviceStateOutcome.RebootRequired || num2 == 20)
				{
					break;
				}
				Thread.Sleep(100);
				num2++;
			}
			return deviceStateResult;
		}
	}

	public static bool IsEnabled(string instanceId)
	{
		ValidateId(instanceId);
		uint status;
		uint problem;
		uint statusCode = ReadStatus(instanceId, out status, out problem);
		return ClassifyOutcome(enable: true, 0u, statusCode, status, problem) == DeviceStateOutcome.Applied;
	}

	public static IReadOnlyList<string> ResolveInstanceIds(string instanceOrHardwareId)
	{
		ValidateId(instanceOrHardwareId);
		uint node;
		uint num = CM_Locate_DevNodeW(out node, instanceOrHardwareId, 0u);
		switch (num)
		{
		case 0u:
			return new string[1] { instanceOrHardwareId };
		default:
			throw new InvalidOperationException($"Cannot locate device {instanceOrHardwareId}; CONFIGRET=0x{num:X}.");
		case 13u:
		case 30u:
		{
			IntPtr intPtr = SetupDiGetClassDevsW(IntPtr.Zero, null, IntPtr.Zero, 6u);
			if (intPtr == new IntPtr(-1))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			try
			{
				List<string> list = new List<string>();
				uint num2 = 0u;
				while (true)
				{
					DeviceInfoData deviceInfoData = default(DeviceInfoData);
					deviceInfoData.Size = (uint)Marshal.SizeOf(typeof(DeviceInfoData));
					DeviceInfoData data = deviceInfoData;
					if (!SetupDiEnumDeviceInfo(intPtr, num2, ref data))
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						if (lastWin32Error == 259)
						{
							break;
						}
						throw new Win32Exception(lastWin32Error);
					}
					if (MatchesHardwareId(ReadIds(intPtr, ref data, 1u), instanceOrHardwareId) || MatchesHardwareId(ReadIds(intPtr, ref data, 2u), instanceOrHardwareId))
					{
						StringBuilder stringBuilder = new StringBuilder(512);
						if (!SetupDiGetDeviceInstanceIdW(intPtr, ref data, stringBuilder, stringBuilder.Capacity, out node))
						{
							throw new Win32Exception(Marshal.GetLastWin32Error());
						}
						list.Add(stringBuilder.ToString());
					}
					num2++;
				}
				return list;
			}
			finally
			{
				SetupDiDestroyDeviceInfoList(intPtr);
			}
		}
		}
	}

	internal static bool MatchesHardwareId(string[] ids, string requestedId)
	{
		return Array.Exists(ids, (string id) => string.Equals(id, requestedId, StringComparison.OrdinalIgnoreCase));
	}

	internal static DeviceStateOutcome ClassifyOutcome(bool enable, uint operationCode, uint statusCode, uint status, uint problem)
	{
		switch (operationCode)
		{
		case 34u:
			return DeviceStateOutcome.RebootRequired;
		case 13u:
			return DeviceStateOutcome.NotPresent;
		default:
			return DeviceStateOutcome.Failed;
		case 0u:
		{
			bool num;
			switch (statusCode)
			{
			case 13u:
				return DeviceStateOutcome.NotPresent;
			default:
				return DeviceStateOutcome.Failed;
			case 0u:
				{
					if ((status & 0x100u) != 0 || problem == 14)
					{
						return DeviceStateOutcome.RebootRequired;
					}
					if (!enable)
					{
						if (problem == 22)
						{
							num = (status & 0x400) != 0;
							goto IL_005e;
						}
					}
					else if (problem == 0 && (status & 0x400) == 0)
					{
						num = (status & 8) != 0;
						goto IL_005e;
					}
					goto IL_0060;
				}
				IL_005e:
				if (num)
				{
					return DeviceStateOutcome.Applied;
				}
				goto IL_0060;
				IL_0060:
				return DeviceStateOutcome.Failed;
			}
		}
		}
	}

	private static DeviceStateResult MakeResult(string id, bool enable, uint code, uint readCode, uint status, uint problem)
	{
		return new DeviceStateResult
		{
			InstanceId = id,
			Outcome = ClassifyOutcome(enable, code, readCode, status, problem),
			OperationCode = code,
			StatusCode = readCode,
			Status = status,
			ProblemCode = problem
		};
	}

	private static uint ReadStatus(string id, out uint status, out uint problem)
	{
		status = 0u;
		problem = 0u;
		uint node;
		uint num = CM_Locate_DevNodeW(out node, id, 0u);
		if (num != 0)
		{
			return num;
		}
		return CM_Get_DevNode_Status(out status, out problem, node, 0u);
	}

	private static string[] ReadIds(IntPtr set, ref DeviceInfoData device, uint property)
	{
		SetupDiGetDeviceRegistryPropertyW(set, ref device, property, out var type, null, 0u, out var requiredSize);
		int lastWin32Error = Marshal.GetLastWin32Error();
		switch (lastWin32Error)
		{
		case 13:
			return Array.Empty<string>();
		default:
			throw new Win32Exception(lastWin32Error);
		case 122:
		{
			byte[] array = new byte[requiredSize];
			if (!SetupDiGetDeviceRegistryPropertyW(set, ref device, property, out type, array, requiredSize, out var _))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return Encoding.Unicode.GetString(array).Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
		}
		}
	}

	private static void ValidateId(string id)
	{
		if (string.IsNullOrWhiteSpace(id) || id.IndexOfAny(new char[6] { '\0', '\r', '\n', '"', '*', '?' }) >= 0)
		{
			throw new ArgumentException("An exact device instance or hardware ID is required.", "id");
		}
	}

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern uint CM_Locate_DevNodeW(out uint node, string id, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Enable_DevNode(uint node, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Disable_DevNode(uint node, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Get_DevNode_Status(out uint status, out uint problem, uint node, uint flags);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr SetupDiGetClassDevsW(IntPtr classGuid, string enumerator, IntPtr hwnd, uint flags);

	[DllImport("setupapi.dll", ExactSpelling = true, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetupDiEnumDeviceInfo(IntPtr set, uint index, ref DeviceInfoData data);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetupDiGetDeviceRegistryPropertyW(IntPtr set, ref DeviceInfoData data, uint property, out uint type, byte[] buffer, uint bufferSize, out uint requiredSize);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetupDiGetDeviceInstanceIdW(IntPtr set, ref DeviceInfoData data, StringBuilder id, int size, out uint requiredSize);

	[DllImport("setupapi.dll", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
}
