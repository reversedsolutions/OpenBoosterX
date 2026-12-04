using System.Windows;
using Material.Icons;

namespace BoosterX.Core;

internal interface NameEngModel
{
	string Name { get; }

	string NameEng { get; }

	string LinkId { get; }

	string SearchInfo { get; }

	string CategoryKey { get; }

	CoreItem19.KeyItem Category { get; }

	MaterialIconKind CategoryIcon { get; }

	MaterialIconKind Icon { get; }

	string Description { get; }

	RelayCommand RunFix { get; }

	bool Possible { get; }

	Visibility Visibility { get; set; }
}
