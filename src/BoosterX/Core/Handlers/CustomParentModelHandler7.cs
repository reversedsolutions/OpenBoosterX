using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler7 : ParentModelHandler7
{
	internal List<string> _list;

	public CustomParentModelHandler7(List<string> items)
	{
		_list = items;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			if (item is JObject jObject)
			{
				foreach (string item2 in _list)
				{
					ParentModel parentModel2 = jObject[item2];
					if (parentModel2 != null)
					{
						yield return parentModel2;
					}
					if (timeSpanEntry?.GetFlag() ?? false)
					{
						throw new BoosterXException3("Property '{0}' does not exist on JObject.".FormatText(CultureInfo.InvariantCulture, item2));
					}
				}
			}
			else if (timeSpanEntry?.GetFlag() ?? false)
			{
				throw new BoosterXException3("Properties {0} not valid on {1}.".FormatTextString(CultureInfo.InvariantCulture, string.Join(", ", _list.Select((string value13) => "'" + value13 + "'")), item.GetType().Name));
			}
		}
	}
}
