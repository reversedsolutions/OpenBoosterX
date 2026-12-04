using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class StringWriterTopModel : TopModel
{
	private readonly TopModel _topModel;

	private readonly TextWriterTopModel _textWriterTopModel;

	private readonly StringWriter _stringWriter;

	public StringWriterTopModel(TopModel topModel)
	{
		_topModel = topModel;
		_stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		_stringWriter.Write("Serialized JSON: " + Environment.NewLine);
		_textWriterTopModel = new TextWriterTopModel(_stringWriter);
		_textWriterTopModel.ApplyJsonSerializerResult3((JsonSerializerResult3)1);
		_textWriterTopModel.SetCultureInfo(topModel.GetCultureInfo());
		_textWriterTopModel.ApplyJsonSerializerResult2(topModel.GetJsonSerializerResult2());
		_textWriterTopModel.Name = topModel.Name;
		_textWriterTopModel.ApplyJsonTextReaderKind2(topModel.GetJsonTextReaderKind2());
		_textWriterTopModel.ApplyJsonSerializerResult4(topModel.GetJsonSerializerResult4());
	}

	public new string GetText()
	{
		return _stringWriter.ToString();
	}

	public override void ApplyDateTime(decimal value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(decimal? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(bool enabled)
	{
		_textWriterTopModel.ApplyDateTime(enabled);
		_topModel.ApplyDateTime(enabled);
		base.ApplyDateTime(enabled);
	}

	public override void ApplyDateTime(bool? enabled)
	{
		_textWriterTopModel.ApplyDateTime(enabled);
		_topModel.ApplyDateTime(enabled);
		if (enabled.HasValue)
		{
			base.ApplyDateTime(enabled.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(byte data)
	{
		_textWriterTopModel.ApplyDateTime(data);
		_topModel.ApplyDateTime(data);
		base.ApplyDateTime(data);
	}

	public override void ApplyDateTime(byte? data)
	{
		_textWriterTopModel.ApplyDateTime(data);
		_topModel.ApplyDateTime(data);
		if (data.HasValue)
		{
			base.ApplyDateTime(data.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(char ch)
	{
		_textWriterTopModel.ApplyDateTime(ch);
		_topModel.ApplyDateTime(ch);
		base.ApplyDateTime(ch);
	}

	public override void ApplyDateTime(char? ch)
	{
		_textWriterTopModel.ApplyDateTime(ch);
		_topModel.ApplyDateTime(ch);
		if (ch.HasValue)
		{
			base.ApplyDateTime(ch.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(byte[] bytes)
	{
		_textWriterTopModel.ApplyDateTime(bytes);
		_topModel.ApplyDateTime(bytes);
		if (bytes == null)
		{
			base.RunAction();
		}
		else
		{
			base.ApplyDateTime(bytes);
		}
	}

	public override void ApplyDateTime(DateTime timestamp)
	{
		_textWriterTopModel.ApplyDateTime(timestamp);
		_topModel.ApplyDateTime(timestamp);
		base.ApplyDateTime(timestamp);
	}

	public override void ApplyDateTime(DateTime? timestamp)
	{
		_textWriterTopModel.ApplyDateTime(timestamp);
		_topModel.ApplyDateTime(timestamp);
		if (timestamp.HasValue)
		{
			base.ApplyDateTime(timestamp.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(DateTimeOffset timestamp)
	{
		_textWriterTopModel.ApplyDateTime(timestamp);
		_topModel.ApplyDateTime(timestamp);
		base.ApplyDateTime(timestamp);
	}

	public override void ApplyDateTime(DateTimeOffset? timestamp)
	{
		_textWriterTopModel.ApplyDateTime(timestamp);
		_topModel.ApplyDateTime(timestamp);
		if (timestamp.HasValue)
		{
			base.ApplyDateTime(timestamp.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(double value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(double? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void RunAction()
	{
		_textWriterTopModel.RunAction();
		_topModel.RunAction();
		base.RunAction();
	}

	public override void RunAction2()
	{
		_textWriterTopModel.RunAction2();
		_topModel.RunAction2();
		base.RunAction();
	}

	public override void ApplyDateTime(float value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(float? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(Guid id)
	{
		_textWriterTopModel.ApplyDateTime(id);
		_topModel.ApplyDateTime(id);
		base.ApplyDateTime(id);
	}

	public override void ApplyDateTime(Guid? id)
	{
		_textWriterTopModel.ApplyDateTime(id);
		_topModel.ApplyDateTime(id);
		if (id.HasValue)
		{
			base.ApplyDateTime(id.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(int value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(int? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(long value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(long? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(object value)
	{
		if (value is BigInteger)
		{
			_textWriterTopModel.ApplyDateTime(value);
			_topModel.ApplyDateTime(value);
			ApplyJsonToken7(JsonToken.Integer);
			return;
		}
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value == null)
		{
			base.RunAction();
		}
		else
		{
			ApplyJsonToken7(JsonToken.String);
		}
	}

	public override void ApplyDateTime(sbyte data)
	{
		_textWriterTopModel.ApplyDateTime(data);
		_topModel.ApplyDateTime(data);
		base.ApplyDateTime(data);
	}

	public override void ApplyDateTime(sbyte? data)
	{
		_textWriterTopModel.ApplyDateTime(data);
		_topModel.ApplyDateTime(data);
		if (data.HasValue)
		{
			base.ApplyDateTime(data.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(short value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(short? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(string value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(TimeSpan timeout)
	{
		_textWriterTopModel.ApplyDateTime(timeout);
		_topModel.ApplyDateTime(timeout);
		base.ApplyDateTime(timeout);
	}

	public override void ApplyDateTime(TimeSpan? timeout)
	{
		_textWriterTopModel.ApplyDateTime(timeout);
		_topModel.ApplyDateTime(timeout);
		if (timeout.HasValue)
		{
			base.ApplyDateTime(timeout.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(uint value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(uint? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(ulong value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(ulong? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void ApplyDateTime(Uri uri)
	{
		_textWriterTopModel.ApplyDateTime(uri);
		_topModel.ApplyDateTime(uri);
		if (uri == null)
		{
			base.RunAction();
		}
		else
		{
			base.ApplyDateTime(uri);
		}
	}

	public override void ApplyDateTime(ushort value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		base.ApplyDateTime(value);
	}

	public override void ApplyDateTime(ushort? value)
	{
		_textWriterTopModel.ApplyDateTime(value);
		_topModel.ApplyDateTime(value);
		if (value.HasValue)
		{
			base.ApplyDateTime(value.GetValueOrDefault());
		}
		else
		{
			base.RunAction();
		}
	}

	public override void RunAction3(string value)
	{
		_textWriterTopModel.RunAction3(value);
		_topModel.RunAction3(value);
		base.RunAction3(value);
	}

	public override void RunAction4(string value)
	{
		_textWriterTopModel.RunAction4(value);
		_topModel.RunAction4(value);
		base.RunAction4(value);
	}

	public override void RunAction5()
	{
		_textWriterTopModel.RunAction5();
		_topModel.RunAction5();
		base.RunAction5();
	}

	public override void RunAction6()
	{
		_textWriterTopModel.RunAction6();
		_topModel.RunAction6();
		base.RunAction6();
	}

	public override void RunAction7(string value)
	{
		_textWriterTopModel.RunAction7(value);
		_topModel.RunAction7(value);
		base.RunAction7(value);
	}

	public override void RunAction8()
	{
		_textWriterTopModel.RunAction8();
		_topModel.RunAction8();
		base.RunAction8();
	}

	public override void RemoveEntry(string value)
	{
		_textWriterTopModel.RemoveEntry(value);
		_topModel.RemoveEntry(value);
		base.RemoveEntry(value);
	}

	public override void RunAction9(string value, bool flag)
	{
		_textWriterTopModel.RunAction9(value, flag);
		_topModel.RunAction9(value, flag);
		base.RemoveEntry(value);
	}

	public override void RunAction10()
	{
		_textWriterTopModel.RunAction10();
		_topModel.RunAction10();
		base.RunAction10();
	}

	public override void RunAction11()
	{
		_textWriterTopModel.RunAction11();
		_topModel.RunAction11();
		base.RunAction11();
	}

	public override void RunAction12(string value)
	{
		_textWriterTopModel.RunAction12(value);
		_topModel.RunAction12(value);
		ApplyJsonToken7(JsonToken.Undefined);
	}

	public override void RunAction13(string value)
	{
		_textWriterTopModel.RunAction13(value);
		_topModel.RunAction13(value);
		base.RunAction13(value);
	}

	public override void RunAction14()
	{
		_textWriterTopModel.RunAction14();
		_topModel.RunAction14();
		base.RunAction14();
	}

	public override void RunAction15()
	{
		_textWriterTopModel.RunAction15();
		_topModel.RunAction15();
	}
}
