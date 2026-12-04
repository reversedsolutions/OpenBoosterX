using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

public abstract class JsonTextReader : IDisposable
{
	protected internal enum Kind
	{
		Start,
		Complete,
		Property,
		ObjectStart,
		Object,
		ArrayStart,
		Array,
		Closed,
		PostValue,
		ConstructorStart,
		Constructor,
		Error,
		Finished
	}

	private JsonToken _jsonToken;

	private object __value;

	internal char _currentChar;

	internal Kind _kind;

	private ObjectModeData _objectModeData;

	private CultureInfo _cultureInfo;

	private JsonTextReaderKind2 _jsonTextReaderKind2;

	private int? _nullable;

	private bool _isEnabled;

	internal JsonTextReaderKind3 _jsonTextReaderKind3;

	internal JsonTextReaderKind _jsonTextReaderKind;

	private string _text2;

	private List<ObjectModeData> _list;

	private bool _flag;

	private bool _flag2;

	public virtual object Value => __value;

	public virtual string Path
	{
		get
		{
			if (_objectModeData._objectMode == ObjectMode.None)
			{
				return string.Empty;
			}
			ObjectModeData? objectModeData = ((_kind != Kind.ArrayStart && _kind != Kind.ConstructorStart && _kind != Kind.ObjectStart) ? new ObjectModeData?(_objectModeData) : null);
			return ObjectModeData.FormatText(_list, objectModeData);
		}
	}

	public CultureInfo CultureInfo
	{
		get
		{
			return _cultureInfo ?? CultureInfo.InvariantCulture;
		}
		set
		{
			_cultureInfo = value;
		}
	}

	public virtual Type TargetType => __value?.GetType();

	protected internal JsonTextReader()
	{
		_kind = Kind.Start;
		_jsonTextReaderKind2 = (JsonTextReaderKind2)3;
		_jsonTextReaderKind3 = (JsonTextReaderKind3)1;
		_jsonTextReaderKind = (JsonTextReaderKind)0;
		_nullable = 64;
		SetFlag(enabled: true);
	}

	public virtual Task<bool> IsValidCancellationTokenAsync(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<bool>() ?? Validate().ValidateAsync();
	}

