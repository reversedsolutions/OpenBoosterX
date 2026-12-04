using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomParentModelHandler72 : ParentModelHandler7
{
	internal string _text;

	public CustomParentModelHandler72(string value)
	{
		_text = value;
	}

	public override IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry)
	{
		foreach (ParentModel item in items)
		{
			if (item is JObject jObject)
			{
				if (_text != null)
				{
					ParentModel parentModel2 = jObject[_text];
					if (parentModel2 == null)
					{
						if (timeSpanEntry?.GetFlag() ?? false)
						{
							throw new BoosterXException3("Property '{0}' does not exist on JObject.".FormatText(CultureInfo.InvariantCulture, _text));
						}
					}
					else
					{
						yield return parentModel2;
					}
					continue;
				}
				foreach (KeyValuePair<string, ParentModel> item2 in jObject)
				{
					yield return item2.Value;
				}
			}
			else if (timeSpanEntry?.GetFlag() ?? false)
			{
				throw new BoosterXException3("Property '{0}' not valid on {1}.".FormatTextString(CultureInfo.InvariantCulture, _text ?? "*", item.GetType().Name));
			}
		}
	}
}
