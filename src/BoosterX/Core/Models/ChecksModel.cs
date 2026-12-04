using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class ChecksModel
{
	private readonly bool _flag;

	public IReadOnlyList<IdModel2> Checks { get; }

	public ChecksModel(IReadOnlyList<IdModel2> items)
	{
		Checks = items;
		_flag = items.Any((IdModel2 idModel23) => idModel23.Validate());
	}

	public bool GetFlag()
	{
		return _flag;
	}
}
