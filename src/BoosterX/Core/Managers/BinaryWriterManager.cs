using System;
using System.Globalization;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BinaryWriterManager
{
	private static readonly Encoding _encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private readonly BinaryWriter _binaryWriter;

	private byte[] _buffer;

	private DateTimeKind _dateTimeKind;

	public BinaryWriterManager(BinaryWriter binaryWriter)
	{
		SetDateTimeKind(DateTimeKind.Utc);
		_binaryWriter = binaryWriter;
	}

	public DateTimeKind GetDateTimeKind()
	{
		return _dateTimeKind;
	}

	public void SetDateTimeKind(DateTimeKind dateTimeKind)
	{
		_dateTimeKind = dateTimeKind;
	}

	public void RunAction()
	{
		_binaryWriter.Flush();
	}

	public void RunAction2()
	{
		_binaryWriter.Close();
	}

	public void ApplyTypeModel5(TypeModel5 typeModel5)
	{
		CalculateValueTypeModel5(typeModel5);
		CleanupResources(typeModel5);
	}

	private void CleanupResources(TypeModel5 typeModel5)
	{
		switch (typeModel5.Type)
		{
		case NumberMode.Number:
		{
			ValueModel6 valueModel4 = (ValueModel6)typeModel5;
			_binaryWriter.Write(Convert.ToDouble(valueModel4.Value, CultureInfo.InvariantCulture));
			break;
		}
		case NumberMode.String:
		{
			CustomValueModel3 customValueModel = (CustomValueModel3)typeModel5;
			RunActionString((string)customValueModel.Value, customValueModel.GetNumber2(), customValueModel.GetNumber() - 4);
			break;
		}
		case NumberMode.Object:
		{
			TypeModel6 typeModel6 = (TypeModel6)typeModel5;
			_binaryWriter.Write(typeModel6.GetNumber());
			foreach (NameModel12 item in typeModel6)
			{
				_binaryWriter.Write((sbyte)item.Value.Type);
				RunActionString((string)item.Name.Value, item.Name.GetNumber2(), null);
				CleanupResources(item.Value);
			}
			_binaryWriter.Write((byte)0);
			break;
		}
		case NumberMode.Array:
		{
			TypeModel typeModel7 = (TypeModel)typeModel5;
			_binaryWriter.Write(typeModel7.GetNumber());
			ulong num2 = 0uL;
			foreach (TypeModel5 item2 in typeModel7)
			{
				_binaryWriter.Write((sbyte)item2.Type);
				RunActionString(num2.ToString(CultureInfo.InvariantCulture), UInt64Helper2.CalculateValue(num2), null);
				CleanupResources(item2);
				num2++;
			}
			_binaryWriter.Write((byte)0);
			break;
		}
		case NumberMode.Binary:
		{
			BoosterXOptionKind11ValueModel boosterXOptionKind11ValueModel = (BoosterXOptionKind11ValueModel)typeModel5;
			byte[] array = (byte[])boosterXOptionKind11ValueModel.Value;
			_binaryWriter.Write(array.Length);
			_binaryWriter.Write((byte)boosterXOptionKind11ValueModel.GetBoosterXOptionKind11());
			_binaryWriter.Write(array);
			break;
		}
		case NumberMode.Oid:
		{
			byte[] buffer = (byte[])((ValueModel6)typeModel5).Value;
			_binaryWriter.Write(buffer);
			break;
		}
		case NumberMode.Boolean:
			_binaryWriter.Write(typeModel5 == CustomValueModel.CustomValueModel3);
			break;
		case NumberMode.Date:
		{
			ValueModel6 valueModel3 = (ValueModel6)typeModel5;
			long num = 0L;
			if (valueModel3.Value is DateTime timestamp)
			{
				if (GetDateTimeKind() == DateTimeKind.Utc)
				{
					timestamp = timestamp.ToUniversalTime();
				}
				else if (GetDateTimeKind() == DateTimeKind.Local)
				{
					timestamp = timestamp.ToLocalTime();
				}
				num = DateTimeExtensions2.CalculateValue4(timestamp, flag: false);
			}
			else
			{
				DateTimeOffset dateTimeOffset = (DateTimeOffset)valueModel3.Value;
				num = DateTimeExtensions2.CalculateValue2(dateTimeOffset.UtcDateTime, dateTimeOffset.Offset);
			}
			_binaryWriter.Write(num);
			break;
		}
		case NumberMode.Undefined:
		case NumberMode.Null:
			break;
		case NumberMode.Regex:
		{
			OptionsModel2 optionsModel = (OptionsModel2)typeModel5;
			RunActionString((string)optionsModel.GetCustomValueModel3().Value, optionsModel.GetCustomValueModel3().GetNumber2(), null);
			RunActionString((string)optionsModel.Options.Value, optionsModel.Options.GetNumber2(), null);
			break;
		}
		case NumberMode.Integer:
		{
			ValueModel6 valueModel2 = (ValueModel6)typeModel5;
			_binaryWriter.Write(Convert.ToInt32(valueModel2.Value, CultureInfo.InvariantCulture));
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".FormatText(CultureInfo.InvariantCulture, typeModel5.Type));
		case NumberMode.Long:
		{
			ValueModel6 valueModel = (ValueModel6)typeModel5;
			_binaryWriter.Write(Convert.ToInt64(valueModel.Value, CultureInfo.InvariantCulture));
			break;
		}
		}
	}

	private void RunActionString(string value, int count, int? count2)
	{
		if (count2.HasValue)
		{
			_binaryWriter.Write(count2.GetValueOrDefault());
		}
		RunAction3(value, count);
		_binaryWriter.Write((byte)0);
	}

	public void RunAction3(string value, int count)
	{
		if (value == null)
		{
			return;
		}
		if (count <= 256)
		{
			if (_buffer == null)
			{
				_buffer = new byte[256];
			}
			_encoding.GetBytes(value, 0, value.Length, _buffer, 0);
			_binaryWriter.Write(_buffer, 0, count);
		}
		else
		{
			byte[] bytes = _encoding.GetBytes(value);
			_binaryWriter.Write(bytes);
		}
	}

	private int CalculateValue(int value)
	{
		return value + 1;
	}

	private int CalculateValueInt32(int value, bool flag)
	{
		return ((!flag) ? 1 : 5) + value;
	}

	private int CalculateValueTypeModel5(TypeModel5 typeModel5)
	{
		switch (typeModel5.Type)
		{
		case NumberMode.Number:
			return 8;
		case NumberMode.String:
		{
			CustomValueModel3 customValueModel = (CustomValueModel3)typeModel5;
			string text = (string)customValueModel.Value;
			customValueModel.SetNumberInt32((text != null) ? _encoding.GetByteCount(text) : 0);
			customValueModel.SetNumber(CalculateValueInt32(customValueModel.GetNumber2(), customValueModel.GetFlag()));
			return customValueModel.GetNumber();
		}
		case NumberMode.Object:
		{
			TypeModel6 typeModel7 = (TypeModel6)typeModel5;
			int num4 = 4;
			foreach (NameModel12 item in typeModel7)
			{
				int num5 = 1;
				num5 = 1 + CalculateValueTypeModel5(item.Name);
				num5 += CalculateValueTypeModel5(item.Value);
				num4 += num5;
			}
			num4++;
			typeModel7.SetNumber(num4);
			return num4;
		}
		case NumberMode.Array:
		{
			TypeModel typeModel6 = (TypeModel)typeModel5;
			int num2 = 4;
			ulong num3 = 0uL;
			foreach (TypeModel5 item2 in typeModel6)
			{
				num2++;
				num2 += CalculateValue(UInt64Helper2.CalculateValue(num3));
				num2 += CalculateValueTypeModel5(item2);
				num3++;
			}
			num2++;
			typeModel6.SetNumber(num2);
			return typeModel6.GetNumber();
		}
		case NumberMode.Binary:
		{
			BoosterXOptionKind11ValueModel obj = (BoosterXOptionKind11ValueModel)typeModel5;
			byte[] array = (byte[])obj.Value;
			obj.SetNumber(5 + array.Length);
			return obj.GetNumber();
		}
		case NumberMode.Oid:
			return 12;
		case NumberMode.Boolean:
			return 1;
		case NumberMode.Date:
			return 8;
		case NumberMode.Undefined:
		case NumberMode.Null:
			return 0;
		case NumberMode.Regex:
		{
			OptionsModel2 optionsModel = (OptionsModel2)typeModel5;
			int num = 0;
			num = 0 + CalculateValueTypeModel5(optionsModel.GetCustomValueModel3());
			num += CalculateValueTypeModel5(optionsModel.Options);
			optionsModel.SetNumber(num);
			return optionsModel.GetNumber();
		}
		case NumberMode.Integer:
			return 4;
		default:
			throw new ArgumentOutOfRangeException("t", "Unexpected token when writing BSON: {0}".FormatText(CultureInfo.InvariantCulture, typeModel5.Type));
		case NumberMode.Long:
			return 8;
		}
	}
}