	public async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (GetJsonToken() == JsonToken.PropertyName)
		{
			await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (JsonTokenHelper.IsValidJsonToken2(GetJsonToken()))
		{
			int num = CalculateValue();
			while (await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false) && num < CalculateValue())
			{
			}
		}
	}

	internal async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		if (!(await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw GetPathModel8();
		}
	}

	public virtual Task<bool?> ResolveNullableAsync(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<bool?>() ?? Task.FromResult(IsWhitespace2());
	}

	public virtual Task<byte[]> LoadAsync(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<byte[]>() ?? Task.FromResult(IsWhitespace());
	}

	internal async Task<byte[]> LoadAsyncCancellationToken(CancellationToken cancellationToken)
	{
		List<byte> list = new List<byte>();
		do
		{
			if (!(await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
			{
				ApplyJsonToken(JsonToken.None);
			}
		}
		while (!IsValidByte(list));
		byte[] array = list.ToArray();
		ApplyJsonToken3(JsonToken.Bytes, array, flag2: false);
		return array;
	}

	public virtual Task<DateTime?> ResolveNullableAsync2(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<DateTime?>() ?? Task.FromResult(GetDateTime());
	}

	public virtual Task<DateTimeOffset?> ResolveNullableAsync3(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<DateTimeOffset?>() ?? Task.FromResult(GetDateTimeOffset());
	}

	public virtual Task<decimal?> ResolveNullableAsync4(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<decimal?>() ?? Task.FromResult(GetDecimal());
	}

	public virtual Task<double?> ResolveNullableAsync5(CancellationToken cancellationToken)
	{
		return Task.FromResult(GetDouble());
	}

	public virtual Task<int?> ResolveNullableAsync6(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<int?>() ?? Task.FromResult(GetInt32());
	}

	public virtual Task<string> FormatTextAsync(CancellationToken cancellationToken)
	{
		return cancellationToken.LoadAsync<string>() ?? Task.FromResult(GetText());
	}

	internal async Task<bool> IsValidCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		bool num = await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		bool result = num;
		if (num)
		{
			result = await IsValidCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	internal Task<bool> IsValidCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		JsonToken jsonToken = GetJsonToken();
		if (jsonToken != 0 && jsonToken != JsonToken.Comment)
		{
			return BooleanExtensions.Task2;
		}
		return IsValidCancellationTokenAsync3(cancellationToken);
	}

	private async Task<bool> IsValidCancellationTokenAsync3(CancellationToken cancellationToken)
	{
		JsonToken jsonToken;
		do
		{
			if (await IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				jsonToken = GetJsonToken();
				continue;
			}
			return false;
		}
		while (jsonToken == JsonToken.None || jsonToken == JsonToken.Comment);
		return true;
	}

	protected internal Kind GetKind()
	{
		return _kind;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public virtual char GetChar()
	{
		return _currentChar;
	}

	protected internal virtual void ApplyChar(char ch)
	{
		_currentChar = ch;
	}

	public JsonTextReaderKind2 GetJsonTextReaderKind2()
	{
		return _jsonTextReaderKind2;
	}

	public void ApplyJsonTextReaderKind2(JsonTextReaderKind2 jsonTextReaderKind2)
	{
		if (jsonTextReaderKind2 < (JsonTextReaderKind2)0 || jsonTextReaderKind2 > (JsonTextReaderKind2)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonTextReaderKind2 = jsonTextReaderKind2;
	}

	public JsonTextReaderKind3 GetJsonTextReaderKind3()
	{
		return _jsonTextReaderKind3;
	}

	public void ApplyJsonTextReaderKind3(JsonTextReaderKind3 jsonTextReaderKind3)
	{
		if (jsonTextReaderKind3 < (JsonTextReaderKind3)0 || jsonTextReaderKind3 > (JsonTextReaderKind3)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonTextReaderKind3 = jsonTextReaderKind3;
	}

	public JsonTextReaderKind GetJsonTextReaderKind()
	{
		return _jsonTextReaderKind;
	}

	public void ApplyJsonTextReaderKind(JsonTextReaderKind jsonTextReaderKind)
	{
		if (jsonTextReaderKind < (JsonTextReaderKind)0 || jsonTextReaderKind > (JsonTextReaderKind)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonTextReaderKind = jsonTextReaderKind;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void RunActionInt32(int? value)
	{
		if (value <= 0)
		{
			throw new ArgumentException("Value must be positive.", "value");
		}
		_nullable = value;
	}

	public virtual JsonToken GetJsonToken()
	{
		return _jsonToken;
	}

	public virtual int CalculateValue()
	{
		int num = _list?.Count ?? 0;
		if (!JsonTokenHelper.IsValidJsonToken2(GetJsonToken()) && _objectModeData._objectMode != 0)
		{
			return num + 1;
		}
		return num;
	}

	internal ObjectModeData ResolveObjectModeData(int value)
	{
		if (_list != null && value < _list.Count)
		{
			return _list[value];
		}
		return _objectModeData;
	}

	private void AddEntry(ObjectMode objectMode)
	{
		RunAction6();
		if (_objectModeData._objectMode == ObjectMode.None)
		{
			_objectModeData = new ObjectModeData(objectMode);
			return;
		}
		if (_list == null)
		{
			_list = new List<ObjectModeData>();
		}
		_list.Add(_objectModeData);
		_objectModeData = new ObjectModeData(objectMode);
		if (!_nullable.HasValue || !(CalculateValue() + 1 > _nullable) || _isEnabled)
		{
			return;
		}
		_isEnabled = true;
		throw PathModel8.CreateJsonTextReader(this, "The reader's MaxDepth of {0} has been exceeded.".FormatText(CultureInfo.InvariantCulture, _nullable));
	}

	private ObjectMode GetObjectMode()
	{
		ObjectModeData objectModeData;
		if (_list != null && _list.Count > 0)
		{
			objectModeData = _objectModeData;
			_objectModeData = _list[_list.Count - 1];
			_list.RemoveAt(_list.Count - 1);
		}
		else
		{
			objectModeData = _objectModeData;
			_objectModeData = default(ObjectModeData);
		}
		if (_nullable.HasValue && CalculateValue() <= _nullable)
		{
			_isEnabled = false;
		}
		return objectModeData._objectMode;
	}

	private ObjectMode GetObjectMode2()
	{
		return _objectModeData._objectMode;
	}

	public abstract bool Validate();

	public virtual int? GetInt32()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.Integer:
		case JsonToken.Float:
		{
			object value2 = Value;
			if (value2 is int)
			{
				return (int)value2;
			}
			int num;
			if (value2 is BigInteger bigInteger)
			{
				num = (int)bigInteger;
			}
			else
			{
				try
				{
					num = Convert.ToInt32(value2, CultureInfo.InvariantCulture);
				}
				catch (Exception exception)
				{
					throw PathModel8.Create2(this, "Could not convert to integer: {0}.".FormatText(CultureInfo.InvariantCulture, value2), exception);
				}
			}
			ApplyJsonToken3(JsonToken.Integer, num, flag2: false);
			return num;
		}
		case JsonToken.String:
		{
			string value = (string)Value;
			return ResolveInt32(value);
		}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading integer. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal int? ResolveInt32(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo, out var result))
		{
			ApplyJsonToken3(JsonToken.String, value, flag2: false);
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to integer: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		ApplyJsonToken3(JsonToken.Integer, result, flag2: false);
		return result;
	}

	public virtual string GetText()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.String:
			return (string)Value;
		default:
			if (JsonTokenHelper.IsValidJsonToken3(jsonToken))
			{
				object value = Value;
				if (value != null)
				{
					string text = ((!(value is IFormattable formattable)) ? ((value is Uri uri) ? uri.OriginalString : value.ToString()) : formattable.ToString(null, CultureInfo));
					ApplyJsonToken3(JsonToken.String, text, flag2: false);
					return text;
				}
			}
			throw PathModel8.CreateJsonTextReader(this, "Error reading string. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	public virtual byte[] IsWhitespace()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.String:
		{
			string text = (string)Value;
			Guid id;
			byte[] array2 = ((text.Length == 0) ? CollectionHelper.GetValue<byte>() : ((!JToken.TryGetValue2(text, out id)) ? Convert.FromBase64String(text) : id.ToByteArray()));
			ApplyJsonToken3(JsonToken.Bytes, array2, flag2: false);
			return array2;
		}
		case JsonToken.StartObject:
		{
			RunAction4();
			byte[] array3 = IsWhitespace();
			RunAction3();
			if (GetJsonToken() != JsonToken.EndObject)
			{
				throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, GetJsonToken()));
			}
			ApplyJsonToken3(JsonToken.Bytes, array3, flag2: false);
			return array3;
		}
		case JsonToken.StartArray:
			return GetByte();
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.Bytes:
			if (Value is Guid guid)
			{
				byte[] array = guid.ToByteArray();
				ApplyJsonToken3(JsonToken.Bytes, array, flag2: false);
				return array;
			}
			return (byte[])Value;
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal byte[] GetByte()
	{
		List<byte> list = new List<byte>();
		do
		{
			if (!Validate())
			{
				ApplyJsonToken(JsonToken.None);
			}
		}
		while (!IsValidByte(list));
		byte[] array = list.ToArray();
		ApplyJsonToken3(JsonToken.Bytes, array, flag2: false);
		return array;
	}

	private bool IsValidByte(List<byte> items)
	{
		switch (GetJsonToken())
		{
		case JsonToken.Comment:
			return false;
		case JsonToken.None:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected end when reading bytes.");
		default:
			throw PathModel8.CreateJsonTextReader(this, "Unexpected token when reading bytes: {0}.".FormatText(CultureInfo.InvariantCulture, GetJsonToken()));
		case JsonToken.EndArray:
			return true;
		case JsonToken.Integer:
			items.Add(Convert.ToByte(Value, CultureInfo.InvariantCulture));
			return false;
		}
	}

	public virtual double? GetDouble()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.Integer:
		case JsonToken.Float:
		{
			object value = Value;
			if (value is double)
			{
				return (double)value;
			}
			double num = ((!(value is BigInteger bigInteger)) ? Convert.ToDouble(value, CultureInfo.InvariantCulture) : ((double)bigInteger));
			ApplyJsonToken3(JsonToken.Float, num, flag2: false);
			return num;
		}
		case JsonToken.String:
			return ResolveDouble((string)Value);
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading double. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal double? ResolveDouble(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (!double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo, out var result))
		{
			ApplyJsonToken3(JsonToken.String, value, flag2: false);
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to double: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		ApplyJsonToken3(JsonToken.Float, result, flag2: false);
		return result;
	}

	public virtual bool? IsWhitespace2()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.Integer:
		case JsonToken.Float:
		{
			bool flag = ((!(Value is BigInteger bigInteger)) ? Convert.ToBoolean(Value, CultureInfo.InvariantCulture) : (bigInteger != 0L));
			ApplyJsonToken3(JsonToken.Boolean, flag, flag2: false);
			return flag;
		}
		case JsonToken.String:
			return ResolveBoolean((string)Value);
		case JsonToken.Boolean:
			return (bool)Value;
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading boolean. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal bool? ResolveBoolean(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (!bool.TryParse(value, out var result))
		{
			ApplyJsonToken3(JsonToken.String, value, flag2: false);
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to boolean: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		ApplyJsonToken3(JsonToken.Boolean, result, flag2: false);
		return result;
	}

	public virtual decimal? GetDecimal()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.Integer:
		case JsonToken.Float:
		{
			object value = Value;
			if (value is decimal)
			{
				return (decimal)value;
			}
			decimal num;
			if (value is BigInteger bigInteger)
			{
				num = (decimal)bigInteger;
			}
			else
			{
				try
				{
					num = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
				}
				catch (Exception exception)
				{
					throw PathModel8.Create2(this, "Could not convert to decimal: {0}.".FormatText(CultureInfo.InvariantCulture, value), exception);
				}
			}
			ApplyJsonToken3(JsonToken.Float, num, flag2: false);
			return num;
		}
		case JsonToken.String:
			return ResolveDecimal((string)Value);
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading decimal. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal decimal? ResolveDecimal(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (decimal.TryParse(value, NumberStyles.Number, CultureInfo, out var result))
		{
			ApplyJsonToken3(JsonToken.Float, result, flag2: false);
			return result;
		}
		if (JToken.TryResolve4(value.ToCharArray(), 0, value.Length, out result) != (JTokenResult)1)
		{
			ApplyJsonToken3(JsonToken.String, value, flag2: false);
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to decimal: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		ApplyJsonToken3(JsonToken.Float, result, flag2: false);
		return result;
	}

	public virtual DateTime? GetDateTime()
	{
		switch (GetJsonToken2())
		{
		case JsonToken.String:
			return ResolveDateTime((string)Value);
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading date. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, GetJsonToken()));
		case JsonToken.Date:
			if (Value is DateTimeOffset dateTimeOffset)
			{
				ApplyJsonToken3(JsonToken.Date, dateTimeOffset.DateTime, flag2: false);
			}
			return (DateTime)Value;
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal DateTime? ResolveDateTime(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (DateTimeExtensions2.IsDigitsOnlyString(value, GetJsonTextReaderKind2(), _text2, CultureInfo, out var timestamp))
		{
			timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
			ApplyJsonToken3(JsonToken.Date, timestamp, flag2: false);
			return timestamp;
		}
		if (!DateTime.TryParse(value, CultureInfo, DateTimeStyles.RoundtripKind, out timestamp))
		{
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to DateTime: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
		ApplyJsonToken3(JsonToken.Date, timestamp, flag2: false);
		return timestamp;
	}

	public virtual DateTimeOffset? GetDateTimeOffset()
	{
		JsonToken jsonToken = GetJsonToken2();
		switch (jsonToken)
		{
		case JsonToken.String:
		{
			string value = (string)Value;
			return ResolveDateTimeOffset(value);
		}
		default:
			throw PathModel8.CreateJsonTextReader(this, "Error reading date. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, jsonToken));
		case JsonToken.Date:
			if (Value is DateTime dateTime)
			{
				ApplyJsonToken3(JsonToken.Date, new DateTimeOffset(dateTime), flag2: false);
			}
			return (DateTimeOffset)Value;
		case JsonToken.None:
		case JsonToken.Null:
		case JsonToken.EndArray:
			return null;
		}
	}

	internal DateTimeOffset? ResolveDateTimeOffset(string value)
	{
		if (StringUtils.Validate(value))
		{
			ApplyJsonToken3(JsonToken.Null, null, flag2: false);
			return null;
		}
		if (DateTimeExtensions2.IsDigitsOnly2(value, _text2, CultureInfo, out var timestamp))
		{
			ApplyJsonToken3(JsonToken.Date, timestamp, flag2: false);
			return timestamp;
		}
		if (!DateTimeOffset.TryParse(value, CultureInfo, DateTimeStyles.RoundtripKind, out timestamp))
		{
			ApplyJsonToken3(JsonToken.String, value, flag2: false);
			throw PathModel8.CreateJsonTextReader(this, "Could not convert string to DateTimeOffset: {0}.".FormatText(CultureInfo.InvariantCulture, value));
		}
		ApplyJsonToken3(JsonToken.Date, timestamp, flag2: false);
		return timestamp;
	}

	internal void RunAction3()
	{
		if (!Validate())
		{
			throw GetPathModel8();
		}
	}

	internal PathModel8 GetPathModel8()
	{
		return PathModel8.CreateJsonTextReader(this, "Unexpected end when reading JSON.");
	}

	internal void RunAction4()
	{
		RunAction3();
		if (Value != null && Value.ToString() == "$type")
		{
			RunAction3();
			if (Value != null && Value.ToString().StartsWith("System.Byte[]", StringComparison.Ordinal))
			{
				RunAction3();
				if (Value.ToString() == "$value")
				{
					return;
				}
			}
		}
		throw PathModel8.CreateJsonTextReader(this, "Error reading bytes. Unexpected token: {0}.".FormatText(CultureInfo.InvariantCulture, JsonToken.StartObject));
	}

	public void RunAction5()
	{
		if (GetJsonToken() == JsonToken.PropertyName)
		{
			Validate();
		}
		if (JsonTokenHelper.IsValidJsonToken2(GetJsonToken()))
		{
			int num = CalculateValue();
			while (Validate() && num < CalculateValue())
			{
			}
		}
	}

	protected internal void ApplyJsonToken(JsonToken jsonToken)
	{
		ApplyJsonToken3(jsonToken, null, flag2: true);
	}

	protected internal void ApplyJsonToken2(JsonToken jsonToken, object target)
	{
		ApplyJsonToken3(jsonToken, target, flag2: true);
	}

	protected internal void ApplyJsonToken3(JsonToken jsonToken, object target, bool flag2)
	{
		_jsonToken = jsonToken;
		__value = target;
		switch (jsonToken)
		{
		case JsonToken.StartObject:
			_kind = Kind.ObjectStart;
			AddEntry(ObjectMode.Object);
			break;
		case JsonToken.StartArray:
			_kind = Kind.ArrayStart;
			AddEntry(ObjectMode.Array);
			break;
		case JsonToken.StartConstructor:
			_kind = Kind.ConstructorStart;
			AddEntry(ObjectMode.Constructor);
			break;
		case JsonToken.PropertyName:
			_kind = Kind.Property;
			_objectModeData._text = (string)target;
			break;
		case JsonToken.EndObject:
			ApplyJsonToken4(JsonToken.EndObject);
			break;
		case JsonToken.EndArray:
			ApplyJsonToken4(JsonToken.EndArray);
			break;
		case JsonToken.EndConstructor:
			ApplyJsonToken4(JsonToken.EndConstructor);
			break;
		case JsonToken.Raw:
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			RunActionBoolean(flag2);
			break;
		case JsonToken.Comment:
			break;
		}
	}

	internal void RunActionBoolean(bool enabled)
	{
		if (GetObjectMode2() == ObjectMode.None && !GetFlag2())
		{
			RunAction8();
		}
		else
		{
			_kind = Kind.PostValue;
		}
		if (enabled)
		{
			RunAction6();
		}
	}

	private void RunAction6()
	{
		if (_objectModeData._isEnabled)
		{
			_objectModeData._count++;
		}
	}

	private void ApplyJsonToken4(JsonToken jsonToken)
	{
		ObjectMode objectMode = GetObjectMode();
		if (ResolveObjectMode(jsonToken) != objectMode)
		{
			throw PathModel8.CreateJsonTextReader(this, "JsonToken {0} is not valid for closing JsonType {1}.".FormatTextString(CultureInfo.InvariantCulture, jsonToken, objectMode));
		}
		if (GetObjectMode2() == ObjectMode.None && !GetFlag2())
		{
			RunAction8();
		}
		else
		{
			_kind = Kind.PostValue;
		}
	}

	protected internal void RunAction7()
	{
		ObjectMode objectMode = GetObjectMode2();
		switch (objectMode)
		{
		default:
			throw PathModel8.CreateJsonTextReader(this, "While setting the reader state back to current object an unexpected JsonType was encountered: {0}".FormatText(CultureInfo.InvariantCulture, objectMode));
		case ObjectMode.None:
			RunAction8();
			break;
		case ObjectMode.Object:
			_kind = Kind.Object;
			break;
		case ObjectMode.Array:
			_kind = Kind.Array;
			break;
		case ObjectMode.Constructor:
			_kind = Kind.Constructor;
			break;
		}
	}

	private void RunAction8()
	{
		_kind = ((!GetFlag2()) ? Kind.Finished : Kind.Start);
	}

	private ObjectMode ResolveObjectMode(JsonToken jsonToken)
	{
		return jsonToken switch
		{
			JsonToken.EndObject => ObjectMode.Object, 
			JsonToken.EndArray => ObjectMode.Array, 
			JsonToken.EndConstructor => ObjectMode.Constructor, 
			_ => throw PathModel8.CreateJsonTextReader(this, "Not a valid close JsonToken: {0}".FormatText(CultureInfo.InvariantCulture, jsonToken)), 
		};
	}

	void IDisposable.Dispose()
	{
		RunAction2(enabled: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void RunAction2(bool enabled)
	{
		if (_kind != Kind.Closed && enabled)
		{
			RunAction();
		}
	}

	public virtual void RunAction()
	{
		_kind = Kind.Closed;
		_jsonToken = JsonToken.None;
		__value = null;
	}

	internal void RunAction9()
	{
		if (!Validate())
		{
			throw PathModel3.Create(this, "Unexpected end when reading JSON.");
		}
	}

	internal void ApplyJsonContract(JsonContract jsonContract, bool flag)
	{
		if (!IsValidJsonContract(jsonContract, flag))
		{
			throw PathModel3.Create(this, "Unexpected end when reading JSON.");
		}
	}

	internal bool IsValidJsonContract(JsonContract jsonContract, bool flag)
	{
		if (flag)
		{
			return Validate();
		}
		if (jsonContract != null)
		{
			CultureInfo invariantCulture;
			Type type;
			switch (jsonContract._jsonContractKind)
			{
			default:
				throw new ArgumentOutOfRangeException();
			case (JsonContractKind)0:
				break;
			case (JsonContractKind)1:
				GetInt32();
				goto IL_00d7;
			case (JsonContractKind)2:
			{
				bool result = Validate3();
				if (GetJsonToken() == JsonToken.Undefined)
				{
					invariantCulture = CultureInfo.InvariantCulture;
					if (jsonContract != null)
					{
						type = jsonContract.GetType();
						if ((object)type != null)
						{
							goto IL_008e;
						}
					}
					type = typeof(long);
					goto IL_008e;
				}
				return result;
			}
			case (JsonContractKind)3:
				IsWhitespace();
				goto IL_00d7;
			case (JsonContractKind)4:
				GetText();
				goto IL_00d7;
			case (JsonContractKind)5:
				GetDecimal();
				goto IL_00d7;
			case (JsonContractKind)6:
				GetDateTime();
				goto IL_00d7;
			case (JsonContractKind)7:
				GetDateTimeOffset();
				goto IL_00d7;
			case (JsonContractKind)8:
				GetDouble();
				goto IL_00d7;
			case (JsonContractKind)9:
				{
					IsWhitespace2();
					goto IL_00d7;
				}
				IL_00d7:
				return GetJsonToken() != JsonToken.None;
				IL_008e:
				throw PathModel8.CreateJsonTextReader(this, "An undefined token is not a valid {0}.".FormatText(invariantCulture, type));
			}
		}
		return Validate3();
	}

	internal bool Validate3()
	{
		if (Validate())
		{
			return Validate4();
		}
		return false;
	}

	internal bool Validate4()
	{
		JsonToken jsonToken = GetJsonToken();
		while (true)
		{
			if (jsonToken == JsonToken.None || jsonToken == JsonToken.Comment)
			{
				if (!Validate())
				{
					break;
				}
				jsonToken = GetJsonToken();
				continue;
			}
			return true;
		}
		return false;
	}

	private JsonToken GetJsonToken2()
	{
		JsonToken jsonToken;
		do
		{
			if (Validate())
			{
				jsonToken = GetJsonToken();
				continue;
			}
			ApplyJsonToken(JsonToken.None);
			return JsonToken.None;
		}
		while (jsonToken == JsonToken.Comment);
		return jsonToken;
	}
}
