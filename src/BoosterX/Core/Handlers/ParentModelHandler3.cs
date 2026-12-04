using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ParentModelHandler3 : ParentModelHandler7
{
	internal ParentModelHandler6 _parentModelHandler6;

	public ParentModelHandler3(ParentModelHandler6 parentModelHandler6)
	{
		_parentModelHandler6 = parentModelHandler6;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			foreach (ParentModel item2 in (IEnumerable<ParentModel>)item)
			{
				if (_parentModelHandler6.IsValidParentModel(parentModel, item2, timeSpanEntry))
				{
					yield return item2;
				}
			}
		}
	}
}
