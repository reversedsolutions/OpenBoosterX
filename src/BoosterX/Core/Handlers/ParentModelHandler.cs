using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ParentModelHandler : ParentModelHandler7
{
	public static readonly ParentModelHandler ParentModelHandler2 = new ParentModelHandler();

	private ParentModelHandler()
	{
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		return new ParentModel[1] { parentModel };
	}
}
