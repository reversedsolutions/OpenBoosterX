using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler73 : ParentModelHandler7
{
	private int? _nullable;

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			if (GetNullable().HasValue)
			{
				ParentModel parentModel2 = ParentModelHandler7.ResolveParentModel(item, timeSpanEntry, GetNullable().GetValueOrDefault());
				if (parentModel2 != null)
				{
					yield return parentModel2;
				}
				continue;
			}
			if (!(item is JArray) && !(item is NameModel24))
			{
				if (!(timeSpanEntry?.GetFlag() ?? false))
				{
					continue;
				}
				throw new BoosterXException3("Index * not valid on {0}.".FormatText(CultureInfo.InvariantCulture, item.GetType().Name));
			}
			foreach (ParentModel item2 in (IEnumerable<ParentModel>)item)
			{
				yield return item2;
			}
		}
	}
}
