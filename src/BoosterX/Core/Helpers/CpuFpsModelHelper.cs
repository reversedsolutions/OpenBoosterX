using System;

namespace BoosterX.Core;

internal static class CpuFpsModelHelper
{
	internal static readonly CpuFpsModel _cpuFpsModel;

	static CpuFpsModelHelper()
	{
		CpuFpsModel cpuFpsModel = new CpuFpsModel();
		cpuFpsModel.Id = "provisional-dev-reference-2026-08-21";
		cpuFpsModel.SetText("3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184");
		cpuFpsModel.CpuFps = 4000.0;
		cpuFpsModel.SetAmount(675.0);
		cpuFpsModel.SetAmountDouble(740.0);
		cpuFpsModel.SetAmount2(360.0);
		cpuFpsModel.SetAmount3(7600.0);
		cpuFpsModel.SetAmount4(665.0);
		cpuFpsModel.SetAmount5(2.5);
		cpuFpsModel.SetAmount6(4.0);
		cpuFpsModel.SetAmount7(6.0);
		cpuFpsModel.SetAmount8(9.0);
		cpuFpsModel.SetAmount9(12.0);
		cpuFpsModel.SetAmount10(16.0);
		cpuFpsModel.SetAmount11(1.2);
		cpuFpsModel.SetAmount12(1.15);
		cpuFpsModel.SetAmount13(1.2);
		cpuFpsModel.SetAmount14(2.4);
		cpuFpsModel.SetAmount15(1.7777777777777777);
		_cpuFpsModel = cpuFpsModel;
	}

	internal static CpuFpsModel ResolveCpuFpsModel(string value)
	{
		if (!string.Equals(value, _cpuFpsModel.Id, StringComparison.Ordinal))
		{
			return null;
		}
		return _cpuFpsModel;
	}
}
