using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Xml.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class XmlService3
{
	private readonly Func<IReadOnlyList<EventIdModel>> _factory;

	private readonly Func<DateTime> _factory2;

	internal XmlService3(Func<IReadOnlyList<EventIdModel>> selector = null, Func<DateTime> selector2 = null)
	{
		_factory = selector ?? new Func<IReadOnlyList<EventIdModel>>(GetEventIdModel);
		_factory2 = selector2 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
	}

	internal DateTimeEntry GetDateTimeEntry()
	{
		IReadOnlyList<EventIdModel> source = _factory();
		DateTimeEntry dateTimeEntry = new DateTimeEntry();
		dateTimeEntry.SetDateTime(_factory2());
		dateTimeEntry.SetInt64(source.Where((EventIdModel eventIdModel4) => eventIdModel4.RecordId.HasValue).Select((EventIdModel eventIdModel5) => eventIdModel5.RecordId).OrderByDescending((long? value6) => value6)
			.FirstOrDefault());
		return dateTimeEntry;
	}

	internal BaselineModel GetBaselineModel()
	{
		try
		{
			IReadOnlyList<EventIdModel> readOnlyList = _factory();
			DateTimeEntry dateTimeEntry = new DateTimeEntry();
			dateTimeEntry.SetDateTime(_factory2());
			dateTimeEntry.SetInt64(readOnlyList.Where((EventIdModel eventIdModel7) => eventIdModel7.RecordId.HasValue).Select((EventIdModel eventIdModel8) => eventIdModel8.RecordId).OrderByDescending((long? value9) => value9)
				.FirstOrDefault());
			DateTimeEntry baseline = dateTimeEntry;
			BaselineModel baselineModel = new BaselineModel();
			baselineModel.Status = ((readOnlyList.Count != 0) ? MonitorAvailableNoEventsMode.MonitorAvailableHistoricalEvents : MonitorAvailableNoEventsMode.MonitorAvailableNoEvents);
			baselineModel.Baseline = baseline;
			baselineModel.SetNumber(readOnlyList.Count);
			baselineModel.SetNumberInt32(readOnlyList.Count((EventIdModel eventIdModel10) => eventIdModel10.IsProcessorRelated));
			baselineModel.SetNumber2(readOnlyList.Count((EventIdModel eventIdModel11) => string.IsNullOrWhiteSpace(eventIdModel11.ParseFailure)));
			return baselineModel;
		}
		catch (Exception ex) when (((ex is UnauthorizedAccessException || ex is SecurityException) ? 1 : 0) != 0)
		{
			BaselineModel baselineModel2 = new BaselineModel();
			baselineModel2.Status = MonitorAvailableNoEventsMode.PermissionFailure;
			baselineModel2.SetText(ex.GetType().Name);
			return baselineModel2;
		}
		catch (EventLogException ex2) when ((ex2.HResult & 0xFFFF) == 5)
		{
			BaselineModel baselineModel3 = new BaselineModel();
			baselineModel3.Status = MonitorAvailableNoEventsMode.PermissionFailure;
			baselineModel3.SetText(ex2.GetType().Name);
			return baselineModel3;
		}
		catch (Exception ex3)
		{
			BaselineModel baselineModel4 = new BaselineModel();
			baselineModel4.Status = MonitorAvailableNoEventsMode.MonitorUnavailable;
			baselineModel4.SetText(ex3.GetType().Name);
			return baselineModel4;
		}
	}

	internal IReadOnlyList<EventIdModel> ResolveEventIdModel(DateTimeEntry dateTimeEntry, DateTime timestamp, NormalizedCoreIndexModelManager input2)
	{
		if (dateTimeEntry == null)
		{
			throw new ArgumentNullException("baseline");
		}
		return _factory().Where((EventIdModel eventIdModel25) => IsValidEventIdModel(eventIdModel25, dateTimeEntry) && eventIdModel25.TimestampUtc <= timestamp).OrderBy((EventIdModel eventIdModel12) => eventIdModel12.TimestampUtc).ThenBy((EventIdModel eventIdModel13) => eventIdModel13.RecordId)
			.Select((EventIdModel eventIdModel26) => ResolveEventIdModel2(eventIdModel26, input2))
			.ToArray();
	}

	internal static EventIdModel ResolveEventIdModelString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return new EventIdModel
			{
				RawXml = value
			};
		}
		try
		{
			XDocument xDocument = XDocument.Parse(value, LoadOptions.None);
			XElement xElement20 = xDocument.Descendants().FirstOrDefault((XElement xElement14) => xElement14.Name.LocalName == "System");
			XElement xElement21 = xElement20?.Elements().FirstOrDefault((XElement xElement15) => xElement15.Name.LocalName == "EventID");
			XElement xElement22 = xElement20?.Elements().FirstOrDefault((XElement xElement16) => xElement16.Name.LocalName == "EventRecordID");
			XElement xElement23 = xElement20?.Elements().FirstOrDefault((XElement xElement17) => xElement17.Name.LocalName == "TimeCreated");
			Dictionary<string, string> map = xDocument.Descendants().Where((XElement xElement18) => xElement18.Name.LocalName == "Data").Select((XElement xElement19) => new
			{
				Name = xElement19.Attribute("Name")?.Value,
				Value = xElement19.Value
			})
				.Where(input20 => !string.IsNullOrWhiteSpace(input20.Name))
				.GroupBy(input21 => input21.Name, StringComparer.OrdinalIgnoreCase)
				.ToDictionary(grouping22 => grouping22.Key, grouping23 => grouping23.First().Value, StringComparer.OrdinalIgnoreCase);
			EventIdModel eventIdModel = new EventIdModel();
			eventIdModel.EventId = CalculateValue(xElement21?.Value);
			eventIdModel.RecordId = CreateInt64(xElement22?.Value);
			eventIdModel.TimestampUtc = ResolveDateTime(xElement23?.Attribute("SystemTime")?.Value);
			eventIdModel.ApicId = ResolveUInt32(map, new string[2] { "ApicId", "ProcessorApicId" });
			eventIdModel.ProcessorId = ResolveUInt32(map, new string[1] { "ProcessorId" });
			eventIdModel.ErrorType = FormatText(map, new string[3] { "ErrorType", "ErrorCategory", "MciStatus" });
			eventIdModel.ErrorSource = FormatText(map, new string[3] { "ErrorSource", "ErrorSourceType", "Bank" });
			eventIdModel.RawXml = value;
			return eventIdModel;
		}
		catch (Exception ex)
		{
			return new EventIdModel
			{
				RawXml = value,
				ParseFailure = ex.GetType().Name
			};
		}
	}

	private static bool IsValidEventIdModel(EventIdModel eventIdModel, DateTimeEntry dateTimeEntry)
	{
		if (dateTimeEntry.GetNullable().HasValue && eventIdModel.RecordId.HasValue)
		{
			return eventIdModel.RecordId.Value > dateTimeEntry.GetNullable().Value;
		}
		return eventIdModel.TimestampUtc >= dateTimeEntry.GetDateTime();
	}

	private static EventIdModel ResolveEventIdModel2(EventIdModel eventIdModel, NormalizedCoreIndexModelManager input1)
	{
		NormalizedCoreIndexModel normalizedCoreIndexModel = null;
		GroupModel groupModel29 = null;
		bool flag;
		if (flag = eventIdModel.IsProcessorRelated && string.IsNullOrWhiteSpace(eventIdModel.ParseFailure) && eventIdModel.ApicId.HasValue && input1 != null && input1.TryGetValue(eventIdModel.ApicId.Value, out normalizedCoreIndexModel))
		{
			groupModel29 = normalizedCoreIndexModel.LogicalProcessors.First((GroupModel groupModel28) => groupModel28.ApicId == eventIdModel.ApicId);
		}
		return new EventIdModel
		{
			EventId = eventIdModel.EventId,
			RecordId = eventIdModel.RecordId,
			TimestampUtc = eventIdModel.TimestampUtc,
			ApicId = eventIdModel.ApicId,
			ProcessorId = eventIdModel.ProcessorId,
			ErrorType = eventIdModel.ErrorType,
			ErrorSource = eventIdModel.ErrorSource,
			ParseFailure = eventIdModel.ParseFailure,
			RawXml = eventIdModel.RawXml,
			CoreCorrelation = (flag ? ((CoreCorrelationKind)1) : ((CoreCorrelationKind)0)),
			CorrelationSource = (flag ? ((CorrelationSourceKind)1) : ((CorrelationSourceKind)0)),
			CorrelationConfidence = (flag ? ((CorrelationConfidenceKind)1) : ((CorrelationConfidenceKind)0)),
			NormalizedCoreIndex = (flag ? new int?(normalizedCoreIndexModel.NormalizedCoreIndex) : null),
			WindowsGroup = groupModel29?.Group,
			WindowsLogicalProcessor = groupModel29?.Index,
			CcdIndex = (flag ? normalizedCoreIndexModel.CcdIndex : null),
			CoreIndexWithinCcd = (flag ? normalizedCoreIndexModel.CoreIndexWithinCcd : null),
			SmuCoreSelector = (flag ? normalizedCoreIndexModel.SmuCoreSelector : null)
		};
	}

	private static IReadOnlyList<EventIdModel> GetEventIdModel()
	{
		List<EventIdModel> list = new List<EventIdModel>();
		EventLogReader eventLogReader = new EventLogReader(new EventLogQuery("System", PathType.LogName, "*[System[Provider[@Name='Microsoft-Windows-WHEA-Logger']]]")
		{
			ReverseDirection = true,
			TolerateQueryErrors = true
		});
		try
		{
			for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
			{
				using (eventRecord)
				{
					EventIdModel eventIdModel = ResolveEventIdModelString(eventRecord.ToXml());
					list.Add(new EventIdModel
					{
						EventId = eventRecord.Id,
						RecordId = (eventRecord.RecordId ?? eventIdModel.RecordId),
						TimestampUtc = (eventRecord.TimeCreated?.ToUniversalTime() ?? eventIdModel.TimestampUtc),
						ApicId = eventIdModel.ApicId,
						ProcessorId = eventIdModel.ProcessorId,
						ErrorType = eventIdModel.ErrorType,
						ErrorSource = eventIdModel.ErrorSource,
						ParseFailure = eventIdModel.ParseFailure,
						RawXml = eventIdModel.RawXml
					});
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)eventLogReader).Dispose();
		}
	}

	private static string FormatText(IReadOnlyDictionary<string, string> map, string[] values)
	{
		int num = 0;
		string value;
		while (true)
		{
			if (num < values.Length)
			{
				string key = values[num];
				if (map.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return value;
	}

	private static uint? ResolveUInt32(IReadOnlyDictionary<string, string> map, string[] values)
	{
		string text = FormatText(map, values);
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		NumberStyles numberStyles = (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? NumberStyles.HexNumber : NumberStyles.Integer);
		if (!uint.TryParse((numberStyles == NumberStyles.HexNumber) ? text.Substring(2) : text, numberStyles, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	private static int CalculateValue(string value)
	{
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static long? CreateInt64(string value)
	{
		if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	private static DateTime ResolveDateTime(string value)
	{
		if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result))
		{
			return default(DateTime);
		}
		return result.ToUniversalTime();
	}
}
