using System;
using LibreHardwareMonitor.Hardware.Cpu;

namespace BoosterX.Modules.Common.Utils.Hardware;

public sealed class HardwareSensorService2
{
	public static (Vendor, int, int, int, string) GetValueTuple()
	{
		CpuId cpuId = CpuId.Get(0, 0);
		if (cpuId != null && cpuId.Vendor != 0)
		{
			int family = (int)cpuId.Family;
			int model = (int)cpuId.Model;
			int stepping = (int)cpuId.Stepping;
			string text = cpuId.Vendor switch
			{
				Vendor.AMD => "AMD", 
				Vendor.Intel => "Intel", 
				_ => throw new NotSupportedException($"Неизвестный Vendor: {cpuId.Vendor}"), 
			};
			string text2 = family.ToString("X2");
			string text3 = model.ToString("X2");
			string item = text + "_F" + text2 + "_M" + text3;
			return (cpuId.Vendor, family, model, stepping, item);
		}
		throw new InvalidOperationException("Не удалось выполнить CPUID или неизвестный Vendor.");
	}
}
