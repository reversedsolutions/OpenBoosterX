using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal struct ObjectModeData
{
	private static readonly char[] _chars = new char[18]
	{
		'.', ' ', '\'', '/', '"', '[', ']', '(', ')', '\t',
		'\n', '\r', '\f', '\b', '\\', '\u0085', '\u2028', '\u2029'
	};

	internal ObjectMode _objectMode;

	internal int _count;

	internal string _text;

	internal bool _isEnabled;

	public ObjectModeData(ObjectMode objectMode)
	{
		_objectMode = objectMode;
		_isEnabled = IsValidObjectMode(objectMode);
		_count = -1;
		_text = null;
	}

	internal int CalculateValue()
	{
		switch (_objectMode)
		{
		default:
			throw new ArgumentOutOfRangeException("Type");
		case ObjectMode.Array:
		case ObjectMode.Constructor:
			return UInt64Helper2.CalculateValue((ulong)_count) + 2;
		case ObjectMode.Object:
			return _text.Length + 5;
		}
	}

	internal void BuildText(StringBuilder builder, ref StringWriter stringWriter, ref char[] chars)
	{
		switch (_objectMode)
		{
		case ObjectMode.Array:
		case ObjectMode.Constructor:
			builder.Append('[');
			builder.Append(_count);
			builder.Append(']');
			break;
		case ObjectMode.Object:
		{
			string text = _text;
			if (text.IndexOfAny(_chars) != -1)
			{
				builder.Append("['");
				if (stringWriter == null)
				{
					stringWriter = new StringWriter(builder);
				}
				JsonSerializerResultHelper.ApplyTextWriter(stringWriter, text, '\'', flag3: false, JsonSerializerResultHelper._booleanArray, (JsonSerializerResult)0, null, ref chars);
				builder.Append("']");
			}
			else
			{
				if (builder.Length > 0)
				{
					builder.Append('.');
				}
				builder.Append(text);
			}
			break;
		}
		}
	}

	internal static bool IsValidObjectMode(ObjectMode objectMode)
	{
		if (objectMode != ObjectMode.Array)
		{
			return objectMode == ObjectMode.Constructor;
		}
		return true;
	}

	internal static string FormatText(List<ObjectModeData> items, ObjectModeData? objectModeData)
	{
		int num = 0;
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				num += items[i].CalculateValue();
			}
		}
		if (objectModeData.HasValue)
		{
			num += objectModeData.GetValueOrDefault().CalculateValue();
		}
		StringBuilder stringBuilder = new StringBuilder(num);
		StringWriter stringWriter = null;
		char[] chars = null;
		if (items != null)
		{
			foreach (ObjectModeData item in items)
			{
				item.BuildText(stringBuilder, ref stringWriter, ref chars);
			}
		}
		objectModeData?.BuildText(stringBuilder, ref stringWriter, ref chars);
		return stringBuilder.ToString();
	}

	internal static string FormatTextIPathModel(IPathModel pathModel, string text, string text2)
	{
		if (!text2.EndsWith(Environment.NewLine, StringComparison.Ordinal))
		{
			text2 = text2.Trim();
			if (!text2.Validate2('.'))
			{
				text2 += ".";
			}
			text2 += " ";
		}
		text2 += "Path '{0}'".FormatText(CultureInfo.InvariantCulture, text);
		if (pathModel != null && pathModel.Validate2())
		{
			text2 += ", line {0}, position {1}".FormatTextString(CultureInfo.InvariantCulture, pathModel.CalculateValue2(), pathModel.CalculateValue3());
		}
		text2 += ".";
		return text2;
	}
}
