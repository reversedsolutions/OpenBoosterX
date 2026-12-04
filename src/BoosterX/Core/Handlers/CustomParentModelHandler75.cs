using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler75 : ParentModelHandler7
{
	internal List<int> _list;

	public CustomParentModelHandler75(List<int> items)
	{
		_list = items;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			foreach (int item2 in _list)
			{
				ParentModel parentModel2 = ParentModelHandler7.ResolveParentModel(item, timeSpanEntry, item2);
				if (parentModel2 != null)
				{
					yield return parentModel2;
				}
			}
		}
	}
}
