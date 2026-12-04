using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXRegistryStorageService : RegistryStorageService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public HashSet<string> _set;

		public ObservableCollection<ExeNameModel> Items;
	}

	public ObservableCollection<ExeNameModel> GetExeNameModel()
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.Items = new ObservableCollection<ExeNameModel>();
		localClosure._set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = BoosterX.Core.RegistryHelper.ReadRegistryValueString("ProcessX");
		if (list != null)
		{
			AddEntry(list.Where((string value3) => !string.Equals(value3, "Apps", StringComparison.OrdinalIgnoreCase) && !string.Equals(value3, "Games", StringComparison.OrdinalIgnoreCase) && !string.Equals(value3, "Processes", StringComparison.OrdinalIgnoreCase) && !string.Equals(value3, "Watchdog", StringComparison.OrdinalIgnoreCase)).ToList(), AppMode.Game, ref localClosure);
		}
		return localClosure.Items;
	}

	internal static void AddEntry(List<string> items, AppMode appMode, ref LocalClosure localClosure)
	{
		if (items == null)
		{
			return;
		}
		foreach (string item in items)
		{
			if (localClosure._set.Add(item))
			{
				localClosure.Items.Add(new ExeNameModel(item, appMode));
			}
		}
	}
}
