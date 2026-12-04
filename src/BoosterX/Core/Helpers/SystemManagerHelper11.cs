using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

public static class SystemManagerHelper11
{
	public static void RunAction()
	{
		try
		{
			bool isEnabled = BackEndService.IsEnabled8;
			PManagerX.SpecFlags specFlags = GetSpecFlags();
			PManagerX.KvaFlags kvaFlags = GetKvaFlags();
			Version version = WmiQueryHelper7.ReadRegistryValue3();
			BackEndService.IsEnabled14 = kvaFlags.Required && !kvaFlags.Enabled;
			bool bpbEnabled = specFlags.BpbEnabled;
			bool flag = specFlags.RetpolineEnabled || specFlags.ImportOptEnabled;
			BackEndService.IsEnabled15 = (BackEndService.IsEnabled17 = (isEnabled ? bpbEnabled : flag)) || !bpbEnabled;
			(bool, bool)? valueTuple = GetValueTuple();
			if (valueTuple.HasValue)
			{
				Version version2 = new Version(10, 0, 22621, 2134);
				BackEndService.IsEnabled16 = valueTuple.Value.Item1 && !valueTuple.Value.Item2 && version < version2;
			}
			else
			{
				BackEndService.IsEnabled16 = false;
			}
		}
		catch
		{
			BackEndService.IsEnabled15 = false;
			BackEndService.IsEnabled14 = false;
			BackEndService.IsEnabled16 = false;
		}
	}

	public static PManagerX.SpecFlags GetSpecFlags()
	{
		int num = Marshal.SizeOf(typeof(PManagerX.SYSTEM_SPECULATION_CONTROL_INFORMATION));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			uint returnLength;
			int num2 = PManagerX.NtQuerySystemInformation(PManagerX.SYSTEM_INFORMATION_CLASS.SystemSpeculationControlInformation, intPtr, (uint)num, out returnLength);
			if (num2 != 0)
			{
				throw new Win32Exception(num2);
			}
			PManagerX.SYSTEM_SPECULATION_CONTROL_INFORMATION obj = (PManagerX.SYSTEM_SPECULATION_CONTROL_INFORMATION)Marshal.PtrToStructure(intPtr, typeof(PManagerX.SYSTEM_SPECULATION_CONTROL_INFORMATION));
			bool bpb = (obj.Flags & 1L) > 0L;
			bool retp = (obj.Flags & 0x4000L) > 0L;
			bool imp = (obj.Flags & 0x8000L) > 0L;
			return new PManagerX.SpecFlags(bpb, retp, imp);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static PManagerX.KvaFlags GetKvaFlags()
	{
		int num = Marshal.SizeOf(typeof(PManagerX.SYSTEM_KERNEL_VA_SHADOW_INFORMATION));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			uint returnLength;
			int num2 = PManagerX.NtQuerySystemInformation(PManagerX.SYSTEM_INFORMATION_CLASS.SystemKernelVaShadowInformation, intPtr, (uint)num, out returnLength);
			if (num2 != 0)
			{
				throw new Win32Exception(num2);
			}
			PManagerX.SYSTEM_KERNEL_VA_SHADOW_INFORMATION sYSTEM_KERNEL_VA_SHADOW_INFORMATION = (PManagerX.SYSTEM_KERNEL_VA_SHADOW_INFORMATION)Marshal.PtrToStructure(intPtr, typeof(PManagerX.SYSTEM_KERNEL_VA_SHADOW_INFORMATION));
			return new PManagerX.KvaFlags(sYSTEM_KERNEL_VA_SHADOW_INFORMATION.KvaShadowRequired != 0, sYSTEM_KERNEL_VA_SHADOW_INFORMATION.KvaShadowEnabled != 0);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	private static (bool ControlPresent, bool CpuNotAffected)? GetValueTuple()
	{
		int systemInfoLength = 64;
		IntPtr intPtr = Marshal.AllocHGlobal(64);
		try
		{
			if (PManagerX.NtQuerySystemInformation(PManagerX.SYSTEM_INFORMATION_CLASS.SystemSpeculationControlInformation, intPtr, (uint)systemInfoLength, out var returnLength) != 0)
			{
				return null;
			}
			ulong num = (ulong)Marshal.ReadInt64(intPtr);
			if (returnLength >= 8)
			{
				bool item = (num & 0x2000000L) > 0L;
				bool item2 = (num & 0x4000000L) > 0L;
				return (item, item2);
			}
			return null;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
