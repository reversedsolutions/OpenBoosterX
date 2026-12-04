using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

public abstract class TopModel : IDisposable
{
	internal enum Kind
	{
		Start,
		Property,
		ObjectStart,
		Object,
		ArrayStart,
		Array,
		ConstructorStart,
		Constructor,
		Closed,
		Error
	}

	private static readonly Kind[][] _kind__Array;

	internal static readonly Kind[][] _kind__Array2;

	private List<ObjectModeData> _top;

	private ObjectModeData _objectModeData;

	private Kind _kind;

	private JsonSerializerResult3 _jsonSerializerResult3;

	private bool _flag;

	private bool _flag2;

	private JsonSerializerResult2 _jsonSerializerResult2;

	private JsonTextReaderKind2 _jsonTextReaderKind2;

	private JsonSerializerResult _jsonSerializerResult;

	private JsonSerializerResult4 _jsonSerializerResult4;

	private CultureInfo _cultureInfo;

	protected internal int Top
	{
		get
		{
			int num = _top?.Count ?? 0;
			if (GetObjectMode2() != 0)
			{
				num++;
			}
			return num;
		}
	}

	public string Path
	{
		get
		{
			if (_objectModeData._objectMode == ObjectMode.None)
			{
				return string.Empty;
			}
			ObjectModeData? objectModeData = ((_kind != Kind.ArrayStart && _kind != Kind.ConstructorStart && _kind != Kind.ObjectStart) ? new ObjectModeData?(_objectModeData) : null);
			return ObjectModeData.FormatText(_top, objectModeData);
		}
	}

	public string Name { get; set; }

	static TopModel()
	{
		_kind__Array2 = new Kind[8][]
		{
			new Kind[10]
			{
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.ObjectStart,
				Kind.ObjectStart,
				Kind.Error,
				Kind.Error,
				Kind.ObjectStart,
				Kind.ObjectStart,
				Kind.ObjectStart,
				Kind.ObjectStart,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.ArrayStart,
				Kind.ArrayStart,
				Kind.Error,
				Kind.Error,
				Kind.ArrayStart,
				Kind.ArrayStart,
				Kind.ArrayStart,
				Kind.ArrayStart,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.ConstructorStart,
				Kind.ConstructorStart,
				Kind.Error,
				Kind.Error,
				Kind.ConstructorStart,
				Kind.ConstructorStart,
				Kind.ConstructorStart,
				Kind.ConstructorStart,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.Property,
				Kind.Error,
				Kind.Property,
				Kind.Property,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.Start,
				Kind.Property,
				Kind.ObjectStart,
				Kind.Object,
				Kind.ArrayStart,
				Kind.Array,
				Kind.Constructor,
				Kind.Constructor,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.Start,
				Kind.Property,
				Kind.ObjectStart,
				Kind.Object,
				Kind.ArrayStart,
				Kind.Array,
				Kind.Constructor,
				Kind.Constructor,
				Kind.Error,
				Kind.Error
			},
			new Kind[10]
			{
				Kind.Start,
				Kind.Object,
				Kind.Error,
				Kind.Error,
				Kind.Array,
				Kind.Array,
				Kind.Constructor,
				Kind.Constructor,
				Kind.Error,
				Kind.Error
			}
		};
		_kind__Array = Compute();
	}

	protected internal TopModel()
	{
		_kind = Kind.Start;
		_jsonSerializerResult3 = (JsonSerializerResult3)0;
		_jsonTextReaderKind2 = (JsonTextReaderKind2)3;
		SetFlag(enabled: true);
		SetFlagBoolean(enabled: true);
	}

	internal Task ApplyJsonTokenAsyncJsonToken(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		Kind kind = _kind;
		Kind kind2 = _kind__Array[(int)jsonToken][(int)kind];
		if (kind2 == Kind.Error)
		{
			throw PathModel11.CreateTopModel(this, "Token {0} in state {1} would result in an invalid JSON object.".FormatTextString(CultureInfo.InvariantCulture, jsonToken.ToString(), kind.ToString()), null);
		}
		_kind = kind2;
		if (_jsonSerializerResult3 == (JsonSerializerResult3)1)
		{
			switch (kind)
			{
			case Kind.Property:
				return ApplyCancellationTokenAsync6(cancellationToken);
			default:
				if (jsonToken == JsonToken.PropertyName)
				{
					return ApplyCancellationTokenAsync5(cancellationToken);
				}
				break;
			case Kind.Object:
				switch (jsonToken)
				{
				default:
					return ApplyCancellationTokenAsync2(cancellationToken);
				case JsonToken.PropertyName:
					return ApplyCancellationTokenAsyncCancellationToken(cancellationToken);
				case JsonToken.Comment:
					break;
				}
				break;
			case Kind.ArrayStart:
			case Kind.ConstructorStart:
				return ApplyCancellationTokenAsync5(cancellationToken);
			case Kind.Array:
			case Kind.Constructor:
				if (jsonToken != JsonToken.Comment)
				{
					return ApplyCancellationTokenAsyncCancellationToken(cancellationToken);
				}
				return ApplyCancellationTokenAsync5(cancellationToken);
			case Kind.Start:
				break;
			}
		}
		else if (jsonToken != JsonToken.Comment)
		{
			switch (kind)
			{
			case Kind.Object:
			case Kind.Array:
			case Kind.Constructor:
				return ApplyCancellationTokenAsync2(cancellationToken);
			}
		}
		return BooleanExtensions._task;
	}

	private async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		await ApplyCancellationTokenAsync2(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await ApplyCancellationTokenAsync5(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction14();
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction15();
		return BooleanExtensions._task;
	}

	protected internal virtual Task ApplyJsonTokenAsync(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyJsonToken(jsonToken);
		return BooleanExtensions._task;
	}

	protected internal virtual Task ApplyCancellationTokenAsync5(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction17();
		return BooleanExtensions._task;
	}

	protected internal virtual Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction18();
		return BooleanExtensions._task;
	}

