using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class JToken
{
	internal enum Kind
	{

	}

	private static class SubEntry
	{
		public static readonly BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<Type, Type>, Func<object, object>> ConcurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<Type, Type>, Func<object, object>>(Compute);
	}

	private static readonly Dictionary<Type, EmptyMode> _cache = new Dictionary<Type, EmptyMode>
	{
		{
			typeof(char),
			EmptyMode.Char
		},
		{
			typeof(char?),
			EmptyMode.CharNullable
		},
		{
			typeof(bool),
			EmptyMode.Boolean
		},
		{
			typeof(bool?),
			EmptyMode.BooleanNullable
		},
		{
			typeof(sbyte),
			EmptyMode.SByte
		},
		{
			typeof(sbyte?),
			EmptyMode.SByteNullable
		},
		{
			typeof(short),
			EmptyMode.Int16
		},
		{
			typeof(short?),
			EmptyMode.Int16Nullable
		},
		{
			typeof(ushort),
			EmptyMode.UInt16
		},
		{
			typeof(ushort?),
			EmptyMode.UInt16Nullable
		},
		{
			typeof(int),
			EmptyMode.Int32
		},
		{
			typeof(int?),
			EmptyMode.Int32Nullable
		},
		{
			typeof(byte),
			EmptyMode.Byte
		},
		{
			typeof(byte?),
			EmptyMode.ByteNullable
		},
		{
			typeof(uint),
			EmptyMode.UInt32
		},
		{
			typeof(uint?),
			EmptyMode.UInt32Nullable
		},
		{
			typeof(long),
			EmptyMode.Int64
		},
		{
			typeof(long?),
			EmptyMode.Int64Nullable
		},
		{
			typeof(ulong),
			EmptyMode.UInt64
		},
		{
			typeof(ulong?),
			EmptyMode.UInt64Nullable
		},
		{
			typeof(float),
			EmptyMode.Single
		},
		{
			typeof(float?),
			EmptyMode.SingleNullable
		},
		{
			typeof(double),
			EmptyMode.Double
		},
		{
			typeof(double?),
			EmptyMode.DoubleNullable
		},
		{
			typeof(DateTime),
			EmptyMode.DateTime
		},
		{
			typeof(DateTime?),
			EmptyMode.DateTimeNullable
		},
		{
			typeof(DateTimeOffset),
			EmptyMode.DateTimeOffset
		},
		{
			typeof(DateTimeOffset?),
			EmptyMode.DateTimeOffsetNullable
		},
		{
			typeof(decimal),
			EmptyMode.Decimal
		},
		{
			typeof(decimal?),
			EmptyMode.DecimalNullable
		},
		{
			typeof(Guid),
			EmptyMode.Guid
		},
		{
			typeof(Guid?),
			EmptyMode.GuidNullable
		},
		{
			typeof(TimeSpan),
			EmptyMode.TimeSpan
		},
		{
			typeof(TimeSpan?),
			EmptyMode.TimeSpanNullable
		},
		{
			typeof(BigInteger),
			EmptyMode.BigInteger
		},
		{
			typeof(BigInteger?),
			EmptyMode.BigIntegerNullable
		},
		{
			typeof(Uri),
			EmptyMode.Uri
		},
		{
			typeof(string),
			EmptyMode.String
		},
		{
			typeof(byte[]),
			EmptyMode.Bytes
		},
		{
			typeof(DBNull),
			EmptyMode.DBNull
		}
	};

	private static readonly TypeModel2[] _typeModel2Array = new TypeModel2[19]
	{
		new TypeModel2(typeof(object), EmptyMode.Empty),
		new TypeModel2(typeof(object), EmptyMode.Object),
		new TypeModel2(typeof(object), EmptyMode.DBNull),
		new TypeModel2(typeof(bool), EmptyMode.Boolean),
		new TypeModel2(typeof(char), EmptyMode.Char),
		new TypeModel2(typeof(sbyte), EmptyMode.SByte),
		new TypeModel2(typeof(byte), EmptyMode.Byte),
		new TypeModel2(typeof(short), EmptyMode.Int16),
		new TypeModel2(typeof(ushort), EmptyMode.UInt16),
		new TypeModel2(typeof(int), EmptyMode.Int32),
		new TypeModel2(typeof(uint), EmptyMode.UInt32),
		new TypeModel2(typeof(long), EmptyMode.Int64),
		new TypeModel2(typeof(ulong), EmptyMode.UInt64),
		new TypeModel2(typeof(float), EmptyMode.Single),
		new TypeModel2(typeof(double), EmptyMode.Double),
		new TypeModel2(typeof(decimal), EmptyMode.Decimal),
		new TypeModel2(typeof(DateTime), EmptyMode.DateTime),
		new TypeModel2(typeof(object), EmptyMode.Empty),
		new TypeModel2(typeof(string), EmptyMode.String)
	};

	public static EmptyMode ResolveEmptyMode(Type type)
	{
		bool flag;
		return TryResolve(type, out flag);
	}

	[SuppressMessage("AotAnalysis", "IL3050", Name5 = "Nullable<T> instantiated over primitive types are kept by TypeCodeMap")]
	public static EmptyMode TryResolve(Type type, out bool flag)
	{
		if (_cache.TryGetValue(type, out var value))
		{
			flag = false;
			return value;
		}
		if (type.IsValidType5())
		{
			flag = true;
			return ResolveEmptyMode(Enum.GetUnderlyingType(type));
		}
		if (ReflectionUtils.IsValidType3(type))
		{
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType.IsValidType5())
			{
				Type type2 = typeof(Nullable<>).MakeGenericType(Enum.GetUnderlyingType(underlyingType));
				flag = true;
				return ResolveEmptyMode(type2);
			}
		}
		flag = false;
		return EmptyMode.Object;
	}

	public static TypeModel2 ResolveTypeModel2(IConvertible convertible)
	{
		return _typeModel2Array[(int)convertible.GetTypeCode()];
	}

	public static bool IsValidType(Type type)
	{
		return typeof(IConvertible).IsAssignableFrom(type);
	}

	public static TimeSpan ResolveTimeSpan(string value)
	{
		return TimeSpan.Parse(value, CultureInfo.InvariantCulture);
	}

	private static Func<object, object> Compute(BoosterX.Core.CoreRecord<Type, Type> coreRecord)
	{
		Type value3 = coreRecord._value;
		Type t = coreRecord.T12;
		MethodInfo methodInfo = t.GetMethod("op_Implicit", new Type[1] { value3 }) ?? t.GetMethod("op_Explicit", new Type[1] { value3 });
		if (methodInfo == null)
		{
			return null;
		}
		BoosterX.Core.MethodInvoker<object, object> methodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(methodInfo);
		return (object value2) => methodInvoker(null, value2);
	}

	internal static BigInteger ResolveBigInteger(object value)
	{
		if (value is BigInteger)
		{
			return (BigInteger)value;
		}
		if (value is string value2)
		{
			return BigInteger.Parse(value2, CultureInfo.InvariantCulture);
		}
		if (value is float value3)
		{
			return new BigInteger(value3);
		}
		if (value is double value4)
		{
			return new BigInteger(value4);
		}
		if (value is decimal value5)
		{
			return new BigInteger(value5);
		}
		if (value is int value6)
		{
			return new BigInteger(value6);
		}
		if (value is long value7)
		{
			return new BigInteger(value7);
		}
		if (value is uint value8)
		{
			return new BigInteger(value8);
		}
		if (value is ulong value9)
		{
			return new BigInteger(value9);
		}
		if (!(value is byte[] value10))
		{
			throw new InvalidCastException("Cannot convert {0} to BigInteger.".FormatText(CultureInfo.InvariantCulture, value.GetType()));
		}
		return new BigInteger(value10);
	}

	public static object ComputeBigInteger(BigInteger bigInteger, Type type)
	{
		if (type == typeof(decimal))
		{
			return (decimal)bigInteger;
		}
		if (type == typeof(double))
		{
			return (double)bigInteger;
		}
		if (type == typeof(float))
		{
			return (float)bigInteger;
		}
		if (type == typeof(ulong))
		{
			return (ulong)bigInteger;
		}
		if (type == typeof(bool))
		{
			return bigInteger != 0L;
		}
		try
		{
			return Convert.ChangeType((long)bigInteger, type, CultureInfo.InvariantCulture);
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Can not convert from BigInteger to {0}.".FormatText(CultureInfo.InvariantCulture, type), innerException);
		}
	}

	public static object Compute2(object value, CultureInfo formatProvider, Type type)
	{
		object obj;
		return TryResolve2(value, formatProvider, type, out obj) switch
		{
			(Kind)1 => throw new Exception("Can not convert null {0} into non-nullable {1}.".FormatTextString(CultureInfo.InvariantCulture, value.GetType(), type)), 
			(Kind)2 => throw new ArgumentException("Target type {0} is not a value type or a non-abstract class.".FormatText(CultureInfo.InvariantCulture, type), "type"), 
			(Kind)3 => throw new InvalidOperationException("Can not convert from {0} to {1}.".FormatTextString(CultureInfo.InvariantCulture, value.GetType(), type)), 
			(Kind)0 => obj, 
			_ => throw new InvalidOperationException("Unexpected conversion result."), 
		};
	}

	private static bool TryGetValue(object value, CultureInfo formatProvider, Type type, out object obj3)
	{
		try
		{
			if (TryResolve2(value, formatProvider, type, out obj3) == (Kind)0)
			{
				return true;
			}
			obj3 = null;
			return false;
		}
		catch
		{
			obj3 = null;
			return false;
		}
	}

	private static Kind TryResolve2(object value, CultureInfo formatProvider, Type type, out object obj3)
	{
		if (value == null)
		{
			throw new ArgumentNullException("initialValue");
		}
		if (ReflectionUtils.IsValidType3(type))
		{
			type = Nullable.GetUnderlyingType(type);
		}
		Type type2 = value.GetType();
		if (type == type2)
		{
			obj3 = value;
			return (Kind)0;
		}
		if (IsValidType(value.GetType()) && IsValidType(type))
		{
			if (type.IsValidType5())
			{
				if (value is string)
				{
					obj3 = Enum.Parse(type, value.ToString(), ignoreCase: true);
					return (Kind)0;
				}
				if (Validate(value))
				{
					obj3 = Enum.ToObject(type, value);
					return (Kind)0;
				}
			}
			obj3 = Convert.ChangeType(value, type, formatProvider);
			return (Kind)0;
		}
		if (value is DateTime dateTime && type == typeof(DateTimeOffset))
		{
			obj3 = new DateTimeOffset(dateTime);
			return (Kind)0;
		}
		if (value is byte[] b && type == typeof(Guid))
		{
			obj3 = new Guid(b);
			return (Kind)0;
		}
		if (value is Guid guid && type == typeof(byte[]))
		{
			obj3 = guid.ToByteArray();
			return (Kind)0;
		}
		if (value is string text)
		{
			if (type == typeof(Guid))
			{
				obj3 = new Guid(text);
				return (Kind)0;
			}
			if (type == typeof(Uri))
			{
				obj3 = new Uri(text, UriKind.RelativeOrAbsolute);
				return (Kind)0;
			}
			if (type == typeof(TimeSpan))
			{
				obj3 = ResolveTimeSpan(text);
				return (Kind)0;
			}
			if (type == typeof(byte[]))
			{
				obj3 = Convert.FromBase64String(text);
				return (Kind)0;
			}
			if (type == typeof(Version))
			{
				if (TryGetValueString(text, out var version))
				{
					obj3 = version;
					return (Kind)0;
				}
				obj3 = null;
				return (Kind)3;
			}
			if (typeof(Type).IsAssignableFrom(type))
			{
				obj3 = Type.GetType(text, throwOnError: true);
				return (Kind)0;
			}
		}
		if (type == typeof(BigInteger))
		{
			obj3 = ResolveBigInteger(value);
			return (Kind)0;
		}
		if (value is BigInteger bigInteger)
		{
			obj3 = ComputeBigInteger(bigInteger, type);
			return (Kind)0;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(type2);
		if (converter != null && converter.CanConvertTo(type))
		{
			obj3 = converter.ConvertTo(null, formatProvider, value, type);
			return (Kind)0;
		}
		TypeConverter converter2 = TypeDescriptor.GetConverter(type);
		if (converter2 != null && converter2.CanConvertFrom(type2))
		{
			obj3 = converter2.ConvertFrom(null, formatProvider, value);
			return (Kind)0;
		}
		if (value == DBNull.Value)
		{
			if (ReflectionUtils.IsValidType2(type))
			{
				obj3 = Compute4(null, type2, type);
				return (Kind)0;
			}
			obj3 = null;
			return (Kind)1;
		}
		if (!type.IsValidType2() && !type.IsValidType4() && !type.IsValidType8())
		{
			obj3 = null;
			return (Kind)3;
		}
		obj3 = null;
		return (Kind)2;
	}

	public static object Compute3(object value, CultureInfo formatProvider, Type type)
	{
		if (type == typeof(object))
		{
			return value;
		}
		if (value == null && ReflectionUtils.IsValidType2(type))
		{
			return null;
		}
		if (TryGetValue(value, formatProvider, type, out var obj))
		{
			return obj;
		}
		return Compute4(value, ReflectionUtils.ResolveType(value), type);
	}

	private static object Compute4(object value, Type type, Type type2)
	{
		if (value != null)
		{
			Type type3 = value.GetType();
			if (type2.IsAssignableFrom(type3))
			{
				return value;
			}
			Func<object, object> func = SubEntry.ConcurrentDictionaryEntry.Compute(new BoosterX.Core.CoreRecord<Type, Type>(type3, type2));
			if (func != null)
			{
				return func(value);
			}
		}
		else if (ReflectionUtils.IsValidType2(type2))
		{
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		object obj;
		if ((object)type != null)
		{
			obj = type.ToString();
			if (obj != null)
			{
				goto IL_005b;
			}
		}
		obj = "{null}";
		goto IL_005b;
		IL_005b:
		throw new ArgumentException("Could not cast or convert from {0} to {1}.".FormatTextString(invariantCulture, obj, type2));
	}

	public static bool TryGetValueString(string value, out Version version)
	{
		return Version.TryParse(value, out version);
	}

	public static bool Validate(object value)
	{
		switch (ResolveEmptyMode(value.GetType()))
		{
		default:
			return false;
		case EmptyMode.SByte:
		case EmptyMode.Int16:
		case EmptyMode.UInt16:
		case EmptyMode.Int32:
		case EmptyMode.Byte:
		case EmptyMode.UInt32:
		case EmptyMode.Int64:
		case EmptyMode.UInt64:
			return true;
		}
	}

	public static JTokenResult TryResolveChar(char[] chars, int count, int count2, out int count3)
	{
		count3 = 0;
		if (count2 == 0)
		{
			return (JTokenResult)3;
		}
		bool flag;
		if (flag = chars[count] == '-')
		{
			if (count2 == 1)
			{
				return (JTokenResult)3;
			}
			count++;
			count2--;
		}
		int num = count + count2;
		if (count2 <= 10 && (count2 != 10 || chars[count] - 48 <= 2))
		{
			int num2 = count;
			while (true)
			{
				if (num2 < num)
				{
					int num3 = chars[num2] - 48;
					if (num3 < 0 || num3 > 9)
					{
						break;
					}
					int num4 = 10 * count3 - num3;
					if (num4 <= count3)
					{
						count3 = num4;
						num2++;
						continue;
					}
					num2++;
					while (true)
					{
						if (num2 < num)
						{
							num3 = chars[num2] - 48;
							if (num3 < 0 || num3 > 9)
							{
								break;
							}
							num2++;
							continue;
						}
						return (JTokenResult)2;
					}
					return (JTokenResult)3;
				}
				if (!flag)
				{
					if (count3 == int.MinValue)
					{
						return (JTokenResult)2;
					}
					count3 = -count3;
				}
				return (JTokenResult)1;
			}
			return (JTokenResult)3;
		}
		int num5 = count;
		while (true)
		{
			if (num5 < num)
			{
				int num6 = chars[num5] - 48;
				if (num6 < 0 || num6 > 9)
				{
					break;
				}
				num5++;
				continue;
			}
			return (JTokenResult)2;
		}
		return (JTokenResult)3;
	}

	public static JTokenResult TryResolve3(char[] chars, int count, int count2, out long count3)
	{
		count3 = 0L;
		if (count2 == 0)
		{
			return (JTokenResult)3;
		}
		bool flag;
		if (flag = chars[count] == '-')
		{
			if (count2 == 1)
			{
				return (JTokenResult)3;
			}
			count++;
			count2--;
		}
		int num = count + count2;
		if (count2 > 19)
		{
			int num2 = count;
			while (true)
			{
				if (num2 < num)
				{
					int num3 = chars[num2] - 48;
					if (num3 < 0 || num3 > 9)
					{
						break;
					}
					num2++;
					continue;
				}
				return (JTokenResult)2;
			}
			return (JTokenResult)3;
		}
		int num4 = count;
		while (true)
		{
			if (num4 < num)
			{
				int num5 = chars[num4] - 48;
				if (num5 < 0 || num5 > 9)
				{
					break;
				}
				long num6 = 10L * count3 - num5;
				if (num6 <= count3)
				{
					count3 = num6;
					num4++;
					continue;
				}
				num4++;
				while (true)
				{
					if (num4 < num)
					{
						num5 = chars[num4] - 48;
						if (num5 < 0 || num5 > 9)
						{
							break;
						}
						num4++;
						continue;
					}
					return (JTokenResult)2;
				}
				return (JTokenResult)3;
			}
			if (!flag)
			{
				if (count3 == long.MinValue)
				{
					return (JTokenResult)2;
				}
				count3 = -count3;
			}
			return (JTokenResult)1;
		}
		return (JTokenResult)3;
	}

	public static JTokenResult TryResolve4(char[] chars, int count, int count2, out decimal amount3)
	{
		amount3 = default(decimal);
		if (count2 == 0)
		{
			return (JTokenResult)3;
		}
		bool flag;
		if (flag = chars[count] == '-')
		{
			if (count2 == 1)
			{
				return (JTokenResult)3;
			}
			count++;
			count2--;
		}
		int i = count;
		int num = count + count2;
		int num2 = num;
		int num3 = num;
		int num4 = 0;
		ulong num5 = 0uL;
		ulong num6 = 0uL;
		int num7 = 0;
		int num8 = 0;
		char? c = null;
		bool? flag2 = null;
		while (true)
		{
			char c2;
			if (i < num)
			{
				c2 = chars[i];
				if (c2 != '.')
				{
					if (c2 != 'E' && c2 != 'e')
					{
						if (c2 >= '0' && c2 <= '9')
						{
							if (i == count && c2 == '0')
							{
								i++;
								if (i != num)
								{
									c2 = chars[i];
									if (c2 != '.')
									{
										if (c2 != 'e' && c2 != 'E')
										{
											return (JTokenResult)3;
										}
										goto IL_0198;
									}
									goto IL_021d;
								}
							}
							if (num7 < 29)
							{
								if (num7 == 28)
								{
									bool? flag3 = flag2;
									bool valueOrDefault;
									if (!flag3.HasValue)
									{
										flag2 = num5 > 7922816251426433759L || (num5 == 7922816251426433759L && (num6 > 354395033L || (num6 == 354395033L && c2 > '5')));
										bool? flag4 = flag2;
										valueOrDefault = flag4.GetValueOrDefault();
									}
									else
									{
										valueOrDefault = flag3.GetValueOrDefault();
									}
									if (valueOrDefault)
									{
										goto IL_017c;
									}
								}
								if (num7 < 19)
								{
									num5 = num5 * 10L + (ulong)(c2 - 48);
								}
								else
								{
									num6 = num6 * 10L + (ulong)(c2 - 48);
								}
								num7++;
								goto IL_0242;
							}
							goto IL_017c;
						}
						return (JTokenResult)3;
					}
					goto IL_0198;
				}
				goto IL_021d;
			}
			num4 += num8;
			num4 -= num3 - num2;
			if (num7 <= 19)
			{
				amount3 = num5;
			}
			else
			{
				amount3 = (decimal)num5 / new decimal(1, 0, 0, isNegative: false, (byte)(num7 - 19)) + (decimal)num6;
			}
			if (num4 > 0)
			{
				num7 += num4;
				if (num7 > 29)
				{
					return (JTokenResult)2;
				}
				if (num7 == 29)
				{
					if (num4 > 1)
					{
						amount3 /= new decimal(1, 0, 0, isNegative: false, (byte)(num4 - 1));
						if (amount3 > 7922816251426433759354395033m)
						{
							return (JTokenResult)2;
						}
					}
					else if (amount3 == 7922816251426433759354395033m && c > '5')
					{
						return (JTokenResult)2;
					}
					amount3 *= 10m;
				}
				else
				{
					amount3 /= new decimal(1, 0, 0, isNegative: false, (byte)num4);
				}
			}
			else
			{
				if (c >= '5' && num4 >= -28)
				{
					++amount3;
				}
				if (num4 < 0)
				{
					if (num7 + num4 + 28 <= 0)
					{
						amount3 = (flag ? 0m : 0m);
						return (JTokenResult)1;
					}
					if (num4 >= -28)
					{
						amount3 *= new decimal(1, 0, 0, isNegative: false, (byte)(-num4));
					}
					else
					{
						amount3 /= 10000000000000000000000000000m;
						amount3 *= new decimal(1, 0, 0, isNegative: false, (byte)(-num4 - 28));
					}
				}
			}
			if (flag)
			{
				amount3 = -amount3;
			}
			return (JTokenResult)1;
			IL_0198:
			if (i != count)
			{
				if (i != num2)
				{
					i++;
					if (i != num)
					{
						if (num2 < num)
						{
							num3 = i - 1;
						}
						c2 = chars[i];
						bool flag5 = false;
						switch (c2)
						{
						case '-':
							flag5 = true;
							i++;
							break;
						case '+':
							i++;
							break;
						}
						for (; i < num; i++)
						{
							c2 = chars[i];
							if (c2 >= '0' && c2 <= '9')
							{
								int num9 = 10 * num4 + (c2 - 48);
								if (num4 < num9)
								{
									num4 = num9;
								}
								continue;
							}
							return (JTokenResult)3;
						}
						if (flag5)
						{
							num4 = -num4;
						}
						goto IL_0242;
					}
					return (JTokenResult)3;
				}
				return (JTokenResult)3;
			}
			return (JTokenResult)3;
			IL_021d:
			if (i != count)
			{
				if (i + 1 != num)
				{
					if (num2 != num)
					{
						break;
					}
					num2 = i + 1;
					goto IL_0242;
				}
				return (JTokenResult)3;
			}
			return (JTokenResult)3;
			IL_0242:
			i++;
			continue;
			IL_017c:
			if (!c.HasValue)
			{
				c = c2;
			}
			num8++;
			goto IL_0242;
		}
		return (JTokenResult)3;
	}

	public static bool TryGetValue2(string value, out Guid id)
	{
		return Guid.TryParseExact(value, "D", out id);
	}

	public static bool TryGetValueChar(char[] chars, int count, int count2, out int count3)
	{
		count3 = 0;
		int num = count;
		while (true)
		{
			if (num < count2)
			{
				char c = chars[num];
				int num2;
				if (c <= '9' && c >= '0')
				{
					num2 = c - 48;
				}
				else if (c <= 'F' && c >= 'A')
				{
					num2 = c - 55;
				}
				else
				{
					if (c > 'f' || c < 'a')
					{
						break;
					}
					num2 = c - 87;
				}
				count3 += num2 << (count2 - 1 - num) * 4;
				num++;
				continue;
			}
			return true;
		}
		count3 = 0;
		return false;
	}
}
