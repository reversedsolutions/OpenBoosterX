using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class ByteHelper4
{
	private static readonly ErrorModel3 _errorModel3;

	static ByteHelper4()
	{
		ErrorModel3 errorModel = new ErrorModel3();
		errorModel.ApplyJsonSerializerResult2((JsonSerializerResult2)0);
		errorModel.ApplyJsonTextReaderKind2((JsonTextReaderKind2)1);
		errorModel.ApplyNullValueHandling((NullValueHandling)1);
		_errorModel3 = errorModel;
	}

	public static byte[] ResolveByte(SchemaVersionDto2 schemaVersionDto2)
	{
		if (schemaVersionDto2 == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		string s = JsonConvert.FormatText18(RedactedHelper.ResolveSchemaVersionDto2(schemaVersionDto2), (JsonSerializerResult3)0, _errorModel3);
		return ByteHelper3.ResolveByte(Encoding.UTF8.GetBytes(s)).ResolveByte(2);
	}

	public static SchemaVersionDto2 ResolveSchemaVersionDto2(byte[] bytes)
	{
		if (bytes != null && bytes.Length != 0)
		{
			Exception innerException = null;
			byte[][] array = new byte[2][]
			{
				bytes.ResolveByte(2),
				bytes
			};
			foreach (byte[] bytes2 in array)
			{
				try
				{
					return ResolveSchemaVersionDto2Byte(bytes2);
				}
				catch (InvalidDataException ex)
				{
					innerException = ex;
				}
				catch (IOException ex2)
				{
					innerException = ex2;
				}
				catch (BoosterXException3 boosterXException)
				{
					innerException = boosterXException;
				}
			}
			throw new InvalidDataException("Unable to decode system snapshot payload.", innerException);
		}
		return null;
	}

	private static SchemaVersionDto2 ResolveSchemaVersionDto2Byte(byte[] bytes)
	{
		byte[] bytes2 = ByteHelper3.ResolveByte3(bytes, 1048576);
		SchemaVersionDto2 schemaVersionDto = JsonConvert.Compute6<SchemaVersionDto2>(Encoding.UTF8.GetString(bytes2), _errorModel3);
		if (schemaVersionDto != null && schemaVersionDto.SchemaVersion > 0 && schemaVersionDto.SchemaVersion <= 2)
		{
			SchemaVersionDto2 schemaVersionDto2 = schemaVersionDto;
			if (schemaVersionDto2.Sections == null)
			{
				schemaVersionDto2.Sections = new List<KindDto>();
			}
			{
				foreach (KindDto section in schemaVersionDto.Sections)
				{
					if (section.Entries == null)
					{
						section.Entries = new List<NameDto6>();
					}
				}
				return schemaVersionDto;
			}
		}
		return null;
	}
}
