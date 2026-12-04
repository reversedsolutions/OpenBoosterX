using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ParentModelHandler4 : ParentModelHandler7
{
	private List<string> _items;

	public ParentModelHandler4(List<string> items)
	{
		_items = items;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			ParentModel parentModel2 = item;
			while (true)
			{
				HasValuesModel2 parentModel3 = parentModel2 as HasValuesModel2;
				parentModel2 = ParentModelHandler7.ResolveParentModel2(item, parentModel3, parentModel2);
				if (parentModel2 == null)
				{
					break;
				}
				if (!(parentModel2 is NameModel4 nameModel))
				{
					continue;
				}
				foreach (string item2 in _items)
				{
					if (nameModel.Name == item2)
					{
						yield return nameModel.Value;
					}
				}
			}
		}
	}
}
