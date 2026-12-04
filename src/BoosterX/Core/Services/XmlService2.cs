using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Modules.AppFeatures.Modules.EventX;

namespace BoosterX.Core;

internal sealed class XmlService2
{
	internal static string[] GetString()
	{
		return new string[2] { "System", "Application" }.Concat(EventXHelper.GetCategoryModel().Where((CategoryModel categoryModel5) => categoryModel5.Rule != null).Select((CategoryModel categoryModel6) => categoryModel6.Rule.Channel)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
	}

	internal ByteManager3Manager ResolveByteManager3Manager(DateTimeOffset timestamp, CancellationToken cancellationToken)
	{
		List<ByteManager3> list = new List<ByteManager3>();
		List<string> list2 = new List<string>();
		int num = 0;
		string[] @string = GetString();
		long count = Math.Max(1L, (long)Math.Ceiling((DateTimeOffset.Now - timestamp).TotalMilliseconds));
		string[] array = @string;
		foreach (string text in array)
		{
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				int count2;
				IReadOnlyList<ByteManager3> collection = TryResolve(text, count, cancellationToken, out count2);
				list.AddRange(collection);
				num += count2;
			}
			catch (Exception ex) when (((ex is EventLogException || ex is UnauthorizedAccessException || ex is SecurityException) ? 1 : 0) != 0)
			{
				list2.Add(text);
			}
		}
		if (list2.Count == @string.Length)
		{
			throw new EventLogException("Windows event logs are unavailable.");
		}
		ByteManager3Manager byteManager3Manager = new ByteManager3Manager();
		byteManager3Manager.SetByteManager3(list);
		byteManager3Manager.SetString(list2);
		byteManager3Manager.SetNumber(num);
		return byteManager3Manager;
	}

