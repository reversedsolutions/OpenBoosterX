using System.Collections.Generic;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal interface IBoosterXService7<T> where T : AbsolutePathManager2
{
	IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage>> CreateOneOf();
}
