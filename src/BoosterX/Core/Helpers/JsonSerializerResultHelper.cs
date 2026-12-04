using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal static class JsonSerializerResultHelper
{
	internal static readonly bool[] _booleanArray;

	internal static readonly bool[] _booleanArray2;

	internal static readonly bool[] _booleanArray3;

	static JsonSerializerResultHelper()
	{
		_booleanArray = new bool[128];
		_booleanArray2 = new bool[128];
		_booleanArray3 = new bool[128];
		IList<char> list = new List<char> { '\n', '\r', '\t', '\\', '\f', '\b' };
		for (int i = 0; i < 32; i++)
		{
			list.Add((char)i);
		}
		foreach (char item in list.Union(new char[1] { '\'' }))
		{
			_booleanArray[(uint)item] = true;
		}
		foreach (char item2 in list.Union(new char[1] { '"' }))
		{
			_booleanArray2[(uint)item2] = true;
		}
		foreach (char item3 in list.Union(new char[5] { '"', '\'', '<', '>', '&' }))
		{
			_booleanArray3[(uint)item3] = true;
		}
	}

	public static bool[] ResolveBoolean(JsonSerializerResult jsonSerializerResult, char ch1)
	{
		if (jsonSerializerResult == (JsonSerializerResult)2)
		{
			return _booleanArray3;
		}
		if (ch1 == '"')
		{
			return _booleanArray2;
		}
		return _booleanArray;
	}

	public static bool Validate(string value, bool[] booleanArray)
	{
		if (value == null)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < value.Length)
			{
				char c = value[num];
				if (c >= booleanArray.Length || booleanArray[(uint)c])
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static void ApplyTextWriter(TextWriter writer, string text, char ch2, bool flag3, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, BoosterX.Core.IBoosterXService8<char> boosterXService8, ref char[] chars)
	{
		if (flag3)
		{
			writer.Write(ch2);
		}
		if (!StringUtils.Validate(text))
		{
			int num = CalculateValue(text, booleanArray, jsonSerializerResult);
			if (num == -1)
			{
				writer.Write(text);
			}
			else
			{
				if (num != 0)
				{
					if (chars == null || chars.Length < num)
					{
						chars = CharHelper.ResolveCharBoosterXService8(boosterXService8, num, chars);
					}
					text.CopyTo(0, chars, 0, num);
					writer.Write(chars, 0, num);
				}
				int num2;
				for (int i = num; i < text.Length; i++)
				{
					char c = text[i];
					if (c < booleanArray.Length && !booleanArray[(uint)c])
					{
						continue;
					}
					string text2;
					switch (c)
					{
					case '\\':
						text2 = "\\\\";
						break;
					case '\b':
						text2 = "\\b";
						break;
					case '\t':
						text2 = "\\t";
						break;
					case '\n':
						text2 = "\\n";
						break;
					case '\f':
						text2 = "\\f";
						break;
					case '\r':
						text2 = "\\r";
						break;
					default:
						if (c >= booleanArray.Length && jsonSerializerResult != (JsonSerializerResult)1)
						{
							text2 = null;
							break;
						}
						if (c == '\'' && jsonSerializerResult != (JsonSerializerResult)2)
						{
							text2 = "\\'";
							break;
						}
						if (c == '"' && jsonSerializerResult != (JsonSerializerResult)2)
						{
							text2 = "\\\"";
							break;
						}
						if (chars == null || chars.Length < 6)
						{
							chars = CharHelper.ResolveCharBoosterXService8(boosterXService8, 6, chars);
						}
						StringUtils.ApplyChar(c, chars);
						text2 = "!";
						break;
					case '\u2029':
						text2 = "\\u2029";
						break;
					case '\u2028':
						text2 = "\\u2028";
						break;
					case '\u0085':
						text2 = "\\u0085";
						break;
					}
					if (text2 == null)
					{
						continue;
					}
					bool flag4 = string.Equals(text2, "!", StringComparison.Ordinal);
					if (i > num)
					{
						num2 = i - num + (flag4 ? 6 : 0);
						int num3 = (flag4 ? 6 : 0);
						if (chars == null || chars.Length < num2)
						{
							char[] array = CharHelper.ResolveChar(boosterXService8, num2);
							if (flag4)
							{
								Array.Copy(chars, array, 6);
							}
							CharHelper.ApplyBoosterXService8(boosterXService8, chars);
							chars = array;
						}
						text.CopyTo(num, chars, num3, num2 - num3);
						writer.Write(chars, num3, num2 - num3);
					}
					num = i + 1;
					if (!flag4)
					{
						writer.Write(text2);
					}
					else
					{
						writer.Write(chars, 0, 6);
					}
				}
				num2 = text.Length - num;
				if (num2 > 0)
				{
					if (chars == null || chars.Length < num2)
					{
						chars = CharHelper.ResolveCharBoosterXService8(boosterXService8, num2, chars);
					}
					text.CopyTo(num, chars, 0, num2);
					writer.Write(chars, 0, num2);
				}
			}
		}
		if (flag3)
		{
			writer.Write(ch2);
		}
	}

	public static string FormatText(string value, char ch1, bool flag2, JsonSerializerResult jsonSerializerResult)
	{
		bool[] booleanArray = ResolveBoolean(jsonSerializerResult, ch1);
		using StringWriter stringWriter = StringUtils.CreateStringWriter(value?.Length ?? 16);
		char[] chars = null;
		ApplyTextWriter(stringWriter, value, ch1, flag2, booleanArray, jsonSerializerResult, null, ref chars);
		return stringWriter.ToString();
	}

	private static int CalculateValue(string value, bool[] booleanArray, JsonSerializerResult jsonSerializerResult)
	{
		int num = 0;
		while (true)
		{
			if (num != value.Length)
			{
				char c = value[num];
				if (c < booleanArray.Length)
				{
					if (booleanArray[(uint)c])
					{
						return num;
					}
				}
				else
				{
					if (jsonSerializerResult == (JsonSerializerResult)1)
					{
						return num;
					}
					if (c == '\u0085' || c == '\u2028' || c == '\u2029')
					{
						break;
					}
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	public static Task ApplyTextWriterAsync(TextWriter writer, string text, char ch2, bool flag3, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, TextWriterTopModel textWriterTopModel, char[] chars, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		if (flag3)
		{
			return ApplyTextWriterAsyncTextWriter(writer, text, ch2, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken);
		}
		if (StringUtils.Validate(text))
		{
			return cancellationToken.ApplyCancellationTokenAsync() ?? BooleanExtensions._task;
		}
		return ApplyTextWriterAsync2(writer, text, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken);
	}

	private static Task ApplyTextWriterAsyncTextWriter(TextWriter writer, string text, char ch2, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, TextWriterTopModel textWriterTopModel, char[] chars, CancellationToken cancellationToken)
	{
		Task task = writer.ApplyTextWriterAsync(ch2, cancellationToken);
		if (!task.IsValidTask())
		{
			return ApplyTaskAsync(task, writer, text, ch2, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken);
		}
		if (!StringUtils.Validate(text))
		{
			task = ApplyTextWriterAsync2(writer, text, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken);
			if (task.IsValidTask())
			{
				return writer.ApplyTextWriterAsync(ch2, cancellationToken);
			}
		}
		return ApplyTaskAsyncTask(task, writer, ch2, cancellationToken);
	}

	private static async Task ApplyTaskAsync(Task task, TextWriter writer, string text2, char ch3, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, TextWriterTopModel textWriterTopModel, char[] chars, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		if (!StringUtils.Validate(text2))
		{
			await ApplyTextWriterAsync2(writer, text2, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		await writer.WriteAsync(ch3).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task ApplyTaskAsyncTask(Task task, TextWriter writer, char ch2, CancellationToken cancellationToken)
	{
		await task.ConfigureAwait(continueOnCapturedContext: false);
		await writer.ApplyTextWriterAsync(ch2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static Task ApplyTextWriterAsync2(TextWriter writer, string text, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, TextWriterTopModel textWriterTopModel, char[] chars, CancellationToken cancellationToken)
	{
		int num = CalculateValue(text, booleanArray, jsonSerializerResult);
		if (num != -1)
		{
			return ApplyTextWriterAsync3(writer, text, num, booleanArray, jsonSerializerResult, textWriterTopModel, chars, cancellationToken);
		}
		return writer.ApplyTextWriterAsyncTextWriter(text, cancellationToken);
	}

	private static async Task ApplyTextWriterAsync3(TextWriter writer, string text, int count2, bool[] booleanArray, JsonSerializerResult jsonSerializerResult, TextWriterTopModel textWriterTopModel, char[] chars, CancellationToken cancellationToken)
	{
		if (chars == null || chars.Length < count2)
		{
			chars = textWriterTopModel.ResolveChar(count2, 6);
		}
		if (count2 != 0)
		{
			text.CopyTo(0, chars, 0, count2);
			await writer.ApplyTextWriterAsync2(chars, 0, count2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		bool flag = false;
		string text2 = null;
		int num;
		for (int i = count2; i < text.Length; i++)
		{
			char c = text[i];
			if (c < booleanArray.Length && !booleanArray[(uint)c])
			{
				continue;
			}
			switch (c)
			{
			case '\\':
				text2 = "\\\\";
				break;
			case '\b':
				text2 = "\\b";
				break;
			case '\t':
				text2 = "\\t";
				break;
			case '\n':
				text2 = "\\n";
				break;
			case '\f':
				text2 = "\\f";
				break;
			case '\r':
				text2 = "\\r";
				break;
			default:
				if (c >= booleanArray.Length && jsonSerializerResult != (JsonSerializerResult)1)
				{
					continue;
				}
				if (c == '\'' && jsonSerializerResult != (JsonSerializerResult)2)
				{
					text2 = "\\'";
					break;
				}
				if (c == '"' && jsonSerializerResult != (JsonSerializerResult)2)
				{
					text2 = "\\\"";
					break;
				}
				if (chars.Length < 6)
				{
					chars = textWriterTopModel.ResolveChar(6, 0);
				}
				StringUtils.ApplyChar(c, chars);
				flag = true;
				break;
			case '\u2029':
				text2 = "\\u2029";
				break;
			case '\u2028':
				text2 = "\\u2028";
				break;
			case '\u0085':
				text2 = "\\u0085";
				break;
			}
			if (i > count2)
			{
				num = i - count2 + (flag ? 6 : 0);
				int num2 = (flag ? 6 : 0);
				if (chars.Length < num)
				{
					chars = textWriterTopModel.ResolveChar(num, 6);
				}
				text.CopyTo(count2, chars, num2, num - num2);
				await writer.ApplyTextWriterAsync2(chars, num2, num - num2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			count2 = i + 1;
			if (!flag)
			{
				await writer.ApplyTextWriterAsyncTextWriter(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				continue;
			}
			await writer.ApplyTextWriterAsync2(chars, 0, 6, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			flag = false;
		}
		num = text.Length - count2;
		if (num != 0)
		{
			if (chars.Length < num)
			{
				chars = textWriterTopModel.ResolveChar(num, 0);
			}
			text.CopyTo(count2, chars, 0, num);
			await writer.ApplyTextWriterAsync2(chars, 0, num, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public static bool TryGetValue(JsonTextReader jsonTextReader, out DateTime timestamp, out string text2)
	{
		timestamp = default(DateTime);
		text2 = null;
		if (TryGetValueJsonTextReader(jsonTextReader, out var count, out text2) && count.HasValue)
		{
			if (!TryGetValueJsonTextReader(jsonTextReader, out var count2, out text2))
			{
				return false;
			}
			if (count2.HasValue)
			{
				List<long> list = new List<long> { count.Value, count2.Value };
				while (true)
				{
					if (TryGetValueJsonTextReader(jsonTextReader, out var count3, out text2))
					{
						if (!count3.HasValue)
						{
							break;
						}
						list.Add(count3.Value);
						continue;
					}
					return false;
				}
				if (list.Count > 7)
				{
					text2 = "Unexpected number of arguments when reading date constructor.";
					return false;
				}
				while (list.Count < 7)
				{
					list.Add(0L);
				}
				timestamp = new DateTime((int)list[0], (int)list[1] + 1, (int)((list[2] == 0L) ? 1 : list[2]), (int)list[3], (int)list[4], (int)list[5], (int)list[6]);
			}
			else
			{
				timestamp = DateTimeExtensions2.CreateDateTime(count.Value);
			}
			return true;
		}
		text2 = text2 ?? "Date constructor has no arguments.";
		return false;
	}

	private static bool TryGetValueJsonTextReader(JsonTextReader jsonTextReader, out long? count, out string text2)
	{
		count = null;
		text2 = null;
		if (!jsonTextReader.Validate())
		{
			text2 = "Unexpected end when reading date constructor.";
			return false;
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.EndConstructor)
		{
			return true;
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.Integer)
		{
			text2 = "Unexpected token when reading date constructor. Expected Integer, got " + jsonTextReader.GetJsonToken();
			return false;
		}
		count = (long)jsonTextReader.Value;
		return true;
	}
}
