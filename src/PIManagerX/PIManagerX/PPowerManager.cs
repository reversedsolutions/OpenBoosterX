using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PIManagerX;

public class PPowerManager
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	public delegate void EffectivePowerModeCallback(int mode, IntPtr context);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint GetPowerModeDelegate(out Guid powerModeGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint SetPowerModeDelegate(ref Guid powerModeGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int RegisterPowerModeDelegate(uint version, EffectivePowerModeCallback callback, IntPtr context, out IntPtr registration);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int UnregisterPowerModeDelegate(IntPtr registration);

	private static class PowerModeExports
	{
		private static readonly IntPtr Module = LoadModule();

		internal static readonly GetPowerModeDelegate GetAc = Load<GetPowerModeDelegate>("PowerGetUserConfiguredACPowerMode");

		internal static readonly SetPowerModeDelegate SetAc = Load<SetPowerModeDelegate>("PowerSetUserConfiguredACPowerMode");

		internal static readonly GetPowerModeDelegate GetDc = Load<GetPowerModeDelegate>("PowerGetUserConfiguredDCPowerMode");

		internal static readonly SetPowerModeDelegate SetDc = Load<SetPowerModeDelegate>("PowerSetUserConfiguredDCPowerMode");

		internal static readonly RegisterPowerModeDelegate Register = Load<RegisterPowerModeDelegate>("PowerRegisterForEffectivePowerModeNotifications");

		internal static readonly UnregisterPowerModeDelegate Unregister = Load<UnregisterPowerModeDelegate>("PowerUnregisterFromEffectivePowerModeNotifications");

		private static IntPtr LoadModule()
		{
			IntPtr moduleHandle = PManagerX.GetModuleHandle("powrprof.dll");
			if (!(moduleHandle == IntPtr.Zero))
			{
				return moduleHandle;
			}
			return PManagerX.LoadLibrary("powrprof.dll");
		}

		private static T Load<T>(string name) where T : class
		{
			IntPtr intPtr = ((Module == IntPtr.Zero) ? IntPtr.Zero : PManagerX.GetProcAddress(Module, name));
			if (!(intPtr == IntPtr.Zero))
			{
				return Marshal.GetDelegateForFunctionPointer(intPtr, typeof(T)) as T;
			}
			return null;
		}
	}

	private const uint AccessScheme = 16u;

	private const uint ErrorSuccess = 0u;

	private const uint ErrorMoreData = 234u;

	private const uint ErrorNoMoreItems = 259u;

	public static bool IsUserConfiguredPowerModeAvailable
	{
		get
		{
			if (PowerModeExports.GetAc != null && PowerModeExports.SetAc != null && PowerModeExports.GetDc != null)
			{
				return PowerModeExports.SetDc != null;
			}
			return false;
		}
	}

	public static bool IsEffectivePowerModeNotificationAvailable
	{
		get
		{
			if (PowerModeExports.Register != null)
			{
				return PowerModeExports.Unregister != null;
			}
			return false;
		}
	}

	public static uint GetUserConfiguredPowerMode(bool ac, out Guid mode)
	{
		mode = Guid.Empty;
		return (uint)(((int?)(ac ? PowerModeExports.GetAc : PowerModeExports.GetDc)?.Invoke(out mode)) ?? (-1));
	}

	public static uint SetUserConfiguredPowerMode(bool ac, Guid mode)
	{
		return (uint)(((int?)(ac ? PowerModeExports.SetAc : PowerModeExports.SetDc)?.Invoke(ref mode)) ?? (-1));
	}

	public static int RegisterEffectivePowerModeNotifications(uint version, EffectivePowerModeCallback callback, IntPtr context, out IntPtr registration)
	{
		registration = IntPtr.Zero;
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (PowerModeExports.Register != null)
		{
			return PowerModeExports.Register(version, callback, context, out registration);
		}
		return -2147024769;
	}

	public static int UnregisterEffectivePowerModeNotifications(IntPtr registration)
	{
		if (PowerModeExports.Unregister != null)
		{
			return PowerModeExports.Unregister(registration);
		}
		return -2147024769;
	}

	[DllImport("powrprof.dll", SetLastError = true)]
	public static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, out IntPtr ActivePolicyGuid);

	[DllImport("powrprof.dll", SetLastError = true)]
	public static extern uint PowerReadACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, out uint AcValueIndex);

	[DllImport("powrprof.dll", SetLastError = true)]
	public static extern uint PowerReadDCValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, out uint DcValueIndex);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr LocalFree(IntPtr hMem);

	[DllImport("powrprof.dll")]
	private static extern uint PowerSetActiveScheme(IntPtr userRootPowerKey, ref Guid schemeGuid);

	public static IReadOnlyList<Guid> GetSchemeIds()
	{
		List<Guid> list = new List<Guid>();
		uint num = 0u;
		while (true)
		{
			Guid Buffer = Guid.Empty;
			uint BufferSize = (uint)Marshal.SizeOf(typeof(Guid));
			uint num2 = PManagerX.PowerEnumerate(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 16u, num, ref Buffer, ref BufferSize);
			switch (num2)
			{
			case 259u:
				return list;
			default:
				throw new Win32Exception((int)num2);
			case 0u:
				break;
			}
			list.Add(Buffer);
			num++;
		}
	}

	public static Guid GetActiveSchemeId()
	{
		IntPtr ActivePolicyGuid;
		uint num = PowerGetActiveScheme(IntPtr.Zero, out ActivePolicyGuid);
		if (num != 0)
		{
			throw new Win32Exception((int)num);
		}
		try
		{
			return Marshal.PtrToStructure<Guid>(ActivePolicyGuid);
		}
		finally
		{
			LocalFree(ActivePolicyGuid);
		}
	}

	public static string GetSchemeFriendlyName(Guid scheme)
	{
		uint BufferSize = 0u;
		uint num = PManagerX.PowerReadFriendlyName(IntPtr.Zero, ref scheme, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref BufferSize);
		if (num != 234 && num != 0)
		{
			throw new Win32Exception((int)num);
		}
		if (BufferSize == 0)
		{
			return scheme.ToString("D");
		}
		IntPtr intPtr = Marshal.AllocHGlobal((int)BufferSize);
		try
		{
			num = PManagerX.PowerReadFriendlyName(IntPtr.Zero, ref scheme, IntPtr.Zero, IntPtr.Zero, intPtr, ref BufferSize);
			if (num != 0)
			{
				throw new Win32Exception((int)num);
			}
			return Marshal.PtrToStringUni(intPtr)?.TrimEnd(default(char)) ?? scheme.ToString("D");
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static void SetActiveScheme(Guid scheme)
	{
		uint num = PowerSetActiveScheme(IntPtr.Zero, ref scheme);
		if (num != 0)
		{
			throw new Win32Exception((int)num);
		}
	}
}
