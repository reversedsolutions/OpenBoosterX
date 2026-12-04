using System.Collections.Generic;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

public sealed class CoreItem26
{
	public static List<UInt64Manager3> CreateUInt64Manager3()
	{
		LibreHardwareService.Open();
		if (LibreHardwareService.IsEnabled2)
		{
			return new List<UInt64Manager3>();
		}
		HardwareSensorService2.GetValueTuple();
		return null;
	}
}
