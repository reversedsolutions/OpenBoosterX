using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class CustomAbsolutePathManager2 : AbsolutePathManager2
{
	public AbsolutePath GetAbsolutePath5()
	{
		return GetAbsolutePath().CreateAbsolutePathString("bottle.yml");
	}
}
