using System;
using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StartModel : ParentModelHandler7
{
	private int? _nullable;

	public int? Start { get; set; }

	public int? Step { get; set; }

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
		int? step = Step;
		if ((step.GetValueOrDefault() == 0) & step.HasValue)
		{
			throw new BoosterXException3("Step cannot be zero.");
		}
		foreach (ParentModel item in items)
		{
			if (item is JArray jArray)
			{
				int valueOrDefault = Step.GetValueOrDefault(1);
				int num = Start ?? ((valueOrDefault <= 0) ? (jArray.Count - 1) : 0);
				int num2 = GetNullable() ?? ((valueOrDefault > 0) ? jArray.Count : (-1));
				if (Start < 0)
				{
					num = jArray.Count + num;
				}
				if (GetNullable() < 0)
				{
					num2 = jArray.Count + num2;
				}
				num = Math.Max(num, (valueOrDefault <= 0) ? int.MinValue : 0);
				num = Math.Min(num, (valueOrDefault > 0) ? jArray.Count : (jArray.Count - 1));
				num2 = Math.Max(num2, -1);
				num2 = Math.Min(num2, jArray.Count);
				bool flag = valueOrDefault > 0;
				if (Validate(num, num2, flag))
				{
					for (int i = num; Validate(i, num2, flag); i += valueOrDefault)
					{
						yield return jArray[i];
					}
				}
				else if (timeSpanEntry?.GetFlag() ?? false)
				{
					throw new BoosterXException3("Array slice of {0} to {1} returned no results.".FormatTextString(CultureInfo.InvariantCulture, Start.HasValue ? Start.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*", GetNullable().HasValue ? GetNullable().GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*"));
				}
			}
			else if (timeSpanEntry?.GetFlag() ?? false)
			{
				throw new BoosterXException3("Array slice is not valid on {0}.".FormatText(CultureInfo.InvariantCulture, item.GetType().Name));
			}
		}
	}

	private bool Validate(int value, int count, bool flag2)
	{
		if (flag2)
		{
			return value < count;
		}
		return value > count;
	}
}
