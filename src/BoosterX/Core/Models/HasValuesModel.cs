using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal class HasValuesModel : ParentModel, IEquatable<HasValuesModel>, IComparable<HasValuesModel>, IConvertible, IFormattable, IComparable
{
	private sealed class SubEntry : BoosterX.Core.BinaryOperationBinderHandler<HasValuesModel>
	{
		public override bool TryGetValue2(HasValuesModel hasValuesModel, ConvertBinder convertBinder, out object obj2)
		{
			if (!(convertBinder.Type == typeof(HasValuesModel)) && !(convertBinder.Type == typeof(ParentModel)))
			{
				object value = hasValuesModel.Value;
				if (value == null)
				{
					obj2 = null;
					return ReflectionUtils.IsValidType2(convertBinder.Type);
				}
				obj2 = JToken.Compute2(value, CultureInfo.InvariantCulture, convertBinder.Type);
				return true;
			}
			obj2 = hasValuesModel;
			return true;
		}

		public override bool TryGetValue3(HasValuesModel hasValuesModel, BinaryOperationBinder binaryOperationBinder, object obj2, out object obj3)
		{
			object obj4 = ((obj2 is HasValuesModel hasValuesModel2) ? hasValuesModel2.Value : obj2);
			switch (binaryOperationBinder.Operation)
			{
			case ExpressionType.Equal:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) == 0;
				return true;
			case ExpressionType.GreaterThan:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) > 0;
				return true;
			case ExpressionType.GreaterThanOrEqual:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) >= 0;
				return true;
			case ExpressionType.LessThan:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) < 0;
				return true;
			case ExpressionType.LessThanOrEqual:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) <= 0;
				return true;
			case ExpressionType.NotEqual:
				obj3 = CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, obj4) != 0;
				return true;
			case ExpressionType.Add:
			case ExpressionType.Divide:
			case ExpressionType.Multiply:
			case ExpressionType.Subtract:
			case ExpressionType.AddAssign:
			case ExpressionType.DivideAssign:
			case ExpressionType.MultiplyAssign:
			case ExpressionType.SubtractAssign:
				if (HasValuesModel.TryGetValue(binaryOperationBinder.Operation, hasValuesModel.Value, obj4, out obj3))
				{
					obj3 = new HasValuesModel(obj3);
					return true;
				}
				break;
			}
			obj3 = null;
			return false;
		}
	}

	private BoosterX.UI.ObjectMode _type;

	private object __value;

	public override bool HasValues => false;

	public override BoosterX.UI.ObjectMode Type => _type;

	public object Value
	{
		get
		{
			return __value;
		}
		set
		{
			Type obj = __value?.GetType();
			Type type = value?.GetType();
			if (obj != type)
			{
				_type = ResolveObjectMode(_type, value);
			}
			__value = value;
		}
	}

	internal HasValuesModel(object value, BoosterX.UI.ObjectMode objectMode)
	{
		__value = value;
		_type = objectMode;
	}

	internal HasValuesModel(HasValuesModel hasValuesModel, CoreItem3 coreItem3)
		: this(hasValuesModel.Value, hasValuesModel.Type)
	{
		if (coreItem3 == null || coreItem3.GetFlag())
		{
			ApplyParentModel4(this, hasValuesModel);
		}
	}

	public HasValuesModel(HasValuesModel hasValuesModel)
		: this(hasValuesModel.Value, hasValuesModel.Type)
	{
	}

	public HasValuesModel(long value)
		: this(Int64Helper.ComputeInt64(value), BoosterX.UI.ObjectMode.Integer)
	{
	}

	public HasValuesModel(decimal value)
		: this(Int64Helper.ComputeDecimal(value), BoosterX.UI.ObjectMode.Float)
	{
	}

	public HasValuesModel(char ch)
		: this(ch, BoosterX.UI.ObjectMode.String)
	{
	}

	[CLSCompliant(false)]
	public HasValuesModel(ulong value)
		: this(value, BoosterX.UI.ObjectMode.Integer)
	{
	}

	public HasValuesModel(double value)
		: this(Int64Helper.ComputeDouble(value), BoosterX.UI.ObjectMode.Float)
	{
	}

	public HasValuesModel(float value)
		: this(value, BoosterX.UI.ObjectMode.Float)
	{
	}

	public HasValuesModel(DateTime timestamp)
		: this(timestamp, BoosterX.UI.ObjectMode.Date)
	{
	}

	public HasValuesModel(DateTimeOffset timestamp)
		: this(timestamp, BoosterX.UI.ObjectMode.Date)
	{
	}

	public HasValuesModel(bool enabled)
		: this(Int64Helper.Compute(enabled), BoosterX.UI.ObjectMode.Boolean)
	{
	}

	public HasValuesModel(string value)
		: this(value, BoosterX.UI.ObjectMode.String)
	{
	}

	public HasValuesModel(Guid id)
		: this(id, BoosterX.UI.ObjectMode.Guid)
	{
	}

	public HasValuesModel(Uri uri)
		: this(uri, (uri != null) ? BoosterX.UI.ObjectMode.Uri : BoosterX.UI.ObjectMode.Null)
	{
	}

	public HasValuesModel(TimeSpan timeout)
		: this(timeout, BoosterX.UI.ObjectMode.TimeSpan)
	{
	}

	public HasValuesModel(object value)
		: this(value, ResolveObjectMode(null, value))
	{
	}

	public override Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		if (jsonConverter3Array != null && jsonConverter3Array.Length != 0 && __value != null)
		{
			JsonConverter3 jsonConverter = JsonSerializer.ResolveJsonConverter32(jsonConverter3Array, __value.GetType());
			if (jsonConverter != null && jsonConverter.CanExecute())
			{
				jsonConverter.WriteJson(topModel, __value, JsonSerializer.GetInstance2());
				return BooleanExtensions._task;
			}
		}
		switch (_type)
		{
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("Type", _type, "Unexpected token type.");
		case BoosterX.UI.ObjectMode.Comment:
			return topModel.UpdateAsync7(__value?.ToString(), cancellationToken);
		case BoosterX.UI.ObjectMode.Integer:
			if (__value is int value4)
			{
				return topModel.UpdateAsync6(value4, cancellationToken);
			}
			if (__value is long value5)
			{
				return topModel.UpdateAsync6(value5, cancellationToken);
			}
			if (__value is ulong value6)
			{
				return topModel.UpdateAsync6(value6, cancellationToken);
			}
			if (__value is BigInteger bigInteger)
			{
				return topModel.UpdateAsync6(bigInteger, cancellationToken);
			}
			return topModel.UpdateAsync6(Convert.ToInt64(__value, CultureInfo.InvariantCulture), cancellationToken);
		case BoosterX.UI.ObjectMode.Float:
			if (__value is decimal value)
			{
				return topModel.UpdateAsync6(value, cancellationToken);
			}
			if (__value is double value2)
			{
				return topModel.UpdateAsync6(value2, cancellationToken);
			}
			if (__value is float value3)
			{
				return topModel.UpdateAsync6(value3, cancellationToken);
			}
			return topModel.UpdateAsync6(Convert.ToDouble(__value, CultureInfo.InvariantCulture), cancellationToken);
		case BoosterX.UI.ObjectMode.String:
			return topModel.UpdateAsync6(__value?.ToString(), cancellationToken);
		case BoosterX.UI.ObjectMode.Boolean:
			return topModel.UpdateAsync6(Convert.ToBoolean(__value, CultureInfo.InvariantCulture), cancellationToken);
		case BoosterX.UI.ObjectMode.Null:
			return topModel.ApplyCancellationTokenAsync7(cancellationToken);
		case BoosterX.UI.ObjectMode.Undefined:
			return topModel.ApplyCancellationTokenAsync10(cancellationToken);
		case BoosterX.UI.ObjectMode.Date:
			if (__value is DateTimeOffset timestamp)
			{
				return topModel.UpdateAsync6(timestamp, cancellationToken);
			}
			return topModel.UpdateAsync6(Convert.ToDateTime(__value, CultureInfo.InvariantCulture), cancellationToken);
		case BoosterX.UI.ObjectMode.Raw:
			return topModel.UpdateAsync8(__value?.ToString(), cancellationToken);
		case BoosterX.UI.ObjectMode.Bytes:
			return topModel.UpdateAsync6((byte[])__value, cancellationToken);
		case BoosterX.UI.ObjectMode.Guid:
			return topModel.UpdateAsync6((__value != null) ? ((Guid?)__value) : null, cancellationToken);
		case BoosterX.UI.ObjectMode.Uri:
			return topModel.UpdateAsync6((Uri)__value, cancellationToken);
		case BoosterX.UI.ObjectMode.TimeSpan:
			return topModel.UpdateAsync6((__value != null) ? ((TimeSpan?)__value) : null, cancellationToken);
		}
	}

	internal override bool IsValidParentModel(ParentModel parentModel)
	{
		if (!(parentModel is HasValuesModel hasValuesModel))
		{
			return false;
		}
		if (hasValuesModel == this)
		{
			return true;
		}
		return IsValidHasValuesModel(this, hasValuesModel);
	}

	private static int CalculateValueBigInteger(BigInteger bigInteger, object target)
	{
		int num = bigInteger.CompareTo(JToken.ResolveBigInteger(target));
		if (num != 0)
		{
			return num;
		}
		if (target is decimal num2)
		{
			return 0m.CompareTo(Math.Abs(num2 - Math.Truncate(num2)));
		}
		if (!(target is double) && !(target is float))
		{
			return num;
		}
		double num3 = Convert.ToDouble(target, CultureInfo.InvariantCulture);
		return 0.0.CompareTo(Math.Abs(num3 - Math.Truncate(num3)));
	}

	internal static int CalculateValueObjectMode(BoosterX.UI.ObjectMode objectMode, object target, object obj2)
	{
		if (target == obj2)
		{
			return 0;
		}
		if (obj2 == null)
		{
			return 1;
		}
		if (target == null)
		{
			return -1;
		}
		switch (objectMode)
		{
		case BoosterX.UI.ObjectMode.Integer:
			if (target is BigInteger bigInteger3)
			{
				return CalculateValueBigInteger(bigInteger3, obj2);
			}
			if (obj2 is BigInteger bigInteger4)
			{
				return -CalculateValueBigInteger(bigInteger4, target);
			}
			if (!(target is ulong) && !(obj2 is ulong) && !(target is decimal) && !(obj2 is decimal))
			{
				if (!(target is float) && !(obj2 is float) && !(target is double) && !(obj2 is double))
				{
					return Convert.ToInt64(target, CultureInfo.InvariantCulture).CompareTo(Convert.ToInt64(obj2, CultureInfo.InvariantCulture));
				}
				return CalculateValue5(target, obj2);
			}
			return Convert.ToDecimal(target, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(obj2, CultureInfo.InvariantCulture));
		case BoosterX.UI.ObjectMode.Float:
			if (target is BigInteger bigInteger)
			{
				return CalculateValueBigInteger(bigInteger, obj2);
			}
			if (obj2 is BigInteger bigInteger2)
			{
				return -CalculateValueBigInteger(bigInteger2, target);
			}
			if (!(target is ulong) && !(obj2 is ulong) && !(target is decimal) && !(obj2 is decimal))
			{
				return CalculateValue5(target, obj2);
			}
			return Convert.ToDecimal(target, CultureInfo.InvariantCulture).CompareTo(Convert.ToDecimal(obj2, CultureInfo.InvariantCulture));
		case BoosterX.UI.ObjectMode.Boolean:
		{
			bool flag = Convert.ToBoolean(target, CultureInfo.InvariantCulture);
			bool value2 = Convert.ToBoolean(obj2, CultureInfo.InvariantCulture);
			return flag.CompareTo(value2);
		}
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("valueType", objectMode, "Unexpected value type: {0}".FormatText(CultureInfo.InvariantCulture, objectMode));
		case BoosterX.UI.ObjectMode.Date:
		{
			if (target is DateTime dateTime)
			{
				DateTime value3 = ((!(obj2 is DateTimeOffset dateTimeOffset)) ? Convert.ToDateTime(obj2, CultureInfo.InvariantCulture) : dateTimeOffset.DateTime);
				return dateTime.CompareTo(value3);
			}
			DateTimeOffset dateTimeOffset2 = (DateTimeOffset)target;
			DateTimeOffset other = ((!(obj2 is DateTimeOffset)) ? new DateTimeOffset(Convert.ToDateTime(obj2, CultureInfo.InvariantCulture)) : ((DateTimeOffset)obj2));
			return dateTimeOffset2.CompareTo(other);
		}
		case BoosterX.UI.ObjectMode.Comment:
		case BoosterX.UI.ObjectMode.String:
		case BoosterX.UI.ObjectMode.Raw:
		{
			string strA = Convert.ToString(target, CultureInfo.InvariantCulture);
			string strB = Convert.ToString(obj2, CultureInfo.InvariantCulture);
			return string.CompareOrdinal(strA, strB);
		}
		case BoosterX.UI.ObjectMode.Bytes:
			if (!(obj2 is byte[] bytes))
			{
				throw new ArgumentException("Object must be of type byte[].");
			}
			return ArgumentOutOfRangeExceptionHelper.CalculateValue(target as byte[], bytes);
		case BoosterX.UI.ObjectMode.Guid:
		{
			if (!(obj2 is Guid))
			{
				throw new ArgumentException("Object must be of type Guid.");
			}
			Guid guid = (Guid)target;
			Guid value4 = (Guid)obj2;
			return guid.CompareTo(value4);
		}
		case BoosterX.UI.ObjectMode.Uri:
		{
			Uri uri = obj2 as Uri;
			if (uri == null)
			{
				throw new ArgumentException("Object must be of type Uri.");
			}
			Uri uri2 = (Uri)target;
			return Comparer<string>.Default.Compare(uri2.ToString(), uri.ToString());
		}
		case BoosterX.UI.ObjectMode.TimeSpan:
		{
			if (!(obj2 is TimeSpan))
			{
				throw new ArgumentException("Object must be of type TimeSpan.");
			}
			TimeSpan timeSpan = (TimeSpan)target;
			TimeSpan value = (TimeSpan)obj2;
			return timeSpan.CompareTo(value);
		}
		}
	}

	private static int CalculateValue5(object value, object target)
	{
		double value2 = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		double num = Convert.ToDouble(target, CultureInfo.InvariantCulture);
		if (UInt64Helper2.IsValidDouble(value2, num))
		{
			return 0;
		}
		return value2.CompareTo(num);
	}

	private static bool TryGetValue(ExpressionType expressionType, object target, object obj2, out object obj3)
	{
		if ((!(target is string) && !(obj2 is string)) || (expressionType != 0 && expressionType != ExpressionType.AddAssign))
		{
			if (!(target is BigInteger) && !(obj2 is BigInteger))
			{
				if (!(target is ulong) && !(obj2 is ulong) && !(target is decimal) && !(obj2 is decimal))
				{
					if (!(target is float) && !(obj2 is float) && !(target is double) && !(obj2 is double))
					{
						if (target is int || target is uint || target is long || target is short || target is ushort || target is sbyte || target is byte || obj2 is int || obj2 is uint || obj2 is long || obj2 is short || obj2 is ushort || obj2 is sbyte || obj2 is byte)
						{
							if (target == null || obj2 == null)
							{
								obj3 = null;
								return true;
							}
							long num = Convert.ToInt64(target, CultureInfo.InvariantCulture);
							long num2 = Convert.ToInt64(obj2, CultureInfo.InvariantCulture);
							switch (expressionType)
							{
							case ExpressionType.Divide:
							case ExpressionType.DivideAssign:
								obj3 = num / num2;
								return true;
							case ExpressionType.Add:
							case ExpressionType.AddAssign:
								obj3 = num + num2;
								return true;
							case ExpressionType.Subtract:
							case ExpressionType.SubtractAssign:
								obj3 = num - num2;
								return true;
							case ExpressionType.Multiply:
							case ExpressionType.MultiplyAssign:
								obj3 = num * num2;
								return true;
							}
						}
					}
					else
					{
						if (target == null || obj2 == null)
						{
							obj3 = null;
							return true;
						}
						double num3 = Convert.ToDouble(target, CultureInfo.InvariantCulture);
						double num4 = Convert.ToDouble(obj2, CultureInfo.InvariantCulture);
						switch (expressionType)
						{
						case ExpressionType.Divide:
						case ExpressionType.DivideAssign:
							obj3 = num3 / num4;
							return true;
						case ExpressionType.Add:
						case ExpressionType.AddAssign:
							obj3 = num3 + num4;
							return true;
						case ExpressionType.Subtract:
						case ExpressionType.SubtractAssign:
							obj3 = num3 - num4;
							return true;
						case ExpressionType.Multiply:
						case ExpressionType.MultiplyAssign:
							obj3 = num3 * num4;
							return true;
						}
					}
				}
				else
				{
					if (target == null || obj2 == null)
					{
						obj3 = null;
						return true;
					}
					decimal num5 = Convert.ToDecimal(target, CultureInfo.InvariantCulture);
					decimal num6 = Convert.ToDecimal(obj2, CultureInfo.InvariantCulture);
					switch (expressionType)
					{
					case ExpressionType.Divide:
					case ExpressionType.DivideAssign:
						obj3 = num5 / num6;
						return true;
					case ExpressionType.Add:
					case ExpressionType.AddAssign:
						obj3 = num5 + num6;
						return true;
					case ExpressionType.Subtract:
					case ExpressionType.SubtractAssign:
						obj3 = num5 - num6;
						return true;
					case ExpressionType.Multiply:
					case ExpressionType.MultiplyAssign:
						obj3 = num5 * num6;
						return true;
					}
				}
			}
			else
			{
				if (target == null || obj2 == null)
				{
					obj3 = null;
					return true;
				}
				BigInteger bigInteger = JToken.ResolveBigInteger(target);
				BigInteger bigInteger2 = JToken.ResolveBigInteger(obj2);
				switch (expressionType)
				{
				case ExpressionType.Divide:
				case ExpressionType.DivideAssign:
					obj3 = bigInteger / bigInteger2;
					return true;
				case ExpressionType.Add:
				case ExpressionType.AddAssign:
					obj3 = bigInteger + bigInteger2;
					return true;
				case ExpressionType.Subtract:
				case ExpressionType.SubtractAssign:
					obj3 = bigInteger - bigInteger2;
					return true;
				case ExpressionType.Multiply:
				case ExpressionType.MultiplyAssign:
					obj3 = bigInteger * bigInteger2;
					return true;
				}
			}
			obj3 = null;
			return false;
		}
		obj3 = target?.ToString() + obj2;
		return true;
	}

	internal override ParentModel CreateParentModel(CoreItem3 coreItem3)
	{
		return new HasValuesModel(this, coreItem3);
	}

	public static HasValuesModel Create9(string value)
	{
		return new HasValuesModel(value, BoosterX.UI.ObjectMode.Comment);
	}

	public static HasValuesModel Create10(string value)
	{
		return new HasValuesModel(value, BoosterX.UI.ObjectMode.String);
	}

	public static HasValuesModel GetInstance()
	{
		return new HasValuesModel(null, BoosterX.UI.ObjectMode.Null);
	}

	public static HasValuesModel GetInstance2()
	{
		return new HasValuesModel(null, BoosterX.UI.ObjectMode.Undefined);
	}

	private static BoosterX.UI.ObjectMode ResolveObjectMode(BoosterX.UI.ObjectMode? objectMode, object target)
	{
		if (target == null)
		{
			return BoosterX.UI.ObjectMode.Null;
		}
		if (target == DBNull.Value)
		{
			return BoosterX.UI.ObjectMode.Null;
		}
		if (target is string)
		{
			return ResolveObjectMode2(objectMode);
		}
		if (!(target is long) && !(target is int) && !(target is short) && !(target is sbyte) && !(target is ulong) && !(target is uint) && !(target is ushort) && !(target is byte))
		{
			if (target is Enum)
			{
				return BoosterX.UI.ObjectMode.Integer;
			}
			if (target is BigInteger)
			{
				return BoosterX.UI.ObjectMode.Integer;
			}
			if (!(target is double) && !(target is float) && !(target is decimal))
			{
				if (target is DateTime)
				{
					return BoosterX.UI.ObjectMode.Date;
				}
				if (target is DateTimeOffset)
				{
					return BoosterX.UI.ObjectMode.Date;
				}
				if (target is byte[])
				{
					return BoosterX.UI.ObjectMode.Bytes;
				}
				if (target is bool)
				{
					return BoosterX.UI.ObjectMode.Boolean;
				}
				if (target is Guid)
				{
					return BoosterX.UI.ObjectMode.Guid;
				}
				if (target is Uri)
				{
					return BoosterX.UI.ObjectMode.Uri;
				}
				if (target is TimeSpan)
				{
					return BoosterX.UI.ObjectMode.TimeSpan;
				}
				throw new ArgumentException("Could not determine JSON object type for type {0}.".FormatText(CultureInfo.InvariantCulture, target.GetType()));
			}
			return BoosterX.UI.ObjectMode.Float;
		}
		return BoosterX.UI.ObjectMode.Integer;
	}

	private static BoosterX.UI.ObjectMode ResolveObjectMode2(BoosterX.UI.ObjectMode? objectMode)
	{
		if (!objectMode.HasValue)
		{
			return BoosterX.UI.ObjectMode.String;
		}
		BoosterX.UI.ObjectMode valueOrDefault = objectMode.GetValueOrDefault();
		if (valueOrDefault != BoosterX.UI.ObjectMode.Comment && valueOrDefault != BoosterX.UI.ObjectMode.String && valueOrDefault != BoosterX.UI.ObjectMode.Raw)
		{
			return BoosterX.UI.ObjectMode.String;
		}
		return objectMode.GetValueOrDefault();
	}

	public override void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array)
	{
		if (jsonConverter3Array != null && jsonConverter3Array.Length != 0 && __value != null)
		{
			JsonConverter3 jsonConverter = JsonSerializer.ResolveJsonConverter32(jsonConverter3Array, __value.GetType());
			if (jsonConverter != null && jsonConverter.CanExecute())
			{
				jsonConverter.WriteJson(topModel, __value, JsonSerializer.GetInstance2());
				return;
			}
		}
		switch (_type)
		{
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("Type", _type, "Unexpected token type.");
		case BoosterX.UI.ObjectMode.Comment:
			topModel.RunAction4(__value?.ToString());
			break;
		case BoosterX.UI.ObjectMode.Integer:
			if (__value is int value4)
			{
				topModel.ApplyDateTime(value4);
			}
			else if (__value is long value5)
			{
				topModel.ApplyDateTime(value5);
			}
			else if (__value is ulong value6)
			{
				topModel.ApplyDateTime(value6);
			}
			else if (__value is BigInteger bigInteger)
			{
				topModel.ApplyDateTime(bigInteger);
			}
			else
			{
				topModel.ApplyDateTime(Convert.ToInt64(__value, CultureInfo.InvariantCulture));
			}
			break;
		case BoosterX.UI.ObjectMode.Float:
			if (__value is decimal value)
			{
				topModel.ApplyDateTime(value);
			}
			else if (__value is double value2)
			{
				topModel.ApplyDateTime(value2);
			}
			else if (__value is float value3)
			{
				topModel.ApplyDateTime(value3);
			}
			else
			{
				topModel.ApplyDateTime(Convert.ToDouble(__value, CultureInfo.InvariantCulture));
			}
			break;
		case BoosterX.UI.ObjectMode.String:
			topModel.ApplyDateTime(__value?.ToString());
			break;
		case BoosterX.UI.ObjectMode.Boolean:
			topModel.ApplyDateTime(Convert.ToBoolean(__value, CultureInfo.InvariantCulture));
			break;
		case BoosterX.UI.ObjectMode.Null:
			topModel.RunAction2();
			break;
		case BoosterX.UI.ObjectMode.Undefined:
			topModel.RunAction();
			break;
		case BoosterX.UI.ObjectMode.Date:
			if (__value is DateTimeOffset timestamp)
			{
				topModel.ApplyDateTime(timestamp);
			}
			else
			{
				topModel.ApplyDateTime(Convert.ToDateTime(__value, CultureInfo.InvariantCulture));
			}
			break;
		case BoosterX.UI.ObjectMode.Raw:
			topModel.RunAction12(__value?.ToString());
			break;
		case BoosterX.UI.ObjectMode.Bytes:
			topModel.ApplyDateTime((byte[])__value);
			break;
		case BoosterX.UI.ObjectMode.Guid:
			topModel.ApplyDateTime((__value != null) ? ((Guid?)__value) : null);
			break;
		case BoosterX.UI.ObjectMode.Uri:
			topModel.ApplyDateTime((Uri)__value);
			break;
		case BoosterX.UI.ObjectMode.TimeSpan:
			topModel.ApplyDateTime((__value != null) ? ((TimeSpan?)__value) : null);
			break;
		}
	}

	internal override int CalculateValue4()
	{
		int num = ((__value != null) ? __value.GetHashCode() : 0);
		int type = (int)_type;
		return type.GetHashCode() ^ num;
	}

	private static bool IsValidHasValuesModel(HasValuesModel hasValuesModel, HasValuesModel hasValuesModel2)
	{
		if (hasValuesModel != hasValuesModel2)
		{
			if (hasValuesModel._type == hasValuesModel2._type)
			{
				return CalculateValueObjectMode(hasValuesModel._type, hasValuesModel.__value, hasValuesModel2.__value) == 0;
			}
			return false;
		}
		return true;
	}

	public bool Equals(HasValuesModel hasValuesModel)
	{
		if (hasValuesModel == null)
		{
			return false;
		}
		return IsValidHasValuesModel(this, hasValuesModel);
	}

	bool IEquatable<HasValuesModel>.Equals(HasValuesModel hasValuesModel)
	{

		return this.Equals(hasValuesModel);
	}

	public override bool Equals(object value)
	{
		if (value is HasValuesModel hasValuesModel)
		{
			return Equals(hasValuesModel);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (__value == null)
		{
			return 0;
		}
		return __value.GetHashCode();
	}

	public override string ToString()
	{
		if (__value == null)
		{
			return string.Empty;
		}
		return __value.ToString();
	}

	public string FormatTextString(string value)
	{
		return ToString(value, CultureInfo.CurrentCulture);
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(null, formatProvider);
	}

	string IConvertible.ToString(IFormatProvider formatProvider)
	{

		return this.ToString(formatProvider);
	}

	public string ToString(string value, IFormatProvider formatProvider)
	{
		if (__value == null)
		{
			return string.Empty;
		}
		if (__value is IFormattable formattable)
		{
			return formattable.ToString(value, formatProvider);
		}
		return __value.ToString();
	}

	string IFormattable.ToString(string value, IFormatProvider formatProvider)
	{

		return this.ToString(value, formatProvider);
	}

	protected override DynamicMetaObject CreateDynamicMetaObject(Expression expression)
	{
		return new BoosterX.Internal.Json.DynamicProxyMetaObject<HasValuesModel>(expression, this, new SubEntry());
	}

	int IComparable.CompareTo(object value)
	{
		if (value == null)
		{
			return 1;
		}
		object obj;
		BoosterX.UI.ObjectMode objectMode;
		if (value is HasValuesModel hasValuesModel)
		{
			obj = hasValuesModel.Value;
			objectMode = ((_type != BoosterX.UI.ObjectMode.String || _type == hasValuesModel._type) ? _type : hasValuesModel._type);
		}
		else
		{
			obj = value;
			objectMode = _type;
		}
		return CalculateValueObjectMode(objectMode, __value, obj);
	}

	public int CompareTo(HasValuesModel hasValuesModel)
	{
		if (hasValuesModel == null)
		{
			return 1;
		}
		return CalculateValueObjectMode((_type != BoosterX.UI.ObjectMode.String || _type == hasValuesModel._type) ? _type : hasValuesModel._type, __value, hasValuesModel.__value);
	}

	int IComparable<HasValuesModel>.CompareTo(HasValuesModel hasValuesModel)
	{

		return this.CompareTo(hasValuesModel);
	}

	TypeCode IConvertible.GetTypeCode()
	{
		if (__value == null)
		{
			return TypeCode.Empty;
		}
		if (__value is IConvertible convertible)
		{
			return convertible.GetTypeCode();
		}
		return TypeCode.Object;
	}

	bool IConvertible.ToBoolean(IFormatProvider formatProvider)
	{
		return (bool)(ParentModel)this;
	}

	char IConvertible.ToChar(IFormatProvider formatProvider)
	{
		return (char)(ParentModel)this;
	}

	sbyte IConvertible.ToSByte(IFormatProvider formatProvider)
	{
		return (sbyte)(ParentModel)this;
	}

	byte IConvertible.ToByte(IFormatProvider formatProvider)
	{
		return (byte)(ParentModel)this;
	}

	short IConvertible.ToInt16(IFormatProvider formatProvider)
	{
		return (short)(ParentModel)this;
	}

	ushort IConvertible.ToUInt16(IFormatProvider formatProvider)
	{
		return (ushort)(ParentModel)this;
	}

	int IConvertible.ToInt32(IFormatProvider formatProvider)
	{
		return (int)(ParentModel)this;
	}

	uint IConvertible.ToUInt32(IFormatProvider formatProvider)
	{
		return (uint)(ParentModel)this;
	}

	long IConvertible.ToInt64(IFormatProvider formatProvider)
	{
		return (long)(ParentModel)this;
	}

	ulong IConvertible.ToUInt64(IFormatProvider formatProvider)
	{
		return (ulong)(ParentModel)this;
	}

	float IConvertible.ToSingle(IFormatProvider formatProvider)
	{
		return (float)(ParentModel)this;
	}

	double IConvertible.ToDouble(IFormatProvider formatProvider)
	{
		return (double)(ParentModel)this;
	}

	decimal IConvertible.ToDecimal(IFormatProvider formatProvider)
	{
		return (decimal)(ParentModel)this;
	}

	DateTime IConvertible.ToDateTime(IFormatProvider formatProvider)
	{
		return (DateTime)(ParentModel)this;
	}

	object IConvertible.ToType(Type type, IFormatProvider formatProvider)
	{
		return ComputeType(type);
	}
}
