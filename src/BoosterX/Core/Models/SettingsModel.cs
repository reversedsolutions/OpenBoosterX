using System.Collections.Generic;
using System.Collections.ObjectModel;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class SettingsModel
{
	public string Name { get; }

	public ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel> Settings { get; }

	internal SettingsModel(string value, IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel> items)
	{
		Name = value;
		Settings = new ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel>(items);
	}
}
