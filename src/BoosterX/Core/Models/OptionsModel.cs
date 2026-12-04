using System.Collections.Generic;
using System.Collections.ObjectModel;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class OptionsModel
{
	public string Name { get; }

	public ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel2> Options { get; }

	internal OptionsModel(string value, IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel2> items)
	{
		Name = value;
		Options = new ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel2>(items);
	}
}
