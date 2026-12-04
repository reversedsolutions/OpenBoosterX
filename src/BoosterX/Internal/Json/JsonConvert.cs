using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Core;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal static class JsonConvert
{
	public static readonly string Name = "true";

	public static readonly string Name2 = "false";

	public static readonly string Name3 = "null";

	public static readonly string Name4 = "undefined";

	public static readonly string Name5 = "Infinity";

	public static readonly string Name6 = "-Infinity";

	public static readonly string Name7 = "NaN";

	public static Func<ErrorModel3> ErrorModel3 { get; set; }

	public static string FormatText(DateTime timestamp)
	{
		return FormatTextDateTime(timestamp, (JsonSerializerResult2)0, (JsonTextReaderKind2)3);
	}

	public static string FormatTextDateTime(DateTime timestamp, JsonSerializerResult2 jsonSerializerResult2, JsonTextReaderKind2 jsonTextReaderKind2)
	{
		DateTime timestamp2 = DateTimeExtensions2.ResolveDateTime(timestamp, jsonTextReaderKind2);
		using StringWriter stringWriter = StringUtils.CreateStringWriter(64);
		stringWriter.Write('"');
		DateTimeExtensions2.ApplyTextWriter(stringWriter, timestamp2, jsonSerializerResult2, null, CultureInfo.InvariantCulture);
		stringWriter.Write('"');
		return stringWriter.ToString();
	}

	public static string FormatTextDateTimeOffset(DateTimeOffset timestamp)
	{
		return FormatText2(timestamp, (JsonSerializerResult2)0);
	}

	public static string FormatText2(DateTimeOffset timestamp, JsonSerializerResult2 jsonSerializerResult2)
	{
		using StringWriter stringWriter = StringUtils.CreateStringWriter(64);
		stringWriter.Write('"');
		DateTimeExtensions2.ApplyTextWriter2(stringWriter, timestamp, jsonSerializerResult2, null, CultureInfo.InvariantCulture);
		stringWriter.Write('"');
		return stringWriter.ToString();
	}

	public static string FormatTextBoolean(bool enabled)
	{
		if (!enabled)
		{
			return Name2;
		}
		return Name;
	}

	public static string FormatTextChar(char ch)
	{
		return FormatText10(char.ToString(ch));
	}

	public static string FormatTextEnum(Enum _enum)
	{
		return _enum.ToString("D");
	}

	public static string FormatTextInt32(int value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	public static string FormatTextInt16(short value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static string FormatTextUInt16(ushort value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static string FormatTextUInt32(uint value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	public static string FormatTextInt64(long value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	private static string FormatTextBigInteger(BigInteger bigInteger)
	{
		return bigInteger.ToString(null, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static string FormatTextUInt64(ulong value)
	{
		return value.ToString(null, CultureInfo.InvariantCulture);
	}

	public static string FormatTextSingle(float value)
	{
		return FormatText6(value, value.ToString("R", CultureInfo.InvariantCulture));
	}

	internal static string FormatText3(float value, JsonSerializerResult4 jsonSerializerResult4, char ch2, bool flag3)
	{
		return FormatTextDouble(value, FormatText6(value, value.ToString("R", CultureInfo.InvariantCulture)), jsonSerializerResult4, ch2, flag3);
	}

	private static string FormatTextDouble(double value, string text, JsonSerializerResult4 jsonSerializerResult4, char ch3, bool flag4)
	{
		if (jsonSerializerResult4 != (JsonSerializerResult4)1 && (double.IsInfinity(value) || double.IsNaN(value)))
		{
			if (jsonSerializerResult4 == (JsonSerializerResult4)2)
			{
				if (flag4)
				{
					return Name3;
				}
				return "0.0";
			}
			return ch3 + text + ch3;
		}
		return text;
	}

	public static string FormatText4(double value)
	{
		return FormatText6(value, value.ToString("R", CultureInfo.InvariantCulture));
	}

	internal static string FormatText5(double value, JsonSerializerResult4 jsonSerializerResult4, char ch2, bool flag3)
	{
		return FormatTextDouble(value, FormatText6(value, value.ToString("R", CultureInfo.InvariantCulture)), jsonSerializerResult4, ch2, flag3);
	}

	private static string FormatText6(double value, string text)
	{
		if (!double.IsNaN(value) && !double.IsInfinity(value) && StringUtils.CalculateValue(text, '.') == -1 && StringUtils.CalculateValue(text, 'E') == -1 && StringUtils.CalculateValue(text, 'e') == -1)
		{
			return text + ".0";
		}
		return text;
	}

	private static string FormatTextString(string value)
	{
		if (StringUtils.CalculateValue(value, '.') != -1)
		{
			return value;
		}
		return value + ".0";
	}

	public static string FormatTextByte(byte data)
	{
		return data.ToString(null, CultureInfo.InvariantCulture);
	}

	[CLSCompliant(false)]
	public static string FormatTextSByte(sbyte data)
	{
		return data.ToString(null, CultureInfo.InvariantCulture);
	}

	public static string FormatTextDecimal(decimal value)
	{
		return FormatTextString(value.ToString(null, CultureInfo.InvariantCulture));
	}

	public static string FormatTextGuid(Guid id)
	{
		return FormatText7(id, '"');
	}

	internal static string FormatText7(Guid id, char ch1)
	{
		string text = id.ToString("D", CultureInfo.InvariantCulture);
		string text2 = ch1.ToString(CultureInfo.InvariantCulture);
		return text2 + text + text2;
	}

	public static string FormatTextTimeSpan(TimeSpan timeout)
	{
		return FormatText8(timeout, '"');
	}

	internal static string FormatText8(TimeSpan timeout, char ch1)
	{
		return FormatText11(timeout.ToString(), ch1);
	}

	public static string FormatTextUri(Uri uri)
	{
		if (uri == null)
		{
			return Name3;
		}
		return FormatText9(uri, '"');
	}

	internal static string FormatText9(Uri uri, char ch1)
	{
		return FormatText11(uri.OriginalString, ch1);
	}

	public static string FormatText10(string value)
	{
		return FormatText11(value, '"');
	}

	public static string FormatText11(string value, char ch1)
	{
		return FormatText12(value, ch1, (JsonSerializerResult)0);
	}

	public static string FormatText12(string value, char ch1, JsonSerializerResult jsonSerializerResult)
	{
		if (ch1 != '"' && ch1 != '\'')
		{
			throw new ArgumentException("Delimiter must be a single or double quote.", "delimiter");
		}
		return JsonSerializerResultHelper.FormatText(value, ch1, flag2: true, jsonSerializerResult);
	}

	public static string SerializeObject(object value)
	{
		if (value == null)
		{
			return Name3;
		}
		return JToken.ResolveEmptyMode(value.GetType()) switch
		{
			EmptyMode.Char => FormatTextChar((char)value), 
			EmptyMode.Boolean => FormatTextBoolean((bool)value), 
			EmptyMode.SByte => FormatTextSByte((sbyte)value), 
			EmptyMode.Int16 => FormatTextInt16((short)value), 
			EmptyMode.UInt16 => FormatTextUInt16((ushort)value), 
			EmptyMode.Int32 => FormatTextInt32((int)value), 
			EmptyMode.Byte => FormatTextByte((byte)value), 
			EmptyMode.UInt32 => FormatTextUInt32((uint)value), 
			EmptyMode.Int64 => FormatTextInt64((long)value), 
			EmptyMode.UInt64 => FormatTextUInt64((ulong)value), 
			EmptyMode.Single => FormatTextSingle((float)value), 
			EmptyMode.Double => FormatText4((double)value), 
			EmptyMode.DateTime => FormatText((DateTime)value), 
			EmptyMode.DateTimeOffset => FormatTextDateTimeOffset((DateTimeOffset)value), 
			EmptyMode.Decimal => FormatTextDecimal((decimal)value), 
			EmptyMode.Guid => FormatTextGuid((Guid)value), 
			EmptyMode.TimeSpan => FormatTextTimeSpan((TimeSpan)value), 
			EmptyMode.BigInteger => FormatTextBigInteger((BigInteger)value), 
			EmptyMode.Uri => FormatTextUri((Uri)value), 
			EmptyMode.String => FormatText10((string)value), 
			EmptyMode.DBNull => Name3, 
			_ => throw new ArgumentException("Unsupported type: {0}. Use the JsonSerializer class to get the object's JSON representation.".FormatText(CultureInfo.InvariantCulture, value.GetType())), 
		};
	}

	[DebuggerStepThrough]
	public static string SerializeObject2(object value)
	{
		return FormatText17(value, null, null);
	}

	[DebuggerStepThrough]
	public static string FormatText13(object value, JsonSerializerResult3 jsonSerializerResult3)
	{
		return FormatText18(value, jsonSerializerResult3, null);
	}

	[DebuggerStepThrough]
	public static string FormatText14(object value, JsonConverter3[] jsonConverter3Array)
	{
		ErrorModel3 errorModel = ((jsonConverter3Array == null || jsonConverter3Array.Length == 0) ? null : new ErrorModel3
		{
			Items = jsonConverter3Array
		});
		return FormatText17(value, null, errorModel);
	}

	[DebuggerStepThrough]
	public static string FormatText15(object value, JsonSerializerResult3 jsonSerializerResult3, JsonConverter3[] jsonConverter3Array)
	{
		ErrorModel3 errorModel = ((jsonConverter3Array == null || jsonConverter3Array.Length == 0) ? null : new ErrorModel3
		{
			Items = jsonConverter3Array
		});
		return FormatText19(value, null, jsonSerializerResult3, errorModel);
	}

	[DebuggerStepThrough]
	public static string FormatText16(object value, ErrorModel3 errorModel3)
	{
		return FormatText17(value, null, errorModel3);
	}

	[DebuggerStepThrough]
	public static string FormatText17(object value, Type type, ErrorModel3 errorModel3)
	{
		JsonSerializer jsonSerializer = JsonSerializer.CreateErrorModel3(errorModel3);
		return FormatText20(value, type, jsonSerializer);
	}

	[DebuggerStepThrough]
	public static string FormatText18(object value, JsonSerializerResult3 jsonSerializerResult3, ErrorModel3 errorModel3)
	{
		return FormatText19(value, null, jsonSerializerResult3, errorModel3);
	}

	[DebuggerStepThrough]
	public static string FormatText19(object value, Type type, JsonSerializerResult3 jsonSerializerResult3, ErrorModel3 errorModel3)
	{
		JsonSerializer jsonSerializer = JsonSerializer.CreateErrorModel3(errorModel3);
		jsonSerializer.ApplyJsonSerializerResult3(jsonSerializerResult3);
		return FormatText20(value, type, jsonSerializer);
	}

	private static string FormatText20(object value, Type type, JsonSerializer jsonSerializer)
	{
		StringWriter stringWriter = new StringWriter(new StringBuilder(256), CultureInfo.InvariantCulture);
		TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
		try
		{
			textWriterTopModel.ApplyJsonSerializerResult3(jsonSerializer.GetJsonSerializerResult3());
			jsonSerializer.ApplyTopModel2(textWriterTopModel, value, type);
		}
		finally
		{
			((IDisposable)textWriterTopModel).Dispose();
		}
		return stringWriter.ToString();
	}

	[DebuggerStepThrough]
	public static object Compute(string value)
	{
		return Compute8(value, null, null);
	}

	[DebuggerStepThrough]
	public static object ComputeString(string value, ErrorModel3 errorModel3)
	{
		return Compute8(value, null, errorModel3);
	}

	[DebuggerStepThrough]
	public static object Compute2(string value, Type type)
	{
		return Compute8(value, type, null);
	}

	[DebuggerStepThrough]
	public static T DeserializeObject<T>(string value)
	{
		return Compute6<T>(value, null);
	}

	[DebuggerStepThrough]
	public static T Compute3<T>(string value, T item2)
	{
		return DeserializeObject<T>(value);
	}

	[DebuggerStepThrough]
	public static T Compute4<T>(string value, T item2, ErrorModel3 errorModel3)
	{
		return Compute6<T>(value, errorModel3);
	}

	[DebuggerStepThrough]
	public static T Compute5<T>(string value, JsonConverter3[] jsonConverter3Array)
	{
		return (T)Compute7(value, typeof(T), jsonConverter3Array);
	}

	[DebuggerStepThrough]
	public static T Compute6<T>(string value, ErrorModel3 errorModel3)
	{
		return (T)Compute8(value, typeof(T), errorModel3);
	}

	[DebuggerStepThrough]
	public static object Compute7(string value, Type type, JsonConverter3[] jsonConverter3Array)
	{
		ErrorModel3 errorModel = ((jsonConverter3Array == null || jsonConverter3Array.Length == 0) ? null : new ErrorModel3
		{
			Items = jsonConverter3Array
		});
		return Compute8(value, type, errorModel);
	}

	public static object Compute8(string value, Type type, ErrorModel3 errorModel3)
	{
		ValidationUtils.ArgumentNotNull(value, "value");
		JsonSerializer jsonSerializer = JsonSerializer.CreateErrorModel3(errorModel3);
		if (!jsonSerializer.Validate2())
		{
			jsonSerializer.RunAction3(enabled: true);
		}
		TextReaderJsonTextReader textReaderJsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			return jsonSerializer.Compute3(textReaderJsonTextReader, type);
		}
		finally
		{
			((IDisposable)textReaderJsonTextReader).Dispose();
		}
	}

	[DebuggerStepThrough]
	public static void RunAction(string value, object target)
	{
		CleanupResources(value, target, null);
	}

	public static void CleanupResources(string value, object target, ErrorModel3 errorModel3)
	{
		JsonSerializer jsonSerializer = JsonSerializer.CreateErrorModel3(errorModel3);
		JsonTextReader jsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			jsonSerializer.ApplyJsonTextReader2(jsonTextReader, target);
			if (errorModel3 == null || !errorModel3.Validate())
			{
				return;
			}
			do
			{
				if (!jsonTextReader.Validate())
				{
					return;
				}
			}
			while (jsonTextReader.GetJsonToken() == JsonToken.Comment);
			throw PathModel3.Create(jsonTextReader, "Additional text found in JSON string after finishing deserializing object.");
		}
		finally
		{
			((IDisposable)jsonTextReader).Dispose();
		}
	}

	public static string FormatTextXmlNode(XmlNode xmlNode)
	{
		return FormatText21(xmlNode, (JsonSerializerResult3)0);
	}

	public static string FormatText21(XmlNode xmlNode, JsonSerializerResult3 jsonSerializerResult3)
	{
		XmlService7 xmlService = new XmlService7();
		return FormatText15(xmlNode, jsonSerializerResult3, new JsonConverter3[1] { xmlService });
	}

	public static string FormatText22(XmlNode xmlNode, JsonSerializerResult3 jsonSerializerResult3, bool flag2)
	{
		XmlService7 xmlService = new XmlService7();
		xmlService.SetFlagBoolean(flag2);
		XmlService7 xmlService2 = xmlService;
		return FormatText15(xmlNode, jsonSerializerResult3, new JsonConverter3[1] { xmlService2 });
	}

	public static XmlDocument ResolveXmlDocument(string value)
	{
		return ResolveXmlDocumentString(value, null);
	}

	public static XmlDocument ResolveXmlDocumentString(string value, string text)
	{
		return ResolveXmlDocument2(value, text, flag2: false);
	}

	public static XmlDocument ResolveXmlDocument2(string value, string text, bool flag2)
	{
		return ResolveXmlDocument3(value, text, flag2, flag3: false);
	}

	public static XmlDocument ResolveXmlDocument3(string value, string text, bool flag2, bool flag3)
	{
		XmlService7 xmlService = new XmlService7();
		xmlService.Name = text;
		xmlService.SetFlag(flag2);
		xmlService.SetFlag2(flag3);
		return (XmlDocument)Compute7(value, typeof(XmlDocument), new JsonConverter3[1] { xmlService });
	}

	public static string FormatTextXObject(XObject xObject)
	{
		return FormatText23(xObject, (JsonSerializerResult3)0);
	}

	public static string FormatText23(XObject xObject, JsonSerializerResult3 jsonSerializerResult3)
	{
		return FormatText24(xObject, jsonSerializerResult3, flag2: false);
	}

	public static string FormatText24(XObject xObject, JsonSerializerResult3 jsonSerializerResult3, bool flag2)
	{
		XmlService7 xmlService = new XmlService7();
		xmlService.SetFlagBoolean(flag2);
		XmlService7 xmlService2 = xmlService;
		return FormatText15(xObject, jsonSerializerResult3, new JsonConverter3[1] { xmlService2 });
	}

	public static XDocument ResolveXDocument(string value)
	{
		return ResolveXDocumentString(value, null);
	}

	public static XDocument ResolveXDocumentString(string value, string text)
	{
		return ResolveXDocument2(value, text, flag2: false);
	}

	public static XDocument ResolveXDocument2(string value, string text, bool flag2)
	{
		return ResolveXDocument3(value, text, flag2, flag3: false);
	}

	public static XDocument ResolveXDocument3(string value, string text, bool flag2, bool flag3)
	{
		XmlService7 xmlService = new XmlService7();
		xmlService.Name = text;
		xmlService.SetFlag(flag2);
		xmlService.SetFlag2(flag3);
		return (XDocument)Compute7(value, typeof(XDocument), new JsonConverter3[1] { xmlService });
	}
}
