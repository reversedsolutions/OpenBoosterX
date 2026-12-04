using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal abstract class ParentModelHandler7
{
	protected internal ParentModelHandler7()
	{
	}

	public abstract IEnumerable<ParentModel> CreateParentModel(ParentModel parentModel, IEnumerable<ParentModel> items, TimeSpanEntry timeSpanEntry);

	protected internal static ParentModel ResolveParentModel(ParentModel parentModel, TimeSpanEntry timeSpanEntry, int count2)
	{
		if (parentModel is JArray jArray)
		{
			if (jArray.Count <= count2)
			{
				if (timeSpanEntry != null && timeSpanEntry.GetFlag())
				{
					throw new BoosterXException3("Index {0} outside the bounds of JArray.".FormatText(CultureInfo.InvariantCulture, count2));
				}
				return null;
			}
			return jArray[count2];
		}
		if (parentModel is NameModel24 nameModel)
		{
			if (nameModel.Count <= count2)
			{
				if (timeSpanEntry != null && timeSpanEntry.GetFlag())
				{
					throw new BoosterXException3("Index {0} outside the bounds of JConstructor.".FormatText(CultureInfo.InvariantCulture, count2));
				}
				return null;
			}
			return nameModel[count2];
		}
		if (timeSpanEntry != null && timeSpanEntry.GetFlag())
		{
			throw new BoosterXException3("Index {0} not valid on {1}.".FormatTextString(CultureInfo.InvariantCulture, count2, parentModel.GetType().Name));
		}
		return null;
	}

	protected internal static ParentModel ResolveParentModel2(ParentModel parentModel, ParentModel parentModel2, ParentModel parentModel3)
	{
		if (parentModel2 != null && parentModel2.HasValues)
		{
			parentModel3 = parentModel2.First;
		}
		else
		{
			while (parentModel3 != null && parentModel3 != parentModel && parentModel3 == parentModel3.Parent.Last)
			{
				parentModel3 = parentModel3.Parent;
			}
			if (parentModel3 == null || parentModel3 == parentModel)
			{
				return null;
			}
			parentModel3 = parentModel3.Next;
		}
		return parentModel3;
	}
}
