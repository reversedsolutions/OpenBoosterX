using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class JTokenExtensions
{
	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel<T>(this IEnumerable<T> items) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((T item32) => item32.GetParentModel3()).ResolveItemModel7();
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel2<T>(this IEnumerable<T> items) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((T item3) => item3.GetParentModel4()).ResolveItemModel7();
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel3<T>(this IEnumerable<T> items) where T : HasValuesModel2
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((T item6) => item6.GetParentModel6()).ResolveItemModel7();
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel4<T>(this IEnumerable<T> items) where T : HasValuesModel2
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((T item38) => item38.GetParentModel7()).ResolveItemModel7();
	}

	public static BoosterX.Core.ItemModel<NameModel4> ResolveItemModelJObject(this IEnumerable<JObject> items)
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((JObject jObject35) => jObject35.GetNameModel4()).CreateItemModel();
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModelParentModel(this IEnumerable<ParentModel> items, object target)
	{
		return items.Compute2<ParentModel, ParentModel>(target).ResolveItemModel7();
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel5(this IEnumerable<ParentModel> items)
	{
		return items.ResolveItemModelParentModel(null);
	}

	public static IEnumerable<U> Compute<U>(this IEnumerable<ParentModel> items, object target)
	{
		return items.Compute2<ParentModel, U>(target);
	}

	public static IEnumerable<U> ComputeParentModel<U>(this IEnumerable<ParentModel> items)
	{
		return items.Compute2<ParentModel, U>(null);
	}

	public static U Value<U>(this IEnumerable<ParentModel> items)
	{
		return items.Value2<ParentModel, U>();
	}

	public static U Value2<T, U>(this IEnumerable<T> items) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "value");
		return ((items as ParentModel) ?? throw new ArgumentException("Source value must be a JToken.")).Value3<ParentModel, U>();
	}

	internal static IEnumerable<U> Compute2<T, U>(this IEnumerable<T> items, object target) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		if (target == null)
		{
			foreach (T item2 in items)
			{
				if (!(item2 is HasValuesModel item))
				{
					foreach (ParentModel item3 in item2.CreateItemRecord())
					{
						yield return item3.Value3<ParentModel, U>();
					}
				}
				else
				{
					yield return item.Value3<HasValuesModel, U>();
				}
			}
			yield break;
		}
		foreach (T item4 in items)
		{
			ParentModel parentModel = item4[target];
			if (parentModel != null)
			{
				yield return parentModel.Value3<ParentModel, U>();
			}
		}
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel6<T>(this IEnumerable<T> items) where T : ParentModel
	{
		return items.Compute3<T, ParentModel>().ResolveItemModel7();
	}

	public static IEnumerable<U> Compute3<T, U>(this IEnumerable<T> items) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		return items.SelectMany((T item9) => item9.CreateItemRecord()).Compute4<ParentModel, U>();
	}

	internal static IEnumerable<U> Compute4<T, U>(this IEnumerable<T> items) where T : ParentModel
	{
		ValidationUtils.ArgumentNotNull(items, "source");
		foreach (T item in items)
		{
			yield return item.Value3<ParentModel, U>();
		}
	}

	internal static U Value3<T, U>(this T item) where T : ParentModel
	{
		if (item == null)
		{
			return default(U);
		}
		if (item is U)
		{
			U result = (U)(object)((item is U) ? item : null);
			if (typeof(U) != typeof(IComparable) && typeof(U) != typeof(IFormattable))
			{
				return result;
			}
		}
		if (!(item is HasValuesModel hasValuesModel))
		{
			throw new InvalidCastException("Cannot cast {0} to {1}.".FormatTextString(CultureInfo.InvariantCulture, item.GetType(), typeof(T)));
		}
		object value = hasValuesModel.Value;
		if (value is U)
		{
			return (U)value;
		}
		Type type = typeof(U);
		if (ReflectionUtils.IsValidType3(type))
		{
			if (hasValuesModel.Value == null)
			{
				return default(U);
			}
			type = Nullable.GetUnderlyingType(type);
		}
		return (U)Convert.ChangeType(hasValuesModel.Value, type, CultureInfo.InvariantCulture);
	}

	public static BoosterX.Core.ItemModel<ParentModel> ResolveItemModel7(this IEnumerable<ParentModel> items)
	{
		return items.CreateItemModel();
	}

	public static BoosterX.Core.ItemModel<T> CreateItemModel<T>(this IEnumerable<T> items) where T : ParentModel
	{
		if (items == null)
		{
			return null;
		}
		if (items is BoosterX.Core.ItemModel<T> result)
		{
			return result;
		}
		return new BoosterX.Core.ItemRecord<T>(items);
	}
}
