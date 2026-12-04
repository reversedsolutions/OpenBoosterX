using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class EnumUtils
{
	private static readonly BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<Type, CoreController18>, UInt64Entry> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<Type, CoreController18>, UInt64Entry>(ResolveUInt64Entry);

	private static CustomCoreController18 _customCoreController18 = new CustomCoreController18();

	[SuppressMessage("TrimAnalysis", "IL2080", Name5 = "Enum fields are not trimmed")]
	private static UInt64Entry ResolveUInt64Entry(BoosterX.Core.CoreRecord<Type, CoreController18> coreRecord)
	{
		Type value = coreRecord._value;
		string[] names = Enum.GetNames(value);
		string[] array = new string[names.Length];
		ulong[] array2 = new ulong[names.Length];
		for (int i = 0; i < names.Length; i++)
		{
			string text = names[i];
			FieldInfo field = value.GetField(text, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			array2[i] = CalculateValue(field.GetValue(null));
			string text2 = field.GetCustomAttributes(typeof(EnumMemberAttribute), inherit: true).Cast<EnumMemberAttribute>().Select((EnumMemberAttribute enumMemberAttr3) => enumMemberAttr3.Value)
				.SingleOrDefault();
			bool flag = text2 != null;
			if (text2 == null)
			{
				text2 = text;
			}
			string text3 = text2;
			if (Array.IndexOf(array, text3, 0, i) == -1)
			{
				array[i] = ((coreRecord.T12 != null) ? coreRecord.T12.FormatText2(text3, flag) : text3);
				continue;
			}
			throw new InvalidOperationException("Enum name '{0}' already exists on enum '{1}'.".FormatTextString(CultureInfo.InvariantCulture, text3, value.Name));
		}
		return new UInt64Entry(value.IsDefined(typeof(FlagsAttribute), inherit: false), array2, names, array);
	}

	public static IList<T> Compute<T>(T item) where T : struct
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsDefined(typeof(FlagsAttribute), inherit: false))
		{
			throw new ArgumentException("Enum type {0} is not a set of flags.".FormatText(CultureInfo.InvariantCulture, typeFromHandle));
		}
		Type underlyingType = Enum.GetUnderlyingType(item.GetType());
		ulong num = CalculateValue(item);
		UInt64Entry uInt64Entry = CreateUInt64Entry(typeFromHandle);
		IList<T> list = new List<T>();
		for (int i = 0; i < uInt64Entry.UInt64Array.Length; i++)
		{
			ulong num2 = uInt64Entry.UInt64Array[i];
			if ((num & num2) == num2 && num2 != 0L)
			{
				list.Add((T)Convert.ChangeType(num2, underlyingType, CultureInfo.CurrentCulture));
			}
		}
		if (list.Count == 0 && uInt64Entry.UInt64Array.Any((ulong value6) => value6 == 0L))
		{
			list.Add(default(T));
		}
		return list;
	}

	public static bool TryGetValue(Type type, object target, bool flag2, out string text3)
	{
		return TryGetValueType(type, target, flag2 ? _customCoreController18 : null, out text3);
	}

	public static bool TryGetValueType(Type type, object target, CoreController18 coreController18, out string text3)
	{
		UInt64Entry uInt64Entry = _concurrentDictionaryEntry.Compute(new BoosterX.Core.CoreRecord<Type, CoreController18>(type, coreController18));
		ulong num = CalculateValue(target);
		if (!uInt64Entry.IsEnabled)
		{
			int num2 = Array.BinarySearch(uInt64Entry.UInt64Array, num);
			if (num2 >= 0)
			{
				text3 = uInt64Entry.Entries2[num2];
				return true;
			}
			text3 = null;
			return false;
		}
		text3 = FormatText(uInt64Entry, num);
		return text3 != null;
	}

	private static string FormatText(UInt64Entry uInt64Entry, ulong count)
	{
		string[] entries = uInt64Entry.Entries2;
		ulong[] uInt64Array = uInt64Entry.UInt64Array;
		int num = uInt64Array.Length - 1;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		ulong num2 = count;
		while (num >= 0 && (num != 0 || uInt64Array[num] != 0L))
		{
			if ((count & uInt64Array[num]) == uInt64Array[num])
			{
				count -= uInt64Array[num];
				if (!flag)
				{
					stringBuilder.Insert(0, ", ");
				}
				string value = entries[num];
				stringBuilder.Insert(0, value);
				flag = false;
			}
			num--;
		}
		if (count != 0L)
		{
			return null;
		}
		if (num2 == 0L)
		{
			if (uInt64Array.Length != 0 && uInt64Array[0] == 0L)
			{
				return entries[0];
			}
			return null;
		}
		return stringBuilder.ToString();
	}

	public static UInt64Entry CreateUInt64Entry(Type type)
	{
		return _concurrentDictionaryEntry.Compute(new BoosterX.Core.CoreRecord<Type, CoreController18>(type, null));
	}

	private static ulong CalculateValue(object value)
	{
		bool flag;
		return JToken.TryResolve(value.GetType(), out flag) switch
		{
			EmptyMode.Char => (char)value, 
			EmptyMode.Boolean => Convert.ToByte((bool)value), 
			EmptyMode.SByte => (ulong)(sbyte)value, 
			EmptyMode.Int16 => (ulong)(short)value, 
			EmptyMode.UInt16 => (ushort)value, 
			EmptyMode.Int32 => (ulong)(int)value, 
			EmptyMode.Byte => (byte)value, 
			EmptyMode.UInt32 => (uint)value, 
			EmptyMode.Int64 => (ulong)(long)value, 
			EmptyMode.UInt64 => (ulong)value, 
			_ => throw new InvalidOperationException("Unknown enum type."), 
		};
	}

	public static object IsDigitsOnly(Type type, CoreController18 coreController18, string text2, bool flag3)
	{
		ValidationUtils.ArgumentNotNull(type, "enumType");
		ValidationUtils.ArgumentNotNull(text2, "value");
		if (!type.IsValidType5())
		{
			throw new ArgumentException("Type provided must be an Enum.", "enumType");
		}
		UInt64Entry uInt64Entry = _concurrentDictionaryEntry.Compute(new BoosterX.Core.CoreRecord<Type, CoreController18>(type, coreController18));
		string[] entries = uInt64Entry.Entries;
		string[] entries2 = uInt64Entry.Entries2;
		ulong[] uInt64Array = uInt64Entry.UInt64Array;
		int? num = ResolveInt32String(entries2, text2, 0, text2.Length, StringComparison.Ordinal);
		if (num.HasValue)
		{
			return Enum.ToObject(type, uInt64Array[num.Value]);
		}
		int num2 = -1;
		for (int i = 0; i < text2.Length; i++)
		{
			if (!char.IsWhiteSpace(text2[i]))
			{
				num2 = i;
				break;
			}
		}
		if (num2 == -1)
		{
			throw new ArgumentException("Must specify valid information for parsing in the string.");
		}
		char c = text2[num2];
		if (char.IsDigit(c) || c == '-' || c == '+')
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			text2 = text2.Trim();
			object obj = null;
			try
			{
				obj = Convert.ChangeType(text2, underlyingType, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
			if (obj != null)
			{
				if (flag3)
				{
					throw new FormatException("Integer string '{0}' is not allowed.".FormatText(CultureInfo.InvariantCulture, text2));
				}
				return Enum.ToObject(type, obj);
			}
		}
		ulong num3 = 0uL;
		int j = num2;
		while (true)
		{
			if (j <= text2.Length)
			{
				int num4 = text2.IndexOf(',', j);
				if (num4 == -1)
				{
					num4 = text2.Length;
				}
				int num5 = num4;
				for (; j < num4 && char.IsWhiteSpace(text2[j]); j++)
				{
				}
				while (num5 > j && char.IsWhiteSpace(text2[num5 - 1]))
				{
					num5--;
				}
				int count = num5 - j;
				num = ResolveInt32(text2, entries, entries2, j, count, StringComparison.Ordinal);
				if (!num.HasValue)
				{
					num = ResolveInt32(text2, entries, entries2, j, count, StringComparison.OrdinalIgnoreCase);
				}
				if (!num.HasValue)
				{
					break;
				}
				num3 |= uInt64Array[num.Value];
				j = num4 + 1;
				continue;
			}
			return Enum.ToObject(type, num3);
		}
		num = ResolveInt32String(entries2, text2, 0, text2.Length, StringComparison.OrdinalIgnoreCase);
		if (!num.HasValue)
		{
			throw new ArgumentException("Requested value '{0}' was not found.".FormatText(CultureInfo.InvariantCulture, text2));
		}
		return Enum.ToObject(type, uInt64Array[num.Value]);
	}

	private static int? ResolveInt32(string value, string[] values, string[] values2, int count3, int count4, StringComparison stringComparison)
	{
		int? result = ResolveInt32String(values2, value, count3, count4, stringComparison);
		if (!result.HasValue)
		{
			result = ResolveInt32String(values, value, count3, count4, stringComparison);
		}
		return result;
	}

	private static int? ResolveInt32String(string[] values, string text, int count2, int count3, StringComparison stringComparison)
	{
		int num = 0;
		while (true)
		{
			if (num < values.Length)
			{
				if (values[num].Length == count3 && string.Compare(values[num], 0, text, count2, count3, stringComparison) == 0)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return num;
	}
}
