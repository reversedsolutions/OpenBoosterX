using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class TitleModel3
{
	private readonly string _text;

	public string Title { get; }

	public string Value { get; }

	public string Detail { get; }

	public bool HasDetail => !string.IsNullOrWhiteSpace(Detail);

	public string Sources { get; }

	public bool HasEvidenceMetadata { get; }

	public string EvidenceMetadata { get; }

	public IReadOnlyList<TextModel2> States { get; }

	public TitleModel3(TitleModel15 titleModel15)
	{
		Title = titleModel15.Title.GetText3();
		Value = titleModel15.Value.GetText3();
		Detail = titleModel15.Detail?.GetText3();
		_text = FormatText(titleModel15.GetLowMode());
		Sources = string.Join(" | ", titleModel15.Sources.Select((LocalizedText localizedText3) => localizedText3.GetText3()));
		HasEvidenceMetadata = titleModel15.GetLowMode() != 0 || titleModel15.Sources.Count > 0;
		EvidenceMetadata = LocalizedText.Create("CpuStackEvidenceMetadataFormat", new object[2]
		{
			GetText(),
			Sources
		}).GetText3();
		States = ResolveTextModel2(titleModel15.GetCoreController2());
	}

	public string GetText()
	{
		return _text;
	}

	public bool Validate()
	{
		return !string.IsNullOrWhiteSpace(Sources);
	}

	private static IReadOnlyList<TextModel2> ResolveTextModel2(CoreController2 coreController2)
	{
		List<TextModel2> list = new List<TextModel2>();
		AddEntry(list, coreController2.GetNullable(), "CpuStackStateSupported", "CpuStackStateNotSupported", "Info", "Muted");
		AddEntry(list, coreController2.GetNullable2(), "CpuStackStateReported", "CpuStackStateNotReported", "Info", "Muted");
		AddEntry(list, coreController2.GetNullable3(), "CpuStackStateConfigured", "CpuStackStateNotConfigured", "Info", "Muted");
		AddEntry(list, coreController2.GetNullable4(), "CpuStackStateInstalled", "CpuStackStateNotInstalled", "Info", "Muted");
		AddEntry(list, coreController2.GetNullable5(), "CpuStackStateHealthy", "CpuStackStateUnhealthy", "Healthy", "Problem");
		AddEntry(list, coreController2.GetNullable6(), "CpuStackStateOperational", "CpuStackStateNotOperational", "Active", "Muted");
		AddEntry(list, coreController2.GetNullable7(), "CpuStackStateHardwareEnabled", "CpuStackStateHardwareNotEnabled", "Active", "Muted");
		AddEntry(list, coreController2.GetNullable8(), "CpuStackStateRequestObserved", "CpuStackStateRequestNotObserved", "Active", "Muted");
		AddEntry(list, coreController2.GetNullable9(), "CpuStackStateObservedActive", "CpuStackStateNotActive", "Active", "Muted");
		if (coreController2.GetNullable10().GetValueOrDefault())
		{
			list.Add(new TextModel2(LocalizedText.Create("CpuStackStatePolicyControlled", Array.Empty<object>()).GetText3(), "Problem"));
		}
		if (coreController2.GetNullable11() == false)
		{
			list.Add(new TextModel2(LocalizedText.Create("CpuStackStateDiffersFromDefault", Array.Empty<object>()).GetText3(), "Active"));
		}
		if (coreController2.Validate())
		{
			list.Add(new TextModel2(LocalizedText.Create("CpuStackStateUnknown", Array.Empty<object>()).GetText3(), "Unknown"));
		}
		return list;
	}

	private static void AddEntry(ICollection<TextModel2> items, bool? flag, string text2, string text3, string text4, string text5)
	{
		if (flag.HasValue)
		{
			items.Add(new TextModel2(LocalizedText.Create(flag.Value ? text2 : text3, Array.Empty<object>()).GetText3(), flag.Value ? text4 : text5));
		}
	}

	private static string FormatText(LowMode lowMode)
	{
		return LocalizedText.Create(lowMode switch
		{
			LowMode.Low => "CpuStackConfidenceLow", 
			LowMode.Medium => "CpuStackConfidenceMedium", 
			LowMode.High => "CpuStackConfidenceHigh", 
			_ => "CpuStackConfidenceUnknown", 
		}, Array.Empty<object>()).GetText3();
	}
}
