using System;
using System.Collections.Generic;
using System.Windows;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class IconModel5
{
	public string Name { get; }

	public MaterialIconKind Icon { get; }

	public DisplayValueModel CurrentValue { get; }

	public DisplayValueModel TargetValue { get; }

	public string RestoreBlockReason { get; }

	public Visibility RestoreBlockVisibility
	{
		get
		{
			if (RestoreBlockReason != null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool CanApply => RestoreBlockReason == null;

	public IconModel5(SectionKeyModel sectionKeyModel, int count, int count2, IReadOnlyDictionary<string, MaterialIconKind> map, IReadOnlyDictionary<string, string> map2)
	{
		BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService historyService = new BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService(sectionKeyModel, null, map, null);
		Name = historyService.Name;
		Icon = historyService.Icon;
		CurrentValue = sectionKeyModel.Values[count];
		TargetValue = sectionKeyModel.Values[count2];
		if (string.Equals(sectionKeyModel.SectionKey, "BoosterX.Services", StringComparison.Ordinal) && map2.TryGetValue(SvchostService.MatchPattern(sectionKeyModel.Name), out var value))
		{
			RestoreBlockReason = value;
		}
	}
}
