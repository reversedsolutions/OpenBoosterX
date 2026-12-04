using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class CollectionHelper
{
	private static class SubEntry<T>
	{
		public static readonly T[] Items = new T[0];
	}

	public static bool IsValidCollection<T>(ICollection<T> items)
	{
		if (items != null)
		{
			return items.Count == 0;
		}
		return true;
	}

	public static void AddEntry<T>(this IList<T> items, IEnumerable<T> items2)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items2 == null)
		{
			return;
		}
		foreach (T item in items2)
		{
			items.Add(item);
		}
	}

	public static bool IsValidType(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		if (typeof(IDictionary).IsAssignableFrom(type))
		{
			return true;
		}
		if (ReflectionUtils.IsValidType5(type, typeof(IDictionary<, >)))
		{
			return true;
		}
		if (ReflectionUtils.IsValidType5(type, typeof(IReadOnlyDictionary<, >)))
		{
			return true;
		}
		return false;
	}

	public static ConstructorInfo ResolveConstructorInfo(Type type, Type type2)
	{
		Type type3 = typeof(IList<>).MakeGenericType(type2);
		return ResolveConstructorInfoType(type, type2, type3);
	}

	public static ConstructorInfo ResolveConstructorInfoType(Type type, Type type2, Type type3)
	{
		Type type4 = typeof(IEnumerable<>).MakeGenericType(type2);
		ConstructorInfo constructorInfo = null;
		ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		foreach (ConstructorInfo constructorInfo2 in constructors)
		{
			IList<ParameterInfo> parameters = constructorInfo2.GetParameters();
			if (parameters.Count == 1)
			{
				Type parameterType = parameters[0].ParameterType;
				if (type4 == parameterType)
				{
					constructorInfo = constructorInfo2;
					break;
				}
				if (constructorInfo == null && parameterType.IsAssignableFrom(type3))
				{
					constructorInfo = constructorInfo2;
				}
			}
		}
		return constructorInfo;
	}

	public static bool Validate<T>(this IList<T> items, T item2)
	{
		return items.Validate2(item2, EqualityComparer<T>.Default);
	}

	public static bool Validate2<T>(this IList<T> items, T item2, IEqualityComparer<T> equalityComparer)
	{
		if (items.Matches(item2, equalityComparer))
		{
			return false;
		}
		items.Add(item2);
		return true;
	}

	public static bool Matches<TSource>(this IEnumerable<TSource> items, TSource item2, IEqualityComparer<TSource> equalityComparer)
	{
		if (equalityComparer == null)
		{
			equalityComparer = EqualityComparer<TSource>.Default;
		}
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		foreach (TSource item3 in items)
		{
			if (equalityComparer.Equals(item3, item2))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Validate3<T>(this IList<T> items, IEnumerable<T> items2, IEqualityComparer<T> equalityComparer)
	{
		bool result = true;
		foreach (T item in items2)
		{
			if (!items.Validate2(item, equalityComparer))
			{
				result = false;
			}
		}
		return result;
	}

	public static int CalculateValue<T>(this IEnumerable<T> items, Func<T, bool> selector)
	{
		int num = 0;
		foreach (T item in items)
		{
			if (!selector(item))
			{
				num++;
				continue;
			}
			return num;
		}
		return -1;
	}

	public static bool Matches2<T>(this List<T> items, T item2, IEqualityComparer equalityComparer)
	{
		int num = 0;
		while (true)
		{
			if (num < items.Count)
			{
				if (equalityComparer.Equals(item2, items[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static int CalculateValue2<T>(this List<T> items, T item2)
	{
		int num = 0;
		while (true)
		{
			if (num < items.Count)
			{
				if ((object)item2 == (object)items[num])
				{
					break;
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	public static void RunAction<T>(this List<T> items)
	{
		int num = 0;
		int num2 = items.Count - 1;
		while (num < num2)
		{
			T value = items[num];
			items[num] = items[num2];
			items[num2] = value;
			num++;
			num2--;
		}
	}

	private static IList<int> ResolveInt32(IList list, int count)
	{
		IList<int> list2 = new List<int>();
		IList list3 = list;
		while (true)
		{
			list2.Add(list3.Count);
			if (list2.Count == count || list3.Count == 0 || !(list3[0] is IList list4))
			{
				break;
			}
			list3 = list4;
		}
		return list2;
	}

	private static void ApplyList(IList list, Array array, int[] int32Array)
	{
		int num = int32Array.Length;
		if (num == array.Rank)
		{
			array.SetValue(Compute(list, int32Array), int32Array);
			return;
		}
		int length = array.GetLength(num);
		if (((IList)Compute(list, int32Array)).Count != length)
		{
			throw new Exception("Cannot deserialize non-cubical array as multidimensional array.");
		}
		int[] array2 = new int[num + 1];
		for (int i = 0; i < num; i++)
		{
			array2[i] = int32Array[i];
		}
		for (int j = 0; j < array.GetLength(num); j++)
		{
			array2[num] = j;
			ApplyList(list, array, array2);
		}
	}

	private static object Compute(IList list, int[] int32Array)
	{
		IList list2 = list;
		int num = 0;
		int index;
		while (true)
		{
			if (num < int32Array.Length)
			{
				index = int32Array[num];
				if (num == int32Array.Length - 1)
				{
					break;
				}
				list2 = (IList)list2[index];
				num++;
				continue;
			}
			return list2;
		}
		return list2[index];
	}

	public static Array ResolveArray(IList list, Type type, int count2)
	{
		IList<int> list2 = ResolveInt32(list, count2);
		while (list2.Count < count2)
		{
			list2.Add(0);
		}
		Array array = Array.CreateInstance(type, list2.ToArray());
		ApplyList(list, array, GetValue<int>());
		return array;
	}

	public static T[] GetValue<T>()
	{
		return SubEntry<T>.Items;
	}
}