	internal static ByteManager3 ResolveByteManager3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Event XML is empty.", "xml");
		}
		XDocument xDocument = XDocument.Parse(value, LoadOptions.None);
		XNamespace xNamespace = "http://schemas.microsoft.com/win/2004/08/events/event";
		XElement root = xDocument.Root;
		if (root != null)
		{
			XElement xElement8 = root.Element(xNamespace + "System");
			if (xElement8 != null)
			{
				XElement xElement9 = xElement8;
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				int num = 0;
				foreach (XElement item in xDocument.Descendants(xNamespace + "Data"))
				{
					string text = item.Attribute("Name")?.Value;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = $"Data{num}";
					}
					num++;
					dictionary[text] = item.Value;
				}
				XElement xElement10 = xDocument.Root?.Element(xNamespace + "UserData");
				if (xElement10 != null)
				{
					foreach (XElement item2 in xElement10.Descendants().Where((XElement xElement7) => !xElement7.HasElements))
					{
						dictionary[item2.Name.LocalName] = item2.Value;
					}
				}
				DateTime.TryParse(xElement9.Element(xNamespace + "TimeCreated")?.Attribute("SystemTime")?.Value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result);
				string s = xElement9.Element(xNamespace + "EventID")?.Value;
				string s2 = xElement9.Element(xNamespace + "Level")?.Value;
				string s3 = xElement9.Element(xNamespace + "EventRecordID")?.Value;
				ByteManager3 byteManager = new ByteManager3();
				byteManager.SetText(xElement9.Element(xNamespace + "Channel")?.Value);
				byteManager.SetTextString(xElement9.Element(xNamespace + "Provider")?.Attribute("Name")?.Value);
				byteManager.SetNumber(int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) ? result2 : 0);
				byteManager.SetByte(byte.TryParse(s2, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3) ? new byte?(result3) : null);
				byteManager.SetInt64(long.TryParse(s3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4) ? new long?(result4) : null);
				byteManager.SetDateTime((result == default(DateTime)) ? DateTime.MinValue : result.ToLocalTime());
				byteManager.SetReadOnlyDictionary(dictionary);
				return byteManager;
			}
		}
		throw new FormatException("Event XML does not contain System data.");
	}

	private static IReadOnlyList<ByteManager3> TryResolve(string value, long count, CancellationToken cancellationToken, out int count3)
	{
		string query = FormatText(value, count);
		EventLogQuery eventQuery = new EventLogQuery(value, PathType.LogName, query)
		{
			ReverseDirection = true,
			TolerateQueryErrors = true
		};
		List<ByteManager3> list = new List<ByteManager3>();
		count3 = 0;
		using EventLogReader eventLogReader = new EventLogReader(eventQuery);
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			using EventRecord eventRecord = eventLogReader.ReadEvent();
			if (eventRecord == null)
			{
				break;
			}
			try
			{
				ByteManager3 byteManager = ResolveByteManager3(eventRecord.ToXml());
				if (Matches(byteManager))
				{
					list.Add(byteManager);
				}
			}
			catch (Exception ex) when (((ex is FormatException || ex is ArgumentException || ex is XmlException) ? 1 : 0) != 0)
			{
				count3++;
			}
			continue;
		}
		return list;
	}

	internal static bool Matches(ByteManager3 byteManager3)
	{
		if (byteManager3 == null)
		{
			return false;
		}
		byte? nullable = byteManager3.GetNullable();
		bool flag;
		if (nullable.HasValue)
		{
			byte valueOrDefault = nullable.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				flag = true;
				goto IL_002c;
			}
		}
		flag = false;
		goto IL_002c;
		IL_002c:
		if (!flag && EventXHelper.ResolveCategoryModel(byteManager3) == null)
		{
			if (flag = string.Equals(byteManager3.GetText(), "System", StringComparison.OrdinalIgnoreCase))
			{
				bool flag2;
				if (!(flag2 = string.Equals(byteManager3.GetText2(), "Display", StringComparison.OrdinalIgnoreCase) && byteManager3.GetNumber() == 4101))
				{
					bool flag3;
					if (flag3 = string.Equals(byteManager3.GetText2(), "Microsoft-Windows-DistributedCOM", StringComparison.OrdinalIgnoreCase))
					{
						int number = byteManager3.GetNumber();
						bool flag4 = ((number == 10010 || number == 10016) ? true : false);
						flag3 = flag4;
					}
					flag2 = flag3;
				}
				bool flag5;
				if (!(flag5 = flag2))
				{
					bool flag3;
					if (flag3 = string.Equals(byteManager3.GetText2(), "Microsoft-Windows-WHEA-Logger", StringComparison.OrdinalIgnoreCase))
					{
						int number = byteManager3.GetNumber();
						bool flag4 = (uint)(number - 17) <= 3u;
						flag3 = flag4;
					}
					flag5 = flag3;
				}
				flag = flag5;
			}
			return flag;
		}
		return true;
	}

	internal static string FormatText(string value, long count)
	{
		bool isEnabled = value == "System" || value == "Application";
		int[] array = EventXHelper.GetCategoryModel().Where((CategoryModel categoryModel2) => categoryModel2.Rule != null && categoryModel2.Rule.Channel == value && (!isEnabled || categoryModel2.Rule.Levels.Any((byte data8) => data8 > 3))).SelectMany((CategoryModel categoryModel9) => categoryModel9.Rule.EventIds)
			.Distinct()
			.OrderBy((int value10) => value10)
			.ToArray();
		string text = string.Join(" or ", array.Select((int value11) => "EventID=" + value11.ToString(CultureInfo.InvariantCulture)));
		if (isEnabled)
		{
			text = "Level=1 or Level=2 or Level=3" + ((array.Length != 0) ? (" or " + text) : string.Empty);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "EventID=65536";
		}
		return "*[System[TimeCreated[timediff(@SystemTime) <= " + Math.Max(1L, count).ToString(CultureInfo.InvariantCulture) + "] and (" + text + ")]]";
	}
}
