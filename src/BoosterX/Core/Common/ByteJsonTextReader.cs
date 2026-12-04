using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class ByteJsonTextReader : JsonTextReader
{
	private sealed class SubEntry
	{
		public readonly NumberMode NumberMode;

		public int Count;

		public int Count2;

		public SubEntry(NumberMode numberMode)
		{
			NumberMode = numberMode;
		}
	}

	internal new enum Kind
	{
		Normal,
		ReferenceStart,
		ReferenceRef,
		ReferenceId,
		CodeWScopeStart,
		CodeWScopeCode,
		CodeWScopeScope,
		CodeWScopeScopeObject,
		CodeWScopeScopeEnd
	}

	private static readonly byte[] _buffer = new byte[2] { 0, 127 };

	private static readonly byte[] _buffer2 = new byte[2] { 194, 223 };

	private static readonly byte[] _buffer3 = new byte[2] { 224, 239 };

	private static readonly byte[] _buffer4 = new byte[2] { 240, 244 };

	private readonly BinaryReader _binaryReader;

	private readonly List<SubEntry> _list;

	private byte[] _buffer5;

	private char[] _chars;

	private NumberMode _numberMode;

	private new Kind _kind;

	private SubEntry _subEntry;

	private bool _flag4;

	private bool _flag3;

	private DateTimeKind _dateTimeKind;

	public ByteJsonTextReader(Stream stream)
		: this(stream, flag: false, DateTimeKind.Local)
	{
	}

	public ByteJsonTextReader(BinaryReader binaryReader)
		: this(binaryReader, flag: false, DateTimeKind.Local)
	{
	}

	public ByteJsonTextReader(Stream stream, bool flag, DateTimeKind dateTimeKind)
	{
		ValidationUtils.ArgumentNotNull(stream, "stream");
		_binaryReader = new BinaryReader(stream);
		_list = new List<SubEntry>();
		_flag4 = flag;
		_dateTimeKind = dateTimeKind;
	}

	public ByteJsonTextReader(BinaryReader binaryReader, bool flag, DateTimeKind dateTimeKind)
	{
		ValidationUtils.ArgumentNotNull(binaryReader, "reader");
		_binaryReader = binaryReader;
		_list = new List<SubEntry>();
		_flag4 = flag;
		_dateTimeKind = dateTimeKind;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public DateTimeKind GetDateTimeKind()
	{
		return _dateTimeKind;
	}

	public void SetDateTimeKind(DateTimeKind dateTimeKind)
	{
		_dateTimeKind = dateTimeKind;
	}

	private string GetText3()
	{
		_numberMode = GetNumberMode();
		return BuildText();
	}

	public override bool Validate()
	{
		try
		{
			bool flag;
			switch (_kind)
			{
			default:
				throw PathModel8.CreateJsonTextReader(this, "Unexpected state: {0}".FormatText(CultureInfo.InvariantCulture, _kind));
			case Kind.Normal:
				flag = Validate7();
				break;
			case Kind.ReferenceStart:
			case Kind.ReferenceRef:
			case Kind.ReferenceId:
				flag = Validate6();
				break;
			case Kind.CodeWScopeStart:
			case Kind.CodeWScopeCode:
			case Kind.CodeWScopeScope:
			case Kind.CodeWScopeScopeObject:
			case Kind.CodeWScopeScopeEnd:
				flag = Validate5();
				break;
			}
			if (!flag)
			{
				ApplyJsonToken(JsonToken.None);
				return false;
			}
			return true;
		}
		catch (EndOfStreamException)
		{
			ApplyJsonToken(JsonToken.None);
			return false;
		}
	}

	public override void RunAction()
	{
		base.RunAction();
		if (GetFlag())
		{
			_binaryReader?.Close();
		}
	}

	private bool Validate5()
	{
		switch (_kind)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case Kind.CodeWScopeStart:
			ApplyJsonToken2(JsonToken.PropertyName, "$code");
			_kind = Kind.CodeWScopeCode;
			return true;
		case Kind.CodeWScopeCode:
			CalculateValue5();
			ApplyJsonToken2(JsonToken.String, GetText4());
			_kind = Kind.CodeWScopeScope;
			return true;
		case Kind.CodeWScopeScope:
		{
			if (GetKind() == JsonTextReader.Kind.PostValue)
			{
				ApplyJsonToken2(JsonToken.PropertyName, "$scope");
				return true;
			}
			ApplyJsonToken(JsonToken.StartObject);
			_kind = Kind.CodeWScopeScopeObject;
			SubEntry subEntry = new SubEntry(NumberMode.Object);
			AddEntrySubEntry(subEntry);
			subEntry.Count = CalculateValue5();
			return true;
		}
		case Kind.CodeWScopeScopeObject:
		{
			bool num = Validate7();
			if (num && GetJsonToken() == JsonToken.EndObject)
			{
				_kind = Kind.CodeWScopeScopeEnd;
			}
			return num;
		}
		case Kind.CodeWScopeScopeEnd:
			ApplyJsonToken(JsonToken.EndObject);
			_kind = Kind.Normal;
			return true;
		}
	}

	private bool Validate6()
	{
		switch (GetKind())
		{
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state when reading BSON reference: " + GetKind());
		case JsonTextReader.Kind.PostValue:
			if (_kind == Kind.ReferenceRef)
			{
				ApplyJsonToken2(JsonToken.PropertyName, "$id");
				_kind = Kind.ReferenceId;
				return true;
			}
			if (_kind == Kind.ReferenceId)
			{
				ApplyJsonToken(JsonToken.EndObject);
				_kind = Kind.Normal;
				return true;
			}
			throw PathModel8.CreateJsonTextReader(this, "Unexpected state when reading BSON reference: " + _kind);
		case JsonTextReader.Kind.ObjectStart:
			ApplyJsonToken2(JsonToken.PropertyName, "$ref");
			_kind = Kind.ReferenceRef;
			return true;
		case JsonTextReader.Kind.Property:
			if (_kind == Kind.ReferenceRef)
			{
				ApplyJsonToken2(JsonToken.String, GetText4());
				return true;
			}
			if (_kind != Kind.ReferenceId)
			{
				throw PathModel8.CreateJsonTextReader(this, "Unexpected state when reading BSON reference: " + _kind);
			}
			ApplyJsonToken2(JsonToken.Bytes, ResolveByte(12));
			return true;
		}
	}

	private bool Validate7()
	{
		switch (GetKind())
		{
		case JsonTextReader.Kind.Property:
			ApplyNumberMode(_numberMode);
			return true;
		default:
			throw new ArgumentOutOfRangeException();
		case JsonTextReader.Kind.Complete:
		case JsonTextReader.Kind.Closed:
			return false;
		case JsonTextReader.Kind.ObjectStart:
		case JsonTextReader.Kind.ArrayStart:
		case JsonTextReader.Kind.PostValue:
		{
			SubEntry subEntry = _subEntry;
			if (subEntry == null)
			{
				if (!GetFlag2())
				{
					return false;
				}
				goto case JsonTextReader.Kind.Start;
			}
			int num = subEntry.Count - 1;
			if (subEntry.Count2 < num)
			{
				if (subEntry.NumberMode == NumberMode.Array)
				{
					GetText3();
					ApplyNumberMode(_numberMode);
					return true;
				}
				ApplyJsonToken2(JsonToken.PropertyName, GetText3());
				return true;
			}
			if (subEntry.Count2 == num)
			{
				if (GetByte2() != 0)
				{
					throw PathModel8.CreateJsonTextReader(this, "Unexpected end of object byte value.");
				}
				RunAction10();
				if (_subEntry != null)
				{
					RunAction12(subEntry.Count);
				}
				JsonToken jsonToken = ((subEntry.NumberMode == NumberMode.Object) ? JsonToken.EndObject : JsonToken.EndArray);
				ApplyJsonToken(jsonToken);
				return true;
			}
			throw PathModel8.CreateJsonTextReader(this, "Read past end of current container context.");
		}
		case JsonTextReader.Kind.Start:
		{
			JsonToken jsonToken2 = ((!_flag4) ? JsonToken.StartObject : JsonToken.StartArray);
			int numberMode = ((!_flag4) ? 3 : 4);
			ApplyJsonToken(jsonToken2);
			SubEntry subEntry2 = new SubEntry((NumberMode)numberMode);
			AddEntrySubEntry(subEntry2);
			subEntry2.Count = CalculateValue5();
			return true;
		}
		case JsonTextReader.Kind.ConstructorStart:
		case JsonTextReader.Kind.Constructor:
		case JsonTextReader.Kind.Error:
		case JsonTextReader.Kind.Finished:
			return false;
		}
	}

	private void RunAction10()
	{
		_list.RemoveAt(_list.Count - 1);
		if (_list.Count == 0)
		{
			_subEntry = null;
		}
		else
		{
			_subEntry = _list[_list.Count - 1];
		}
	}

	private void AddEntrySubEntry(SubEntry subEntry)
	{
		_list.Add(subEntry);
		_subEntry = subEntry;
	}

	private byte GetByte2()
	{
		RunAction12(1);
		return _binaryReader.ReadByte();
	}

	private void ApplyNumberMode(NumberMode numberMode)
	{
		switch (numberMode)
		{
		default:
			throw new ArgumentOutOfRangeException("type", "Unexpected BsonType value: " + numberMode);
		case NumberMode.Number:
		{
			double num = CalculateValue4();
			if (_jsonTextReaderKind == (JsonTextReaderKind)1)
			{
				ApplyJsonToken2(JsonToken.Float, Convert.ToDecimal(num, CultureInfo.InvariantCulture));
			}
			else
			{
				ApplyJsonToken2(JsonToken.Float, num);
			}
			break;
		}
		case NumberMode.Object:
		{
			ApplyJsonToken(JsonToken.StartObject);
			SubEntry subEntry2 = new SubEntry(NumberMode.Object);
			AddEntrySubEntry(subEntry2);
			subEntry2.Count = CalculateValue5();
			break;
		}
		case NumberMode.Array:
		{
			ApplyJsonToken(JsonToken.StartArray);
			SubEntry subEntry = new SubEntry(NumberMode.Array);
			AddEntrySubEntry(subEntry);
			subEntry.Count = CalculateValue5();
			break;
		}
		case NumberMode.Binary:
		{
			BoosterXOptionKind11 boosterXOptionKind;
			byte[] array = TryResolve(out boosterXOptionKind);
			object target3 = ((boosterXOptionKind != (BoosterXOptionKind11)4) ? array : ((object)new Guid(array)));
			ApplyJsonToken2(JsonToken.Bytes, target3);
			break;
		}
		case NumberMode.Undefined:
			ApplyJsonToken(JsonToken.Undefined);
			break;
		case NumberMode.Oid:
		{
			byte[] target2 = ResolveByte(12);
			ApplyJsonToken2(JsonToken.Bytes, target2);
			break;
		}
		case NumberMode.Boolean:
		{
			bool flag = Convert.ToBoolean(GetByte2());
			ApplyJsonToken2(JsonToken.Boolean, flag);
			break;
		}
		case NumberMode.Date:
		{
			DateTime dateTime = DateTimeExtensions2.CreateDateTime(CalculateValue6());
			ApplyJsonToken2(JsonToken.Date, GetDateTimeKind() switch
			{
				DateTimeKind.Local => dateTime.ToLocalTime(), 
				DateTimeKind.Unspecified => DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified), 
				_ => dateTime, 
			});
			break;
		}
		case NumberMode.Null:
			ApplyJsonToken(JsonToken.Null);
			break;
		case NumberMode.Regex:
		{
			string text = BuildText();
			string text2 = BuildText();
			string target = "/" + text + "/" + text2;
			ApplyJsonToken2(JsonToken.String, target);
			break;
		}
		case NumberMode.Reference:
			ApplyJsonToken(JsonToken.StartObject);
			_kind = Kind.ReferenceStart;
			break;
		case NumberMode.Code:
			ApplyJsonToken2(JsonToken.String, GetText4());
			break;
		case NumberMode.String:
		case NumberMode.Symbol:
			ApplyJsonToken2(JsonToken.String, GetText4());
			break;
		case NumberMode.CodeWScope:
			ApplyJsonToken(JsonToken.StartObject);
			_kind = Kind.CodeWScopeStart;
			break;
		case NumberMode.Integer:
			ApplyJsonToken2(JsonToken.Integer, (long)CalculateValue5());
			break;
		case NumberMode.TimeStamp:
		case NumberMode.Long:
			ApplyJsonToken2(JsonToken.Integer, CalculateValue6());
			break;
		}
	}

	private byte[] TryResolve(out BoosterXOptionKind11 boosterXOptionKind11)
	{
		int value = CalculateValue5();
		boosterXOptionKind11 = (BoosterXOptionKind11)GetByte2();
		if (boosterXOptionKind11 == (BoosterXOptionKind11)2 && !_flag3)
		{
			value = CalculateValue5();
		}
		return ResolveByte(value);
	}

	private string BuildText()
	{
		RunAction11();
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			byte b;
			while (num3 < 128 && (b = _binaryReader.ReadByte()) > 0)
			{
				_buffer5[num3++] = b;
			}
			int num4 = num3 - num2;
			num += num4;
			if (num3 >= 128 || stringBuilder != null)
			{
				int num5 = CalculateValueInt32(num3 - 1);
				int chars = Encoding.UTF8.GetChars(_buffer5, 0, num5 + 1, _chars, 0);
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(256);
				}
				stringBuilder.Append(_chars, 0, chars);
				if (num5 < num4 - 1)
				{
					num2 = num4 - num5 - 1;
					Array.Copy(_buffer5, num5 + 1, _buffer5, 0, num2);
					continue;
				}
				if (num3 < 128)
				{
					break;
				}
				num2 = 0;
				continue;
			}
			int chars2 = Encoding.UTF8.GetChars(_buffer5, 0, num4, _chars, 0);
			RunAction12(num + 1);
			return new string(_chars, 0, chars2);
		}
		RunAction12(num + 1);
		return stringBuilder.ToString();
	}

	private string GetText4()
	{
		int num = CalculateValue5();
		RunAction12(num);
		string result = BuildTextInt32(num - 1);
		_binaryReader.ReadByte();
		return result;
	}

	private string BuildTextInt32(int value)
	{
		if (value == 0)
		{
			return string.Empty;
		}
		RunAction11();
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		do
		{
			int count = ((value - num <= 128 - num2) ? (value - num) : (128 - num2));
			int num3 = _binaryReader.Read(_buffer5, num2, count);
			if (num3 != 0)
			{
				num += num3;
				num3 += num2;
				if (num3 != value)
				{
					int num4 = CalculateValueInt32(num3 - 1);
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(value);
					}
					int chars = Encoding.UTF8.GetChars(_buffer5, 0, num4 + 1, _chars, 0);
					stringBuilder.Append(_chars, 0, chars);
					if (num4 < num3 - 1)
					{
						num2 = num3 - num4 - 1;
						Array.Copy(_buffer5, num4 + 1, _buffer5, 0, num2);
					}
					else
					{
						num2 = 0;
					}
					continue;
				}
				int chars2 = Encoding.UTF8.GetChars(_buffer5, 0, num3, _chars, 0);
				return new string(_chars, 0, chars2);
			}
			throw new EndOfStreamException("Unable to read beyond the end of the stream.");
		}
		while (num < value);
		return stringBuilder.ToString();
	}

	private int CalculateValueInt32(int value)
	{
		int num = value;
		int num2 = 0;
		for (; num >= 0; num--)
		{
			num2 = CalculateValueByte(_buffer5[num]);
			switch (num2)
			{
			case 0:
				continue;
			default:
				num--;
				break;
			case 1:
				break;
			}
			break;
		}
		if (num2 == value - num)
		{
			return value;
		}
		return num;
	}

	private int CalculateValueByte(byte data)
	{
		if (data <= _buffer[1])
		{
			return 1;
		}
		if (data >= _buffer2[0] && data <= _buffer2[1])
		{
			return 2;
		}
		if (data >= _buffer3[0] && data <= _buffer3[1])
		{
			return 3;
		}
		if (data >= _buffer4[0] && data <= _buffer4[1])
		{
			return 4;
		}
		return 0;
	}

	private void RunAction11()
	{
		if (_buffer5 == null)
		{
			_buffer5 = new byte[128];
		}
		if (_chars == null)
		{
			int maxCharCount = Encoding.UTF8.GetMaxCharCount(128);
			_chars = new char[maxCharCount];
		}
	}

	private double CalculateValue4()
	{
		RunAction12(8);
		return _binaryReader.ReadDouble();
	}

	private int CalculateValue5()
	{
		RunAction12(4);
		return _binaryReader.ReadInt32();
	}

	private long CalculateValue6()
	{
		RunAction12(8);
		return _binaryReader.ReadInt64();
	}

	private NumberMode GetNumberMode()
	{
		RunAction12(1);
		return (NumberMode)_binaryReader.ReadSByte();
	}

	private void RunAction12(int value)
	{
		_subEntry.Count2 += value;
	}

	private byte[] ResolveByte(int value)
	{
		RunAction12(value);
		return _binaryReader.ReadBytes(value);
	}
}
