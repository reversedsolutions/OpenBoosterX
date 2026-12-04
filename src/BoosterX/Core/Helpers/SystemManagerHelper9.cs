using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper9
{
	public static IdModelManager GetIdModelManager()
	{
		IReadOnlyList<IdModel3> idModel = Array.Empty<IdModel3>();
		IReadOnlyList<NumberModel2> numberModel = Array.Empty<NumberModel2>();
		int number = 0;
		int numberInt = 0;
		string text = null;
		string textString = null;
		string text2 = null;
		int num;
		try
		{
			num = checked((int)BoosterXWin32.GetActiveProcessorCount(ushort.MaxValue));
		}
		catch (Exception ex)
		{
			num = Environment.ProcessorCount;
			text2 = ex.GetType().Name;
		}
		try
		{
			idModel = GetIdModel3();
		}
		catch (Exception ex2)
		{
			text = ex2.GetType().Name;
		}
		try
		{
			number = CalculateValue(0);
			numberInt = CalculateValue(3);
		}
		catch (Exception ex3)
		{
			text2 = ex3.GetType().Name;
		}
		try
		{
			numberModel = ResolveNumberModel2(num);
		}
		catch (Exception ex4)
		{
			textString = ex4.GetType().Name;
		}
		IdModelManager idModelManager = new IdModelManager();
		idModelManager.SetIdModel3(idModel);
		idModelManager.SetNumberModel2(numberModel);
		idModelManager.SetNumber(number);
		idModelManager.SetNumberInt32(numberInt);
		idModelManager.SetNumber2(num);
		idModelManager.SetText(text);
		idModelManager.SetTextString(textString);
		idModelManager.SetText2(text2);
		return idModelManager;
	}

	public static bool TryGetValue(out IReadOnlyList<IdModel3> items, out string text)
	{
		try
		{
			items = GetIdModel3();
			text = null;
			return true;
		}
		catch (Exception ex)
		{
			items = Array.Empty<IdModel3>();
			text = ex.GetType().Name;
			return false;
		}
	}

	public static bool TryGetValueByte(out byte data)
	{
		data = byte.MaxValue;
		if (!BoosterXWin32.GetSystemPowerStatus(out var systemPowerStatus))
		{
			return false;
		}
		data = systemPowerStatus.AcLineStatus;
		return true;
	}

	public static bool TryGetValueBoolean(out bool enabled)
	{
		enabled = false;
		if (!BoosterXWin32.GetSystemPowerStatus(out var systemPowerStatus))
		{
			return false;
		}
		enabled = systemPowerStatus.BatteryFlag != 128;
		return true;
	}

	private static IReadOnlyList<IdModel3> GetIdModel3()
	{
		uint returnedLength = 0u;
		bool systemCpuSetInformation = BoosterXWin32.GetSystemCpuSetInformation(IntPtr.Zero, 0u, out returnedLength, IntPtr.Zero, 0u);
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (!systemCpuSetInformation && lastWin32Error != 122)
		{
			throw new Win32Exception(lastWin32Error);
		}
		if (returnedLength == 0)
		{
			return Array.Empty<IdModel3>();
		}
		IntPtr intPtr = Marshal.AllocHGlobal(checked((int)returnedLength));
		try
		{
			if (!BoosterXWin32.GetSystemCpuSetInformation(intPtr, returnedLength, out var returnedLength2, IntPtr.Zero, 0u))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			List<IdModel3> list = new List<IdModel3>();
			int i = 0;
			int num2;
			for (int num = checked((int)returnedLength2); i < num; i += num2)
			{
				IntPtr ptr = IntPtr.Add(intPtr, i);
				num2 = Marshal.ReadInt32(ptr, 0);
				int num3 = Marshal.ReadInt32(ptr, 4);
				if (num2 >= 20 && i + num2 <= num)
				{
					if (num3 == 0)
					{
						byte b = Marshal.ReadByte(ptr, 19);
						IdModel3 idModel = new IdModel3();
						idModel.Id = (uint)Marshal.ReadInt32(ptr, 8);
						idModel.SetUInt16((ushort)Marshal.ReadInt16(ptr, 12));
						idModel.SetByte(Marshal.ReadByte(ptr, 14));
						idModel.SetByte2(Marshal.ReadByte(ptr, 15));
						idModel.SetByte3(Marshal.ReadByte(ptr, 18));
						idModel.SetByte4((byte)((num2 >= 24) ? Marshal.ReadByte(ptr, 20) : 0));
						idModel.SetFlag((b & 1) != 0);
						idModel.SetFlagBoolean((b & 2) != 0);
						idModel.SetFlag2((b & 8) != 0);
						list.Add(idModel);
					}
					continue;
				}
				throw new InvalidOperationException("Invalid SYSTEM_CPU_SET_INFORMATION buffer.");
			}
			return list;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	private static int CalculateValue(int value)
	{
		int returnedLength = 0;
		if (!BoosterXWin32.GetLogicalProcessorInformationEx(value, IntPtr.Zero, ref returnedLength) && Marshal.GetLastWin32Error() == 122 && returnedLength > 0)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(returnedLength);
			try
			{
				if (!BoosterXWin32.GetLogicalProcessorInformationEx(value, intPtr, ref returnedLength))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				int num = 0;
				int num3;
				for (int i = 0; i < returnedLength; i += num3)
				{
					IntPtr ptr = IntPtr.Add(intPtr, i);
					int num2 = Marshal.ReadInt32(ptr, 0);
					num3 = Marshal.ReadInt32(ptr, 4);
					if (num3 >= 8 && i + num3 <= returnedLength)
					{
						if (num2 == value)
						{
							num++;
						}
						continue;
					}
					throw new InvalidOperationException("Invalid SYSTEM_LOGICAL_PROCESSOR_INFORMATION_EX buffer.");
				}
				return num;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		throw new Win32Exception(Marshal.GetLastWin32Error());
	}

	private static IReadOnlyList<NumberModel2> ResolveNumberModel2(int value)
	{
		if (value <= 0)
		{
			return Array.Empty<NumberModel2>();
		}
		int num = checked(value * 24);
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			uint num2 = BoosterXWin32.CallNtPowerInformation(11, IntPtr.Zero, 0u, intPtr, checked((uint)num));
			if (num2 != 0)
			{
				throw new InvalidOperationException($"CallNtPowerInformation returned 0x{num2:X8}.");
			}
			List<NumberModel2> list = new List<NumberModel2>(value);
			for (int i = 0; i < value; i++)
			{
				IntPtr ptr = IntPtr.Add(intPtr, i * 24);
				NumberModel2 numberModel = new NumberModel2();
				numberModel.Number = (uint)Marshal.ReadInt32(ptr, 0);
				numberModel.SetNumber((uint)Marshal.ReadInt32(ptr, 4));
				numberModel.SetNumberUInt32((uint)Marshal.ReadInt32(ptr, 8));
				numberModel.SetNumber2((uint)Marshal.ReadInt32(ptr, 12));
				numberModel.SetNumber3((uint)Marshal.ReadInt32(ptr, 16));
				numberModel.SetNumber4((uint)Marshal.ReadInt32(ptr, 20));
				list.Add(numberModel);
			}
			return list;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
