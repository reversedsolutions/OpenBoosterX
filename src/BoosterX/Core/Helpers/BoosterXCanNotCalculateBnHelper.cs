namespace BoosterX.Core;

public static class BoosterXCanNotCalculateBnHelper
{
	public static string FormatText(CoreController40 coreController40)
	{
		if (coreController40 == null)
		{
			return LocalizationService.GetString("BoosterXCanNotCalculateBn");
		}
		int number = coreController40.GetNumber();
		int number2 = coreController40.GetNumber2();
		if (number == number2)
		{
			return LocalizationService.GetString("BalancedBottleneckNoSignificantLean2");
		}
		if (number > 0)
		{
			if (number < 6)
			{
				return LocalizationService.GetString("CpuSlightlyBottlenecked2");
			}
			if (number < 15)
			{
				return LocalizationService.GetString("CpuModerateBottleneck2");
			}
			return LocalizationService.GetString("CpuHighBottleneck2");
		}
		if (number2 > 0)
		{
			if (number2 < 6)
			{
				return LocalizationService.GetString("GpuSlightlyBottlenecked2");
			}
			if (number2 < 15)
			{
				return LocalizationService.GetString("GpuModerateBottleneck2");
			}
			return LocalizationService.GetString("GpuHighBottleneck2");
		}
		return LocalizationService.GetString("BoosterXCanNotCalculateBn");
	}
}
