using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class BinaryWriterManagerTopModel : TopModel
{
	private readonly BinaryWriterManager _binaryWriterManager;

	private TypeModel5 _typeModel5;

	private TypeModel5 _typeModel52;

	private string _text;

	public BinaryWriterManagerTopModel(Stream stream)
	{
		ValidationUtils.ArgumentNotNull(stream, "stream");
		_binaryWriterManager = new BinaryWriterManager(new BinaryWriter(stream));
	}

	public BinaryWriterManagerTopModel(BinaryWriter binaryWriter)
	{
		ValidationUtils.ArgumentNotNull(binaryWriter, "writer");
		_binaryWriterManager = new BinaryWriterManager(binaryWriter);
	}

	public DateTimeKind GetDateTimeKind()
	{
		return _binaryWriterManager.GetDateTimeKind();
	}

	public void ApplyDateTimeKind(DateTimeKind dateTimeKind)
	{
		_binaryWriterManager.SetDateTimeKind(dateTimeKind);
	}

	public override void RunAction15()
	{
		_binaryWriterManager.RunAction();
	}

	protected internal override void ApplyJsonToken(JsonToken jsonToken)
	{
		base.ApplyJsonToken(jsonToken);
		RunAction28();
		if (base.Top == 0)
		{
			_binaryWriterManager.ApplyTypeModel5(_typeModel5);
		}
	}

	public override void RunAction4(string value)
	{
		throw PathModel11.CreateTopModel(this, "Cannot write JSON comment as BSON.", null);
	}

	public override void RunAction7(string value)
	{
		throw PathModel11.CreateTopModel(this, "Cannot write JSON constructor as BSON.", null);
	}

	public override void RunAction13(string value)
	{
		throw PathModel11.CreateTopModel(this, "Cannot write raw JSON as BSON.", null);
	}

	public override void RunAction12(string value)
	{
		throw PathModel11.CreateTopModel(this, "Cannot write raw JSON as BSON.", null);
	}

	public override void RunAction5()
	{
		base.RunAction5();
		ApplyTypeModel5(new TypeModel());
	}

	public override void RunAction10()
	{
		base.RunAction10();
		ApplyTypeModel5(new TypeModel6());
	}

	public override void RemoveEntry(string value)
	{
		base.RemoveEntry(value);
		_text = value;
	}

	public override void RunAction14()
	{
		base.RunAction14();
		if (GetFlag())
		{
			_binaryWriterManager?.RunAction2();
		}
	}

	private void ApplyTypeModel5(TypeModel5 typeModel5)
	{
		ApplyTypeModel52(typeModel5);
		_typeModel52 = typeModel5;
	}

	private void RunAction28()
	{
		_typeModel52 = _typeModel52.GetTypeModel5();
	}

	private void RunAction29(object value, NumberMode numberMode)
	{
		ApplyTypeModel52(new ValueModel6(value, numberMode));
	}

	internal void ApplyTypeModel52(TypeModel5 typeModel5)
	{
		if (_typeModel52 != null)
		{
			if (_typeModel52 is TypeModel6 typeModel6)
			{
				typeModel6.AddEntry(_text, typeModel5);
				_text = null;
			}
			else
			{
				((TypeModel)_typeModel52).AddEntry(typeModel5);
			}
			return;
		}
		if (typeModel5.Type != NumberMode.Object && typeModel5.Type != NumberMode.Array)
		{
			throw PathModel11.CreateTopModel(this, "Error writing {0} value. BSON must start with an Object or Array.".FormatText(CultureInfo.InvariantCulture, typeModel5.Type), null);
		}
		_typeModel52 = typeModel5;
		_typeModel5 = typeModel5;
	}

	public override void ApplyDateTime(object value)
	{
		if (value is BigInteger bigInteger)
		{
			ApplyJsonToken5(JsonToken.Integer, null);
			ApplyTypeModel52(new BoosterXOptionKind11ValueModel(bigInteger.ToByteArray(), (BoosterXOptionKind11)0));
		}
		else
		{
			base.ApplyDateTime(value);
		}
	}

	public override void RunAction2()
	{
		base.RunAction2();
		ApplyTypeModel52(TypeModel4.TypeModel5);
	}

	public override void RunAction()
	{
		base.RunAction();
		ApplyTypeModel52(TypeModel4.TypeModel52);
	}

	public override void ApplyDateTime(string value)
	{
		base.ApplyDateTime(value);
		ApplyTypeModel52((value == null) ? TypeModel4.TypeModel5 : new CustomValueModel3(value, flag: true));
	}

	public override void ApplyDateTime(int value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(uint value)
	{
		if (value > int.MaxValue)
		{
			throw PathModel11.CreateTopModel(this, "Value is too large to fit in a signed 32 bit integer. BSON does not support unsigned values.", null);
		}
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Integer);
	}

	public override void ApplyDateTime(long value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Long);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ulong value)
	{
		if (value > long.MaxValue)
		{
			throw PathModel11.CreateTopModel(this, "Value is too large to fit in a signed 64 bit integer. BSON does not support unsigned values.", null);
		}
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Long);
	}

	public override void ApplyDateTime(float value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Number);
	}

	public override void ApplyDateTime(double value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Number);
	}

	public override void ApplyDateTime(bool enabled)
	{
		base.ApplyDateTime(enabled);
		ApplyTypeModel52(enabled ? CustomValueModel.CustomValueModel3 : CustomValueModel.CustomValueModel2);
	}

	public override void ApplyDateTime(short value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ushort value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Integer);
	}

	public override void ApplyDateTime(char ch)
	{
		base.ApplyDateTime(ch);
		string text = null;
		text = ch.ToString(CultureInfo.InvariantCulture);
		ApplyTypeModel52(new CustomValueModel3(text, flag: true));
	}

	public override void ApplyDateTime(byte data)
	{
		base.ApplyDateTime(data);
		RunAction29(data, NumberMode.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(sbyte data)
	{
		base.ApplyDateTime(data);
		RunAction29(data, NumberMode.Integer);
	}

	public override void ApplyDateTime(decimal value)
	{
		base.ApplyDateTime(value);
		RunAction29(value, NumberMode.Number);
	}

	public override void ApplyDateTime(DateTime timestamp)
	{
		base.ApplyDateTime(timestamp);
		timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
		RunAction29(timestamp, NumberMode.Date);
	}

	public override void ApplyDateTime(DateTimeOffset timestamp)
	{
		base.ApplyDateTime(timestamp);
		RunAction29(timestamp, NumberMode.Date);
	}

	public override void ApplyDateTime(byte[] bytes)
	{
		if (bytes == null)
		{
			RunAction2();
			return;
		}
		base.ApplyDateTime(bytes);
		ApplyTypeModel52(new BoosterXOptionKind11ValueModel(bytes, (BoosterXOptionKind11)0));
	}

	public override void ApplyDateTime(Guid id)
	{
		base.ApplyDateTime(id);
		ApplyTypeModel52(new BoosterXOptionKind11ValueModel(id.ToByteArray(), (BoosterXOptionKind11)4));
	}

	public override void ApplyDateTime(TimeSpan timeout)
	{
		base.ApplyDateTime(timeout);
		ApplyTypeModel52(new CustomValueModel3(timeout.ToString(), flag: true));
	}

	public override void ApplyDateTime(Uri uri)
	{
		if (uri == null)
		{
			RunAction2();
			return;
		}
		base.ApplyDateTime(uri);
		ApplyTypeModel52(new CustomValueModel3(uri.ToString(), flag: true));
	}

	public void ApplyByte(byte[] bytes)
	{
		ValidationUtils.ArgumentNotNull(bytes, "value");
		if (bytes.Length != 12)
		{
			throw PathModel11.CreateTopModel(this, "An object id must be 12 bytes", null);
		}
		ApplyJsonToken5(JsonToken.Undefined, null);
		RunAction29(bytes, NumberMode.Oid);
	}

	public void RunAction30(string value, string text)
	{
		ValidationUtils.ArgumentNotNull(value, "pattern");
		ApplyJsonToken5(JsonToken.Undefined, null);
		ApplyTypeModel52(new OptionsModel2(value, text));
	}
}
