using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class PawnIoService
{
	internal sealed class SubEntry
	{
		internal string _text;

		internal DateTime _timestamp;

		internal DateTime _timestamp2;

		internal long _length;
	}

	private readonly Dictionary<string, SubEntry> _cache = new Dictionary<string, SubEntry>(StringComparer.Ordinal);

	private string _text;

	internal int CalculateValue()
	{
		return _cache.Count;
	}

	internal string TryResolve(string value, string text, DateTime timestamp, out string text3)
	{
		text3 = null;
		if (text == null)
		{
			return null;
		}
		if ((value != "INFO" && value != "DEBUG") || text.Length > 32768)
		{
			text3 = GetText();
			return text;
		}
		string text4 = null;
		string text5 = text;
		string result = text;
		double num = 60.0;
		if (text.StartsWith("[AmdAodReadOnly] provider=", StringComparison.Ordinal))
		{
			if (_text != text)
			{
				text3 = GetText();
			}
			_text = text;
			return text;
		}
		if (text.StartsWith("[AmdAodReadOnly] object=", StringComparison.Ordinal) && text.Contains("dvalues_hresult=0x00000000;") && text.Contains("truncated_or_invalid=False;") && text.EndsWith("aod_writes=0.", StringComparison.Ordinal))
		{
			int num2 = text.IndexOf(';');
			if (num2 > 0)
			{
				text4 = text.Substring(0, num2);
			}
		}
		else if (text.StartsWith("[PawnIO] [RyzenSMU][PMTable] ", StringComparison.Ordinal))
		{
			int num3 = text.IndexOf(" success;", StringComparison.Ordinal);
			if (num3 > 0 && (text.Contains("[PMTable] resolve success;") || text.Contains("[PMTable] read success;") || text.Contains("[PMTable] update success; hresult=0x00000000;")))
			{
				text4 = text.Substring(0, num3);
			}
		}
		else if ((text.StartsWith("[PawnIO] Module opened;", StringComparison.Ordinal) || text.StartsWith("[PawnIO] Module closed;", StringComparison.Ordinal)) && text.Contains("resource=LibreHardwareMonitor.Resources.PawnIo.RyzenSMU.bin;"))
		{
			text4 = text.Substring(0, text.IndexOf(';'));
		}
		else if (text == "[AmdAutoCoPreferences] Incomplete editor values remain session-only")
		{
			text4 = "AutoCoPreferences.Incomplete";
		}
		else if (text.StartsWith("[StresserX] ipc=", StringComparison.Ordinal))
		{
			try
			{
				JObject jObject = JObject.CreateString(text.Substring(16));
				if (!((string)jObject["type"] == "ready") || !((string)jObject["product"] == "StresserX"))
				{
					goto IL_027a;
				}
				ParentModel parentModel9 = jObject["worker_version"];
				if (parentModel9 == null || parentModel9.Type != BoosterX.UI.ObjectMode.String || !(jObject["capabilities"] is JObject) || jObject["errors"] != null || jObject["reason"] != null)
				{
					goto IL_027a;
				}
				text4 = "StresserX.Ready";
				goto end_IL_01a9;
				IL_05d6:
				string text6 = (string)jObject["type"];
				if ((text6 == "stage_result" || text6 == "error") ? true : false)
				{
					text3 = GetText();
				}
				goto end_IL_01a9;
				IL_027a:
				if (!((string)jObject["type"] == "progress"))
				{
					goto IL_05d6;
				}
				ParentModel parentModel10 = jObject["v"];
				if (parentModel10 == null || parentModel10.Type != BoosterX.UI.ObjectMode.Integer || (long)jObject["v"] != 1L || !new string[4] { "active_ms", "idle_ms", "total_blocks", "total_verified" }.All(delegate(string value4)
				{
					ParentModel parentModel18 = jObject[value4];
					return parentModel18 != null && parentModel18.Type == BoosterX.UI.ObjectMode.Integer && (long)jObject[value4] >= 0L;
				}))
				{
					goto IL_05d6;
				}
				ParentModel parentModel11 = jObject["kernel"];
				if (parentModel11 == null || parentModel11.Type != BoosterX.UI.ObjectMode.String)
				{
					goto IL_05d6;
				}
				ParentModel parentModel12 = jObject["phase"];
				if (parentModel12 == null || parentModel12.Type != BoosterX.UI.ObjectMode.String)
				{
					goto IL_05d6;
				}
				ParentModel parentModel13 = jObject["errors"];
				if (parentModel13 == null || parentModel13.Type != BoosterX.UI.ObjectMode.Integer || (long)jObject["errors"] != 0L || !(jObject["threads"] is JArray jArray) || jArray.Count <= 0 || !jArray.All(delegate(ParentModel parentModel7)
				{
					if (parentModel7 is JObject)
					{
						ParentModel parentModel16 = parentModel7["errors"];
						if (parentModel16 != null && parentModel16.Type == BoosterX.UI.ObjectMode.Integer && (long)parentModel7["errors"] == 0L)
						{
							return new string[4] { "processor_group", "logical_processor", "blocks", "verified" }.All(delegate(string value2)
							{
								ParentModel parentModel17 = parentModel7[value2];
								return parentModel17 != null && parentModel17.Type == BoosterX.UI.ObjectMode.Integer && (long)parentModel7[value2] >= 0L;
							});
						}
					}
					return false;
				}))
				{
					goto IL_05d6;
				}
				ParentModel parentModel14 = jObject["run_id"];
				if (parentModel14 == null || parentModel14.Type != BoosterX.UI.ObjectMode.String)
				{
					goto IL_05d6;
				}
				ParentModel parentModel15 = jObject["stage_id"];
				if (parentModel15 == null || parentModel15.Type != BoosterX.UI.ObjectMode.String)
				{
					goto IL_05d6;
				}
				text4 = "StresserX.Progress:" + (string)jObject["run_id"] + ":" + (string)jObject["stage_id"];
				text5 = string.Join("|", jObject["kernel"], jObject["phase"], string.Join(",", jArray.Select((ParentModel parentModel8) => parentModel8["processor_group"]?.ToString() + ":" + parentModel8["logical_processor"])));
				result = string.Format("[StresserX] progress; run_id={0}; stage_id={1}; ", jObject["run_id"], jObject["stage_id"]) + string.Format("kernel={0}; phase={1}; active_ms={2}; idle_ms={3}; ", jObject["kernel"], jObject["phase"], jObject["active_ms"], jObject["idle_ms"]) + string.Format("blocks={0}; verified={1}; errors=0; targets={2}", jObject["total_blocks"], jObject["total_verified"], jArray.Count);
				num = 5.0;
				end_IL_01a9:;
			}
			catch (Exception ex) when (((ex is BoosterXException3 || ex is InvalidCastException || ex is ArgumentException || ex is OverflowException) ? 1 : 0) != 0)
			{
				return text;
			}
		}
		if (text4 == null)
		{
			if (text.StartsWith("[LibreHardware] Close requested", StringComparison.Ordinal) || text.StartsWith("[AmdRuntimeSessionSummary]", StringComparison.Ordinal))
			{
				text3 = GetText();
			}
			return text;
		}
		if (!_cache.TryGetValue(text4, out var value5))
		{
			if (_cache.Count >= 128)
			{
				text3 = GetText();
			}
			_cache[text4] = new SubEntry
			{
				_text = text5,
				_timestamp = timestamp,
				_timestamp2 = timestamp
			};
			return result;
		}
		bool flag;
		if (!(flag = value5._text != text5) && !(timestamp < value5._timestamp) && (timestamp - value5._timestamp).TotalSeconds < num)
		{
			value5._length++;
			value5._timestamp2 = timestamp;
			return null;
		}
		if (!flag && num != 5.0)
		{
			value5._length++;
			value5._timestamp2 = timestamp;
		}
		text3 = FormatText(text4, value5);
		value5._text = text5;
		value5._timestamp = timestamp;
		value5._timestamp2 = timestamp;
		value5._length = 0L;
		if (!flag && num != 5.0)
		{
			return null;
		}
		return result;
	}

	internal string GetText()
	{
		string[] array = _cache.Select((KeyValuePair<string, SubEntry> keyValuePair9) => FormatText(keyValuePair9.Key, keyValuePair9.Value)).Where((string value10) => value10 != null).ToArray();
		_cache.Clear();
		if (array.Length != 0)
		{
			return string.Join(Environment.NewLine, array);
		}
		return null;
	}

	private static string FormatText(string value, SubEntry subEntry)
	{
		if (subEntry._length != 0L)
		{
			return $"[LogCompact] key={value}; suppressed={subEntry._length}; window_start_utc={subEntry._timestamp:O}; last_utc={subEntry._timestamp2:O}";
		}
		return null;
	}
}
