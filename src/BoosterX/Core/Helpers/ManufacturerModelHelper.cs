using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class ManufacturerModelHelper
{
	public static bool Matches(ManufacturerModel2 manufacturerModel2)
	{
		return string.Equals(manufacturerModel2?.Status, "Started", StringComparison.OrdinalIgnoreCase);
	}

	public static ManufacturerModel2[] ResolveManufacturerModel2(IReadOnlyList<ManufacturerModel2> items)
	{
		if (items != null && items.Count != 0)
		{
			return items.Where((ManufacturerModel2 manufacturerMo5) => manufacturerMo5 != null && !string.IsNullOrEmpty(manufacturerMo5.Id) && CoreUtility12.List.Any((string value2) => !string.IsNullOrEmpty(value2) && manufacturerMo5.Id.StartsWith(value2, StringComparison.OrdinalIgnoreCase))).ToArray();
		}
		return Array.Empty<ManufacturerModel2>();
	}

	public static KindModel6[] ResolveKindModel6(IReadOnlyList<ManufacturerModel2> items)
	{
		if (items != null && items.Count != 0)
		{
			List<KindModel6> list = new List<KindModel6>(4);
			IEnumerable<ManufacturerModel2> items2 = items.Where((ManufacturerModel2 manufacturerMo6) => manufacturerMo6 != null && !string.IsNullOrEmpty(manufacturerMo6.GetText()) && manufacturerMo6.GetText().Equals("Bluetooth", StringComparison.OrdinalIgnoreCase));
			list.Add(new KindModel6(BluetoothMode.Bluetooth, items2));
			IEnumerable<ManufacturerModel2> items3 = items.Where((ManufacturerModel2 manufacturerMo7) => manufacturerMo7 != null && !string.IsNullOrEmpty(manufacturerMo7.GetText()) && (manufacturerMo7.GetText().Equals("PrintQueue", StringComparison.OrdinalIgnoreCase) || manufacturerMo7.GetText().Equals("Printer", StringComparison.OrdinalIgnoreCase)));
			list.Add(new KindModel6(BluetoothMode.PrintQueue, items3));
			IEnumerable<ManufacturerModel2> items4 = items.Where((ManufacturerModel2 manufacturerMo8) => manufacturerMo8 != null && !string.IsNullOrEmpty(manufacturerMo8.Name) && manufacturerMo8.Name.StartsWith("WAN Miniport", StringComparison.OrdinalIgnoreCase));
			list.Add(new KindModel6(BluetoothMode.WanMiniports, items4));
			IEnumerable<ManufacturerModel2> items5 = items.Where((ManufacturerModel2 manufacturerMo9) => manufacturerMo9 != null && !string.IsNullOrEmpty(manufacturerMo9.GetText3()) && manufacturerMo9.GetText3().Equals("28 (0x1C) [CM_PROB_FAILED_INSTALL]", StringComparison.OrdinalIgnoreCase));
			list.Add(new KindModel6(BluetoothMode.NoDriverDevices, items5));
			return list.Where((KindModel6 kindModel610) => kindModel610.Devices.Length != 0).ToArray();
		}
		return Array.Empty<KindModel6>();
	}
}
