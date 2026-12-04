using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler74 : ParentModelHandler7
{
	internal string _text;

	public CustomParentModelHandler74(string value)
	{
		_text = value;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			if (_text == null)
			{
				yield return item;
			}
			ParentModel parentModel2 = item;
			while (true)
			{
				HasValuesModel2 parentModel3 = parentModel2 as HasValuesModel2;
				parentModel2 = ParentModelHandler7.ResolveParentModel2(item, parentModel3, parentModel2);
				if (parentModel2 == null)
				{
					break;
				}
				if (parentModel2 is NameModel4 nameModel)
				{
					if (nameModel.Name == _text)
					{
						yield return nameModel.Value;
					}
				}
				else if (_text == null)
				{
					yield return parentModel2;
				}
			}
		}
	}
}
