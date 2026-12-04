using System;
using System.Globalization;
using System.Runtime.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CoreItemManager : IFormatterConverter
{
	private readonly JsonTextReaderHandler _jsonTextReaderHandler;

	private readonly CoreItem _coreItem;

	private readonly DefaultValueModel _defaultValueModel;

	public CoreItemManager(JsonTextReaderHandler jsonTextReaderHandler, CoreItem coreItem, DefaultValueModel defaultValueModel)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReaderHandler, "reader");
		ValidationUtils.ArgumentNotNull(coreItem, "contract");
		_jsonTextReaderHandler = jsonTextReaderHandler;
		_coreItem = coreItem;
		_defaultValueModel = defaultValueModel;
	}

	private T Compute<T>(object value)
	{
		ValidationUtils.ArgumentNotNull(value, "value");
		return (T)System.Convert.ChangeType(((HasValuesModel)value).Value, typeof(T), CultureInfo.InvariantCulture);
	}

	public object Convert(object value, Type type)
	{
		ValidationUtils.ArgumentNotNull(value, "value");
		if (!(value is ParentModel parentModel))
		{
			throw new ArgumentException("Value is not a JToken.", "value");
		}
		return _jsonTextReaderHandler.ComputeParentModel(parentModel, type, _coreItem, _defaultValueModel);
	}

	object IFormatterConverter.Convert(object value, Type type)
	{

		return this.Convert(value, type);
	}

	public object Convert(object value, TypeCode typeCode)
	{
		ValidationUtils.ArgumentNotNull(value, "value");
		return System.Convert.ChangeType((value is HasValuesModel hasValuesModel) ? hasValuesModel.Value : value, typeCode, CultureInfo.InvariantCulture);
	}

	object IFormatterConverter.Convert(object value, TypeCode typeCode)
	{

		return this.Convert(value, typeCode);
	}

	public bool ToBoolean(object value)
	{
		return Compute<bool>(value);
	}

	bool IFormatterConverter.ToBoolean(object value)
	{

		return this.ToBoolean(value);
	}

	public byte ToByte(object value)
	{
		return Compute<byte>(value);
	}

	byte IFormatterConverter.ToByte(object value)
	{

		return this.ToByte(value);
	}

	public char ToChar(object value)
	{
		return Compute<char>(value);
	}

	char IFormatterConverter.ToChar(object value)
	{

		return this.ToChar(value);
	}

	public DateTime ToDateTime(object value)
	{
		return Compute<DateTime>(value);
	}

	DateTime IFormatterConverter.ToDateTime(object value)
	{

		return this.ToDateTime(value);
	}

	public decimal ToDecimal(object value)
	{
		return Compute<decimal>(value);
	}

	decimal IFormatterConverter.ToDecimal(object value)
	{

		return this.ToDecimal(value);
	}

	public double ToDouble(object value)
	{
		return Compute<double>(value);
	}

	double IFormatterConverter.ToDouble(object value)
	{

		return this.ToDouble(value);
	}

	public short ToInt16(object value)
	{
		return Compute<short>(value);
	}

	short IFormatterConverter.ToInt16(object value)
	{

		return this.ToInt16(value);
	}

	public int ToInt32(object value)
	{
		return Compute<int>(value);
	}

	int IFormatterConverter.ToInt32(object value)
	{

		return this.ToInt32(value);
	}

	public long ToInt64(object value)
	{
		return Compute<long>(value);
	}

	long IFormatterConverter.ToInt64(object value)
	{

		return this.ToInt64(value);
	}

	public sbyte ToSByte(object value)
	{
		return Compute<sbyte>(value);
	}

	sbyte IFormatterConverter.ToSByte(object value)
	{

		return this.ToSByte(value);
	}

	public float ToSingle(object value)
	{
		return Compute<float>(value);
	}

	float IFormatterConverter.ToSingle(object value)
	{

		return this.ToSingle(value);
	}

	public string ToString(object value)
	{
		return Compute<string>(value);
	}

	string IFormatterConverter.ToString(object value)
	{

		return this.ToString(value);
	}

	public ushort ToUInt16(object value)
	{
		return Compute<ushort>(value);
	}

	ushort IFormatterConverter.ToUInt16(object value)
	{

		return this.ToUInt16(value);
	}

	public uint ToUInt32(object value)
	{
		return Compute<uint>(value);
	}

	uint IFormatterConverter.ToUInt32(object value)
	{

		return this.ToUInt32(value);
	}

	public ulong ToUInt64(object value)
	{
		return Compute<ulong>(value);
	}

	ulong IFormatterConverter.ToUInt64(object value)
	{

		return this.ToUInt64(value);
	}
}
