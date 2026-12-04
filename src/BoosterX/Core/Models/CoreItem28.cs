using System.Collections.Generic;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal abstract class CoreItem28
{
	protected internal CoreItem28()
	{
	}

	public abstract IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<IDisplayNameModel, ErrorMessage>> CreateOneOf();
}
