using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal static class ProcessPriorityHelper
{
	private static readonly IReadOnlyList<(string, string)> _list = new List<(string, string)>
	{
		(LocalizationService.GetString("ProcessX_PriorityDefault"), string.Empty),
		(LocalizationService.GetString("Idle"), "1"),
		(LocalizationService.GetString("BelowNormal"), "5"),
		(LocalizationService.GetString("Normal"), "2"),
		(LocalizationService.GetString("AboveNormal"), "6"),
		(LocalizationService.GetString("High"), "3"),
		(LocalizationService.GetString("RealTime"), "4")
	};

	private static readonly IReadOnlyList<(string, string)> _list2 = _list.Where(((string, string) valueTuple3) => valueTuple3.Item2 != "4").ToList();

	private static readonly IReadOnlyList<(string, string)> _list3 = new List<(string, string)>
	{
		(LocalizationService.GetString("ProcessX_PriorityDefault"), string.Empty),
		(LocalizationService.GetString("VeryLow"), "0"),
		(LocalizationService.GetString("Low"), "1"),
		(LocalizationService.GetString("Normal"), "2"),
		(LocalizationService.GetString("High"), "3"),
		(LocalizationService.GetString("Critical"), "4")
	};

	private static readonly IReadOnlyList<(string, string)> _list4 = _list3.Where(((string, string) valueTuple4) => valueTuple4.Item2 != "4").ToList();

	internal static readonly IReadOnlyList<(string, string)> _list5 = new List<(string, string)>
	{
		(LocalizationService.GetString("ProcessX_PriorityDefault"), string.Empty),
		(LocalizationService.GetString("Idle"), "0"),
		(LocalizationService.GetString("VeryLow"), "2"),
		(LocalizationService.GetString("Low"), "1"),
		(LocalizationService.GetString("BackgroundLow"), "3"),
		(LocalizationService.GetString("BackgroundHigh"), "4"),
		(LocalizationService.GetString("Normal"), "5")
	};

	internal static IReadOnlyList<(string, string)> Items
	{
		get
		{
			if (!AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
			{
				return _list2;
			}
			return _list;
		}
	}

	internal static IReadOnlyList<(string, string)> Items2
	{
		get
		{
			if (!AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
			{
				return _list4;
			}
			return _list3;
		}
	}
}
