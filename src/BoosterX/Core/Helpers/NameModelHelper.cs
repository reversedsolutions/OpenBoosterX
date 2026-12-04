using BoosterX.Modules.AppFeatures.Modules.StresserX;

namespace BoosterX.Core;

internal static class NameModelHelper
{
	private static BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel _nameModel;

	internal static BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel GetNameModel()
	{
		return _nameModel ?? (_nameModel = BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel.Create(null));
	}

	internal static void SetNameModel(BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel)
	{
		_nameModel = nameModel;
	}
}
