using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal sealed class KnowledgeModel
{
	private readonly BoosterX.Core.KnowledgeModel _hasKnowledgeCorrelation;

	private string _technicalDetails;

	public TitleModel Knowledge { get; }

	public bool HasKnowledge => Knowledge != null;

	public bool HasKnowledgeCorrelation
	{
		get
		{
			if (HasKnowledge)
			{
				return !string.IsNullOrWhiteSpace(_hasKnowledgeCorrelation.GetText5());
			}
			return false;
		}
	}

	public string KnowledgeCorrelation
	{
		get
		{
			if (!HasKnowledgeCorrelation)
			{
				return string.Empty;
			}
			return FormatTextString("EventXApplicationCrashGpuSummary", new object[1] { _hasKnowledgeCorrelation.GetText5() });
		}
	}

	public string AccentColor => _hasKnowledgeCorrelation.GetEventXSeverity() switch
	{
		EventXSeverity.Attention => "#FFC93F", 
		EventXSeverity.Critical => "#D93B3B", 
		_ => "#607296", 
	};

	public string Title
	{
		get
		{
			switch (_hasKnowledgeCorrelation.Type)
			{
			default:
				return FormatTextString("EventXGenericTitle", new object[2]
				{
					_hasKnowledgeCorrelation.GetText(),
					_hasKnowledgeCorrelation.GetNumber()
				});
			case ApplicationCrashMode.ApplicationCrash:
				return FormatTextString("EventXApplicationCrashTitle", new object[1] { _hasKnowledgeCorrelation.GetText2() });
			case ApplicationCrashMode.DisplayDriver:
				return LocalizationService.GetString("EventXDisplayDriverTitle");
			case ApplicationCrashMode.HardwareWhea:
				return LocalizationService.GetString("EventXWheaTitle");
			case ApplicationCrashMode.UnexpectedShutdown:
				return LocalizationService.GetString("EventXUnexpectedShutdownTitle");
			case ApplicationCrashMode.Storage:
				return LocalizationService.GetString("EventXStorageTitle");
			case ApplicationCrashMode.ServiceFailure:
				return FormatTextString("EventXServiceFailureTitle", new object[1] { _hasKnowledgeCorrelation.GetText2() });
			case ApplicationCrashMode.Dcom:
				if (_hasKnowledgeCorrelation.GetNumber() == 10010)
				{
					return FormatTextString("EventXDcomTimeoutTitleNamed", new object[1] { GetText2() ?? LocalizationService.GetString("EventXDcomUnknownComponent") });
				}
				if (!string.IsNullOrWhiteSpace(GetText2()))
				{
					return FormatTextString("EventXDcomTitleNamed", new object[1] { GetText2() });
				}
				return LocalizationService.GetString("EventXDcomTitle");
			}
		}
	}

	public string Summary
	{
		get
		{
			string text = Knowledge?.Summary;
			if (text == null)
			{
				text = _hasKnowledgeCorrelation.Type switch
				{
					ApplicationCrashMode.ApplicationCrash => string.IsNullOrWhiteSpace(_hasKnowledgeCorrelation.GetText5()) ? LocalizationService.GetString("EventXApplicationCrashSummary") : FormatTextString("EventXApplicationCrashGpuSummary", new object[1] { _hasKnowledgeCorrelation.GetText5() }), 
					ApplicationCrashMode.DisplayDriver => LocalizationService.GetString("EventXDisplayDriverSummary"), 
					ApplicationCrashMode.HardwareWhea => LocalizationService.GetString("EventXWheaSummary"), 
					ApplicationCrashMode.UnexpectedShutdown => LocalizationService.GetString("EventXUnexpectedShutdownSummary"), 
					ApplicationCrashMode.Storage => LocalizationService.GetString("EventXStorageSummary"), 
					ApplicationCrashMode.ServiceFailure => LocalizationService.GetString("EventXServiceFailureSummary"), 
					ApplicationCrashMode.Dcom => (_hasKnowledgeCorrelation.GetNumber() != 10010) ? LocalizationService.GetString("EventXKbDcomSummary") : FormatTextString("EventXDcomTimeoutSummaryNamed", new object[1] { GetText2() ?? LocalizationService.GetString("EventXDcomUnknownComponent") }), 
					_ => LocalizationService.GetString("EventXGenericSummary"), 
				};
			}
			return text;
		}
	}

	public string Recommendation
	{
		get
		{
			string text = Knowledge?.Checks;
			if (text == null)
			{
				text = _hasKnowledgeCorrelation.Type switch
				{
					ApplicationCrashMode.ApplicationCrash => string.IsNullOrWhiteSpace(_hasKnowledgeCorrelation.GetText5()) ? LocalizationService.GetString("EventXApplicationCrashRecommendation") : LocalizationService.GetString("EventXApplicationCrashGpuRecommendation"), 
					ApplicationCrashMode.DisplayDriver => LocalizationService.GetString("EventXDisplayDriverRecommendation"), 
					ApplicationCrashMode.HardwareWhea => LocalizationService.GetString("EventXWheaRecommendation"), 
					ApplicationCrashMode.UnexpectedShutdown => LocalizationService.GetString("EventXUnexpectedShutdownRecommendation"), 
					ApplicationCrashMode.Storage => LocalizationService.GetString("EventXStorageRecommendation"), 
					ApplicationCrashMode.ServiceFailure => LocalizationService.GetString("EventXServiceFailureRecommendation"), 
					ApplicationCrashMode.Dcom => (_hasKnowledgeCorrelation.GetNumber() != 10010) ? LocalizationService.GetString("EventXKbDcomRecommendation") : LocalizationService.GetString("EventXDcomTimeoutRecommendation"), 
					_ => LocalizationService.GetString("EventXGenericRecommendation"), 
				};
			}
			return text;
		}
	}

	public string SeverityText => _hasKnowledgeCorrelation.GetEventXSeverity() switch
	{
		EventXSeverity.Attention => LocalizationService.GetString("EventXSeverityAttention"), 
		EventXSeverity.Critical => LocalizationService.GetString("EventXSeverityCritical"), 
		_ => LocalizationService.GetString("EventXSeverityInformation"), 
	};

	public string ConfidenceText
	{
		get
		{
			string text = _hasKnowledgeCorrelation.GetKnowledgeKind() switch
			{
				(KnowledgeKind)1 => LocalizationService.GetString("EventXConfidenceMedium"), 
				(KnowledgeKind)0 => LocalizationService.GetString("EventXConfidenceHigh"), 
				_ => LocalizationService.GetString("EventXConfidenceLow"), 
			};
			return FormatTextString("EventXConfidenceFormat", new object[1] { text });
		}
	}

	public string OccurrenceText
	{
		get
		{
			if (_hasKnowledgeCorrelation.GetNumber2() != 1)
			{
				return FormatTextString("EventXOccurrenceCount", new object[1] { _hasKnowledgeCorrelation.GetNumber2() });
			}
			return LocalizationService.GetString("EventXSingleOccurrence");
		}
	}

	public string LastSeenText => FormatTextString("EventXLastSeen", new object[1] { _hasKnowledgeCorrelation.GetDateTime2().ToString("g", CultureInfo.CurrentCulture) });

	public string RecurringText
	{
		get
		{
			if (!_hasKnowledgeCorrelation.Validate())
			{
				return LocalizationService.GetString("EventXNotRecurring");
			}
			return LocalizationService.GetString("EventXRecurring");
		}
	}

	public string TechnicalDetails => _technicalDetails ?? (_technicalDetails = GetText3());

	public bool HasDcomTrace => _hasKnowledgeCorrelation.GetServersModel() != null;

	public string DcomServer => _hasKnowledgeCorrelation.GetServersModel()?.GetText();

	public IEnumerable<SourceModel6> DcomTraceSteps
	{
		get
		{
			if (_hasKnowledgeCorrelation.GetServersModel() != null)
			{
				return _hasKnowledgeCorrelation.GetServersModel().GetList();
			}
			return Array.Empty<SourceModel6>();
		}
	}

	internal KnowledgeModel(BoosterX.Core.KnowledgeModel knowledgeModel)
	{
		_hasKnowledgeCorrelation = knowledgeModel ?? throw new ArgumentNullException("incident");
		Knowledge = ((knowledgeModel.Knowledge == null) ? null : new TitleModel(knowledgeModel.Knowledge));
	}

	internal EventXSeverity GetEventXSeverity()
	{
		return _hasKnowledgeCorrelation.GetEventXSeverity();
	}

	public string GetText()
	{
		if (!_hasKnowledgeCorrelation.GetFlag())
		{
			return LocalizationService.GetString("EventXRecommendationLabel");
		}
		return LocalizationService.GetString("EventXAssessmentLabel");
	}

	public string GetText2()
	{
		return _hasKnowledgeCorrelation.GetServersModel()?.DisplayName;
	}

	private string GetText3()
	{
		ByteManager3 byteManager = _hasKnowledgeCorrelation.GetByteManager3();
		if (byteManager == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>(4);
		list.Add(FormatTextString("EventXTechnicalProviderFormat", new object[1] { byteManager.GetText2() }));
		list.Add(FormatTextString("EventXTechnicalEventIdFormat", new object[1] { byteManager.GetNumber() }));
		list.Add(FormatTextString("EventXTechnicalChannelFormat", new object[1] { FormatText(byteManager.GetText()) }));
		list.Add(FormatTextString("EventXTechnicalOccurrencesFormat", new object[1] { _hasKnowledgeCorrelation.GetNumber2() }));
		List<string> list2 = list;
		if (byteManager.GetNullable2().HasValue)
		{
			list2.Add(FormatTextString("EventXTechnicalRecordIdFormat", new object[1] { byteManager.GetNullable2().Value }));
		}
		if (!string.IsNullOrWhiteSpace(_hasKnowledgeCorrelation.GetText5()))
		{
			list2.Add(FormatTextString("EventXTechnicalCorrelatedProviderFormat", new object[1] { _hasKnowledgeCorrelation.GetText5() }));
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = byteManager.GetReadOnlyDictionary();
		object obj;
		if (readOnlyDictionary != null)
		{
			obj = readOnlyDictionary.Take(8);
			if (obj != null)
			{
				goto IL_013e;
			}
		}
		obj = Array.Empty<KeyValuePair<string, string>>();
		goto IL_013e;
		IL_013e:
		foreach (KeyValuePair<string, string> item in (IEnumerable<KeyValuePair<string, string>>)obj)
		{
			if (!string.IsNullOrWhiteSpace(item.Value))
			{
				list2.Add(item.Key + ": " + item.Value);
			}
		}
		return string.Join(Environment.NewLine, list2);
	}

	internal static string FormatText(string value)
	{
		if (string.Equals(value, "System", StringComparison.OrdinalIgnoreCase))
		{
			return LocalizationService.GetString("EventXChannelSystem");
		}
		if (string.Equals(value, "Application", StringComparison.OrdinalIgnoreCase))
		{
			return LocalizationService.GetString("EventXChannelApplication");
		}
		return value;
	}

	private static string FormatTextString(string value, object[] args)
	{
		return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString(value), args);
	}
}
