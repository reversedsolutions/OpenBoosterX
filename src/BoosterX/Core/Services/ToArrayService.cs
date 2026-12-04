using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class ToArrayService : JsonConverter3
{
	private static CreatorModel _creatorModel;

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		byte[] bytes = ResolveByte(target);
		topModel.ApplyDateTime(bytes);
	}

	private byte[] ResolveByte(object value)
	{
		if (value.GetType().FullName == "System.Data.Linq.Binary")
		{
			ApplyType(value.GetType());
			return (byte[])_creatorModel.Compute(value, "ToArray");
		}
		if (!(value is SqlBinary sqlBinary))
		{
			throw new PathModel3("Unexpected value type when writing binary: {0}".FormatText(CultureInfo.InvariantCulture, value.GetType()));
		}
		return sqlBinary.Value;
	}

	private static void ApplyType(Type type)
	{
		if (_creatorModel == null)
		{
			_creatorModel = CreatorModel.CreateType(type, type.GetConstructor(new Type[1] { typeof(byte[]) }), new string[1] { "ToArray" });
		}
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!ReflectionUtils.IsValidType2(type))
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return null;
		}
		byte[] array;
		if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
		{
			array = ResolveByteJsonTextReader(jsonTextReader);
		}
		else
		{
			if (jsonTextReader.GetJsonToken() != JsonToken.String)
			{
				throw PathModel3.Create(jsonTextReader, "Unexpected token parsing binary. Expected String or StartArray, got {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
			}
			array = Convert.FromBase64String(jsonTextReader.Value.ToString());
		}
		Type type2 = (ReflectionUtils.IsValidType3(type) ? Nullable.GetUnderlyingType(type) : type);
		if (type2.FullName == "System.Data.Linq.Binary")
		{
			ApplyType(type2);
			return _creatorModel.Creator(array);
		}
		if (!(type2 == typeof(SqlBinary)))
		{
			throw PathModel3.Create(jsonTextReader, "Unexpected object type when writing binary: {0}".FormatText(CultureInfo.InvariantCulture, type));
		}
		return new SqlBinary(array);
	}

	private byte[] ResolveByteJsonTextReader(JsonTextReader jsonTextReader)
	{
		List<byte> list = new List<byte>();
		while (jsonTextReader.Validate())
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.Integer:
				list.Add(Convert.ToByte(jsonTextReader.Value, CultureInfo.InvariantCulture));
				break;
			case JsonToken.Comment:
				break;
			default:
				throw PathModel3.Create(jsonTextReader, "Unexpected token when reading bytes: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
			case JsonToken.EndArray:
				return list.ToArray();
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when reading bytes.");
	}

	public override bool CanConvert(Type type)
	{
		if (type.FullName == "System.Data.Linq.Binary")
		{
			return true;
		}
		if (!(type == typeof(SqlBinary)) && !(type == typeof(SqlBinary?)))
		{
			return false;
		}
		return true;
	}
}
