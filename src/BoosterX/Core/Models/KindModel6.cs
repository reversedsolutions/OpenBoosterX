using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel6
{
	public BluetoothMode Kind { get; }

	public ManufacturerModel2[] Devices { get; }

	public KindModel6(BluetoothMode bluetoothMode, IEnumerable<ManufacturerModel2> items)
	{
		Kind = bluetoothMode;
		Devices = (items ?? Enumerable.Empty<ManufacturerModel2>()).Where((ManufacturerModel2 manufacturerMo3) => manufacturerMo3 != null).ToArray();
	}
}
