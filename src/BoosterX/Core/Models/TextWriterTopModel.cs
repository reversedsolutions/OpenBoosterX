using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class TextWriterTopModel : TopModel
{
	private readonly bool _isEnabled;

	private readonly TextWriter _writer;

	private CharManager _charManager;

	private char _char2;

	private int _number;

	private char __char;

	private bool _flag;

	private bool[] _booleanArray;

	private char[] _chars;

	private BoosterX.Core.IBoosterXService8<char> __value;

	private char[] _chars2;

	public BoosterX.Core.IBoosterXService8<char> _value
	{
		get
		{
			return __value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			__value = value;
		}
	}

	public TextWriterTopModel(TextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		_writer = writer;
		__char = '"';
		_flag = true;
		_char2 = ' ';
		_number = 2;
		RunAction23();
		_isEnabled = GetType() == typeof(TextWriterTopModel);
	}

	public override Task ApplyCancellationTokenAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync(cancellationToken);
		}
		return ApplyCancellationTokenAsyncCancellationToken(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		return cancellationToken.ApplyCancellationTokenAsync() ?? _writer.FlushAsync();
	}

	protected internal override Task ApplyCancellationTokenAsync2(CancellationToken cancellationToken)
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync2(cancellationToken);
		}
		return ApplyCancellationTokenAsync14(cancellationToken);
	}

	internal new Task ApplyCancellationTokenAsync14(CancellationToken cancellationToken)
	{
		return _writer.ApplyTextWriterAsync(',', cancellationToken);
	}

	protected internal override Task ApplyJsonTokenAsync(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		if (!_isEnabled)
		{
			return base.ApplyJsonTokenAsync(jsonToken, cancellationToken);
		}
		return ApplyJsonTokenAsyncJsonToken(jsonToken, cancellationToken);
	}

	internal new Task ApplyJsonTokenAsyncJsonToken(JsonToken jsonToken, CancellationToken cancellationToken)
	{
		return jsonToken switch
		{
			JsonToken.EndObject => _writer.ApplyTextWriterAsync('}', cancellationToken),
			JsonToken.EndArray => _writer.ApplyTextWriterAsync(']', cancellationToken),
			JsonToken.EndConstructor => _writer.ApplyTextWriterAsync(')', cancellationToken),
			_ => throw PathModel11.CreateTopModel(this, "Invalid JsonToken: " + jsonToken, null),
		};
	}

	public override Task ApplyCancellationTokenAsync3(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync3(cancellationToken);
		}
		return ApplyCancellationTokenAsync15(cancellationToken);
	}

	internal new async Task ApplyCancellationTokenAsync15(CancellationToken cancellationToken)
	{
		if (base.Top == 0)
		{
			cancellationToken.ThrowIfCancellationRequested();
		}
		while (base.Top > 0)
		{
			await ApplyCancellationTokenAsync4(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		await UpdateAsync9().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task UpdateAsync9()
	{
		if (_chars != null)
		{
			CharHelper.ApplyBoosterXService8(__value, _chars);
			_chars = null;
		}
		if (base.GetFlag() && _writer != null)
		{
			await _writer.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
			_writer.Close();
		}
	}

	public override Task ApplyCancellationTokenAsync4(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync4(cancellationToken);
		}
		return base.ApplyCancellationTokenAsync14(cancellationToken);
	}

	protected internal override Task ApplyCancellationTokenAsync5(CancellationToken cancellationToken)
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync5(cancellationToken);
		}
		return ApplyCancellationTokenAsync16(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync16(CancellationToken cancellationToken)
	{
		int num = base.Top * _number;
		int num2 = CalculateValue();
		if (num <= 12)
		{
			return _writer.ApplyTextWriterAsync2(_chars2, 0, num2 + num, cancellationToken);
		}
		return UpdateAsyncInt32(num, num2, cancellationToken);
	}

	private async Task UpdateAsyncInt32(int value, int count, CancellationToken cancellationToken)
	{
		await _writer.ApplyTextWriterAsync2(_chars2, 0, count + Math.Min(value, 12), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		while (true)
		{
			int num;
			value = (num = value - 12);
			if (num <= 0)
			{
				break;
			}
			await _writer.ApplyTextWriterAsync2(_chars2, count, Math.Min(value, 12), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private Task ApplyJsonTokenAsync2(JsonToken jsonToken, string text, CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync5(jsonToken, cancellationToken);
		if (task.IsValidTask())
		{
			return _writer.ApplyTextWriterAsyncTextWriter(text, cancellationToken);
		}
		return ApplyTaskAsync(task, text, cancellationToken);
	}

	private async Task ApplyTaskAsync(Task task, string text, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected internal override Task ApplyCancellationTokenAsync6(CancellationToken cancellationToken)
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync6(cancellationToken);
		}
		return ApplyCancellationTokenAsync17(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync17(CancellationToken cancellationToken)
	{
		return _writer.ApplyTextWriterAsync(' ', cancellationToken);
	}

	public override Task UpdateAsync(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync(value, cancellationToken);
		}
		return UpdateAsyncString(value, cancellationToken);
	}

	internal new Task UpdateAsyncString(string value, CancellationToken cancellationToken)
	{
		return _writer.ApplyTextWriterAsyncTextWriter(value, cancellationToken);
	}

	public override Task ApplyCancellationTokenAsync7(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync7(cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync18(CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Null, JsonConvert.Name3, cancellationToken);
	}

	private Task ApplyUInt64Async(ulong value, bool flag, CancellationToken cancellationToken)
	{
		if (value <= 9L && !flag)
		{
			return _writer.ApplyTextWriterAsync((char)(48L + value), cancellationToken);
		}
		int count = CalculateValueUInt64(value, flag);
		return _writer.ApplyTextWriterAsync2(_chars, 0, count, cancellationToken);
	}

	private Task ApplyUInt64AsyncUInt64(ulong value, bool flag, CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync5(JsonToken.Integer, cancellationToken);
		if (task.IsValidTask())
		{
			return ApplyUInt64Async(value, flag, cancellationToken);
		}
		return ApplyTaskAsyncTask(task, value, flag, cancellationToken);
	}

	private async Task ApplyTaskAsyncTask(Task task, ulong count, bool flag2, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await ApplyUInt64Async(count, flag2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal Task ApplyInt64Async(long value, CancellationToken cancellationToken)
	{
		bool flag;
		if (flag = value < 0L)
		{
			value = -value;
		}
		return ApplyUInt64AsyncUInt64((ulong)value, flag, cancellationToken);
	}

	internal Task ApplyUInt64Async2(ulong value, CancellationToken cancellationToken)
	{
		return ApplyUInt64AsyncUInt64(value, flag: false, cancellationToken);
	}

	private Task UpdateAsync10(string value, bool flag, CancellationToken cancellationToken)
	{
		return JsonSerializerResultHelper.ApplyTextWriterAsync(_writer, value, __char, flag, _booleanArray, GetJsonSerializerResult(), this, _chars, cancellationToken);
	}

	public override Task UpdateAsync2(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync2(value, cancellationToken);
		}
		return UpdateAsync11(value, cancellationToken);
	}

	internal Task UpdateAsync11(string value, CancellationToken cancellationToken)
	{
		Task task = base.UpdateAsyncString(value, cancellationToken);
		if (!task.IsValidTask())
		{
			return ApplyTaskAsync2(task, value, cancellationToken);
		}
		task = UpdateAsync10(value, _flag, cancellationToken);
		if (task.IsValidTask())
		{
			return _writer.ApplyTextWriterAsync(':', cancellationToken);
		}
		return JsonSerializerResultHelper.ApplyTaskAsyncTask(task, _writer, ':', cancellationToken);
	}

	private async Task ApplyTaskAsync2(Task task, string text, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsync10(text, _flag, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync(':').ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync3(string value, bool flag, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync3(value, flag, cancellationToken);
		}
		return UpdateAsync12(value, flag, cancellationToken);
	}

	internal async Task UpdateAsync12(string value, bool flag, CancellationToken cancellationToken)
	{
		await base.UpdateAsyncString(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (flag)
		{
			await UpdateAsync10(value, _flag, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			if (_flag)
			{
				await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
			}
			await _writer.ApplyTextWriterAsyncTextWriter(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (_flag)
			{
				await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		await _writer.WriteAsync(':').ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task ApplyCancellationTokenAsync8(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync8(cancellationToken);
		}
		return ApplyCancellationTokenAsync19(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync19(CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync2(JsonToken.StartArray, ObjectMode.Array, cancellationToken);
		if (task.IsValidTask())
		{
			return _writer.ApplyTextWriterAsync('[', cancellationToken);
		}
		return ApplyTaskAsync3(task, cancellationToken);
	}

	internal async Task ApplyTaskAsync3(Task task, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsync('[', cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task ApplyCancellationTokenAsync9(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync9(cancellationToken);
		}
		return ApplyCancellationTokenAsync20(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync20(CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync2(JsonToken.StartObject, ObjectMode.Object, cancellationToken);
		if (task.IsValidTask())
		{
			return _writer.ApplyTextWriterAsync('{', cancellationToken);
		}
		return ApplyTaskAsync4(task, cancellationToken);
	}

	internal async Task ApplyTaskAsync4(Task task, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsync('{', cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync4(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync4(value, cancellationToken);
		}
		return UpdateAsync13(value, cancellationToken);
	}

	internal async Task UpdateAsync13(string value, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync2(JsonToken.StartConstructor, ObjectMode.Constructor, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter("new ", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync('(').ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task ApplyCancellationTokenAsync10(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync10(cancellationToken);
		}
		return ApplyCancellationTokenAsync21(cancellationToken);
	}

	internal Task ApplyCancellationTokenAsync21(CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync5(JsonToken.Undefined, cancellationToken);
		if (task.IsValidTask())
		{
			return _writer.ApplyTextWriterAsyncTextWriter(JsonConvert.Name4, cancellationToken);
		}
		return ApplyTaskAsync5(task, cancellationToken);
	}

	private async Task ApplyTaskAsync5(Task task, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(JsonConvert.Name4, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync5(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync5(value, cancellationToken);
		}
		return UpdateAsync14(value, cancellationToken);
	}

	internal Task UpdateAsync14(string value, CancellationToken cancellationToken)
	{
		RunAction26(value);
		return _writer.ApplyTextWriterAsyncTextWriter(value, cancellationToken);
	}

	public override Task UpdateAsync6(bool enabled, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(enabled, cancellationToken);
		}
		return UpdateAsyncBoolean(enabled, cancellationToken);
	}

	internal Task UpdateAsyncBoolean(bool enabled, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Boolean, JsonConvert.FormatTextBoolean(enabled), cancellationToken);
	}

	public override Task UpdateAsync6(bool? enabled, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(enabled, cancellationToken);
		}
		return UpdateAsync15(enabled, cancellationToken);
	}

	internal Task UpdateAsync15(bool? enabled, CancellationToken cancellationToken)
	{
		if (enabled.HasValue)
		{
			return UpdateAsyncBoolean(enabled.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(byte data, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(data, cancellationToken);
		}
		return ApplyInt64Async(data, cancellationToken);
	}

	public override Task UpdateAsync6(byte? data, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(data, cancellationToken);
		}
		return ApplyByteAsync(data, cancellationToken);
	}

	internal Task ApplyByteAsync(byte? data, CancellationToken cancellationToken)
	{
		if (data.HasValue)
		{
			return ApplyInt64Async(data.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(byte[] bytes, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(bytes, cancellationToken);
		}
		if (bytes != null)
		{
			return ApplyByteAsyncByte(bytes, cancellationToken);
		}
		return ApplyCancellationTokenAsync7(cancellationToken);
	}

	internal async Task ApplyByteAsyncByte(byte[] bytes, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync5(JsonToken.Bytes, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
		await CreateCharManager().ApplyByteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await CreateCharManager().ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync6(char ch, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(ch, cancellationToken);
		}
		return ApplyCharAsync(ch, cancellationToken);
	}

	internal Task ApplyCharAsync(char ch, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.String, JsonConvert.FormatTextChar(ch), cancellationToken);
	}

	public override Task UpdateAsync6(char? ch, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(ch, cancellationToken);
		}
		return ApplyCharAsyncChar(ch, cancellationToken);
	}

	internal Task ApplyCharAsyncChar(char? ch, CancellationToken cancellationToken)
	{
		if (ch.HasValue)
		{
			return ApplyCharAsync(ch.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(DateTime timestamp, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timestamp, cancellationToken);
		}
		return ApplyDateTimeAsync(timestamp, cancellationToken);
	}

	internal async Task ApplyDateTimeAsync(DateTime timestamp, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync5(JsonToken.Date, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
		if (StringUtils.Validate(base.Name))
		{
			int count = CalculateValueDateTime(timestamp);
			await _writer.ApplyTextWriterAsync2(_chars, 0, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
			await _writer.ApplyTextWriterAsyncTextWriter(timestamp.ToString(base.Name, GetCultureInfo()), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override Task UpdateAsync6(DateTime? timestamp, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timestamp, cancellationToken);
		}
		return ApplyDateTimeAsyncDateTime(timestamp, cancellationToken);
	}

	internal Task ApplyDateTimeAsyncDateTime(DateTime? timestamp, CancellationToken cancellationToken)
	{
		if (timestamp.HasValue)
		{
			return ApplyDateTimeAsync(timestamp.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(DateTimeOffset timestamp, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timestamp, cancellationToken);
		}
		return ApplyDateTimeOffsetAsync(timestamp, cancellationToken);
	}

	internal async Task ApplyDateTimeOffsetAsync(DateTimeOffset timestamp, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync5(JsonToken.Date, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (StringUtils.Validate(base.Name))
		{
			int count = CalculateValueDateTimeOffset(timestamp);
			await _writer.ApplyTextWriterAsync2(_chars, 0, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
			await _writer.ApplyTextWriterAsyncTextWriter(timestamp.ToString(base.Name, GetCultureInfo()), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override Task UpdateAsync6(DateTimeOffset? timestamp, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timestamp, cancellationToken);
		}
		return ApplyDateTimeOffsetAsyncDateTimeOffset(timestamp, cancellationToken);
	}

	internal Task ApplyDateTimeOffsetAsyncDateTimeOffset(DateTimeOffset? timestamp, CancellationToken cancellationToken)
	{
		if (timestamp.HasValue)
		{
			return ApplyDateTimeOffsetAsync(timestamp.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(decimal value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyDecimalAsync(value, cancellationToken);
	}

	internal Task ApplyDecimalAsync(decimal value, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Float, JsonConvert.FormatTextDecimal(value), cancellationToken);
	}

	public override Task UpdateAsync6(decimal? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyDecimalAsyncDecimal(value, cancellationToken);
	}

	internal Task ApplyDecimalAsyncDecimal(decimal? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyDecimalAsync(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(double value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyDoubleAsync(value, flag: false, cancellationToken);
	}

	internal Task ApplyDoubleAsync(double value, bool flag, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Float, JsonConvert.FormatText5(value, GetJsonSerializerResult4(), GetChar(), flag), cancellationToken);
	}

	public override Task UpdateAsync6(double? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		if (!value.HasValue)
		{
			return ApplyCancellationTokenAsync7(cancellationToken);
		}
		return ApplyDoubleAsync(value.GetValueOrDefault(), flag: true, cancellationToken);
	}

	public override Task UpdateAsync6(float value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplySingleAsync(value, flag: false, cancellationToken);
	}

	internal Task ApplySingleAsync(float value, bool flag, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Float, JsonConvert.FormatText3(value, GetJsonSerializerResult4(), GetChar(), flag), cancellationToken);
	}

	public override Task UpdateAsync6(float? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		if (!value.HasValue)
		{
			return ApplyCancellationTokenAsync7(cancellationToken);
		}
		return ApplySingleAsync(value.GetValueOrDefault(), flag: true, cancellationToken);
	}

	public override Task UpdateAsync6(Guid id, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(id, cancellationToken);
		}
		return ApplyGuidAsync(id, cancellationToken);
	}

	internal async Task ApplyGuidAsync(Guid id, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync5(JsonToken.String, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(id.ToString("D", CultureInfo.InvariantCulture), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.WriteAsync(__char).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync6(Guid? id, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(id, cancellationToken);
		}
		return ApplyGuidAsyncGuid(id, cancellationToken);
	}

	internal Task ApplyGuidAsyncGuid(Guid? id, CancellationToken cancellationToken)
	{
		if (id.HasValue)
		{
			return ApplyGuidAsync(id.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(int value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64Async(value, cancellationToken);
	}

	public override Task UpdateAsync6(int? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return UpdateAsync16(value, cancellationToken);
	}

	internal Task UpdateAsync16(int? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyInt64Async(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(long value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64Async(value, cancellationToken);
	}

	public override Task UpdateAsync6(long? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64AsyncInt64(value, cancellationToken);
	}

	internal Task ApplyInt64AsyncInt64(long? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyInt64Async(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	internal Task ApplyBigIntegerAsync(BigInteger bigInteger, CancellationToken cancellationToken)
	{
		return ApplyJsonTokenAsync2(JsonToken.Integer, bigInteger.ToString(CultureInfo.InvariantCulture), cancellationToken);
	}

	public override Task UpdateAsync6(object value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (_isEnabled)
		{
			if (value == null)
			{
				return ApplyCancellationTokenAsync7(cancellationToken);
			}
			if (value is BigInteger bigInteger)
			{
				return ApplyBigIntegerAsync(bigInteger, cancellationToken);
			}
			return TopModel.ApplyTopModelAsync(this, JToken.ResolveEmptyMode(value.GetType()), value, cancellationToken);
		}
		return base.UpdateAsync6(value, cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(sbyte data, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(data, cancellationToken);
		}
		return ApplyInt64Async(data, cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(sbyte? data, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(data, cancellationToken);
		}
		return ApplySByteAsync(data, cancellationToken);
	}

	internal Task ApplySByteAsync(sbyte? data, CancellationToken cancellationToken)
	{
		if (data.HasValue)
		{
			return ApplyInt64Async(data.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(short value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64Async(value, cancellationToken);
	}

	public override Task UpdateAsync6(short? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt16Async(value, cancellationToken);
	}

	internal Task ApplyInt16Async(short? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyInt64Async(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return UpdateAsync17(value, cancellationToken);
	}

	internal Task UpdateAsync17(string value, CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync5(JsonToken.String, cancellationToken);
		if (task.IsValidTask())
		{
			if (value != null)
			{
				return UpdateAsync10(value, flag: true, cancellationToken);
			}
			return _writer.ApplyTextWriterAsyncTextWriter(JsonConvert.Name3, cancellationToken);
		}
		return ApplyTaskAsync6(task, value, cancellationToken);
	}

	private async Task ApplyTaskAsync6(Task task, string text, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await ((text == null) ? _writer.ApplyTextWriterAsyncTextWriter(JsonConvert.Name3, cancellationToken) : UpdateAsync10(text, flag: true, cancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync6(TimeSpan timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timeout, cancellationToken);
		}
		return ApplyTimeSpanAsync(timeout, cancellationToken);
	}

	internal async Task ApplyTimeSpanAsync(TimeSpan timeout, CancellationToken cancellationToken)
	{
		await ApplyJsonTokenAsync5(JsonToken.String, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsync(__char, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(timeout.ToString(null, CultureInfo.InvariantCulture), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsync(__char, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task UpdateAsync6(TimeSpan? timeout, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(timeout, cancellationToken);
		}
		return ApplyTimeSpanAsyncTimeSpan(timeout, cancellationToken);
	}

	internal Task ApplyTimeSpanAsyncTimeSpan(TimeSpan? timeout, CancellationToken cancellationToken)
	{
		if (timeout.HasValue)
		{
			return ApplyTimeSpanAsync(timeout.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(uint value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64Async(value, cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(uint? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyUInt32Async(value, cancellationToken);
	}

	internal Task ApplyUInt32Async(uint? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyInt64Async(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(ulong value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyUInt64Async2(value, cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(ulong? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyUInt64Async3(value, cancellationToken);
	}

	internal Task ApplyUInt64Async3(ulong? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyUInt64Async2(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync6(Uri uri, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(uri, cancellationToken);
		}
		if (!(uri == null))
		{
			return ApplyUriAsync(uri, cancellationToken);
		}
		return ApplyCancellationTokenAsync7(cancellationToken);
	}

	internal Task ApplyUriAsync(Uri uri, CancellationToken cancellationToken)
	{
		Task task = ApplyJsonTokenAsync5(JsonToken.String, cancellationToken);
		if (task.IsValidTask())
		{
			return UpdateAsync10(uri.OriginalString, flag: true, cancellationToken);
		}
		return ApplyTaskAsync7(task, uri, cancellationToken);
	}

	internal async Task ApplyTaskAsync7(Task task, Uri uri, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsync10(uri.OriginalString, flag: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(ushort value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyInt64Async(value, cancellationToken);
	}

	[CLSCompliant(false)]
	public override Task UpdateAsync6(ushort? value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync6(value, cancellationToken);
		}
		return ApplyUInt16Async(value, cancellationToken);
	}

	internal Task ApplyUInt16Async(ushort? value, CancellationToken cancellationToken)
	{
		if (value.HasValue)
		{
			return ApplyInt64Async(value.GetValueOrDefault(), cancellationToken);
		}
		return ApplyCancellationTokenAsync18(cancellationToken);
	}

	public override Task UpdateAsync7(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync7(value, cancellationToken);
		}
		return UpdateAsync18(value, cancellationToken);
	}

	internal async Task UpdateAsync18(string value, CancellationToken cancellationToken)
	{
		await base.ApplyCancellationTokenAsync15(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter("/*", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter(value ?? string.Empty, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _writer.ApplyTextWriterAsyncTextWriter("*/", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override Task ApplyCancellationTokenAsync11(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync11(cancellationToken);
		}
		return ApplyObjectModeAsync(ObjectMode.Array, cancellationToken);
	}

	public override Task ApplyCancellationTokenAsync12(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync12(cancellationToken);
		}
		return ApplyObjectModeAsync(ObjectMode.Constructor, cancellationToken);
	}

	public override Task ApplyCancellationTokenAsync13(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.ApplyCancellationTokenAsync13(cancellationToken);
		}
		return ApplyObjectModeAsync(ObjectMode.Object, cancellationToken);
	}

	public override Task UpdateAsync8(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_isEnabled)
		{
			return base.UpdateAsync8(value, cancellationToken);
		}
		return UpdateAsync19(value, cancellationToken);
	}

	internal Task UpdateAsync19(string value, CancellationToken cancellationToken)
	{
		base.RunAction22();
		Task task = base.ApplyJsonTokenAsyncJsonToken(JsonToken.Undefined, cancellationToken);
		if (task.IsValidTask())
		{
			return UpdateAsync(value, cancellationToken);
		}
		return ApplyTaskAsync8(task, value, cancellationToken);
	}

	private async Task ApplyTaskAsync8(Task task, string text, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsync(text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal char[] ResolveChar(int value, int count)
	{
		if (value < 35)
		{
			value = 35;
		}
		char[] chars = _chars;
		if (chars == null)
		{
			return _chars = CharHelper.ResolveChar(__value, value);
		}
		if (chars.Length >= value)
		{
			return chars;
		}
		char[] array = CharHelper.ResolveChar(__value, value);
		if (count != 0)
		{
			Array.Copy(chars, array, count);
		}
		CharHelper.ApplyBoosterXService8(__value, chars);
		_chars = array;
		return array;
	}

	private CharManager CreateCharManager()
	{
		if (_charManager == null)
		{
			_charManager = new CharManager(_writer);
		}
		return _charManager;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void RunActionInt32(int value)
	{
		if (value < 0)
		{
			throw new ArgumentException("Indentation value must be greater than 0.");
		}
		_number = value;
	}

	public char GetChar()
	{
		return __char;
	}

	public void ApplyChar(char ch)
	{
		if (ch != '"' && ch != '\'')
		{
			throw new ArgumentException("Invalid JavaScript string quote character. Valid quote characters are ' and \".");
		}
		__char = ch;
		RunAction23();
	}

	public char GetChar2()
	{
		return _char2;
	}

	public void ApplyChar2(char ch)
	{
		if (ch != _char2)
		{
			_char2 = ch;
			_chars2 = null;
		}
	}

	public new bool GetFlag()
	{
		return _flag;
	}

	public new void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public override void RunAction15()
	{
		_writer.Flush();
	}

	public override void RunAction14()
	{
		base.RunAction14();
		RunAction22();
	}

	private new void RunAction22()
	{
		if (_chars != null)
		{
			CharHelper.ApplyBoosterXService8(__value, _chars);
			_chars = null;
		}
		if (base.GetFlag())
		{
			_writer?.Close();
		}
	}

	public override void RunAction10()
	{
		ApplyJsonToken6(JsonToken.StartObject, ObjectMode.Object);
		_writer.Write('{');
	}

	public override void RunAction5()
	{
		ApplyJsonToken6(JsonToken.StartArray, ObjectMode.Array);
		_writer.Write('[');
	}

	public override void RunAction7(string value)
	{
		ApplyJsonToken6(JsonToken.StartConstructor, ObjectMode.Constructor);
		_writer.Write("new ");
		_writer.Write(value);
		_writer.Write('(');
	}

	protected internal override void ApplyJsonToken(JsonToken jsonToken)
	{
		switch (jsonToken)
		{
		default:
			throw PathModel11.CreateTopModel(this, "Invalid JsonToken: " + jsonToken, null);
		case JsonToken.EndObject:
			_writer.Write('}');
			break;
		case JsonToken.EndArray:
			_writer.Write(']');
			break;
		case JsonToken.EndConstructor:
			_writer.Write(')');
			break;
		}
	}

	public override void RemoveEntry(string value)
	{
		RunActionString(value);
		RunAction24(value, _flag);
		_writer.Write(':');
	}

	public override void RunAction9(string value, bool flag)
	{
		RunActionString(value);
		if (flag)
		{
			RunAction24(value, _flag);
		}
		else
		{
			if (_flag)
			{
				_writer.Write(__char);
			}
			_writer.Write(value);
			if (_flag)
			{
				_writer.Write(__char);
			}
		}
		_writer.Write(':');
	}

	internal override void RunAction16()
	{
		RunAction23();
	}

	private void RunAction23()
	{
		_booleanArray = JsonSerializerResultHelper.ResolveBoolean(GetJsonSerializerResult(), __char);
	}

	protected override void RunAction17()
	{
		int num = base.Top * _number;
		int num2 = CalculateValue();
		_writer.Write(_chars2, 0, num2 + Math.Min(num, 12));
		while ((num -= 12) > 0)
		{
			_writer.Write(_chars2, num2, Math.Min(num, 12));
		}
	}

	private int CalculateValue()
	{
		string newLine = _writer.NewLine;
		int length = newLine.Length;
		bool flag;
		if (flag = _chars2 != null && _chars2.Length == 12 + length)
		{
			for (int i = 0; i != length; i++)
			{
				if (newLine[i] != _chars2[i])
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			_chars2 = (newLine + new string(_char2, 12)).ToCharArray();
		}
		return length;
	}

	protected override void RunAction18()
	{
		_writer.Write(',');
	}

	protected override void RunAction19()
	{
		_writer.Write(' ');
	}

	private void RunActionString(string value, JsonToken jsonToken)
	{
		_writer.Write(value);
	}

	public override void ApplyDateTime(object value)
	{
		if (value is BigInteger bigInteger)
		{
			ApplyJsonToken7(JsonToken.Integer);
			RunActionString(bigInteger.ToString(CultureInfo.InvariantCulture), JsonToken.String);
		}
		else
		{
			base.ApplyDateTime(value);
		}
	}

	public override void RunAction2()
	{
		ApplyJsonToken7(JsonToken.Null);
		RunActionString(JsonConvert.Name3, JsonToken.Null);
	}

	public override void RunAction()
	{
		ApplyJsonToken7(JsonToken.Undefined);
		RunActionString(JsonConvert.Name4, JsonToken.Undefined);
	}

	public override void RunAction13(string value)
	{
		base.RunAction25();
		_writer.Write(value);
	}

	public override void ApplyDateTime(string value)
	{
		ApplyJsonToken7(JsonToken.String);
		if (value == null)
		{
			RunActionString(JsonConvert.Name3, JsonToken.Null);
		}
		else
		{
			RunAction24(value, flag: true);
		}
	}

	private void RunAction24(string value, bool flag)
	{
		RunAction25();
		JsonSerializerResultHelper.ApplyTextWriter(_writer, value, __char, flag, _booleanArray, GetJsonSerializerResult(), __value, ref _chars);
	}

	public override void ApplyDateTime(int value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		RunAction26(value);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(uint value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		ApplyInt64(value);
	}

	public override void ApplyDateTime(long value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		ApplyInt64(value);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ulong value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		ApplyUInt64(value, flag: false);
	}

	public override void ApplyDateTime(float value)
	{
		ApplyJsonToken7(JsonToken.Float);
		RunActionString(JsonConvert.FormatText3(value, GetJsonSerializerResult4(), GetChar(), flag3: false), JsonToken.Float);
	}

	public override void ApplyDateTime(float? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
			return;
		}
		ApplyJsonToken7(JsonToken.Float);
		RunActionString(JsonConvert.FormatText3(value.GetValueOrDefault(), GetJsonSerializerResult4(), GetChar(), flag3: true), JsonToken.Float);
	}

	public override void ApplyDateTime(double value)
	{
		ApplyJsonToken7(JsonToken.Float);
		RunActionString(JsonConvert.FormatText5(value, GetJsonSerializerResult4(), GetChar(), flag3: false), JsonToken.Float);
	}

	public override void ApplyDateTime(double? value)
	{
		if (!value.HasValue)
		{
			RunAction2();
			return;
		}
		ApplyJsonToken7(JsonToken.Float);
		RunActionString(JsonConvert.FormatText5(value.GetValueOrDefault(), GetJsonSerializerResult4(), GetChar(), flag3: true), JsonToken.Float);
	}

	public override void ApplyDateTime(bool enabled)
	{
		ApplyJsonToken7(JsonToken.Boolean);
		RunActionString(JsonConvert.FormatTextBoolean(enabled), JsonToken.Boolean);
	}

	public override void ApplyDateTime(short value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		RunAction26(value);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ushort value)
	{
		ApplyJsonToken7(JsonToken.Integer);
		RunAction26(value);
	}

	public override void ApplyDateTime(char ch)
	{
		ApplyJsonToken7(JsonToken.String);
		RunActionString(JsonConvert.FormatTextChar(ch), JsonToken.String);
	}

	public override void ApplyDateTime(byte data)
	{
		ApplyJsonToken7(JsonToken.Integer);
		RunAction26(data);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(sbyte data)
	{
		ApplyJsonToken7(JsonToken.Integer);
		RunAction26(data);
	}

	public override void ApplyDateTime(decimal value)
	{
		ApplyJsonToken7(JsonToken.Float);
		RunActionString(JsonConvert.FormatTextDecimal(value), JsonToken.Float);
	}

	public override void ApplyDateTime(DateTime timestamp)
	{
		ApplyJsonToken7(JsonToken.Date);
		timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
		if (StringUtils.Validate(base.Name))
		{
			int count = CalculateValueDateTime(timestamp);
			_writer.Write(_chars, 0, count);
		}
		else
		{
			_writer.Write(__char);
			_writer.Write(timestamp.ToString(base.Name, GetCultureInfo()));
			_writer.Write(__char);
		}
	}

	private int CalculateValueDateTime(DateTime timestamp)
	{
		RunAction25();
		int num = 0;
		char[] chars = _chars;
		num = 1;
		chars[0] = __char;
		num = DateTimeExtensions2.CalculateValueChar(_chars, 1, timestamp, null, timestamp.Kind, GetJsonSerializerResult2());
		_chars[num++] = __char;
		return num;
	}

	public override void ApplyDateTime(byte[] bytes)
	{
		if (bytes == null)
		{
			RunAction2();
			return;
		}
		ApplyJsonToken7(JsonToken.Bytes);
		_writer.Write(__char);
		CreateCharManager().ApplyByte2(bytes, 0, bytes.Length);
		CreateCharManager().RunAction();
		_writer.Write(__char);
	}

	public override void ApplyDateTime(DateTimeOffset timestamp)
	{
		ApplyJsonToken7(JsonToken.Date);
		if (StringUtils.Validate(base.Name))
		{
			int count = CalculateValueDateTimeOffset(timestamp);
			_writer.Write(_chars, 0, count);
		}
		else
		{
			_writer.Write(__char);
			_writer.Write(timestamp.ToString(base.Name, GetCultureInfo()));
			_writer.Write(__char);
		}
	}

	private int CalculateValueDateTimeOffset(DateTimeOffset timestamp)
	{
		RunAction25();
		int num = 0;
		char[] chars = _chars;
		num = 1;
		chars[0] = __char;
		num = DateTimeExtensions2.CalculateValueChar(_chars, 1, (GetJsonSerializerResult2() == (JsonSerializerResult2)0) ? timestamp.DateTime : timestamp.UtcDateTime, timestamp.Offset, DateTimeKind.Local, GetJsonSerializerResult2());
		_chars[num++] = __char;
		return num;
	}

	public override void ApplyDateTime(Guid id)
	{
		ApplyJsonToken7(JsonToken.String);
		string value = id.ToString("D", CultureInfo.InvariantCulture);
		_writer.Write(__char);
		_writer.Write(value);
		_writer.Write(__char);
	}

	public override void ApplyDateTime(TimeSpan timeout)
	{
		ApplyJsonToken7(JsonToken.String);
		string value = timeout.ToString(null, CultureInfo.InvariantCulture);
		_writer.Write(__char);
		_writer.Write(value);
		_writer.Write(__char);
	}

	public override void ApplyDateTime(Uri uri)
	{
		if (uri == null)
		{
			RunAction2();
			return;
		}
		ApplyJsonToken7(JsonToken.String);
		RunAction24(uri.OriginalString, flag: true);
	}

	public override void RunAction4(string value)
	{
		RunAction27();
		if (value != null && value.IndexOf("*/", StringComparison.Ordinal) > -1)
		{
			string[] array = value.Split('\n');
			foreach (string value2 in array)
			{
				_writer.Write("//");
				_writer.Write(value2);
				_writer.Write("\n");
			}
		}
		else
		{
			_writer.Write("/*");
			_writer.Write(value);
			_writer.Write("*/");
		}
	}

	public override void RunAction3(string value)
	{
		RunAction26(value);
		_writer.Write(value);
	}

	private new void RunAction25()
	{
		if (_chars == null)
		{
			_chars = CharHelper.ResolveChar(__value, 35);
		}
	}

	private void ApplyInt64(long value)
	{
		if (value >= 0L && value <= 9L)
		{
			_writer.Write((char)(48L + value));
			return;
		}
		bool flag = value < 0L;
		ApplyUInt64((ulong)(flag ? (-value) : value), flag);
	}

	private void ApplyUInt64(ulong value, bool flag)
	{
		if (!flag && value <= 9L)
		{
			_writer.Write((char)(48L + value));
			return;
		}
		int count = CalculateValueUInt64(value, flag);
		_writer.Write(_chars, 0, count);
	}

	private int CalculateValueUInt64(ulong value, bool flag)
	{
		if (value <= 4294967295L)
		{
			return CalculateValueUInt32((uint)value, flag);
		}
		RunAction25();
		int num = UInt64Helper2.CalculateValue(value);
		if (flag)
		{
			num++;
			_chars[0] = '-';
		}
		int num2 = num;
		do
		{
			ulong num3 = value / 10L;
			ulong num4 = value - num3 * 10L;
			_chars[--num2] = (char)(48L + num4);
			value = num3;
		}
		while (value != 0L);
		return num;
	}

	private void RunAction26(int value)
	{
		if (value >= 0 && value <= 9)
		{
			_writer.Write((char)(48 + value));
			return;
		}
		bool flag = value < 0;
		ApplyUInt32((uint)(flag ? (-value) : value), flag);
	}

	private void ApplyUInt32(uint value, bool flag)
	{
		if (!flag && value <= 9)
		{
			_writer.Write((char)(48 + value));
			return;
		}
		int count = CalculateValueUInt32(value, flag);
		_writer.Write(_chars, 0, count);
	}

	private int CalculateValueUInt32(uint value, bool flag)
	{
		RunAction25();
		int num = UInt64Helper2.CalculateValue(value);
		if (flag)
		{
			num++;
			_chars[0] = '-';
		}
		int num2 = num;
		do
		{
			uint num3 = value / 10;
			uint num4 = value - num3 * 10;
			_chars[--num2] = (char)(48 + num4);
			value = num3;
		}
		while (value != 0);
		return num;
	}
}
