using System.Collections.Generic;

namespace BoosterX.Core;

internal interface IProcessX
{
	bool Validate(IEnumerable<string> items);

	void CleanupResources();
}
