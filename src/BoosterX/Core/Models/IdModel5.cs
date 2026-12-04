using System.Collections.Generic;
using System.Threading;

namespace BoosterX.Core;

internal interface IdModel5
{
	string Id { get; }

	IEnumerable<TitleModel11> Check(CancellationToken cancellationToken);
}
