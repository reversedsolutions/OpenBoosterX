using System;
using System.Text;

namespace BoosterX.Core;

internal static class CpuPerformanceStackHelper4
{
	public static ErrorModel2 GetErrorModel2()
	{
		try
		{
			SystemManagerService5 systemManagerService = new SystemManagerService5();
			try
			{
				UInt32Data uInt32Data = systemManagerService.CreateUInt32Data(0u, 0u);
				if (uInt32Data.GetUInt32() < 1)
				{
					throw new InvalidOperationException("CPUID leaf 1 is unavailable.");
				}
				string value = FormatText(uInt32Data);
				UInt32Data uInt32Data2 = systemManagerService.CreateUInt32Data(1u, 0u);
				UInt32Data uInt32Data3 = ((uInt32Data.GetUInt32() >= 6) ? systemManagerService.CreateUInt32Data(6u, 0u) : default(UInt32Data));
				UInt32Data uInt32Data4 = ((uInt32Data.GetUInt32() >= 7) ? systemManagerService.CreateUInt32Data(7u, 0u) : default(UInt32Data));
				UInt32Data uInt32Data5 = systemManagerService.CreateUInt32Data(2147483648u, 0u);
				UInt32Data uInt32Data6 = ((uInt32Data5.GetUInt32() >= 2147483649u) ? systemManagerService.CreateUInt32Data(2147483649u, 0u) : default(UInt32Data));
				UInt32Data uInt32Data7 = ((uInt32Data5.GetUInt32() >= 2147483655u) ? systemManagerService.CreateUInt32Data(2147483655u, 0u) : default(UInt32Data));
				UInt32Data uInt32Data8 = ((uInt32Data5.GetUInt32() >= 2147483656u) ? systemManagerService.CreateUInt32Data(2147483656u, 0u) : default(UInt32Data));
				return ResolveErrorModel2(value, uInt32Data2.GetUInt32(), uInt32Data3.GetUInt32(), uInt32Data4.GetUInt324(), uInt32Data3.GetUInt323(), uInt32Data7.GetUInt324(), uInt32Data8.GetUInt322(), uInt32Data6.GetUInt322());
			}
			finally
			{
				((IDisposable)systemManagerService).Dispose();
			}
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[CpuPerformanceStack] User-mode CPUID capability read failed", ex);
			return new ErrorModel2
			{
				Error = ex.GetType().Name
			};
		}
	}

	internal static ErrorModel2 ResolveErrorModel2(string value, uint count, uint count2, uint count3, uint count4, uint count5, uint count6, uint count7)
	{
		int num = (int)((count >> 8) & 0xF);
		int num2 = (int)((count >> 4) & 0xF);
		int num3 = (int)((count >> 20) & 0xFF);
		int num4 = (int)((count >> 16) & 0xF);
		int value2 = ((num == 15) ? (num + num3) : num);
		bool flag = ((num == 6 || num == 15) ? true : false);
		int value3 = (flag ? (num2 | (num4 << 4)) : num2);
		bool flag2 = string.Equals(value, "GenuineIntel", StringComparison.Ordinal);
		bool flag3 = string.Equals(value, "AuthenticAMD", StringComparison.Ordinal);
		ErrorModel2 errorModel = new ErrorModel2();
		errorModel.SetText(value);
		errorModel.SetInt32(value2);
		errorModel.SetInt322(value3);
		errorModel.SetInt323((int)(count & 0xF));
		errorModel.SetInt324(flag3 ? new int?((int)((count7 >> 28) & 0xF)) : null);
		errorModel.SetBoolean(flag2 && IsValidUInt32(count2, 7));
		errorModel.SetBoolean3(flag2 && IsValidUInt32(count2, 19));
		errorModel.SetBoolean4(flag2 && IsValidUInt32(count2, 23));
		errorModel.SetBoolean2(flag2 && IsValidUInt32(count3, 15));
		errorModel.SetBoolean5(flag2 && IsValidUInt32(count4, 0));
		errorModel.SetBoolean7(flag3 && IsValidUInt32(count6, 27));
		errorModel.SetBoolean8(flag3 && IsValidUInt32(count5, 10));
		errorModel.SetBoolean6(flag3 ? null : new bool?(false));
		return errorModel;
	}

	private static string FormatText(UInt32Data uInt32Data)
	{
		byte[] array = new byte[12];
		Buffer.BlockCopy(BitConverter.GetBytes(uInt32Data.GetUInt322()), 0, array, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(uInt32Data.GetUInt324()), 0, array, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(uInt32Data.GetUInt323()), 0, array, 8, 4);
		return Encoding.ASCII.GetString(array);
	}

	private static bool IsValidUInt32(uint value, int count)
	{
		return (value & (uint)(1 << count)) != 0;
	}
}
