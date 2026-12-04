using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ParentModelHandler2 : ParentModelHandler7
{
	internal ParentModelHandler6 _parentModelHandler6;

	public ParentModelHandler2(ParentModelHandler6 parentModelHandler6)
	{
		_parentModelHandler6 = parentModelHandler6;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			if (item is HasValuesModel2 hasValuesModel)
			{
				foreach (ParentModel item2 in hasValuesModel.GetParentModel7())
				{
					if (_parentModelHandler6.IsValidParentModel(parentModel, item2, timeSpanEntry))
					{
						yield return item2;
					}
				}
			}
			else if (_parentModelHandler6.IsValidParentModel(parentModel, item, timeSpanEntry))
			{
				yield return item;
			}
		}
	}
}
