using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class ModuleNameHelper
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(30.0);

	internal static IncidentsModel ResolveIncidentsModel(IEnumerable<ByteManager3> items)
	{
		ByteManager3[] array;
		if (items != null)
		{
			array = items.Where((ByteManager3 byteManager310) => byteManager310 != null).OrderBy((ByteManager3 byteManager311) => byteManager311.GetDateTime()).ToArray();
			if (array != null)
			{
				goto IL_0063;
			}
		}
		array = Array.Empty<ByteManager3>();
		goto IL_0063;
		IL_0063:
		ByteManager3[] array2 = array;
		HashSet<ByteManager3> _set = new HashSet<ByteManager3>();
		List<KnowledgeModel> list = new List<KnowledgeModel>();
		EventXTraceProvider eventXTraceProvider = new EventXTraceProvider();
		ByteManager3[] source = array2.Where(IsValidByteManager34).ToArray();
		foreach (IGrouping<string, ByteManager3> item in array2.Where(IsValidByteManager3).ToArray().GroupBy(FormatText))
		{
			ByteManager3[] byteManager3Array = item.ToArray();
			ByteManager3[] array3 = source.Where((ByteManager3 byteManager32) => byteManager3Array.Any((ByteManager3 byteManager37) => Math.Abs((byteManager32.GetDateTime() - byteManager37.GetDateTime()).TotalSeconds) <= _duration.TotalSeconds)).ToArray();
			foreach (ByteManager3 item2 in byteManager3Array.Concat(array3))
			{
				_set.Add(item2);
			}
			ByteManager3 byteManager321 = byteManager3Array[0];
			string text = FormatTextByteManager3(byteManager321);
			string text2 = byteManager321.FormatText(new string[3] { "ModuleName", "FaultingModuleName", "Data3" });
			string text3 = byteManager321.FormatText(new string[2] { "ExceptionCode", "Data6" });
			bool flag = Validate(text2);
			list.Add(ResolveKnowledgeModel(ApplicationCrashMode.ApplicationCrash, EventXSeverity.Attention, (array3.Length != 0 || flag) ? ((!flag) ? ((KnowledgeKind)1) : ((KnowledgeKind)0)) : ((KnowledgeKind)0), byteManager3Array, text, text2, text3, ByteHelper.Compute2(array3)?.GetText2(), flag8: false, array3, eventXTraceProvider));
			foreach (ByteManager3 item3 in array2.Where((ByteManager3 byteManager33) => IsValidByteManager32(byteManager33) && IsValidByteManager33(byteManager33, byteManager3Array) && byteManager3Array.Any((ByteManager3 byteManager320) => Math.Abs((byteManager33.GetDateTime() - byteManager320.GetDateTime()).TotalSeconds) <= _duration.TotalSeconds)))
			{
				_set.Add(item3);
			}
		}
		foreach (IGrouping<string, ByteManager3> item4 in array2.Where((ByteManager3 byteManager35) => !_set.Contains(byteManager35)).GroupBy(FormatText))
		{
			ByteManager3[] array4 = item4.ToArray();
			ByteManager3 byteManager322 = array4[0];
			var (applicationCrashMode, eventXSeverity, knowledgeKind, flag2) = ResolveValueTuple(byteManager322);
			list.Add(ResolveKnowledgeModel(applicationCrashMode, eventXSeverity, knowledgeKind, array4, FormatText2(byteManager322, applicationCrashMode), byteManager322.FormatText(new string[3] { "ModuleName", "FaultingModuleName", "Data3" }), byteManager322.FormatText(new string[2] { "ExceptionCode", "Data6" }), null, flag2, null, eventXTraceProvider));
		}
		IncidentsModel incidentsModel = new IncidentsModel();
		incidentsModel.SetNumber(array2.Length);
		incidentsModel.Incidents = list.OrderBy((KnowledgeModel knowledgeModel12) => knowledgeModel12.GetEventXSeverity()).ThenByDescending((KnowledgeModel knowledgeModel13) => knowledgeModel13.Validate()).ThenByDescending((KnowledgeModel knowledgeModel14) => knowledgeModel14.GetDateTime2())
			.ToArray();
		return incidentsModel;
	}

	internal static string FormatText(ByteManager3 byteManager3)
	{
		ApplicationCrashMode item = ResolveValueTuple(byteManager3).Item1;
		string text = FormatText2(byteManager3, item) ?? string.Empty;
		string text2 = byteManager3.FormatText(new string[3] { "ModuleName", "FaultingModuleName", "Data3" }) ?? string.Empty;
		string text3 = byteManager3.FormatText(new string[2] { "ExceptionCode", "Data6" }) ?? string.Empty;
		string text4 = byteManager3.FormatText(new string[6] { "DeviceId", "DeviceID", "ErrorSource", "Bus", "Segment", "Slot" }) ?? string.Empty;
		string[] obj = new string[9]
		{
			byteManager3.GetText() ?? string.Empty,
			byteManager3.GetText2() ?? string.Empty,
			byteManager3.GetNumber().ToString(CultureInfo.InvariantCulture),
			text,
			text2,
			text3,
			text4,
			byteManager3.FormatText(new string[1] { "BugcheckCode" }) ?? string.Empty,
			null
		};
		CategoryModel categoryModel = EventXHelper.ResolveCategoryModel(byteManager3);
		string text5;
		if (categoryModel != null)
		{
			text5 = categoryModel.Id;
			if (text5 != null)
			{
				goto IL_014d;
			}
		}
		text5 = string.Empty;
		goto IL_014d;
		IL_014d:
		obj[8] = text5;
		return string.Join("|", obj).ToUpperInvariant();
	}

	private static KnowledgeModel ResolveKnowledgeModel(ApplicationCrashMode applicationCrashMode, EventXSeverity eventXSeverity, KnowledgeKind knowledgeKind, IReadOnlyList<ByteManager3> items, string text4, string text5, string text6, string text7, bool flag8, IReadOnlyList<ByteManager3> items2, EventXTraceProvider eventXTraceProvider)
	{
		ByteManager3 byteManager317 = items[0];
		CategoryModel categoryModel = EventXHelper.ResolveCategoryModel(byteManager317);
		KnowledgeModel knowledgeModel = new KnowledgeModel();
		knowledgeModel.Type = applicationCrashMode;
		knowledgeModel.SetEventXSeverity((categoryModel?.Rule?.Severity).GetValueOrDefault(eventXSeverity));
		knowledgeModel.SetKnowledgeKind(knowledgeKind);
		knowledgeModel.SetText(byteManager317.GetText2());
		knowledgeModel.SetNumber(byteManager317.GetNumber());
		knowledgeModel.SetTextString(string.IsNullOrWhiteSpace(text4) ? byteManager317.GetText2() : text4);
		knowledgeModel.SetText2(text5);
		knowledgeModel.SetText3(text6);
		knowledgeModel.SetText4(text7);
		knowledgeModel.SetText5(byteManager317.FormatText(new string[3] { "param4", "CLSID", "Data3" }));
		knowledgeModel.SetText6(byteManager317.FormatText(new string[4] { "param5", "APPID", "AppID", "Data4" }));
		knowledgeModel.SetNumberInt32(items.Count);
		knowledgeModel.SetDateTime(items.Min((ByteManager3 byteManager315) => byteManager315.GetDateTime()));
		knowledgeModel.SetDateTime2(items.Max((ByteManager3 byteManager316) => byteManager316.GetDateTime()));
		knowledgeModel.SetFlag(flag8);
		knowledgeModel.SetByteManager3(byteManager317);
		knowledgeModel.Knowledge = categoryModel;
		knowledgeModel.SetByteManager32(items2 ?? Array.Empty<ByteManager3>());
		knowledgeModel.SetServersModel((applicationCrashMode != ApplicationCrashMode.Dcom) ? null : eventXTraceProvider?.ResolveServersModel(byteManager317.FormatText(new string[3] { "param4", "CLSID", "Data3" }), byteManager317.FormatText(new string[4] { "param5", "APPID", "AppID", "Data4" }), CancellationToken.None));
		return knowledgeModel;
	}

	private static (ApplicationCrashMode, EventXSeverity, KnowledgeKind, bool) ResolveValueTuple(ByteManager3 byteManager3)
	{
		if (IsValidByteManager3(byteManager3))
		{
			return (ApplicationCrashMode.ApplicationCrash, EventXSeverity.Attention, (KnowledgeKind)0, false);
		}
		if (IsValidByteManager34(byteManager3))
		{
			return (ApplicationCrashMode.DisplayDriver, EventXSeverity.Attention, (KnowledgeKind)0, false);
		}
		if (MatchesByteManager3(byteManager3, "Microsoft-Windows-WHEA-Logger"))
		{
			int number = byteManager3.GetNumber();
			bool flag = ((number == 18 || number == 20) ? true : false);
			EventXSeverity item = ((!flag) ? EventXSeverity.Attention : EventXSeverity.Critical);
			return (ApplicationCrashMode.HardwareWhea, item, (KnowledgeKind)0, false);
		}
		if ((MatchesByteManager3(byteManager3, "Microsoft-Windows-Kernel-Power") && byteManager3.GetNumber() == 41) || (MatchesByteManager3(byteManager3, "Microsoft-Windows-WER-SystemErrorReporting") && byteManager3.GetNumber() == 1001))
		{
			return (ApplicationCrashMode.UnexpectedShutdown, EventXSeverity.Critical, (KnowledgeKind)0, false);
		}
		if (Matches(byteManager3))
		{
			return (ApplicationCrashMode.Storage, EventXSeverity.Critical, (KnowledgeKind)0, false);
		}
		if (MatchesByteManager3(byteManager3, "Service Control Manager"))
		{
			return (ApplicationCrashMode.ServiceFailure, EventXSeverity.Attention, (KnowledgeKind)0, false);
		}
		if (MatchesByteManager3(byteManager3, "Microsoft-Windows-DistributedCOM") && byteManager3.GetNumber() == 10016)
		{
			return (ApplicationCrashMode.Dcom, EventXSeverity.Informational, (KnowledgeKind)1, false);
		}
		if (MatchesByteManager3(byteManager3, "Microsoft-Windows-DistributedCOM") && byteManager3.GetNumber() == 10010)
		{
			return (ApplicationCrashMode.Dcom, EventXSeverity.Attention, (KnowledgeKind)1, false);
		}
		return (ApplicationCrashMode.Generic, EventXSeverity.Attention, (KnowledgeKind)2, false);
	}

	private static bool IsValidByteManager3(ByteManager3 byteManager3)
	{
		if (MatchesByteManager3(byteManager3, "Application Error") && byteManager3.GetNumber() == 1000)
		{
			return true;
		}
		if (MatchesByteManager3(byteManager3, "Application Hang"))
		{
			return byteManager3.GetNumber() == 1002;
		}
		return false;
	}

	private static bool IsValidByteManager32(ByteManager3 byteManager3)
	{
		if (!MatchesByteManager3(byteManager3, "Windows Error Reporting"))
		{
			return MatchesByteManager3(byteManager3, ".NET Runtime");
		}
		return true;
	}

	private static bool IsValidByteManager33(ByteManager3 byteManager3, IReadOnlyList<ByteManager3> items)
	{
		string text = byteManager3.FormatText(new string[4] { "AppName", "ApplicationName", "FaultingApplicationName", "Data0" });
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return items.Any((ByteManager3 byteManager318) => string.Equals(text, FormatTextByteManager3(byteManager318), StringComparison.OrdinalIgnoreCase));
	}

	private static bool IsValidByteManager34(ByteManager3 byteManager3)
	{
		if (!MatchesByteManager3(byteManager3, "Display") || byteManager3.GetNumber() != 4101)
		{
			string text = byteManager3.GetText2();
			if (text == null || text.IndexOf("nvlddmkm", StringComparison.OrdinalIgnoreCase) < 0)
			{
				string text2 = byteManager3.GetText2();
				if (text2 == null || text2.IndexOf("amdwddmg", StringComparison.OrdinalIgnoreCase) < 0)
				{
					string text3 = byteManager3.GetText2();
					if (text3 == null)
					{
						return false;
					}
					return text3.IndexOf("igfx", StringComparison.OrdinalIgnoreCase) >= 0;
				}
			}
		}
		return true;
	}

	private static bool Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (value.IndexOf("nvlddmkm", StringComparison.OrdinalIgnoreCase) < 0 && value.IndexOf("nvwgf2um", StringComparison.OrdinalIgnoreCase) < 0 && value.IndexOf("amdkmdag", StringComparison.OrdinalIgnoreCase) < 0 && value.IndexOf("atidxx", StringComparison.OrdinalIgnoreCase) < 0 && value.IndexOf("igdkmd", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return value.IndexOf("igd10ium", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool Matches(ByteManager3 byteManager3)
	{
		string text = byteManager3.GetText2() ?? string.Empty;
		if (!text.Equals("Disk", StringComparison.OrdinalIgnoreCase) && text.IndexOf("Ntfs", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("storahci", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("stornvme", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static string FormatTextByteManager3(ByteManager3 byteManager3)
	{
		return byteManager3.FormatText(new string[4] { "AppName", "ApplicationName", "FaultingApplicationName", "Data0" });
	}

	private static string FormatText2(ByteManager3 byteManager3, ApplicationCrashMode applicationCrashMode)
	{
		return applicationCrashMode switch
		{
			ApplicationCrashMode.ApplicationCrash => FormatTextByteManager3(byteManager3), 
			ApplicationCrashMode.Storage => byteManager3.FormatText(new string[3] { "DeviceName", "VolumeName", "Data0" }), 
			ApplicationCrashMode.ServiceFailure => byteManager3.FormatText(new string[3] { "param1", "ServiceName", "Data0" }), 
			ApplicationCrashMode.Dcom => byteManager3.FormatText(new string[4] { "param5", "APPID", "AppID", "Data4" }) ?? byteManager3.FormatText(new string[3] { "param4", "CLSID", "Data3" }), 
			_ => byteManager3.GetText2(), 
		};
	}

	private static bool MatchesByteManager3(ByteManager3 byteManager3, string text)
	{
		return string.Equals(byteManager3.GetText2(), text, StringComparison.OrdinalIgnoreCase);
	}
}