	protected internal virtual Task ApplyCancellationTokenAsync6(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction19();
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction13(value);
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync4(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction20();
		return BooleanExtensions._task;
	}

	internal Task ApplyCancellationTokenAsync14(CancellationToken cancellationToken)
	{
		ObjectMode objectMode = GetObjectMode2();
		switch (objectMode)
		{
		default:
			if (cancellationToken.IsCancellationRequested)
			{
				return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
			}
			throw PathModel11.CreateTopModel(this, "Unexpected type when writing end: " + objectMode, null);
		case ObjectMode.Object:
			return ApplyCancellationTokenAsync13(cancellationToken);
		case ObjectMode.Array:
			return ApplyCancellationTokenAsync11(cancellationToken);
		case ObjectMode.Constructor:
			return ApplyCancellationTokenAsync12(cancellationToken);
		}
	}

	internal Task ApplyObjectModeAsync(ObjectMode objectMode, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		int count = CalculateValueObjectMode(objectMode);
		Task task;
		while (true)
		{
			if (count-- > 0)
			{
				JsonToken jsonToken = ResolveJsonToken(GetObjectMode());
				if (_kind == Kind.Property)
				{
					task = ApplyCancellationTokenAsync7(cancellationToken);
					if (!task.IsValidTask())
					{
						return ApplyTaskAsync(task, count, jsonToken, cancellationToken);
					}
				}
				if (_jsonSerializerResult3 == (JsonSerializerResult3)1 && _kind != Kind.ObjectStart && _kind != Kind.ArrayStart)
				{
					task = ApplyCancellationTokenAsync5(cancellationToken);
					if (!task.IsValidTask())
					{
						return ApplyTaskAsyncTask(task, count, jsonToken, cancellationToken);
					}
				}
				task = ApplyJsonTokenAsync(jsonToken, cancellationToken);
				if (!task.IsValidTask())
				{
					break;
				}
				RunAction24();
				continue;
			}
			return BooleanExtensions._task;
		}
		return ApplyTaskAsync2(task, count, cancellationToken);
	}

	public virtual Task ApplyCancellationTokenAsync11(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction6();
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync12(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction8();
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync13(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction11();
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync7(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction2();
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync2(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RemoveEntry(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync3(string value, bool flag, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction9(value, flag);
		return BooleanExtensions._task;
	}

	internal Task UpdateAsyncString(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		_objectModeData._text = value;
		return ApplyJsonTokenAsyncJsonToken(JsonToken.PropertyName, cancellationToken);
	}

	public virtual Task ApplyCancellationTokenAsync8(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction5();
		return BooleanExtensions._task;
	}

	internal async Task ApplyJsonTokenAsync2(JsonToken jsonToken, ObjectMode objectMode, CancellationToken cancellationToken)
	{
		RunAction22();
		await ApplyJsonTokenAsyncJsonToken(jsonToken, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AddEntry(objectMode);
	}

	public virtual Task UpdateAsync7(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction4(value);
		return BooleanExtensions._task;
	}

	internal Task ApplyCancellationTokenAsync15(CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsyncJsonToken(JsonToken.Comment, cancellationToken);
	}

	public virtual Task UpdateAsync8(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction12(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync4(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction7(value);
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync9(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction10();
		return BooleanExtensions._task;
	}

	public Task ApplyJsonTextReaderAsyncJsonTextReader(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ApplyJsonTextReaderAsync2(jsonTextReader, flag: true, cancellationToken);
	}

	public Task ApplyJsonTextReaderAsync2(JsonTextReader jsonTextReader, bool flag, CancellationToken cancellationToken)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		return ApplyJsonTextReaderAsync(jsonTextReader, flag, flag2: true, flag3: true, cancellationToken);
	}

	public Task ApplyJsonTokenAsync3(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync4(jsonToken, null, cancellationToken);
	}

	public Task ApplyJsonTokenAsync4(JsonToken jsonToken, object target, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		switch (jsonToken)
		{
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("token", jsonToken, "Unexpected token type.");
		case JsonToken.None:
			return BooleanExtensions._task;
		case JsonToken.StartObject:
			return ApplyCancellationTokenAsync9(cancellationToken);
		case JsonToken.StartArray:
			return ApplyCancellationTokenAsync8(cancellationToken);
		case JsonToken.StartConstructor:
			ValidationUtils.ArgumentNotNull(target, "value");
			return UpdateAsync4(target.ToString(), cancellationToken);
		case JsonToken.PropertyName:
			ValidationUtils.ArgumentNotNull(target, "value");
			return UpdateAsync2(target.ToString(), cancellationToken);
		case JsonToken.Comment:
			return UpdateAsync7(target?.ToString(), cancellationToken);
		case JsonToken.Raw:
			return UpdateAsync8(target?.ToString(), cancellationToken);
		case JsonToken.Integer:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is BigInteger bigInteger)
			{
				return UpdateAsync6(bigInteger, cancellationToken);
			}
			return UpdateAsync6(Convert.ToInt64(target, CultureInfo.InvariantCulture), cancellationToken);
		case JsonToken.Float:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is decimal value)
			{
				return UpdateAsync6(value, cancellationToken);
			}
			if (target is double value2)
			{
				return UpdateAsync6(value2, cancellationToken);
			}
			if (target is float value3)
			{
				return UpdateAsync6(value3, cancellationToken);
			}
			return UpdateAsync6(Convert.ToDouble(target, CultureInfo.InvariantCulture), cancellationToken);
		case JsonToken.String:
			ValidationUtils.ArgumentNotNull(target, "value");
			return UpdateAsync6(target.ToString(), cancellationToken);
		case JsonToken.Boolean:
			ValidationUtils.ArgumentNotNull(target, "value");
			return UpdateAsync6(Convert.ToBoolean(target, CultureInfo.InvariantCulture), cancellationToken);
		case JsonToken.Null:
			return ApplyCancellationTokenAsync7(cancellationToken);
		case JsonToken.Undefined:
			return ApplyCancellationTokenAsync10(cancellationToken);
		case JsonToken.EndObject:
			return ApplyCancellationTokenAsync13(cancellationToken);
		case JsonToken.EndArray:
			return ApplyCancellationTokenAsync11(cancellationToken);
		case JsonToken.EndConstructor:
			return ApplyCancellationTokenAsync12(cancellationToken);
		case JsonToken.Date:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is DateTimeOffset timestamp)
			{
				return UpdateAsync6(timestamp, cancellationToken);
			}
			return UpdateAsync6(Convert.ToDateTime(target, CultureInfo.InvariantCulture), cancellationToken);
		case JsonToken.Bytes:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is Guid id)
			{
				return UpdateAsync6(id, cancellationToken);
			}
			return UpdateAsync6((byte[])target, cancellationToken);
		}
	}

	internal virtual async Task ApplyJsonTextReaderAsync(JsonTextReader jsonTextReader, bool flag, bool flag2, bool flag3, CancellationToken cancellationToken)
	{
		int num = CalculateValue(jsonTextReader);
		bool flag4;
		do
		{
			if (flag2 && jsonTextReader.GetJsonToken() == JsonToken.StartConstructor && string.Equals(jsonTextReader.Value?.ToString(), "Date", StringComparison.Ordinal))
			{
				await ApplyJsonTextReaderAsync4(jsonTextReader, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (flag3 || jsonTextReader.GetJsonToken() != JsonToken.Comment)
			{
				await ApplyJsonTokenAsync4(jsonTextReader.GetJsonToken(), jsonTextReader.Value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (flag4 = num - 1 < jsonTextReader.CalculateValue() - (JsonTokenHelper.IsValidJsonToken(jsonTextReader.GetJsonToken()) ? 1 : 0) && flag)
			{
				flag4 = await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		while (flag4);
		if (IsValidJsonTextReader(jsonTextReader, flag, num))
		{
			throw PathModel11.CreateTopModel(this, "Unexpected end when reading token.", null);
		}
	}

	internal async Task ApplyJsonTextReaderAsync3(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		int num = CalculateValue(jsonTextReader);
		bool flag;
		do
		{
			if (jsonTextReader.GetJsonToken() == JsonToken.StartConstructor && string.Equals(jsonTextReader.Value?.ToString(), "Date", StringComparison.Ordinal))
			{
				ApplyJsonTextReader4(jsonTextReader);
			}
			else
			{
				ApplyJsonToken2(jsonTextReader.GetJsonToken(), jsonTextReader.Value);
			}
			if (flag = num - 1 < jsonTextReader.CalculateValue() - (JsonTokenHelper.IsValidJsonToken(jsonTextReader.GetJsonToken()) ? 1 : 0))
			{
				flag = await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		while (flag);
		if (num < CalculateValueJsonTextReader(jsonTextReader))
		{
			throw PathModel11.CreateTopModel(this, "Unexpected end when reading token.", null);
		}
	}

	private async Task ApplyJsonTextReaderAsync4(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		if (!(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel11.CreateTopModel(this, "Unexpected end when reading date constructor.", null);
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.Integer)
		{
			throw PathModel11.CreateTopModel(this, "Unexpected token when reading date constructor. Expected Integer, got " + jsonTextReader.GetJsonToken(), null);
		}
		DateTime timestamp = DateTimeExtensions2.CreateDateTime((long)jsonTextReader.Value);
		if (!(await jsonTextReader.IsValidCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel11.CreateTopModel(this, "Unexpected end when reading date constructor.", null);
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.EndConstructor)
		{
			throw PathModel11.CreateTopModel(this, "Unexpected token when reading date constructor. Expected EndConstructor, got " + jsonTextReader.GetJsonToken(), null);
		}
		await UpdateAsync6(timestamp, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual Task UpdateAsync6(bool enabled, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(enabled);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(bool? enabled, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(enabled);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(byte data, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(data);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(byte? data, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(data);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(byte[] bytes, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(bytes);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(char ch, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(ch);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(char? ch, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(ch);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(DateTime timestamp, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timestamp);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(DateTime? timestamp, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timestamp);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(DateTimeOffset timestamp, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timestamp);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(DateTimeOffset? timestamp, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timestamp);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(decimal value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(decimal? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(double value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(double? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(float value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(float? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(Guid id, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(id);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(Guid? id, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(id);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(int value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(int? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(long value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(long? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(object value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(sbyte data, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(data);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(sbyte? data, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(data);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(short value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(short? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(TimeSpan timeout, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timeout);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(TimeSpan? timeout, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(timeout);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(uint value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(uint? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(ulong value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(ulong? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync6(Uri uri, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(uri);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(ushort value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	[CLSCompliant(false)]
	public virtual Task UpdateAsync6(ushort? value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		ApplyDateTime(value);
		return BooleanExtensions._task;
	}

	public virtual Task ApplyCancellationTokenAsync10(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction();
		return BooleanExtensions._task;
	}

	public virtual Task UpdateAsync5(string value, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction3(value);
		return BooleanExtensions._task;
	}

	internal Task ApplyJsonTokenAsync5(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		RunAction22();
		return ApplyJsonTokenAsyncJsonToken(jsonToken, cancellationToken);
	}

	protected Task ApplyJsonTokenAsync6(JsonToken jsonToken, object target, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		switch (jsonToken)
		{
		default:
			throw new ArgumentOutOfRangeException("jsonToken");
		case JsonToken.StartObject:
			return ApplyJsonTokenAsync2(jsonToken, ObjectMode.Object, cancellationToken);
		case JsonToken.StartArray:
			return ApplyJsonTokenAsync2(jsonToken, ObjectMode.Array, cancellationToken);
		case JsonToken.StartConstructor:
			return ApplyJsonTokenAsync2(jsonToken, ObjectMode.Constructor, cancellationToken);
		case JsonToken.PropertyName:
			if (!(target is string value))
			{
				throw new ArgumentException("A name is required when setting property name state.", "target");
			}
			return UpdateAsyncString(value, cancellationToken);
		case JsonToken.Comment:
			return ApplyCancellationTokenAsync15(cancellationToken);
		case JsonToken.Raw:
			return BooleanExtensions._task;
		case JsonToken.EndObject:
			return ApplyObjectModeAsync(ObjectMode.Object, cancellationToken);
		case JsonToken.EndArray:
			return ApplyObjectModeAsync(ObjectMode.Array, cancellationToken);
		case JsonToken.EndConstructor:
			return ApplyObjectModeAsync(ObjectMode.Constructor, cancellationToken);
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			return ApplyJsonTokenAsync5(jsonToken, cancellationToken);
		}
	}

	internal static Task ApplyTopModelAsync(TopModel topModel, EmptyMode emptyMode, object obj2, CancellationToken cancellationToken)
	{
		while (true)
		{
			IConvertible convertible;
			switch (emptyMode)
			{
			default:
				convertible = obj2 as IConvertible;
				if (convertible == null)
				{
					if (obj2 == null)
					{
						return topModel.ApplyCancellationTokenAsync7(cancellationToken);
					}
					throw ResolvePathModel11(topModel, obj2);
				}
				break;
			case EmptyMode.Char:
				return topModel.UpdateAsync6((char)obj2, cancellationToken);
			case EmptyMode.CharNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new char?((char)obj2), cancellationToken);
			case EmptyMode.Boolean:
				return topModel.UpdateAsync6((bool)obj2, cancellationToken);
			case EmptyMode.BooleanNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new bool?((bool)obj2), cancellationToken);
			case EmptyMode.SByte:
				return topModel.UpdateAsync6((sbyte)obj2, cancellationToken);
			case EmptyMode.SByteNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new sbyte?((sbyte)obj2), cancellationToken);
			case EmptyMode.Int16:
				return topModel.UpdateAsync6((short)obj2, cancellationToken);
			case EmptyMode.Int16Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new short?((short)obj2), cancellationToken);
			case EmptyMode.UInt16:
				return topModel.UpdateAsync6((ushort)obj2, cancellationToken);
			case EmptyMode.UInt16Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new ushort?((ushort)obj2), cancellationToken);
			case EmptyMode.Int32:
				return topModel.UpdateAsync6((int)obj2, cancellationToken);
			case EmptyMode.Int32Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new int?((int)obj2), cancellationToken);
			case EmptyMode.Byte:
				return topModel.UpdateAsync6((byte)obj2, cancellationToken);
			case EmptyMode.ByteNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new byte?((byte)obj2), cancellationToken);
			case EmptyMode.UInt32:
				return topModel.UpdateAsync6((uint)obj2, cancellationToken);
			case EmptyMode.UInt32Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new uint?((uint)obj2), cancellationToken);
			case EmptyMode.Int64:
				return topModel.UpdateAsync6((long)obj2, cancellationToken);
			case EmptyMode.Int64Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new long?((long)obj2), cancellationToken);
			case EmptyMode.UInt64:
				return topModel.UpdateAsync6((ulong)obj2, cancellationToken);
			case EmptyMode.UInt64Nullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new ulong?((ulong)obj2), cancellationToken);
			case EmptyMode.Single:
				return topModel.UpdateAsync6((float)obj2, cancellationToken);
			case EmptyMode.SingleNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new float?((float)obj2), cancellationToken);
			case EmptyMode.Double:
				return topModel.UpdateAsync6((double)obj2, cancellationToken);
			case EmptyMode.DoubleNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new double?((double)obj2), cancellationToken);
			case EmptyMode.DateTime:
				return topModel.UpdateAsync6((DateTime)obj2, cancellationToken);
			case EmptyMode.DateTimeNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new DateTime?((DateTime)obj2), cancellationToken);
			case EmptyMode.DateTimeOffset:
				return topModel.UpdateAsync6((DateTimeOffset)obj2, cancellationToken);
			case EmptyMode.DateTimeOffsetNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new DateTimeOffset?((DateTimeOffset)obj2), cancellationToken);
			case EmptyMode.Decimal:
				return topModel.UpdateAsync6((decimal)obj2, cancellationToken);
			case EmptyMode.DecimalNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new decimal?((decimal)obj2), cancellationToken);
			case EmptyMode.Guid:
				return topModel.UpdateAsync6((Guid)obj2, cancellationToken);
			case EmptyMode.GuidNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new Guid?((Guid)obj2), cancellationToken);
			case EmptyMode.TimeSpan:
				return topModel.UpdateAsync6((TimeSpan)obj2, cancellationToken);
			case EmptyMode.TimeSpanNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new TimeSpan?((TimeSpan)obj2), cancellationToken);
			case EmptyMode.BigInteger:
				return topModel.UpdateAsync6((BigInteger)obj2, cancellationToken);
			case EmptyMode.BigIntegerNullable:
				return topModel.UpdateAsync6((obj2 == null) ? null : new BigInteger?((BigInteger)obj2), cancellationToken);
			case EmptyMode.Uri:
				return topModel.UpdateAsync6((Uri)obj2, cancellationToken);
			case EmptyMode.String:
				return topModel.UpdateAsync6((string)obj2, cancellationToken);
			case EmptyMode.Bytes:
				return topModel.UpdateAsync6((byte[])obj2, cancellationToken);
			case EmptyMode.DBNull:
				return topModel.ApplyCancellationTokenAsync7(cancellationToken);
			}
			TryResolve(convertible, out emptyMode, out obj2);
		}
	}

	internal static Kind[][] Compute()
	{
		List<Kind[]> list = _kind__Array2.ToList();
		Kind[] item = _kind__Array2[0];
		Kind[] item2 = _kind__Array2[7];
		ulong[] uInt64Array = EnumUtils.CreateUInt64Entry(typeof(JsonToken)).UInt64Array;
		foreach (ulong num in uInt64Array)
		{
			if (list.Count <= (int)num)
			{
				JsonToken jsonToken = (JsonToken)num;
				if ((uint)(jsonToken - 7) > 5u && (uint)(jsonToken - 16) > 1u)
				{
					list.Add(item);
				}
				else
				{
					list.Add(item2);
				}
			}
		}
		return list.ToArray();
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

	public TopResult GetTopResult()
	{
		switch (_kind)
		{
		default:
			throw PathModel11.CreateTopModel(this, "Invalid state: " + _kind, null);
		case Kind.Start:
			return (TopResult)6;
		case Kind.Property:
			return (TopResult)5;
		case Kind.ObjectStart:
		case Kind.Object:
			return (TopResult)2;
		case Kind.ArrayStart:
		case Kind.Array:
			return (TopResult)3;
		case Kind.ConstructorStart:
		case Kind.Constructor:
			return (TopResult)4;
		case Kind.Closed:
			return (TopResult)1;
		case Kind.Error:
			return (TopResult)0;
		}
	}

	internal string GetText()
	{
		if (_objectModeData._objectMode != 0 && _top != null)
		{
			return ObjectModeData.FormatText(_top, null);
		}
		return string.Empty;
	}

	public JsonSerializerResult3 GetJsonSerializerResult3()
	{
		return _jsonSerializerResult3;
	}

	public void ApplyJsonSerializerResult3(JsonSerializerResult3 jsonSerializerResult3)
	{
		if (jsonSerializerResult3 < (JsonSerializerResult3)0 || jsonSerializerResult3 > (JsonSerializerResult3)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerResult3 = jsonSerializerResult3;
	}

	public JsonSerializerResult2 GetJsonSerializerResult2()
	{
		return _jsonSerializerResult2;
	}

	public void ApplyJsonSerializerResult2(JsonSerializerResult2 jsonSerializerResult2)
	{
		if (jsonSerializerResult2 < (JsonSerializerResult2)0 || jsonSerializerResult2 > (JsonSerializerResult2)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerResult2 = jsonSerializerResult2;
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

	public JsonSerializerResult GetJsonSerializerResult()
	{
		return _jsonSerializerResult;
	}

	public void ApplyJsonSerializerResult(JsonSerializerResult jsonSerializerResult)
	{
		if (jsonSerializerResult < (JsonSerializerResult)0 || jsonSerializerResult > (JsonSerializerResult)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerResult = jsonSerializerResult;
		RunAction16();
	}

	internal virtual void RunAction16()
	{
	}

	public JsonSerializerResult4 GetJsonSerializerResult4()
	{
		return _jsonSerializerResult4;
	}

	public void ApplyJsonSerializerResult4(JsonSerializerResult4 jsonSerializerResult4)
	{
		if (jsonSerializerResult4 < (JsonSerializerResult4)0 || jsonSerializerResult4 > (JsonSerializerResult4)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_jsonSerializerResult4 = jsonSerializerResult4;
	}

	public CultureInfo GetCultureInfo()
	{
		return _cultureInfo ?? CultureInfo.InvariantCulture;
	}

	public void SetCultureInfo(CultureInfo formatProvider)
	{
		_cultureInfo = formatProvider;
	}

	internal void RunAction22()
	{
		if (_objectModeData._isEnabled)
		{
			_objectModeData._count++;
		}
	}

	private void AddEntry(ObjectMode objectMode)
	{
		if (_objectModeData._objectMode != 0)
		{
			if (_top == null)
			{
				_top = new List<ObjectModeData>();
			}
			_top.Add(_objectModeData);
		}
		_objectModeData = new ObjectModeData(objectMode);
	}

	private ObjectMode GetObjectMode()
	{
		ObjectModeData objectModeData = _objectModeData;
		if (_top != null && _top.Count > 0)
		{
			_objectModeData = _top[_top.Count - 1];
			_top.RemoveAt(_top.Count - 1);
		}
		else
		{
			_objectModeData = default(ObjectModeData);
		}
		return objectModeData._objectMode;
	}

	private ObjectMode GetObjectMode2()
	{
		return _objectModeData._objectMode;
	}

	public abstract void RunAction15();

	public virtual void RunAction14()
	{
		if (GetFlag2())
		{
			RunAction23();
		}
	}

	public virtual void RunAction10()
	{
		ApplyJsonToken6(JsonToken.StartObject, ObjectMode.Object);
	}

	public virtual void RunAction11()
	{
		ApplyObjectMode3(ObjectMode.Object);
	}

	public virtual void RunAction5()
	{
		ApplyJsonToken6(JsonToken.StartArray, ObjectMode.Array);
	}

	public virtual void RunAction6()
	{
		ApplyObjectMode3(ObjectMode.Array);
	}

	public virtual void RunAction7(string value)
	{
		ApplyJsonToken6(JsonToken.StartConstructor, ObjectMode.Constructor);
	}

	public virtual void RunAction8()
	{
		ApplyObjectMode3(ObjectMode.Constructor);
	}

	public virtual void RemoveEntry(string value)
	{
		RunActionString(value);
	}

	public virtual void RunAction9(string value, bool flag)
	{
		RemoveEntry(value);
	}

	public virtual void RunAction20()
	{
		ApplyObjectMode(GetObjectMode2());
	}

	public void ApplyJsonTextReader2(JsonTextReader jsonTextReader)
	{
		ApplyJsonTextReader3(jsonTextReader, flag: true);
	}

	public void ApplyJsonTextReader3(JsonTextReader jsonTextReader, bool flag)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		ApplyJsonTextReader(jsonTextReader, flag, flag2: true, flag3: true);
	}

	public void ApplyJsonToken2(JsonToken jsonToken, object target)
	{
		switch (jsonToken)
		{
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("token", jsonToken, "Unexpected token type.");
		case JsonToken.None:
			break;
		case JsonToken.StartObject:
			RunAction10();
			break;
		case JsonToken.StartArray:
			RunAction5();
			break;
		case JsonToken.StartConstructor:
			ValidationUtils.ArgumentNotNull(target, "value");
			RunAction7(target.ToString());
			break;
		case JsonToken.PropertyName:
			ValidationUtils.ArgumentNotNull(target, "value");
			RemoveEntry(target.ToString());
			break;
		case JsonToken.Comment:
			RunAction4(target?.ToString());
			break;
		case JsonToken.Raw:
			RunAction12(target?.ToString());
			break;
		case JsonToken.Integer:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is BigInteger bigInteger)
			{
				ApplyDateTime(bigInteger);
			}
			else
			{
				ApplyDateTime(Convert.ToInt64(target, CultureInfo.InvariantCulture));
			}
			break;
		case JsonToken.Float:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is decimal value)
			{
				ApplyDateTime(value);
			}
			else if (target is double value2)
			{
				ApplyDateTime(value2);
			}
			else if (target is float value3)
			{
				ApplyDateTime(value3);
			}
			else
			{
				ApplyDateTime(Convert.ToDouble(target, CultureInfo.InvariantCulture));
			}
			break;
		case JsonToken.String:
			ApplyDateTime(target?.ToString());
			break;
		case JsonToken.Boolean:
			ValidationUtils.ArgumentNotNull(target, "value");
			ApplyDateTime(Convert.ToBoolean(target, CultureInfo.InvariantCulture));
			break;
		case JsonToken.Null:
			RunAction2();
			break;
		case JsonToken.Undefined:
			RunAction();
			break;
		case JsonToken.EndObject:
			RunAction11();
			break;
		case JsonToken.EndArray:
			RunAction6();
			break;
		case JsonToken.EndConstructor:
			RunAction8();
			break;
		case JsonToken.Date:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is DateTimeOffset timestamp)
			{
				ApplyDateTime(timestamp);
			}
			else
			{
				ApplyDateTime(Convert.ToDateTime(target, CultureInfo.InvariantCulture));
			}
			break;
		case JsonToken.Bytes:
			ValidationUtils.ArgumentNotNull(target, "value");
			if (target is Guid id)
			{
				ApplyDateTime(id);
			}
			else
			{
				ApplyDateTime((byte[])target);
			}
			break;
		}
	}

	public void ApplyJsonToken3(JsonToken jsonToken)
	{
		ApplyJsonToken2(jsonToken, null);
	}

	internal virtual void ApplyJsonTextReader(JsonTextReader jsonTextReader, bool flag, bool flag2, bool flag3)
	{
		int num = CalculateValue(jsonTextReader);
		do
		{
			if (!flag2 || jsonTextReader.GetJsonToken() != JsonToken.StartConstructor || !string.Equals(jsonTextReader.Value?.ToString(), "Date", StringComparison.Ordinal))
			{
				if (flag3 || jsonTextReader.GetJsonToken() != JsonToken.Comment)
				{
					ApplyJsonToken2(jsonTextReader.GetJsonToken(), jsonTextReader.Value);
				}
			}
			else
			{
				ApplyJsonTextReader4(jsonTextReader);
			}
		}
		while (num - 1 < jsonTextReader.CalculateValue() - (JsonTokenHelper.IsValidJsonToken(jsonTextReader.GetJsonToken()) ? 1 : 0) && flag && jsonTextReader.Validate());
		if (IsValidJsonTextReader(jsonTextReader, flag, num))
		{
			throw PathModel11.CreateTopModel(this, "Unexpected end when reading token.", null);
		}
	}

	private bool IsValidJsonTextReader(JsonTextReader jsonTextReader, bool flag, int count2)
	{
		int num = CalculateValueJsonTextReader(jsonTextReader);
		if (count2 >= num)
		{
			if (flag && count2 == num)
			{
				return JsonTokenHelper.IsValidJsonToken2(jsonTextReader.GetJsonToken());
			}
			return false;
		}
		return true;
	}

	private int CalculateValue(JsonTextReader jsonTextReader)
	{
		JsonToken jsonToken = jsonTextReader.GetJsonToken();
		if (jsonToken == JsonToken.None)
		{
			return -1;
		}
		if (!JsonTokenHelper.IsValidJsonToken2(jsonToken))
		{
			return jsonTextReader.CalculateValue() + 1;
		}
		return jsonTextReader.CalculateValue();
	}

	private int CalculateValueJsonTextReader(JsonTextReader jsonTextReader)
	{
		JsonToken jsonToken = jsonTextReader.GetJsonToken();
		if (jsonToken == JsonToken.None)
		{
			return -1;
		}
		if (!JsonTokenHelper.IsValidJsonToken(jsonToken))
		{
			return jsonTextReader.CalculateValue();
		}
		return jsonTextReader.CalculateValue() - 1;
	}

	private void ApplyJsonTextReader4(JsonTextReader jsonTextReader)
	{
		if (!JsonSerializerResultHelper.TryGetValue(jsonTextReader, out var timestamp, out var text))
		{
			throw PathModel11.CreateTopModel(this, text, null);
		}
		ApplyDateTime(timestamp);
	}

	private void ApplyObjectMode(ObjectMode objectMode)
	{
		switch (objectMode)
		{
		default:
			throw PathModel11.CreateTopModel(this, "Unexpected type when writing end: " + objectMode, null);
		case ObjectMode.Object:
			RunAction11();
			break;
		case ObjectMode.Array:
			RunAction6();
			break;
		case ObjectMode.Constructor:
			RunAction8();
			break;
		}
	}

	private void RunAction23()
	{
		while (Top > 0)
		{
			RunAction20();
		}
	}

	private JsonToken ResolveJsonToken(ObjectMode objectMode)
	{
		return objectMode switch
		{
			ObjectMode.Object => JsonToken.EndObject, 
			ObjectMode.Array => JsonToken.EndArray, 
			ObjectMode.Constructor => JsonToken.EndConstructor, 
			_ => throw PathModel11.CreateTopModel(this, "No close token for type: " + objectMode, null), 
		};
	}

	private void ApplyObjectMode2(ObjectMode objectMode)
	{
		int num = CalculateValueObjectMode(objectMode);
		for (int i = 0; i < num; i++)
		{
			JsonToken jsonToken = ResolveJsonToken(GetObjectMode());
			if (_kind == Kind.Property)
			{
				RunAction2();
			}
			if (_jsonSerializerResult3 == (JsonSerializerResult3)1 && _kind != Kind.ObjectStart && _kind != Kind.ArrayStart)
			{
				RunAction17();
			}
			ApplyJsonToken(jsonToken);
			RunAction24();
		}
	}

	private int CalculateValueObjectMode(ObjectMode objectMode)
	{
		int num = 0;
		if (_objectModeData._objectMode == objectMode)
		{
			num = 1;
		}
		else
		{
			int num2 = Top - 2;
			int num3 = num2;
			while (num3 >= 0)
			{
				int index = num2 - num3;
				if (_top[index]._objectMode != objectMode)
				{
					num3--;
					continue;
				}
				num = num3 + 2;
				break;
			}
		}
		if (num == 0)
		{
			throw PathModel11.CreateTopModel(this, "No token to close.", null);
		}
		return num;
	}

	private void RunAction24()
	{
		ObjectMode objectMode = GetObjectMode2();
		switch (objectMode)
		{
		default:
			throw PathModel11.CreateTopModel(this, "Unknown JsonType: " + objectMode, null);
		case ObjectMode.None:
			_kind = Kind.Start;
			break;
		case ObjectMode.Object:
			_kind = Kind.Object;
			break;
		case ObjectMode.Array:
			_kind = Kind.Array;
			break;
		case ObjectMode.Constructor:
			_kind = Kind.Array;
			break;
		}
	}

	protected internal virtual void ApplyJsonToken(JsonToken jsonToken)
	{
	}

	protected virtual void RunAction17()
	{
	}

	protected virtual void RunAction18()
	{
	}

	protected virtual void RunAction19()
	{
	}

	internal void ApplyJsonToken4(JsonToken jsonToken)
	{
		Kind kind = _kind__Array[(int)jsonToken][(int)_kind];
		if (kind == Kind.Error)
		{
			throw PathModel11.CreateTopModel(this, "Token {0} in state {1} would result in an invalid JSON object.".FormatTextString(CultureInfo.InvariantCulture, jsonToken.ToString(), _kind.ToString()), null);
		}
		if ((_kind == Kind.Object || _kind == Kind.Array || _kind == Kind.Constructor) && jsonToken != JsonToken.Comment)
		{
			RunAction18();
		}
		if (_jsonSerializerResult3 == (JsonSerializerResult3)1)
		{
			if (_kind == Kind.Property)
			{
				RunAction19();
			}
			if (_kind == Kind.Array || _kind == Kind.ArrayStart || _kind == Kind.Constructor || _kind == Kind.ConstructorStart || (jsonToken == JsonToken.PropertyName && _kind != 0))
			{
				RunAction17();
			}
		}
		_kind = kind;
	}

	public virtual void RunAction2()
	{
		ApplyJsonToken7(JsonToken.Null);
	}

	public virtual void RunAction()
	{
		ApplyJsonToken7(JsonToken.Undefined);
	}

	public virtual void RunAction13(string value)
	{
		RunAction25();
	}

	public virtual void RunAction12(string value)
	{
		RunAction22();
		ApplyJsonToken4(JsonToken.Undefined);
		RunAction13(value);
	}

	public virtual void ApplyDateTime(string value)
	{
		ApplyJsonToken7(JsonToken.String);
	}

	public virtual void ApplyDateTime(int value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(uint value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	public virtual void ApplyDateTime(long value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(ulong value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	public virtual void ApplyDateTime(float value)
	{
		ApplyJsonToken7(JsonToken.Float);
	}

	public virtual void ApplyDateTime(double value)
	{
		ApplyJsonToken7(JsonToken.Float);
	}

	public virtual void ApplyDateTime(bool enabled)
	{
		ApplyJsonToken7(JsonToken.Boolean);
	}

	public virtual void ApplyDateTime(short value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(ushort value)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	public virtual void ApplyDateTime(char ch)
	{
		ApplyJsonToken7(JsonToken.String);
	}

	public virtual void ApplyDateTime(byte data)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(sbyte data)
	{
		ApplyJsonToken7(JsonToken.Integer);
	}

	public virtual void ApplyDateTime(decimal value)
	{
		ApplyJsonToken7(JsonToken.Float);
	}

	public virtual void ApplyDateTime(DateTime timestamp)
	{
		ApplyJsonToken7(JsonToken.Date);
	}

	public virtual void ApplyDateTime(DateTimeOffset timestamp)
	{
		ApplyJsonToken7(JsonToken.Date);
	}

	public virtual void ApplyDateTime(Guid id)
	{
		ApplyJsonToken7(JsonToken.String);
	}

	public virtual void ApplyDateTime(TimeSpan timeout)
	{
		ApplyJsonToken7(JsonToken.String);
	}

	public virtual void ApplyDateTime(int? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(uint? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(long? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(ulong? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(float? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(double? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(bool? enabled)
	{
		if (!enabled.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(enabled.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(short? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(ushort? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(char? ch)
	{
		if (!ch.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(ch.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(byte? data)
	{
		if (!data.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(data.GetValueOrDefault());
		}
	}

	[CLSCompliant(false)]
	public virtual void ApplyDateTime(sbyte? data)
	{
		if (!data.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(data.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(decimal? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(value.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(DateTime? timestamp)
	{
		if (!timestamp.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(timestamp.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(DateTimeOffset? timestamp)
	{
		if (!timestamp.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(timestamp.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(Guid? id)
	{
		if (!id.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(id.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(TimeSpan? timeout)
	{
		if (!timeout.HasValue)
		{
			RunAction2();
		}
		else
		{
			ApplyDateTime(timeout.GetValueOrDefault());
		}
	}

	public virtual void ApplyDateTime(byte[] bytes)
	{
		if (bytes == null)
		{
			RunAction2();
		}
		else
		{
			ApplyJsonToken7(JsonToken.Bytes);
		}
	}

	public virtual void ApplyDateTime(Uri uri)
	{
		if (uri == null)
		{
			RunAction2();
		}
		else
		{
			ApplyJsonToken7(JsonToken.String);
		}
	}

	public virtual void ApplyDateTime(object value)
	{
		if (value == null)
		{
			RunAction2();
			return;
		}
		if (value is BigInteger)
		{
			throw ResolvePathModel11(this, value);
		}
		ApplyTopModel(this, JToken.ResolveEmptyMode(value.GetType()), value);
	}

	public virtual void RunAction4(string value)
	{
		RunAction27();
	}

	public virtual void RunAction3(string value)
	{
		RunAction26(value);
	}

	void IDisposable.Dispose()
	{
		RunAction21(enabled: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void RunAction21(bool enabled)
	{
		if (_kind != Kind.Closed && enabled)
		{
			RunAction14();
		}
	}

	internal static void ApplyTopModel(TopModel topModel, EmptyMode emptyMode, object obj2)
	{
		while (true)
		{
			IConvertible convertible;
			switch (emptyMode)
			{
			default:
				convertible = obj2 as IConvertible;
				if (convertible == null)
				{
					if (obj2 == null)
					{
						topModel.RunAction2();
						return;
					}
					throw ResolvePathModel11(topModel, obj2);
				}
				break;
			case EmptyMode.Char:
				topModel.ApplyDateTime((char)obj2);
				return;
			case EmptyMode.CharNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new char?((char)obj2));
				return;
			case EmptyMode.Boolean:
				topModel.ApplyDateTime((bool)obj2);
				return;
			case EmptyMode.BooleanNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new bool?((bool)obj2));
				return;
			case EmptyMode.SByte:
				topModel.ApplyDateTime((sbyte)obj2);
				return;
			case EmptyMode.SByteNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new sbyte?((sbyte)obj2));
				return;
			case EmptyMode.Int16:
				topModel.ApplyDateTime((short)obj2);
				return;
			case EmptyMode.Int16Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new short?((short)obj2));
				return;
			case EmptyMode.UInt16:
				topModel.ApplyDateTime((ushort)obj2);
				return;
			case EmptyMode.UInt16Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new ushort?((ushort)obj2));
				return;
			case EmptyMode.Int32:
				topModel.ApplyDateTime((int)obj2);
				return;
			case EmptyMode.Int32Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new int?((int)obj2));
				return;
			case EmptyMode.Byte:
				topModel.ApplyDateTime((byte)obj2);
				return;
			case EmptyMode.ByteNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new byte?((byte)obj2));
				return;
			case EmptyMode.UInt32:
				topModel.ApplyDateTime((uint)obj2);
				return;
			case EmptyMode.UInt32Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new uint?((uint)obj2));
				return;
			case EmptyMode.Int64:
				topModel.ApplyDateTime((long)obj2);
				return;
			case EmptyMode.Int64Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new long?((long)obj2));
				return;
			case EmptyMode.UInt64:
				topModel.ApplyDateTime((ulong)obj2);
				return;
			case EmptyMode.UInt64Nullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new ulong?((ulong)obj2));
				return;
			case EmptyMode.Single:
				topModel.ApplyDateTime((float)obj2);
				return;
			case EmptyMode.SingleNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new float?((float)obj2));
				return;
			case EmptyMode.Double:
				topModel.ApplyDateTime((double)obj2);
				return;
			case EmptyMode.DoubleNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new double?((double)obj2));
				return;
			case EmptyMode.DateTime:
				topModel.ApplyDateTime((DateTime)obj2);
				return;
			case EmptyMode.DateTimeNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new DateTime?((DateTime)obj2));
				return;
			case EmptyMode.DateTimeOffset:
				topModel.ApplyDateTime((DateTimeOffset)obj2);
				return;
			case EmptyMode.DateTimeOffsetNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new DateTimeOffset?((DateTimeOffset)obj2));
				return;
			case EmptyMode.Decimal:
				topModel.ApplyDateTime((decimal)obj2);
				return;
			case EmptyMode.DecimalNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new decimal?((decimal)obj2));
				return;
			case EmptyMode.Guid:
				topModel.ApplyDateTime((Guid)obj2);
				return;
			case EmptyMode.GuidNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new Guid?((Guid)obj2));
				return;
			case EmptyMode.TimeSpan:
				topModel.ApplyDateTime((TimeSpan)obj2);
				return;
			case EmptyMode.TimeSpanNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new TimeSpan?((TimeSpan)obj2));
				return;
			case EmptyMode.BigInteger:
				topModel.ApplyDateTime((BigInteger)obj2);
				return;
			case EmptyMode.BigIntegerNullable:
				topModel.ApplyDateTime((obj2 == null) ? null : new BigInteger?((BigInteger)obj2));
				return;
			case EmptyMode.Uri:
				topModel.ApplyDateTime((Uri)obj2);
				return;
			case EmptyMode.String:
				topModel.ApplyDateTime((string)obj2);
				return;
			case EmptyMode.Bytes:
				topModel.ApplyDateTime((byte[])obj2);
				return;
			case EmptyMode.DBNull:
				topModel.RunAction2();
				return;
			}
			TryResolve(convertible, out emptyMode, out obj2);
		}
	}

	private static void TryResolve(IConvertible convertible, out EmptyMode emptyMode, out object obj2)
	{
		TypeModel2 typeModel = JToken.ResolveTypeModel2(convertible);
		emptyMode = ((typeModel.GetEmptyMode() == EmptyMode.Object) ? EmptyMode.String : typeModel.GetEmptyMode());
		Type conversionType = ((typeModel.GetEmptyMode() == EmptyMode.Object) ? typeof(string) : typeModel.Type);
		obj2 = convertible.ToType(conversionType, CultureInfo.InvariantCulture);
	}

	private static PathModel11 ResolvePathModel11(TopModel topModel, object target)
	{
		return PathModel11.CreateTopModel(topModel, "Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatText(CultureInfo.InvariantCulture, target.GetType()), null);
	}

	protected internal void ApplyJsonToken5(JsonToken jsonToken, object target)
	{
		switch (jsonToken)
		{
		default:
			throw new ArgumentOutOfRangeException("jsonToken");
		case JsonToken.StartObject:
			ApplyJsonToken6(jsonToken, ObjectMode.Object);
			break;
		case JsonToken.StartArray:
			ApplyJsonToken6(jsonToken, ObjectMode.Array);
			break;
		case JsonToken.StartConstructor:
			ApplyJsonToken6(jsonToken, ObjectMode.Constructor);
			break;
		case JsonToken.PropertyName:
			if (!(target is string value))
			{
				throw new ArgumentException("A name is required when setting property name state.", "target");
			}
			RunActionString(value);
			break;
		case JsonToken.Comment:
			RunAction27();
			break;
		case JsonToken.Raw:
			RunAction25();
			break;
		case JsonToken.EndObject:
			ApplyObjectMode3(ObjectMode.Object);
			break;
		case JsonToken.EndArray:
			ApplyObjectMode3(ObjectMode.Array);
			break;
		case JsonToken.EndConstructor:
			ApplyObjectMode3(ObjectMode.Constructor);
			break;
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			ApplyJsonToken7(jsonToken);
			break;
		}
	}

	internal void ApplyObjectMode3(ObjectMode objectMode)
	{
		ApplyObjectMode2(objectMode);
	}

	internal void RunActionString(string value)
	{
		_objectModeData._text = value;
		ApplyJsonToken4(JsonToken.PropertyName);
	}

	internal void RunAction25()
	{
	}

	internal void ApplyJsonToken6(JsonToken jsonToken, ObjectMode objectMode)
	{
		RunAction22();
		ApplyJsonToken4(jsonToken);
		AddEntry(objectMode);
	}

	internal void ApplyJsonToken7(JsonToken jsonToken)
	{
		RunAction22();
		ApplyJsonToken4(jsonToken);
	}

	internal void RunAction26(string value)
	{
		if (value != null && !StringUtils.IsWhitespace(value))
		{
			throw PathModel11.CreateTopModel(this, "Only white space characters should be used.", null);
		}
	}

	internal void RunAction27()
	{
		ApplyJsonToken4(JsonToken.Comment);
	}

	private async Task ApplyTaskAsync(Task task, int count, JsonToken jsonToken, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		if (_jsonSerializerResult3 == (JsonSerializerResult3)1 && _kind != Kind.ObjectStart && _kind != Kind.ArrayStart)
		{
			await ApplyCancellationTokenAsync5(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		await ApplyJsonTokenAsync(jsonToken, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		RunAction24();
		await UpdateAsyncInt32(count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ApplyTaskAsyncTask(Task task, int count, JsonToken jsonToken, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await ApplyJsonTokenAsync(jsonToken, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		RunAction24();
		await UpdateAsyncInt32(count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ApplyTaskAsync2(Task task, int count, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		RunAction24();
		await UpdateAsyncInt32(count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task UpdateAsyncInt32(int value, CancellationToken cancellationToken)
	{
		while (value-- > 0)
		{
			JsonToken jsonToken = ResolveJsonToken(GetObjectMode());
			if (_kind == Kind.Property)
			{
				await ApplyCancellationTokenAsync7(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (_jsonSerializerResult3 == (JsonSerializerResult3)1 && _kind != Kind.ObjectStart && _kind != Kind.ArrayStart)
			{
				await ApplyCancellationTokenAsync5(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			await ApplyJsonTokenAsync(jsonToken, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			RunAction24();
		}
	}
}
