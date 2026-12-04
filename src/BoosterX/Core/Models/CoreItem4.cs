using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking.Modules.WinServices;

namespace BoosterX.Core;

public sealed class CoreItem4
{
	public static readonly WinServicesCatalog.SubEntry SubEntry;

	public static readonly WinServicesCatalog.SubEntry SubEntry2;

	public static readonly WinServicesCatalog.SubEntry SubEntry3;

	public static readonly WinServicesCatalog.SubEntry SubEntry4;

	static CoreItem4()
	{
		WinServicesCatalog.SubEntry subEntry = new WinServicesCatalog.SubEntry();
		subEntry.SetList(new List<WinServicesCatalog.IsRedItem>
		{
			StoreXServicesManager.IsRedItem10,
			StoreXServicesManager.IsRedItem2,
			StoreXServicesManager.IsRedItem5,
			StoreXServicesManager.IsRedItem12,
			StoreXServicesManager.IsRedItem14,
			StoreXServicesManager.IsRedItem15,
			StoreXServicesManager.IsRedItem16,
			StoreXServicesManager.IsRedItem3,
			StoreXServicesManager.IsRedItem21,
			StoreXServicesManager.IsRedItem13,
			StoreXServicesManager.IsRedItem23,
			StoreXServicesManager.IsRedItem24,
			StoreXServicesManager.IsRedItem29,
			StoreXServicesManager.IsRedItem28,
			StoreXServicesManager.IsRedItem26,
			StoreXServicesManager.IsRedItem34,
			StoreXServicesManager.IsRedItem37,
			StoreXServicesManager.IsRedItem38,
			StoreXServicesManager.IsRedItem31,
			StoreXServicesManager.IsRedItem25
		});
		SubEntry = subEntry;
		WinServicesCatalog.SubEntry subEntry2 = new WinServicesCatalog.SubEntry();
		subEntry2.SetList(new List<WinServicesCatalog.IsRedItem>
		{
			StoreXServicesManager.IsRedItem11,
			StoreXServicesManager.IsRedItem7,
			StoreXServicesManager.IsRedItem8,
			StoreXServicesManager.IsRedItem4,
			StoreXServicesManager.IsRedItem9,
			StoreXServicesManager.IsRedItem19,
			StoreXServicesManager.IsRedItem17,
			StoreXServicesManager.IsRedItem6,
			StoreXServicesManager.IsRedItem20,
			StoreXServicesManager.IsRedItem30,
			StoreXServicesManager.IsRedItem33,
			StoreXServicesManager.IsRedItem22,
			StoreXServicesManager.IsRedItem35,
			StoreXServicesManager.IsRedItem36,
			StoreXServicesManager.IsRedItem27,
			StoreXServicesManager.IsRedItem32
		});
		SubEntry2 = subEntry2;
		WinServicesCatalog.SubEntry subEntry3 = new WinServicesCatalog.SubEntry();
		subEntry3.SetList(new List<WinServicesCatalog.IsRedItem>
		{
			StoreXServicesManager.IsRedItem10,
			StoreXServicesManager.IsRedItem14,
			StoreXServicesManager.IsRedItem15,
			StoreXServicesManager.IsRedItem16,
			StoreXServicesManager.IsRedItem3,
			StoreXServicesManager.IsRedItem21,
			StoreXServicesManager.IsRedItem13,
			StoreXServicesManager.IsRedItem24,
			StoreXServicesManager.IsRedItem29,
			StoreXServicesManager.IsRedItem28,
			StoreXServicesManager.IsRedItem34,
			StoreXServicesManager.IsRedItem37,
			StoreXServicesManager.IsRedItem38,
			StoreXServicesManager.IsRedItem31,
			StoreXServicesManager.IsRedItem25
		});
		SubEntry3 = subEntry3;
		WinServicesCatalog.SubEntry subEntry4 = new WinServicesCatalog.SubEntry();
		subEntry4.SetList(new List<WinServicesCatalog.IsRedItem>
		{
			StoreXServicesManager.IsRedItem7,
			StoreXServicesManager.IsRedItem11,
			StoreXServicesManager.IsRedItem10,
			StoreXServicesManager.IsRedItem2,
			StoreXServicesManager.IsRedItem5,
			StoreXServicesManager.IsRedItem12,
			StoreXServicesManager.IsRedItem14,
			StoreXServicesManager.IsRedItem15,
			StoreXServicesManager.IsRedItem16,
			StoreXServicesManager.IsRedItem3,
			StoreXServicesManager.IsRedItem21,
			StoreXServicesManager.IsRedItem13,
			StoreXServicesManager.IsRedItem23,
			StoreXServicesManager.IsRedItem24,
			StoreXServicesManager.IsRedItem29,
			StoreXServicesManager.IsRedItem28,
			StoreXServicesManager.IsRedItem26,
			StoreXServicesManager.IsRedItem34,
			StoreXServicesManager.IsRedItem37,
			StoreXServicesManager.IsRedItem38,
			StoreXServicesManager.IsRedItem31,
			StoreXServicesManager.IsRedItem25,
			StoreXServicesManager.IsRedItem8,
			StoreXServicesManager.IsRedItem9,
			StoreXServicesManager.IsRedItem17,
			StoreXServicesManager.IsRedItem6,
			StoreXServicesManager.IsRedItem20,
			StoreXServicesManager.IsRedItem30,
			StoreXServicesManager.IsRedItem33,
			StoreXServicesManager.IsRedItem22,
			StoreXServicesManager.IsRedItem35,
			StoreXServicesManager.IsRedItem36,
			StoreXServicesManager.IsRedItem27,
			StoreXServicesManager.IsRedItem32
		});
		SubEntry4 = subEntry4;
	}

	public static List<string> GetString()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		if (SubEntry4?.GetList() == null)
		{
			return list;
		}
		foreach (WinServicesCatalog.IsRedItem item in SubEntry4.GetList())
		{
			if (item?.Services == null)
			{
				continue;
			}
			foreach (string service in item.Services)
			{
				if (service != null && hashSet.Add(service))
				{
					list.Add(service);
				}
			}
		}
		return list;
	}
}
